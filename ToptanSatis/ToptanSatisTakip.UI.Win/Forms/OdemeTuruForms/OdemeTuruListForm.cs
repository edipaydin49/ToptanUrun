// =============================================================================
// DOSYA   : OdemeTuruListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / OdemeTuruForms
// AMAÇ    : Ödeme türü kartlarını listeleyen form.
// GRID    : Id | Kod | Ödeme Türü Adı | Ödeme Tipi (enum) | Durum
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.OdemeTuruForms
{
    /// <summary>
    /// Ödeme türü listesi formu.
    /// OdemeTipi enum grid'de Description string olarak görünür.
    /// </summary>
    public partial class OdemeTuruListForm : BaseListForm
    {
        public OdemeTuruListForm()
        {
            InitializeComponent();
            bll = new OdemeTuruBll();
            Text = "Ödeme Türleri Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.OdemeTuru;
            formShow = new ShowEditForms<OdemeTuruEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((OdemeTuruBll)bll)
                .List(FilterFunctions.Filter<OdemeTuru>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Ödeme Türleri — Aktif"
                : "Ödeme Türleri — Pasif";
        }
    }
}