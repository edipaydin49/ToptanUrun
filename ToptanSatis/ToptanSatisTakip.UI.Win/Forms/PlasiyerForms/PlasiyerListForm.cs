using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.PlasiyerForms
{
    public partial class PlasiyerListForm : BaseListForm
    {
        public PlasiyerListForm()
        {
            InitializeComponent();
            bll = new PlasiyerBll();
            Text = "Plasiyer Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Plasiyer;
            formShow = new ShowEditForms<PlasiyerEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((PlasiyerBll)bll)
                .List(FilterFunctions.Filter<Plasiyer>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Plasiyerler — Aktif"
                : "Plasiyerler — Pasif";
        }
    }
}