// =============================================================================
// DOSYA   : MyGridControl.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / UserControls / Grid
// AMAÇ    : Tüm liste formlarının ana grid kontrolü.
//           DevExpress GridControl'ü özelleştirerek proje standartlarını uygular:
//             - ViewCaption, HeaderPanel, FooterPanel renkleri Maroon
//             - Enter tuşunda sonraki kolona geçiş (EnterMoveNextColumn)
//             - Otomatik filtre satırı (ShowAutoFilterRow)
//             - Kolon genişlikleri sabit (ColumnAutoWidth = false)
//             - Sağ tık menüleri gizli (column/footer/group menüleri)
//             - Id ve Kod kolonları her grid'de varsayılan olarak eklenir
//             - Tarih kolonları otomatik ortalı ve AdvancingCaret mask alır
//           MyGridView ve MyGridColumn: StatusBarKisayol desteği ekler
// =============================================================================

using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System.ComponentModel;
using System.Drawing;
using ToptanSatisTakip.UI.Yonetim.Interfaces;

namespace ToptanSatisTakip.UI.Yonetim.UserControls.Grid
{
    /// <summary>
    /// ToptanSatiş projesinin tüm liste formlarında kullanılan standart grid kontrolü.
    /// Varsayılan view olarak MyGridView kullanır — tüm ayarlar otomatik uygulanır.
    /// </summary>
    [ToolboxItem(true)]
    public class MyGridControl : GridControl
    {
        protected override BaseView CreateDefaultView()
        {
            var view = (GridView)CreateView("MyGridView");

            // ── Renk Ayarları (Maroon tema) ──────────────────────────────────

            // Grid başlık (caption) alanı — "Cari Listesi" gibi
            view.Appearance.ViewCaption.ForeColor = Color.Maroon;

            // Kolon başlıkları — "Cari Adı", "Telefon" gibi
            view.Appearance.HeaderPanel.ForeColor = Color.Maroon;
            view.Appearance.HeaderPanel.TextOptions.HAlignment = HorzAlignment.Center;

            // Alt toplam satırı rengi
            view.Appearance.FooterPanel.ForeColor = Color.Maroon;
            view.Appearance.FooterPanel.Font = new Font("Tahoma", 8.25f, FontStyle.Bold);

            // ── Menü Ayarları ─────────────────────────────────────────────────

            // Sağ tık menülerini gizle — kullanıcı arayüzünü sade tutar
            view.OptionsMenu.EnableColumnMenu = false; // Kolon başlığı menüsü
            view.OptionsMenu.EnableFooterMenu = false; // Footer menüsü
            view.OptionsMenu.EnableGroupPanelMenu = false; // Gruplama paneli menüsü

            // ── Navigasyon Ayarları ───────────────────────────────────────────

            // Enter tuşu sonraki kolona geçer — hızlı veri girişi için
            view.OptionsNavigation.EnterMoveNextColumn = true;

            // ── Yazdırma Ayarları ─────────────────────────────────────────────
            view.OptionsPrint.AutoWidth = false;
            view.OptionsPrint.PrintFooter = false;
            view.OptionsPrint.PrintGroupFooter = false;

            // ── Görünüm Ayarları ──────────────────────────────────────────────

            // Grid başlık alanını göster (form adı/kart türü burada görünür)
            view.OptionsView.ShowViewCaption = true;

            // Otomatik filtre satırı — kullanıcı hızla arama yapabilir
            view.OptionsView.ShowAutoFilterRow = true;

            // Gruplama paneli gizli (toptan satışta gruplamaya gerek az)
            view.OptionsView.ShowGroupPanel = false;

            // Kolon genişlikleri designer'da belirlenen değerlerde sabit kalır
            view.OptionsView.ColumnAutoWidth = false;

            // Uzun metin varsa satır yüksekliği otomatik artar
            view.OptionsView.RowAutoHeight = true;

            // Filtre butonu her zaman görünür (fare üzerine gelmeden de)
            view.OptionsView.HeaderFilterButtonShowMode = FilterButtonShowMode.Button;

            // ── Varsayılan Kolonlar ───────────────────────────────────────────

            // Id kolonu — her kayıtta zorunlu, görünür ama düzenlenemez
            var idColumn = new MyGridColumn
            {
                Caption = "Id",
                FieldName = "Id"
            };
            idColumn.OptionsColumn.AllowEdit = false;
            idColumn.OptionsColumn.ShowInCustomizationForm = false; // Ctrl+T'de görünmesin
            view.Columns.Add(idColumn);

            // Kod kolonu — otomatik kod değeri, ortalı, düzenlenemez
            var kodColumn = new MyGridColumn
            {
                Caption = "Kod",
                FieldName = "Kod",
                Visible = true
            };
            kodColumn.OptionsColumn.AllowEdit = false;
            kodColumn.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
            kodColumn.AppearanceCell.Options.UseTextOptions = true;
            view.Columns.Add(kodColumn);

            return view;
        }

