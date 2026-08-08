using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class Rol : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true),
         Kod("Rol Kodu", "txtKod"),
         ZorunluAlan("Rol Kodu", "txtKod")]
        public override string Kod { get; set; }

        [Required, StringLength(50), ZorunluAlan("Rol Adı", "txtRolAdi")]
        public string RolAdi { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }
    }
}
