// =============================================================================
// DOSYA   : HesapPlaniListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / HesapPlaniForms
// AMAÇ    : Hesap planı kartlarını listeleyen form.
//           HesapPlani kendine referans verir (UstHesapId → UstHesap).
// GRID    : Id | Kod | Hesap Adı | Hesap Tipi | Üst Hesap | Durum
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.HesapPlaniForms
{
    /// <summary>
    /// Hesap planı listesi formu.
    /// HesapPlani kendine referans verir — UstHesapAdi JOIN ile gelir.
    /// </summary>
    public partial class HesapPlaniListForm : BaseListForm
    {
        public HesapPlaniListForm()
        {
            InitializeComponent();
            bll = new HesapPlaniBll();
            Text = "Hesap Planı Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.HesapPlani;
            formShow = new ShowEditForms<HesapPlaniEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((HesapPlaniBll)bll)
                .List(FilterFunctions.Filter<HesapPlani>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Hesap Planı — Aktif"
                : "Hesap Planı — Pasif";
        }
    }
}