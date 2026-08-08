// =============================================================================
// DOSYA   : Departman.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Personel/İK departman (bölüm) tanım kartı. Örn: Satış, Muhasebe,
//           Depo, İnsan Kaynakları. Personel entity'si bu karta bağlanır.
// =============================================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class Departman : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true)]
        public override string Kod { get; set; }

        [Required, StringLength(50), ZorunluAlan("Departman Adı", "txtDepartmanAdi")]
        public string DepartmanAdi { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }
    }
}
