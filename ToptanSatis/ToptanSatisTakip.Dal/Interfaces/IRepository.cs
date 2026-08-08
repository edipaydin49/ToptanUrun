using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace ToptanSatisTakip.Dal.Interfaces
{
    public interface IRepository<T> : IDisposable where T : class
    {
        // ── Ekleme ──────────────────────────────────────────────
        void Insert(T entity);
        void Insert(IEnumerable<T> entities);
        Task InsertAsync(T entity, CancellationToken ct);
        Task InsertAsync(IEnumerable<T> entities, CancellationToken ct);

        // ── Güncelleme ───────────────────────────────────────────
        void Update(T entity);
        void Update(T entity, IEnumerable<string> fields);
        void Update(IEnumerable<T> entities);

        // ── Silme ────────────────────────────────────────────────
        void Delete(T entity);
        void Delete(IEnumerable<T> entities);

        // ── Sorgulama ────────────────────────────────────────────
        TResult Find<TResult>(
            Expression<Func<T, bool>> filter,
            Expression<Func<T, TResult>> selector);

        Task<TResult> FindAsync<TResult>(
            Expression<Func<T, bool>> filter,
            Expression<Func<T, TResult>> selector,
            CancellationToken ct);

        IQueryable<TResult> Select<TResult>(
            Expression<Func<T, bool>> filter,
            Expression<Func<T, TResult>> selector);

        int Count(Expression<Func<T, bool>> filter);
        int Count();

        Task<int> CountAsync(Expression<Func<T, bool>> filter, CancellationToken ct);
        Task<int> CountAsync(CancellationToken ct);

        bool Exists(Expression<Func<T, bool>> filter);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> filter, CancellationToken ct);

        // ── Kod Üretimi ──────────────────────────────────────────
        string YeniKodUret(
            string prefix,
            Expression<Func<T, string>> kodSelector,
            Expression<Func<T, bool>> where);

        string YeniKodUret(
            string prefix,
            Expression<Func<T, string>> kodSelector);

        Task<string> YeniKodUretAsync(
            string prefix,
            Expression<Func<T, string>> kodSelector,
            Expression<Func<T, bool>> where,
            CancellationToken ct);

        Task<string> YeniKodUretAsync(
            string prefix,
            Expression<Func<T, string>> kodSelector,
            CancellationToken ct);
    }
}