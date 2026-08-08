using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Satış sipariş kartı.
    /// </summary>
    public class Siparis : BaseEntity
    {
        [Index("IX_Kod", IsUnique = false),
         Kod("Sipariş No", "txtSiparisNo"),
         ZorunluAlan("Sipariş No", "txtSiparisNo")]
        public override string Kod { get; set; }

        [Column(TypeName = "date")]
        public DateTime SiparisTarihi { get; set; }

        [Column(TypeName = "date")]
        public DateTime? TeslimTarihi { get; set; }

        [ZorunluAlan("Cari", "txtCari")]
        public long CariId { get; set; }

        public long? PlasiyerId { get; set; }
        public long SubeId { get; set; }

        public SiparisDurumu SiparisDurumu { get; set; } = SiparisDurumu.Beklemede;

        [Column(TypeName = "money")]
        public decimal AraToplam { get; set; }

        [Column(TypeName = "money")]
        public decimal IndirimTutari { get; set; }

        [Column(TypeName = "money")]
        public decimal GenelToplam { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        public long? OzelKod1Id { get; set; }
        public long? OzelKod2Id { get; set; }

        // Navigation
        public Cari Cari { get; set; }
        public Plasiyer Plasiyer { get; set; }
        public Sube Sube { get; set; }
        public OzelKod OzelKod1 { get; set; }
        public OzelKod OzelKod2 { get; set; }

        [InverseProperty("Siparis")]
        public ICollection<SiparisKalemleri> SiparisKalemleri { get; set; }
    }
}