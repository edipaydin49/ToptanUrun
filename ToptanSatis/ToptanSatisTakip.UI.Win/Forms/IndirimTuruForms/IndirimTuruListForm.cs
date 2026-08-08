using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.IndirimTuruForms
{
    public partial class IndirimTuruListForm : BaseListForm
    {
        public IndirimTuruListForm()
        {
            InitializeComponent();
            bll = new IndirimTuruBll();
            Text = "İndirim Türleri Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.IndirimTuru;
            formShow = new ShowEditForms<IndirimTuruEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((IndirimTuruBll)bll)
                .List(FilterFunctions.Filter<IndirimTuru>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "İndirim Türleri — Aktif"
                : "İndirim Türleri — Pasif";
        }
    }
}