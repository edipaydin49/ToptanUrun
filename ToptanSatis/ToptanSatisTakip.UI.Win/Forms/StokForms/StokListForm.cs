// =============================================================================
// DOSYA   : StokListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / StokForms
// AMAÇ    : Stok kartlarını listeleyen form.
//           Sipariş, fatura ve irsaliye kalem seçiminde
//           ShowDialogListForm ile de açılır (tek/çoklu seçim).
// GRID    : Kod | Stok Adı | Ürün Grubu | Kategori | Marka | Birim |
//           Paket Adedi | Alış | Satış | KDV % | Barkod | Kritik Stok | Durum
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.StokForms
{
    /// <summary>
    /// Stok listesi formu.
    /// StokBll.List() → StokL DTO listesi döndürür
    /// (UrunGrubuAdi, KategoriAdi, MarkaAdi, BirimAdi JOIN ile gelir).
    /// </summary>
    public partial class StokListForm : BaseListForm
    {
        private readonly bool _sadeceStoguOlanlar;

        /// <summary>
        /// Constructor — BLL ve form başlığı atanır.
        /// StokBll parametresiz: liste formu DbContext'i doğrudan kullanır.
        /// </summary>
        public StokListForm() : this(false) { }

        /// <summary>
        /// sadeceStoguOlanlar = true ise StokMiktari 0/altında olan ürünler
        /// listede hiç görünmez — SelectRepositoryFunctions.Sec(...) üzerinden
        /// satış amaçlı kalem seçimlerinde (örn. Sipariş) kullanılır.
        /// </summary>
        public StokListForm(bool sadeceStoguOlanlar)
        {
            InitializeComponent();
            bll = new StokBll();
            Text = "Stok Listesi";
            _sadeceStoguOlanlar = sadeceStoguOlanlar;
        }

        /// <summary>
        /// Grid, navigator ve form tipi tanımlamaları.
        /// formShow: StokEditForm açılacağını belirtir.
        /// </summary>
        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Stok;
            formShow = new ShowEditForms<StokEditForm>();
            navigator = longNavigator.Navigator;
        }

        /// <summary>
        /// Grid'i doldurur — aktif/pasif filtresi uygulanır.
        /// StokL: KritikStokMiktari ve Durum kolonları Designer'da tanımlanmalı.
        /// </summary>
        protected override void Listele()
        {
            grid.DataSource = ((StokBll)bll).List(x =>
                x.Durum == aktifKartlariGoster && (!_sadeceStoguOlanlar || x.StokMiktari > 0));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Stoklar — Aktif"
                : "Stoklar — Pasif";
        }
    }
}