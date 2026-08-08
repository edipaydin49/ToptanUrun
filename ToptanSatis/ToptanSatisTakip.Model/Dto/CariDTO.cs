// =============================================================================
// DOSYA   : CariDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Cari kartı veri transfer nesneleri.
//           CariS → Düzenleme formu için (tüm alanlar, join ile dolan adlar)
//           CariL → Grid listesi için (özet alanlar)
// NOT     : Tek tabloda müşteri, tedarikçi ve acente tutulur.
//           CariTuru alanı ile ayrım yapılır.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Cari düzenleme formu DTO'su.
    /// Plasiyer, bölge ve özel kod adları join ile CariBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class CariS : Cari
    {
        /// <summary>Plasiyerin adı soyadı — join ile doldurulur.</summary>
        public string PlasiyerAdi { get; set; }

        /// <summary>Bölge adı — join ile doldurulur.</summary>
        public string BolgeAdi { get; set; }

        /// <summary>Özel Kod 1 adı — join ile doldurulur.</summary>
        public string OzelKod1Adi { get; set; }

        /// <summary>Özel Kod 2 adı — join ile doldurulur.</summary>
        public string OzelKod2Adi { get; set; }

        /// <summary>Bağlı ilin adı — JOIN ile Il tablosundan gelir.</summary>
        public string IlAdi { get; set; }

        /// <summary>Bağlı ilçenin adı — JOIN ile Ilce tablosundan gelir.</summary>
        public string IlceAdi { get; set; }
    }

    /// <summary>
    /// Cari grid listesi DTO'su.
    /// Sipariş, fatura ve makbuz formlarında cari seçimi için kullanılır.
    /// </summary>
    public class CariL : BaseEntity
    {
        public string CariAdi { get; set; }

        /// <summary>Müşteri, tedarikçi veya her ikisi.</summary>
        public CariTuru CariTuru { get; set; }

        public string TcKimlikNo { get; set; }
        public string VergiNo { get; set; }
        public string Telefon1 { get; set; }
        public string Telefon2 { get; set; }
        public string Telefon3 { get; set; }
        public string Telefon4 { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Web { get; set; }
        public string Adres { get; set; }
        public string Sehir { get; set; }

        /// <summary>Bağlı ilin adı — grid kolonunda görünür.</summary>
        public string IlAdi { get; set; }

        /// <summary>Bağlı ilçenin adı — grid kolonunda görünür.</summary>
        public string IlceAdi { get; set; }

        /// <summary>Müşteri kredi limiti. 0 = limitsiz.</summary>
        public decimal KrediLimiti { get; set; }

        public string PlasiyerAdi { get; set; }
        public string BolgeAdi { get; set; }
        public string OzelKod1Adi { get; set; }
        public string OzelKod2Adi { get; set; }
        public string Aciklama { get; set; }

        /// <summary>Aktif/pasif durumu — grid kolonunda görünür.</summary>
        public bool Durum { get; set; }
    }
}