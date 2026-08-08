namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    partial class KarZararRaporuForm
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
            this.colCariAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colCiro = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMaliyet = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKarOrani = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.btnTarihAraligi = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroupKarZararRaporu = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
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
            this.ribbonControl.Items.Add(this.btnTarihAraligi);
            this.ribbonControl.Size = new System.Drawing.Size(1050, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            //
            // btnTarihAraligi
            //
            this.btnTarihAraligi.Caption = "Tarih Aralığı";
            this.btnTarihAraligi.Id = 100;
            this.btnTarihAraligi.Name = "btnTarihAraligi";
            //
            // ribbonPageGroupKarZararRaporu
            //
            this.ribbonPageGroupKarZararRaporu.ItemLinks.Add(this.btnTarihAraligi);
            this.ribbonPageGroupKarZararRaporu.Name = "ribbonPageGroupKarZararRaporu";
            this.ribbonPageGroupKarZararRaporu.Text = "Rapor Parametreleri";
            this.ribbonPage1.Groups.Add(this.ribbonPageGroupKarZararRaporu);
            //
            // longNavigator
            //
            this.longNavigator.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.longNavigator.Location = new System.Drawing.Point(0, 417);
            this.longNavigator.Name = "longNavigator";
            this.longNavigator.Size = new System.Drawing.Size(1050, 24);
            this.longNavigator.TabIndex = 2;
            //
            // grid
            //
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 135);
            this.grid.MainView = this.tablo;
            this.grid.MenuManager = this.ribbonControl;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1050, 282);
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
            this.colCariAdi,
            this.colCiro,
            this.colMaliyet,
            this.colKar,
            this.colKarOrani});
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
            this.tablo.ViewCaption = "Kâr / Zarar Raporu";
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
            this.colCariAdi.VisibleIndex = 0;
            this.colCariAdi.Width = 220;
            //
            // colCiro
            //
            this.colCiro.AppearanceCell.Options.UseTextOptions = true;
            this.colCiro.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCiro.Caption = "Ciro";
            this.colCiro.DisplayFormat.FormatString = "c2";
            this.colCiro.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCiro.FieldName = "Ciro";
            this.colCiro.Name = "colCiro";
            this.colCiro.OptionsColumn.AllowEdit = false;
            this.colCiro.StatusBarAciklama = null;
            this.colCiro.StatusBarKisayol = null;
            this.colCiro.StatusBarKisayolAciklama = null;
            this.colCiro.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Ciro", "{0:c2}")});
            this.colCiro.Visible = true;
            this.colCiro.VisibleIndex = 1;
            this.colCiro.Width = 150;
            //
            // colMaliyet
            //
            this.colMaliyet.AppearanceCell.Options.UseTextOptions = true;
            this.colMaliyet.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colMaliyet.Caption = "Maliyet (Tahmini)";
            this.colMaliyet.DisplayFormat.FormatString = "c2";
            this.colMaliyet.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colMaliyet.FieldName = "Maliyet";
            this.colMaliyet.Name = "colMaliyet";
            this.colMaliyet.OptionsColumn.AllowEdit = false;
            this.colMaliyet.StatusBarAciklama = null;
            this.colMaliyet.StatusBarKisayol = null;
            this.colMaliyet.StatusBarKisayolAciklama = null;
            this.colMaliyet.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Maliyet", "{0:c2}")});
            this.colMaliyet.Visible = true;
            this.colMaliyet.VisibleIndex = 2;
            this.colMaliyet.Width = 150;
            //
            // colKar
            //
            this.colKar.AppearanceCell.Options.UseTextOptions = true;
            this.colKar.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colKar.Caption = "Kâr";
            this.colKar.DisplayFormat.FormatString = "c2";
            this.colKar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colKar.FieldName = "Kar";
            this.colKar.Name = "colKar";
            this.colKar.OptionsColumn.AllowEdit = false;
            this.colKar.StatusBarAciklama = null;
            this.colKar.StatusBarKisayol = null;
            this.colKar.StatusBarKisayolAciklama = null;
            this.colKar.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Kar", "{0:c2}")});
            this.colKar.Visible = true;
            this.colKar.VisibleIndex = 3;
            this.colKar.Width = 150;
            //
            // colKarOrani
            //
            this.colKarOrani.AppearanceCell.Options.UseTextOptions = true;
            this.colKarOrani.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colKarOrani.Caption = "Kâr Oranı";
            this.colKarOrani.DisplayFormat.FormatString = "p1";
            this.colKarOrani.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colKarOrani.FieldName = "KarOrani";
            this.colKarOrani.Name = "colKarOrani";
            this.colKarOrani.OptionsColumn.AllowEdit = false;
            this.colKarOrani.StatusBarAciklama = null;
            this.colKarOrani.StatusBarKisayol = null;
            this.colKarOrani.StatusBarKisayolAciklama = null;
            this.colKarOrani.Visible = true;
            this.colKarOrani.VisibleIndex = 4;
            this.colKarOrani.Width = 110;
            //
            // KarZararRaporuForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "KarZararRaporuForm";
            this.Text = "Kâr / Zarar Raporu";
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
        private UserControls.Grid.MyGridColumn colCariAdi;
        private UserControls.Grid.MyGridColumn colCiro;
        private UserControls.Grid.MyGridColumn colMaliyet;
        private UserControls.Grid.MyGridColumn colKar;
        private UserControls.Grid.MyGridColumn colKarOrani;
        private DevExpress.XtraBars.BarButtonItem btnTarihAraligi;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupKarZararRaporu;
    }
}
