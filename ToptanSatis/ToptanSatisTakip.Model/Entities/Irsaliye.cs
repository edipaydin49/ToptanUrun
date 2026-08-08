using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class Irsaliye : BaseEntity
    {
        [Index("IX_Kod", IsUnique = false),
         Kod("İrsaliye No", "txtIrsaliyeNo"),
         ZorunluAlan("İrsaliye No", "txtIrsaliyeNo")]
        public override string Kod { get; set; }

        public IrsaliyeTuru IrsaliyeTuru { get; set; } = IrsaliyeTuru.SatisIrsaliyesi;

        [Column(TypeName = "date")]
        public DateTime IrsaliyeTarihi { get; set; }

        [ZorunluAlan("Cari", "txtCari")]
        public long CariId { get; set; }

        public long? SiparisId { get; set; }
        public long? FaturaId { get; set; }
        public long SubeId { get; set; }

        [StringLength(255)]
        public string TeslimAdresi { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public Cari Cari { get; set; }
        public Siparis Siparis { get; set; }
        public SatisFatura Fatura { get; set; }
        public Sube Sube { get; set; }

        [InverseProperty("Irsaliye")]
        public ICollection<IrsaliyeKalemleri> IrsaliyeKalemleri { get; set; }
    }
}