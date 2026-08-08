// =============================================================================
// DOSYA   : KurumBilgileriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Kurum/firma bilgileri veri transfer nesnesi.
//           KurumBilgileriS → Düzenleme formu için (tüm alanlar)
//           Fatura, irsaliye ve makbuz başlıklarında görünen firma bilgilerini taşır.
//           Sistemde tek bir kayıt bulunur.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Kurum bilgileri düzenleme formu DTO'su.
    /// Il/Ilce bağımlılığı kaldırılmıştır — şehir string olarak tutulur.
    /// </summary>
    [NotMapped]
    public class KurumBilgileriS : KurumBilgileri { }
}