using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    [NotMapped] public class BirimS : Birim { }

    public class BirimL : BaseEntity
    {
        public string BirimAdi { get; set; }
        public BirimTuru BirimTuru { get; set; }
        public decimal Carpan { get; set; }
        public string Aciklama { get; set; }
    }
}