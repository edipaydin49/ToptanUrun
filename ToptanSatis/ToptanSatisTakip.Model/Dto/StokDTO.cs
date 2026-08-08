using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    [NotMapped]
    public class StokS : Stok
    {
        public string UrunGrubuAdi { get; set; }
        public string UrunKategorisiAdi { get; set; }
        public string MarkaAdi { get; set; }
        public string BirimAdi { get; set; }
        public string IkincilBirimAdi { get; set; }
        public string OzelKod1Adi { get; set; }
        public string OzelKod2Adi { get; set; }
        public string VaryantAdi { get; set; }

        /// <summary>
        /// Mevcut stok miktarı — Stok.StokMiktari (StokS, Stok'tan türediği için
        /// zaten kendi StokMiktari alanını taşır) ile AYNI değeri gösterir;
        /// geriye dönük uyumluluk için ayrı bir alan olarak korunur.
        /// </summary>
        public decimal MevcutMiktar { get; set; }
    }

    public class StokL : BaseEntity
    {
        public string StokAdi { get; set; }
        public string UrunGrubuAdi { get; set; }
        public string UrunKategorisiAdi { get; set; }
        public string MarkaAdi { get; set; }
        public string BirimAdi { get; set; }
        public string VaryantAdi { get; set; }
        public UrunTuru UrunTuru { get; set; }
        public PaketlemeTuru PaketlemeTuru { get; set; }
        public int PaketAdedi { get; set; }
        public int CuvaldakiPaketAdedi { get; set; }
        public decimal AlisFiyati { get; set; }
        public decimal SatisFiyati { get; set; }
        public KdvSekli KdvSekli { get; set; }
        public byte KdvOrani { get; set; }
        public string Barkod { get; set; }
        public string OzelKod1Adi { get; set; }
        public string OzelKod2Adi { get; set; }
        public string Aciklama { get; set; }

        /// <summary>Kritik stok seviyesi — Azalan Malzemeler Raporu ve grid uyarısı için.</summary>
        public decimal KritikStokMiktari { get; set; }

        /// <summary>Aktif/pasif durumu — grid kolonunda görünür.</summary>
        public bool Durum { get; set; }

        /// <summary>
        /// Mevcut stok miktarı — Stok.StokMiktari kolonundan doğrudan doldurulur
        /// (StokBll.List() içinde). Satış/sevkiyat/stok hareketi kaydedildikçe
        /// bu kaynak alan otomatik güncellenir.
        /// </summary>
        public decimal MevcutMiktar { get; set; }
    }

    /// <summary>
    /// Sipariş Önerisi (reorder point) ekranı satır DTO'su — StokBll.
    /// SiparisOnerileri() tarafından üretilir. BaseEntity'den türer ki
    /// SelectRowFunctions (grid çoklu satır seçimi) çalışabilsin; Id burada
    /// StokId'yi taşır.
    /// </summary>
    public class StokSiparisOnerisiL : BaseEntity
    {
        public string StokAdi { get; set; }
        public long BirimId { get; set; }
        public string BirimAdi { get; set; }

        /// <summary>Stok.StokMiktari — güncel mevcut miktar.</summary>
        public decimal MevcutMiktar { get; set; }

        /// <summary>Stok.KritikStokMiktari — bu seviyenin altına düşünce listelenir.</summary>
        public decimal KritikStokMiktari { get; set; }

        /// <summary>Son 30 günde StokHareketleri üzerinden gerçekleşen toplam çıkış (mutlak).</summary>
        public decimal Son30GunTuketim { get; set; }

        /// <summary>
        /// Önerilen sipariş miktarı — basit hedef-stok-seviyesi kuralı:
        /// hedef = KritikStokMiktari x 2 (güvenlik stoğu çarpanı),
        /// öneri = hedef - MevcutMiktar (en az KritikStokMiktari kadar).
        /// Gerçek talep tahmini/tedarik süresi hesaba katılmaz — basit bir
        /// başlangıç noktasıdır, kullanıcı sipariş oluşturulduktan sonra
        /// SatinAlmaSiparisEditForm üzerinden miktarı dilediği gibi değiştirebilir.
        /// </summary>
        public decimal OnerilenSiparisMiktari { get; set; }

        public decimal AlisFiyati { get; set; }
    }
}