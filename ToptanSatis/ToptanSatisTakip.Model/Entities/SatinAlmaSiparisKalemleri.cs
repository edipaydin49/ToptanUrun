using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class SatinAlmaSiparisKalemleri : BaseHareketEntity
    {
        public long SatinAlmaSiparisId { get; set; }
        public long StokId { get; set; }
        public long BirimId { get; set; }
        public decimal Miktar { get; set; }

        /// <summary>
        /// İrsaliyeye veya Faturaya çevrilerek teslim alınan miktar (bkz.
        /// SatinAlmaSiparisEditForm İrsaliyeye/Faturaya Çevir akışı — satış
        /// tarafındaki SiparisKalemleri.SevkEdilen ile aynı desen). Bir kalem
        /// İrsaliye VEYA Fatura'ya çevrilebilir, ikisine birden çevrilirse bu
        /// alan mükerrer stok girişini önlemek için ikisinde de artırılır.
        /// Miktar - TeslimEdilen = Kalan (henüz teslim alınmamış) miktar.
        /// </summary>
        public decimal TeslimEdilen { get; set; }

        [Column(TypeName = "money")]
        public decimal BirimFiyat { get; set; }

        [Column(TypeName = "money")]
        public decimal SatirToplami { get; set; }

        // Navigation
        public SatinAlmaSiparis SatinAlmaSiparis { get; set; }
        public Stok Stok { get; set; }
        public Birim Birim { get; set; }
    }
}