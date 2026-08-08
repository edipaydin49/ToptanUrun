// =============================================================================
// DOSYA   : EFaturaListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / EFaturaForms
// AMAÇ    : Tüm e-Fatura/e-Arşiv/e-İrsaliye gönderim denemelerini (başarılı
//           olsun olmasın) listeleyen salt okunur ekran. Kayıtlar
//           SatisFaturaListForm'daki "e-Belge Gönder" butonundan
//           EFaturaBelgesiBll.Gonder() ile oluşturulur.
// =============================================================================

using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Base;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;

namespace ToptanSatisTakip.UI.Win.Forms.EFaturaForms
{
    public partial class EFaturaListForm : BaseListForm
    {
        public EFaturaListForm()
        {
            InitializeComponent();
            bll = new EFaturaBelgesiBll();
            Text = "e-Belge Gönderim Kayıtları";

            // Gönderim kayıtları elle eklenip silinemez — SatisFaturaListForm'daki
            // "e-Belge Gönder" akışından otomatik oluşur.
            HideItems = new BarItem[] { btnYeni, btnSil };

            tablo.CustomColumnDisplayText += Tablo_CustomColumnDisplayText;
        }

        /// <summary>Belge türü ve durum enum değerlerini Türkçe açıklamayla gösterir.</summary>
        private void Tablo_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column == colBelgeTuru && e.Value is EFaturaBelgeTuru belgeTuru)
                e.DisplayText = belgeTuru.ToName();
            else if (e.Column == colDurum && e.Value is EFaturaDurumu durum)
                e.DisplayText = durum.ToName();
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.EFaturaBelgesi;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((EFaturaBelgesiBll)bll)
                .List(x => true)
                .Cast<EFaturaBelgesiL>()
                .ToList();
            Tablo.ViewCaption = "e-Belge Gönderim Kayıtları";
        }

        /// <summary>Bu ekranda düzenlenebilir bir kayıt yok.</summary>
        protected override void ShowEditForm(long id) { }

        /// <summary>
        /// EFaturaBelgesiBll, IBaseCommonBll uygulamaz (bkz. BaseHareketBll) —
        /// temel sınıfın Delete() cast'i InvalidCastException fırlatır.
        /// Silme bu ekranda desteklenmiyor.
        /// </summary>
        protected override void EntityDelete() { }
    }
}
