using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    [NotMapped]
    public class KullaniciS : Kullanici
    {
        public string RolAdi { get; set; }
        public string SubeAdi { get; set; }
    }

    public class KullaniciL : BaseEntity
    {
        public string Adi { get; set; }
        public string Soyadi { get; set; }
        public string Email { get; set; }
        public string RolAdi { get; set; }
        public long? SubeId { get; set; }
        public string SubeAdi { get; set; }
        public string Aciklama { get; set; }
    }
}