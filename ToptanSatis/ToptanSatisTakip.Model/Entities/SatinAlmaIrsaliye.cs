using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class SatinAlmaIrsaliye : BaseEntity
    {
        [Index("IX_Kod", IsUnique = false),
         Kod("İrsaliye No", "txtIrsaliyeNo"),
         ZorunluAlan("İrsaliye No", "txtIrsaliyeNo")]
        public override string Kod { get; set; }

        [Column(TypeName = "date")]
        public DateTime IrsaliyeTarihi { get; set; }

        [ZorunluAlan("Tedarikçi", "txtTedarikci")]
        public long CariId { get; set; }

        public long? SatinAlmaSiparisId { get; set; }
        public long? SatinAlmaFaturaId { get; set; }
        public long SubeId { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public Cari Cari { get; set; }
        public SatinAlmaSiparis SatinAlmaSiparis { get; set; }
        public SatinAlmaFatura SatinAlmaFatura { get; set; }
        public Sube Sube { get; set; }

        [InverseProperty("SatinAlmaIrsaliye")]
        public ICollection<SatinAlmaIrsaliyeKalemleri> SatinAlmaIrsaliyeKalemleri { get; set; }
    }
}