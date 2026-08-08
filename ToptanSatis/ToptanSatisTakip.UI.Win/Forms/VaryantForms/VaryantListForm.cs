using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.VaryantForms
{
    public partial class VaryantListForm : BaseListForm
    {
        public VaryantListForm()
        {
            InitializeComponent();
            bll = new VaryantBll();
            Text = "Varyant Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Varyant;
            formShow = new ShowEditForms<VaryantEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((VaryantBll)bll)
                .List(FilterFunctions.Filter<Varyant>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Varyantlar — Aktif"
                : "Varyantlar — Pasif";
        }
    }
}