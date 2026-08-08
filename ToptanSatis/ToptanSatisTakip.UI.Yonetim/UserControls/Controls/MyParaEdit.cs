// =============================================================================
// DOSYA   : MyParaEdit.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / UserControls / Controls
// AMAÇ    : Toptan satış fatura/makbuz formlarında para miktarı giriş alanı.
//           MyCalcEdit'ten türer, Türk Lirası simgesi ekler.
//           Özellikler:
//             - c2 formatı: ₺1.234,56 — para birimi simgeli gösterim
//             - F4 ile hesap makinesi açılır
//             - Null girilmez
//           KULLANIM: BirimFiyat, GenelToplam, KdvTutari, AraToplam alanları
// =============================================================================

using DevExpress.Utils;
using DevExpress.XtraEditors;
using System.Drawing;
using System;
using System.ComponentModel;
using ToptanSatisTakip.UI.Yonetim.Interfaces;

namespace ToptanSatisTakip.UI.Yonetim.UserControls.Controls
{
    /// <summary>
    /// Fatura ve makbuz formlarındaki para miktarı alanları için kontrol.
    /// ₺ simgeli, 2 ondalık basamaklı gösterim sağlar.
    /// </summary>
    [ToolboxItem(true)]
    public class MyParaEdit : MyCalcEdit
    {
        public MyParaEdit()
        {
            // c2: para birimi simgeli format (₺1.234,56)
            Properties.DisplayFormat.FormatString = "c2";
            Properties.EditMask = "c2";

            StatusBarAciklama = "Tutar Giriniz.";
            StatusBarKisayolAciklama = "Hesap Makinesi";
        }
    }
}