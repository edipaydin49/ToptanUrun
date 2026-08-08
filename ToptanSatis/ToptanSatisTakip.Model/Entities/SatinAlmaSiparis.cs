using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class SatinAlmaSiparis : BaseEntity
    {
        [Index("IX_Kod", IsUnique = false),
         Kod("Sipariş No", "txtSiparisNo"),
         ZorunluAlan("Sipariş No", "txtSiparisNo")]
        public override string Kod { get; set; }

        [Column(TypeName = "date")]
        public DateTime SiparisTarihi { get; set; }

        [Column(TypeName = "date")]
        public DateTime? TeslimTarihi { get; set; }

        [ZorunluAlan("Tedarikçi", "txtTedarikci")]
        public long CariId { get; set; }

        public long SubeId { get; set; }

        public SiparisDurumu SiparisDurumu { get; set; } = SiparisDurumu.Beklemede;

        [Column(TypeName = "money")]
        public decimal GenelToplam { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public Cari Cari { get; set; }
        public Sube Sube { get; set; }

        [InverseProperty("SatinAlmaSiparis")]
        public ICollection<SatinAlmaSiparisKalemleri> SatinAlmaSiparisKalemleri { get; set; }
    }
}