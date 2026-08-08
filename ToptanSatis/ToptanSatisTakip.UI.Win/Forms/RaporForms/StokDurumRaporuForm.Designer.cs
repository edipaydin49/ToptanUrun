namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    partial class StokDurumRaporuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StokDurumRaporuForm));
            this.longNavigator = new ToptanSatisTakip.UI.Win.UserControls.Controls.Navigators.LongNavigator();
            this.grid = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridControl();
            this.tablo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridView();
            this.colStokKodu = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colStokAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colUrunGrubuAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMarkaAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBirimAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMevcutMiktar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAlisFiyati = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSatisFiyati = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colStokDegeri = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSubeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.sagMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGonder
            // 
            this.btnGonder.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGonder.ImageOptions.Image")));
            this.btnGonder.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnGonder.ImageOptions.LargeImage")));
            // 
            // btnYeniMakbuz
            // 
            this.btnYeniMakbuz.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnYeniMakbuz.ImageOptions.Image")));
            this.btnYeniMakbuz.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnYeniMakbuz.ImageOptions.LargeImage")));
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
            this.ribbonControl.Size = new System.Drawing.Size(1210, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            // 
            // longNavigator
            // 
            this.longNavigator.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.longNavigator.Location = new System.Drawing.Point(0, 417);
            this.longNavigator.Name = "longNavigator";
            this.longNavigator.Size = new System.Drawing.Size(1210, 24);
            this.longNavigator.TabIndex = 2;
            // 
            // grid
            // 
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 135);
            this.grid.MainView = this.tablo;
            this.grid.MenuManager = this.ribbonControl;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1210, 282);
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
            this.colStokKodu,
            this.colStokAdi,
            this.colUrunGrubuAdi,
            this.colMarkaAdi,
            this.colBirimAdi,
            this.colMevcutMiktar,
            this.colAlisFiyati,
            this.colSatisFiyati,
            this.colStokDegeri,
            this.colSubeAdi});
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
            this.tablo.ViewCaption = "Stok Durum Raporu";
            // 
            // colStokKodu
            // 
            this.colStokKodu.Caption = "Stok Kodu";
            this.colStokKodu.FieldName = "StokKodu";
            this.colStokKodu.Name = "colStokKodu";
            this.colStokKodu.OptionsColumn.AllowEdit = false;
            this.colStokKodu.StatusBarAciklama = null;
            this.colStokKodu.StatusBarKisayol = null;
            this.colStokKodu.StatusBarKisayolAciklama = null;
            this.colStokKodu.Visible = true;
            this.colStokKodu.VisibleIndex = 0;
            this.colStokKodu.Width = 100;
            // 
            // colStokAdi
            // 
            this.colStokAdi.Caption = "Stok Adı";
            this.colStokAdi.FieldName = "StokAdi";
            this.colStokAdi.Name = "colStokAdi";
            this.colStokAdi.OptionsColumn.AllowEdit = false;
            this.colStokAdi.StatusBarAciklama = null;
            this.colStokAdi.StatusBarKisayol = null;
            this.colStokAdi.StatusBarKisayolAciklama = null;
            this.colStokAdi.Visible = true;
            this.colStokAdi.VisibleIndex = 1;
            this.colStokAdi.Width = 200;
            // 
            // colUrunGrubuAdi
            // 
            this.colUrunGrubuAdi.Caption = "Ürün Grubu";
            this.colUrunGrubuAdi.FieldName = "UrunGrubuAdi";
            this.colUrunGrubuAdi.Name = "colUrunGrubuAdi";
            this.colUrunGrubuAdi.OptionsColumn.AllowEdit = false;
            this.colUrunGrubuAdi.StatusBarAciklama = null;
            this.colUrunGrubuAdi.StatusBarKisayol = null;
            this.colUrunGrubuAdi.StatusBarKisayolAciklama = null;
            this.colUrunGrubuAdi.Visible = true;
            this.colUrunGrubuAdi.VisibleIndex = 2;
            this.colUrunGrubuAdi.Width = 140;
            // 
            // colMarkaAdi
            // 
            this.colMarkaAdi.Caption = "Marka";
            this.colMarkaAdi.FieldName = "MarkaAdi";
            this.colMarkaAdi.Name = "colMarkaAdi";
            this.colMarkaAdi.OptionsColumn.AllowEdit = false;
            this.colMarkaAdi.StatusBarAciklama = null;
            this.colMarkaAdi.StatusBarKisayol = null;
            this.colMarkaAdi.StatusBarKisayolAciklama = null;
            this.colMarkaAdi.Visible = true;
            this.colMarkaAdi.VisibleIndex = 3;
            this.colMarkaAdi.Width = 110;
            // 
            // colBirimAdi
            // 
            this.colBirimAdi.Caption = "Birim";
            this.colBirimAdi.FieldName = "BirimAdi";
            this.colBirimAdi.Name = "colBirimAdi";
            this.colBirimAdi.OptionsColumn.AllowEdit = false;
            this.colBirimAdi.StatusBarAciklama = null;
            this.colBirimAdi.StatusBarKisayol = null;
            this.colBirimAdi.StatusBarKisayolAciklama = null;
            this.colBirimAdi.Visible = true;
            this.colBirimAdi.VisibleIndex = 4;
            this.colBirimAdi.Width = 80;
            // 
            // colMevcutMiktar
            // 
            this.colMevcutMiktar.AppearanceCell.Options.UseTextOptions = true;
            this.colMevcutMiktar.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colMevcutMiktar.Caption = "Mevcut Miktar";
            this.colMevcutMiktar.DisplayFormat.FormatString = "n2";
            this.colMevcutMiktar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colMevcutMiktar.FieldName = "MevcutMiktar";
            this.colMevcutMiktar.Name = "colMevcutMiktar";
            this.colMevcutMiktar.OptionsColumn.AllowEdit = false;
            this.colMevcutMiktar.StatusBarAciklama = null;
            this.colMevcutMiktar.StatusBarKisayol = null;
            this.colMevcutMiktar.StatusBarKisayolAciklama = null;
            this.colMevcutMiktar.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "MevcutMiktar", "{0:n2}")});
            this.colMevcutMiktar.Visible = true;
            this.colMevcutMiktar.VisibleIndex = 5;
            this.colMevcutMiktar.Width = 110;
            // 
            // colAlisFiyati
            // 
            this.colAlisFiyati.AppearanceCell.Options.UseTextOptions = true;
            this.colAlisFiyati.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colAlisFiyati.Caption = "Alış Fiyatı";
            this.colAlisFiyati.DisplayFormat.FormatString = "c2";
            this.colAlisFiyati.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colAlisFiyati.FieldName = "AlisFiyati";
            this.colAlisFiyati.Name = "colAlisFiyati";
            this.colAlisFiyati.OptionsColumn.AllowEdit = false;
            this.colAlisFiyati.StatusBarAciklama = null;
            this.colAlisFiyati.StatusBarKisayol = null;
            this.colAlisFiyati.StatusBarKisayolAciklama = null;
            this.colAlisFiyati.Visible = true;
            this.colAlisFiyati.VisibleIndex = 6;
            this.colAlisFiyati.Width = 100;
            // 
            // colSatisFiyati
            // 
            this.colSatisFiyati.AppearanceCell.Options.UseTextOptions = true;
            this.colSatisFiyati.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colSatisFiyati.Caption = "Satış Fiyatı";
            this.colSatisFiyati.DisplayFormat.FormatString = "c2";
            this.colSatisFiyati.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSatisFiyati.FieldName = "SatisFiyati";
            this.colSatisFiyati.Name = "colSatisFiyati";
            this.colSatisFiyati.OptionsColumn.AllowEdit = false;
            this.colSatisFiyati.StatusBarAciklama = null;
            this.colSatisFiyati.StatusBarKisayol = null;
            this.colSatisFiyati.StatusBarKisayolAciklama = null;
            this.colSatisFiyati.Visible = true;
            this.colSatisFiyati.VisibleIndex = 7;
            this.colSatisFiyati.Width = 100;
            // 
            // colStokDegeri
            // 
            this.colStokDegeri.AppearanceCell.Options.UseTextOptions = true;
            this.colStokDegeri.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colStokDegeri.Caption = "Stok Değeri";
            this.colStokDegeri.DisplayFormat.FormatString = "c2";
            this.colStokDegeri.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colStokDegeri.FieldName = "StokDegeri";
            this.colStokDegeri.Name = "colStokDegeri";
            this.colStokDegeri.OptionsColumn.AllowEdit = false;
            this.colStokDegeri.StatusBarAciklama = null;
            this.colStokDegeri.StatusBarKisayol = null;
            this.colStokDegeri.StatusBarKisayolAciklama = null;
            this.colStokDegeri.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "StokDegeri", "{0:c2}")});
            this.colStokDegeri.Visible = true;
            this.colStokDegeri.VisibleIndex = 8;
            this.colStokDegeri.Width = 120;
            // 
            // colSubeAdi
            // 
            this.colSubeAdi.Caption = "Şube";
            this.colSubeAdi.FieldName = "SubeAdi";
            this.colSubeAdi.Name = "colSubeAdi";
            this.colSubeAdi.OptionsColumn.AllowEdit = false;
            this.colSubeAdi.StatusBarAciklama = null;
            this.colSubeAdi.StatusBarKisayol = null;
            this.colSubeAdi.StatusBarKisayolAciklama = null;
            this.colSubeAdi.Visible = true;
            this.colSubeAdi.VisibleIndex = 9;
            this.colSubeAdi.Width = 110;
            // 
            // StokDurumRaporuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1210, 465);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "StokDurumRaporuForm";
            this.Text = "Stok Durum Raporu";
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
        private UserControls.Grid.MyGridColumn colStokKodu;
        private UserControls.Grid.MyGridColumn colStokAdi;
        private UserControls.Grid.MyGridColumn colUrunGrubuAdi;
        private UserControls.Grid.MyGridColumn colMarkaAdi;
        private UserControls.Grid.MyGridColumn colBirimAdi;
        private UserControls.Grid.MyGridColumn colMevcutMiktar;
        private UserControls.Grid.MyGridColumn colAlisFiyati;
        private UserControls.Grid.MyGridColumn colSatisFiyati;
        private UserControls.Grid.MyGridColumn colStokDegeri;
        private UserControls.Grid.MyGridColumn colSubeAdi;
    }
}
