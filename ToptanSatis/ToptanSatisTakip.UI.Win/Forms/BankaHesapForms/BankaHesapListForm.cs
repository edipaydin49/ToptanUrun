// =============================================================================
// DOSYA   : BankaHesapListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / BankaHesapForms
// AMAÇ    : Banka hesabı kartlarını listeleyen form.
//           Ana menüden ve Makbuz formundan ShowDialogListForm ile açılır.
// GRID    : Id | Kod | Hesap Adı | Banka | Banka Şube | Şube | Hesap Türü | Durum
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.BankaHesapForms
{
    /// <summary>
    /// Banka hesabı listesi formu.
    /// BankaHesapBll.List() → BankaHesapL DTO listesi döndürür.
    /// BankaAdi, BankaSubeAdi, SubeAdi JOIN ile gelir.
    /// </summary>
    public partial class BankaHesapListForm : BaseListForm
    {
        public BankaHesapListForm()
        {
            InitializeComponent();
            bll = new BankaHesapBll();
            Text = "Banka Hesapları Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.BankaHesap;
            formShow = new ShowEditForms<BankaHesapEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((BankaHesapBll)bll)
                .List(FilterFunctions.Filter<BankaHesap>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Banka Hesapları — Aktif"
                : "Banka Hesapları — Pasif";
        }
    }
}