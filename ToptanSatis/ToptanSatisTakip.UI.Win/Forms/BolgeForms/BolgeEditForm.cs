using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.BolgeForms
{
    public partial class BolgeEditForm : BaseEditForm
    {
        public BolgeEditForm()
        {
            InitializeComponent();

            // myDataLayoutControl1 burada henüz null olabilir
            // BolgeBll'i parametresiz oluştur — validation focus denemesi yapmaz
            bll = new BolgeBll();
            kartTuru = KartTuru.Bolge;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Bölge Kartı";
            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Bolge();
                    id = BaseIslemTuru.IdOlustur((Bolge)oldEntity);
                    txtKod.Text = ((BolgeBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtBolgeAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                }
                else
                {
                    oldEntity = ((BolgeBll)bll).Single(
                        FilterFunctions.Filter<Bolge>(id));
                    if (oldEntity == null)
                    {
                        BaseIslemTuru = IslemTuru.EntityInsert;
                        continue;
                    }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var entity = (Bolge)oldEntity;
            txtKod.Text = entity.Kod;
            txtBolgeAdi.Text = entity.BolgeAdi;
            txtAciklama.Text = entity.Aciklama;
            tglDurum.IsOn = entity.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Bolge
            {
                Id = id,
                Kod = txtKod.Text,
                BolgeAdi = txtBolgeAdi.Text,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override bool EntityInsert()
            => ((BolgeBll)bll).Insert(currentEntity,
                x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((BolgeBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}