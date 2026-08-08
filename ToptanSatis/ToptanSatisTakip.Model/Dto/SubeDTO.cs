// =============================================================================
// DOSYA   : SubeDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Şube kartı veri transfer nesneleri.
//           SubeS → SubeEditForm için — Sube entity'sinden miras alır.
//                   IlAdi ve IlceAdi JOIN ile doldurulur.
//           SubeL → SubeListForm grid için — özet alanlar + IlAdi + IlceAdi.
// DEĞİŞİKLİK: Sehir kaldırıldı — İl ve İlçe seçimi ile değiştirildi.
//             SiraNo eklendi — SubeBll.List() OrderBy için gerekli.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Şube düzenleme formu DTO'su.
    /// Sube entity'sinden miras alır + IlAdi + IlceAdi JOIN alanları.
    /// SubeBll.Single() bu tipi döndürür.
    /// NesneyiKontrollereBagla'da (SubeS) cast ile kullanılır.
    /// </summary>
    [NotMapped]
    public class SubeS : Sube
    {
        /// <summary>Bağlı ilin adı — JOIN ile Il tablosundan gelir.</summary>
        public string IlAdi { get; set; }

        /// <summary>Bağlı ilçenin adı — JOIN ile Ilce tablosundan gelir.</summary>
        public string IlceAdi { get; set; }
    }

    /// <summary>
    /// Şube grid listesi DTO'su.
    /// IlAdi ve IlceAdi JOIN ile doldurulur — grid kolonlarında görünür.
    /// Logo byte[] hariç tutulur (performans).
    /// SiraNo — SubeBll.List() OrderBy sıralaması için gerekli.
    /// </summary>
    public class SubeL : BaseEntity
    {
        /// <summary>Şube adı — grid ve MyButtonEdit.EditValue için.</summary>
        public string SubeAdi { get; set; }

        /// <summary>Bağlı ilin adı — JOIN ile Il tablosundan gelir, grid kolonunda görünür.</summary>
        public string IlAdi { get; set; }

        /// <summary>Bağlı ilçenin adı — JOIN ile Ilce tablosundan gelir, grid kolonunda görünür.</summary>
        public string IlceAdi { get; set; }

        /// <summary>Telefon numarası — grid kolonunda görünür.</summary>
        public string Telefon { get; set; }

        /// <summary>Açık adres — grid kolonunda görünür.</summary>
        public string Adres { get; set; }

        /// <summary>IBAN numarası — grid kolonunda görünür.</summary>
        public string IbanNo { get; set; }

        /// <summary>Şube grup adı — grid kolonunda görünür.</summary>
        public string GrupAdi { get; set; }

        /// <summary>Listede gösterim sırası — SubeBll.List() OrderBy için kullanılır.</summary>
        public int? SiraNo { get; set; }

        /// <summary>Aktif/pasif durumu — grid kolonunda görünür.</summary>
        public bool Durum { get; set; }
    }
}