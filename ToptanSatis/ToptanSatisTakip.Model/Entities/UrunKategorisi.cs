using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Ürün alt kategorisi.
    /// Örnek: Tayt → Standart Beden Tayt, Külotlu Çorap
    ///        Pijama → Kısa Kol Pijama, Uzun Kol Pijama
    /// </summary>
    public class UrunKategorisi : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = false)]
        public override string Kod { get; set; }

        [Required, StringLength(50), ZorunluAlan("Kategori Adı", "txtKategoriAdi")]
        public string KategoriAdi { get; set; }

        [ZorunluAlan("Ürün Grubu", "txtUrunGrubu")]
        public long UrunGrubuId { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public UrunGrubu UrunGrubu { get; set; }
    }
}
