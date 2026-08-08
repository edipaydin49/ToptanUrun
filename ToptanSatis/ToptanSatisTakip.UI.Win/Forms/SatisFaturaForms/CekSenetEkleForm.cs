// =============================================================================
// DOSYA   : CekSenetEkleForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SatisFaturaForms
// AMAÇ    : SatisFaturaEditForm'daki "Çek/Senet Ekle" butonundan açılan,
//           müşteriden alınan çek/senet bilgilerini (tür, belge no, vade,
//           tutar, banka) toplayan dialog. GeriOdemeYapForm ile aynı
//           bağımsız XtraForm deseninde yazıldı — BaseEditForm türevi
//           DEĞİLDİR, düz Tamam/İptal akışı kullanır.
//
//           Kaydedilen OdemeBilgileri, Çek/Senet Portföyü ekranında
//           (CekSenetPortfoyListForm) "Portföyde" durumuyla görünür — oradan
//           Tahsil Etme/Bankaya Gönderme/Bloke vb. durum hareketleri işlenir.
//           Bu ekran ÖNCEDEN yoktu: OdemeBilgileriBll'de Insert metodu bile
//           tanımlı değildi, hiçbir yerden çek/senet kaydı oluşturulamıyordu
//           (bkz. CekSenetPortfoyListForm.cs dosya başı notu — o ekran
//           "otomatik oluşur" varsayımıyla salt okunur yazılmıştı, ama o
//           otomasyon hiç yazılmamıştı). Bu dosya o eksik girişi tamamlıyor.
// =============================================================================

using System;
using System.Linq;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BankaForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.SatisFaturaForms
{
    public partial class CekSenetEkleForm : XtraForm
    {
        private readonly long _faturaId;

        /// <summary>Tamam'a basılınca doldurulan sonuç nesnesi.</summary>
        public OdemeBilgileri Sonuc { get; private set; }

        public CekSenetEkleForm(long faturaId, decimal onerilenTutar)
        {
            InitializeComponent();
            _faturaId = faturaId;
            Text = "Çek/Senet Ekle";

            cmbOdemeTipi.Properties.Items.Clear();
            cmbOdemeTipi.Properties.Items.Add(OdemeTipi.Cek.ToName());
            cmbOdemeTipi.Properties.Items.Add(OdemeTipi.Senet.ToName());
            cmbOdemeTipi.EditValue = OdemeTipi.Cek.ToName();
            cmbOdemeTipi.SelectedIndexChanged += (s, e) => BankaAlaniGuncelle();

            txtVade.DateTime = DateTime.Now.AddMonths(1);
            txtTutar.Value = onerilenTutar;
            txtBelgeNo.Text = string.Empty;
            txtAsilBorclu.Text = string.Empty;
            txtAciklama.Text = string.Empty;

            txtBanka.ButtonClick += (s, e) => BankaSec();
            txtBanka.KeyDown += (s, e) => { if (e.KeyCode == System.Windows.Forms.Keys.F4) BankaSec(); };
            txtBanka.DoubleClick += (s, e) => BankaSec();

            BankaAlaniGuncelle();

            btnTamam.Click += (s, e) => Tamam();
            btnIptal.Click += (s, e) => Close();
        }

        private OdemeTipi SecilenTip()
            => (cmbOdemeTipi.EditValue?.ToString() ?? string.Empty).GetEnum<OdemeTipi>();

        /// <summary>Banka bilgisi yalnızca Çek için anlamlıdır — Senet'te devre dışı bırakılır.</summary>
        private void BankaAlaniGuncelle()
        {
            var cek = SecilenTip() == OdemeTipi.Cek;
            txtBanka.Enabled = cek;
            if (!cek) { txtBanka.Id = null; txtBanka.EditValue = null; }
        }

        private void BankaSec()
        {
            if (SecilenTip() != OdemeTipi.Cek) return;

            var entity = ShowListForms<BankaListForm>.ShowDialogListForm(KartTuru.Banka, txtBanka.Id);
            if (entity == null) return;
            txtBanka.Id = entity.Id;
            txtBanka.EditValue = ((BankaL)entity).BankaAdi;
        }

        private void Tamam()
        {
            var tip = SecilenTip();

            if (string.IsNullOrWhiteSpace(txtBelgeNo.Text))
            {
                Messages.HataliVeriMesaji(tip == OdemeTipi.Cek ? "Çek No" : "Senet No");
                return;
            }

            if (txtTutar.Value <= 0)
            {
                Messages.HataliVeriMesaji("Tutar");
                return;
            }

            if (tip == OdemeTipi.Cek && txtBanka.Id == null)
            {
                Messages.SecimHataMesaji("Banka");
                return;
            }

            // OdemeBilgileri.OdemeTuruId zorunlu bir FK — Çek/Senet için
            // sistemde önceden tanımlı bir Ödeme Türü kartı olması gerekir
            // (bkz. OdemeTuruListForm — normalde her OdemeTipi için 1 kayıt).
            OdemeTuruL odemeTuru;
            using (var odemeTuruBll = new OdemeTuruBll())
                odemeTuru = odemeTuruBll.List(x => x.OdemeTipi == tip).Cast<OdemeTuruL>().FirstOrDefault();

            if (odemeTuru == null)
            {
                Messages.UyariMesaji($"Önce \"{tip.ToName()}\" için bir Ödeme Türü kartı oluşturunuz.");
                return;
            }

            Sonuc = new OdemeBilgileri
            {
                FaturaId = _faturaId,
                OdemeTuruId = odemeTuru.Id,
                OdemeTipi = tip,
                BankaId = tip == OdemeTipi.Cek ? txtBanka.Id : null,
                GirisTarihi = DateTime.Now,
                Vade = txtVade.DateTime,
                HesabaGecisTarihi = txtVade.DateTime,
                Tutar = txtTutar.Value,
                TaksitNo = (int)txtTaksitNo.Value,
                BelgeNo = txtBelgeNo.Text.Trim(),
                AsilBorclu = txtAsilBorclu.Text,
                Aciklama = txtAciklama.Text
            };

            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
        }
    }
}
