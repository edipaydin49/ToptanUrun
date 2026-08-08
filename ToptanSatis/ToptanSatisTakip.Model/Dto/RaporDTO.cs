// =============================================================================
// DOSYA   : RaporDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Rapor kartı veri transfer nesneleri.
//           RaporL → Grid listesi için (Dosya alanı dahil edilmez - büyük binary)
// NOT     : Rapor şablonu (byte[]) sadece Single() ile yüklenir, listede gösterilmez.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Rapor grid listesi DTO'su.
    /// DevExpress XtraReport şablonlarını listeler.
    /// Şablon dosyası (byte[]) performans nedeniyle liste DTO'suna dahil edilmez.
    /// </summary>
    public class RaporL : BaseEntity
    {
        /// <summary>Raporun adı — listede ve seçim kutusunda gösterilir.</summary>
        public string RaporAdi { get; set; }

        /// <summary>Raporun açıklaması.</summary>
        public string Aciklama { get; set; }
    }
}