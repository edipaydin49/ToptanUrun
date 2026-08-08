// =============================================================================
// DOSYA   : SatinAlmaSiparisListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SatinAlmaSiparisForms
// AMAÇ    : Satın alma siparişlerini listeleyen form.
//           Grid: Kod | Sipariş Tarihi | Tedarikçi | Şube | Durum |
//                 Genel Toplam | Açıklama
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.SatinAlmaSiparisForms
{
    public partial class SatinAlmaSiparisListForm : BaseListForm
    {
        public SatinAlmaSiparisListForm()
        {
            InitializeComponent();
            bll = new SatinAlmaSiparisBll();
            Text = "Satın Alma Sipariş Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.SatinAlmaSiparis;
            formShow = new ShowEditForms<SatinAlmaSiparisEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((SatinAlmaSiparisBll)bll)
                .List(x => true);
            Tablo.ViewCaption = "Satın Alma Siparişleri";
        }
    }
}
