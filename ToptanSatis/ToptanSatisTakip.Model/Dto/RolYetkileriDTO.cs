// =============================================================================
// DOSYA   : RolYetkileriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Rol yetkileri veri transfer nesnesi.
//           RolYetkileriL → Grid düzenleme için (Insert/Update/Delete flag'li)
//           Her satır: bir rol + kart türü + CRUD yetki kombinasyonunu temsil eder.
//           0 = Yetkisiz, 1 = Yetkili
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Rol yetkileri grid düzenleme DTO'su.
    /// RolYetkileriBll.List() metodu tarafından doldurulur.
    /// KartTuru adı enum açıklamasından doldurulur (Türkçe).
    /// </summary>
    [NotMapped]
    public class RolYetkileriL : RolYetkileri, IBaseHareketEntity
    {
        /// <summary>Kart türünün Türkçe açıklaması — enum.ToName() ile doldurulur.</summary>
        public string KartTuruAdi { get; set; }

        // Grid satır durum flag'leri
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}