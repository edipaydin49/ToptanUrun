// =============================================================================
// DOSYA   : BaseListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / Forms / BaseForms
// AMAÇ    : Tüm liste formlarının türediği temel RibbonForm.
//           Her liste formu 3 metodu override eder:
//             DegiskenleriDoldur() → Tablo, KartTuru, formShow, navigator atar
//             Listele()            → Grid DataSource'unu doldurur
//             BagliKartAc()        → Bağlı kart formunu açar (opsiyonel)
//
//           Ribbon butonları:
//             Yeni / Düzelt / Sil / Seç / Yenile / Filtrele
//             Gönder (Excel/PDF/Word/CSV/Txt)
//             Aktif-Pasif toggle / Sütunlar / Yazdır
//
//           Otomatik:
//             Form/tablo şablon kayıt & yükleme
//             Kullanıcı parametrelerine göre grid renkleri
//             Çoklu seçim (multiSelect) desteği
//             Filtre form entegrasyonu
// =============================================================================

using DevExpress.Utils.Extensions;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using ToptanSatisTakip.Common.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.UI.Yonetim.Functions;
using ToptanSatisTakip.UI.Yonetim.GeneralForms;
using ToptanSatisTakip.UI.Yonetim.Show.Interfaces;
using ToptanSatisTakip.UI.Yonetim.UserControls.Grid;
using ToptanSatisTakip.UI.Yonetim.UserControls.Controls.Navigators;
// Filtre şablonu özelliği UI.Win'in kendi FiltreListForm/FiltreEditForm'unu
// (kendi BaseListForm/BaseEditForm'undan türeyen) ve UI.Win'in kendi
// ShowListForms/ShowEditForms generic'lerini kullanır — Yönetim'in kendi
// Base form'larıyla tip uyumsuz olacağından burada YENİDEN TANIMLANMADI,
// aşağıda tam nitelikli (UI.Win. önekli) olarak referans alınıyor.
using FiltreListForm = ToptanSatisTakip.UI.Win.Forms.FiltreForms.FiltreListForm;
using FiltreEditForm = ToptanSatisTakip.UI.Win.Forms.FiltreForms.FiltreEditForm;

namespace ToptanSatisTakip.UI.Yonetim.Forms.BaseForms
{
    /// <summary>
    /// Tüm liste formlarının türediği temel sınıf.
    /// DegiskenleriDoldur(), Listele(), BagliKartAc() override edilir.
    /// </summary>
    public partial class BaseListForm : RibbonForm
    {
        #region Değişkenler

        private long _filtreId;                    // Aktif filtre şablonu Id'si
        private bool _tabloSablonKayitEdilecek;    // Grid düzeni değişti mi?
        private bool _formSablonKayitEdilecek;     // Form konumu değişti mi?

        // Alt sınıflar tarafından doldurulur
        protected IBaseFormShow formShow;      // Hangi EditForm açılacak
        protected KartTuru BaseKartTuru;  // Bu listenin kart türü
        protected IBaseBll bll;           // İş katmanı referansı
        protected BarItem[] ShowItems;     // Görünür yapılacak ribbon butonları
        protected BarItem[] HideItems;     // Gizlenecek ribbon butonları
        protected ControlNavigator navigator;     // Grid navigatörü

        // Durum değişkenleri
        protected bool aktifKartlariGoster = true;

        // ShowListForms tarafından dışarıdan atanan değişkenler
        protected internal GridView Tablo;
        protected internal bool AktifPasifButtonGoster = false;
        protected internal bool multiSelect;
        protected internal BaseEntity selectedEntity;
        protected internal long? seciliGelecekId;
        protected internal IList<long> ListeDisiTutulacakKayitlar;
        protected internal SelectRowFunctions RowSelect;
        protected internal bool EklenebilecekEntityVar = false;
        protected internal IList<BaseEntity> SelectedEntities;

        #endregion

        public BaseListForm()
        {
            InitializeComponent();
        }

        #region Event Bağlama

