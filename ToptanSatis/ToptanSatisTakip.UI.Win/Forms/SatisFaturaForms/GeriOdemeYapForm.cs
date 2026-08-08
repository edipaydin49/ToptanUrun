// =============================================================================
// DOSYA   : GeriOdemeYapForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SatisFaturaForms
// AMAÇ    : SatisFaturaEditForm'daki "Geri Ödeme Yap" butonundan açılan,
//           iade faturası karşılığında müşteriye nakit/banka geri ödeme
//           bilgilerini (hesap türü, hesap, tutar, açıklama) toplayan dialog.
//           BaseEditForm türevi DEĞİLDİR — TarihAraligiSecForm/
//           StokHareketEkleForm ile aynı bağımsız XtraForm deseninde,
//           düz Tamam/İptal akışıyla yazıldı (bkz. TabloDokumParametreleri'nde
//           aynı desenin neden tercih edildiğine dair not).
// =============================================================================

using System;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BankaHesapForms;
using ToptanSatisTakip.UI.Win.Forms.KasaForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;
using DevExpress.XtraEditors;

namespace ToptanSatisTakip.UI.Win.Forms.SatisFaturaForms
{
    public partial class GeriOdemeYapForm : XtraForm
    {
        private readonly long _faturaId;

        /// <summary>Tamam'a basılınca doldurulan sonuç nesnesi.</summary>
        public GeriOdemeBilgileri Sonuc { get; private set; }

        public GeriOdemeYapForm(long faturaId, decimal onerilenTutar)
        {
            InitializeComponent();
            _faturaId = faturaId;
            Text = "Geri Ödeme Yap";

            cmbHesapTuru.Properties.Items.Clear();
            cmbHesapTuru.Properties.Items.Add(MakbuzHesapTuru.Kasa.ToName());
            cmbHesapTuru.Properties.Items.Add(MakbuzHesapTuru.Banka.ToName());
            cmbHesapTuru.EditValue = MakbuzHesapTuru.Kasa.ToName();
            cmbHesapTuru.SelectedIndexChanged += (s, e) => HesapSifirla();

            txtTutar.Value = onerilenTutar;
            txtAciklama.Text = string.Empty;

            txtHesap.ButtonClick += (s, e) => HesapSec();
            txtHesap.KeyDown += (s, e) => { if (e.KeyCode == System.Windows.Forms.Keys.F4) HesapSec(); };
            txtHesap.DoubleClick += (s, e) => HesapSec();

            btnTamam.Click += (s, e) => Tamam();
            btnIptal.Click += (s, e) => Close();
        }

        private MakbuzHesapTuru HesapTuru()
            => (cmbHesapTuru.EditValue?.ToString() ?? string.Empty).GetEnum<MakbuzHesapTuru>();

        private void HesapSifirla()
        {
            txtHesap.Id = null;
            txtHesap.EditValue = null;
        }

        private void HesapSec()
        {
            if (HesapTuru() == MakbuzHesapTuru.Kasa)
            {
                var entity = ShowListForms<KasaListForm>.ShowDialogListForm(KartTuru.Kasa, txtHesap.Id);
                if (entity == null) return;
                txtHesap.Id = entity.Id;
                txtHesap.EditValue = ((KasaL)entity).KasaAdi;
            }
            else
            {
                var entity = ShowListForms<BankaHesapListForm>.ShowDialogListForm(KartTuru.BankaHesap, txtHesap.Id);
                if (entity == null) return;
                txtHesap.Id = entity.Id;
                txtHesap.EditValue = ((BankaHesapL)entity).HesapAdi;
            }
        }

        private void Tamam()
        {
            if (txtHesap.Id == null)
            {
                Messages.SecimHataMesaji(HesapTuru() == MakbuzHesapTuru.Kasa ? "Kasa" : "Banka Hesabı");
                return;
            }

            if (txtTutar.Value <= 0)
            {
                Messages.HataliVeriMesaji("Tutar");
                return;
            }

            var hesapTuru = HesapTuru();

            Sonuc = new GeriOdemeBilgileri
            {
                FaturaId = _faturaId,
                Tarih = DateTime.Now,
                HesapTuru = hesapTuru,
                KasaId = hesapTuru == MakbuzHesapTuru.Kasa ? txtHesap.Id : null,
                BankaHesapId = hesapTuru == MakbuzHesapTuru.Banka ? txtHesap.Id : null,
                Tutar = txtTutar.Value,
                Aciklama = txtAciklama.Text
            };

            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
        }
    }
}
