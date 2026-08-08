// =============================================================================
// DOSYA   : BankaHareketleriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Banka hareketi veri transfer nesneleri.
//           BankaHareketleriL → Grid listesi için (banka giriş/çıkış hareketleri)
//           KasaHareketleriDTO ile birebir aynı desen — bkz. KasaHareketleriL.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Banka hareketi grid listesi DTO'su.
    /// Insert/Update/Delete flag'leri grid düzenleme için kullanılır.
    /// </summary>
    [NotMapped]
    public class BankaHareketleriL : BankaHareketleri, IBaseHareketEntity
    {
        /// <summary>Banka hesabının adı — join ile doldurulur.</summary>
        public string HesapAdi { get; set; }

        /// <summary>Banka hesabının bağlı olduğu şube Id'si — join ile (BankaHesap.SubeId) doldurulur.</summary>
        public long SubeId { get; set; }

        /// <summary>Banka hesabının bağlı olduğu şube adı — join ile doldurulur.</summary>
        public string SubeAdi { get; set; }

        /// <summary>İlgili makbuz numarası — join ile doldurulur.</summary>
        public string MakbuzNo { get; set; }

        /// <summary>İşlemi yapan kullanıcı adı soyadı — join ile doldurulur.</summary>
        public string KullaniciAdi { get; set; }

        // Grid satır durum flag'leri
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}
