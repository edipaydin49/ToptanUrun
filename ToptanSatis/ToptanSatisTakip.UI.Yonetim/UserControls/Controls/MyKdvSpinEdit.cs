// =============================================================================
// DOSYA   : MyKdvSpinEdit.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / UserControls / Controls
// AMAÇ    : KDV oranı giriş alanı. MySpinEdit'ten türer.
//           Özellikler:
//             - Minimum: 0, Maksimum: 100 (geçerli KDV oranı aralığı)
//             - 0, 1, 8, 10, 18, 20 gibi standart KDV oranları girilir
//             - Değer yüzde olarak gösterilir (% 18)
//           KULLANIM: Stok kartı KdvOrani, SatisFatura KdvOrani alanları
// =============================================================================

using System.ComponentModel;

namespace ToptanSatisTakip.UI.Yonetim.UserControls.Controls
{
    /// <summary>
    /// KDV oranı için 0-100 arası tam sayı giriş alanı.
    /// Stok kart formunda ve fatura kalemleri grid'inde kullanılır.
    /// </summary>
    [ToolboxItem(true)]
    public class MyKdvSpinEdit : MySpinEdit
    {
        public MyKdvSpinEdit()
        {
            // KDV oranı 0 ile 100 arasında olmalıdır
            Properties.MinValue = 0;
            Properties.MaxValue = 100;

            StatusBarAciklama = "KDV Oranını Giriniz. (0, 1, 8, 10, 18, 20...)";
        }
    }
}