        /// <summary>
        /// Tüm ribbon ve tablo event'lerini bağlar.
        /// Yukle() içinden DegiskenleriDoldur()'dan sonra çağrılır.
        /// </summary>
        private void EventsLoad()
        {
            // Tüm ribbon butonlarını tek event handler'a bağla
            foreach (BarItem button in ribbonControl.Items)
                button.ItemClick += Button_ItemClick;

            // Tablo event'leri
            Tablo.DoubleClick += Tablo_DoubleClick;
            Tablo.KeyDown += Tablo_KeyDown;
            Tablo.MouseUp += Tablo_MouseUp;
            Tablo.ColumnWidthChanged += Tablo_ColumnWidthChanged;
            Tablo.ColumnPositionChanged += Tablo_ColumnPositionChanged;
            Tablo.EndSorting += Tablo_EndSorting;
            Tablo.FilterEditorCreated += Tablo_FilterEditorCreated;
            Tablo.ColumnFilterChanged += Tablo_ColumnFilterChanged;
            Tablo.CustomDrawFooterCell += Tablo_CustomDrawFooterCell;
            Tablo.FocusedRowObjectChanged += Tablo_FocusedRowObjectChanged;
            Tablo.RowDeleted += Tablo_RowDeleted;

            // Form event'leri
            Shown += BaseListForm_Shown;
            Load += BaseListForm_Load;
            FormClosing += BaseListForm_FormClosing;
            LocationChanged += BaseListForm_LocationChanged;
            SizeChanged += BaseListForm_SizeChanged;
        }

        #endregion

        #region Yardımcı Metodlar

        /// <summary>
        /// Satır/sütun görünürlüğünü dinamik olarak ayarlar.
        /// Alt sınıflar override ederek seçili satıra göre buton gösterebilir.
        /// </summary>
        protected virtual void SutunGizleGoster() { }

        /// <summary>
        /// Ribbon butonlarını MDI/Dialog moduna göre gösterir/gizler.
        /// ShowItems daima görünür, HideItems daima gizli yapılır.
        /// </summary>
        private void ButonGizleGoster()
        {
            // Seç butonu — dialog modunda görünür, MDI'da gizli
            btnSec.Visibility = AktifPasifButtonGoster
                ? BarItemVisibility.Never
                : IsMdiChild ? BarItemVisibility.Never : BarItemVisibility.Always;

            // Enter açıklaması — dialog modunda görünür
            barEnter.Visibility = IsMdiChild ? BarItemVisibility.Never : BarItemVisibility.Always;
            barEnterAciklama.Visibility = IsMdiChild ? BarItemVisibility.Never : BarItemVisibility.Always;

            // Aktif/Pasif toggle — normal liste modunda görünür
            btnAktifPasifKartlar.Visibility = AktifPasifButtonGoster
                ? BarItemVisibility.Always
                : !IsMdiChild ? BarItemVisibility.Never : BarItemVisibility.Always;

            // Özel butonlar
            ShowItems?.ForEach(x => x.Visibility = BarItemVisibility.Always);
            HideItems?.ForEach(x => x.Visibility = BarItemVisibility.Never);
        }

        /// <summary>
        /// Form ve grid şablonunu kaydeder (kapanış ve değişimde).
        /// </summary>
        private void SablonKaydet()
        {
            if (_formSablonKayitEdilecek)
                Name.FormSablonKaydet(Left, Top, Width, Height, WindowState);

            if (_tabloSablonKayitEdilecek)
                Tablo.TabloSablonKaydet(IsMdiChild
                    ? Name + " Tablosu"
                    : Name + " TablosuMDI");
        }

        /// <summary>
        /// Kaydedilen form ve grid şablonunu yükler (açılışta).
        /// </summary>
        private void SablonYukle()
        {
            if (IsMdiChild)
                Tablo.TabloSablonYukle(Name + " Tablosu");
            else
            {
                Name.FormSablonYukle(this);
                Tablo.TabloSablonYukle(Name + " TablosuMDI");
            }
        }

