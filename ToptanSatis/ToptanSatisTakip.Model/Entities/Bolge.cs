using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Müşteri/plasiyer coğrafi bölge kartı.
    /// </summary>
    public class Bolge : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true)]
        public override string Kod { get; set; }

        [Required, StringLength(50), ZorunluAlan("Bölge Adı", "txtBolgeAdi")]
        public string BolgeAdi { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }
    }
}
