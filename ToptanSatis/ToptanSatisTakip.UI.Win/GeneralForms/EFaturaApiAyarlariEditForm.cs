// =============================================================================
// DOSYA   : EFaturaApiAyarlariEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / GeneralForms
// AMAÇ    : e-Fatura entegratör API bağlantı ayarlarını girme/düzenleme ekranı.
//           MailParametreEditForm/KurumBilgileriEditForm ile aynı singleton
//           kart deseni. "Bağlantıyı Test Et" ile girilen bilgiler gerçek bir
//           HTTP isteğiyle sınanır — bkz. EFaturaApiAyarlariBll.BaglantiTestiYap
//           dosya başı yorumundaki dürüstlük notu (genel erişilebilirlik testi,
//           entegratöre özel format uyumu garantisi değildir).
// =============================================================================

using System;
using System.Drawing;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.GeneralForms
{
    public partial class EFaturaApiAyarlariEditForm : BaseEditForm
    {
        private string _mevcutSifreCozulmus;
        private bool _sonTestBasarili;
        private string _sonTestMesaji;
        private DateTime? _sonTestTarihi;
        private string _sonTestEdilenImza;

        public EFaturaApiAyarlariEditForm()
        {
            InitializeComponent();
            bll = new EFaturaApiAyarlariBll(this);
            kartTuru = KartTuru.EFaturaApiAyarlari;
            dataLayoutControl = myDataLayoutControl1;
            Text = "e-Fatura API Ayarları";
            HideItems = new DevExpress.XtraBars.BarItem[] { btnYeni, btnSil };

            btnBaglantiTestiYap.Click += BtnBaglantiTestiYap_Click;

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            oldEntity = ((EFaturaApiAyarlariBll)bll).Single(null) ?? new EFaturaApiAyarlari();
            BaseIslemTuru = oldEntity.Id == 0 ? IslemTuru.EntityInsert : IslemTuru.EntityUpdate;

            NesneyiKontrollereBagla();
            if (BaseIslemTuru != IslemTuru.EntityInsert) return;

            id = BaseIslemTuru.IdOlustur(oldEntity);
            txtKod.Text = "EFATURA";
            txtApiUrl.Focus();
        }

        protected override void NesneyiKontrollereBagla()
        {
            var e = (EFaturaApiAyarlari)oldEntity;
            id = e.Id;
            txtKod.Text = e.Kod;
            txtApiUrl.Text = e.ApiUrl;
            txtKullaniciAdi.Text = e.KullaniciAdi;
            txtSifre.Text = string.Empty;
            txtVkn.Text = e.Vkn;
            txtEntegratorAdi.Text = e.EntegratorAdi;

            _mevcutSifreCozulmus = string.IsNullOrEmpty(e.Sifre) ? string.Empty : e.Sifre.Decrypt(e.Id + e.Kod);
            _sonTestBasarili = e.Dogrulandi;
            _sonTestMesaji = e.SonDogrulamaMesaji;
            _sonTestTarihi = e.SonDogrulamaTarihi;
            _sonTestEdilenImza = e.Dogrulandi ? GuncelImza() : null;

            DurumEtiketiGuncelle();
        }

        protected override void GuncelNesneOlustur()
        {
            var mevcutSifreSifreli = ((EFaturaApiAyarlari)oldEntity).Sifre;

            currentEntity = new EFaturaApiAyarlari
            {
                Id = id,
                Kod = txtKod.Text,
                ApiUrl = txtApiUrl.Text,
                KullaniciAdi = txtKullaniciAdi.Text,
                Sifre = string.IsNullOrWhiteSpace(txtSifre.Text)
                    ? mevcutSifreSifreli
                    : txtSifre.Text.Encrypt(id + txtKod.Text),
                Vkn = txtVkn.Text,
                EntegratorAdi = txtEntegratorAdi.Text,
                Dogrulandi = _sonTestBasarili && _sonTestEdilenImza == GuncelImza(),
                SonDogrulamaTarihi = _sonTestTarihi,
                SonDogrulamaMesaji = _sonTestMesaji
            };

            DurumEtiketiGuncelle();
            ButonEnabledDurumu();
        }

        // ── Bağlantı testi ───────────────────────────────────────────────────────

        private string EfektifSifre() => string.IsNullOrWhiteSpace(txtSifre.Text) ? _mevcutSifreCozulmus : txtSifre.Text;

        private string GuncelImza() => txtApiUrl.Text + "|" + txtKullaniciAdi.Text + "|" + EfektifSifre() + "|" + txtVkn.Text;

        private void BtnBaglantiTestiYap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtApiUrl.Text))
            {
                MessageBox.Show("Lütfen önce API Adresini (URL) giriniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor = Cursors.WaitCursor;
            btnBaglantiTestiYap.Enabled = false;
            try
            {
                var sonuc = EFaturaApiAyarlariBll.BaglantiTestiYap(txtApiUrl.Text, txtKullaniciAdi.Text, EfektifSifre());

                _sonTestBasarili = sonuc.Basarili;
                _sonTestMesaji = sonuc.Mesaj;
                _sonTestTarihi = DateTime.Now;
                _sonTestEdilenImza = sonuc.Basarili ? GuncelImza() : null;

                GuncelNesneOlustur();

                MessageBox.Show(sonuc.Mesaj,
                    sonuc.Basarili ? "Bağlantı Testi Başarılı" : "Bağlantı Testi Başarısız",
                    MessageBoxButtons.OK,
                    sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnBaglantiTestiYap.Enabled = true;
            }
        }

        private void DurumEtiketiGuncelle()
        {
            if (!_sonTestTarihi.HasValue)
            {
                lblDurum.Text = "Henüz bağlantı testi yapılmadı — \"Bağlantıyı Test Et\" butonuna basınız.\r\n" +
                                 "Test başarılı olmadan \"e-Belge Gönder\" butonu aktif olmaz.";
                lblDurum.ForeColor = Color.Gray;
                return;
            }

            if (_sonTestBasarili && _sonTestEdilenImza == GuncelImza())
            {
                lblDurum.Text = "✓ Doğrulandı (" + _sonTestTarihi.Value.ToString("dd.MM.yyyy HH:mm") + ")\r\n" + _sonTestMesaji;
                lblDurum.ForeColor = Color.DarkGreen;
            }
            else if (_sonTestBasarili)
            {
                lblDurum.Text = "⚠ Bilgiler son testten sonra değiştirildi — yeniden test edilmeli.\r\n" +
                                 "Son başarılı test: " + _sonTestTarihi.Value.ToString("dd.MM.yyyy HH:mm");
                lblDurum.ForeColor = Color.DarkOrange;
            }
            else
            {
                lblDurum.Text = "✗ Başarısız (" + _sonTestTarihi.Value.ToString("dd.MM.yyyy HH:mm") + ")\r\n" + _sonTestMesaji;
                lblDurum.ForeColor = Color.Firebrick;
            }
        }
    }
}
