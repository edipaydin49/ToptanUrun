// =============================================================================
// DOSYA   : BankaHareketleriListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / BankaHareketleriForms
// AMAÇ    : Banka hesabı giriş/çıkış hareket dökümü — salt okunur bir ledger
//           ekranıdır (KasaHareketleriListForm ile birebir aynı desen).
//           Hareketler MakbuzBll.Insert() tarafından (Banka hesaplı
//           Tahsilat/Ödeme/Virman makbuzlarında) otomatik oluşturulur, bu
//           ekrandan elle eklenip silinemez/düzenlenemez.
// =============================================================================

using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Base;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;

namespace ToptanSatisTakip.UI.Win.Forms.BankaHareketleriForms
{
    public partial class BankaHareketleriListForm : BaseListForm
    {
        public BankaHareketleriListForm()
        {
            InitializeComponent();
            bll = new BankaHareketleriBll();
            Text = "Banka Hareketleri";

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
            BaseKartTuru = KartTuru.BankaHareketleri;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((BankaHareketleriBll)bll).List(x => true);
            Tablo.ViewCaption = "Banka Hareketleri";
        }

        /// <summary>
        /// Düzenlenebilir bir kayıt yok — formShow atanmadığından override
        /// edilmezse çift tıklamada null referans hatası oluşur.
        /// </summary>
        protected override void ShowEditForm(long id) { }

        /// <summary>
        /// BankaHareketleriBll (BaseHareketBll) IBaseCommonBll uygulamaz —
        /// temel sınıfın Delete() cast'i InvalidCastException fırlatır.
        /// Silme bu ekranda desteklenmiyor.
        /// </summary>
        protected override void EntityDelete() { }
    }
}
