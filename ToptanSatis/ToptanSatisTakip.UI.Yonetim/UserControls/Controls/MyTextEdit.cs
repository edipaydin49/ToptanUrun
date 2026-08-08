// =============================================================================
// DOSYA   : MyTextEdit.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / UserControls / Controls
// AMAÇ    : Tüm metin giriş alanları için temel özel kontrol.
//           Diğer MyXxx metin kontrolleri bu sınıftan türer.
//           Özellikler:
//             - Odaklanınca arka plan LightCyan olur (kullanıcıya aktif alanı gösterir)
//             - Enter tuşunda sonraki kontrole geçer
//             - Varsayılan maksimum 50 karakter
//             - Status bar açıklaması destekler
// =============================================================================

using DevExpress.XtraEditors;
using System.ComponentModel;
using System.Drawing;
using ToptanSatisTakip.UI.Yonetim.Interfaces;

namespace ToptanSatisTakip.UI.Yonetim.UserControls.Controls
{
    /// <summary>
    /// ToptanSatiş projesinin standart metin giriş kontrolü.
    /// MyKodTextEdit, MyMemoEdit, MyTelefonNoTextEdit vb. bu sınıftan türer.
    /// </summary>
    [ToolboxItem(true)]
    public class MyTextEdit : TextEdit, IStatusBarAciklama
    {
        public MyTextEdit()
        {
            // Odaklanınca açık mavi arka plan — kullanıcının hangi alanda
            // olduğunu kolayca görmesini sağlar
            Properties.AppearanceFocused.BackColor = Color.LightCyan;

            // Varsayılan maksimum karakter uzunluğu
            Properties.MaxLength = 50;
        }

        /// <summary>
        /// Enter tuşuna basınca bir sonraki kontrole geçmeyi sağlar.
        /// Tüm formlarda klavye ile hızlı veri girişi için true olmalıdır.
        /// </summary>
        public override bool EnterMoveNextControl { get; set; } = true;

        /// <summary>
        /// Kontrol odaklandığında status bar'da gösterilecek açıklama metni.
        /// Örn: "Ürün adını giriniz."
        /// </summary>
        public string StatusBarAciklama { get; set; }
    }
}