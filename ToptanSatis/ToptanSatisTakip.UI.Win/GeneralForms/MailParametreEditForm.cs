// =============================================================================
// DOSYA   : MailParametreEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / GeneralForms
// AMAÇ    : E-posta (SMTP) gönderim parametreleri düzenleme formu. Sistemde
//           tek kayıt bulunur — tahsilat hatırlatma/vade uyarısı gibi otomatik
//           bildirimler bu ayarlarla gönderilir. ListForm'u yoktur, AnaForm
//           ribbon'undan doğrudan açılır. Yeni/Sil butonları gizlenir.
//
//           Şifre alanı KullaniciEditForm'daki desenle aynı: ekranda hiçbir
//           zaman şifrenin çözülmüş hali gösterilmez, alan boş bırakılır;
//           boş kaydedilirse mevcut (şifreli) değer korunur, doldurulursa
//           Crypto.Encrypt ile yeniden şifrelenir.
// =============================================================================

using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.GeneralForms
{
    public partial class MailParametreEditForm : BaseEditForm
    {
        public MailParametreEditForm()
        {
            InitializeComponent();
            bll = new MailParametreBll(this);
            kartTuru = KartTuru.MailParametre;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Mail Parametreleri";
            HideItems = new DevExpress.XtraBars.BarItem[] { btnYeni, btnSil };

            cmbSslKullan.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<EvetHayir>())
                cmbSslKullan.Properties.Items.Add(item.Value);

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            oldEntity = ((MailParametreBll)bll).Single(null) ?? new MailParametre();
            BaseIslemTuru = oldEntity.Id == 0 ? IslemTuru.EntityInsert : IslemTuru.EntityUpdate;

            NesneyiKontrollereBagla();
            if (BaseIslemTuru != IslemTuru.EntityInsert) return;

            id = BaseIslemTuru.IdOlustur(oldEntity);
            txtKod.Text = "MAIL";
            cmbSslKullan.EditValue = EvetHayir.Evet.ToName();
            txtEmail.Focus();
        }

        protected override void NesneyiKontrollereBagla()
        {
            var e = (MailParametre)oldEntity;
            id = e.Id;

            txtKod.Text = e.Kod;
            txtEmail.Text = e.Email;
            txtSifre.Text = string.Empty;
            txtPortNo.Value = e.PortNo;
            txtHost.Text = e.Host;
            cmbSslKullan.EditValue = e.SslKullan.ToName();
        }

        protected override void GuncelNesneOlustur()
        {
            var mevcutSifre = ((MailParametre)oldEntity).Sifre;

            currentEntity = new MailParametre
            {
                Id = id,
                Kod = txtKod.Text,
                Email = txtEmail.Text,
                Sifre = string.IsNullOrWhiteSpace(txtSifre.Text)
                    ? mevcutSifre
                    : txtSifre.Text.Encrypt(id + txtKod.Text),
                PortNo = (int)txtPortNo.Value,
                Host = txtHost.Text,
                SslKullan = (cmbSslKullan.EditValue?.ToString() ?? string.Empty).GetEnum<EvetHayir>()
            };
            ButonEnabledDurumu();
        }
    }
}
