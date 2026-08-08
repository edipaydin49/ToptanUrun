namespace ToptanSatisTakip.UI.Win.Forms.StokHareketForms
{
    partial class StokHareketleriListForm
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
            this.colId = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colHareketTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colStokKodu = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colStokAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colHareketTuruAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMiktar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBirimAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBirimMaliyet = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSubeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colDepoAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKaynakBelgeNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKullaniciAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAciklama = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.btnYeniHareket = new DevExpress.XtraBars.BarButtonItem();
            this.btnDepoTransferi = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroupStokHareketleri = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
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
            this.ribbonControl.Items.Add(this.btnYeniHareket);
            this.ribbonControl.Items.Add(this.btnDepoTransferi);
            this.ribbonControl.Size = new System.Drawing.Size(1100, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            //
            // btnYeniHareket
            //
            this.btnYeniHareket.Caption = "Yeni Hareket";
            this.btnYeniHareket.Id = 100;
            this.btnYeniHareket.Name = "btnYeniHareket";
            //
            // btnDepoTransferi
            //
            this.btnDepoTransferi.Caption = "Depo Transferi";
            this.btnDepoTransferi.Id = 101;
            this.btnDepoTransferi.Name = "btnDepoTransferi";
            //
            // ribbonPageGroupStokHareketleri
            //
            this.ribbonPageGroupStokHareketleri.ItemLinks.Add(this.btnYeniHareket);
            this.ribbonPageGroupStokHareketleri.ItemLinks.Add(this.btnDepoTransferi);
            this.ribbonPageGroupStokHareketleri.Name = "ribbonPageGroupStokHareketleri";
            this.ribbonPageGroupStokHareketleri.Text = "Stok Hareketi";
            this.ribbonPage1.Groups.Add(this.ribbonPageGroupStokHareketleri);
            //
            // longNavigator
            //
            this.longNavigator.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.longNavigator.Location = new System.Drawing.Point(0, 417);
            this.longNavigator.Name = "longNavigator";
            this.longNavigator.Size = new System.Drawing.Size(1100, 24);
            this.longNavigator.TabIndex = 2;
            //
            // grid
            //
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 135);
            this.grid.MainView = this.tablo;
            this.grid.MenuManager = this.ribbonControl;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1100, 282);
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
            this.colId,
            this.colHareketTarihi,
            this.colStokKodu,
            this.colStokAdi,
            this.colHareketTuruAdi,
            this.colMiktar,
            this.colBirimAdi,
            this.colBirimMaliyet,
            this.colSubeAdi,
            this.colDepoAdi,
            this.colKaynakBelgeNo,
            this.colKullaniciAdi,
            this.colAciklama});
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
            this.tablo.OptionsView.ShowGroupPanel = false;
            this.tablo.OptionsView.ShowViewCaption = true;
            this.tablo.StatusBarAciklama = null;
            this.tablo.StatusBarKisayol = null;
            this.tablo.StatusBarKisayolAciklama = null;
            this.tablo.ViewCaption = "Stok Hareketleri";
            //
            // colId
            //
            this.colId.Caption = "Id";
            this.colId.FieldName = "Id";
            this.colId.Name = "colId";
            this.colId.OptionsColumn.AllowEdit = false;
            this.colId.OptionsColumn.ShowInCustomizationForm = false;
            this.colId.StatusBarAciklama = null;
            this.colId.StatusBarKisayol = null;
            this.colId.StatusBarKisayolAciklama = null;
            //
            // colHareketTarihi
            //
            this.colHareketTarihi.Caption = "Tarih";
            this.colHareketTarihi.DisplayFormat.FormatString = "d";
            this.colHareketTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colHareketTarihi.FieldName = "HareketTarihi";
            this.colHareketTarihi.Name = "colHareketTarihi";
            this.colHareketTarihi.OptionsColumn.AllowEdit = false;
            this.colHareketTarihi.StatusBarAciklama = null;
            this.colHareketTarihi.StatusBarKisayol = null;
            this.colHareketTarihi.StatusBarKisayolAciklama = null;
            this.colHareketTarihi.Visible = true;
            this.colHareketTarihi.VisibleIndex = 0;
            this.colHareketTarihi.Width = 90;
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
            this.colStokKodu.VisibleIndex = 1;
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
            this.colStokAdi.VisibleIndex = 2;
            this.colStokAdi.Width = 180;
            //
            // colHareketTuruAdi
            //
            this.colHareketTuruAdi.Caption = "Hareket Türü";
            this.colHareketTuruAdi.FieldName = "HareketTuruAdi";
            this.colHareketTuruAdi.Name = "colHareketTuruAdi";
            this.colHareketTuruAdi.OptionsColumn.AllowEdit = false;
            this.colHareketTuruAdi.StatusBarAciklama = null;
            this.colHareketTuruAdi.StatusBarKisayol = null;
            this.colHareketTuruAdi.StatusBarKisayolAciklama = null;
            this.colHareketTuruAdi.Visible = true;
            this.colHareketTuruAdi.VisibleIndex = 3;
            this.colHareketTuruAdi.Width = 140;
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
            this.colMiktar.VisibleIndex = 4;
            this.colMiktar.Width = 90;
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
            this.colBirimAdi.VisibleIndex = 5;
            this.colBirimAdi.Width = 100;
            //
            // colBirimMaliyet
            //
            this.colBirimMaliyet.Caption = "Birim Maliyet";
            this.colBirimMaliyet.DisplayFormat.FormatString = "c2";
            this.colBirimMaliyet.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colBirimMaliyet.FieldName = "BirimMaliyet";
            this.colBirimMaliyet.Name = "colBirimMaliyet";
            this.colBirimMaliyet.OptionsColumn.AllowEdit = false;
            this.colBirimMaliyet.StatusBarAciklama = null;
            this.colBirimMaliyet.StatusBarKisayol = null;
            this.colBirimMaliyet.StatusBarKisayolAciklama = null;
            this.colBirimMaliyet.Visible = true;
            this.colBirimMaliyet.VisibleIndex = 6;
            this.colBirimMaliyet.Width = 100;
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
            this.colSubeAdi.VisibleIndex = 7;
            this.colSubeAdi.Width = 110;
            //
            // colDepoAdi
            //
            this.colDepoAdi.Caption = "Depo";
            this.colDepoAdi.FieldName = "DepoAdi";
            this.colDepoAdi.Name = "colDepoAdi";
            this.colDepoAdi.OptionsColumn.AllowEdit = false;
            this.colDepoAdi.StatusBarAciklama = null;
            this.colDepoAdi.StatusBarKisayol = null;
            this.colDepoAdi.StatusBarKisayolAciklama = null;
            this.colDepoAdi.Visible = true;
            this.colDepoAdi.VisibleIndex = 8;
            this.colDepoAdi.Width = 110;
            //
            // colKaynakBelgeNo
            //
            this.colKaynakBelgeNo.Caption = "Kaynak Belge No";
            this.colKaynakBelgeNo.FieldName = "KaynakBelgeNo";
            this.colKaynakBelgeNo.Name = "colKaynakBelgeNo";
            this.colKaynakBelgeNo.OptionsColumn.AllowEdit = false;
            this.colKaynakBelgeNo.StatusBarAciklama = null;
            this.colKaynakBelgeNo.StatusBarKisayol = null;
            this.colKaynakBelgeNo.StatusBarKisayolAciklama = null;
            this.colKaynakBelgeNo.Visible = true;
            this.colKaynakBelgeNo.VisibleIndex = 9;
            this.colKaynakBelgeNo.Width = 120;
            //
            // colKullaniciAdi
            //
            this.colKullaniciAdi.Caption = "Kullanıcı";
            this.colKullaniciAdi.FieldName = "KullaniciAdi";
            this.colKullaniciAdi.Name = "colKullaniciAdi";
            this.colKullaniciAdi.OptionsColumn.AllowEdit = false;
            this.colKullaniciAdi.StatusBarAciklama = null;
            this.colKullaniciAdi.StatusBarKisayol = null;
            this.colKullaniciAdi.StatusBarKisayolAciklama = null;
            this.colKullaniciAdi.Visible = true;
            this.colKullaniciAdi.VisibleIndex = 10;
            this.colKullaniciAdi.Width = 130;
            //
            // colAciklama
            //
            this.colAciklama.Caption = "Açıklama";
            this.colAciklama.FieldName = "Aciklama";
            this.colAciklama.Name = "colAciklama";
            this.colAciklama.OptionsColumn.AllowEdit = false;
            this.colAciklama.StatusBarAciklama = null;
            this.colAciklama.StatusBarKisayol = null;
            this.colAciklama.StatusBarKisayolAciklama = null;
            this.colAciklama.Visible = true;
            this.colAciklama.VisibleIndex = 11;
            this.colAciklama.Width = 200;
            //
            // StokHareketleriListForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "StokHareketleriListForm";
            this.Text = "Stok Hareketleri Listesi";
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
        private UserControls.Grid.MyGridColumn colId;
        private UserControls.Grid.MyGridColumn colHareketTarihi;
        private UserControls.Grid.MyGridColumn colStokKodu;
        private UserControls.Grid.MyGridColumn colStokAdi;
        private UserControls.Grid.MyGridColumn colHareketTuruAdi;
        private UserControls.Grid.MyGridColumn colMiktar;
        private UserControls.Grid.MyGridColumn colBirimAdi;
        private UserControls.Grid.MyGridColumn colBirimMaliyet;
        private UserControls.Grid.MyGridColumn colSubeAdi;
        private UserControls.Grid.MyGridColumn colDepoAdi;
        private UserControls.Grid.MyGridColumn colKaynakBelgeNo;
        private UserControls.Grid.MyGridColumn colKullaniciAdi;
        private UserControls.Grid.MyGridColumn colAciklama;
        private DevExpress.XtraBars.BarButtonItem btnYeniHareket;
        private DevExpress.XtraBars.BarButtonItem btnDepoTransferi;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupStokHareketleri;
    }
}
