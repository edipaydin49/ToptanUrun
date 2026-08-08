using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.DepartmanForms
{
    public partial class DepartmanEditForm : BaseEditForm
    {
        public DepartmanEditForm()
        {
            InitializeComponent();
            bll = new DepartmanBll(this);
            kartTuru = KartTuru.Departman;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Departman Kartı";
            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Departman();
                    id = BaseIslemTuru.IdOlustur((Departman)oldEntity);
                    txtKod.Text = ((DepartmanBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtDepartmanAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                }
                else
                {
                    oldEntity = ((DepartmanBll)bll).Single(FilterFunctions.Filter<Departman>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (Departman)oldEntity;
            txtKod.Text = e.Kod;
            txtDepartmanAdi.Text = e.DepartmanAdi;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Departman
            {
                Id = id,
                Kod = txtKod.Text,
                DepartmanAdi = txtDepartmanAdi.Text,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override bool EntityInsert()
            => ((DepartmanBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((DepartmanBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);

        // Designer kontrolleri: myDataLayoutControl1, txtKod, txtDepartmanAdi, txtAciklama, tglDurum
    }
}
