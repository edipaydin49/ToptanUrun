using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    [NotMapped]
    public class VaryantS : Varyant
    {
        public string UrunGrubuAdi { get; set; }
    }

    public class VaryantL : BaseEntity
    {
        public string VaryantAdi { get; set; }
        public BedenTuru BedenTuru { get; set; }
        public string UrunGrubuAdi { get; set; }
        public string Aciklama { get; set; }
    }
}