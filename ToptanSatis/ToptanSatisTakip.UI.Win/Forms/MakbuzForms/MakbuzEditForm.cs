// =============================================================================
// DOSYA   : MakbuzEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / MakbuzForms
// AMAÇ    : Makbuz düzenleme formu — Tahsilat/Ödeme/Virman türlerini tek
//           ekrandan destekler (MakbuzTuru enum'unun geri kalan İade/Mahsup/
//           Avans türleri ve çek/senet portföy takibi bu fazın kapsamı dışıdır).
//
//           Hesap Türü (Kasa/Banka) seçimine göre txtHesap butonu dinamik
//           olarak KasaListForm veya BankaHesapListForm açar; seçilen Id
//           HesapTuru'na göre KasaHesapId/BankaHesapId alanlarından birine
//           yazılır. txtCariHesap her zaman ayrı bir Cari seçimidir —
//           Tahsilat/Ödeme için parayı veren/alan tarafı, Virman için
//           opsiyoneldir (Kasa/Banka arası öz kaynak transferinde cari yoktur).
//
//           Kaydedilince MakbuzBll.Insert(makbuz, kullaniciId) otomatik
//           muhasebe fişi oluşturur (bkz. MuhasebeOtomasyonBll). Kaydedilen
//           makbuz DEĞİŞTİRİLEMEZ — muhasebe fişi otomatik ters kayıt akışı
//           bu fazda yok, bu yüzden Update engellenir (StokHareketleri'ndeki
//           "kaydedilen hareket sabittir" mantığıyla aynı gerekçe).
// =============================================================================

