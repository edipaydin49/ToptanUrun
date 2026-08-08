using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    [NotMapped]
    public class UrunKategorisiS : UrunKategorisi
    {
        public string UrunGrubuAdi { get; set; }
    }

    public class UrunKategorisiL : BaseEntity
    {
        public string KategoriAdi { get; set; }
        public string UrunGrubuAdi { get; set; }
        public string Aciklama { get; set; }
    }
}