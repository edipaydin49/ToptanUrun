// =============================================================================
// DOSYA   : IlceDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Ilce entity'si için Liste (IlceL) ve Düzenleme (IlceS) DTO sınıfları.
//           IlceL → IlceListForm grid kolonlarına bağlanır.
//                   IlAdi alanı JOIN ile Il tablosundan getirilir.
//           IlceS → IlceEditForm'da Single() sonucu olarak gelir.
// KURAL   : ShowDialogListForm() IlceL döndürür.
//           SecimYap içinde: ((IlceL)entity).IlceAdi cast kullanılır.
//           IlId alanı SubeEditForm'da ilçe filtrelemesinde kullanılır.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// IlceEditForm için düzenleme DTO'su.
    /// Ilce entity'sinden miras alır.
    /// [NotMapped] ile EF migration'dan hariç tutulur.
    /// </summary>
    [NotMapped]
    public class IlceS : Ilce
    {
        /// <summary>Bağlı ilin adı — join ile doldurulur, IlceEditForm txtIl'de gösterilir.</summary>
        public string IlAdi { get; set; }
    }

    /// <summary>
    /// IlceListForm grid görünümü için liste DTO'su.
    /// IlAdi, JOIN ile Il tablosundan getirilir; grid'de il adı kolonu gösterilir.
    /// IlId, SubeEditForm'da seçili ile göre ilçe filtrelemesi için tutulur.
    /// </summary>
    public class IlceL : BaseEntity
    {
        /// <summary>İlçe adı — grid ve MyButtonEdit.EditValue için.</summary>
        public string IlceAdi { get; set; }

        /// <summary>Bağlı ilin adı — JOIN ile Il tablosundan gelir, grid kolonunda görünür.</summary>
        public string IlAdi { get; set; }

        /// <summary>Bağlı ilin Id'si — SubeEditForm'da il bazlı ilçe filtresi için kullanılır.</summary>
        public long IlId { get; set; }
    }
}