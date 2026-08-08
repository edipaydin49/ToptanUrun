// =============================================================================
// DOSYA   : BolgeListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / BolgeForms
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.BolgeForms
{
    public partial class BolgeListForm : BaseListForm
    {
        public BolgeListForm()
        {
            InitializeComponent();
            bll = new BolgeBll();
            Text = "Bölge Kartları Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;                   // MyGridView
            BaseKartTuru = KartTuru.Bolge;
            formShow = new ShowEditForms<BolgeEditForm>();
            navigator = longNavigator.Navigator; // LongNavigator.Navigator
        }

        protected override void Listele()
        {
            grid.DataSource = ((BolgeBll)bll)       // MyGridControl
                .List(FilterFunctions.Filter<Bolge>(aktifKartlariGoster));

            Tablo.ViewCaption = aktifKartlariGoster
                ? "Bölge Kartları — Aktif"
                : "Bölge Kartları — Pasif";
        }
    }
}