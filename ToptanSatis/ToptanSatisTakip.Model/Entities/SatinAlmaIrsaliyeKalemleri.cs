using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class SatinAlmaIrsaliyeKalemleri : BaseHareketEntity
    {
        public long SatinAlmaIrsaliyeId { get; set; }
        public long StokId { get; set; }
        public long BirimId { get; set; }
        public decimal Miktar { get; set; }

        [Column(TypeName = "money")]
        public decimal BirimFiyat { get; set; }

        // Navigation
        public SatinAlmaIrsaliye SatinAlmaIrsaliye { get; set; }
        public Stok Stok { get; set; }
        public Birim Birim { get; set; }
    }
}