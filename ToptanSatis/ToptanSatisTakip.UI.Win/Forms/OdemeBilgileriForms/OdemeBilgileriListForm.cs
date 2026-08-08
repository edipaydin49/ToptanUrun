// =============================================================================
// DOSYA   : OdemeBilgileriListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / OdemeBilgileriForms
// AMAÇ    : Vadesi geçen (Vade < bugün) ve henüz tamamen tahsil edilmemiş
//           (Kalan > 0) ödeme belgelerini (çek/senet/havale) listeler.
//           Salt okunur bir ledger ekranıdır — "Yeni"/"Sil" gizlidir, belgeler
//           Satış Faturası kesilince otomatik oluşur, burada oluşturulmaz/
//           silinmez. "Düzelt" (çift tık) ile seçilen belgeye
//           GecikmeAciklamalariEditForm üzerinden görüşme notu eklenir.
// =============================================================================

using System;
using System.Linq;
using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Base;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.GecikmeAciklamalariForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.OdemeBilgileriForms
{
    public partial class OdemeBilgileriListForm : BaseListForm
    {
        public OdemeBilgileriListForm()
        {
            InitializeComponent();
            bll = new OdemeBilgileriBll();
            Text = "Vadesi Geçen Ödemeler";

            // Ödeme belgeleri Satış Faturası kesilince otomatik oluşur —
            // bu ekrandan elle eklenip silinemez.
            HideItems = new BarItem[] { btnYeni, btnSil };

            // Düzelt/çift-tık: belge düzenlemez, o belgeye görüşme notu ekler.
            btnDuzelt.Caption = "Gecikme Açıklaması Ekle";

            tablo.CustomColumnDisplayText += Tablo_CustomColumnDisplayText;
        }

        /// <summary>Belge durumu enum değerini Türkçe açıklamayla gösterir.</summary>
        private void Tablo_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column == colBelgeDurumu && e.Value is BelgeDurumu belgeDurumu)
                e.DisplayText = belgeDurumu.ToName();
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.OdemeBilgileri;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            // Vade tarihi geçmiş belgeleri veritabanından çek, ardından
            // (Kalan hesaplanan bir alan olduğundan) henüz tahsil edilmemiş
            // olanları (Kalan > 0) bellek üzerinde filtrele.
            var liste = ((OdemeBilgileriBll)bll)
                .List(x => x.Vade < DateTime.Today)
                .Cast<OdemeBilgileriL>()
                .Where(x => x.Kalan > 0)
                .OrderBy(x => x.Vade)
                .ToList();

            grid.DataSource = liste;
            Tablo.ViewCaption = "Vadesi Geçen Ödemeler";
        }

        /// <summary>
        /// "Düzelt" veya çift tık: seçilen ödeme belgesine bağlı yeni bir
        /// gecikme açıklaması (görüşme notu) ekleme formunu açar. Bu ekranda
        /// belgenin kendisi düzenlenmez — sadece not eklenir.
        /// </summary>
        protected override void ShowEditForm(long id)
            => ShowEditForms<GecikmeAciklamalariEditForm>.ShowDialogEditForms(KartTuru.Aciklama, 0, (int)id);
    }
}
