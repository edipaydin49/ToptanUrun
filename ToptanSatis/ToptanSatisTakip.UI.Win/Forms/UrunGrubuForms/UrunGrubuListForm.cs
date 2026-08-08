using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.UrunGrubuForms
{
    public partial class UrunGrubuListForm : BaseListForm
    {
        public UrunGrubuListForm()
        {
            InitializeComponent();
            bll = new UrunGrubuBll();
            Text = "Ürün Grubu Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.UrunGrubu;
            formShow = new ShowEditForms<UrunGrubuEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((UrunGrubuBll)bll)
                .List(FilterFunctions.Filter<UrunGrubu>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Ürün Grupları — Aktif"
                : "Ürün Grupları — Pasif";
        }
    }
}