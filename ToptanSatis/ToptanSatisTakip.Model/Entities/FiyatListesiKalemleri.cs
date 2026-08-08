// =============================================================================
// DOSYA   : FiyatListesiKalemleri.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Fiyat listesi alt tablo satırı. Her satır bir stok için, belirli
//           bir asgari miktardan (MinMiktar) itibaren geçerli birim fiyatı
//           tanımlar — aynı stok için birden çok satır girilerek kademeli
//           (miktar arttıkça ucuzlayan) fiyatlandırma kurulabilir.
//           İki fiyatlandırma yöntemi bir arada desteklenir: IndirimOrani > 0
//           ise satır, Stok.SatisFiyati üzerinden yüzdesel iskonto olarak
//           uygulanır (ör. "500 adet üstü %5"); IndirimOrani = 0 ise BirimFiyat
//           sabit fiyat olarak kullanılır (mevcut davranış, geriye dönük uyumlu).
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class FiyatListesiKalemleri : BaseHareketEntity
    {
        /// <summary>Bağlı olduğu fiyat listesi Id'si.</summary>
        public long FiyatListesiId { get; set; }

        /// <summary>Fiyatlandırılan stok kartı Id'si.</summary>
        public long StokId { get; set; }

        /// <summary>Fiyatın ait olduğu birim (Adet, Paket, Çuval vb.).</summary>
        public long BirimId { get; set; }

        /// <summary>Satır sıra numarası — grid sıralama garantisi için.</summary>
        public int SatirNo { get; set; }

        /// <summary>Bu birim fiyatın geçerli olduğu asgari miktar.</summary>
        public decimal MinMiktar { get; set; }

        [Column(TypeName = "money")]
        public decimal BirimFiyat { get; set; }

        /// <summary>
        /// Yüzdesel iskonto oranı (0-100). 0'dan büyükse bu satırın efektif
        /// fiyatı, kayıt anındaki Stok.SatisFiyati üzerinden
        /// "SatisFiyati * (1 - IndirimOrani/100)" formülüyle hesaplanır ve
        /// BirimFiyat alanı bu durumda dikkate alınmaz.
        /// </summary>
        public decimal IndirimOrani { get; set; }

        // Navigation
        public FiyatListesi FiyatListesi { get; set; }
        public Stok Stok { get; set; }
        public Birim Birim { get; set; }
    }
}
