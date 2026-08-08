// =============================================================================
// DOSYA   : StokDurumRaporuForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RaporForms
// AMAÇ    : Tüm aktif stokların şube bazlı mevcut miktar ve stok değerini
//           gösteren salt-okunur rapor ekranı. StokHareketleriBll.StokDurumRaporu()
//           tarafından hesaplanır — parametre gerektirmez, grid'in kendi
//           filtre satırından (StokAdi/SubeAdi vb.) daraltılabilir.
// =============================================================================

using DevExpress.XtraBars;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using DevExpress.XtraGrid;

namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    public partial class StokDurumRaporuForm : BaseListForm
    {
        public StokDurumRaporuForm()
        {
            InitializeComponent();
            bll = new StokHareketleriBll();
            Text = "Stok Durum Raporu";

            // Rapor ekranı — kayıt eklenip/düzenlenip silinemez.
            HideItems = new BarItem[] { btnYeni, btnDuzelt, btnSil };
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.StokDurumRaporu;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((StokHareketleriBll)bll).StokDurumRaporu().ToList();
            Tablo.ViewCaption = "Stok Durum Raporu";
        }

        /// <summary>Rapor satırlarının bağlı bir kart formu yok.</summary>
        protected override void ShowEditForm(long id) { }

        /// <summary>Rapor ekranında silme işlemi desteklenmiyor.</summary>
        protected override void EntityDelete() { }
    }
}
