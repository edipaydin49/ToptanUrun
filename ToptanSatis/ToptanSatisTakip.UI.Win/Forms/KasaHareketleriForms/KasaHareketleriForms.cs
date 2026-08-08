// =============================================================================
// DOSYA   : KasaHareketleriListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / KasaHareketleriForms
// AMAÇ    : Kasa giriş/çıkış hareket dökümü — salt okunur bir ledger ekranıdır
//           (StokHareketleriListForm ile aynı desen). Hareketler MakbuzBll.
//           Insert() tarafından (Kasa hesaplı Tahsilat/Ödeme/Virman
//           makbuzlarında) otomatik oluşturulur, bu ekrandan elle eklenip
//           silinemez/düzenlenemez.
// =============================================================================

using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Base;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;

namespace ToptanSatisTakip.UI.Win.Forms.KasaHareketleriForms
{
    public partial class KasaHareketleriListForm : BaseListForm
    {
        public KasaHareketleriListForm()
        {
            InitializeComponent();
            bll = new KasaHareketleriBll();
            Text = "Kasa Hareketleri";

            // Hareketler makbuz kaydedilince otomatik oluşur —
            // bu ekrandan elle eklenip silinemez/düzenlenemez.
            HideItems = new BarItem[] { btnYeni, btnSil, btnDuzelt };

            tablo.CustomColumnDisplayText += Tablo_CustomColumnDisplayText;
        }

        /// <summary>İşlem türü enum değerini Türkçe açıklamayla gösterir.</summary>
        private void Tablo_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column == colIslemTuru && e.Value is MakbuzTuru islemTuru)
                e.DisplayText = islemTuru.ToName();
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.KasaHareketleri;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((KasaHareketleriBll)bll).List(x => true);
            Tablo.ViewCaption = "Kasa Hareketleri";
        }

        /// <summary>
        /// Düzenlenebilir bir kayıt yok — formShow atanmadığından override
        /// edilmezse çift tıklamada null referans hatası oluşur.
        /// </summary>
        protected override void ShowEditForm(long id) { }

        /// <summary>
        /// KasaHareketleriBll (BaseHareketBll) IBaseCommonBll uygulamaz —
        /// temel sınıfın Delete() cast'i InvalidCastException fırlatır.
        /// Silme bu ekranda desteklenmiyor.
        /// </summary>
        protected override void EntityDelete() { }
    }
}
