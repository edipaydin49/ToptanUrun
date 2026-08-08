// =============================================================================
// DOSYA   : BankaSubeDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Banka şubesi kartı veri transfer nesneleri.
//           BankaSubeS → Düzenleme formu için (Banka adı join ile)
//           BankaSubeL → Grid listesi için (özet alanlar)
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Banka şubesi düzenleme formu DTO'su.
    /// BankaAdi join ile BankaSubeBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class BankaSubeS : BankaSube
    {
        /// <summary>Bağlı olduğu bankanın adı — join ile doldurulur.</summary>
        public string BankaAdi { get; set; }
    }

    /// <summary>
    /// Banka şubesi grid listesi DTO'su.
    /// Banka adı ile birlikte özet bilgileri içerir.
    /// </summary>
    public class BankaSubeL : BaseEntity
    {
        public string SubeAdi { get; set; }
        public string BankaAdi { get; set; }
        public string Aciklama { get; set; }
    }
}