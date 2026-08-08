// =============================================================================
// DOSYA   : Il.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Türkiye il bilgilerini saklar.
//           Şube, İlçe ve diğer adres bağlantıları bu entity'ye referans verir.
//           BaseEntity'den türer — Durum alanı YOKTUR.
// BAĞIMLI : Ilce (navigation), Sube (adres FK)
// =============================================================================

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Türkiye il kartı.
    /// Plaka kodu ve il adı tutulur.
    /// Şube adres seçiminde IlListForm üzerinden seçilir.
    /// </summary>
    public class Il : BaseEntity
    {
        /// <summary>İl adı — zorunlu alan, max 50 karakter.</summary>
        [Required, StringLength(50), ZorunluAlan("İl Adı", "txtIlAdi")]
        public string IlAdi { get; set; }

        /// <summary>Araç plaka kodu — örn: "34" (İstanbul), "06" (Ankara).</summary>
        [StringLength(5)]
        public string PlakKodu { get; set; }

        // ── Navigation Properties ────────────────────────────────────────────

        /// <summary>Bu ile bağlı ilçelerin listesi.</summary>
        [InverseProperty("Il")]
        public ICollection<Ilce> Ilceler { get; set; }
    }
}