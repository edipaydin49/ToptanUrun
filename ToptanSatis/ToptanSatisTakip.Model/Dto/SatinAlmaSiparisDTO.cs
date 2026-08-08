// =============================================================================
// DOSYA   : SatinAlmaSiparisDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Satın alma sipariş veri transfer nesneleri.
//           SiparisS → Düzenleme formu için (tüm join alanları dahil)
//           SiparisL → Grid listesi için (özet alanlar)
//           Tedarikçiye verilen satın alma siparişlerini taşır.
// NOT     : Satış siparişi DTO'sundan (SiparisDTO) ayrı tutulmuştur.
//           Tedarikçi carisi CariTuru = Tedarikci ile ayrımlanır.
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Satın alma sipariş düzenleme formu DTO'su.
    /// Tedarikçi, şube ve sipariş durumu join ile doldurulur.
    /// </summary>
    [NotMapped]
    public class SatinAlmaSiparisS : SatinAlmaSiparis
    {
        /// <summary>Tedarikçi cari adı — join ile doldurulur.</summary>
        public string CariAdi { get; set; }

        /// <summary>Şube adı — join ile doldurulur.</summary>
        public string SubeAdi { get; set; }
    }

    /// <summary>
    /// Satın alma sipariş grid listesi DTO'su.
    /// Tarihe göre azalan sırada gelir.
    /// </summary>
    public class SatinAlmaSiparisL : BaseEntity
    {
        public DateTime SiparisTarihi { get; set; }
        public DateTime? TeslimTarihi { get; set; }

        /// <summary>Tedarikçi cari adı.</summary>
        public string CariAdi { get; set; }

        public long SubeId { get; set; }
        public string SubeAdi { get; set; }
        public SiparisDurumu SiparisDurumu { get; set; }
        public decimal GenelToplam { get; set; }
        public string Aciklama { get; set; }
    }
}