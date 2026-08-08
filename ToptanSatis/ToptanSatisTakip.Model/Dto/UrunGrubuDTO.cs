// =============================================================================
// DOSYA   : UrunGrubuDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Ürün grubu kartı veri transfer nesneleri.
//           UrunGrubuS → Düzenleme formu için — UrunGrubu entity'sinden miras alır.
//                         OzelKod1Adi ve OzelKod2Adi JOIN ile doldurulur.
//           UrunGrubuL → Grid listesi için — OzelKod1Adi, OzelKod2Adi, Durum dahil.
// KURAL   : UrunGrubuEditForm'da NesneyiKontrollereBagla'da (UrunGrubuS) cast yapılır.
//           txtOzelKod1.EditValue = e.OzelKod1Adi  (navigation değil, JOIN alanı)
//           txtOzelKod2.EditValue = e.OzelKod2Adi  (navigation değil, JOIN alanı)
// DEĞİŞİKLİK: UrunGrubuL'e Durum alanı eklendi (grid'de görünmesi için).
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Ürün grubu düzenleme formu DTO'su.
    /// UrunGrubu entity'sinden miras alır + OzelKod1Adi + OzelKod2Adi JOIN alanları.
    /// UrunGrubuBll.Single() bu tipi döndürür.
    /// NesneyiKontrollereBagla'da (UrunGrubuS) cast ile kullanılır.
    /// </summary>
    [NotMapped]
    public class UrunGrubuS : UrunGrubu
    {
        /// <summary>Özel Kod 1'in adı — JOIN ile OzelKod tablosundan gelir.</summary>
        public string OzelKod1Adi { get; set; }

        /// <summary>Özel Kod 2'nin adı — JOIN ile OzelKod tablosundan gelir.</summary>
        public string OzelKod2Adi { get; set; }
    }

    /// <summary>
    /// Ürün grubu grid listesi DTO'su.
    /// OzelKod1Adi ve OzelKod2Adi JOIN ile OzelKod tablosundan getirilir.
    /// Durum alanı dahil edildi — grid'de aktif/pasif durumu görünür.
    /// UrunGrubuListForm grid kolonlarına bağlanır.
    /// </summary>
    public class UrunGrubuL : BaseEntity
    {
        /// <summary>Ürün grubu adı — grid ve MyButtonEdit.EditValue için.</summary>
        public string UrunGrubuAdi { get; set; }

        /// <summary>Özel Kod 1 adı — JOIN ile OzelKod tablosundan gelir, grid kolonunda görünür.</summary>
        public string OzelKod1Adi { get; set; }

        /// <summary>Özel Kod 2 adı — JOIN ile OzelKod tablosundan gelir, grid kolonunda görünür.</summary>
        public string OzelKod2Adi { get; set; }

        /// <summary>Açıklama alanı.</summary>
        public string Aciklama { get; set; }

        /// <summary>Aktif/pasif durumu — grid kolonunda görünür.</summary>
        public bool Durum { get; set; }
    }
}