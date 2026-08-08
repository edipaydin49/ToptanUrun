// =============================================================================
// DOSYA   : BankaHesapDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Banka hesabı kartı veri transfer nesneleri.
//           BankaHesapS → Düzenleme formu için (tüm join alanları dahil)
//           BankaHesapL → Grid listesi için (özet alanlar)
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Banka hesabı düzenleme formu DTO'su.
    /// Banka, şube, firma şubesi ve özel kod adları join ile doldurulur.
    /// </summary>
    [NotMapped]
    public class BankaHesapS : BankaHesap
    {
        /// <summary>Bağlı olduğu bankanın adı.</summary>
        public string BankaAdi { get; set; }

        /// <summary>Bağlı olduğu banka şubesinin adı.</summary>
        public string BankaSubeAdi { get; set; }

        /// <summary>Bağlı olduğu firma şubesinin adı.</summary>
        public string SubeAdi { get; set; }

        public string OzelKod1Adi { get; set; }
        public string OzelKod2Adi { get; set; }
    }

    /// <summary>
    /// Banka hesabı grid listesi DTO'su.
    /// Makbuz formunda hesap seçimi için kullanılır.
    /// </summary>
    public class BankaHesapL : BaseEntity
    {
        public string HesapAdi { get; set; }
        public string BankaAdi { get; set; }
        public string BankaSubeAdi { get; set; }
        public string SubeAdi { get; set; }
        public BankaHesapTuru HesapTuru { get; set; }
        public DateTime HesapAcilisTarihi { get; set; }
        public string HesapNo { get; set; }
        public string IbanNo { get; set; }
        public string OzelKod1Adi { get; set; }
        public string OzelKod2Adi { get; set; }
        public string Aciklama { get; set; }
    }
}