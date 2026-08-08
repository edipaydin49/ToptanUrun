using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class SatisFaturaKalemleri : BaseHareketEntity
    {
        public long FaturaId { get; set; }
        public long StokId { get; set; }
        public long BirimId { get; set; }

        public decimal Miktar { get; set; }

        [Column(TypeName = "money")]
        public decimal BirimFiyat { get; set; }

        public decimal IndirimOrani { get; set; }

        [Column(TypeName = "money")]
        public decimal IndirimTutari { get; set; }

        [Column(TypeName = "money")]
        public decimal KdvHaricTutar { get; set; }

        [Column(TypeName = "money")]
        public decimal KdvTutari { get; set; }

        [Column(TypeName = "money")]
        public decimal SatirToplami { get; set; }

        public KdvSekli KdvSekli { get; set; } = KdvSekli.Haric;
        public byte KdvOrani { get; set; }

        // Navigation
        public SatisFatura Fatura { get; set; }
        public Stok Stok { get; set; }
        public Birim Birim { get; set; }
    }
}