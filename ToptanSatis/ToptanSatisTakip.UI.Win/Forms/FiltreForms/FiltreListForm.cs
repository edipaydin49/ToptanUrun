// =============================================================================
// DOSYA   : FiltreListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / FiltreForms
// AMAÇ    : Grid filtre şablonlarını listeleyen form.
//           BaseListForm.FiltreSec() tarafından çağrılır:
//             ShowListForms<FiltreListForm>.ShowDialogListForm(
//                 KartTuru.Filtre, _filtreId, BaseKartTuru, Tablo.GridControl);
//           → prm[0] = hedef KartTuru (hangi listenin filtreleri),
//             prm[1] = GridControl   (FiltreEditForm'da FilterControl kaynağı).
// GRID    : Kod | Filtre Adı | Kart Türü
// KURAL   : Filtre : BaseEntity → Durum YOK; aktif/pasif filtresi çalışmaz.
//           Listede yalnızca hedef kartın (_kartTuru) filtreleri gösterilir.
//           Yeni/Düzelt → ShowEditForm OVERRIDE edilir; FiltreEditForm'a
//           _kartTuru ve _gridControl parametreleri static overload ile geçilir
//           (base formShow parametresiz CreateInstance yaptığından yetersizdir).
// =============================================================================

using DevExpress.XtraGrid;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.FiltreForms
{
    /// <summary>
    /// Filtre şablonu listesi formu.
    /// Belirli bir kartın (örn. Cari Listesi) kayıtlı filtrelerini listeler;
    /// seçilen filtre BaseListForm tarafından grid'e uygulanır.
    /// </summary>
    public partial class FiltreListForm : BaseListForm
    {
        #region Variables

        /// <summary>
        /// Filtrelerin ait olduğu hedef kart türü.
        /// FiltreSec'ten prm[0] ile gelir; null ise TÜM filtreler listelenir
        /// (bağımsız yönetim ekranı senaryosu).
        /// </summary>
        private readonly KartTuru? _kartTuru;

        /// <summary>
        /// Filtrenin uygulanacağı grid — FiltreEditForm'daki FilterControl'ün
        /// SourceControl'ü olur (kolon listesi buradan gelir).
        /// prm[1] ile gelir; bağımsız açılışta null'dır.
        /// </summary>
        private readonly GridControl _gridControl;

        #endregion

        #region Constructors

        /// <summary>
        /// Parametresiz constructor — bağımsız/tasarımcı açılışı.
        /// Tüm kartların filtreleri listelenir; FilterControl kolonsuz çalışır.
        /// </summary>
        public FiltreListForm()
        {
            InitializeComponent();
            bll = new FiltreBll();
            Text = "Filtre Listesi";
        }

        /// <summary>
        /// FiltreSec'ten çağrılan parametreli constructor.
        /// Activator.CreateInstance(typeof(FiltreListForm), prm) ile oluşturulur.
        /// </summary>
        /// <param name="prm">
        /// prm[0] = KartTuru (hedef kart), prm[1] = GridControl (kaynak grid).
        /// </param>
        public FiltreListForm(params object[] prm)
        {
            InitializeComponent();
            bll = new FiltreBll();
            Text = "Filtre Listesi";

            if (prm != null && prm.Length > 0 && prm[0] is KartTuru kartTuru)
                _kartTuru = kartTuru;
            if (prm != null && prm.Length > 1)
                _gridControl = prm[1] as GridControl;
        }

        #endregion

        #region BaseListForm Overrides

        /// <summary>
        /// Grid, navigator ve form tipi tanımlamaları.
        /// formShow atanır ama Yeni/Düzelt akışı ShowEditForm override'ı ile
        /// parametreli static overload üzerinden yürür.
        /// </summary>
        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Filtre;
            formShow = new ShowEditForms<FiltreEditForm>();
            navigator = longNavigator.Navigator;
        }

        /// <summary>
        /// Grid'i doldurur.
        /// _kartTuru doluysa yalnızca o karta ait filtreler,
        /// null ise tüm filtreler listelenir.
        /// Filtre : BaseEntity — Durum yok, FilterFunctions KULLANILMAZ.
        /// </summary>
        protected override void Listele()
        {
            var filtreBll = (FiltreBll)bll;

            grid.DataSource = _kartTuru.HasValue
                ? filtreBll.List(x => x.KartTuru == _kartTuru.Value)
                : filtreBll.List(x => true);

            Tablo.ViewCaption = _kartTuru.HasValue
                ? $"Filtreler — {_kartTuru.Value}"
                : "Filtreler — Tümü";
        }

        /// <summary>
        /// Yeni/Düzelt akışı OVERRIDE:
        /// FiltreEditForm constructor'ına _kartTuru ve _gridControl geçmek için
        /// base'in parametresiz formShow çağrısı yerine
        /// ShowEditForms'un STATIC parametreli overload'u kullanılır.
        /// Dönen id ile base davranışı (grid yenileme + satır odaklama) korunur.
        /// </summary>
        /// <param name="id">0 = yeni kayıt; >0 = düzenlenecek kayıt Id'si.</param>
        protected override void ShowEditForm(long id)
        {
            // _kartTuru null olabilir (bağımsız açılış) — FiltreEditForm bunu tolere eder
            var result = ShowEditForms<FiltreEditForm>.ShowDialogEditForms(
                KartTuru.Filtre, id, _kartTuru, _gridControl);

            // Base'deki kayıt sonrası davranış: listele + kaydedilen satıra odaklan
            ShowEditFormDefault(result);
        }

        #endregion
    }
}