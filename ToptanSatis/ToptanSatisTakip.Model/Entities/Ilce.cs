// =============================================================================
// DOSYA   : Ilce.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Türkiye ilçe bilgilerini saklar.
//           Her ilçe bir ile bağlıdır (IlId FK).
//           Şube adres seçiminde, il seçildikten sonra
//           o ile ait ilçeler IlceListForm'da listelenir.
//           BaseEntity'den türer — Durum alanı YOKTUR.
// BAĞIMLI : Il (FK: IlId)
// =============================================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Türkiye ilçe kartı.
    /// Bir ile (Il) bağlıdır. İlçe seçimi her zaman il seçimi sonrası yapılır.
    /// </summary>
    public class Ilce : BaseEntity
    {
        /// <summary>Bağlı olduğu ilin Id'si — zorunlu FK.</summary>
        [ZorunluAlan("İl", "txtIl")]
        public long IlId { get; set; }

        /// <summary>İlçe adı — zorunlu alan, max 50 karakter.</summary>
        [Required, StringLength(50), ZorunluAlan("İlçe Adı", "txtIlceAdi")]
        public string IlceAdi { get; set; }

        // ── Navigation Properties ────────────────────────────────────────────

        /// <summary>Bağlı il nesnesi — IlId FK'sından navigate eder.</summary>
        [ForeignKey("IlId")]
        public Il Il { get; set; }
    }
}