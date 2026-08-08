// =============================================================================
// DOSYA   : MasrafMerkeziListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / MasrafMerkeziForms
// AMAÇ    : Masraf merkezi kartlarını listeleyen form.
//           MasrafMerkezi kendine referans verir (UstMasrafMerkeziId → UstMasrafMerkezi).
// GRID    : Id | Kod | Masraf Merkezi Adı | Üst Masraf Merkezi | Açıklama
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.MasrafMerkeziForms
{
    public partial class MasrafMerkeziListForm : BaseListForm
    {
        public MasrafMerkeziListForm()
        {
            InitializeComponent();
            bll = new MasrafMerkeziBll();
            Text = "Masraf Merkezi Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.MasrafMerkezi;
            formShow = new ShowEditForms<MasrafMerkeziEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((MasrafMerkeziBll)bll)
                .List(FilterFunctions.Filter<MasrafMerkezi>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Masraf Merkezi — Aktif"
                : "Masraf Merkezi — Pasif";
        }
    }
}
