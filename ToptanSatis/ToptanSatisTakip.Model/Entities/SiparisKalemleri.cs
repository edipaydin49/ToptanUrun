// =============================================================================
// DOSYA   : SiparisKalemleri.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Sipariş alt tablo satırı.
//           Her satır: bir stok, miktar, fiyat ve indirim bilgisi içerir.
//           SevkEdilen alanı ile kısmi sevk takibi yapılır.
//           SatirNo alanı ile satırların sırası korunur.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace ToptanSatisTakip.Model.Entities
{
    public class SiparisKalemleri : BaseHareketEntity
    {
        /// <summary>Bağlı olduğu sipariş Id'si.</summary>
        public long SiparisId { get; set; }

        /// <summary>Siparişteki ürün stok kartı Id'si.</summary>
        public long StokId { get; set; }

        /// <summary>Satış birimi (Adet, Paket, Çuval vb.).</summary>
        public long BirimId { get; set; }

        /// <summary>Satır sıra numarası — grid sıralama garantisi için.</summary>
        public int SatirNo { get; set; }

        /// <summary>Sipariş edilen miktar.</summary>
        public decimal Miktar { get; set; }

        /// <summary>
        /// Sevk edilen miktar.
        /// Miktar - SevkEdilen = Kalan sevk miktarı.
        /// Tümü sevk edilince SiparisDurumu = Tamamlandi yapılır.
        /// </summary>
        public decimal SevkEdilen { get; set; }

        [Column(TypeName = "money")]
        public decimal BirimFiyat { get; set; }

        /// <summary>Yüzde indirim oranı (0-100).</summary>
        public decimal IndirimOrani { get; set; }

        [Column(TypeName = "money")]
        public decimal IndirimTutari { get; set; }

        [Column(TypeName = "money")]
        public decimal SatirToplami { get; set; }

        public KdvSekli KdvSekli { get; set; } = KdvSekli.Dahil;
        public byte KdvOrani { get; set; }

        /// <summary>Satır bazlı açıklama — opsiyonel not alanı.</summary>
        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public Siparis Siparis { get; set; }
        public Stok Stok { get; set; }
        public Birim Birim { get; set; }
    }
}