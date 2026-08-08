using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.BankaSubeForms
{
    public partial class BankaSubeListForm : BaseListForm
    {
        public BankaSubeListForm()
        {
            InitializeComponent();
            bll = new BankaSubeBll();
            Text = "Banka Şubeleri Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.BankaSube;
            formShow = new ShowEditForms<BankaSubeEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((BankaSubeBll)bll)
                .List(FilterFunctions.Filter<BankaSube>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Banka Şubeleri — Aktif"
                : "Banka Şubeleri — Pasif";
        }
    }
}