// =============================================================================
// DOSYA   : SatinAlmaFaturaKalemleriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Satın alma faturası kalemi veri transfer nesnesi.
//           SatinAlmaFaturaKalemleriS → Grid düzenleme için (Insert/Update/
//           Delete flag'li). Stok adı, kodu ve birimi join ile doldurulur.
// NOT     : SatinAlmaFaturaKalemleri entity'sinde satır bazlı indirim yoktur
//           ve KdvSekli satırda değil, SatinAlmaFatura başlığında tutulur —
//           satış tarafındaki SatisFaturaKalemleri'nden bu yönüyle farklıdır.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Satın alma faturası kalemi grid düzenleme DTO'su.
    /// SatinAlmaFaturaEditForm üzerindeki kalem tablosunda kullanılır.
    /// </summary>
    [NotMapped]
    public class SatinAlmaFaturaKalemleriS : SatinAlmaFaturaKalemleri, IBaseHareketEntity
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
