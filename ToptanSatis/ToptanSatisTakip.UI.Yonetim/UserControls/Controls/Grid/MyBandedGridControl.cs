// =============================================================================
// DOSYA   : MyBandedGridControl.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / UserControls / Grid
// AMAÇ    : Bantlı (banded) grid kontrolü.
//           MyGridControl'den farklı olarak kolonları gruplar (bantlar) içinde
//           gösterir. Sipariş/fatura kalem gridleri gibi çok kolonlu,
//           kategoriye ayrılmış tablolar için kullanılır.
//           Özellikler:
//             - Band panel: DarkBlue, ortalı, 40px yükseklik
//               (bant başlıkları — "Ürün Bilgileri", "Fiyat Bilgileri" gibi)
//             - Kolon başlıkları: Maroon
//             - Diğer tüm ayarlar MyGridControl ile aynı
// =============================================================================

using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.BandedGrid;
using System.ComponentModel;
using System.Drawing;
using ToptanSatisTakip.UI.Yonetim.Interfaces;

namespace ToptanSatisTakip.UI.Yonetim.UserControls.Grid
{
    /// <summary>
    /// Sipariş kalemleri, fatura kalemleri gibi çok kolonlu alt tablolar için bantlı grid.
    /// Bantlar kolonları kategorize eder: "Ürün", "Miktar", "Fiyat", "Toplam" gibi.
    /// </summary>
    [ToolboxItem(true)]
    public class MyBandedGridControl : GridControl
    {
        protected override BaseView CreateDefaultView()
        {
            var view = (MyBandedGridView)CreateView("MyBandedGridView");

            // ── Band (Üst Başlık Grubu) Renk Ayarları ────────────────────────

            // Bant başlıkları DarkBlue — kolon başlıklarından görsel ayrım sağlar
            view.Appearance.BandPanel.ForeColor = Color.DarkBlue;
            view.Appearance.BandPanel.Font = new Font("Tahoma", 8.25f, FontStyle.Bold);
            view.Appearance.BandPanel.TextOptions.HAlignment = HorzAlignment.Center;

            // Bant satırı yüksekliği — başlık metninin okunabilmesi için
            view.BandPanelRowHeight = 40;

            // ── Kolon Ayarları (MyGridControl ile aynı) ──────────────────────
            view.Appearance.HeaderPanel.ForeColor = Color.Maroon;
            view.Appearance.HeaderPanel.TextOptions.HAlignment = HorzAlignment.Center;
            view.Appearance.FooterPanel.ForeColor = Color.Maroon;
            view.Appearance.FooterPanel.Font = new Font("Tahoma", 8.25f, FontStyle.Bold);
            view.Appearance.ViewCaption.ForeColor = Color.Maroon;

            view.OptionsMenu.EnableColumnMenu = false;
            view.OptionsMenu.EnableFooterMenu = false;
            view.OptionsMenu.EnableGroupPanelMenu = false;

            view.OptionsNavigation.EnterMoveNextColumn = true;

            view.OptionsPrint.AutoWidth = false;
            view.OptionsPrint.PrintFooter = false;
            view.OptionsPrint.PrintGroupFooter = false;

            view.OptionsView.ShowAutoFilterRow = true;
            view.OptionsView.ShowViewCaption = true;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ColumnAutoWidth = false;
            view.OptionsView.RowAutoHeight = true;
            view.OptionsView.HeaderFilterButtonShowMode = FilterButtonShowMode.Button;

            // ── Varsayılan Kolonlar ───────────────────────────────────────────
            view.Columns.AddRange(new[]
            {
                new BandedGridColumn
                {
                    Caption   = "Id",
                    FieldName = "Id",
                    OptionsColumn = { AllowEdit = false, ShowInCustomizationForm = false }
                },
                new BandedGridColumn
                {
                    Caption   = "Kod",
                    FieldName = "Kod",
                    Visible   = true,
                    OptionsColumn = { AllowEdit = false },
                    AppearanceCell = {
                        TextOptions = { HAlignment = HorzAlignment.Center },
                        Options = { UseTextOptions = true }
                    }
                }
            });

            return view;
        }

        protected override void RegisterAvailableViewsCore(InfoCollection collection)
        {
            base.RegisterAvailableViewsCore(collection);
            collection.Add(new MyBandedGridInfoRegistrator());
        }

        private class MyBandedGridInfoRegistrator : BandedGridInfoRegistrator
        {
            public override string ViewName => "MyBandedGridView";
            public override BaseView CreateView(GridControl grid) => new MyBandedGridView(grid);
        }
    }

    /// <summary>
    /// MyBandedGridControl'ün özelleştirilmiş banded view sınıfı.
    /// </summary>
    public class MyBandedGridView : BandedGridView, IStatusBarKisayol
    {
        public string StatusBarAciklama { get; set; }
        public string StatusBarKisayol { get; set; }
        public string StatusBarKisayolAciklama { get; set; }

        public MyBandedGridView() { }
        public MyBandedGridView(GridControl ownerGrid) : base(ownerGrid) { }

        protected override void OnColumnChangedCore(GridColumn column)
        {
            base.OnColumnChangedCore(column);
            if (column.ColumnEdit?.GetType() != typeof(RepositoryItemDateEdit)) return;
            column.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
            ((RepositoryItemDateEdit)column.ColumnEdit).Mask.MaskType =
                MaskType.DateTimeAdvancingCaret;
        }

        protected override GridColumnCollection CreateColumnCollection()
        {
            return new MyGridColumnCollection(this);
        }

        private class MyGridColumnCollection : BandedGridColumnCollection
        {
            public MyGridColumnCollection(ColumnView view) : base(view) { }
            protected override GridColumn CreateColumn()
            {
                var column = new MyBandedGridColumn();
                column.OptionsColumn.AllowEdit = false;
                return column;
            }
        }
    }

    /// <summary>StatusBarKisayol destekli bantlı grid kolonu.</summary>
    public class MyBandedGridColumn : BandedGridColumn, IStatusBarKisayol
    {
        public string StatusBarAciklama { get; set; }
        public string StatusBarKisayol { get; set; }
        public string StatusBarKisayolAciklama { get; set; }
    }
}