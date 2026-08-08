// =============================================================================
// DOSYA   : FiltreEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / FiltreForms
// AMAÇ    : Grid filtre şablonu ekleme ve düzenleme formu.
//           Kullanıcı, DevExpress FilterControl ile hedef grid'in kolonları
//           üzerinden GÖRSEL filtre kurar; FilterString olarak kaydedilir.
//           Kaydedilen filtre BaseListForm.FiltreSec() ile grid'e uygulanır:
//             Tablo.ActiveFilterString = entity.FiltreMetni;
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod               — MyKodTextEdit  (otomatik üretilir; Kod unique DEĞİL)
//   txtFiltreAdi         — MyTextEdit     (ZorunluAlan: "Filtre Adı")
//   filterControl        — DevExpress.XtraEditors.FilterControl
//                          SourceControl = hedef grid (constructor prm[1])
//                          Kullanıcı kolon+koşul seçerek filtre kurar
//   !! tglDurum YOK !!   — Filtre : BaseEntity → Durum alanı yoktur
// CONSTRUCTOR PARAMETRELERİ (FiltreListForm.ShowEditForm'dan gelir):
//   prm[0] = KartTuru?   → filtrenin ait olduğu kart (Cari, Stok, Banka ...)
//   prm[1] = GridControl → FilterControl.SourceControl kaynağı (kolon listesi)
// KURAL   : KartTuru kullanıcıya SORULMAZ — hangi listeden açıldıysa
//           o kartın türü otomatik atanır (Insert'te prm[0],
//           Update'te mevcut kaydın KartTuru'su korunur).
//           _gridControl null ise (bağımsız açılış) FilterControl kolonsuz
//           çalışır — FilterString yine elle düzenlenebilir.
// =============================================================================

using DevExpress.XtraGrid;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.FiltreForms
{
    /// <summary>
    /// Filtre şablonu düzenleme formu.
    /// FilterControl ile görsel filtre kurulur; sonuç FiltreMetni alanına
    /// FilterString olarak kaydedilir.
    /// Filtre : BaseEntity — Durum alanı yoktur, tglDurum kullanılmaz.
    /// </summary>
    public partial class FiltreEditForm : BaseEditForm
    {
        #region Variables

        /// <summary>
        /// Filtrenin ait olduğu hedef kart türü — prm[0] ile gelir.
        /// Insert modunda yeni kayda atanır; Update'te mevcut değer korunur.
        /// </summary>
        private readonly KartTuru? _kartTuru;

        /// <summary>
        /// FilterControl'ün kolon kaynağı olan hedef grid — prm[1] ile gelir.
        /// Null ise FilterControl kolonsuz çalışır (bağımsız açılış).
        /// </summary>
        private readonly GridControl _gridControl;

        #endregion

        #region Constructors

        /// <summary>
        /// Parametresiz constructor — tasarımcı/bağımsız açılış içindir.
        /// </summary>
        public FiltreEditForm()
        {
            InitializeComponent();
            FormAyarla();
        }

        /// <summary>
        /// FiltreListForm.ShowEditForm'dan çağrılan parametreli constructor.
        /// Activator.CreateInstance(typeof(FiltreEditForm), prm) ile oluşturulur.
        /// </summary>
        /// <param name="prm">
        /// prm[0] = KartTuru? (hedef kart), prm[1] = GridControl (kolon kaynağı).
        /// </param>
        public FiltreEditForm(params object[] prm)
        {
            InitializeComponent();

            if (prm != null && prm.Length > 0 && prm[0] is KartTuru kartTuru)
                _kartTuru = kartTuru;
            if (prm != null && prm.Length > 1)
                _gridControl = prm[1] as GridControl;

            FormAyarla();
        }

        /// <summary>
        /// Her iki constructor'ın ortak kurulumu:
        /// BLL, KartTuru, DataLayout ataması + FilterControl kaynak bağlantısı.
        /// </summary>
        private void FormAyarla()
        {
            bll = new FiltreBll(this);
            kartTuru = KartTuru.Filtre;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Filtre Kartı";

            // FilterControl'e hedef grid bağlanır — kullanıcı o grid'in
            // kolonları üzerinden görsel filtre kurar
            if (_gridControl != null)
                filterControl.SourceControl = _gridControl;

            // FilterControl, DevExpress.XtraEditors.FilterControl tipindedir —
            // BaseEditForm.BindControlEvents yalnızca MyButtonEdit/BaseEdit
            // türevlerini tarar, FilterControl bu türlerden değildir. Bu
            // yüzden kullanıcı görsel filtreyi değiştirdiğinde GuncelNesneOlustur()
            // hiç tetiklenmiyordu — Kaydet butonu aktif olmuyordu ("Filtre
            // Düzenlemek istediğimde kaydet butonu aktif olmuyor"). FilterChanged
            // event'i burada elle bağlanıyor.
            filterControl.FilterChanged += (s, e) => { if (isLoaded) GuncelNesneOlustur(); };

            EventsLoad();
        }

        #endregion

        #region BaseEditForm Overrides

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Filtre : BaseEntity — FilterFunctions.Filter KULLANILMAZ,
        /// Id bazlı x => x.Id == id filtresi yeterlidir.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Filtre();
                    id = BaseIslemTuru.IdOlustur((Filtre)oldEntity);
                    txtKod.Text = ((FiltreBll)bll).YeniKodVer();
                    txtFiltreAdi.Text = string.Empty;
                    filterControl.FilterString = string.Empty; // boş filtre ile başla
                }
                else
                {
                    // BaseEntity — Durum yok, Id bazlı basit filtre
                    oldEntity = ((FiltreBll)bll).Single(x => x.Id == id);
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// FiltreBll varsayılan Single kullanır → (Filtre) ENTITY cast (DTO yok).
        /// FiltreMetni → FilterControl.FilterString'e yüklenir;
        /// kullanıcı mevcut filtreyi görsel olarak düzenleyebilir.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;

            var e = (Filtre)oldEntity;
            txtKod.Text = e.Kod;
            txtFiltreAdi.Text = e.FiltreAdi;
            filterControl.FilterString = e.FiltreMetni; // görsel kurucuya yükle
        }

        /// <summary>
        /// Kontrol değerlerinden yeni Filtre entity'si oluşturur.
        /// FiltreMetni = FilterControl.FilterString (görsel kurucunun çıktısı).
        /// KartTuru: Insert'te prm[0]'dan; Update'te mevcut kaydınki korunur
        /// (filtre başka kartın listesine taşınamaz).
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Filtre
            {
                Id = id,
                Kod = txtKod.Text,
                FiltreAdi = txtFiltreAdi.Text,
                FiltreMetni = filterControl.FilterString,
                // Insert → dışarıdan gelen kart; Update → mevcut değer korunur;
                // ikisi de yoksa (bağımsız açılış) Filtre'nin kendisi atanır
                KartTuru = _kartTuru
                              ?? (oldEntity as Filtre)?.KartTuru
                              ?? KartTuru.Filtre
            };
            ButonEnabledDurumu();
        }

        /// <summary>Yeni filtre ekler. Aynı Kod ile başka kayıt olamaz.</summary>
        protected override bool EntityInsert()
            => ((FiltreBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        /// <summary>Filtreyi günceller. Aynı Kod, farklı Id'li başka kayıt olamaz.</summary>
        protected override bool EntityUpdate()
            => ((FiltreBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);

        #endregion
    }
}