// =============================================================================
// DOSYA   : KullaniciListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / KullaniciForms
// AMAÇ    : Sistem kullanıcılarını listeleyen form.
//           Grid: Kod (Kullanıcı Adı) | Adı | Soyadı | Email | Rol Adı | Açıklama
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.KullaniciForms
{
    public partial class KullaniciListForm : BaseListForm
    {
        public KullaniciListForm()
        {
            InitializeComponent();
            bll = new KullaniciBll();
            Text = "Kullanıcı Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Kullanici;
            formShow = new ShowEditForms<KullaniciEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((KullaniciBll)bll)
                .List(FilterFunctions.Filter<Kullanici>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Kullanıcılar — Aktif"
                : "Kullanıcılar — Pasif";
        }
    }
}
