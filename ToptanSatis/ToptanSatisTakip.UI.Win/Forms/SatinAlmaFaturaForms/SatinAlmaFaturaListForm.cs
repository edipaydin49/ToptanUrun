// =============================================================================
// DOSYA   : SatinAlmaFaturaListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SatinAlmaFaturaForms
// AMAÇ    : Satın alma faturalarını listeleyen form.
//           Grid: Kod | Fatura Tarihi | Tedarikçi | Şube | Genel Toplam |
//                 KDV Tutarı | İptal | Açıklama
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.SatinAlmaFaturaForms
{
    public partial class SatinAlmaFaturaListForm : BaseListForm
    {
        public SatinAlmaFaturaListForm()
        {
            InitializeComponent();
            bll = new SatinAlmaFaturaBll();
            Text = "Satın Alma Fatura Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.SatinAlmaFaturasi;
            formShow = new ShowEditForms<SatinAlmaFaturaEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((SatinAlmaFaturaBll)bll).List(x => true);
            Tablo.ViewCaption = "Satın Alma Faturaları";
        }
    }
}
