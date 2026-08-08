// =============================================================================
// DOSYA   : BankaDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Banka kartı veri transfer nesneleri.
//           BankaS → Düzenleme formu için (tüm alanlar dahil OzelKod adları)
//           BankaL → Grid listesi için (özet alanlar)
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Banka düzenleme formu DTO'su.
    /// OzelKod adları join ile BankaBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class BankaS : Banka
    {
        /// <summary>Özel Kod 1 adı — join ile doldurulur, veritabanında tutulmaz.</summary>
        public string OzelKod1Adi { get; set; }

        /// <summary>Özel Kod 2 adı — join ile doldurulur, veritabanında tutulmaz.</summary>
        public string OzelKod2Adi { get; set; }
    }

    /// <summary>
    /// Banka grid listesi DTO'su.
    /// Yalnızca listede gösterilecek özet alanları içerir.
    /// </summary>
    public class BankaL : BaseEntity
    {
        public string BankaAdi { get; set; }
        public string OzelKod1Adi { get; set; }
        public string OzelKod2Adi { get; set; }
        public string Aciklama { get; set; }
    }
}