using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Stok varyant tanımı (beden/renk gibi).
    /// Tayt: S-M-L-XL standart beden
    /// Pijama: S-M-L-XL karışık paket
    /// </summary>
    public class Varyant : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = false)]
        public override string Kod { get; set; }

        [Required, StringLength(50), ZorunluAlan("Varyant Adı", "txtVaryantAdi")]
        public string VaryantAdi { get; set; }

        public BedenTuru BedenTuru { get; set; }

        [ZorunluAlan("Ürün Grubu", "txtUrunGrubu")]
        public long UrunGrubuId { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public UrunGrubu UrunGrubu { get; set; }
    }
}
