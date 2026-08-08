// =============================================================================
// DOSYA   : MuhasebeFisiEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / MuhasebeFisiForms
// AMAÇ    : Muhasebe fişi görüntüleme formu — SALT OKUNUR. Fişler
//           MuhasebeOtomasyonBll tarafından fatura/makbuz kesildiğinde
//           otomatik ve dengeli (borç=alacak) oluşturulur; bu ekrandan elle
//           oluşturulamaz/değiştirilemez/silinemez — sadece incelenir.
//           Başlık alanlarının altında salt okunur kalem grid'i
//           (muhasebeFisKalemleriTable, BaseTablo türevi) bulunur.
// =============================================================================

using DevExpress.XtraBars;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.MuhasebeFisiForms
{
    public partial class MuhasebeFisiEditForm : BaseEditForm
    {
        public MuhasebeFisiEditForm()
        {
            InitializeComponent();
            bll = new MuhasebeFisiBll(this);
            kartTuru = KartTuru.MuhasebeFisi;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Muhasebe Fişi";

            // Salt okunur görüntüleme — Yeni/Geri Al/Sil bu ekranda anlamsız/tehlikeli
            // (Sil, bll'in IBaseCommonBll.Delete()'ini tetikleyip fişi silebilirdi).
            btnYeni.Visibility = BarItemVisibility.Never;
            btnYeni.Enabled = false;
            btnGeriAl.Visibility = BarItemVisibility.Never;
            btnGeriAl.Enabled = false;
            btnSil.Visibility = BarItemVisibility.Never;
            btnSil.Enabled = false;

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            oldEntity = ((MuhasebeFisiBll)bll).Single(FilterFunctions.Filter<MuhasebeFisi>(id));
            if (oldEntity == null) return;
            NesneyiKontrollereBagla();

            TabloYukle();
        }

        protected override void TabloYukle()
        {
            muhasebeFisKalemleriTable.OwnerForm = this;
            muhasebeFisKalemleriTable.Yukle();
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (MuhasebeFisiS)oldEntity;
            txtFisNo.Text = e.Kod;
            txtFisTuru.Text = MuhasebeFisiBll.FisTuruAdi(e.FisTuru);
            txtFisTarihi.DateTime = e.FisTarihi;
            txtKaynakBelgeNo.Text = e.KaynakBelgeNo;
            txtSubeAdi.Text = e.SubeAdi;
            txtKullaniciAdi.Text = e.KullaniciAdi;
            txtAciklama.Text = e.Aciklama;

            // Fiş otomatik oluşturulur — hiçbir alan değiştirilemez.
            dataLayoutControl.Enabled = false;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = oldEntity;
            ButonEnabledDurumu();
        }

        protected internal override void ButonEnabledDurumu()
        {
            // Salt okunur ekran — Kaydet/Yeni/GeriAl/Sil hiçbir zaman aktif olmaz.
        }

        protected override bool EntityInsert()
        {
            Messages.UyariMesaji("Muhasebe fişleri elle oluşturulamaz — otomatik oluşturulur.");
            return false;
        }

        protected override bool EntityUpdate()
        {
            Messages.UyariMesaji("Kaydedilen muhasebe fişi değiştirilemez.");
            return false;
        }

        protected override void EntityDelete()
            => Messages.UyariMesaji("Muhasebe fişi silinemez.");

        // Designer: myDataLayoutControl1 (salt okunur başlık alanları),
        // muhasebeFisKalemleriTable (salt okunur kalem alt tablosu, BaseTablo türevi)
    }
}
