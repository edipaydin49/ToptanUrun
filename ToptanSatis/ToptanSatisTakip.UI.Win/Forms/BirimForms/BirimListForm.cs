using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.BirimForms
{
    public partial class BirimListForm : BaseListForm
    {
        public BirimListForm()
        {
            InitializeComponent();
            bll = new BirimBll();
            Text = "Birim Kartları Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Birim;
            formShow = new ShowEditForms<BirimEditForm>();
            navigator = longNavigator.Navigator; // LongNavigator.Navigator
        }

        protected override void Listele()
        {
            grid.DataSource = ((BirimBll)bll)
                .List(FilterFunctions.Filter<Birim>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Birim Kartları — Aktif"
                : "Birim Kartları — Pasif";
        }
    }
}