        protected override void RegisterAvailableViewsCore(InfoCollection collection)
        {
            base.RegisterAvailableViewsCore(collection);

            // Sürükle-bırak ile yeni view oluşturulduğunda MyGridView kullanılsın
            collection.Add(new MyGridInfoRegistrator());
        }

        private class MyGridInfoRegistrator : GridInfoRegistrator
        {
            public override string ViewName => "MyGridView";
            public override BaseView CreateView(GridControl grid) => new MyGridView(grid);
        }
    }

    /// <summary>
    /// MyGridControl'ün özelleştirilmiş view sınıfı.
    /// Tarih kolonlarına otomatik AdvancingCaret mask uygular.
    /// StatusBarKisayol desteği ekler.
    /// </summary>
    public class MyGridView : GridView, IStatusBarKisayol
    {
        public string StatusBarAciklama { get; set; }
        public string StatusBarKisayol { get; set; }
        public string StatusBarKisayolAciklama { get; set; }

        public MyGridView() { }
        public MyGridView(GridControl ownerGrid) : base(ownerGrid) { }

        protected override void OnColumnChangedCore(GridColumn column)
        {
            base.OnColumnChangedCore(column);

            // Tarih editörü atanmış kolonlara otomatik ayar yap
            if (column.ColumnEdit == null) return;
            if (column.ColumnEdit.GetType() != typeof(RepositoryItemDateEdit)) return;

            // Tarih değerleri grid hücrelerinde ortalı gösterilir
            column.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;

            // Rakam girerken otomatik gün → ay → yıl geçişi
            ((RepositoryItemDateEdit)column.ColumnEdit).Mask.MaskType =
                MaskType.DateTimeAdvancingCaret;
        }

        protected override GridColumnCollection CreateColumnCollection()
        {
            return new MyGridColumnCollection(this);
        }

        /// <summary>
        /// Grid'e yeni kolon eklendiğinde MyGridColumn türünde oluşturulur.
        /// Tüm kolonlar varsayılan olarak düzenlenemez (salt okunur grid).
        /// </summary>
        private class MyGridColumnCollection : GridColumnCollection
        {
            public MyGridColumnCollection(ColumnView view) : base(view) { }

            protected override GridColumn CreateColumn()
            {
                var column = new MyGridColumn();

                // Liste formlarında grid kolonları düzenlenemez
                // (düzenleme EditForm üzerinden yapılır)
                column.OptionsColumn.AllowEdit = false;

                return column;
            }
        }
    }

    /// <summary>
    /// StatusBarKisayol desteği eklenmiş grid kolonu.
    /// Kolona odaklanınca status bar'da açıklama gösterilebilir.
    /// </summary>
    public class MyGridColumn : GridColumn, IStatusBarKisayol
    {
        public string StatusBarAciklama { get; set; }
        public string StatusBarKisayol { get; set; }
        public string StatusBarKisayolAciklama { get; set; }
    }
}