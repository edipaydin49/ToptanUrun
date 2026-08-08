namespace ToptanSatisTakip.UI.Win.Forms.StokForms
{
    partial class SiparisOnerisiForm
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
            this.colKod = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colStokAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBirimAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMevcutMiktar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKritikStokMiktari = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSon30GunTuketim = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colOnerilenSiparisMiktari = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAlisFiyati = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.btnSiparisOlustur = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroupSiparisOnerisi = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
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
            this.ribbonControl.Items.Add(this.btnSiparisOlustur);
            this.ribbonControl.Size = new System.Drawing.Size(1250, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            //
            // btnSiparisOlustur
            //
            this.btnSiparisOlustur.Caption = "Seçilenlerden Sipariş Oluştur";
            this.btnSiparisOlustur.Id = 100;
            this.btnSiparisOlustur.Name = "btnSiparisOlustur";
            //
            // ribbonPageGroupSiparisOnerisi
            //
            this.ribbonPageGroupSiparisOnerisi.ItemLinks.Add(this.btnSiparisOlustur);
            this.ribbonPageGroupSiparisOnerisi.Name = "ribbonPageGroupSiparisOnerisi";
            this.ribbonPageGroupSiparisOnerisi.Text = "Sipariş Önerisi";
            this.ribbonPage1.Groups.Add(this.ribbonPageGroupSiparisOnerisi);
            //
            // longNavigator
            //
            this.longNavigator.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.longNavigator.Location = new System.Drawing.Point(0, 417);
            this.longNavigator.Name = "longNavigator";
            this.longNavigator.Size = new System.Drawing.Size(1250, 24);
            this.longNavigator.TabIndex = 2;
            //
            // grid
            //
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 135);
            this.grid.MainView = this.tablo;
            this.grid.MenuManager = this.ribbonControl;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1250, 282);
            this.grid.TabIndex = 3;
            this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.tablo});
            //
            // tablo
            //
            this.tablo.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Maroon;
            this.tablo.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.tablo.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.tablo.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.tablo.Appearance.ViewCaption.ForeColor = System.Drawing.Color.Maroon;
            this.tablo.Appearance.ViewCaption.Options.UseForeColor = true;
            this.tablo.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colKod,
            this.colStokAdi,
            this.colBirimAdi,
            this.colMevcutMiktar,
            this.colKritikStokMiktari,
            this.colSon30GunTuketim,
            this.colOnerilenSiparisMiktari,
            this.colAlisFiyati});
            this.tablo.GridControl = this.grid;
            this.tablo.Name = "tablo";
            this.tablo.OptionsMenu.EnableColumnMenu = false;
            this.tablo.OptionsMenu.EnableFooterMenu = false;
            this.tablo.OptionsMenu.EnableGroupPanelMenu = false;
            this.tablo.OptionsNavigation.EnterMoveNextColumn = true;
            this.tablo.OptionsPrint.AutoWidth = false;
            this.tablo.OptionsView.ColumnAutoWidth = false;
            this.tablo.OptionsView.HeaderFilterButtonShowMode = DevExpress.XtraEditors.Controls.FilterButtonShowMode.Button;
            this.tablo.OptionsView.RowAutoHeight = true;
            this.tablo.OptionsView.ShowAutoFilterRow = true;
            this.tablo.OptionsView.ShowGroupPanel = false;
            this.tablo.OptionsView.ShowViewCaption = true;
            this.tablo.StatusBarAciklama = null;
            this.tablo.StatusBarKisayol = null;
            this.tablo.StatusBarKisayolAciklama = null;
            this.tablo.ViewCaption = "Sipariş Önerisi (Kritik Stok Seviyesi)";
            //
            // colKod
            //
            this.colKod.Caption = "Stok Kodu";
            this.colKod.FieldName = "Kod";
            this.colKod.Name = "colKod";
            this.colKod.OptionsColumn.AllowEdit = false;
            this.colKod.Visible = true;
            this.colKod.VisibleIndex = 0;
            this.colKod.Width = 100;
            //
            // colStokAdi
            //
            this.colStokAdi.Caption = "Stok Adı";
            this.colStokAdi.FieldName = "StokAdi";
            this.colStokAdi.Name = "colStokAdi";
            this.colStokAdi.OptionsColumn.AllowEdit = false;
            this.colStokAdi.Visible = true;
            this.colStokAdi.VisibleIndex = 1;
            this.colStokAdi.Width = 220;
            //
            // colBirimAdi
            //
            this.colBirimAdi.Caption = "Birim";
            this.colBirimAdi.FieldName = "BirimAdi";
            this.colBirimAdi.Name = "colBirimAdi";
            this.colBirimAdi.OptionsColumn.AllowEdit = false;
            this.colBirimAdi.Visible = true;
            this.colBirimAdi.VisibleIndex = 2;
            this.colBirimAdi.Width = 90;
            //
            // colMevcutMiktar
            //
            this.colMevcutMiktar.Caption = "Mevcut Miktar";
            this.colMevcutMiktar.DisplayFormat.FormatString = "n2";
            this.colMevcutMiktar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colMevcutMiktar.FieldName = "MevcutMiktar";
            this.colMevcutMiktar.Name = "colMevcutMiktar";
            this.colMevcutMiktar.OptionsColumn.AllowEdit = false;
            this.colMevcutMiktar.Visible = true;
            this.colMevcutMiktar.VisibleIndex = 3;
            this.colMevcutMiktar.Width = 110;
            //
            // colKritikStokMiktari
            //
            this.colKritikStokMiktari.Caption = "Kritik Seviye";
            this.colKritikStokMiktari.DisplayFormat.FormatString = "n2";
            this.colKritikStokMiktari.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colKritikStokMiktari.FieldName = "KritikStokMiktari";
            this.colKritikStokMiktari.Name = "colKritikStokMiktari";
            this.colKritikStokMiktari.OptionsColumn.AllowEdit = false;
            this.colKritikStokMiktari.Visible = true;
            this.colKritikStokMiktari.VisibleIndex = 4;
            this.colKritikStokMiktari.Width = 100;
            //
            // colSon30GunTuketim
            //
            this.colSon30GunTuketim.Caption = "Son 30 Gün Tüketim";
            this.colSon30GunTuketim.DisplayFormat.FormatString = "n2";
            this.colSon30GunTuketim.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSon30GunTuketim.FieldName = "Son30GunTuketim";
            this.colSon30GunTuketim.Name = "colSon30GunTuketim";
            this.colSon30GunTuketim.OptionsColumn.AllowEdit = false;
            this.colSon30GunTuketim.Visible = true;
            this.colSon30GunTuketim.VisibleIndex = 5;
            this.colSon30GunTuketim.Width = 130;
            //
            // colOnerilenSiparisMiktari
            //
            this.colOnerilenSiparisMiktari.Caption = "Önerilen Sipariş Miktarı";
            this.colOnerilenSiparisMiktari.DisplayFormat.FormatString = "n2";
            this.colOnerilenSiparisMiktari.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colOnerilenSiparisMiktari.FieldName = "OnerilenSiparisMiktari";
            this.colOnerilenSiparisMiktari.Name = "colOnerilenSiparisMiktari";
            this.colOnerilenSiparisMiktari.OptionsColumn.AllowEdit = false;
            this.colOnerilenSiparisMiktari.Visible = true;
            this.colOnerilenSiparisMiktari.VisibleIndex = 6;
            this.colOnerilenSiparisMiktari.Width = 150;
            //
            // colAlisFiyati
            //
            this.colAlisFiyati.Caption = "Alış Fiyatı";
            this.colAlisFiyati.DisplayFormat.FormatString = "n2";
            this.colAlisFiyati.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colAlisFiyati.FieldName = "AlisFiyati";
            this.colAlisFiyati.Name = "colAlisFiyati";
            this.colAlisFiyati.OptionsColumn.AllowEdit = false;
            this.colAlisFiyati.Visible = true;
            this.colAlisFiyati.VisibleIndex = 7;
            this.colAlisFiyati.Width = 100;
            //
            // SiparisOnerisiForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "SiparisOnerisiForm";
            this.Text = "Sipariş Önerisi";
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
        private UserControls.Grid.MyGridColumn colKod;
        private UserControls.Grid.MyGridColumn colStokAdi;
        private UserControls.Grid.MyGridColumn colBirimAdi;
        private UserControls.Grid.MyGridColumn colMevcutMiktar;
        private UserControls.Grid.MyGridColumn colKritikStokMiktari;
        private UserControls.Grid.MyGridColumn colSon30GunTuketim;
        private UserControls.Grid.MyGridColumn colOnerilenSiparisMiktari;
        private UserControls.Grid.MyGridColumn colAlisFiyati;
        private DevExpress.XtraBars.BarButtonItem btnSiparisOlustur;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupSiparisOnerisi;
    }
}
