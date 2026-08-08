// =============================================================================
// DOSYA   : CariHesapEkstresiForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RaporForms
// AMAÇ    : Seçilen cari ve tarih aralığı için borç/alacak/bakiye hareketlerini
//           listeleyen salt-okunur ekstre raporu. CariEkstreBll.Ekstre()
//           tarafından hesaplanır. Parametreler "Parametreler" ribbon
//           butonuyla açılan CariEkstreParametreForm dialogundan alınır.
// =============================================================================

using DevExpress.XtraBars;
using System;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;

namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    public partial class CariHesapEkstresiForm : BaseListForm
    {
        private long? _cariId;
        private string _cariAdi;
        private DateTime _baslangic = DateTime.Today.AddMonths(-1);
        private DateTime _bitis = DateTime.Today;

        public CariHesapEkstresiForm()
        {
            InitializeComponent();
            Text = "Cari Hesap Ekstresi";

            // Rapor ekranı — kayıt eklenip/düzenlenip silinemez.
            HideItems = new BarItem[] { btnYeni, btnDuzelt, btnSil };
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.CariHesapRaporu;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            if (_cariId == null)
            {
                grid.DataSource = null;
                Tablo.ViewCaption = "Cari Hesap Ekstresi — \"Parametreler\" butonuyla cari ve tarih aralığı seçiniz";
                return;
            }

            using (var ekstreBll = new CariEkstreBll())
                grid.DataSource = ekstreBll.Ekstre(_cariId.Value, _baslangic, _bitis).ToList();

            Tablo.ViewCaption = $"Cari Hesap Ekstresi — {_cariAdi} ({_baslangic:dd.MM.yyyy} - {_bitis:dd.MM.yyyy})";
        }

        /// <summary>Rapor satırlarının bağlı bir kart formu yok.</summary>
        protected override void ShowEditForm(long id) { }

        /// <summary>Rapor ekranında silme işlemi desteklenmiyor.</summary>
        protected override void EntityDelete() { }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnParametreSec) ParametreSec();
        }

        private void ParametreSec()
        {
            using (var form = new CariEkstreParametreForm(_cariId, _cariAdi, _baslangic, _bitis))
            {
                if (form.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;

                _cariId = form.CariId;
                _cariAdi = form.CariAdi;
                _baslangic = form.Baslangic;
                _bitis = form.Bitis;

                Listele();
            }
        }
    }
}
