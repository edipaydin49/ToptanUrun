// =============================================================================
// DOSYA   : SiparisKalemleriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Sipariş kalemi veri transfer nesnesi.
//           SiparisKalemleriS → Grid düzenleme için (Insert/Update/Delete flag'li)
//           Stok adı, kodu ve birimi join ile doldurulur.
//           KalanMiktar = Miktar - SevkEdilen (kısmi sevk takibi için).
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Sipariş kalemi grid düzenleme DTO'su.
    /// SiparisBll formu üzerindeki kalem tablosunda kullanılır.
    /// </summary>
    [NotMapped]
    public class SiparisKalemleriS : SiparisKalemleri, IBaseHareketEntity
    {
        /// <summary>Stok adı — join ile doldurulur.</summary>
        public string StokAdi { get; set; }

        /// <summary>Stok kodu — join ile doldurulur.</summary>
        public string StokKodu { get; set; }

        /// <summary>Birim adı — join ile doldurulur.</summary>
        public string BirimAdi { get; set; }

        /// <summary>
        /// Kalan sevk miktarı = Miktar - SevkEdilen.
        /// Hangi miktarın henüz sevk edilmediğini gösterir.
        /// </summary>
        public decimal KalanMiktar { get; set; }

        // Grid satır durum flag'leri
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}