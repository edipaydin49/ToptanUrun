using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Müşteriye geri ödeme (iade) kaydı.
    /// Fazla tahsilat veya iade faturası durumunda kullanılır.
    /// </summary>
    public class GeriOdemeBilgileri : BaseHareketEntity
    {
        public long FaturaId { get; set; }

        [Column(TypeName = "date")]
        public DateTime Tarih { get; set; }

        public MakbuzHesapTuru HesapTuru { get; set; }

        public long? BankaHesapId { get; set; }
        public long? KasaId { get; set; }

        [Column(TypeName = "money")]
        public decimal Tutar { get; set; }

        [StringLength(200)]
        public string Aciklama { get; set; }

        // Navigation
        public SatisFatura Fatura { get; set; }
        public BankaHesap BankaHesap { get; set; }
        public Kasa Kasa { get; set; }
    }
}