// =============================================================================
// DOSYA   : MesajAyarlariEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / GeneralForms
// AMAÇ    : WhatsApp/SMS ödeme hatırlatma ayarlarını girme/düzenleme ekranı.
//           EFaturaApiAyarlariEditForm/MailParametreEditForm/KurumBilgileriEditForm
//           ile AYNI singleton kart deseni — sistemde tek kayıt bulunur.
//           Bağlantı testi YOK (henüz gerçek bir API sağlayıcısı entegre
//           edilmedi — bkz. IMesajGonderici dosya başı yorumu).
// =============================================================================

using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.GeneralForms
{
    public partial class MesajAyarlariEditForm : BaseEditForm
    {
        public MesajAyarlariEditForm()
        {
            InitializeComponent();
            bll = new MesajAyarlariBll(this);
            kartTuru = KartTuru.MesajAyarlari;
            dataLayoutControl = myDataLayoutControl1;
            Text = "WhatsApp/SMS Hatırlatma Ayarları";
            HideItems = new DevExpress.XtraBars.BarItem[] { btnYeni, btnSil };

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            oldEntity = ((MesajAyarlariBll)bll).Single(null) ?? new MesajAyarlari();
            BaseIslemTuru = oldEntity.Id == 0 ? IslemTuru.EntityInsert : IslemTuru.EntityUpdate;

            NesneyiKontrollereBagla();
            if (BaseIslemTuru != IslemTuru.EntityInsert) return;

            id = BaseIslemTuru.IdOlustur(oldEntity);
            txtKod.Text = "MESAJ";
            txtSaglayici.Focus();
        }

        protected override void NesneyiKontrollereBagla()
        {
            var e = (MesajAyarlari)oldEntity;
            id = e.Id;
            txtKod.Text = e.Kod;
            txtSaglayici.Text = e.Saglayici;
            txtApiAnahtari.Text = string.Empty;
            txtGonderenNumara.Text = e.GonderenNumara;
            tglAktif.IsOn = e.Aktif;
            txtSablonMetni.Text = e.SablonMetni;
        }

        protected override void GuncelNesneOlustur()
        {
            var mevcutAnahtarSifreli = ((MesajAyarlari)oldEntity).ApiAnahtari;

            currentEntity = new MesajAyarlari
            {
                Id = id,
                Kod = txtKod.Text,
                Saglayici = txtSaglayici.Text,
                ApiAnahtari = string.IsNullOrWhiteSpace(txtApiAnahtari.Text)
                    ? mevcutAnahtarSifreli
                    : txtApiAnahtari.Text.Encrypt(id + txtKod.Text),
                GonderenNumara = txtGonderenNumara.Text,
                Aktif = tglAktif.IsOn,
                SablonMetni = txtSablonMetni.Text
            };

            ButonEnabledDurumu();
        }
    }
}
