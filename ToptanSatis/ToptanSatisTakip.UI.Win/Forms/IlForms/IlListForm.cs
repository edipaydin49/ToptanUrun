// =============================================================================
// DOSYA   : IlListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / IlForms
// AMAÇ    : İl kayıtlarını listeleyen form.
//           Hem ana menüden bağımsız açılabilir,
//           hem de SubeEditForm ve IlceEditForm'dan
//           ShowDialogListForm ile seçim amacıyla açılır.
// GRID    : Id | Kod | İl Adı | Plaka Kodu
// NOT     : Il : BaseEntity — Durum alanı yok; aktif/pasif butonu çalışmaz.
//           List() → x => true ile tüm kayıtlar listelenir.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.IlForms
{
    /// <summary>
    /// İl listesi formu.
    /// Ana menüden açıldığında tüm illeri listeler.
    /// ShowDialogListForm ile açıldığında seçilen IlL DTO döndürülür.
    /// </summary>
    public partial class IlListForm : BaseListForm
    {
        /// <summary>
        /// Constructor — BLL ve form başlığı atanır.
        /// IlBll parametresiz: liste formu DbContext'i doğrudan kullanır.
        /// </summary>
        public IlListForm()
        {
            InitializeComponent();
            bll = new IlBll();
            Text = "İl Listesi";
        }

        /// <summary>
        /// Grid, navigator ve form tipi tanımlamaları.
        /// formShow: IlEditForm açılacağını belirtir.
        /// navigator: LongNavigator.GetNavigator() — public wrapper metodu.
        /// </summary>
        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Il;
            formShow = new ShowEditForms<IlEditForm>();
            navigator = longNavigator.Navigator;
        }

        /// <summary>
        /// Grid'i doldurur.
        /// Il : BaseEntity — Durum yok; x => true ile tüm kayıtlar listelenir.
        /// IlBll.List() → IlL DTO listesi döner (alfabetik il adına göre sıralı).
        /// </summary>
        protected override void Listele()
        {
            grid.DataSource = ((IlBll)bll).List(x => true);
            Tablo.ViewCaption = "İller";
        }
    }
}