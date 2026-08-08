// =============================================================================
// DOSYA   : SatisRaporuForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RaporForms
// AMAÇ    : Belirtilen tarih aralığındaki satış fatura kalemlerini satır
//           bazında listeleyen salt-okunur rapor ekranı.
//           SatisFaturaKalemleriiBll.SatisRaporu() ile hesaplanır.
//           Tarih aralığı "Tarih Aralığı" ribbon butonuyla açılan
//           TarihAraligiSecForm dialogundan alınır. Varsayılan: son 30 gün.
// =============================================================================

using DevExpress.XtraBars;
using System;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;

namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    public partial class SatisRaporuForm : BaseListForm
    {
        private DateTime _baslangic = DateTime.Today.AddDays(-30);
        private DateTime _bitis = DateTime.Today;

        public SatisRaporuForm()
        {
            InitializeComponent();
            bll = new SatisFaturaKalemleriiBll();
            Text = "Satış Raporu";

            // Rapor ekranı — kayıt eklenip/düzenlenip silinemez.
            HideItems = new BarItem[] { btnYeni, btnDuzelt, btnSil };
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.SatisRaporu;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((SatisFaturaKalemleriiBll)bll).SatisRaporu(_baslangic, _bitis).ToList();
            Tablo.ViewCaption = $"Satış Raporu ({_baslangic:dd.MM.yyyy} - {_bitis:dd.MM.yyyy})";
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
