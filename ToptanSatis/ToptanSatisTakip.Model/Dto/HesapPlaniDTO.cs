// =============================================================================
// DOSYA   : HesapPlaniDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Hesap planı kartı veri transfer nesneleri.
//           HesapPlaniS → Düzenleme formu — HesapPlani entity'sinden miras alır.
//                         UstHesapAdi ve UstHesapKodu JOIN ile doldurulur.
//           HesapPlaniL → Grid listesi — özet alanlar + üst hesap bilgileri.
// KURAL   : NesneyiKontrollereBagla'da (HesapPlaniS) cast yapılır.
//           txtUstHesap.EditValue = $"{UstHesapKodu} - {UstHesapAdi}" formatında.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Hesap planı düzenleme formu DTO'su.
    /// HesapPlani entity'sinden miras alır.
    /// UstHesapAdi ve UstHesapKodu JOIN ile HesapPlaniBll.Single()'dan doldurulur.
    /// </summary>
    [NotMapped]
    public class HesapPlaniS : HesapPlani
    {
        /// <summary>Üst hesabın adı — JOIN ile doldurulur. Ana hesap ise null.</summary>
        public string UstHesapAdi { get; set; }

        /// <summary>Üst hesabın kodu — txtUstHesap gösterimi için gerekli.</summary>
        public string UstHesapKodu { get; set; }
    }

    /// <summary>
    /// Hesap planı grid listesi DTO'su.
    /// Hesap koduna göre sıralanır (100, 102, 120 ...).
    /// UstHesapKodu ve UstHesapAdi grid kolonlarında görünür.
    /// </summary>
    public class HesapPlaniL : BaseEntity
    {
        /// <summary>Hesap adı — grid kolonunda ve txtUstHesap.EditValue için.</summary>
        public string HesapAdi { get; set; }

        /// <summary>Hesap tipi — "B" (Borç) veya "A" (Alacak).</summary>
        public string HesapTipi { get; set; }

        /// <summary>Üst hesabın kodu — grid kolonunda görünür.</summary>
        public string UstHesapKodu { get; set; }

        /// <summary>Üst hesabın adı — grid kolonunda görünür.</summary>
        public string UstHesapAdi { get; set; }

        /// <summary>Açıklama.</summary>
        public string Aciklama { get; set; }

        /// <summary>Aktif/pasif durumu.</summary>
        public bool Durum { get; set; }
    }
}