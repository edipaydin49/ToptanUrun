using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    public partial class RaporListForm : BaseListForm
    {
        public RaporListForm()
        {
            InitializeComponent();
            bll = new RaporBll();
            Text = "Rapor Tasarımları Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.RaporTasarim;
            formShow = new ShowEditForms<RaporEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((RaporBll)bll)
                .List(FilterFunctions.Filter<Rapor>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Rapor Tasarımları — Aktif"
                : "Rapor Tasarımları — Pasif";
        }
    }
}
