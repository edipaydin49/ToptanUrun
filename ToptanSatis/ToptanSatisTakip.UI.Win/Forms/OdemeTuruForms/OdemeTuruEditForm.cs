// =============================================================================
// DOSYA   : OdemeTuruEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / OdemeTuruForms
// AMAÇ    : Ödeme türü kartı ekleme ve düzenleme formu.
// KONTROLLER:
//   txtKod, txtOdemeTuruAdi (ZorunluAlan)
//   cmbOdemeTipi (MyComboBoxEdit — OdemeTipi enum, ZorunluAlan)
//   txtAciklama, tglDurum
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.OdemeTuruForms
{
    /// <summary>
    /// Ödeme türü kartı düzenleme formu.
    /// OdemeTipi ComboBox ile seçilir (Nakit, Çek, Havale, EFT, Kredi Kartı vb.).
    /// </summary>
    public partial class OdemeTuruEditForm : BaseEditForm
    {
        public OdemeTuruEditForm()
        {
            InitializeComponent();
            bll = new OdemeTuruBll(this);
            kartTuru = KartTuru.OdemeTuru;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Ödeme Türü Kartı";

            // OdemeTipi enum → ComboBox
            cmbOdemeTipi.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<OdemeTipi>())
                cmbOdemeTipi.Properties.Items.Add(item.Value);

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new OdemeTuru();
                    id = BaseIslemTuru.IdOlustur((OdemeTuru)oldEntity);
                    txtKod.Text = ((OdemeTuruBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtOdemeTuruAdi.Text = string.Empty;
                    cmbOdemeTipi.EditValue = OdemeTipi.EldenNakit.ToName();
                    txtAciklama.Text = string.Empty;
                }
                else
                {
                    oldEntity = ((OdemeTuruBll)bll)
                        .Single(FilterFunctions.Filter<OdemeTuru>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (OdemeTuru)oldEntity;
            txtKod.Text = e.Kod;
            txtOdemeTuruAdi.Text = e.OdemeTuruAdi;
            cmbOdemeTipi.EditValue = e.OdemeTipi.ToName();
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new OdemeTuru
            {
                Id = id,
                Kod = txtKod.Text,
                OdemeTuruAdi = txtOdemeTuruAdi.Text,
                OdemeTipi = (cmbOdemeTipi.EditValue?.ToString() ?? "").GetEnum<OdemeTipi>(),
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override bool EntityInsert()
            => ((OdemeTuruBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((OdemeTuruBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}