// =============================================================================
// DOSYA   : GirisForm.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / GeneralForms
// AMAÇ    : Yönetim konsolu giriş ekranı. ToptanSatisTakip.UI.Win/GeneralForms/
//           GirisForm.cs boş bir taslak olarak kalmıştı (hiçbir yerden
//           çağrılmıyordu, Program.cs doğrudan AnaForm'u açıyordu — bu yüzden
//           AnaForm.KullaniciId hep 0 kalıyor, GeneralFunctions.YetkiKontrolu
//           "geliştirici modu" bypass'ına düşüyordu). Bu form KullaniciBll.
//           GirisDogrula() ile GERÇEK bir kimlik doğrulama yapan ilk ekran —
//           yalnızca Yönetim konsolu için, UI.Win'e dokunulmadı.
// =============================================================================

using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Model.DTO;

namespace ToptanSatisTakip.UI.Yonetim.GeneralForms
{
    public partial class GirisForm : XtraForm
    {
        public GirisForm()
        {
            InitializeComponent();
            btnGiris.Click += (s, e) => Giris();
            btnVazgec.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            txtSifre.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Giris(); };
            AcceptButton = btnGiris;
        }

        private void Giris()
        {
            var kullaniciAdi = txtKullaniciAdi.Text.Trim();
            var sifre = txtSifre.Text;

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                XtraMessageBox.Show("Kullanıcı adı ve şifre giriniz.", "Giriş",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            KullaniciS kullanici;
            using (var bll = new KullaniciBll())
                kullanici = bll.GirisDogrula(kullaniciAdi, sifre);

            if (kullanici == null)
            {
                XtraMessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSifre.Text = "";
                txtSifre.Focus();
                return;
            }

            AnaForm.KullaniciId = kullanici.Id;
            AnaForm.KullaniciAdi = kullanici.Adi + " " + kullanici.Soyadi;
            AnaForm.KullaniciRolId = kullanici.RolId;
            AnaForm.KullaniciRolAdi = kullanici.RolAdi;
            OturumBilgisi.KullaniciId = kullanici.Id;
            // OturumBilgisi.SubeId BİLEREK atanmıyor (null kalır) — Yönetim
            // Paneli'ne giriş yapabilen herkes tanım gereği tüm şubeleri
            // görebilmelidir, kullanıcının kart üzerindeki SubeId'si burada
            // bir kısıtlama olarak uygulanmaz (bkz. UI.Win/GirisForm.cs'te
            // aynı satırın NEDEN farklı davrandığı).

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
