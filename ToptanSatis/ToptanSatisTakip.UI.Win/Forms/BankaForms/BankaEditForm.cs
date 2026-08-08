using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.OzelKodForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.BankaForms
{
    public partial class BankaEditForm : BaseEditForm
    {
        public BankaEditForm()
        {
            InitializeComponent();
            bll = new BankaBll(this);
            kartTuru = KartTuru.Banka;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Banka Kartı";
            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Banka();
                    id = BaseIslemTuru.IdOlustur((Banka)oldEntity);
                    txtKod.Text = ((BankaBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtBankaAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    txtOzelKod1.Id = null; txtOzelKod1.EditValue = null;
                    txtOzelKod2.Id = null; txtOzelKod2.EditValue = null;
                }
                else
                {
                    oldEntity = ((BankaBll)bll).Single(FilterFunctions.Filter<Banka>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            // BankaBll.Single() BankaS döndürür — OzelKod1/OzelKod2 navigation
            // property'leri EF projeksiyonunda hiç doldurulmaz (her zaman null),
            // join edilen isimler OzelKod1Adi/OzelKod2Adi alanlarındadır.
            var e = (BankaS)oldEntity;
            txtKod.Text = e.Kod;
            txtBankaAdi.Text = e.BankaAdi;
            txtAciklama.Text = e.Aciklama;
            txtOzelKod1.Id = e.OzelKod1Id;
            txtOzelKod1.EditValue = e.OzelKod1Adi;
            txtOzelKod2.Id = e.OzelKod2Id;
            txtOzelKod2.EditValue = e.OzelKod2Adi;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Banka
            {
                Id = id,
                Kod = txtKod.Text,
                BankaAdi = txtBankaAdi.Text,
                Aciklama = txtAciklama.Text,
                OzelKod1Id = txtOzelKod1.Id,
                OzelKod2Id = txtOzelKod2.Id,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;
            if (btn == txtOzelKod1 || btn == txtOzelKod2)
            {
                var entity = ShowListForms<OzelKodListForm>
                    .ShowDialogListForm(KartTuru.OzelKod, btn.Id, KartTuru.Banka);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((OzelKodL)entity).OzelKodAdi;
            }
        }

        protected override bool EntityInsert()
            => ((BankaBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((BankaBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);

        // Designer: myDataLayoutControl1, txtKod, txtBankaAdi,
        // txtOzelKod1, txtOzelKod2 (MyButtonEdit), txtAciklama, tglDurum
    }
}