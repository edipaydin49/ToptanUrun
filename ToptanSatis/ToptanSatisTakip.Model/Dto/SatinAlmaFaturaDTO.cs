// =============================================================================
// DOSYA   : SatinAlmaFaturaDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Satın alma faturası veri transfer nesneleri.
//           SatinAlmaFaturaS → Düzenleme formu için
//           SatinAlmaFaturaL → Grid listesi için
//           Tedarikçilerden gelen faturaları taşır.
//           Fatura kaydedilince stok girişi ve 153/191/320 muhasebe fişi oluşur.
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Satın alma faturası düzenleme formu DTO'su.
    /// Tedarikçi ve şube adları join ile doldurulur.
    /// </summary>
    [NotMapped]
    public class SatinAlmaFaturaS : SatinAlmaFatura
    {
        /// <summary>Tedarikçi cari adı — join ile doldurulur.</summary>
        public string CariAdi { get; set; }

        /// <summary>Şube adı — join ile doldurulur.</summary>
        public string SubeAdi { get; set; }

        /// <summary>KDV hariç tutar = GenelToplam - KdvTutari.</summary>
        public decimal KdvHaricTutar { get; set; }
    }

    /// <summary>
    /// Satın alma faturası grid listesi DTO'su.
    /// İptal edilen faturalar Iptal = true ile gösterilir.
    /// </summary>
    public class SatinAlmaFaturaL : BaseEntity
    {
        public DateTime FaturaTarihi { get; set; }
        public string CariAdi { get; set; }
        public long SubeId { get; set; }
        public string SubeAdi { get; set; }
        public decimal GenelToplam { get; set; }
        public decimal KdvTutari { get; set; }
        public KdvSekli KdvSekli { get; set; }
        public bool Iptal { get; set; }
        public string Aciklama { get; set; }
    }
}