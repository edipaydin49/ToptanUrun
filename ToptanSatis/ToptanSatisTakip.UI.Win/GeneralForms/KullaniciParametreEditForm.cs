// =============================================================================
// DOSYA   : KullaniciParametreEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / GeneralForms
// AMAÇ    : Kullanıcıya özel uygulama ayarları — varsayılan kasa/banka hesabı,
//           rapor kapatma onayı, grid renkleri, arka plan resmi. Her kullanıcının
//           tek bir kaydı olur (KullaniciParametre.KullaniciId). ListForm'u
//           yoktur, AnaForm ribbon'undan doğrudan açılır. Yeni/Sil gizlenir.
//
//           NOT: Uygulamada henüz gerçek bir giriş (login) ekranı olmadığından
//           AnaForm.KullaniciId her zaman 0'dır — bu form şimdilik o "varsayılan
//           kullanıcı" (Id=0) satırını okur/yazar. Gerçek giriş eklendiğinde
//           kod değişikliği gerekmeden doğru kullanıcıya geçer.
// =============================================================================

using System.Drawing;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BankaHesapForms;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.KasaForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.GeneralForms
{
    public partial class KullaniciParametreEditForm : BaseEditForm
    {
        private string _kod;

        public KullaniciParametreEditForm()
        {
            InitializeComponent();
            bll = new KullaniciParametreBll(this);
            kartTuru = KartTuru.KullaniciParametre;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Kullanıcı Ayarlarım";
            HideItems = new DevExpress.XtraBars.BarItem[] { btnYeni, btnSil };

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            oldEntity = ((KullaniciParametreBll)bll).Single(x => x.KullaniciId == AnaForm.KullaniciId)
                ?? new KullaniciParametreS { KullaniciId = AnaForm.KullaniciId };
            BaseIslemTuru = oldEntity.Id == 0 ? IslemTuru.EntityInsert : IslemTuru.EntityUpdate;
            // id burada ayarlanmazsa (Insert dalı hariç hiçbir yerde atanmıyordu)
            // 0 kalıyor; Kaydet'te currentEntity.Id=0 ile UPDATE ... WHERE Id=0
            // çalışıyor, mevcut kayda (gerçek Id'si 0 değil) hiç dokunmadan
            // "0 rows affected" concurrency hatası veriyordu.
            id = oldEntity.Id;
            _kod = ((KullaniciParametreS)oldEntity).Kod;

            NesneyiKontrollereBagla();

            if (BaseIslemTuru == IslemTuru.EntityInsert)
            {
                id = BaseIslemTuru.IdOlustur(oldEntity);
                if (string.IsNullOrEmpty(_kod))
                    _kod = ((KullaniciParametreBll)bll).YeniKodVer();
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (KullaniciParametreS)oldEntity;

            txtDefaultBankaHesap.Id = e.DefaultBankaHesapId;
            txtDefaultBankaHesap.EditValue = e.DefaultBankaHesapAdi;
            txtDefaultKasaHesap.Id = e.DefaultKasaHesapId;
            txtDefaultKasaHesap.EditValue = e.DefaultKasaHesapAdi;
            tglRaporlariOnayAlmadanKapat.IsOn = e.RaporlariOnayAlmadanKapat;
            ceBaslikRengi.Color = Color.FromArgb(e.TableViewCaptionForeColor);
            ceKolonBasligiRengi.Color = Color.FromArgb(e.TableColumnHeaderForeColor);
            ceBandPanelRengi.Color = Color.FromArgb(e.TableBandPanelForeColor);
            imgArkaPlanResim.EditValue = e.ArkaPlanResim;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new KullaniciParametre
            {
                Id = id,
                Kod = _kod,
                KullaniciId = AnaForm.KullaniciId,
                DefaultBankaHesapId = txtDefaultBankaHesap.Id,
                DefaultKasaHesapId = txtDefaultKasaHesap.Id,
                RaporlariOnayAlmadanKapat = tglRaporlariOnayAlmadanKapat.IsOn,
                TableViewCaptionForeColor = ceBaslikRengi.Color.ToArgb(),
                TableColumnHeaderForeColor = ceKolonBasligiRengi.Color.ToArgb(),
                TableBandPanelForeColor = ceBandPanelRengi.Color.ToArgb(),
                ArkaPlanResim = imgArkaPlanResim.EditValue as byte[]
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtDefaultBankaHesap)
            {
                var entity = ShowListForms<BankaHesapListForm>
                    .ShowDialogListForm(KartTuru.BankaHesap, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((BankaHesapL)entity).HesapAdi;
            }
            else if (btn == txtDefaultKasaHesap)
            {
                var entity = ShowListForms<KasaListForm>
                    .ShowDialogListForm(KartTuru.Kasa, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((KasaL)entity).KasaAdi;
            }
        }

        // Designer: myDataLayoutControl1, txtDefaultBankaHesap/txtDefaultKasaHesap
        // (MyButtonEdit), tglRaporlariOnayAlmadanKapat (MyToggleSwitch),
        // ceBaslikRengi/ceKolonBasligiRengi/ceBandPanelRengi (MyColorPickEdit),
        // imgArkaPlanResim (MyPictureEdit)
    }
}
