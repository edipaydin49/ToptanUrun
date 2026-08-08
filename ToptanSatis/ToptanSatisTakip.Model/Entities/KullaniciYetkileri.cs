using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Kullanıcı + KartTuru bazında CRUD yetkileri — Rol'ün verdiği yetkiyi
    /// KİŞİ ÖZELİNDE ezer (override). Bir kullanıcı için burada bir KartTuru
    /// satırı varsa, YetkiKontrolu bu satırı kullanır ve o kullanıcının
    /// Rol'üne (RolYetkileri) hiç bakmaz; satır yoksa Rol'e düşer (fallback).
    /// Böylece bir şube yöneticisi (örn. Ahmet), yeni eklediği bir kullanıcıya
    /// (örn. Mehmet) yönetici onayına gerek kalmadan ekran bazında (satış
    /// faturası görebilir/ekleyebilir, makbuz düzenleyebilir vb.) ince taneli
    /// yetki verebilir.
    /// 0 = Yetkisiz, 1 = Yetkili
    /// </summary>
    public class KullaniciYetkileri : BaseHareketEntity
    {
        public long KullaniciId { get; set; }
        public KartTuru KartTuru { get; set; }
        public byte Gorebilir { get; set; }
        public byte Ekleyebilir { get; set; }
        public byte Degistirebilir { get; set; }
        public byte Silebilir { get; set; }

        // Navigation
        public Kullanici Kullanici { get; set; }
    }
}
