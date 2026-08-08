// =============================================================================
// DOSYA   : IStatusBarKisayol.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / Interfaces
// AMAÇ    : Status bar'da hem açıklama hem klavye kısayolu gösterecek
//           kontroller (ButtonEdit, LookUpEdit, DateEdit vb.) bu interface'i
//           implement eder.
// =============================================================================

namespace ToptanSatisTakip.UI.Yonetim.Interfaces
{
    /// <summary>
    /// IStatusBarAciklama'ya ek olarak F4 gibi kısayol bilgisini de gösterir.
    /// Örn: "F4 : Cari Seçiniz." şeklinde status bar'da gösterilir.
    /// </summary>
    public interface IStatusBarKisayol : IStatusBarAciklama
    {
        /// <summary>
        /// Kısayol tuşu etiketi. Varsayılan: "F4 :"
        /// </summary>
        string StatusBarKisayol { get; set; }

        /// <summary>
        /// Kısayol tuşunun açıklaması. Örn: "Cari Seçiniz.", "Tarih Seçiniz."
        /// </summary>
        string StatusBarKisayolAciklama { get; set; }
    }
}