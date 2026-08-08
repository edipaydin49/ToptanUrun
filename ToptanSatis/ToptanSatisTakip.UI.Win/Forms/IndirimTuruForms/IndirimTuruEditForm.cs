using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.IndirimTuruForms
{
    public partial class IndirimTuruEditForm : BaseEditForm
    {
        public IndirimTuruEditForm()
        {
            InitializeComponent();
            bll = new IndirimTuruBll(this);
            kartTuru = KartTuru.IndirimTuru;
            dataLayoutControl = myDataLayoutControl1;
            Text = "İndirim Türü Kartı";
            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new IndirimTuru();
                    id = BaseIslemTuru.IdOlustur((IndirimTuru)oldEntity);
                    txtKod.Text = ((IndirimTuruBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtIndirimTuruAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                }
                else
                {
                    oldEntity = ((IndirimTuruBll)bll)
                        .Single(FilterFunctions.Filter<IndirimTuru>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (IndirimTuru)oldEntity;
            txtKod.Text = e.Kod;
            txtIndirimTuruAdi.Text = e.IndirimTuruAdi;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new IndirimTuru
            {
                Id = id,
                Kod = txtKod.Text,
                IndirimTuruAdi = txtIndirimTuruAdi.Text,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override bool EntityInsert()
            => ((IndirimTuruBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((IndirimTuruBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);

        // Designer kontrolleri:
        // myDataLayoutControl1, txtKod, txtIndirimTuruAdi, txtAciklama, tglDurum
    }
}