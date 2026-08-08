// =============================================================================
// DOSYA   : KasaDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Kasa kartı veri transfer nesneleri.
//           KasaS → Düzenleme formu için (şube ve özel kod adları dahil)
//           KasaL → Grid listesi için (özet alanlar)
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Kasa düzenleme formu DTO'su.
    /// Şube ve özel kod adları join ile KasaBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class KasaS : Kasa
    {
        /// <summary>Kasanın bağlı olduğu şubenin adı — join ile doldurulur.</summary>
        public string SubeAdi { get; set; }

        /// <summary>Özel Kod 1 adı — join ile doldurulur.</summary>
        public string OzelKod1Adi { get; set; }

        /// <summary>Özel Kod 2 adı — join ile doldurulur.</summary>
        public string OzelKod2Adi { get; set; }
    }

    /// <summary>
    /// Kasa grid listesi DTO'su.
    /// Makbuz formunda nakit hesap seçimi için kullanılır.
    /// </summary>
    public class KasaL : BaseEntity
    {
        public string KasaAdi { get; set; }
        public long SubeId { get; set; }
        public string SubeAdi { get; set; }
        public string OzelKod1Adi { get; set; }
        public string OzelKod2Adi { get; set; }
        public string Aciklama { get; set; }
    }
}