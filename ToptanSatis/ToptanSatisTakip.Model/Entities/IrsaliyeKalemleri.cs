// =============================================================================
// DOSYA   : IrsaliyeKalemleri.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : İrsaliye alt tablo satırı.
//           Her satır: bir stok, miktar ve birim fiyat içerir.
//           IptalEdildi alanı ile kısmi iade irsaliyesi takibi yapılır.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class IrsaliyeKalemleri : BaseHareketEntity
    {
        /// <summary>Bağlı olduğu irsaliye Id'si.</summary>
        public long IrsaliyeId { get; set; }

        /// <summary>Sevk edilen ürün stok kartı Id'si.</summary>
        public long StokId { get; set; }

        /// <summary>Sevk birimi (Adet, Paket, Çuval vb.).</summary>
        public long BirimId { get; set; }

        /// <summary>Satır sıra numarası.</summary>
        public int SatirNo { get; set; }

        /// <summary>Sevk edilen miktar.</summary>
        public decimal Miktar { get; set; }

        [Column(TypeName = "money")]
        public decimal BirimFiyat { get; set; }

        /// <summary>
        /// Satır iptal durumu.
        /// true → Bu kalem iade irsaliyesiyle iptal edilmiştir.
        /// Kısmi iade takibinde kullanılır.
        /// </summary>
        public bool IptalEdildi { get; set; }

        /// <summary>Satır bazlı açıklama — opsiyonel.</summary>
        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public Irsaliye Irsaliye { get; set; }
        public Stok Stok { get; set; }
        public Birim Birim { get; set; }
    }
}