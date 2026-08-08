// =============================================================================
// DOSYA   : TabloDokumParametreleri.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RaporForms
// AMAÇ    : Grid yazdırma/önizleme öncesi kullanıcıdan yazdırma parametrelerini
//           (yön, sığdırma, çizgiler, yazıcı, adet, önizleme/yazdır) alan
//           dialog. TablePrintingFunctions.Yazdir() tarafından açılır.
//
//           NOT: BaseEditForm/ShowDialogEditForms&lt;T&gt; altyapısı DokumParametleri
//           (BaseEntity değil, ayrı bir IBaseEntity) için tasarlanmıştı, ancak
//           oldEntity/currentEntity alanları BaseEntity tipinde olduğundan
//           (Kaydet akışı için gerekli VeriDegisimYeriGetir karşılaştırması
//           null/null kaldığından btnKaydet hep pasif kalırdı) buraya uymuyor.
//           Bu yüzden StokHareketEkleForm/TarihAraligiSecForm ile aynı desende
//           bağımsız bir XtraForm olarak, düz Tamam/İptal akışıyla yazıldı.
// =============================================================================

using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    public partial class TabloDokumParametreleri : XtraForm
    {
        /// <summary>Tamam'a basılınca doldurulan sonuç nesnesi.</summary>
        public DokumParametleri Sonuc { get; private set; }

        public TabloDokumParametreleri(string raporBaslik)
        {
            InitializeComponent();
            Text = "Yazdırma Parametreleri";

            txtRaporBaslik.Text = raporBaslik;

            DoldurCombo<EvetHayir>(cmbBaslikEkle, EvetHayir.Evet);
            DoldurCombo<RaporuKagidaSigdirmaTuru>(cmbRaporuKagidaSigdir, RaporuKagidaSigdirmaTuru.SutunlariDaraltarakSigdir);
            DoldurCombo<YazdirmaYonu>(cmbYazdirmaYonu, YazdirmaYonu.Otomatik);
            DoldurCombo<EvetHayir>(cmbYatayCizgileriGoster, EvetHayir.Evet);
            DoldurCombo<EvetHayir>(cmbDikeyCizgileriGoster, EvetHayir.Evet);
            DoldurCombo<EvetHayir>(cmbSutunBasliklariniGoster, EvetHayir.Evet);

            cmbYaziciAdi.Properties.Items.Clear();
            foreach (var yazici in GeneralFunctions.YazicilariListele())
                cmbYaziciAdi.Properties.Items.Add(yazici);
            var varsayilanYazici = GeneralFunctions.DefaultYazici();
            cmbYaziciAdi.EditValue = cmbYaziciAdi.Properties.Items.Contains(varsayilanYazici)
                ? varsayilanYazici
                : cmbYaziciAdi.Properties.Items.Cast<string>().FirstOrDefault();

            txtYazdirilacakAdet.Value = 1;

            // Bu form yalnızca tablo (grid) yazdırma/önizleme akışını destekler —
            // DokumSekli.RaporBaskiOnizleme/RaporYazdir (XtraReport nesneleri için)
            // kapsam dışıdır, bkz. TablePrintingFunctions.RaporDokumu().
            cmbDokumSekli.Properties.Items.Clear();
            cmbDokumSekli.Properties.Items.Add(DokumSekli.TabloBaskiOnizleme.ToName());
            cmbDokumSekli.Properties.Items.Add(DokumSekli.TabloYazdir.ToName());
            cmbDokumSekli.EditValue = DokumSekli.TabloBaskiOnizleme.ToName();

            btnTamam.Click += (s, e) => Tamam();
            btnIptal.Click += (s, e) => Close();
        }

        private static void DoldurCombo<T>(MyComboBoxEdit combo, T varsayilan) where T : struct
        {
            combo.Properties.Items.Clear();
            foreach (T deger in Enum.GetValues(typeof(T)))
                combo.Properties.Items.Add(((Enum)(object)deger).ToName());
            combo.EditValue = ((Enum)(object)varsayilan).ToName();
        }

        private void Tamam()
        {
            Sonuc = new DokumParametleri
            {
                RaporBaslik = txtRaporBaslik.Text,
                BaslikEkle = Deger<EvetHayir>(cmbBaslikEkle),
                RaporuKagidaSigdir = Deger<RaporuKagidaSigdirmaTuru>(cmbRaporuKagidaSigdir),
                YazdirmaYonu = Deger<YazdirmaYonu>(cmbYazdirmaYonu),
                YatayCizgileriGoster = Deger<EvetHayir>(cmbYatayCizgileriGoster),
                DikeyCizgileriGoster = Deger<EvetHayir>(cmbDikeyCizgileriGoster),
                SutunBasliklariniGoster = Deger<EvetHayir>(cmbSutunBasliklariniGoster),
                YaziciAdi = cmbYaziciAdi.EditValue?.ToString(),
                YazdirilacakAdet = (int)txtYazdirilacakAdet.Value,
                DokumSekli = Deger<DokumSekli>(cmbDokumSekli)
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private static T Deger<T>(MyComboBoxEdit combo) where T : struct
            => (combo.EditValue?.ToString() ?? string.Empty).GetEnum<T>();
    }
}
