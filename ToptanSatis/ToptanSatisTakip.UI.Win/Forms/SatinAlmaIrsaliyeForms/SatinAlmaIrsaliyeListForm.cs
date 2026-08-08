// =============================================================================
// DOSYA   : SatinAlmaIrsaliyeListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SatinAlmaIrsaliyeForms
// AMAÇ    : Satın alma irsaliyelerini listeleyen form.
//           Grid: Kod | İrsaliye Tarihi | Tedarikçi | Şube | Açıklama
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.SatinAlmaIrsaliyeForms
{
    public partial class SatinAlmaIrsaliyeListForm : BaseListForm
    {
        public SatinAlmaIrsaliyeListForm()
        {
            InitializeComponent();
            bll = new SatinAlmaIrsaliyeBll();
            Text = "Satın Alma İrsaliye Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.SatinAlmaIrsaliyesi;
            formShow = new ShowEditForms<SatinAlmaIrsaliyeEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((SatinAlmaIrsaliyeBll)bll).List(x => true);
            Tablo.ViewCaption = "Satın Alma İrsaliyeleri";
        }
    }
}