        /// <summary>
        /// Dialog modunda seçim yapar — tek veya çoklu seçim.
        /// Seç butonuna basınca veya Enter/DoubleClick ile çağrılır.
        /// </summary>
        protected virtual void SelectEntity()
        {
            if (multiSelect)
            {
                SelectedEntities = new List<BaseEntity>();

                if (RowSelect.SelectedRowCount() == 0)
                {
                    Messages.KartSecmemeUyariMesaji();
                    return;
                }

                SelectedEntities = RowSelect.GetSelectedRows();
            }
            else
            {
                selectedEntity = Tablo.GetRow<BaseEntity>();
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Aktif/Pasif toggle sonrasında caption günceller ve listeyi yeniler.
        /// </summary>
        private void FormCaptionAyarla()
        {
            if (btnAktifPasifKartlar == null)
            {
                Listele();
                return;
            }

            if (aktifKartlariGoster)
            {
                btnAktifPasifKartlar.Caption = "Pasif Kartlar";
                Tablo.ViewCaption = Text;
            }
            else
            {
                btnAktifPasifKartlar.Caption = "Aktif Kartlar";
                Tablo.ViewCaption = Text + " -Pasif Kartlar";
            }

            Listele();
        }

        /// <summary>
        /// Enter/DoubleClick işlemini MDI/Dialog moduna göre yönlendirir.
        /// MDI → Düzenle formu aç, Dialog → Seç.
        /// </summary>
        private void IslemTuruSec()
        {
            if (!IsMdiChild)
            {
                if (btnSec.Visibility == BarItemVisibility.Never)
                    btnDuzelt.PerformClick();
                else
                    SelectEntity();
            }
            else
            {
                btnDuzelt.PerformClick();
            }
        }

        /// <summary>
        /// Filtre şablonu seçim formunu açar ve seçilen filtreyi grid'e uygular.
        /// </summary>
        private void FiltreSec()
        {
            if (!KartTuru.Filtre.YetkiKontrolu(YetkiTuru.Gorebilir)) return;

            var entity = (Filtre)ToptanSatisTakip.UI.Win.Show.ShowListForms<FiltreListForm>.ShowDialogListForm(
                KartTuru.Filtre, _filtreId, BaseKartTuru, Tablo.GridControl);

            if (entity == null) return;

            _filtreId = entity.Id;
            Tablo.ActiveFilterString = entity.FiltreMetni;
        }

        #endregion

        #region Override Edilecek Virtual Metodlar

        /// <summary>
        /// Alt sınıf tarafından override edilir — zorunlu.
        /// Tablo, BaseKartTuru, formShow, navigator gibi değişkenler burada atanır.
        /// Örn:
        ///   Tablo         = tablo;
        ///   BaseKartTuru  = KartTuru.Cari;
        ///   formShow      = new ShowEditForms&lt;CariEditForm&gt;();
        ///   navigator     = longNavigator.Navigator;
        /// </summary>
        protected virtual void DegiskenleriDoldur() { }

        /// <summary>
        /// Alt sınıf tarafından override edilir — zorunlu.
        /// Grid DataSource'unu BLL ile doldurur.
        /// Örn: Tablo.GridControl.DataSource = bll.List(FilterFunctions.Filter&lt;Cari&gt;(aktifKartlariGoster));
        /// </summary>
        protected virtual void Listele() { }

        /// <summary>
        /// Düzenleme formunu açar. Varsayılan formShow.ShowDialogEditForms() çağırır.
        /// Özel davranış için alt sınıf override edebilir.
        /// </summary>
        protected virtual void ShowEditForm(long id)
        {
            var result = formShow.ShowDialogEditForms(BaseKartTuru, id);
            ShowEditFormDefault(result);
        }

        /// <summary>
        /// Kayıt başarılı ile kaydedilince grid'i günceller ve yeni satıra odaklanır.
        /// </summary>
        protected virtual void ShowEditFormDefault(long id)
        {
            if (id <= 0) return;
            aktifKartlariGoster = true;
            FormCaptionAyarla();
            Tablo.RowFocus("Id", id);
        }

        /// <summary>
        /// Seçili kaydı siler. BLL.Delete() başarılı ise grid satırını kaldırır.
        /// </summary>
        protected virtual void EntityDelete()
        {
            var entity = Tablo.GetRow<BaseEntity>();
            if (entity == null) return;
            if (!((IBaseCommonBll)bll).Delete(entity)) return;

            Tablo.DeleteSelectedRows();
            Tablo.RowFocus(Tablo.FocusedRowHandle);
        }

        /// <summary>Grid listesini yazdırır.</summary>
        protected virtual void Yazdir()
        {
            TablePrintingFunctions.Yazdir(Tablo, Tablo.ViewCaption, AnaForm.SubeAdi);
        }

        protected virtual void BaskiOnizleme() { }
        protected virtual void TahakkukYap() { }
        protected virtual void BelgeHareketleri() { }
        protected virtual void Duzelt() { }

        /// <summary>
        /// Bağlı kart formunu açar. BagliKartlar butonuna basınca çağrılır.
        /// Örn: Banka listesinde BankaSube listesini açmak için.
        /// </summary>
        protected virtual void BagliKartAc() { }

        #endregion

        #region Yukle — Form Yükleme

        /// <summary>
        /// Liste formunu hazırlar. ShowListForms tarafından Show/ShowDialog öncesinde çağrılır.
        /// Sıra: DegiskenleriDoldur → EventsLoad → grid ayarları → Listele → renkler
        /// </summary>
        protected internal void Yukle()
        {
            DegiskenleriDoldur();
            EventsLoad();

            // Çoklu seçim modu
            Tablo.OptionsSelection.MultiSelect = multiSelect;

            // Navigatörü grid'e bağla
            navigator.NavigatableControl = Tablo.GridControl;

            // Veriyi yükle
            Cursor.Current = Cursors.WaitCursor;
            Listele();
            Cursor.Current = DefaultCursor;

            // Kullanıcı parametrelerine göre grid renkleri
            Tablo.Appearance.ViewCaption.ForeColor =
                Color.FromArgb(AnaForm.KullaniciParametreleri.TableViewCaptionForeColor);
            Tablo.Appearance.HeaderPanel.ForeColor =
                Color.FromArgb(AnaForm.KullaniciParametreleri.TableColumnHeaderForeColor);

            // BandedGrid ise band panel rengini de ayarla
            if (Tablo is MyBandedGridView bandedGrid)
                bandedGrid.Appearance.BandPanel.ForeColor =
                    Color.FromArgb(AnaForm.KullaniciParametreleri.TableBandPanelForeColor);
        }





        #endregion

        #region Ribbon Button_ItemClick

        /// <summary>
        /// Tüm ribbon buton tıklamalarını yönetir.
        /// Alt sınıflar override ederek ek buton davranışları ekleyebilir.
        /// </summary>
        protected virtual void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            if (e.Item == btnGonder)
            {
                // Dropdown menüyü aç
                var link = (BarSubItemLink)e.Item.Links[0];
                link.Focus();
                link.OpenMenu();
                link.Item.ItemLinks[0].Focus();
            }
            else if (e.Item == btnStandarExcelDosyasi)
                Tablo.TabloDisariAktar(DosyaTuru.ExcelStandart, e.Item.Caption, Text);
            else if (e.Item == btnFormatliExcelDosyasi)
                Tablo.TabloDisariAktar(DosyaTuru.ExcelFormatli, e.Item.Caption, Text);
            else if (e.Item == btnExcelDosyasiFormatsiz)
                Tablo.TabloDisariAktar(DosyaTuru.ExcelFormatsiz, e.Item.Caption, Text);
            else if (e.Item == btnWordDosyasi)
                Tablo.TabloDisariAktar(DosyaTuru.WordDosyasi, e.Item.Caption, Text);
            else if (e.Item == btnPdfDosyasi)
                Tablo.TabloDisariAktar(DosyaTuru.PdfDosyasi, e.Item.Caption, Text);
            else if (e.Item == btnTxtDosyasi)
                Tablo.TabloDisariAktar(DosyaTuru.TxtDosyasi, e.Item.Caption, Text);
            else if (e.Item == btnYeni)
            {
                if (!BaseKartTuru.YetkiKontrolu(YetkiTuru.Ekleyebilir)) return;
                ShowEditForm(0);  // 0 = yeni kayıt
            }
            else if (e.Item == btnDuzelt)
                ShowEditForm(Tablo.GetRowId());
            else if (e.Item == btnSil)
            {
                if (!BaseKartTuru.YetkiKontrolu(YetkiTuru.Silebilir)) return;
                EntityDelete();
            }
            else if (e.Item == btnSec)
                SelectEntity();
            else if (e.Item == btnYenile)
                Listele();
            else if (e.Item == btnFiltrele)
                FiltreSec();
            else if (e.Item == btnTahakkukYap)
                TahakkukYap();
            else if (e.Item == btnKolonlar)
            {
                if (Tablo.CustomizationForm == null)
                    Tablo.ShowCustomization();
                else
                    Tablo.HideCustomization();
            }
            else if (e.Item == btnBelgeHareketleri)
                BelgeHareketleri();
            else if (e.Item == btnBagliKartlar)
                BagliKartAc();
            else if (e.Item == btnParametreler)
                BagliKartAc();
            else if (e.Item == btnYazdir)
                Yazdir();
            else if (e.Item == btnTabloYazdir)
                TablePrintingFunctions.Yazdir(Tablo, Tablo.ViewCaption, AnaForm.SubeAdi);
            else if (e.Item == btnBaskiOnizleme)
                BaskiOnizleme();
            else if (e.Item == btnTasarimDegistir)
                Duzelt();
            else if (e.Item == btnCikis)
                Close();
            else if (e.Item == btnAktifPasifKartlar)
            {
                aktifKartlariGoster = !aktifKartlariGoster;
                FormCaptionAyarla();
            }

            Cursor.Current = DefaultCursor;
        }

        #endregion

        #region Tablo Event'leri

        private void Tablo_ColumnFilterChanged(object sender, EventArgs e)
        {
            // Filtre temizlenince filtre Id'sini sıfırla
            if (string.IsNullOrEmpty(Tablo.ActiveFilterString))
                _filtreId = 0;
        }

        private void Tablo_CustomDrawFooterCell(object sender, FooterCellCustomDrawEventArgs e)
        {
            // Footer toplamlarını kolon editörünün hizalamasına göre çiz
            if (!Tablo.OptionsView.ShowFooter) return;
            if (e.Column.Summary.Count > 0 && e.Column.ColumnEdit != null)
                e.Appearance.TextOptions.HAlignment =
                    e.Column.ColumnEdit.Appearance.HAlignment;
        }

        private void Tablo_FocusedRowObjectChanged(
            object sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowObjectChangedEventArgs e)
        {
            SutunGizleGoster();
        }

        private void Tablo_RowDeleted(
            object sender,
            DevExpress.Data.RowDeletedEventArgs e)
        {
            SutunGizleGoster();
        }

        private void Tablo_FilterEditorCreated(
            object sender,
            DevExpress.XtraGrid.Views.Base.FilterControlEventArgs e)
        {
            // Yerleşik filtre editörü yerine FiltreEditForm'u aç
            if (!KartTuru.Filtre.YetkiKontrolu(YetkiTuru.Degistirebilir)) return;
            e.ShowFilterEditor = false;
            ToptanSatisTakip.UI.Win.Show.ShowEditForms<FiltreEditForm>.ShowDialogEditForms(
                KartTuru.Filtre, _filtreId, BaseKartTuru, Tablo.GridControl);
        }

        private void Tablo_EndSorting(object sender, EventArgs e)
            => _tabloSablonKayitEdilecek = true;

        private void Tablo_ColumnPositionChanged(object sender, EventArgs e)
            => _tabloSablonKayitEdilecek = true;

        private void Tablo_ColumnWidthChanged(
            object sender,
            DevExpress.XtraGrid.Views.Base.ColumnEventArgs e)
            => _tabloSablonKayitEdilecek = true;

        private void Tablo_MouseUp(object sender, MouseEventArgs e)
            => e.SagMenuGoster(sagMenu);

        private void Tablo_DoubleClick(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            IslemTuruSec();
            Cursor.Current = DefaultCursor;
        }

        private void Tablo_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    IslemTuruSec();
                    break;
                case Keys.Escape:
                    Close();
                    break;
            }
        }

        #endregion

        #region Form Event'leri

        private void BaseListForm_SizeChanged(object sender, EventArgs e)
        {
            if (!IsMdiChild)
                _formSablonKayitEdilecek = true;
        }

        private void BaseListForm_LocationChanged(object sender, EventArgs e)
        {
            if (!IsMdiChild)
                _formSablonKayitEdilecek = true;
        }

        private void BaseListForm_FormClosing(object sender, FormClosingEventArgs e)
            => SablonKaydet();

        private void BaseListForm_Load(object sender, EventArgs e)
            => SablonYukle();

        private void BaseListForm_Shown(object sender, EventArgs e)
        {
            Tablo.Focus();
            ButonGizleGoster();
            SutunGizleGoster();

            // Dialog modunda açılmışsa belirlenen Id'ye odaklan
            if (IsMdiChild || !seciliGelecekId.HasValue) return;
            Tablo.RowFocus("Id", seciliGelecekId);
        }

        #endregion
    }
}