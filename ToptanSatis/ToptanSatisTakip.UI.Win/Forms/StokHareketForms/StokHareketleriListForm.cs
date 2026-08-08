// =============================================================================
// DOSYA   : StokHareketleriListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / StokHareketForms
// AMAÇ    : Tüm stok hareketlerini (giriş/çıkış/transfer/sayım/fire) tek
//           defterde listeleyen salt-okunur ledger görünümü.
//           StokHareketleri : BaseHareketEntity (int Id) olduğundan standart
//           BaseEditForm ile düzenlenemez/silinemez — kaydedilen bir hareket
//           muhasebe defteri mantığıyla DEĞİŞTİRİLEMEZ. Bu yüzden Yeni/Düzelt/
//           Sil butonları gizlenir; "Yeni Hareket" özel butonu StokHareketEkleForm
//           adlı bağımsız (BaseEditForm türevi olmayan) bir dialog açar.
// =============================================================================

using DevExpress.XtraBars;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.StokHareketForms
{
    public partial class StokHareketleriListForm : BaseListForm
    {
        public StokHareketleriListForm()
        {
            InitializeComponent();
            bll = new StokHareketleriBll();
            Text = "Stok Hareketleri";

            // Kaydedilen bir hareket standart Yeni/Düzelt/Sil akışıyla
            // değiştirilemez — bkz. dosya başlığı.
            HideItems = new BarItem[] { btnYeni, btnDuzelt, btnSil };
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.StokHareketleri;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((StokHareketleriBll)bll).List(x => true);
            Tablo.ViewCaption = "Stok Hareketleri";
        }

        /// <summary>
        /// Bu ekranda düzenlenebilir bir kayıt yok — çift tıklama veya
        /// Düzelt butonu (gizli olsa da klavye kısayoluyla tetiklenebilir)
        /// hiçbir şey yapmamalı. formShow atanmadığından override edilmezse
        /// null referans hatası oluşur.
        /// </summary>
        protected override void ShowEditForm(long id) { }

        /// <summary>
        /// StokHareketleriBll, IBaseCommonBll uygulamaz (bkz. BaseHareketBll) —
        /// bu yüzden temel sınıfın Delete() cast'i InvalidCastException fırlatır.
        /// Silme bu ekranda desteklenmiyor.
        /// </summary>
        protected override void EntityDelete() { }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnYeniHareket) YeniHareketEkle();
            else if (e.Item == btnDepoTransferi) DepoTransferiYap();
        }

        private void YeniHareketEkle()
        {
            if (!BaseKartTuru.YetkiKontrolu(YetkiTuru.Ekleyebilir)) return;

            using (var form = new StokHareketEkleForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    Listele();
            }
        }

        /// <summary>
        /// Depodan depoya atomik transfer — kaynak depodan çıkış ve hedef
        /// depoya giriş hareketini tek işlemde oluşturan DepoTransferForm'u açar.
        /// </summary>
        private void DepoTransferiYap()
        {
            if (!BaseKartTuru.YetkiKontrolu(YetkiTuru.Ekleyebilir)) return;

            using (var form = new DepoTransferForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    Listele();
            }
        }
    }
}
