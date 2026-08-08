// =============================================================================
// DOSYA   : FiyatListesiListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / FiyatListesiForms
// AMAÇ    : Fiyat listelerini listeleyen form.
//           Grid: Kod | Ad | Cari (boşsa "Genel") | Başlangıç | Bitiş | Açıklama
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.FiyatListesiForms
{
    public partial class FiyatListesiListForm : BaseListForm
    {
        public FiyatListesiListForm()
        {
            InitializeComponent();
            bll = new FiyatListesiBll();
            Text = "Fiyat Listesi Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.FiyatListesi;
            formShow = new ShowEditForms<FiyatListesiEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((FiyatListesiBll)bll)
                .List(FilterFunctions.Filter<FiyatListesi>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Fiyat Listeleri — Aktif"
                : "Fiyat Listeleri — Pasif";
        }
    }
}
