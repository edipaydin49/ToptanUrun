// =============================================================================
// DOSYA   : KullaniciParametreDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Kullanıcı parametre kartı veri transfer nesnesi.
//           KullaniciParametreS → Düzenleme formu için (join alanları dahil)
//           Her kullanıcının tek parametre kaydı olur.
//           Varsayılan kasa/banka, arayüz renkleri, arka plan resmi içerir.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Kullanıcı parametre düzenleme formu DTO'su.
    /// Varsayılan hesap adları join ile KullaniciParametreBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class KullaniciParametreS : KullaniciParametre
    {
        /// <summary>Varsayılan banka hesabının adı — join ile doldurulur.</summary>
        public string DefaultBankaHesapAdi { get; set; }

        /// <summary>Varsayılan kasa hesabının adı — join ile doldurulur.</summary>
        public string DefaultKasaHesapAdi { get; set; }
    }
}