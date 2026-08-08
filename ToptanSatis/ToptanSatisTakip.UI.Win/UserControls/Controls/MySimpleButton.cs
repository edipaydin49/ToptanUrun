using DevExpress.XtraEditors;
using ToptanSatisTakip.UI.Win.Interfaces;
using System.Drawing;
using System.ComponentModel;

namespace ToptanSatisTakip.UI.Win.UserControls.Controls
{
    [ToolboxItem(true)]
    class MySimpleButton : SimpleButton, IStatusBarAciklama
    {
        public MySimpleButton()
        {

            Appearance.ForeColor = Color.Maroon;
        }

        public string StatusBarAciklama { get; set; }
    }
}
