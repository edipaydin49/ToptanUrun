// =============================================================================
// DOSYA   : IrsaliyeKalemleriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : İrsaliye kalemi veri transfer nesnesi.
//           IrsaliyeKalemleriS → Grid düzenleme için (Insert/Update/Delete flag'li)
//           IptalEdildi alanı kısmi iade irsaliyesi takibi için kullanılır.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// İrsaliye kalemi grid düzenleme DTO'su.
    /// İrsaliyeBll formu üzerindeki kalem tablosunda kullanılır.
    /// </summary>
    [NotMapped]
    public class IrsaliyeKalemleriS : IrsaliyeKalemleri, IBaseHareketEntity
    {
        /// <summary>Stok adı — join ile doldurulur.</summary>
        public string StokAdi { get; set; }

        /// <summary>Stok kodu — join ile doldurulur.</summary>
        public string StokKodu { get; set; }

        /// <summary>Birim adı — join ile doldurulur.</summary>
        public string BirimAdi { get; set; }

        // Grid satır durum flag'leri
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}