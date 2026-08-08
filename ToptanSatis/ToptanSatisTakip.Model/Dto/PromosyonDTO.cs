// =============================================================================
// DOSYA   : PromosyonDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Promosyon kartı veri transfer nesneleri.
//           PromosyonS → Düzenleme formu için (şube adı join ile)
//           PromosyonL → Grid listesi için (özet alanlar)
//           Şubeye özel promosyon kampanyaları tanımlanabilir.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Promosyon düzenleme formu DTO'su.
    /// SubeAdi join ile PromosyonBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class PromosyonS : Promosyon
    {
        /// <summary>Promosyonun uygulandığı şubenin adı — join ile doldurulur.</summary>
        public string SubeAdi { get; set; }
    }

    /// <summary>
    /// Promosyon grid listesi DTO'su.
    /// </summary>
    public class PromosyonL : BaseEntity
    {
        public string PromosyonAdi { get; set; }
        public string SubeAdi { get; set; }
        public string Aciklama { get; set; }
    }
}