using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Fatura bazlı ödeme belgesi (çek, senet, havale vb.)
    /// TahakkukId → FaturaId olarak değiştirildi.
    /// </summary>
    public class OdemeBilgileri : BaseHareketEntity
    {
        public long FaturaId { get; set; }
        public long OdemeTuruId { get; set; }
        public OdemeTipi OdemeTipi { get; set; }

        /// <summary>Faturanın kaçıncı taksidi — tek seferlik ödemede 1.</summary>
        public int TaksitNo { get; set; }

        public long? BankaHesapId { get; set; }
        public long? BankaId { get; set; }
        public long? BankaSubeId { get; set; }

        public byte BlokeGunSayisi { get; set; }

        [Column(TypeName = "date")]
        public DateTime GirisTarihi { get; set; }

        [Column(TypeName = "date")]
        public DateTime Vade { get; set; }

        [Column(TypeName = "date")]
        public DateTime HesabaGecisTarihi { get; set; }

        [Column(TypeName = "money")]
        public decimal Tutar { get; set; }

        [StringLength(20)]
        public string TakipNo { get; set; }

        [StringLength(20)]
        public string BelgeNo { get; set; }

        [StringLength(20)]
        public string HesapNo { get; set; }

        [StringLength(50)]
        public string AsilBorclu { get; set; }

        [StringLength(50)]
        public string Ciranta { get; set; }

        [StringLength(50)]
        public string TutarYazi { get; set; }

        [StringLength(50)]
        public string VadeYazi { get; set; }

        [StringLength(250)]
        public string Aciklama { get; set; }

        // Navigation
        public SatisFatura Fatura { get; set; }
        public OdemeTuru OdemeTuru { get; set; }
        public BankaHesap BankaHesap { get; set; }
        public Banka Banka { get; set; }
        public BankaSube BankaSube { get; set; }
        public ICollection<MakbuzHareketleri> MakbuzHareketleri { get; set; }
    }
}