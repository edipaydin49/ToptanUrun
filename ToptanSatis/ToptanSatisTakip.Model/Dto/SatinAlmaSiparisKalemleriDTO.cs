// =============================================================================
// DOSYA   : SatinAlmaSiparisKalemleriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Satın alma sipariş kalemi veri transfer nesnesi.
//           SatinAlmaSiparisKalemleriS → Grid düzenleme için (Insert/Update/
//           Delete flag'li). Stok adı, kodu ve birimi join ile doldurulur.
// NOT     : SatinAlmaSiparisKalemleri entity'si satış tarafındaki
//           SiparisKalemleri'nden daha sadedir — indirim/KDV/sevk takibi
//           yoktur (yalnızca Miktar × Birim Fiyat = Satır Toplamı).
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Satın alma sipariş kalemi grid düzenleme DTO'su.
    /// SatinAlmaSiparisEditForm üzerindeki kalem tablosunda kullanılır.
    /// </summary>
    [NotMapped]
    public class SatinAlmaSiparisKalemleriS : SatinAlmaSiparisKalemleri, IBaseHareketEntity
    {
        /// <summary>Stok adı — join ile doldurulur.</summary>
        public string StokAdi { get; set; }

        /// <summary>Stok kodu — join ile doldurulur.</summary>
        public string StokKodu { get; set; }

        /// <summary>Birim adı — join ile doldurulur.</summary>
        public string BirimAdi { get; set; }

        /// <summary>Miktar - TeslimEdilen. bkz. SatinAlmaSiparisKalemleriBll.List().</summary>
        public decimal KalanMiktar { get; set; }

        // Grid satır durum flag'leri
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}
