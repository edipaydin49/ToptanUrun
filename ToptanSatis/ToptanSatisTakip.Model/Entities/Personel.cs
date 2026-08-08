// =============================================================================
// DOSYA   : Personel.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Personel/İK ana kartı. Şirket çalışanlarının kimlik, iletişim,
//           şube/departman ataması, işe giriş-çıkış tarihleri ve maaş
//           bilgisini tutar.
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class Personel : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true)]
        public override string Kod { get; set; }

        [Required, StringLength(30), ZorunluAlan("Adı", "txtAdi")]
        public string Adi { get; set; }

        [Required, StringLength(30), ZorunluAlan("Soyadı", "txtSoyadi")]
        public string Soyadi { get; set; }

        [StringLength(11)]
        public string TcKimlikNo { get; set; }

        [StringLength(50)]
        public string Telefon { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [ZorunluAlan("Şube", "txtSube")]
        public long SubeId { get; set; }

        [ZorunluAlan("Departman", "txtDepartman")]
        public long DepartmanId { get; set; }

        [StringLength(50)]
        public string Gorevi { get; set; }

        [Column(TypeName = "date"), ZorunluAlan("İşe Giriş Tarihi", "txtIseGirisTarihi")]
        public DateTime IseGirisTarihi { get; set; }

        [Column(TypeName = "date")]
        public DateTime? IstenCikisTarihi { get; set; }

        [Column(TypeName = "money")]
        public decimal Maas { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public Sube Sube { get; set; }
        public Departman Departman { get; set; }
    }
}
