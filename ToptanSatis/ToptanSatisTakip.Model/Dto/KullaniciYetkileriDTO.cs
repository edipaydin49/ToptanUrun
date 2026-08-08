// =============================================================================
// DOSYA   : KullaniciYetkileriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Kullanıcı yetkileri veri transfer nesnesi.
//           KullaniciYetkileriL → Grid düzenleme için (Insert/Update/Delete flag'li)
//           Her satır: bir kullanıcı + kart türü + CRUD yetki kombinasyonunu temsil eder.
//           0 = Yetkisiz, 1 = Yetkili
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Kullanıcı yetkileri grid düzenleme DTO'su.
    /// KullaniciYetkileriBll.List() metodu tarafından doldurulur.
    /// KartTuru adı enum açıklamasından doldurulur (Türkçe).
    /// </summary>
    [NotMapped]
    public class KullaniciYetkileriL : KullaniciYetkileri, IBaseHareketEntity
    {
        /// <summary>Kart türünün Türkçe açıklaması — enum.ToName() ile doldurulur.</summary>
        public string KartTuruAdi { get; set; }

        // Grid satır durum flag'leri
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}
