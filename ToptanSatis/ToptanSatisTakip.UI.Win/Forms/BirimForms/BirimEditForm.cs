using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.BirimForms
{
    public partial class BirimEditForm : BaseEditForm
    {
        public BirimEditForm()
        {
            InitializeComponent();
            bll = new BirimBll(this);
            kartTuru = KartTuru.Birim;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Birim Kartı";

            // BirimTuru enum değerlerini ComboBox'a Description olarak ekle
            cmbBirimTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<BirimTuru>())
                cmbBirimTuru.Properties.Items.Add(item.Value); // "Adet", "Paket (12'li)" vb.

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Birim();
                    id = BaseIslemTuru.IdOlustur((Birim)oldEntity);
                    txtKod.Text = ((BirimBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtBirimAdi.Text = string.Empty;
                    cmbBirimTuru.EditValue = BirimTuru.Adet.ToName(); // "Adet"
                    txtCarpan.Value = 1;
                    txtAciklama.Text = string.Empty;
                }
                else
                {
                    oldEntity = ((BirimBll)bll).Single(FilterFunctions.Filter<Birim>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (Birim)oldEntity;
            txtKod.Text = e.Kod;
            txtBirimAdi.Text = e.BirimAdi;
            cmbBirimTuru.EditValue = e.BirimTuru.ToName(); // enum → "Adet" gibi string
            txtCarpan.Value = e.Carpan;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            // EditValue string (Description) → enum'a geri çevir
            var birimTuruStr = cmbBirimTuru.EditValue?.ToString() ?? string.Empty;

            currentEntity = new Birim
            {
                Id = id,
                Kod = txtKod.Text,
                BirimAdi = txtBirimAdi.Text,
                BirimTuru = birimTuruStr.GetEnum<BirimTuru>(),
                Carpan = txtCarpan.Value,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override bool EntityInsert()
            => ((BirimBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((BirimBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}