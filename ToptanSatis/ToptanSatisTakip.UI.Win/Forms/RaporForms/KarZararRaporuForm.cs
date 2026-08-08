// =============================================================================
// DOSYA   : KarZararRaporuForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RaporForms
// AMAÇ    : Belirtilen tarih aralığında cari bazında ciro/maliyet/kâr
//           gösteren müşteri kârlılığı raporu. CariEkstreBll.Karlilik() ile
//           hesaplanır. Tarih aralığı "Tarih Aralığı" ribbon butonuyla
//           açılan TarihAraligiSecForm dialogundan alınır. Varsayılan: bu ay.
// =============================================================================

using DevExpress.XtraBars;
using System;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;

namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    public partial class KarZararRaporuForm : BaseListForm
    {
        private DateTime _baslangic = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        private DateTime _bitis = DateTime.Today;

        public KarZararRaporuForm()
        {
            InitializeComponent();
            Text = "Kâr / Zarar Raporu";

            // Rapor ekranı — kayıt eklenip/düzenlenip silinemez.
            HideItems = new BarItem[] { btnYeni, btnDuzelt, btnSil };
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.KarZararRaporu;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            using (var ekstreBll = new CariEkstreBll())
                grid.DataSource = ekstreBll.Karlilik(_baslangic, _bitis).ToList();

            Tablo.ViewCaption = $"Kâr / Zarar Raporu — Müşteri Kârlılığı ({_baslangic:dd.MM.yyyy} - {_bitis:dd.MM.yyyy})";
        }

        /// <summary>Rapor satırlarının bağlı bir kart formu yok.</summary>
        protected override void ShowEditForm(long id) { }

        /// <summary>Rapor ekranında silme işlemi desteklenmiyor.</summary>
        protected override void EntityDelete() { }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnTarihAraligi) TarihAraligiSec();
        }

        private void TarihAraligiSec()
        {
            using (var form = new TarihAraligiSecForm(_baslangic, _bitis))
            {
                if (form.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;

                _baslangic = form.Baslangic;
                _bitis = form.Bitis;

                Listele();
            }
        }
    }
}
