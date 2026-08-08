using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class BankaHareketleri : BaseHareketEntity
    {
        public long BankaHesapId { get; set; }

        /// <summary>
        /// Bu hareketin bağlı olduğu makbuz — Tahsilat/Ödeme/Virman
        /// makbuzlarında dolu, GeriOdemeBilgileriBll.GeriOdemeYap tarafından
        /// oluşturulan hareketlerde ise null (geri ödemenin arkasında gerçek
        /// bir Makbuz kaydı yoktur, bkz. o metodun açıklaması).
        /// </summary>
        public long? MakbuzId { get; set; }

        [Column(TypeName = "money")]
        public decimal IslemTutari { get; set; }

        public MakbuzTuru IslemTuru { get; set; }

        [Column(TypeName = "date")]
        public DateTime IslemTarihi { get; set; }

        public long KullaniciId { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public BankaHesap BankaHesap { get; set; }
        public Makbuz Makbuz { get; set; }
        public Kullanici Kullanici { get; set; }
    }
}
