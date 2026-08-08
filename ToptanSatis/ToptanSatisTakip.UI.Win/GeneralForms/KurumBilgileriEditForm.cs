// =============================================================================
// DOSYA   : KurumBilgileriEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / GeneralForms
// AMAÇ    : Kurum/firma bilgileri düzenleme formu. Sistemde tek kayıt bulunur
//           (Fatura/İrsaliye/Makbuz başlıklarında görünen firma bilgileri).
//           ListForm'u yoktur — AnaForm ribbon'undan doğrudan açılır.
//           Yeni/Sil butonları anlamsız olduğundan gizlenir; kayıt yoksa
//           ilk açılışta otomatik Insert moduna geçer.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.GeneralForms
{
    public partial class KurumBilgileriEditForm : BaseEditForm
    {
        public KurumBilgileriEditForm()
        {
            InitializeComponent();
            bll = new KurumBilgileriBll(this);
            kartTuru = KartTuru.Kurum;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Kurum Bilgileri";
            HideItems = new DevExpress.XtraBars.BarItem[] { btnYeni, btnSil };
            EventsLoad();
        }

        protected internal override void Yukle()
        {
            oldEntity = ((KurumBilgileriBll)bll).Single(null) ?? new KurumBilgileriS();
            BaseIslemTuru = oldEntity.Id == 0 ? IslemTuru.EntityInsert : IslemTuru.EntityUpdate;

            NesneyiKontrollereBagla();
            if (BaseIslemTuru != IslemTuru.EntityInsert) return;

            id = BaseIslemTuru.IdOlustur(oldEntity);
            txtKod.Text = "KURUM";
            txtKurumAdi.Focus();
        }

        protected override void NesneyiKontrollereBagla()
        {
            var e = (KurumBilgileriS)oldEntity;
            id = e.Id;

            txtKod.Text = e.Kod;
            txtKurumAdi.Text = e.KurumAdi;
            txtVergiNo.Text = e.VergiNo;
            txtVergiDairesi.Text = e.VergiDairesi;
            txtAdres.Text = e.Adres;
            txtSehir.Text = e.Sehir;
            txtTelefon.Text = e.Telefon;
            txtFax.Text = e.Fax;
            txtEmail.Text = e.Email;
            txtWeb.Text = e.Web;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new KurumBilgileri
            {
                Id = id,
                Kod = txtKod.Text,
                KurumAdi = txtKurumAdi.Text,
                VergiNo = txtVergiNo.Text,
                VergiDairesi = txtVergiDairesi.Text,
                Adres = txtAdres.Text,
                Sehir = txtSehir.Text,
                Telefon = txtTelefon.Text,
                Fax = txtFax.Text,
                Email = txtEmail.Text,
                Web = txtWeb.Text
            };
            ButonEnabledDurumu();
        }
    }
}
