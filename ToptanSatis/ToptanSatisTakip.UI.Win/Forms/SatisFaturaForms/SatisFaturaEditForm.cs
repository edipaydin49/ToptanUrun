// =============================================================================
// DOSYA   : SatisFaturaEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SatisFaturaForms
// AMAÇ    : Satış faturası kartı düzenleme formu. Başlık alanlarının altında
//           serbestçe satır eklenip silinebilen bir kalem alt tablosu
//           (satisFaturaKalemleriTable, BaseTablo türevi) barındırır.
//           Kalemler değiştikçe AraToplam/İndirimTutarı/KdvHariçTutar/
//           KdvTutarı/GenelToplam başlık alanları otomatik güncellenir.
//
//           SatisFaturaBll.Insert(fatura, kullaniciId) özel overload'u
//           kaydetme sırasında otomatik muhasebe fişi oluşturur — bu yüzden
//           EntityInsert() default IBaseGenelBll.Insert() yerine bu overload'ı
//           çağırır. İptal edilmiş fatura düzenlenemez; ayrı "İptal Et"
//           butonu SatisFaturaBll.IptalEt() ile ters muhasebe fişi oluşturur.
// =============================================================================

using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraBars;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.CariForms;
using ToptanSatisTakip.UI.Win.Forms.OzelKodForms;
using ToptanSatisTakip.UI.Win.Forms.PlasiyerForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.SatisFaturaForms
{
    public partial class SatisFaturaEditForm : BaseEditForm
    {
        public SatisFaturaEditForm() : this(false) { }

        /// <summary>
        /// donusturmedenGeldi = true ise (Sipariş/İrsaliye → Fatura dönüştürme
        /// akışı) Kaydet/GeriAl, hiçbir alan değiştirilmeden de aktif açılır —
        /// bkz. BaseEditForm.KaydetBaslangictaAktif.
        /// </summary>
        public SatisFaturaEditForm(bool donusturmedenGeldi)
        {
            InitializeComponent();
            bll = new SatisFaturaBll(this);
            kartTuru = KartTuru.SatisFaturasi;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Satış Faturası";
            KaydetBaslangictaAktif = donusturmedenGeldi;
            txtSube.Properties.ReadOnly = AnaForm.KullaniciSubeId.HasValue;

            cmbFaturaTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<FaturaTuru>().Where(x =>
                x.Key == FaturaTuru.SatisFaturasi || x.Key == FaturaTuru.SatisIadeFaturasi))
                cmbFaturaTuru.Properties.Items.Add(item.Value);

            cmbKdvSekli.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<KdvSekli>())
                cmbKdvSekli.Properties.Items.Add(item.Value);

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new SatisFatura();
                    id = BaseIslemTuru.IdOlustur((SatisFatura)oldEntity);
                    txtFaturaNo.Text = ((SatisFaturaBll)bll).YeniKodVer();
                    cmbFaturaTuru.EditValue = FaturaTuru.SatisFaturasi.ToName();
                    txtCari.Id = null; txtCari.EditValue = null;
                    txtPlasiyer.Id = null; txtPlasiyer.EditValue = null;
                    txtSube.Id = AnaForm.KullaniciSubeId;
                    txtSube.EditValue = AnaForm.KullaniciSubeId.HasValue ? AnaForm.KullaniciSubeAdi : null;
                    txtOzelKod1.Id = null; txtOzelKod1.EditValue = null;
                    txtOzelKod2.Id = null; txtOzelKod2.EditValue = null;
                    txtFaturaTarihi.DateTime = DateTime.Now;
                    cmbKdvSekli.EditValue = KdvSekli.Haric.ToName();
                    txtFaturaAdres.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    btnIptalEt.Enabled = false;
                    btnGeriOdemeYap.Enabled = false;
                }
                else
                {
                    oldEntity = ((SatisFaturaBll)bll).Single(FilterFunctions.Filter<SatisFatura>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }

            TabloYukle();
        }

        protected override void TabloYukle()
        {
            satisFaturaKalemleriTable.OwnerForm = this;
            satisFaturaKalemleriTable.Yukle();
        }

        /// <summary>Yeni kalem satırı eklenince varsayılan KDV şekli olarak kullanılır.</summary>
        public KdvSekli FaturaKdvSekli()
            => (cmbKdvSekli.EditValue?.ToString() ?? string.Empty).GetEnum<KdvSekli>();

        /// <summary>
        /// Kalem alt tablosundaki silinmemiş satırların toplamından başlıktaki
        /// salt-okunur toplam alanlarını günceller.
        /// </summary>
        public void ToplamlariGuncelle()
        {
            txtAraToplam.Value = satisFaturaKalemleriTable.AraToplam();
            txtIndirimTutari.Value = satisFaturaKalemleriTable.IndirimTutariToplam();
            txtKdvHaricTutar.Value = satisFaturaKalemleriTable.KdvHaricTutarToplam();
            txtKdvTutari.Value = satisFaturaKalemleriTable.KdvTutariToplam();
            txtGenelToplam.Value = satisFaturaKalemleriTable.GenelToplam();
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (SatisFaturaS)oldEntity;
            txtFaturaNo.Text = e.Kod;
            cmbFaturaTuru.EditValue = e.FaturaTuru.ToName();
            txtCari.Id = e.CariId;
            txtCari.EditValue = e.CariAdi;
            txtPlasiyer.Id = e.PlasiyerId;
            txtPlasiyer.EditValue = e.PlasiyerAdi;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtOzelKod1.Id = e.OzelKod1Id;
            txtOzelKod1.EditValue = e.OzelKod1Adi;
            txtOzelKod2.Id = e.OzelKod2Id;
            txtOzelKod2.EditValue = e.OzelKod2Adi;
            txtFaturaTarihi.DateTime = e.FaturaTarihi;
            cmbKdvSekli.EditValue = e.KdvSekli.ToName();
            txtFaturaAdres.Text = e.FaturaAdres;
            txtAciklama.Text = e.Aciklama;

            btnIptalEt.Enabled = !e.Iptal;
            dataLayoutControl.Enabled = !e.Iptal;

            // Geri ödeme yalnızca iade faturalarında ve iptal edilmemiş
            // kayıtlarda anlamlıdır.
            btnGeriOdemeYap.Enabled = !e.Iptal && e.FaturaTuru == FaturaTuru.SatisIadeFaturasi;
        }

        protected override void GuncelNesneOlustur()
        {
            var faturaTuruStr = cmbFaturaTuru.EditValue?.ToString() ?? string.Empty;
            var kdvSekliStr = cmbKdvSekli.EditValue?.ToString() ?? string.Empty;
            var eskiFatura = oldEntity as SatisFaturaS;

            currentEntity = new SatisFatura
            {
                Id = id,
                Kod = txtFaturaNo.Text,
                FaturaTuru = faturaTuruStr.GetEnum<FaturaTuru>(),
                FaturaTarihi = txtFaturaTarihi.DateTime,
                CariId = txtCari.Id ?? 0,
                SiparisId = eskiFatura?.SiparisId,
                PlasiyerId = txtPlasiyer.Id,
                SubeId = txtSube.Id ?? 0,
                FaturaAdres = txtFaturaAdres.Text,
                AraToplam = txtAraToplam.Value,
                IndirimTutari = txtIndirimTutari.Value,
                KdvHaricTutar = txtKdvHaricTutar.Value,
                KdvTutari = txtKdvTutari.Value,
                GenelToplam = txtGenelToplam.Value,
                KdvSekli = kdvSekliStr.GetEnum<KdvSekli>(),
                Iptal = eskiFatura?.Iptal ?? false,
                IptalTarihi = eskiFatura?.IptalTarihi,
                OzelKod1Id = txtOzelKod1.Id,
                OzelKod2Id = txtOzelKod2.Id,
                Aciklama = txtAciklama.Text
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtCari)
            {
                var entity = ShowListForms<CariListForm>.ShowDialogListForm(KartTuru.Cari, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((CariL)entity).CariAdi;
            }
            else if (btn == txtPlasiyer)
            {
                var entity = ShowListForms<PlasiyerListForm>.ShowDialogListForm(KartTuru.Plasiyer, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                var p = (PlasiyerL)entity;
                btn.EditValue = p.Adi + " " + p.Soyadi;
            }
            else if (btn == txtSube)
            {
                if (AnaForm.KullaniciSubeId.HasValue) return;
                var entity = ShowListForms<SubeListForm>.ShowDialogListForm(KartTuru.Sube, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((SubeL)entity).SubeAdi;
            }
            else if (btn == txtOzelKod1 || btn == txtOzelKod2)
            {
                var entity = ShowListForms<OzelKodListForm>.ShowDialogListForm(KartTuru.OzelKod, btn.Id, KartTuru.SatisFaturasi);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((OzelKodL)entity).OzelKodAdi;
            }
        }

        private bool KalemlerGecerliMi()
        {
            if (satisFaturaKalemleriTable.Tablo.DataController.ListSource
                    .Cast<SatisFaturaKalemleriS>().Any(x => !x.Delete)) return true;
            Messages.UyariMesaji("En az bir fatura kalemi giriniz.");
            return false;
        }

        protected override bool EntityInsert()
        {
            if (!KalemlerGecerliMi()) return false;
            if (!satisFaturaKalemleriTable.KarMarjiUyarisiOnaylandiMi()) return false;
            return ((SatisFaturaBll)bll).Insert((SatisFatura)currentEntity, AnaForm.KullaniciId)
                && satisFaturaKalemleriTable.Kaydet();
        }

        protected override bool EntityUpdate()
        {
            // NOT: SatisFaturaS yerine base SatisFatura'ya cast edilir — Iptal
            // her iki tipte de var olan bir entity alanı; oldEntity bir kayıttan
            // sonra (BaseEditForm.KayitSonrasiIslemler) ham SatisFatura'ya
            // dönüşebiliyor, SatisFaturaS'e sabit cast orada InvalidCastException
            // atıyordu.
            if (((SatisFatura)oldEntity).Iptal)
            {
                Messages.UyariMesaji("İptal edilmiş fatura düzenlenemez.");
                return false;
            }
            if (!KalemlerGecerliMi()) return false;
            if (!satisFaturaKalemleriTable.KarMarjiUyarisiOnaylandiMi()) return false;

            return ((SatisFaturaBll)bll).Update(oldEntity, currentEntity,
                    x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id)
                && satisFaturaKalemleriTable.Kaydet();
        }

        protected internal override void ButonEnabledDurumu()
        {
            if (!isLoaded) return;

            GeneralFunctions.ButtonEnabledDurumu(
                btnYeni, btnKaydet, btnGeriAl, btnSil, oldEntity, currentEntity, satisFaturaKalemleriTable.TableValueChanged);

            ZorlaKaydetAktifUygula();
        }

        private void IptalEtTiklandi()
        {
            if (BaseIslemTuru == IslemTuru.EntityInsert)
            {
                Messages.UyariMesaji("İptal etmeden önce faturayı kaydediniz.");
                return;
            }

            if (!((SatisFaturaBll)bll).IptalEt(id, AnaForm.KullaniciId)) return;

            Messages.BilgiMesaji("Fatura iptal edildi.");
            refreshYapilacak = true;
            Yukle();
        }

        // ── Geri Ödeme ───────────────────────────────────────────────────────

        /// <summary>
        /// İade faturası karşılığında müşteriye nakit/banka geri ödeme yapar.
        /// Önerilen tutar = fatura toplamı - bu faturaya daha önce yapılmış
        /// geri ödemelerin toplamı (kısmi/tekrarlı geri ödemeye izin verir).
        /// </summary>
        private void GeriOdemeYapTiklandi()
        {
            if (BaseIslemTuru == IslemTuru.EntityInsert)
            {
                Messages.UyariMesaji("Geri ödeme yapmadan önce faturayı kaydediniz.");
                return;
            }

            var fatura = (SatisFaturaS)oldEntity;
            if (fatura.FaturaTuru != FaturaTuru.SatisIadeFaturasi)
            {
                Messages.UyariMesaji("Geri ödeme yalnızca iade faturalarında yapılabilir.");
                return;
            }
            if (fatura.Iptal)
            {
                Messages.UyariMesaji("İptal edilmiş fatura için geri ödeme yapılamaz.");
                return;
            }

            decimal yapilanToplam;
            using (var geriOdemeBll = new GeriOdemeBilgileriBll())
                yapilanToplam = geriOdemeBll.List(x => x.FaturaId == id)
                    .Cast<GeriOdemeBilgileriL>().Sum(x => x.Tutar);

            var kalan = fatura.GenelToplam - yapilanToplam;
            if (kalan <= 0)
            {
                Messages.UyariMesaji("Bu fatura için geri ödenecek tutar kalmadı.");
                return;
            }

            using (var frm = new GeriOdemeYapForm(id, kalan))
            {
                if (frm.ShowDialog() != DialogResult.OK) return;

                using (var geriOdemeBll = new GeriOdemeBilgileriBll())
                {
                    if (!geriOdemeBll.GeriOdemeYap(
                            frm.Sonuc, fatura.CariId, fatura.SubeId, AnaForm.KullaniciId, fatura.Kod))
                    {
                        Messages.HataMesaji("Geri ödeme kaydedilemedi.");
                        return;
                    }
                }
            }

            Messages.BilgiMesaji("Geri ödeme kaydedildi.");
        }

        // ── Çek/Senet Ekle ───────────────────────────────────────────────────
        //
        // Daha önce bu faturaya çek/senet kaydetmenin HİÇ yolu yoktu —
        // Çek/Senet Portföyü ekranı (CekSenetPortfoyListForm) salt okunurdu
        // ve "ödeme belgeleri fatura kesilince otomatik oluşur" varsayımıyla
        // yazılmıştı, ama o otomasyon hiç yoktu (OdemeBilgileriBll'de Insert
        // bile tanımlı değildi). Bu buton o eksik girişi tamamlıyor.

        private void CekSenetEkleTiklandi()
        {
            if (BaseIslemTuru == IslemTuru.EntityInsert)
            {
                Messages.UyariMesaji("Çek/Senet eklemeden önce faturayı kaydediniz.");
                return;
            }

            var fatura = (SatisFaturaS)oldEntity;
            if (fatura.Iptal)
            {
                Messages.UyariMesaji("İptal edilmiş fatura için çek/senet eklenemez.");
                return;
            }

            using (var frm = new CekSenetEkleForm(id, fatura.GenelToplam))
            {
                if (frm.ShowDialog() != DialogResult.OK) return;

                using (var odemeBll = new OdemeBilgileriBll())
                {
                    if (!odemeBll.InsertSingle(frm.Sonuc))
                    {
                        Messages.HataMesaji("Çek/Senet kaydedilemedi.");
                        return;
                    }
                }
            }

            Messages.BilgiMesaji("Çek/Senet kaydedildi. Çek/Senet Portföyü ekranından takip edebilirsiniz.");
        }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnIptalEt) IptalEtTiklandi();
            else if (e.Item == btnGeriOdemeYap) GeriOdemeYapTiklandi();
            else if (e.Item == btnCekSenetEkle) CekSenetEkleTiklandi();
        }

        // Designer: myDataLayoutControl1 (başlık alanları),
        // satisFaturaKalemleriTable (kalem alt tablosu, BaseTablo türevi),
        // btnIptalEt, btnGeriOdemeYap, btnCekSenetEkle
    }
}
