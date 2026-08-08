// =============================================================================
// DOSYA   : CariEkstreParametreForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RaporForms
// AMAÇ    : Cari Hesap Ekstresi raporu için cari ve tarih aralığı seçim dialogu.
// =============================================================================

using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Forms.CariForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    public partial class CariEkstreParametreForm : XtraForm
    {
        public long? CariId => txtCari.Id;
        public string CariAdi => txtCari.EditValue?.ToString();
        public DateTime Baslangic => txtBaslangic.DateTime;
        public DateTime Bitis => txtBitis.DateTime;

        public CariEkstreParametreForm(long? cariId, string cariAdi, DateTime baslangic, DateTime bitis)
        {
            InitializeComponent();
            Text = "Cari Hesap Ekstresi — Parametreler";

            txtCari.Id = cariId;
            txtCari.EditValue = cariAdi;
            txtBaslangic.DateTime = baslangic;
            txtBitis.DateTime = bitis;

            txtCari.ButtonClick += (s, e) => CariSec();
            txtCari.DoubleClick += (s, e) => CariSec();

            btnGetir.Click += (s, e) => Getir();
            btnIptal.Click += (s, e) => Close();
        }

        private void CariSec()
        {
            var entity = ShowListForms<CariListForm>.ShowDialogListForm(KartTuru.Cari, txtCari.Id);
            if (entity == null) return;

            var cari = (CariL)entity;
            txtCari.Id = cari.Id;
            txtCari.EditValue = cari.CariAdi;
        }

        private void Getir()
        {
            if (txtCari.Id == null) { Messages.SecimHataMesaji("Cari"); return; }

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
