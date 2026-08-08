// =============================================================================
// DOSYA   : MakbuzHareketleriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Makbuz hareketi veri transfer nesnesi.
//           MakbuzHareketleriL → Grid listesi için (tüm belge detayları join ile)
//           Çek/Senet portföy takibinde belgenin hangi aşamada olduğunu gösterir.
//           TakipNo: avukat veya icra takip numarası.
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Makbuz hareketi grid listesi DTO'su.
    /// MakbuzHareketleriBll.List() tarafından doldurulur.
    /// EskiSube/YeniSube: belgenin hangi şubeden hangi şubeye gittiğini gösterir.
    /// </summary>
    [NotMapped]
    public class MakbuzHareketleriL : MakbuzHareketleri, IBaseHareketEntity
    {
        /// <summary>İlgili makbuzun numarası.</summary>
        public string MakbuzNo { get; set; }

        /// <summary>Ödeme belgesine ait müşteri cari adı.</summary>
        public string CariAdi { get; set; }

        /// <summary>Müşteri cari kodu.</summary>
        public string CariKodu { get; set; }

        /// <summary>Makbuzun kesildiği şube adı.</summary>
        public string SubeAdi { get; set; }

        /// <summary>Ödeme türünün adı (Çek, Senet, Havale vb.).</summary>
        public string OdemeTuruAdi { get; set; }

        /// <summary>Ödeme tipi enum değeri.</summary>
        public OdemeTipi OdemeTipi { get; set; }

        /// <summary>Avukat veya icra takip numarası.</summary>
        public string TakipNo { get; set; }

        /// <summary>Ödeme belgesinin giriş tarihi.</summary>
        public DateTime GirisTarihi { get; set; }

        /// <summary>Ödeme belgesinin vadesi.</summary>
        public DateTime Vade { get; set; }

        /// <summary>Ödeme belgesinin toplam tutarı.</summary>
        public decimal Tutar { get; set; }

        /// <summary>İşlem öncesindeki tahsil edilen tutar.</summary>
        public decimal IslemOncesiTutar { get; set; }

        /// <summary>Bu işlemde tahsil edilen tutar.</summary>
        public decimal IslemTutari { get; set; }

        /// <summary>Belgenin mevcut durumu (Portföyde, Tahsilde, Tahsil Edildi vb.).</summary>
        public BelgeDurumu BelgeDurumu { get; set; }

        public string BankaHesapAdi { get; set; }
        public string BankaAdi { get; set; }
        public string BankaSubeAdi { get; set; }
        public string BelgeNo { get; set; }
        public string HesapNo { get; set; }
        public string AsilBorclu { get; set; }
        public string Ciranta { get; set; }

        /// <summary>İşlem tarihi (makbuz tarihinden gelir).</summary>
        public DateTime IslemTarihi { get; set; }

        /// <summary>İşlemi yapan kullanıcının adı soyadı.</summary>
        public string KullaniciAdi { get; set; }

        /// <summary>Belge üzerindeki son hareket Id'si.</summary>
        public long? SonHareketId { get; set; }

        /// <summary>Son hareketin tarihi.</summary>
        public DateTime? SonHareketTarihi { get; set; }

        /// <summary>Son işlemin yapıldığı yer (kasa/banka/cari adı).</summary>
        public string SonIslemYeri { get; set; }

        // Grid satır durum flag'leri
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}