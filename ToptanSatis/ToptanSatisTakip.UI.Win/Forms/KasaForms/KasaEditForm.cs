// =============================================================================
// DOSYA   : KasaEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / KasaForms
// AMAÇ    : Kasa kartı ekleme ve düzenleme formu.
// KONTROLLER:
//   txtKod, txtKasaAdi (ZorunluAlan), txtSube (MyButtonEdit, ZorunluAlan)
//   txtOzelKod1, txtOzelKod2 (MyButtonEdit), txtAciklama, tglDurum
// NESNE   : NesneyiKontrollereBagla'da (KasaS) cast — SubeAdi JOIN ile gelir.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.OzelKodForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.KasaForms
{
    /// <summary>
    /// Kasa kartı düzenleme formu.
    /// Şube zorunlu alandır — SubeListForm'dan seçilir.
    /// OzelKod1 ve OzelKod2 isteğe bağlıdır.
    /// NesneyiKontrollereBagla'da KasaS cast edilir.
    /// </summary>
    public partial class KasaEditForm : BaseEditForm
    {
        public KasaEditForm()
        {
            InitializeComponent();
            bll = new KasaBll(this);
            kartTuru = KartTuru.Kasa;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Kasa Kartı";
            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Kasa();
                    id = BaseIslemTuru.IdOlustur((Kasa)oldEntity);
                    txtKod.Text = ((KasaBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtKasaAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    txtSube.Id = null; txtSube.EditValue = null;
                    txtOzelKod1.Id = null; txtOzelKod1.EditValue = null;
                    txtOzelKod2.Id = null; txtOzelKod2.EditValue = null;
                }
                else
                {
                    oldEntity = ((KasaBll)bll).Single(FilterFunctions.Filter<Kasa>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            // Single() → KasaS döndürür (SubeAdi, OzelKod1Adi, OzelKod2Adi JOIN ile)
            var e = oldEntity as KasaS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtKasaAdi.Text = e.KasaAdi;
            txtAciklama.Text = e.Aciklama;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtOzelKod1.Id = e.OzelKod1Id;
            txtOzelKod1.EditValue = e.OzelKod1Adi;
            txtOzelKod2.Id = e.OzelKod2Id;
            txtOzelKod2.EditValue = e.OzelKod2Adi;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Kasa
            {
                Id = id,
                Kod = txtKod.Text,
                KasaAdi = txtKasaAdi.Text,
                Aciklama = txtAciklama.Text,
                SubeId = txtSube.Id ?? 0,
                OzelKod1Id = txtOzelKod1.Id,
                OzelKod2Id = txtOzelKod2.Id,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtSube)
            {
                var entity = ShowListForms<SubeListForm>
                    .ShowDialogListForm(KartTuru.Sube, txtSube.Id);
                if (entity == null) return;
                var sube = entity as SubeL;
                if (sube == null) return;
                txtSube.Id = sube.Id;
                txtSube.EditValue = sube.SubeAdi;
            }
            else if (btn == txtOzelKod1 || btn == txtOzelKod2)
            {
                var entity = ShowListForms<OzelKodListForm>
                    .ShowDialogListForm(KartTuru.OzelKod, btn.Id, KartTuru.Kasa);
                if (entity == null) return;
                var ok = entity as OzelKodL;
                if (ok == null) return;
                btn.Id = ok.Id;
                btn.EditValue = ok.OzelKodAdi;
            }
        }

        protected override bool EntityInsert()
            => ((KasaBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((KasaBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}