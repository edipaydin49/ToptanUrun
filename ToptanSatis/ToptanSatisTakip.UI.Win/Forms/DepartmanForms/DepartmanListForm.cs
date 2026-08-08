using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.DepartmanForms
{
    public partial class DepartmanListForm : BaseListForm
    {
        public DepartmanListForm()
        {
            InitializeComponent();
            bll = new DepartmanBll();
            Text = "Departman Kartları Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Departman;
            formShow = new ShowEditForms<DepartmanEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((DepartmanBll)bll)
                .List(FilterFunctions.Filter<Departman>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Departman Kartları — Aktif"
                : "Departman Kartları — Pasif";
        }
    }
}
