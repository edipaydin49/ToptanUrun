// =============================================================================
// DOSYA   : SiparisListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SiparisForms
// AMAÇ    : Satış siparişlerini listeleyen form.
//           Grid: Kod | Sipariş Tarihi | Cari | Plasiyer | Şube | Durum |
//                 Genel Toplam | Açıklama
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.SiparisForms
{
    public partial class SiparisListForm : BaseListForm
    {
        public SiparisListForm()
        {
            InitializeComponent();
            bll = new SiparisBll();
            Text = "Sipariş Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Siparis;
            formShow = new ShowEditForms<SiparisEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((SiparisBll)bll)
                .List(x => true);
            Tablo.ViewCaption = "Siparişler";
        }

        /// <summary>Seçili siparişin İrsaliye/Fatura zincirini gösterir.</summary>
        protected override void BelgeHareketleri()
        {
            var id = Tablo.GetRowId();
            if (id <= 0) { Messages.KartSecmemeUyariMesaji(); return; }

            using (var form = new BelgeZinciriForm(KartTuru.Siparis, id))
                form.ShowDialog();
        }
    }
}
