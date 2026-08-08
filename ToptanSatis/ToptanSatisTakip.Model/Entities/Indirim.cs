using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// İndirim kartı. Belirli müşteri veya ürün gruplarına uygulanır.
    /// Dönem bağımlılığı kaldırıldı.
    /// </summary>
    public class Indirim : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = false)]
        public override string Kod { get; set; }

        [Required, StringLength(50), ZorunluAlan("İndirim Adı", "txtIndirimAdi")]
        public string IndirimAdi { get; set; }

        [ZorunluAlan("İndirim Türü", "txtIndirimTuru")]
        public long IndirimTuruId { get; set; }

        /// <summary>Yüzde indirim oranı. 0 = tutar bazlı indirim.</summary>
        public decimal IndirimOrani { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        public long? OzelKod1Id { get; set; }
        public long? OzelKod2Id { get; set; }

        // Navigation
        public IndirimTuru IndirimTuru { get; set; }
        public OzelKod OzelKod1 { get; set; }
        public OzelKod OzelKod2 { get; set; }

        [InverseProperty("Indirim")]
        public ICollection<IndirimUrunBilgileri> IndirimUrunBilgileri { get; set; }
    }
}