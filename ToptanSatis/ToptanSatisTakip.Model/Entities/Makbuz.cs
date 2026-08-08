using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Tahsilat / ödeme makbuzu.
    /// Avukat ve Dönem bağımlılıkları kaldırıldı.
    /// </summary>
    public class Makbuz : BaseEntity
    {
        [Index("IX_Kod", IsUnique = false),
         Kod("Makbuz No", "txtMakbuzNo"),
         ZorunluAlan("Makbuz No", "txtMakbuzNo")]
        public override string Kod { get; set; }

        [Column(TypeName = "date")]
        public DateTime Tarih { get; set; }

        public MakbuzTuru MakbuzTuru { get; set; } = MakbuzTuru.TahsilatMakbuzu;
        public MakbuzHesapTuru HesapTuru { get; set; } = MakbuzHesapTuru.Kasa;

        public long? BankaHesapId { get; set; }
        public long? CariHesapId { get; set; }
        public long? KasaHesapId { get; set; }

        [Column(TypeName = "money")]
        public decimal MakbuzToplami { get; set; }

        public int HareketSayisi { get; set; }

        public long SubeId { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public BankaHesap BankaHesap { get; set; }
        public Cari CariHesap { get; set; }
        public Kasa KasaHesap { get; set; }
        public Sube Sube { get; set; }
    }
}
