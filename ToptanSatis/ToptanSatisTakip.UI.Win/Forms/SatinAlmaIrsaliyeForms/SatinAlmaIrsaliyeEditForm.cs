// =============================================================================
// DOSYA   : SatinAlmaIrsaliyeEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SatinAlmaIrsaliyeForms
// AMAÇ    : Satın alma irsaliyesi düzenleme formu. Başlık alanlarının
//           altında, serbestçe satır eklenip silinebilen bir mal giriş
//           kalemi alt tablosu (satinAlmaIrsaliyeKalemleriTable, BaseTablo
//           türevi) barındırır. Satıştaki İrsaliye'de olduğu gibi toplam
//           alanı yoktur — salt mal giriş belgesidir.
//
//           SatinAlmaSiparisId/SatinAlmaFaturaId alanları bu formdan
//           düzenlenmez (satıştaki İrsaliyeEditForm'la aynı kapsam kararı —
//           "siparişten irsaliye oluştur" akışı ayrı bir faz), mevcut
//           kayıttaki değer korunur, yeni kayıtta null kalır.
// =============================================================================

using System;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.CariForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.SatinAlmaIrsaliyeForms
{
    public partial class SatinAlmaIrsaliyeEditForm : BaseEditForm
    {
        public SatinAlmaIrsaliyeEditForm()
        {
            InitializeComponent();
            bll = new SatinAlmaIrsaliyeBll(this);
            kartTuru = KartTuru.SatinAlmaIrsaliyesi;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Satın Alma İrsaliye Kartı";

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new SatinAlmaIrsaliye();
                    id = BaseIslemTuru.IdOlustur((SatinAlmaIrsaliye)oldEntity);
                    txtIrsaliyeNo.Text = ((SatinAlmaIrsaliyeBll)bll).YeniKodVer();
                    txtCari.Id = null; txtCari.EditValue = null;
                    txtSube.Id = null; txtSube.EditValue = null;
                    txtIrsaliyeTarihi.DateTime = DateTime.Now;
                    txtAciklama.Text = string.Empty;
                }
                else
                {
                    oldEntity = ((SatinAlmaIrsaliyeBll)bll).Single(FilterFunctions.Filter<SatinAlmaIrsaliye>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }

            TabloYukle();
        }

        protected override void TabloYukle()
        {
            satinAlmaIrsaliyeKalemleriTable.OwnerForm = this;
            satinAlmaIrsaliyeKalemleriTable.Yukle();
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (SatinAlmaIrsaliyeS)oldEntity;
            txtIrsaliyeNo.Text = e.Kod;
            txtCari.Id = e.CariId;
            txtCari.EditValue = e.CariAdi;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtIrsaliyeTarihi.DateTime = e.IrsaliyeTarihi;
            txtAciklama.Text = e.Aciklama;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new SatinAlmaIrsaliye
            {
                Id = id,
                Kod = txtIrsaliyeNo.Text,
                IrsaliyeTarihi = txtIrsaliyeTarihi.DateTime,
                CariId = txtCari.Id ?? 0,
                SatinAlmaSiparisId = (oldEntity as SatinAlmaIrsaliye)?.SatinAlmaSiparisId,
                SatinAlmaFaturaId = (oldEntity as SatinAlmaIrsaliye)?.SatinAlmaFaturaId,
                SubeId = txtSube.Id ?? 0,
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
            if (satinAlmaIrsaliyeKalemleriTable.Tablo.DataController.ListSource
                    .Cast<SatinAlmaIrsaliyeKalemleriS>().Any(x => !x.Delete)) return true;
            Messages.UyariMesaji("En az bir satın alma irsaliye kalemi giriniz.");
            return false;
        }

        protected override bool EntityInsert()
        {
            if (!KalemlerGecerliMi()) return false;
            return ((SatinAlmaIrsaliyeBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod)
                && satinAlmaIrsaliyeKalemleriTable.Kaydet();
        }

        protected override bool EntityUpdate()
        {
            if (!KalemlerGecerliMi()) return false;
            return ((SatinAlmaIrsaliyeBll)bll).Update(oldEntity, currentEntity,
                    x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id)
                && satinAlmaIrsaliyeKalemleriTable.Kaydet();
        }

        protected internal override void ButonEnabledDurumu()
        {
            if (!isLoaded) return;

            GeneralFunctions.ButtonEnabledDurumu(
                btnYeni, btnKaydet, btnGeriAl, btnSil, oldEntity, currentEntity, satinAlmaIrsaliyeKalemleriTable.TableValueChanged);
        }

        // Designer: myDataLayoutControl1 (başlık alanları),
        // satinAlmaIrsaliyeKalemleriTable (mal giriş kalemi alt tablosu, BaseTablo türevi)
    }
}
