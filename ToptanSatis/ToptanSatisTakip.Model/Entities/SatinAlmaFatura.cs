using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class SatinAlmaFatura : BaseEntity
    {
        [Index("IX_Kod", IsUnique = false),
         Kod("Fatura No", "txtFaturaNo"),
         ZorunluAlan("Fatura No", "txtFaturaNo")]
        public override string Kod { get; set; }

        [Column(TypeName = "date")]
        public DateTime FaturaTarihi { get; set; }

        [ZorunluAlan("Tedarikçi", "txtTedarikci")]
        public long CariId { get; set; }

        public long? SatinAlmaSiparisId { get; set; }
        public long SubeId { get; set; }

        [Column(TypeName = "money")]
        public decimal GenelToplam { get; set; }

        [Column(TypeName = "money")]
        public decimal KdvTutari { get; set; }

        public KdvSekli KdvSekli { get; set; } = KdvSekli.Haric;
        public bool Iptal { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public Cari Cari { get; set; }
        public SatinAlmaSiparis SatinAlmaSiparis { get; set; }
        public Sube Sube { get; set; }

        [InverseProperty("SatinAlmaFatura")]
        public ICollection<SatinAlmaFaturaKalemleri> SatinAlmaFaturaKalemleri { get; set; }
    }
}