using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Stok giriş/çıkış hareketleri.
    /// Her fatura, irsaliye, sayım işlemi buraya yansır.
    /// </summary>
    public class StokHareketleri : BaseHareketEntity
    {
        public long StokId { get; set; }
        public long SubeId { get; set; }

        /// <summary>
        /// Hareketin gerçekleştiği depo — depo bazlı stok takibi için.
        /// Nullable: eski kayıtlar ve depo kullanmayan işlemler için null olabilir.
        /// Depo Bazlı Stok Raporu bu alan üzerinden hesaplanır.
        /// </summary>
        public long? DepoId { get; set; }

        public StokHareketTuru HareketTuru { get; set; }

        [Column(TypeName = "date")]
        public DateTime HareketTarihi { get; set; }

        /// <summary>+ Giriş, - Çıkış</summary>
        public decimal Miktar { get; set; }

        public long BirimId { get; set; }

        [Column(TypeName = "money")]
        public decimal BirimMaliyet { get; set; }

        /// <summary>Kaynak belge Id (Fatura/İrsaliye/Sayım vb.)</summary>
        public long? KaynakBelgeId { get; set; }

        // 20'den 40'a çıkarıldı — MuhasebeFisi.KaynakBelgeNo'da aynı 20 karakter
        // sınırı, "Satış Faturası Kartı-00001" gibi Kod değerleriyle
        // DbEntityValidationException'a yol açmıştı (bkz. MuhasebeFisi.cs).
        [StringLength(40)]
        public string KaynakBelgeNo { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        public long KullaniciId { get; set; }

        // Navigation
        public Stok Stok { get; set; }
        public Sube Sube { get; set; }

        /// <summary>Depo navigation — DepoId FK üzerinden.</summary>
        [ForeignKey("DepoId")]
        public Depo Depo { get; set; }
        public Birim Birim { get; set; }
        public Kullanici Kullanici { get; set; }
    }
}