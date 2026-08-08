// =============================================================================
// DOSYA   : IlceListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / IlceForms
// AMAÇ    : İlçe kayıtlarını listeleyen form.
//           İki modda çalışır:
//           1. Ana menüden parametresiz açılınca → TÜM ilçeler listelenir.
//           2. SubeEditForm'dan ShowDialogListForm(KartTuru.Ilce, id, ilId) ile
//              açılınca → Sadece seçili ile ait ilçeler listelenir.
// GRID    : Id | Kod | İlçe Adı | İl Adı (JOIN)
// KULLANIM:
//   Tüm ilçeler:
//     ShowListForms<IlceListForm>.ShowListForm(KartTuru.Ilce);
//   İle göre filtrelenmiş (SubeEditForm'dan):
//     ShowListForms<IlceListForm>.ShowDialogListForm(KartTuru.Ilce, txtIlce.Id, ilId);
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.IlceForms
{
    /// <summary>
    /// İlçe listesi formu.
    /// Parametresiz açılınca tüm ilçeleri listeler.
    /// IlId parametresi verilince sadece o ile ait ilçeleri listeler.
    /// ShowDialogListForm ile açılınca seçilen IlceL DTO döndürülür.
    /// </summary>
    public partial class IlceListForm : BaseListForm
    {
        // ── Private Fields ───────────────────────────────────────────────────

        /// <summary>
        /// Filtrelenecek ilin Id'si.
        /// Null ise tüm ilçeler listelenir.
        /// ShowDialogListForm(kartTuru, seciliId, ilId) ile dışarıdan set edilir.
        /// </summary>
        private readonly long? _ilId;

        // ── Constructors ─────────────────────────────────────────────────────

        /// <summary>
        /// Parametresiz constructor — ana menüden açılınca tüm ilçeler listelenir.
        /// </summary>
        public IlceListForm()
        {
            InitializeComponent();
            bll = new IlceBll();
            _ilId = null; // filtre yok — tüm ilçeler
            Text = "İlçe Listesi";
        }

        /// <summary>
        /// İl filtreli constructor — SubeEditForm'dan ShowDialogListForm ile açılınca
        /// sadece seçili ile ait ilçeler listelenir.
        /// ShowListForms.ShowDialogListForm(KartTuru.Ilce, txtIlce.Id, ilId) ile çağrılır.
        /// </summary>
        /// <param name="ilId">Filtrelenecek ilin Id değeri.</param>
        public IlceListForm(long ilId)
        {
            InitializeComponent();
            bll = new IlceBll();
            _ilId = ilId;
            Text = "İlçe Listesi";
        }

        // ── BaseListForm Overrides ────────────────────────────────────────────

        /// <summary>
        /// Grid, navigator ve form tipi tanımlamaları.
        /// formShow: IlceEditForm açılacağını belirtir.
        /// </summary>
        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Ilce;
            formShow = new ShowEditForms<IlceEditForm>();
            navigator = longNavigator.Navigator;
        }

        /// <summary>
        /// Grid'i doldurur.
        /// _ilId null ise tüm ilçeler, değilse sadece o ile ait ilçeler listelenir.
        /// IlceBll.IleGoreListele(ilId) → sadece seçili ile ait IlceL DTO listesi.
        /// IlceBll.List(x => true)      → tüm ilçeler.
        /// </summary>
        protected override void Listele()
        {
            var ilceBll = (IlceBll)bll;

            if (_ilId.HasValue)
            {
                // İle göre filtrelenmiş — SubeEditForm'dan gelince bu dal çalışır
                grid.DataSource = ilceBll.IleGoreListele(_ilId.Value);
                Tablo.ViewCaption = "İlçeler (Seçili İle Ait)";
            }
            else
            {
                // Tüm ilçeler — ana menüden açılınca bu dal çalışır
                grid.DataSource = ilceBll.List(x => true);
                Tablo.ViewCaption = "İlçeler (Tümü)";
            }
        }
    }
}