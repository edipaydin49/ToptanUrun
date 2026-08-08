using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.MarkaForms
{
    public partial class MarkaListForm : BaseListForm
    {
        public MarkaListForm()
        {
            InitializeComponent();
            bll = new MarkaBll();
            Text = "Marka Kartları Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Marka;
            formShow = new ShowEditForms<MarkaEditForm>();
            navigator = longNavigator.Navigator; // LongNavigator.Navigator
        }

        protected override void Listele()
        {
            grid.DataSource = ((MarkaBll)bll)
                .List(FilterFunctions.Filter<Marka>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Marka Kartları — Aktif"
                : "Marka Kartları — Pasif";
        }
    }
}