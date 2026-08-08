using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.MarkaForms
{
    public partial class MarkaEditForm : BaseEditForm
    {
        public MarkaEditForm()
        {
            InitializeComponent();
            bll = new MarkaBll(this);
            kartTuru = KartTuru.Marka;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Marka Kartı";
            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Marka();
                    id = BaseIslemTuru.IdOlustur((Marka)oldEntity);
                    txtKod.Text = ((MarkaBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtMarkaAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                }
                else
                {
                    oldEntity = ((MarkaBll)bll).Single(FilterFunctions.Filter<Marka>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (Marka)oldEntity;
            txtKod.Text = e.Kod;
            txtMarkaAdi.Text = e.MarkaAdi;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Marka
            {
                Id = id,
                Kod = txtKod.Text,
                MarkaAdi = txtMarkaAdi.Text,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override bool EntityInsert()
            => ((MarkaBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((MarkaBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);

        // Designer kontrolleri: myDataLayoutControl1, txtKod, txtMarkaAdi, txtAciklama, tglDurum
    }
}