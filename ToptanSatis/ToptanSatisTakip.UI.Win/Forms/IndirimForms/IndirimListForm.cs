// =============================================================================
// DOSYA   : IndirimListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / IndirimForms
// AMAÇ    : İndirim kartlarını listeleyen form.
// GRID    : Id | Kod | İndirim Adı | İndirim Türü | İndirim Oranı | Durum
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.IndirimForms
{
    /// <summary>
    /// İndirim listesi formu.
    /// IndirimTuruAdi JOIN ile IndirimBll.List()'ten gelir.
    /// </summary>
    public partial class IndirimListForm : BaseListForm
    {
        /// <summary>Constructor — BLL ve form başlığı atanır.</summary>
        public IndirimListForm()
        {
            InitializeComponent();
            bll = new IndirimBll();
            Text = "İndirim Listesi";
        }

        /// <summary>Grid, navigator ve form tipi tanımlamaları.</summary>
        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Indirim;
            formShow = new ShowEditForms<IndirimEditForm>();
            navigator = longNavigator.Navigator;
        }

        /// <summary>Grid'i doldurur — aktif/pasif filtresi uygulanır.</summary>
        protected override void Listele()
        {
            grid.DataSource = ((IndirimBll)bll)
                .List(FilterFunctions.Filter<Indirim>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "İndirimler — Aktif"
                : "İndirimler — Pasif";
        }
    }
}