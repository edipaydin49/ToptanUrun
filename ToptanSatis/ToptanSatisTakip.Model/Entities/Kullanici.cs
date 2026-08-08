using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class Kullanici : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true),
         Kod("Kullanıcı Adı", "txtKullaniciAdi"),
         ZorunluAlan("Kullanıcı Adı", "txtKullaniciAdi")]
        public override string Kod { get; set; }

        [Required, StringLength(30), ZorunluAlan("Adı", "txtAdi")]
        public string Adi { get; set; }

        [Required, StringLength(30), ZorunluAlan("Soyadı", "txtSoyadi")]
        public string Soyadi { get; set; }

        [Required, StringLength(50), ZorunluAlan("Email", "txtEmail")]
        public string Email { get; set; }

        [StringLength(32)]
        public string Sifre { get; set; }

        [StringLength(32)]
        public string GizliKelime { get; set; }

        [ZorunluAlan("Rol", "txtRol")]
        public long RolId { get; set; }

        /// <summary>
        /// Kullanıcının atandığı şube — null ise TÜM şubelerin verisini görebilir
        /// (yönetici). Değer atanmışsa, işlem ekranlarında (Sipariş/İrsaliye/
        /// Fatura/Makbuz/Kasa Hareketleri/Cari Hareketleri) sadece bu şubeye ait
        /// kayıtlar listelenir — bkz. OturumBilgisi.SubeId.
        /// </summary>
        public long? SubeId { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public Rol Rol { get; set; }
        public Sube Sube { get; set; }
    }
}
