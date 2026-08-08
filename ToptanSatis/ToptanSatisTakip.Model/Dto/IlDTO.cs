// =============================================================================
// DOSYA   : IlDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Il entity'si için Liste (IlL) ve Düzenleme (IlS) DTO sınıfları.
//           IlL  → IlListForm grid kolonlarına bağlanır.
//           IlS  → IlEditForm'da Single() sonucu olarak gelir.
//                  Il entity'sinin tüm alanlarını taşır (miras).
// KURAL   : ShowDialogListForm() her zaman IlL döndürür — Il entity'si değil.
//           SecimYap içinde: ((IlL)entity).IlAdi şeklinde cast yapılmalıdır.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// IlEditForm için düzenleme DTO'su.
    /// Il entity'sinden miras alır — tüm alanlar kullanılabilir.
    /// [NotMapped] ile EF migration'dan hariç tutulur.
    /// </summary>
    [NotMapped]
    public class IlS : Il { }

    /// <summary>
    /// IlListForm grid görünümü için liste DTO'su.
    /// Yalnızca grid kolonlarında gösterilecek alanlar içerir.
    /// BLL.List() metodundan döner; SecimYap içinde bu tipe cast edilir.
    /// </summary>
    public class IlL : BaseEntity
    {
        /// <summary>İl adı — grid kolonunda ve MyButtonEdit.EditValue olarak görünür.</summary>
        public string IlAdi { get; set; }

        /// <summary>Araç plaka kodu — grid kolonunda görünür.</summary>
        public string PlakKodu { get; set; }
    }
}