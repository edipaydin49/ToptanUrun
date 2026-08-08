// =============================================================================
// DOSYA   : MasrafHareketiListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / MasrafHareketiForms
// AMAÇ    : Masraf Merkezi harcama girişlerini (Maaş/Elektrik/Su/Kira/
//           Tadilat-Tamirat/Diğer) listeleyen form.
//           Grid: Masraf No | Tarih | Masraf Merkezi | Masraf Türü |
//                 Plasiyer | Hesap Türü | Hesap | Tutar | Şube | Açıklama
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.MasrafHareketiForms
{
    public partial class MasrafHareketiListForm : BaseListForm
    {
        public MasrafHareketiListForm()
        {
            InitializeComponent();
            bll = new MasrafHareketiBll();
            Text = "Masraf Girişleri";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.MasrafHareketi;
            formShow = new ShowEditForms<MasrafHareketiEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((MasrafHareketiBll)bll).List(x => true);
            Tablo.ViewCaption = "Masraf Girişleri";
        }
    }
}
