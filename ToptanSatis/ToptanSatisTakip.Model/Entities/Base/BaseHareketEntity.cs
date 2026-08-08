using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.Entities.Base
{
    /// <summary>
    /// Alt tablo (hareket) entity'leri için temel sınıf.
    /// Id: int, otomatik artan (identity).
    /// Örnek: SiparisKalemleri, FaturaKalemleri, MakbuzHareketleri
    /// </summary>
    public class BaseHareketEntity : IBaseEntity, ISenkronizeEdilebilir
    {
        public int Id { get; set; }

        /// <summary>
        /// Bu kayıt buluttaki merkezi veritabanına aktarıldı mı — SenkronizasyonBll
        /// tarafından kullanılır. Id burada identity (otomatik artan) olduğundan,
        /// buluta eklenirken YENİ bir Id üretilir — SenkronizasyonBll bu farkı
        /// gözeterek yerel satırı kendi (değişmeyen) Id'siyle işaretler.
        /// </summary>
        public bool IsSenkronize { get; set; }
    }
}
