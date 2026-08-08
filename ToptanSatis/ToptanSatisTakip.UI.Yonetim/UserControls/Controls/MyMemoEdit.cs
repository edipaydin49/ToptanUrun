using DevExpress.XtraEditors;
using ToptanSatisTakip.UI.Yonetim.Interfaces;
using System.Drawing;
using System;
using System.ComponentModel;

namespace ToptanSatisTakip.UI.Yonetim.UserControls.Controls
{
    [ToolboxItem(true)]
    public class MyMemoEdit : MemoEdit, IStatusBarAciklama
    {
        public MyMemoEdit()
        {
            Properties.AppearanceFocused.BackColor = Color.LightCyan;
            Properties.MaxLength = 500;

        }
        public override bool EnterMoveNextControl { get; set; } = true;

        public string StatusBarAciklama { get; set; } = "Açıklama Giriniz.";
    }
}
