using DevExpress.XtraEditors;
using ToptanSatisTakip.UI.Yonetim.Interfaces;
using System.Drawing;
using System;
using System.ComponentModel;

namespace ToptanSatisTakip.UI.Yonetim.UserControls.Controls
{
    [ToolboxItem(true)]
    public class MyCheckEdit : CheckEdit, IStatusBarAciklama
    {
        public MyCheckEdit()
        {
            Properties.AppearanceFocused.BackColor = Color.Transparent;
        }
        public override bool EnterMoveNextControl { get; set; } = true;

        public string StatusBarAciklama { get; set; }
    }
}
