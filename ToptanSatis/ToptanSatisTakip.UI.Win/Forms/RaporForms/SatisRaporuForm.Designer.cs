namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    partial class SatisRaporuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SatisRaporuForm));
            this.longNavigator = new ToptanSatisTakip.UI.Win.UserControls.Controls.Navigators.LongNavigator();
            this.grid = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridControl();
            this.tablo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridView();
            this.colFaturaTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colFaturaNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colFaturaTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colCariAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colStokAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colUrunGrubuAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMiktar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBirimFiyat = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colIndirimTutari = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKdvTutari = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSatirToplami = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSubeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.btnTarihAraligi = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroupSatisRaporu = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ((System.ComponentModel.ISupportInitialize)(this.sagMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroupSatisRaporu});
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
            this.ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.btnTarihAraligi});
            // 
            // 
            // 
            this.ribbonControl.SearchEditItem.AccessibleName = "Search Item";
            this.ribbonControl.SearchEditItem.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Left;
            this.ribbonControl.SearchEditItem.EditWidth = 150;
            this.ribbonControl.SearchEditItem.Id = -5000;
            this.ribbonControl.SearchEditItem.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            this.ribbonControl.Size = new System.Drawing.Size(1362, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            // 
            // longNavigator
            // 
            this.longNavigator.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.longNavigator.Location = new System.Drawing.Point(0, 455);
            this.longNavigator.Name = "longNavigator";
            this.longNavigator.Size = new System.Drawing.Size(1362, 24);
            this.longNavigator.TabIndex = 2;
            // 
            // grid
            // 
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 135);
            this.grid.MainView = this.tablo;
            this.grid.MenuManager = this.ribbonControl;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1362, 320);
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
            this.colFaturaTarihi,
            this.colFaturaNo,
            this.colFaturaTuru,
            this.colCariAdi,
            this.colStokAdi,
            this.colUrunGrubuAdi,
            this.colMiktar,
            this.colBirimFiyat,
            this.colIndirimTutari,
            this.colKdvTutari,
            this.colSatirToplami,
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
            this.tablo.ViewCaption = "Satış Raporu";
            // 
            // colFaturaTarihi
            // 
            this.colFaturaTarihi.Caption = "Tarih";
            this.colFaturaTarihi.DisplayFormat.FormatString = "d";
            this.colFaturaTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colFaturaTarihi.FieldName = "FaturaTarihi";
            this.colFaturaTarihi.Name = "colFaturaTarihi";
            this.colFaturaTarihi.OptionsColumn.AllowEdit = false;
            this.colFaturaTarihi.StatusBarAciklama = null;
            this.colFaturaTarihi.StatusBarKisayol = null;
            this.colFaturaTarihi.StatusBarKisayolAciklama = null;
            this.colFaturaTarihi.Visible = true;
            this.colFaturaTarihi.VisibleIndex = 0;
            this.colFaturaTarihi.Width = 90;
            // 
            // colFaturaNo
            // 
            this.colFaturaNo.Caption = "Fatura No";
            this.colFaturaNo.FieldName = "FaturaNo";
            this.colFaturaNo.Name = "colFaturaNo";
            this.colFaturaNo.OptionsColumn.AllowEdit = false;
            this.colFaturaNo.StatusBarAciklama = null;
            this.colFaturaNo.StatusBarKisayol = null;
            this.colFaturaNo.StatusBarKisayolAciklama = null;
            this.colFaturaNo.Visible = true;
            this.colFaturaNo.VisibleIndex = 1;
            this.colFaturaNo.Width = 110;
            // 
            // colFaturaTuru
            // 
            this.colFaturaTuru.Caption = "Fatura Türü";
            this.colFaturaTuru.FieldName = "FaturaTuru";
            this.colFaturaTuru.Name = "colFaturaTuru";
            this.colFaturaTuru.OptionsColumn.AllowEdit = false;
            this.colFaturaTuru.StatusBarAciklama = null;
            this.colFaturaTuru.StatusBarKisayol = null;
            this.colFaturaTuru.StatusBarKisayolAciklama = null;
            this.colFaturaTuru.Visible = true;
            this.colFaturaTuru.VisibleIndex = 2;
            this.colFaturaTuru.Width = 110;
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
            this.colCariAdi.VisibleIndex = 3;
            this.colCariAdi.Width = 160;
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
            this.colStokAdi.VisibleIndex = 4;
            this.colStokAdi.Width = 160;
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
            this.colUrunGrubuAdi.VisibleIndex = 5;
            this.colUrunGrubuAdi.Width = 130;
            // 
            // colMiktar
            // 
            this.colMiktar.AppearanceCell.Options.UseTextOptions = true;
            this.colMiktar.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colMiktar.Caption = "Miktar";
            this.colMiktar.DisplayFormat.FormatString = "n2";
            this.colMiktar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colMiktar.FieldName = "Miktar";
            this.colMiktar.Name = "colMiktar";
            this.colMiktar.OptionsColumn.AllowEdit = false;
            this.colMiktar.StatusBarAciklama = null;
            this.colMiktar.StatusBarKisayol = null;
            this.colMiktar.StatusBarKisayolAciklama = null;
            this.colMiktar.Visible = true;
            this.colMiktar.VisibleIndex = 6;
            this.colMiktar.Width = 80;
            // 
            // colBirimFiyat
            // 
            this.colBirimFiyat.AppearanceCell.Options.UseTextOptions = true;
            this.colBirimFiyat.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colBirimFiyat.Caption = "Birim Fiyat";
            this.colBirimFiyat.DisplayFormat.FormatString = "c2";
            this.colBirimFiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colBirimFiyat.FieldName = "BirimFiyat";
            this.colBirimFiyat.Name = "colBirimFiyat";
            this.colBirimFiyat.OptionsColumn.AllowEdit = false;
            this.colBirimFiyat.StatusBarAciklama = null;
            this.colBirimFiyat.StatusBarKisayol = null;
            this.colBirimFiyat.StatusBarKisayolAciklama = null;
            this.colBirimFiyat.Visible = true;
            this.colBirimFiyat.VisibleIndex = 7;
            this.colBirimFiyat.Width = 100;
            // 
            // colIndirimTutari
            // 
            this.colIndirimTutari.AppearanceCell.Options.UseTextOptions = true;
            this.colIndirimTutari.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colIndirimTutari.Caption = "İndirim";
            this.colIndirimTutari.DisplayFormat.FormatString = "n2";
            this.colIndirimTutari.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colIndirimTutari.FieldName = "IndirimTutari";
            this.colIndirimTutari.Name = "colIndirimTutari";
            this.colIndirimTutari.OptionsColumn.AllowEdit = false;
            this.colIndirimTutari.StatusBarAciklama = null;
            this.colIndirimTutari.StatusBarKisayol = null;
            this.colIndirimTutari.StatusBarKisayolAciklama = null;
            this.colIndirimTutari.Visible = true;
            this.colIndirimTutari.VisibleIndex = 8;
            this.colIndirimTutari.Width = 90;
            // 
            // colKdvTutari
            // 
            this.colKdvTutari.AppearanceCell.Options.UseTextOptions = true;
            this.colKdvTutari.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colKdvTutari.Caption = "KDV";
            this.colKdvTutari.DisplayFormat.FormatString = "n2";
            this.colKdvTutari.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colKdvTutari.FieldName = "KdvTutari";
            this.colKdvTutari.Name = "colKdvTutari";
            this.colKdvTutari.OptionsColumn.AllowEdit = false;
            this.colKdvTutari.StatusBarAciklama = null;
            this.colKdvTutari.StatusBarKisayol = null;
            this.colKdvTutari.StatusBarKisayolAciklama = null;
            this.colKdvTutari.Visible = true;
            this.colKdvTutari.VisibleIndex = 9;
            this.colKdvTutari.Width = 90;
            // 
            // colSatirToplami
            // 
            this.colSatirToplami.AppearanceCell.Options.UseTextOptions = true;
            this.colSatirToplami.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colSatirToplami.Caption = "Satır Toplamı";
            this.colSatirToplami.DisplayFormat.FormatString = "c2";
            this.colSatirToplami.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSatirToplami.FieldName = "SatirToplami";
            this.colSatirToplami.Name = "colSatirToplami";
            this.colSatirToplami.OptionsColumn.AllowEdit = false;
            this.colSatirToplami.StatusBarAciklama = null;
            this.colSatirToplami.StatusBarKisayol = null;
            this.colSatirToplami.StatusBarKisayolAciklama = null;
            this.colSatirToplami.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SatirToplami", "{0:c2}")});
            this.colSatirToplami.Visible = true;
            this.colSatirToplami.VisibleIndex = 10;
            this.colSatirToplami.Width = 110;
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
            this.colSubeAdi.VisibleIndex = 11;
            this.colSubeAdi.Width = 100;
            // 
            // btnTarihAraligi
            // 
            this.btnTarihAraligi.Caption = "Tarih Aralığı";
            this.btnTarihAraligi.Id = 100;
            this.btnTarihAraligi.Name = "btnTarihAraligi";
            // 
            // ribbonPageGroupSatisRaporu
            // 
            this.ribbonPageGroupSatisRaporu.ItemLinks.Add(this.btnTarihAraligi);
            this.ribbonPageGroupSatisRaporu.Name = "ribbonPageGroupSatisRaporu";
            this.ribbonPageGroupSatisRaporu.Text = "Rapor Parametreleri";
            // 
            // SatisRaporuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 503);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "SatisRaporuForm";
            this.Text = "Satış Raporu";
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
        private UserControls.Grid.MyGridColumn colFaturaTarihi;
        private UserControls.Grid.MyGridColumn colFaturaNo;
        private UserControls.Grid.MyGridColumn colFaturaTuru;
        private UserControls.Grid.MyGridColumn colCariAdi;
        private UserControls.Grid.MyGridColumn colStokAdi;
        private UserControls.Grid.MyGridColumn colUrunGrubuAdi;
        private UserControls.Grid.MyGridColumn colMiktar;
        private UserControls.Grid.MyGridColumn colBirimFiyat;
        private UserControls.Grid.MyGridColumn colIndirimTutari;
        private UserControls.Grid.MyGridColumn colKdvTutari;
        private UserControls.Grid.MyGridColumn colSatirToplami;
        private UserControls.Grid.MyGridColumn colSubeAdi;
        private DevExpress.XtraBars.BarButtonItem btnTarihAraligi;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupSatisRaporu;
    }
}
