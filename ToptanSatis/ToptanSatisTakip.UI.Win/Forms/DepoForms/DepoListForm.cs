using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.DepoForms
{
    public partial class DepoListForm : BaseListForm
    {
        public DepoListForm()
        {
            InitializeComponent();
            bll = new DepoBll();
            Text = "Depo Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Depo;
            formShow = new ShowEditForms<DepoEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((DepoBll)bll)
                .List(FilterFunctions.Filter<Depo>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Depolar — Aktif"
                : "Depolar — Pasif";
        }
    }
}