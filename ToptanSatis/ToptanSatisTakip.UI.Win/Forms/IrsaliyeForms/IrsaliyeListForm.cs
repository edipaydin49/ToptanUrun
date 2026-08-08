// =============================================================================
// DOSYA   : IrsaliyeListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / IrsaliyeForms
// AMAÇ    : İrsaliyeleri listeleyen form.
//           Grid: Kod | İrsaliye Türü | İrsaliye Tarihi | Cari | Şube |
//                 Teslim Adresi | Açıklama
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.IrsaliyeForms
{
    public partial class IrsaliyeListForm : BaseListForm
    {
        public IrsaliyeListForm()
        {
            InitializeComponent();
            bll = new IrsaliyeBll();
            Text = "İrsaliye Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Irsaliye;
            formShow = new ShowEditForms<IrsaliyeEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((IrsaliyeBll)bll).List(x => true);
            Tablo.ViewCaption = "İrsaliyeler";
        }

        /// <summary>Seçili irsaliyenin Sipariş/Fatura zincirini gösterir.</summary>
        protected override void BelgeHareketleri()
        {
            var id = Tablo.GetRowId();
            if (id <= 0) { Messages.KartSecmemeUyariMesaji(); return; }

            using (var form = new BelgeZinciriForm(KartTuru.Irsaliye, id))
                form.ShowDialog();
        }
    }
}
