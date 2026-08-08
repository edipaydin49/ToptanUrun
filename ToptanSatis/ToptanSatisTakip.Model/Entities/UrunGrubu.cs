using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Ürün ana grupları. Örnek: Tayt, Pijama
    /// </summary>
    public class UrunGrubu : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true)]
        public override string Kod { get; set; }

        [Required, StringLength(50), ZorunluAlan("Ürün Grubu Adı", "txtUrunGrubuAdi")]
        public string UrunGrubuAdi { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        public long? OzelKod1Id { get; set; }
        public long? OzelKod2Id { get; set; }

        // Navigation
        public OzelKod OzelKod1 { get; set; }
        public OzelKod OzelKod2 { get; set; }

        [InverseProperty("UrunGrubu")]
        public ICollection<UrunKategorisi> UrunKategorileri { get; set; }
    }
}
