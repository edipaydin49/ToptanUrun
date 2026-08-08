using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.UrunKategorisiForms
{
    public partial class UrunKategorisiListForm : BaseListForm
    {
        public UrunKategorisiListForm()
        {
            InitializeComponent();
            bll = new UrunKategorisiBll();
            Text = "Ürün Kategorisi Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.UrunKategorisi;
            formShow = new ShowEditForms<UrunKategorisiEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((UrunKategorisiBll)bll)
                .List(FilterFunctions.Filter<UrunKategorisi>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Ürün Kategorileri — Aktif"
                : "Ürün Kategorileri — Pasif";
        }
    }
}