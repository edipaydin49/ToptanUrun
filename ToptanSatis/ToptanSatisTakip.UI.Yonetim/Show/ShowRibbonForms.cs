// =============================================================================
// DOSYA   : ShowRibbonForms.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / Show
// AMAÇ    : RibbonForm türevi genel amaçlı formları açan generic yardımcı sınıf.
//           BaseListForm / BaseEditForm dışında kalan özel formlar için kullanılır.
//
//           Overloadlar:
//             ShowForm(dialog, prm)         → Dialog veya normal pencere olarak aç
//             ShowDialogForm(kartTuru, prm) → Yetki kontrolü ile dialog, Tag'den Id döner
//
//           KULLANIM:
//             ShowRibbonForms<RaporOnizleme>.ShowForm(true, _ps, raporBaslik);
//             ShowRibbonForms<RaporSecim>.ShowDialogForm(KartTuru.Rapor);
// =============================================================================

using DevExpress.XtraBars.Ribbon;
using System;
using System.Windows.Forms;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Yonetim.Functions;

namespace ToptanSatisTakip.UI.Yonetim.Show
{
    /// <summary>
    /// RibbonForm türevi formları açan generic yardımcı sınıf.
    /// RaporOnizleme, RaporSecim gibi özel formlar için kullanılır.
    /// </summary>
    /// <typeparam name="TFrom">Açılacak form tipi (RibbonForm türevi)</typeparam>
    public class ShowRibbonForms<TFrom> where TFrom : RibbonForm
    {
        /// <summary>
        /// Formu dialog veya normal pencere olarak açar.
        /// dialog = true  → ShowDialog() ile modal açılır, using ile dispose edilir.
        /// dialog = false → Show() ile non-modal açılır.
        /// Kullanım: ShowRibbonForms&lt;RaporOnizleme&gt;.ShowForm(true, printingSystem, baslik);
        /// </summary>
        /// <param name="dialog">true = modal dialog, false = normal pencere</param>
        /// <param name="prm">Form constructor parametreleri</param>
        public static void ShowForm(bool dialog, params object[] prm)
        {
            var frm = (TFrom)Activator.CreateInstance(typeof(TFrom), prm);

            if (dialog)
            {
                using (frm)
                    frm.ShowDialog();
            }
            else
            {
                frm.Show();
            }
        }

        /// <summary>
        /// Yetki kontrolü yaparak formu dialog olarak açar.
        /// Form kapanınca Tag property'sinden long Id değeri döner.
        /// Kullanım: var id = ShowRibbonForms&lt;RaporSecim&gt;
        ///     .ShowDialogForm(KartTuru.Rapor, parametreler);
        /// </summary>
        /// <returns>Form.Tag olarak set edilen long Id, yetki yoksa veya iptal edilirse 0</returns>
        public static long ShowDialogForm(KartTuru kartTuru, params object[] prm)
        {
            if (!kartTuru.YetkiKontrolu(YetkiTuru.Gorebilir)) return 0;

            var frm = (TFrom)Activator.CreateInstance(typeof(TFrom), prm);

            using (frm)
            {
                frm.ShowDialog();
                return frm.DialogResult == DialogResult.OK
                    ? (long)frm.Tag
                    : 0;
            }
        }
    }
}