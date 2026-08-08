// =============================================================================
// DOSYA   : SatinAlmaFaturaEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SatinAlmaFaturaForms
// AMAÇ    : Satın alma faturası düzenleme formu. Başlık alanlarının altında
//           serbestçe satır eklenip silinebilen bir kalem alt tablosu
//           (satinAlmaFaturaKalemleriTable, BaseTablo türevi) barındırır.
//           Kalemler değiştikçe KdvHaricTutar/KdvTutari/GenelToplam başlık
//           alanları otomatik güncellenir.
//
//           SatinAlmaFaturaBll.Insert(fatura, kullaniciId) özel overload'u
//           kaydetme sırasında otomatik muhasebe fişi oluşturur (153/191/320)
//           — bu yüzden EntityInsert() bu overload'ı çağırır. İptal edilmiş
//           fatura düzenlenemez; ayrı "İptal Et" butonu SatinAlmaFaturaBll.
//           IptalEt() ile Iptal=true işaretler (satış tarafının aksine
//           otomatik ters muhasebe fişi oluşturulmaz — bkz. Bll notu).
// =============================================================================

using System;
using System.Linq;
using DevExpress.XtraBars;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.CariForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.SatinAlmaFaturaForms
{
    public partial class SatinAlmaFaturaEditForm : BaseEditForm
    {
        public SatinAlmaFaturaEditForm()
        {
            InitializeComponent();
            bll = new SatinAlmaFaturaBll(this);
            kartTuru = KartTuru.SatinAlmaFaturasi;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Satın Alma Faturası";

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
                    oldEntity = new SatinAlmaFatura();
                    id = BaseIslemTuru.IdOlustur((SatinAlmaFatura)oldEntity);
                    txtFaturaNo.Text = ((SatinAlmaFaturaBll)bll).YeniKodVer();
                    txtCari.Id = null; txtCari.EditValue = null;
                    txtSube.Id = null; txtSube.EditValue = null;
                    txtFaturaTarihi.DateTime = DateTime.Now;
                    cmbKdvSekli.EditValue = KdvSekli.Haric.ToName();
                    txtAciklama.Text = string.Empty;
                    btnIptalEt.Enabled = false;
                }
                else
                {
                    oldEntity = ((SatinAlmaFaturaBll)bll).Single(FilterFunctions.Filter<SatinAlmaFatura>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }

            TabloYukle();
        }

        protected override void TabloYukle()
        {
            satinAlmaFaturaKalemleriTable.OwnerForm = this;
            satinAlmaFaturaKalemleriTable.Yukle();
        }

        /// <summary>Kalem satırlarının KDV hesaplamasında kullanılır — fatura başlığındaki KDV şekli.</summary>
        public KdvSekli FaturaKdvSekli()
            => (cmbKdvSekli.EditValue?.ToString() ?? string.Empty).GetEnum<KdvSekli>();

        /// <summary>
        /// Kalem alt tablosundaki silinmemiş satırların toplamından başlıktaki
        /// salt-okunur toplam alanlarını günceller.
        /// </summary>
        public void ToplamlariGuncelle()
        {
            txtKdvHaricTutar.Value = satinAlmaFaturaKalemleriTable.KdvHaricTutarToplam();
            txtKdvTutari.Value = satinAlmaFaturaKalemleriTable.KdvTutariToplam();
            txtGenelToplam.Value = satinAlmaFaturaKalemleriTable.GenelToplam();
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (SatinAlmaFaturaS)oldEntity;
            txtFaturaNo.Text = e.Kod;
            txtCari.Id = e.CariId;
            txtCari.EditValue = e.CariAdi;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtFaturaTarihi.DateTime = e.FaturaTarihi;
            cmbKdvSekli.EditValue = e.KdvSekli.ToName();
            txtAciklama.Text = e.Aciklama;

            btnIptalEt.Enabled = !e.Iptal;
            dataLayoutControl.Enabled = !e.Iptal;
        }

        protected override void GuncelNesneOlustur()
        {
            var kdvSekliStr = cmbKdvSekli.EditValue?.ToString() ?? string.Empty;
            var eskiFatura = oldEntity as SatinAlmaFaturaS;

            currentEntity = new SatinAlmaFatura
            {
                Id = id,
                Kod = txtFaturaNo.Text,
                FaturaTarihi = txtFaturaTarihi.DateTime,
                CariId = txtCari.Id ?? 0,
                SatinAlmaSiparisId = eskiFatura?.SatinAlmaSiparisId,
                SubeId = txtSube.Id ?? 0,
                GenelToplam = txtGenelToplam.Value,
                KdvTutari = txtKdvTutari.Value,
                KdvSekli = kdvSekliStr.GetEnum<KdvSekli>(),
                Iptal = eskiFatura?.Iptal ?? false,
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
            else if (btn == txtSube)
            {
                var entity = ShowListForms<SubeListForm>.ShowDialogListForm(KartTuru.Sube, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((SubeL)entity).SubeAdi;
            }
        }

        private bool KalemlerGecerliMi()
        {
            if (satinAlmaFaturaKalemleriTable.Tablo.DataController.ListSource
                    .Cast<SatinAlmaFaturaKalemleriS>().Any(x => !x.Delete)) return true;
            Messages.UyariMesaji("En az bir fatura kalemi giriniz.");
            return false;
        }

        protected override bool EntityInsert()
        {
            if (!KalemlerGecerliMi()) return false;
            return ((SatinAlmaFaturaBll)bll).Insert((SatinAlmaFatura)currentEntity, AnaForm.KullaniciId)
                && satinAlmaFaturaKalemleriTable.Kaydet();
        }

        protected override bool EntityUpdate()
        {
            if (((SatinAlmaFaturaS)oldEntity).Iptal)
            {
                Messages.UyariMesaji("İptal edilmiş fatura düzenlenemez.");
                return false;
            }
            if (!KalemlerGecerliMi()) return false;

            return ((SatinAlmaFaturaBll)bll).Update(oldEntity, currentEntity,
                    x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id)
                && satinAlmaFaturaKalemleriTable.Kaydet();
        }

        protected internal override void ButonEnabledDurumu()
        {
            if (!isLoaded) return;

            GeneralFunctions.ButtonEnabledDurumu(
                btnYeni, btnKaydet, btnGeriAl, btnSil, oldEntity, currentEntity, satinAlmaFaturaKalemleriTable.TableValueChanged);
        }

        private void IptalEtTiklandi()
        {
            if (BaseIslemTuru == IslemTuru.EntityInsert)
            {
                Messages.UyariMesaji("İptal etmeden önce faturayı kaydediniz.");
                return;
            }

            if (!((SatinAlmaFaturaBll)bll).IptalEt(id, AnaForm.KullaniciId)) return;

            refreshYapilacak = true;
            Yukle();
        }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnIptalEt) IptalEtTiklandi();
        }

        // Designer: myDataLayoutControl1 (başlık alanları),
        // satinAlmaFaturaKalemleriTable (kalem alt tablosu, BaseTablo türevi), btnIptalEt
    }
}
