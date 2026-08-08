// =============================================================================
// DOSYA   : CariListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / CariForms
// AMAÇ    : Cari (müşteri/tedarikçi) kartlarını listeleyen form.
//           Sipariş, fatura, makbuz formlarından cari seçimi için
//           ShowDialogListForm ile de açılır.
// GRID    : Id | Kod | Cari Adı | Cari Türü | Telefon 1 | İl | İlçe |
//           Plasiyer | Bölge | Durum
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.CariForms
{
    /// <summary>
    /// Cari listesi formu.
    /// CariBll.List() → CariL DTO listesi (PlasiyerAdi, BolgeAdi, IlAdi,
    /// IlceAdi, OzelKod adları JOIN ile gelir).
    /// </summary>
    public partial class CariListForm : BaseListForm
    {
        /// <summary>Constructor — BLL ve form başlığı atanır.</summary>
        public CariListForm()
        {
            InitializeComponent();
            bll = new CariBll();
            Text = "Cari Listesi";
        }

        /// <summary>Grid, navigator ve form tipi tanımlamaları.</summary>
        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Cari;
            formShow = new ShowEditForms<CariEditForm>();
            navigator = longNavigator.Navigator;
        }

        /// <summary>
        /// Grid'i doldurur — aktif/pasif filtresi uygulanır.
        /// CariL: IlAdi ve IlceAdi kolonları grid'e Designer'da bağlanmalıdır.
        /// </summary>
        protected override void Listele()
        {
            grid.DataSource = ((CariBll)bll)
                .List(FilterFunctions.Filter<Cari>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Cariler — Aktif"
                : "Cariler — Pasif";
        }
    }
}