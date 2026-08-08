using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.SubeForms
{
    public partial class SubeListForm : BaseListForm
    {
        public SubeListForm()
        {
            InitializeComponent();
            bll = new SubeBll();
            Text = "Şube Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Sube;
            formShow = new ShowEditForms<SubeEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((SubeBll)bll)
                .List(FilterFunctions.Filter<Sube>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Şubeler — Aktif"
                : "Şubeler — Pasif";
        }
    }
}