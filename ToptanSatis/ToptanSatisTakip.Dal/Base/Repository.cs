using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ToptanSatisTakip.Dal.Interfaces;

namespace ToptanSatisTakip.Dal.Base
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly DbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(DbContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            _context = context;
            _dbSet = _context.Set<T>();
        }

        // ── Ekleme ──────────────────────────────────────────────────────────────

        public void Insert(T entity)
        {
            _context.Entry(entity).State = EntityState.Added;
        }

        public void Insert(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
                _context.Entry(entity).State = EntityState.Added;
        }

        public Task InsertAsync(T entity, CancellationToken ct)
        {
            _context.Entry(entity).State = EntityState.Added;
            return Task.FromResult(0);
        }

        public Task InsertAsync(IEnumerable<T> entities, CancellationToken ct)
        {
            foreach (var entity in entities)
                _context.Entry(entity).State = EntityState.Added;
            return Task.FromResult(0);
        }

        // ── Güncelleme ───────────────────────────────────────────────────────────

        public void Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void Update(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
                _context.Entry(entity).State = EntityState.Modified;
        }

        public void Update(T entity, IEnumerable<string> fields)
        {
            _dbSet.Attach(entity);
            var entry = _context.Entry(entity);
            foreach (var field in fields)
                entry.Property(field).IsModified = true;
        }

        // ── Silme ────────────────────────────────────────────────────────────────

        public void Delete(T entity)
        {
            _context.Entry(entity).State = EntityState.Deleted;
        }

        public void Delete(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
                _context.Entry(entity).State = EntityState.Deleted;
        }

        // ── Sorgulama ────────────────────────────────────────────────────────────

        public TResult Find<TResult>(
            Expression<Func<T, bool>> filter,
            Expression<Func<T, TResult>> selector)
        {
            var query = filter == null ? _dbSet : _dbSet.Where(filter);
            return query.Select(selector).FirstOrDefault();
        }

        public Task<TResult> FindAsync<TResult>(
            Expression<Func<T, bool>> filter,
            Expression<Func<T, TResult>> selector,
            CancellationToken ct)
        {
            var query = filter == null ? _dbSet : _dbSet.Where(filter);
            return query.Select(selector).FirstOrDefaultAsync(ct);
        }

        public IQueryable<TResult> Select<TResult>(
            Expression<Func<T, bool>> filter,
            Expression<Func<T, TResult>> selector)
        {
            var query = filter == null ? _dbSet : _dbSet.Where(filter);
            return query.Select(selector);
        }

        public int Count(Expression<Func<T, bool>> filter)
        {
            return filter == null ? _dbSet.Count() : _dbSet.Count(filter);
        }

        public int Count()
        {
            return _dbSet.Count();
        }

        public Task<int> CountAsync(Expression<Func<T, bool>> filter, CancellationToken ct)
        {
            return filter == null ? _dbSet.CountAsync(ct) : _dbSet.CountAsync(filter, ct);
        }

        public Task<int> CountAsync(CancellationToken ct)
        {
            return _dbSet.CountAsync(ct);
        }

        public bool Exists(Expression<Func<T, bool>> filter)
        {
            return _dbSet.Any(filter);
        }

        public Task<bool> ExistsAsync(Expression<Func<T, bool>> filter, CancellationToken ct)
        {
            return _dbSet.AnyAsync(filter, ct);
        }

        // ── Kod Üretimi ──────────────────────────────────────────────────────────

        public string YeniKodUret(string prefix, Expression<Func<T, string>> kodSelector)
        {
            return YeniKodUret(prefix, kodSelector, null);
        }

        public string YeniKodUret(
            string prefix,
            Expression<Func<T, string>> kodSelector,
            Expression<Func<T, bool>> where)
        {
            var mevcutMaxKod = where == null
                ? _dbSet.Max(kodSelector)
                : _dbSet.Where(where).Max(kodSelector);

            return mevcutMaxKod == null
                ? string.Format("{0}-0001", prefix)
                : KodArttir(mevcutMaxKod);
        }

        public Task<string> YeniKodUretAsync(
            string prefix,
            Expression<Func<T, string>> kodSelector,
            CancellationToken ct)
        {
            return YeniKodUretAsync(prefix, kodSelector, null, ct);
        }

        public Task<string> YeniKodUretAsync(
            string prefix,
            Expression<Func<T, string>> kodSelector,
            Expression<Func<T, bool>> where,
            CancellationToken ct)
        {
            var maxTask = where == null
                ? _dbSet.MaxAsync(kodSelector, ct)
                : _dbSet.Where(where).MaxAsync(kodSelector, ct);

            return maxTask.ContinueWith(t =>
                t.Result == null
                    ? string.Format("{0}-0001", prefix)
                    : KodArttir(t.Result), ct);
        }

        private static readonly Regex SayiSonEkiRegex = new Regex(@"(\d+)$", RegexOptions.Compiled);

        /// <summary>
        /// Kodun sonundaki sayısal eki bulup bir artırır, geri kalan kısmı
        /// (tire olsun olmasın) olduğu gibi korur. "PREFIX-0001" ve
        /// "PREFIX0001" bicimlerinin ikisini de destekler — uygulama genelinde
        /// pek çok tabloda ayraçsız kod (ör. "IND0050", "BNK0001") kullanılıyor,
        /// sadece "-" ayraçlı format bekleyen eski kısıtlama gerçek veriyle
        /// uyuşmuyordu (FormatException).
        /// </summary>
        private static string KodArttir(string kod)
        {
            var eslesme = SayiSonEkiRegex.Match(kod);
            if (!eslesme.Success)
                throw new FormatException(
                    string.Format("Kodun sonunda artırılabilir bir sayı bulunamadı: '{0}'", kod));

            var sayiStr = eslesme.Value;
            var prefix = kod.Substring(0, kod.Length - sayiStr.Length);
            var sayi = int.Parse(sayiStr);

            return prefix + (sayi + 1).ToString().PadLeft(sayiStr.Length, '0');
        }

        // ── Dispose ──────────────────────────────────────────────────────────────

        private bool _disposed;

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;
            if (disposing) _context.Dispose();
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}