using System;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BankaHesapForms;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.CariForms;
using ToptanSatisTakip.UI.Win.Forms.KasaForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.MakbuzForms
{
    public partial class MakbuzEditForm : BaseEditForm
    {
        // Bu formda seçilebilecek 3 makbuz türü (İade/Mahsup/Avans kapsam dışı)
        private static readonly MakbuzTuru[] ManuelTurler =
        {
            MakbuzTuru.TahsilatMakbuzu,
            MakbuzTuru.OdemeMakbuzu,
            MakbuzTuru.VirmanMakbuzu
        };

        // Hesap Türü yalnızca Kasa/Banka — Cari/KrediKarti/Iade/Mahsup/Transfer
        // bu fazın kapsamı dışında (bkz. txtCariHesap ayrı alanı)
        private static readonly MakbuzHesapTuru[] ManuelHesapTurleri =
        {
            MakbuzHesapTuru.Kasa,
            MakbuzHesapTuru.Banka
        };

        public MakbuzEditForm()
        {
            InitializeComponent();
            bll = new MakbuzBll(this);
            kartTuru = KartTuru.TahsilatMakbuzu;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Makbuz Kartı";
            txtSube.Properties.ReadOnly = AnaForm.KullaniciSubeId.HasValue;

            cmbMakbuzTuru.Properties.Items.Clear();
            foreach (var tur in ManuelTurler)
                cmbMakbuzTuru.Properties.Items.Add(tur.ToName());

            cmbHesapTuru.Properties.Items.Clear();
            foreach (var tur in ManuelHesapTurleri)
                cmbHesapTuru.Properties.Items.Add(tur.ToName());

            // Hesap türü değişince, artık geçersiz olan eski hesap seçimi temizlenir
            cmbHesapTuru.EditValueChanged += (s, e) =>
            {
                txtHesap.Id = null;
                txtHesap.EditValue = null;
            };

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Makbuz();
                    id = BaseIslemTuru.IdOlustur((Makbuz)oldEntity);
                    txtMakbuzNo.Text = ((MakbuzBll)bll).YeniKodVer();
                    cmbMakbuzTuru.EditValue = MakbuzTuru.TahsilatMakbuzu.ToName();
                    cmbHesapTuru.EditValue = MakbuzHesapTuru.Kasa.ToName();
                    txtHesap.Id = null; txtHesap.EditValue = null;
                    txtCariHesap.Id = null; txtCariHesap.EditValue = null;
                    txtSube.Id = AnaForm.KullaniciSubeId;
                    txtSube.EditValue = AnaForm.KullaniciSubeId.HasValue ? AnaForm.KullaniciSubeAdi : null;
                    txtTarih.DateTime = DateTime.Now;
                    txtMakbuzToplami.Value = 0;
                    txtAciklama.Text = string.Empty;
                    dataLayoutControl.Enabled = true;
                }
                else
                {
                    oldEntity = ((MakbuzBll)bll).Single(FilterFunctions.Filter<Makbuz>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (MakbuzS)oldEntity;
            txtMakbuzNo.Text = e.Kod;
            cmbMakbuzTuru.EditValue = e.MakbuzTuru.ToName();
            cmbHesapTuru.EditValue = e.HesapTuru.ToName();
            txtHesap.Id = e.HesapTuru == MakbuzHesapTuru.Kasa ? e.KasaHesapId : e.BankaHesapId;
            txtHesap.EditValue = e.HesapAdi;
            txtCariHesap.Id = e.CariHesapId;
            txtCariHesap.EditValue = e.CariAdi;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtTarih.DateTime = e.Tarih;
            txtMakbuzToplami.Value = e.MakbuzToplami;
            txtAciklama.Text = e.Aciklama;

            // Kaydedilen makbuz muhasebe fişi oluşturduğu için değiştirilemez
            dataLayoutControl.Enabled = false;
        }

        protected override void GuncelNesneOlustur()
        {
            var hesapTuru = (cmbHesapTuru.EditValue?.ToString() ?? string.Empty).GetEnum<MakbuzHesapTuru>();

            currentEntity = new Makbuz
            {
                Id = id,
                Kod = txtMakbuzNo.Text,
                Tarih = txtTarih.DateTime,
                MakbuzTuru = (cmbMakbuzTuru.EditValue?.ToString() ?? string.Empty).GetEnum<MakbuzTuru>(),
                HesapTuru = hesapTuru,
                KasaHesapId = hesapTuru == MakbuzHesapTuru.Kasa ? txtHesap.Id : null,
                BankaHesapId = hesapTuru == MakbuzHesapTuru.Banka ? txtHesap.Id : null,
                CariHesapId = txtCariHesap.Id,
                MakbuzToplami = txtMakbuzToplami.Value,
                HareketSayisi = 0,
                SubeId = txtSube.Id ?? 0,
                Aciklama = txtAciklama.Text
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtHesap)
            {
                var hesapTuru = (cmbHesapTuru.EditValue?.ToString() ?? string.Empty).GetEnum<MakbuzHesapTuru>();

                if (hesapTuru == MakbuzHesapTuru.Kasa)
                {
                    var entity = ShowListForms<KasaListForm>.ShowDialogListForm(KartTuru.Kasa, btn.Id);
                    if (entity == null) return;
                    btn.Id = entity.Id;
                    btn.EditValue = ((KasaL)entity).KasaAdi;
                }
                else
                {
                    var entity = ShowListForms<BankaHesapListForm>.ShowDialogListForm(KartTuru.BankaHesap, btn.Id);
                    if (entity == null) return;
                    btn.Id = entity.Id;
                    btn.EditValue = ((BankaHesapL)entity).HesapAdi;
                }
            }
            else if (btn == txtCariHesap)
            {
                var entity = ShowListForms<CariListForm>.ShowDialogListForm(KartTuru.Cari, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((CariL)entity).CariAdi;
            }
            else if (btn == txtSube)
            {
                if (AnaForm.KullaniciSubeId.HasValue) return;
                var entity = ShowListForms<SubeListForm>.ShowDialogListForm(KartTuru.Sube, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((SubeL)entity).SubeAdi;
            }
        }

        private bool GecerliMi()
        {
            if (txtHesap.Id == null) { Messages.SecimHataMesaji("Hesap"); return false; }

            var makbuzTuru = (cmbMakbuzTuru.EditValue?.ToString() ?? string.Empty).GetEnum<MakbuzTuru>();
            if (makbuzTuru != MakbuzTuru.VirmanMakbuzu && txtCariHesap.Id == null)
            {
                Messages.SecimHataMesaji("Cari");
                return false;
            }

            if (txtMakbuzToplami.Value <= 0)
            {
                Messages.HataliVeriMesaji("Makbuz Toplamı");
                return false;
            }

            return true;
        }

        protected override bool EntityInsert()
        {
            if (!GecerliMi()) return false;
            return ((MakbuzBll)bll).Insert((Makbuz)currentEntity, AnaForm.KullaniciId);
        }

        protected override bool EntityUpdate()
        {
            Messages.UyariMesaji("Kaydedilen makbuz değiştirilemez — muhasebe fişi zaten oluşturulmuştur.");
            return false;
        }
    }
}
