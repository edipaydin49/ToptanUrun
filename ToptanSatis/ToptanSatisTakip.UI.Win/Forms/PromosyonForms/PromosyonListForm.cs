// =============================================================================
// DOSYA   : PromosyonListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / PromosyonForms
// AMAÇ    : Promosyon kartlarını listeleyen form.
// GRID    : Id | Kod | Promosyon Adı | Şube | Durum
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.PromosyonForms
{
    /// <summary>
    /// Promosyon listesi formu.
    /// SubeAdi JOIN ile gelir.
    /// </summary>
    public partial class PromosyonListForm : BaseListForm
    {
        public PromosyonListForm()
        {
            InitializeComponent();
            bll = new PromosyonBll();
            Text = "Promosyon Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Promosyon;
            formShow = new ShowEditForms<PromosyonEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((PromosyonBll)bll)
                .List(FilterFunctions.Filter<Promosyon>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Promosyonlar — Aktif"
                : "Promosyonlar — Pasif";
        }
    }
}