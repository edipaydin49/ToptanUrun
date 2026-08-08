using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    [NotMapped]
    public class IndirimTuruS : IndirimTuru
    {
    }

    public class IndirimTuruL : BaseEntity
    {
        public string IndirimTuruAdi { get; set; }
        public string Aciklama { get; set; }
    }
}