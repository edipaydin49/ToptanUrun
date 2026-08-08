// =============================================================================
// DOSYA   : MasrafMerkeziEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / MasrafMerkeziForms
// AMAÇ    : Masraf merkezi kartı ekleme ve düzenleme formu.
//           UstMasrafMerkezi → kendi listesinden (MasrafMerkeziListForm) seçilir.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1  — DataLayoutControl
//   txtKod                — MyKodTextEdit
//   txtMasrafMerkeziAdi   — MyTextEdit     (ZorunluAlan: "Masraf Merkezi Adı")
//   txtUstMasrafMerkezi   — MyButtonEdit   → MasrafMerkeziListForm (isteğe bağlı)
//                            Gösterim: "Kod - Ad"
//   txtAciklama           — MyMemoEdit
//   tglDurum              — MyToggleSwitch
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.MasrafMerkeziForms
{
    public partial class MasrafMerkeziEditForm : BaseEditForm
    {
        public MasrafMerkeziEditForm()
        {
            InitializeComponent();
            bll = new MasrafMerkeziBll(this);
            kartTuru = KartTuru.MasrafMerkezi;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Masraf Merkezi Kartı";

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new MasrafMerkezi();
                    id = BaseIslemTuru.IdOlustur((MasrafMerkezi)oldEntity);
                    txtKod.Text = ((MasrafMerkeziBll)bll).YeniKodVer();
                    txtMasrafMerkeziAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    txtUstMasrafMerkezi.Id = null;
                    txtUstMasrafMerkezi.EditValue = null;
                    tglDurum.IsOn = true;
                }
                else
                {
                    oldEntity = ((MasrafMerkeziBll)bll)
                        .Single(FilterFunctions.Filter<MasrafMerkezi>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// MasrafMerkeziS cast — UstMasrafMerkeziAdi JOIN ile gelir.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = oldEntity as MasrafMerkeziS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtMasrafMerkeziAdi.Text = e.MasrafMerkeziAdi;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;

            txtUstMasrafMerkezi.Id = e.UstMasrafMerkeziId;
            txtUstMasrafMerkezi.EditValue = e.UstMasrafMerkeziId.HasValue
                ? e.UstMasrafMerkeziAdi
                : null;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new MasrafMerkezi
            {
                Id = id,
                Kod = txtKod.Text,
                MasrafMerkeziAdi = txtMasrafMerkeziAdi.Text,
                UstMasrafMerkeziId = txtUstMasrafMerkezi.Id,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// txtUstMasrafMerkezi → MasrafMerkeziListForm dialog açılır.
        /// Bir masraf merkezi kendi kendinin üstü olamaz — bkz. Insert modunda
        /// id henüz kaydedilmediğinden bu kontrol Update modunda anlamlıdır.
        /// </summary>
        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;
            if (btn != txtUstMasrafMerkezi) return;

            var entity = ShowListForms<MasrafMerkeziListForm>
                .ShowDialogListForm(KartTuru.MasrafMerkezi, txtUstMasrafMerkezi.Id);
            if (entity == null) return;

            var mm = entity as MasrafMerkeziL;
            if (mm == null) return;

            if (mm.Id == id)
            {
                Messages.UyariMesaji("Bir masraf merkezi kendi kendinin üst masraf merkezi olamaz.");
                return;
            }

            txtUstMasrafMerkezi.Id = mm.Id;
            txtUstMasrafMerkezi.EditValue = mm.MasrafMerkeziAdi;
        }

        protected override bool EntityInsert()
            => ((MasrafMerkeziBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((MasrafMerkeziBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}
