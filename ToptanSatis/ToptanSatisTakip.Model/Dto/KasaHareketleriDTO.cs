// =============================================================================
// DOSYA   : KasaHareketleriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Kasa hareketi veri transfer nesneleri.
//           KasaHareketleriL → Grid listesi için (kasa giriş/çıkış hareketleri)
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Kasa hareketi grid listesi DTO'su.
    /// Insert/Update/Delete flag'leri grid düzenleme için kullanılır.
    /// </summary>
    [NotMapped]
    public class KasaHareketleriL : KasaHareketleri, IBaseHareketEntity
    {
        /// <summary>Kasanın adı — join ile doldurulur.</summary>
        public string KasaAdi { get; set; }

        /// <summary>Kasanın bağlı olduğu şube Id'si — join ile (Kasa.SubeId) doldurulur.</summary>
        public long SubeId { get; set; }

        /// <summary>Kasanın bağlı olduğu şube adı — join ile doldurulur.</summary>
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