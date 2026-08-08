namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    partial class YaslandirmaRaporuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.longNavigator = new ToptanSatisTakip.UI.Win.UserControls.Controls.Navigators.LongNavigator();
            this.grid = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridControl();
            this.tablo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridView();
            this.colCariKodu = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colCariAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colPlasiyerAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBolgeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colToplamBorc = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colVadesi0_30 = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colVadesi31_60 = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colVadesi61_90 = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colVadesi90Ustu = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTahsil = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKalan = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.sagMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.SuspendLayout();
            //
            // ribbonControl
            //
            this.ribbonControl.ExpandCollapseItem.Id = 0;
            //
            //
            //
            this.ribbonControl.SearchEditItem.AccessibleName = "Search Item";
            this.ribbonControl.SearchEditItem.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Left;
            this.ribbonControl.SearchEditItem.EditWidth = 150;
            this.ribbonControl.SearchEditItem.Id = -5000;
            this.ribbonControl.SearchEditItem.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            this.ribbonControl.Size = new System.Drawing.Size(1200, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            //
            // longNavigator
            //
            this.longNavigator.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.longNavigator.Location = new System.Drawing.Point(0, 417);
            this.longNavigator.Name = "longNavigator";
            this.longNavigator.Size = new System.Drawing.Size(1200, 24);
            this.longNavigator.TabIndex = 2;
            //
            // grid
            //
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 135);
            this.grid.MainView = this.tablo;
            this.grid.MenuManager = this.ribbonControl;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1200, 282);
            this.grid.TabIndex = 3;
            this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.tablo});
            //
            // tablo
            //
            this.tablo.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.tablo.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Maroon;
            this.tablo.Appearance.FooterPanel.Options.UseFont = true;
            this.tablo.Appearance.FooterPanel.Options.UseForeColor = true;
            this.tablo.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Maroon;
            this.tablo.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.tablo.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.tablo.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.tablo.Appearance.ViewCaption.ForeColor = System.Drawing.Color.Maroon;
            this.tablo.Appearance.ViewCaption.Options.UseForeColor = true;
            this.tablo.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCariKodu,
            this.colCariAdi,
            this.colPlasiyerAdi,
            this.colBolgeAdi,
            this.colToplamBorc,
            this.colVadesi0_30,
            this.colVadesi31_60,
            this.colVadesi61_90,
            this.colVadesi90Ustu,
            this.colTahsil,
            this.colKalan});
            this.tablo.GridControl = this.grid;
            this.tablo.Name = "tablo";
            this.tablo.OptionsMenu.EnableColumnMenu = false;
            this.tablo.OptionsMenu.EnableFooterMenu = false;
            this.tablo.OptionsMenu.EnableGroupPanelMenu = false;
            this.tablo.OptionsNavigation.EnterMoveNextColumn = true;
            this.tablo.OptionsPrint.AutoWidth = false;
            this.tablo.OptionsPrint.PrintFooter = false;
            this.tablo.OptionsPrint.PrintGroupFooter = false;
            this.tablo.OptionsView.ColumnAutoWidth = false;
            this.tablo.OptionsView.HeaderFilterButtonShowMode = DevExpress.XtraEditors.Controls.FilterButtonShowMode.Button;
            this.tablo.OptionsView.RowAutoHeight = true;
            this.tablo.OptionsView.ShowAutoFilterRow = true;
            this.tablo.OptionsView.ShowFooter = true;
            this.tablo.OptionsView.ShowGroupPanel = false;
            this.tablo.OptionsView.ShowViewCaption = true;
            this.tablo.StatusBarAciklama = null;
            this.tablo.StatusBarKisayol = null;
            this.tablo.StatusBarKisayolAciklama = null;
            this.tablo.ViewCaption = "Yaşlandırma Raporu";
            //
            // colCariKodu
            //
            this.colCariKodu.Caption = "Cari Kodu";
            this.colCariKodu.FieldName = "CariKodu";
            this.colCariKodu.Name = "colCariKodu";
            this.colCariKodu.OptionsColumn.AllowEdit = false;
            this.colCariKodu.StatusBarAciklama = null;
            this.colCariKodu.StatusBarKisayol = null;
            this.colCariKodu.StatusBarKisayolAciklama = null;
            this.colCariKodu.Visible = true;
            this.colCariKodu.VisibleIndex = 0;
            this.colCariKodu.Width = 100;
            //
            // colCariAdi
            //
            this.colCariAdi.Caption = "Cari Adı";
            this.colCariAdi.FieldName = "CariAdi";
            this.colCariAdi.Name = "colCariAdi";
            this.colCariAdi.OptionsColumn.AllowEdit = false;
            this.colCariAdi.StatusBarAciklama = null;
            this.colCariAdi.StatusBarKisayol = null;
            this.colCariAdi.StatusBarKisayolAciklama = null;
            this.colCariAdi.Visible = true;
            this.colCariAdi.VisibleIndex = 1;
            this.colCariAdi.Width = 180;
            //
            // colPlasiyerAdi
            //
            this.colPlasiyerAdi.Caption = "Plasiyer";
            this.colPlasiyerAdi.FieldName = "PlasiyerAdi";
            this.colPlasiyerAdi.Name = "colPlasiyerAdi";
            this.colPlasiyerAdi.OptionsColumn.AllowEdit = false;
            this.colPlasiyerAdi.StatusBarAciklama = null;
            this.colPlasiyerAdi.StatusBarKisayol = null;
            this.colPlasiyerAdi.StatusBarKisayolAciklama = null;
            this.colPlasiyerAdi.Visible = true;
            this.colPlasiyerAdi.VisibleIndex = 2;
            this.colPlasiyerAdi.Width = 120;
            //
            // colBolgeAdi
            //
            this.colBolgeAdi.Caption = "Bölge";
            this.colBolgeAdi.FieldName = "BolgeAdi";
            this.colBolgeAdi.Name = "colBolgeAdi";
            this.colBolgeAdi.OptionsColumn.AllowEdit = false;
            this.colBolgeAdi.StatusBarAciklama = null;
            this.colBolgeAdi.StatusBarKisayol = null;
            this.colBolgeAdi.StatusBarKisayolAciklama = null;
            this.colBolgeAdi.Visible = true;
            this.colBolgeAdi.VisibleIndex = 3;
            this.colBolgeAdi.Width = 100;
            //
            // colToplamBorc
            //
            this.colToplamBorc.AppearanceCell.Options.UseTextOptions = true;
            this.colToplamBorc.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colToplamBorc.Caption = "Toplam Borç";
            this.colToplamBorc.DisplayFormat.FormatString = "n2";
            this.colToplamBorc.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colToplamBorc.FieldName = "ToplamBorc";
            this.colToplamBorc.Name = "colToplamBorc";
            this.colToplamBorc.OptionsColumn.AllowEdit = false;
            this.colToplamBorc.StatusBarAciklama = null;
            this.colToplamBorc.StatusBarKisayol = null;
            this.colToplamBorc.StatusBarKisayolAciklama = null;
            this.colToplamBorc.Visible = true;
            this.colToplamBorc.VisibleIndex = 4;
            this.colToplamBorc.Width = 110;
            //
            // colVadesi0_30
            //
            this.colVadesi0_30.AppearanceCell.Options.UseTextOptions = true;
            this.colVadesi0_30.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colVadesi0_30.Caption = "0-30 Gün";
            this.colVadesi0_30.DisplayFormat.FormatString = "n2";
            this.colVadesi0_30.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colVadesi0_30.FieldName = "Vadesi0_30";
            this.colVadesi0_30.Name = "colVadesi0_30";
            this.colVadesi0_30.OptionsColumn.AllowEdit = false;
            this.colVadesi0_30.StatusBarAciklama = null;
            this.colVadesi0_30.StatusBarKisayol = null;
            this.colVadesi0_30.StatusBarKisayolAciklama = null;
            this.colVadesi0_30.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Vadesi0_30", "{0:n2}")});
            this.colVadesi0_30.Visible = true;
            this.colVadesi0_30.VisibleIndex = 5;
            this.colVadesi0_30.Width = 100;
            //
            // colVadesi31_60
            //
            this.colVadesi31_60.AppearanceCell.Options.UseTextOptions = true;
            this.colVadesi31_60.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colVadesi31_60.Caption = "31-60 Gün";
            this.colVadesi31_60.DisplayFormat.FormatString = "n2";
            this.colVadesi31_60.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colVadesi31_60.FieldName = "Vadesi31_60";
            this.colVadesi31_60.Name = "colVadesi31_60";
            this.colVadesi31_60.OptionsColumn.AllowEdit = false;
            this.colVadesi31_60.StatusBarAciklama = null;
            this.colVadesi31_60.StatusBarKisayol = null;
            this.colVadesi31_60.StatusBarKisayolAciklama = null;
            this.colVadesi31_60.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Vadesi31_60", "{0:n2}")});
            this.colVadesi31_60.Visible = true;
            this.colVadesi31_60.VisibleIndex = 6;
            this.colVadesi31_60.Width = 100;
            //
            // colVadesi61_90
            //
            this.colVadesi61_90.AppearanceCell.Options.UseTextOptions = true;
            this.colVadesi61_90.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colVadesi61_90.Caption = "61-90 Gün";
            this.colVadesi61_90.DisplayFormat.FormatString = "n2";
            this.colVadesi61_90.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colVadesi61_90.FieldName = "Vadesi61_90";
            this.colVadesi61_90.Name = "colVadesi61_90";
            this.colVadesi61_90.OptionsColumn.AllowEdit = false;
            this.colVadesi61_90.StatusBarAciklama = null;
            this.colVadesi61_90.StatusBarKisayol = null;
            this.colVadesi61_90.StatusBarKisayolAciklama = null;
            this.colVadesi61_90.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Vadesi61_90", "{0:n2}")});
            this.colVadesi61_90.Visible = true;
            this.colVadesi61_90.VisibleIndex = 7;
            this.colVadesi61_90.Width = 100;
            //
            // colVadesi90Ustu
            //
            this.colVadesi90Ustu.AppearanceCell.Options.UseTextOptions = true;
            this.colVadesi90Ustu.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colVadesi90Ustu.Caption = "90+ Gün";
            this.colVadesi90Ustu.DisplayFormat.FormatString = "n2";
            this.colVadesi90Ustu.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colVadesi90Ustu.FieldName = "Vadesi90Ustu";
            this.colVadesi90Ustu.Name = "colVadesi90Ustu";
            this.colVadesi90Ustu.OptionsColumn.AllowEdit = false;
            this.colVadesi90Ustu.StatusBarAciklama = null;
            this.colVadesi90Ustu.StatusBarKisayol = null;
            this.colVadesi90Ustu.StatusBarKisayolAciklama = null;
            this.colVadesi90Ustu.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Vadesi90Ustu", "{0:n2}")});
            this.colVadesi90Ustu.Visible = true;
            this.colVadesi90Ustu.VisibleIndex = 8;
            this.colVadesi90Ustu.Width = 100;
            //
            // colTahsil
            //
            this.colTahsil.AppearanceCell.Options.UseTextOptions = true;
            this.colTahsil.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTahsil.Caption = "Tahsil Edilen";
            this.colTahsil.DisplayFormat.FormatString = "n2";
            this.colTahsil.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTahsil.FieldName = "Tahsil";
            this.colTahsil.Name = "colTahsil";
            this.colTahsil.OptionsColumn.AllowEdit = false;
            this.colTahsil.StatusBarAciklama = null;
            this.colTahsil.StatusBarKisayol = null;
            this.colTahsil.StatusBarKisayolAciklama = null;
            this.colTahsil.Visible = true;
            this.colTahsil.VisibleIndex = 9;
            this.colTahsil.Width = 100;
            //
            // colKalan
            //
            this.colKalan.AppearanceCell.Options.UseTextOptions = true;
            this.colKalan.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colKalan.Caption = "Kalan";
            this.colKalan.DisplayFormat.FormatString = "n2";
            this.colKalan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colKalan.FieldName = "Kalan";
            this.colKalan.Name = "colKalan";
            this.colKalan.OptionsColumn.AllowEdit = false;
            this.colKalan.StatusBarAciklama = null;
            this.colKalan.StatusBarKisayol = null;
            this.colKalan.StatusBarKisayolAciklama = null;
            this.colKalan.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Kalan", "{0:n2}")});
            this.colKalan.Visible = true;
            this.colKalan.VisibleIndex = 10;
            this.colKalan.Width = 110;
            //
            // YaslandirmaRaporuForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "YaslandirmaRaporuForm";
            this.Text = "Yaşlandırma Raporu";
            this.Controls.SetChildIndex(this.ribbonControl, 0);
            this.Controls.SetChildIndex(this.longNavigator, 0);
            this.Controls.SetChildIndex(this.grid, 0);
            ((System.ComponentModel.ISupportInitialize)(this.sagMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UserControls.Controls.Navigators.LongNavigator longNavigator;
        private UserControls.Grid.MyGridControl grid;
        private UserControls.Grid.MyGridView tablo;
        private UserControls.Grid.MyGridColumn colCariKodu;
        private UserControls.Grid.MyGridColumn colCariAdi;
        private UserControls.Grid.MyGridColumn colPlasiyerAdi;
        private UserControls.Grid.MyGridColumn colBolgeAdi;
        private UserControls.Grid.MyGridColumn colToplamBorc;
        private UserControls.Grid.MyGridColumn colVadesi0_30;
        private UserControls.Grid.MyGridColumn colVadesi31_60;
        private UserControls.Grid.MyGridColumn colVadesi61_90;
        private UserControls.Grid.MyGridColumn colVadesi90Ustu;
        private UserControls.Grid.MyGridColumn colTahsil;
        private UserControls.Grid.MyGridColumn colKalan;
    }
}
