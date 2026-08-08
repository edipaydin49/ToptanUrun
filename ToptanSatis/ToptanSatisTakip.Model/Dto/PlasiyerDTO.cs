// =============================================================================
// DOSYA   : PlasiyerDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Plasiyer (saha satış temsilcisi) kartı veri transfer nesneleri.
//           PlasiyerS → Düzenleme formu için (özel kod adları join ile)
//           PlasiyerL → Grid listesi için (özet alanlar)
// NOT     : Plasiyer, cari kartına ve siparişlere atanır.
//           Plasiyer bazlı satış raporu bu karttan filtrelenir.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Plasiyer düzenleme formu DTO'su.
    /// Özel kod adları join ile PlasiyerBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class PlasiyerS : Plasiyer
    {
        /// <summary>Özel Kod 1 adı — join ile doldurulur.</summary>
        public string OzelKod1Adi { get; set; }

        /// <summary>Özel Kod 2 adı — join ile doldurulur.</summary>
        public string OzelKod2Adi { get; set; }
    }

    /// <summary>
    /// Plasiyer grid listesi DTO'su.
    /// Cari ve sipariş formlarında plasiyer seçimi için kullanılır.
    /// </summary>
    public class PlasiyerL : BaseEntity
    {
        public string Adi { get; set; }
        public string Soyadi { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }

        /// <summary>Plasiyerin çalıştığı bölge adı — string olarak tutulur.</summary>
        public string Bolge { get; set; }

        public string OzelKod1Adi { get; set; }
        public string OzelKod2Adi { get; set; }
        public string Aciklama { get; set; }
    }
}