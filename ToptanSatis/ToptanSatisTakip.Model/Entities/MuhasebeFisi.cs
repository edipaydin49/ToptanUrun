using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Muhasebe fişi.
    /// 
    /// Satış faturası kesilince OTOMATIK oluşur:
    /// ─────────────────────────────────────────
    /// BORÇ: 120 Alıcılar      → Fatura toplam (KDV dahil)
    /// ALAC: 600 Satışlar      → Fatura net tutar
    /// ALAC: 391 Hesap. KDV    → KDV tutarı
    /// ─────────────────────────────────────────
    /// 
    /// Tahsilat makbuzu kesilince OTOMATIK oluşur:
    /// ─────────────────────────────────────────
    /// BORÇ: 100 Kasa / 102 Banka → Tahsil edilen tutar
    /// ALAC: 120 Alıcılar         → Tahsil edilen tutar
    /// ─────────────────────────────────────────
    /// </summary>
    public class MuhasebeFisi : BaseEntity
    {
        [Index("IX_Kod", IsUnique = false),
         Kod("Fiş No", "txtFisNo"),
         ZorunluAlan("Fiş No", "txtFisNo")]
        public override string Kod { get; set; }

        [Required, StringLength(20), ZorunluAlan("Fiş Türü", "txtFisTuru")]
        public string FisTuru { get; set; } // "SF" Satış Faturası, "TH" Tahsilat, "OD" Ödeme

        [Column(TypeName = "date")]
        public DateTime FisTarihi { get; set; }

        [StringLength(200)]
        public string Aciklama { get; set; }

        public long SubeId { get; set; }
        public long KullaniciId { get; set; }

        /// <summary>Kaynaklandığı belge Id (Fatura, Makbuz vb.)</summary>
        public long? KaynakBelgeId { get; set; }

        /// <summary>
        /// Kaynaklandığı belgenin Kodu (ör. "Satış Faturası Kartı-00001").
        /// MuhasebeOtomasyonBll.YeniFis() buraya doğrudan fatura/makbuz Kod'unu
        /// yazıyor — BaseEntity.Kod ile aynı üst sınır (40) kullanılıyor,
        /// eskiden 20 idi ve daha uzun Kod'larda DbEntityValidationException
        /// fırlatıyordu ("KaynakBelgeNo alanı uzunluğu en fazla 20...").
        /// </summary>
        [StringLength(40)]
        public string KaynakBelgeNo { get; set; }

        // Navigation
        public Sube Sube { get; set; }
        public Kullanici Kullanici { get; set; }

        [InverseProperty("MuhasebeFisi")]
        public ICollection<MuhasebeFisKalemleri> Kalemler { get; set; }
    }
}