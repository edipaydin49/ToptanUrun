// =============================================================================
// DOSYA   : GecikmeAciklamalariListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / GecikmeAciklamalariForms
// AMAÇ    : Vadesi geçen ödeme belgelerine eklenen gecikme açıklamalarını
//           (görüşme notu, ödeme vaadi vb.) listeler.
//           "Yeni" butonu gizlidir: bir gecikme açıklaması her zaman belirli
//           bir OdemeBilgileri kaydına bağlıdır (bkz. GecikmeAciklamalariEditForm);
//           bu ekrandan bağımsız yeni not oluşturmanın anlamı yoktur — notlar
//           ilgili ödeme belgesi üzerinden eklenir. Mevcut notlar burada
//           görüntülenip (Düzelt) tarih/açıklama alanları güncellenebilir.
// =============================================================================

using DevExpress.XtraBars;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.GecikmeAciklamalariForms
{
    public partial class GecikmeAciklamalariListForm : BaseListForm
    {
        public GecikmeAciklamalariListForm()
        {
            InitializeComponent();
            bll = new GecikmeAciklamalariBll();
            Text = "Gecikme Açıklamaları";

            // Bir gecikme açıklaması her zaman mevcut bir OdemeBilgileri kaydına
            // bağlıdır — bu ekrandan bağımsız "Yeni" oluşturulamaz (bkz. dosya başlığı).
            //HideItems = new BarItem[] { btnYeni };
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Aciklama;
            formShow = new ShowEditForms<GecikmeAciklamalariEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((GecikmeAciklamalariBll)bll).List(x => true);
            Tablo.ViewCaption = "Gecikme Açıklamaları";
        }
    }
}
