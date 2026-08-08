using DevExpress.XtraEditors;
using ToptanSatisTakip.UI.Yonetim.Interfaces;
using System.Drawing;
using System.ComponentModel;

namespace ToptanSatisTakip.UI.Yonetim.UserControls.Controls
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
