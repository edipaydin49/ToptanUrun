// =============================================================================
// DOSYA   : GirisForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / GeneralForms
// AMAÇ    : Ana uygulama giriş ekranı. Daha önce boş bir taslaktı — Program.cs
//           doğrudan AnaForm'u açıyordu, bu yüzden AnaForm.KullaniciId hep 0
//           kalıyordu. Bu durum, KullaniciId'yi bir kullanıcıya bağlayan her
//           kayıtta (GecikmeAciklamalari, MakbuzHareketleri, KasaHareketleri
//           vb.) foreign key ihlaline yol açıyordu — çünkü Kullanici
//           tablosunda Id=0 olan bir kayıt yok. KullaniciBll.GirisDogrula()
//           ile gerçek kimlik doğrulama yapar (bkz. UI.Yonetim/GeneralForms/
//           GirisForm.cs — aynı desen, bu kez UI.Win için).
// =============================================================================

using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Model.DTO;

namespace ToptanSatisTakip.UI.Win.GeneralForms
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

            // ÖNEMLİ: Bu iki atama önceden hiç yapılmıyordu — AnaForm.
            // KullaniciSubeId ve OturumBilgisi.SubeId sürekli null kaldığından
            // şube kilidi (arayüzde alan salt-okunur yapma VE Bll.Insert'teki
            // OturumBilgisi.SubeUyumluMu kontrolü) hiçbir zaman devreye
            // girmiyordu — şubeye kilitli bir kullanıcı bile serbestçe başka
            // şube seçip kayıt oluşturabiliyor ve TÜM şubelerin verisini
            // görebiliyordu (List() metodlarındaki OturumBilgisi.SubeId.
            // HasValue filtresi de hep false kalıyordu).
            //
            // Ayrıca OturumBilgisi.KullaniciId hiç atanmadığından (hep 0
            // kalıyordu) StokHareketleri/İşlemGünlüğü gibi OturumBilgisi.
            // KullaniciId'yi FK olarak kullanan izleme kayıtları, Kullanici
            // tablosunda Id=0 diye bir kayıt olmadığı için sessizce (veya artık
            // uyarı ile) başarısız oluyordu — "Kasa Hareketleri/Stok Hareketleri
            // kaydı oluşmuyor" şikayetinin kök nedeni budur.
            AnaForm.KullaniciSubeId = kullanici.SubeId;
            AnaForm.KullaniciSubeAdi = kullanici.SubeAdi;

            OturumBilgisi.KullaniciId = kullanici.Id;
            OturumBilgisi.SubeId = kullanici.SubeId;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
