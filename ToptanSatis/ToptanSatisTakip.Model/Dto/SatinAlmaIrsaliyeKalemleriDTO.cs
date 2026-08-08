// =============================================================================
// DOSYA   : SatinAlmaIrsaliyeKalemleriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Satın alma irsaliyesi kalemi veri transfer nesnesi.
//           SatinAlmaIrsaliyeKalemleriS → Grid düzenleme için (Insert/Update/
//           Delete flag'li). Stok adı, kodu ve birimi join ile doldurulur.
// NOT     : SatinAlmaIrsaliyeKalemleri entity'si satıştaki IrsaliyeKalemleri'nden
//           daha sadedir — SatirNo/IptalEdildi yoktur (salt mal giriş belgesi).
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Satın alma irsaliyesi kalemi grid düzenleme DTO'su.
    /// SatinAlmaIrsaliyeEditForm üzerindeki kalem tablosunda kullanılır.
    /// </summary>
    [NotMapped]
    public class SatinAlmaIrsaliyeKalemleriS : SatinAlmaIrsaliyeKalemleri, IBaseHareketEntity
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
