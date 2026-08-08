// =============================================================================
// DOSYA   : DepoDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Depo kartı veri transfer nesneleri.
//           DepoS → Düzenleme formu için (şube adı join ile)
//           DepoL → Grid listesi için (özet alanlar)
// NOT     : Her depo bir şubeye bağlıdır.
//           Stok hareketleri depo bazında takip edilir.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Depo düzenleme formu DTO'su.
    /// SubeAdi join ile DepoBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class DepoS : Depo
    {
        /// <summary>Deponun bağlı olduğu şubenin adı — join ile doldurulur.</summary>
        public string SubeAdi { get; set; }
    }

    /// <summary>
    /// Depo grid listesi DTO'su.
    /// Stok hareketi formunda depo seçimi için kullanılır.
    /// </summary>
    public class DepoL : BaseEntity
    {
        public string DepoAdi { get; set; }
        public string SubeAdi { get; set; }
        public string Aciklama { get; set; }
    }
}