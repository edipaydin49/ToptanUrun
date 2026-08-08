// =============================================================================
// DOSYA   : TarihAraligiSecForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RaporForms
// AMAÇ    : Tarih aralığı parametresi isteyen raporlar (ör. Satış Raporu) için
//           tekrar kullanılabilir küçük parametre dialogu.
// =============================================================================

using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Common.Message;

namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    public partial class TarihAraligiSecForm : XtraForm
    {
        public DateTime Baslangic => txtBaslangic.DateTime;
        public DateTime Bitis => txtBitis.DateTime;

        public TarihAraligiSecForm(DateTime baslangic, DateTime bitis)
        {
            InitializeComponent();
            Text = "Tarih Aralığı Seçiniz";

            txtBaslangic.DateTime = baslangic;
            txtBitis.DateTime = bitis;

            btnGetir.Click += (s, e) => Getir();
            btnIptal.Click += (s, e) => Close();
        }

        private void Getir()
        {
            if (txtBaslangic.DateTime > txtBitis.DateTime)
            {
                Messages.UyariMesaji("Başlangıç tarihi bitiş tarihinden büyük olamaz.");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
