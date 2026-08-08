// =============================================================================
// DOSYA   : KasaListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / KasaForms
// AMAÇ    : Kasa kartlarını listeleyen form.
// GRID    : Id | Kod | Kasa Adı | Şube | Durum
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.KasaForms
{
    /// <summary>
    /// Kasa listesi formu.
    /// SubeAdi JOIN ile KasaBll.List()'ten gelir.
    /// </summary>
    public partial class KasaListForm : BaseListForm
    {
        public KasaListForm()
        {
            InitializeComponent();
            bll = new KasaBll();
            Text = "Kasa Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Kasa;
            formShow = new ShowEditForms<KasaEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((KasaBll)bll)
                .List(FilterFunctions.Filter<Kasa>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster ? "Kasalar — Aktif" : "Kasalar — Pasif";
        }
    }
}