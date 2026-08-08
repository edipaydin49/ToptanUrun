using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Dal.Interfaces;

namespace ToptanSatisTakip.Dal.Base
{
    public class UnitOfWork<T> : IUnitOfWork<T> where T : class
    {
        private readonly DbContext _context;

        public UnitOfWork(DbContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            _context = context;
        }

        public IRepository<T> Rep
        {
            get { return new Repository<T>(_context); }
        }

        // ── Kaydetme ─────────────────────────────────────────────────────────────

        public bool Save()
        {
            try
            {
                _context.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex)
            {
                var sqlEx = ex.InnerException != null
                    ? ex.InnerException.InnerException as SqlException
                    : null;

                if (sqlEx == null)
                {
                    Messages.HataMesaji(ex.Message);
                    return false;
                }

                switch (sqlEx.Number)
                {
                    case 208:
                        Messages.HataMesaji("İşlem yapmak istediğiniz tablo veritabanında bulunamadı.");
                        break;
                    case 547:
                        // 547 hem silme (FK ile referans edilen bir kayıt silinmeye
                        // çalışıldığında) HEM DE ekleme/güncellemede (girilen bir FK
                        // değeri karşı tabloda yoksa) fırlar. Entries'teki asıl
                        // durum (Deleted mi, değil mi) kontrol edilmeden "Kart
                        // silinemez" mesajı ekleme/güncellemede de yanlışlıkla
                        // gösteriliyor, gerçek nedeni (hangi FK) gizliyordu.
                        var silmeMi = ex.Entries != null && ex.Entries.Any() &&
                                      ex.Entries.All(en => en.State == EntityState.Deleted);
                        Messages.HataMesaji(silmeMi
                            ? "Seçilen kartın işlem görmüş kayıtları var. Kart silinemez."
                            : "Kayıt eklenemedi/güncellenemedi — girilen bir alan, ilişkili "
                              + "olduğu tabloda bulunamayan bir kayda işaret ediyor "
                              + "(referans bütünlüğü hatası).\n\nDetay: " + sqlEx.Message);
                        break;
                    case 2601:
                    case 2627:
                        Messages.HataMesaji("Girmiş olduğunuz kod daha önce kullanılmıştır.");
                        break;
                    case 4060:
                        Messages.HataMesaji("İşlem yapmak istediğiniz veritabanı sunucuda bulunamadı.");
                        break;
                    case 18456:
                        Messages.HataMesaji("Sunucuya bağlanmak için kullanılan kullanıcı adı veya şifre hatalıdır.");
                        break;
                    default:
                        Messages.HataMesaji(sqlEx.Message);
                        break;
                }
                return false;
            }
            catch (DbEntityValidationException dbValEx)
            {
                var outputLines = new StringBuilder();
                foreach (var eve in dbValEx.EntityValidationErrors)
                {
                    outputLines.AppendFormat(
                        "{0}: '{1}' entity doğrulama hatası:\n",
                        DateTime.Now,
                        eve.Entry.Entity.GetType().Name);

                    foreach (var ve in eve.ValidationErrors)
                    {
                        outputLines.AppendFormat(
                            "  - Alan: {0}, Hata: {1}\n",
                            ve.PropertyName,
                            ve.ErrorMessage);
                    }
                }
                throw new DbEntityValidationException(
                    string.Format("Doğrulama hataları:\n{0}", outputLines),
                    dbValEx);
            }
            catch (Exception ex)
            {
                Messages.HataMesaji(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Save() ile aynı işi yapar ancak hata durumunda KULLANICIYA MESAJ
        /// KUTUSU GÖSTERMEZ — sadece false döner. İşlem Günlüğü (denetim izi)
        /// gibi "en iyi çaba" ile çalışması, başarısız olursa sessizce
        /// yutulması gereken arka plan yazımları için kullanılır (bkz.
        /// BaseBll.IslemGunluguKaydet / IslemGunluguKaydetToplu). Save()'in
        /// aksine burada hiçbir Messages.HataMesaji çağrısı tetiklenmez —
        /// aksi halde örn. İşlem Günlüğü'nün FK hatası (KullaniciId=0 gibi
        /// geçersiz bir değer) ana kayıt/güncelleme işlemiyle hiç ilgisi
        /// olmayan, kafa karıştırıcı bir "Kart silinemez" mesajı gösterip
        /// kullanıcıyı yanıltıyordu.
        /// </summary>
        public bool SaveSessiz()
        {
            try
            {
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SaveAsync(CancellationToken ct)
        {
            try
            {
                await _context.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException ex)
            {
                var sqlEx = ex.InnerException != null
                    ? ex.InnerException.InnerException as SqlException
                    : null;

                if (sqlEx == null)
                {
                    Messages.HataMesaji(ex.Message);
                    return false;
                }

                switch (sqlEx.Number)
                {
                    case 547:
                        Messages.HataMesaji("Seçilen kartın işlem görmüş kayıtları var. Kart silinemez.");
                        break;
                    case 2601:
                    case 2627:
                        Messages.HataMesaji("Girmiş olduğunuz kod daha önce kullanılmıştır.");
                        break;
                    default:
                        Messages.HataMesaji(sqlEx.Message);
                        break;
                }
                return false;
            }
            catch (Exception ex)
            {
                Messages.HataMesaji(ex.Message);
                return false;
            }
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