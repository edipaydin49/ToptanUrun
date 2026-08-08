// =============================================================================
// DOSYA   : MuhasebeFisiListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / MuhasebeFisiForms
// AMAÇ    : Otomatik oluşturulan muhasebe fişlerini listeler (fatura/makbuz
//           kesildiğinde MuhasebeOtomasyonBll tarafından oluşturulur).
//           "Yeni" ve "Sil" gizlidir — fişler bu ekrandan elle oluşturulamaz
//           veya silinemez, sadece "Düzelt" ile (salt okunur) incelenebilir.
// =============================================================================

using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Base;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.MuhasebeFisiForms
{
    public partial class MuhasebeFisiListForm : BaseListForm
    {
        public MuhasebeFisiListForm()
        {
            InitializeComponent();
            bll = new MuhasebeFisiBll();
            Text = "Muhasebe Fişleri";

            // Fişler otomatik oluşturulur — bu ekrandan elle eklenip silinemez.
            HideItems = new BarItem[] { btnYeni, btnSil };

            tablo.CustomColumnDisplayText += Tablo_CustomColumnDisplayText;
        }

        /// <summary>Fiş türü kısa kodunu ("SF" vb.) Türkçe açıklamayla gösterir.</summary>
        private void Tablo_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column == colFisTuru && e.Value is string fisTuru)
                e.DisplayText = MuhasebeFisiBll.FisTuruAdi(fisTuru);
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.MuhasebeFisi;
            formShow = new ShowEditForms<MuhasebeFisiEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((MuhasebeFisiBll)bll).List(x => true);
            Tablo.ViewCaption = "Muhasebe Fişleri";
        }
    }
}
