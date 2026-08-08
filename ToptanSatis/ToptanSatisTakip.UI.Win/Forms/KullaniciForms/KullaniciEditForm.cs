// =============================================================================
// DOSYA   : KullaniciEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / KullaniciForms
// AMAÇ    : Kullanıcı kartı düzenleme formu.
//           Şifre alanı boş bırakılırsa mevcut şifre korunur (KullaniciBll.MevcutSifreGetir).
//           Yeni kayıtta şifre zorunludur ve şifre tekrarı ile eşleşmelidir.
// =============================================================================

using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.RolForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;
using GeneralFunctions = ToptanSatisTakip.UI.Win.Functions.GeneralFunctions;

namespace ToptanSatisTakip.UI.Win.Forms.KullaniciForms
{
    public partial class KullaniciEditForm : BaseEditForm
    {
        // Update modunda mevcut şifreli şifreyi tutar — şifre alanı boş bırakılırsa korunur.
        private string _mevcutSifre;

        public KullaniciEditForm()
        {
            InitializeComponent();
            bll = new KullaniciBll(this);
            kartTuru = KartTuru.Kullanici;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Kullanıcı Kartı";
            EventsLoad();

            // Yönetici olmayan (kendi şubesine atanmış) bir kullanıcı, oluşturduğu/
            // düzenlediği kullanıcıları başka bir şubeye taşıyamaz — alan salt
            // okunur olur ve yeni kayıtta otomatik kendi şubesiyle doldurulur
            // (bkz. Yukle() Insert dalı). Yönetici (AnaForm.KullaniciSubeId == null)
            // için serbest kalır.
            txtSube.Properties.ReadOnly = AnaForm.KullaniciSubeId.HasValue;
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Kullanici();
                    id = BaseIslemTuru.IdOlustur((Kullanici)oldEntity);
                    _mevcutSifre = null;
                    txtKullaniciAdi.Text = string.Empty;
                    txtAdi.Text = string.Empty;
                    txtSoyadi.Text = string.Empty;
                    txtEmail.Text = string.Empty;
                    txtSifre.Text = string.Empty;
                    txtSifreTekrar.Text = string.Empty;
                    txtRol.Id = null; txtRol.EditValue = null;

                    // Yönetici olmayan kullanıcı, açtığı yeni kullanıcıyı otomatik
                    // kendi şubesine atar (ReadOnly olduğu için değiştiremez).
                    // Yönetici için boş başlar — Şube seçmezse yeni kullanıcı da
                    // yönetici (tüm şubeleri görebilir) olur.
                    txtSube.Id = AnaForm.KullaniciSubeId;
                    txtSube.EditValue = AnaForm.KullaniciSubeId.HasValue ? AnaForm.KullaniciSubeAdi : null;

                    txtAciklama.Text = string.Empty;
                    tglDurum.IsOn = true;
                }
                else
                {
                    oldEntity = ((KullaniciBll)bll).Single(FilterFunctions.Filter<Kullanici>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    _mevcutSifre = ((KullaniciBll)bll).MevcutSifreGetir(id);
                    NesneyiKontrollereBagla();
                }
                break;
            }

            TabloYukle();
        }

        protected override void TabloYukle()
        {
            kullaniciYetkileriTable.OwnerForm = this;
            kullaniciYetkileriTable.Yukle();
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (KullaniciS)oldEntity;
            txtKullaniciAdi.Text = e.Kod;
            txtAdi.Text = e.Adi;
            txtSoyadi.Text = e.Soyadi;
            txtEmail.Text = e.Email;
            txtSifre.Text = string.Empty;
            txtSifreTekrar.Text = string.Empty;
            txtRol.Id = e.RolId;
            txtRol.EditValue = e.RolAdi;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Kullanici
            {
                Id = id,
                Kod = txtKullaniciAdi.Text,
                Adi = txtAdi.Text,
                Soyadi = txtSoyadi.Text,
                Email = txtEmail.Text,
                RolId = txtRol.Id ?? 0,
                // Boş bırakılırsa (null) kullanıcı TÜM şubelerin verisini
                // görebilir (yönetici) — bkz. Kullanici.SubeId, OturumBilgisi.SubeId.
                SubeId = txtSube.Id,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn,
                Sifre = string.IsNullOrEmpty(txtSifre.Text)
                    ? _mevcutSifre
                    : txtSifre.Text.Encrypt(txtKullaniciAdi.Text)
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;
            if (btn == txtRol)
            {
                var entity = ShowListForms<RolListForm>
                    .ShowDialogListForm(KartTuru.Rol, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((Rol)entity).RolAdi;
            }
            else if (btn == txtSube)
            {
                // Yönetici olmayan kullanıcı şubesini değiştiremez (bkz. constructor).
                if (AnaForm.KullaniciSubeId.HasValue) return;

                var entity = ShowListForms<SubeListForm>
                    .ShowDialogListForm(KartTuru.Sube, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((SubeL)entity).SubeAdi;
            }
        }

        /// <summary>
        /// Şifre doğrulaması: yeni kayıtta şifre zorunlu, şifre/tekrar eşleşmeli.
        /// </summary>
        private bool SifreGecerliMi()
        {
            if (BaseIslemTuru == IslemTuru.EntityInsert && string.IsNullOrEmpty(txtSifre.Text))
            {
                Messages.HataliVeriMesaji("Şifre");
                return false;
            }

            if (txtSifre.Text != txtSifreTekrar.Text)
            {
                Messages.UyariMesaji("Şifre ve şifre tekrarı aynı olmalıdır.");
                return false;
            }

            return true;
        }

        protected override bool EntityInsert()
        {
            if (!SifreGecerliMi()) return false;
            return ((KullaniciBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod)
                && kullaniciYetkileriTable.Kaydet();
        }

        protected override bool EntityUpdate()
        {
            if (!SifreGecerliMi()) return false;
            return ((KullaniciBll)bll).Update(oldEntity, currentEntity,
                    x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id)
                && kullaniciYetkileriTable.Kaydet();
        }

        protected internal override void ButonEnabledDurumu()
        {
            if (!isLoaded) return;

            GeneralFunctions.ButtonEnabledDurumu(
                btnYeni, btnKaydet, btnGeriAl, btnSil, oldEntity, currentEntity, kullaniciYetkileriTable.TableValueChanged);
        }

        // ── Şifreyi E-Postayla Gönder ────────────────────────────────────────

        private void MailGonderTiklandi()
        {
            if (BaseIslemTuru == IslemTuru.EntityInsert)
            {
                Messages.UyariMesaji("Mail göndermeden önce kullanıcıyı kaydediniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                Messages.UyariMesaji("Kullanıcının e-posta adresi girilmemiş.");
                return;
            }

            var sifreliSifre = ((KullaniciBll)bll).MevcutSifreGetir(id);
            if (string.IsNullOrEmpty(sifreliSifre)) return;

            var sifre = sifreliSifre.Decrypt(txtKullaniciAdi.Text).ConvertToSecureString();
            var rolAdi = txtRol.EditValue?.ToString() ?? string.Empty;

            if (txtKullaniciAdi.Text.SifreMailiGonder(rolAdi, txtEmail.Text, sifre, null))
                Messages.BilgiMesaji("Kullanıcı bilgileri e-posta ile gönderildi.");
        }

        protected override void Button_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnMailGonder) MailGonderTiklandi();
        }

        // Designer: myDataLayoutControl1, txtKullaniciAdi, txtAdi, txtSoyadi, txtEmail,
        // txtRol (MyButtonEdit), txtSifre, txtSifreTekrar, txtAciklama, tglDurum, btnMailGonder
    }
}
