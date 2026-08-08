using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class SatinAlmaFaturaKalemleri : BaseHareketEntity
    {
        public long SatinAlmaFaturaId { get; set; }
        public long StokId { get; set; }
        public long BirimId { get; set; }
        public decimal Miktar { get; set; }

        [Column(TypeName = "money")]
        public decimal BirimFiyat { get; set; }

        [Column(TypeName = "money")]
        public decimal KdvTutari { get; set; }

        [Column(TypeName = "money")]
        public decimal SatirToplami { get; set; }

        public byte KdvOrani { get; set; }

        // Navigation
        public SatinAlmaFatura SatinAlmaFatura { get; set; }
        public Stok Stok { get; set; }
        public Birim Birim { get; set; }
    }
}