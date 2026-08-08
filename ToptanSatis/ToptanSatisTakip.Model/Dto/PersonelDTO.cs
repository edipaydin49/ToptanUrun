// =============================================================================
// DOSYA   : PersonelDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Personel kartı veri transfer nesneleri.
//           PersonelS → Düzenleme formu için (Şube/Departman adları join ile)
//           PersonelL → Grid listesi için (özet alanlar)
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Personel düzenleme formu DTO'su.
    /// Şube ve Departman adları join ile PersonelBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class PersonelS : Personel
    {
        /// <summary>Şube adı — join ile doldurulur.</summary>
        public string SubeAdi { get; set; }

        /// <summary>Departman adı — join ile doldurulur.</summary>
        public string DepartmanAdi { get; set; }
    }

    /// <summary>
    /// Personel grid listesi DTO'su.
    /// </summary>
    public class PersonelL : BaseEntity
    {
        public string Adi { get; set; }
        public string Soyadi { get; set; }
        public string TcKimlikNo { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string SubeAdi { get; set; }
        public string DepartmanAdi { get; set; }
        public string Gorevi { get; set; }
        public DateTime IseGirisTarihi { get; set; }
        public DateTime? IstenCikisTarihi { get; set; }
        public decimal Maas { get; set; }
        public string Aciklama { get; set; }
    }
}
