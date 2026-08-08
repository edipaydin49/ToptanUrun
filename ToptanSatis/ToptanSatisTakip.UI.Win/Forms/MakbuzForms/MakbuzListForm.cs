// =============================================================================
// DOSYA   : MakbuzListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / MakbuzForms
// AMAÇ    : Makbuzları (Tahsilat/Ödeme/Virman) listeleyen form.
//           Grid: Kod | Tarih | Makbuz Türü | Hesap Türü | Hesap Adı |
//                 Cari | Şube | Makbuz Toplamı | Açıklama
// KAPSAM  : MakbuzTuru enum'undaki İade/Mahsup/Avans türleri ve
//           MakbuzHareketleri üzerinden yürüyen çek/senet portföy takibi
//           (OdemeBilgileri/BelgeDurumu) bu fazın kapsamı dışıdır.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.MakbuzForms
{
    public partial class MakbuzListForm : BaseListForm
    {
        public MakbuzListForm()
        {
            InitializeComponent();
            bll = new MakbuzBll();
            Text = "Makbuz Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.TahsilatMakbuzu;
            formShow = new ShowEditForms<MakbuzEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((MakbuzBll)bll).List(x => true);
            Tablo.ViewCaption = "Makbuzlar";
        }
    }
}
