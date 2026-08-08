// =============================================================================
// DOSYA   : YaslandirmaRaporuForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RaporForms
// AMAÇ    : Bakiyesi pozitif (borçlu) tüm carilerin vadesi geçen tutarlarını
//           0-30/31-60/61-90/90+ gün dilimlerine göre gösteren salt-okunur
//           yaşlandırma raporu. CariEkstreBll.YaslandirmaRaporu() ile
//           hesaplanır — parametre gerektirmez.
// =============================================================================

using DevExpress.XtraBars;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;

namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    public partial class YaslandirmaRaporuForm : BaseListForm
    {
        public YaslandirmaRaporuForm()
        {
            InitializeComponent();
            Text = "Yaşlandırma Raporu";

            // Rapor ekranı — kayıt eklenip/düzenlenip silinemez.
            HideItems = new BarItem[] { btnYeni, btnDuzelt, btnSil };
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.YaslandirmaRaporu;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            using (var ekstreBll = new CariEkstreBll())
                grid.DataSource = ekstreBll.YaslandirmaRaporu((Cari x) => x.Durum).ToList();

            Tablo.ViewCaption = "Yaşlandırma Raporu";
        }

        /// <summary>Rapor satırlarının bağlı bir kart formu yok.</summary>
        protected override void ShowEditForm(long id) { }

        /// <summary>Rapor ekranında silme işlemi desteklenmiyor.</summary>
        protected override void EntityDelete() { }
    }
}
