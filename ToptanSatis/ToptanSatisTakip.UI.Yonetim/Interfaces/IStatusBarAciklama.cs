// =============================================================================
// DOSYA   : IStatusBarAciklama.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / Interfaces
// AMAÇ    : Status bar'da açıklama metnini gösterecek kontroller bu interface'i
//           implement eder. Kullanıcı kontrole odaklanınca alt çubukta
//           StatusBarAciklama değeri gösterilir.
// =============================================================================

namespace ToptanSatisTakip.UI.Yonetim.Interfaces
{
    /// <summary>
    /// Kontrolün status bar'da göstereceği açıklama metnini tanımlar.
    /// Tüm MyXxx kontrolleri bu interface'i implement eder.
    /// </summary>
    public interface IStatusBarAciklama
    {
        /// <summary>
        /// Kontrol odaklandığında status bar'ın sol tarafında gösterilecek açıklama.
        /// Örn: "Cari adını giriniz.", "Tarih seçiniz."
        /// </summary>
        string StatusBarAciklama { get; set; }
    }
}