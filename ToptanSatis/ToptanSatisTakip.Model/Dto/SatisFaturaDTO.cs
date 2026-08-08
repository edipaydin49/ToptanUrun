// =============================================================================
// DOSYA   : SatisFaturaDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Satış faturası veri transfer nesneleri.
//           SatisFaturaS → Düzenleme formu için (tüm join alanları dahil)
//           SatisFaturaL → Grid listesi için (özet alanlar)
//           SatisFaturaKalemleriS → Kalem grid düzenlemesi için
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Satış faturası düzenleme formu DTO'su.
    /// Cari, plasiyer, şube ve özel kod adları join ile doldurulur.
    /// </summary>
    [NotMapped]
    public class SatisFaturaS : SatisFatura
    {
        public string CariAdi { get; set; }
        public string PlasiyerAdi { get; set; }
        public string SubeAdi { get; set; }
        public string OzelKod1Adi { get; set; }
        public string OzelKod2Adi { get; set; }
    }

    /// <summary>
    /// Satış faturası grid listesi DTO'su.
    /// İptal edilen faturalar IptalTarihi ile birlikte gösterilir.
    /// </summary>
    public class SatisFaturaL : BaseEntity
    {
        public FaturaTuru FaturaTuru { get; set; }
        public DateTime FaturaTarihi { get; set; }
        public string CariAdi { get; set; }
        public string PlasiyerAdi { get; set; }
        public long SubeId { get; set; }
        public string SubeAdi { get; set; }
        public decimal GenelToplam { get; set; }
        public decimal KdvTutari { get; set; }
        public bool Iptal { get; set; }

        /// <summary>İptal tarihi — Iptal = true ise dolu gelir.</summary>
        public DateTime? IptalTarihi { get; set; }

        public string Aciklama { get; set; }
    }

    /// <summary>
    /// Satış faturası kalemi grid düzenleme DTO'su.
    /// </summary>
    [NotMapped]
    public class SatisFaturaKalemleriS : SatisFaturaKalemleri, IBaseHareketEntity
    {
        public string StokAdi { get; set; }
        public string StokKodu { get; set; }
        public string BirimAdi { get; set; }
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}