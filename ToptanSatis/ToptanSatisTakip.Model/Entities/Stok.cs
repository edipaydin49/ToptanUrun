using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Stok kartı. Tayt ve pijama ürünleri için tasarlanmıştır.
    /// Tayt: Standart/S/M/L/XL — 50'li paket
    /// Pijama: S/M/L/XL karışık — 12'li paket, ~45 paket/çuval
    /// </summary>
    public class Stok : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true)]
        public override string Kod { get; set; }

        [Required, StringLength(100), ZorunluAlan("Stok Adı", "txtStokAdi")]
        public string StokAdi { get; set; }

        [ZorunluAlan("Ürün Grubu", "txtUrunGrubu")]
        public long UrunGrubuId { get; set; }

        public long? UrunKategorisiId { get; set; }

        public long? MarkaId { get; set; }

        /// <summary>Ana satış birimi (Adet, Paket, Çuval)</summary>
        [ZorunluAlan("Birim", "txtBirim")]
        public long BirimId { get; set; }

        /// <summary>İkincil birim (ör: Çuval → Paket dönüşümü için)</summary>
        public long? IkincilBirimId { get; set; }

        public UrunTuru UrunTuru { get; set; }

        public PaketlemeTuru PaketlemeTuru { get; set; }

        /// <summary>Paketteki adet sayısı. Tayt:50, Pijama:12</summary>
        public int PaketAdedi { get; set; } = 1;

        /// <summary>Çuvaldaki paket sayısı. Pijama: ~45</summary>
        public int CuvaldakiPaketAdedi { get; set; }

        [Column(TypeName = "money")]
        public decimal AlisFiyati { get; set; }

        [Column(TypeName = "money")]
        public decimal SatisFiyati { get; set; }

        public KdvSekli KdvSekli { get; set; } = KdvSekli.Dahil;

        public byte KdvOrani { get; set; }

        [StringLength(50)]
        public string Barkod { get; set; }

        /// <summary>
        /// Kritik stok seviyesi — stok bu miktarın altına düşünce
        /// "Azalan Malzemeler Raporu"nda uyarı olarak listelenir.
        /// 0 ise kritik stok takibi yapılmaz.
        /// </summary>
        public decimal KritikStokMiktari { get; set; }

        /// <summary>
        /// Toplam stok miktarı — HER ZAMAN en küçük birim (Adet) cinsinden
        /// tutulur. Stok kartı oluşturulurken elle girilir (açılış miktarı).
        /// Satış faturası/irsaliye/stok hareketi kaydedilince (veya silinince)
        /// Miktar (o satırın kendi BirimId'si cinsinden) x Birim.Carpan kadar
        /// otomatik DÜŞER/ARTAR — bkz. StokBll.StokMiktariGuncelle().
        /// Örn: Çuval biriminin Carpan'ı 120 ise 1 Çuval satışı bu alandan
        /// 120 düşer; 12'li Paket biriminin Carpan'ı 12 ise 5 paket satışı
        /// 60 düşer.
        /// </summary>
        public decimal StokMiktari { get; set; }

        public long? OzelKod1Id { get; set; }
        public long? OzelKod2Id { get; set; }

        /// <summary>
        /// Bu stok kartının hangi beden/renk varyant grubuna ait olduğu
        /// (opsiyonel). Karışık beden paket satılan ürünlerde (Pijama vb.)
        /// boş bırakılabilir; tek beden/net varyant takibi istenen
        /// ürünlerde (Tayt standart beden vb.) doldurulur.
        /// </summary>
        public long? VaryantId { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public UrunGrubu UrunGrubu { get; set; }
        public UrunKategorisi UrunKategorisi { get; set; }
        public Marka Marka { get; set; }
        public Birim Birim { get; set; }
        public Birim IkincilBirim { get; set; }
        public OzelKod OzelKod1 { get; set; }
        public OzelKod OzelKod2 { get; set; }
        public Varyant Varyant { get; set; }
    }
}