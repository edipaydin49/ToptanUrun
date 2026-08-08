// =============================================================================
// DOSYA   : PromosyonEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / PromosyonForms
// AMAÇ    : Promosyon kartı ekleme ve düzenleme formu.
// KONTROLLER:
//   txtKod, txtPromosyonAdi (ZorunluAlan)
//   txtSube (MyButtonEdit — ZorunluAlan → SubeListForm)
//   txtAciklama, tglDurum
// NESNE   : NesneyiKontrollereBagla'da (PromosyonS) cast — SubeAdi JOIN ile.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.PromosyonForms
{
    /// <summary>
    /// Promosyon kartı düzenleme formu.
    /// Şube zorunludur — SubeListForm'dan seçilir.
    /// NesneyiKontrollereBagla'da PromosyonS cast edilir.
    /// </summary>
    public partial class PromosyonEditForm : BaseEditForm
    {
        public PromosyonEditForm()
        {
            InitializeComponent();
            bll = new PromosyonBll(this);
            kartTuru = KartTuru.Promosyon;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Promosyon Kartı";
            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Promosyon();
                    id = BaseIslemTuru.IdOlustur((Promosyon)oldEntity);
                    txtKod.Text = ((PromosyonBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtPromosyonAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    txtSube.Id = null;
                    txtSube.EditValue = null;
                }
                else
                {
                    oldEntity = ((PromosyonBll)bll)
                        .Single(FilterFunctions.Filter<Promosyon>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            // Single() → PromosyonS döndürür (SubeAdi JOIN ile)
            var e = oldEntity as PromosyonS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtPromosyonAdi.Text = e.PromosyonAdi;
            txtAciklama.Text = e.Aciklama;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Promosyon
            {
                Id = id,
                Kod = txtKod.Text,
                PromosyonAdi = txtPromosyonAdi.Text,
                Aciklama = txtAciklama.Text,
                SubeId = txtSube.Id ?? 0,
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
        }

        protected override bool EntityInsert()
            => ((PromosyonBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((PromosyonBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}