namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    partial class IslemGunluguListForm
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
            this.colTarih = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTablo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKayitId = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colIslemTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAlan = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colEskiDeger = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colYeniDeger = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKullaniciAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.btnTarihAraligi = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroupIslemGunlugu = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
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
            this.ribbonControl.Size = new System.Drawing.Size(1250, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            //
            // btnTarihAraligi
            //
            this.btnTarihAraligi.Caption = "Tarih Aralığı";
            this.btnTarihAraligi.Id = 100;
            this.btnTarihAraligi.Name = "btnTarihAraligi";
            //
            // ribbonPageGroupIslemGunlugu
            //
            this.ribbonPageGroupIslemGunlugu.ItemLinks.Add(this.btnTarihAraligi);
            this.ribbonPageGroupIslemGunlugu.Name = "ribbonPageGroupIslemGunlugu";
            this.ribbonPageGroupIslemGunlugu.Text = "Rapor Parametreleri";
            this.ribbonPage1.Groups.Add(this.ribbonPageGroupIslemGunlugu);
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
            this.colTarih,
            this.colTablo,
            this.colKayitId,
            this.colIslemTuru,
            this.colAlan,
            this.colEskiDeger,
            this.colYeniDeger,
            this.colKullaniciAdi});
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
            this.tablo.ViewCaption = "İşlem Denetim İzi";
            //
            // colTarih
            //
            this.colTarih.Caption = "Tarih";
            this.colTarih.DisplayFormat.FormatString = "g";
            this.colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colTarih.FieldName = "Tarih";
            this.colTarih.Name = "colTarih";
            this.colTarih.OptionsColumn.AllowEdit = false;
            this.colTarih.Visible = true;
            this.colTarih.VisibleIndex = 0;
            this.colTarih.Width = 130;
            //
            // colTablo
            //
            this.colTablo.Caption = "Tablo";
            this.colTablo.FieldName = "Tablo";
            this.colTablo.Name = "colTablo";
            this.colTablo.OptionsColumn.AllowEdit = false;
            this.colTablo.Visible = true;
            this.colTablo.VisibleIndex = 1;
            this.colTablo.Width = 130;
            //
            // colKayitId
            //
            this.colKayitId.Caption = "Kayıt Id";
            this.colKayitId.FieldName = "KayitId";
            this.colKayitId.Name = "colKayitId";
            this.colKayitId.OptionsColumn.AllowEdit = false;
            this.colKayitId.Visible = true;
            this.colKayitId.VisibleIndex = 2;
            this.colKayitId.Width = 80;
            //
            // colIslemTuru
            //
            this.colIslemTuru.Caption = "İşlem Türü";
            this.colIslemTuru.FieldName = "IslemTuru";
            this.colIslemTuru.Name = "colIslemTuru";
            this.colIslemTuru.OptionsColumn.AllowEdit = false;
            this.colIslemTuru.Visible = true;
            this.colIslemTuru.VisibleIndex = 3;
            this.colIslemTuru.Width = 100;
            //
            // colAlan
            //
            this.colAlan.Caption = "Alan";
            this.colAlan.FieldName = "Alan";
            this.colAlan.Name = "colAlan";
            this.colAlan.OptionsColumn.AllowEdit = false;
            this.colAlan.Visible = true;
            this.colAlan.VisibleIndex = 4;
            this.colAlan.Width = 130;
            //
            // colEskiDeger
            //
            this.colEskiDeger.Caption = "Eski Değer";
            this.colEskiDeger.FieldName = "EskiDeger";
            this.colEskiDeger.Name = "colEskiDeger";
            this.colEskiDeger.OptionsColumn.AllowEdit = false;
            this.colEskiDeger.Visible = true;
            this.colEskiDeger.VisibleIndex = 5;
            this.colEskiDeger.Width = 180;
            //
            // colYeniDeger
            //
            this.colYeniDeger.Caption = "Yeni Değer";
            this.colYeniDeger.FieldName = "YeniDeger";
            this.colYeniDeger.Name = "colYeniDeger";
            this.colYeniDeger.OptionsColumn.AllowEdit = false;
            this.colYeniDeger.Visible = true;
            this.colYeniDeger.VisibleIndex = 6;
            this.colYeniDeger.Width = 180;
            //
            // colKullaniciAdi
            //
            this.colKullaniciAdi.Caption = "Kullanıcı";
            this.colKullaniciAdi.FieldName = "KullaniciAdi";
            this.colKullaniciAdi.Name = "colKullaniciAdi";
            this.colKullaniciAdi.OptionsColumn.AllowEdit = false;
            this.colKullaniciAdi.Visible = true;
            this.colKullaniciAdi.VisibleIndex = 7;
            this.colKullaniciAdi.Width = 150;
            //
            // IslemGunluguListForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "IslemGunluguListForm";
            this.Text = "İşlem Denetim İzi";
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
        private UserControls.Grid.MyGridColumn colTarih;
        private UserControls.Grid.MyGridColumn colTablo;
        private UserControls.Grid.MyGridColumn colKayitId;
        private UserControls.Grid.MyGridColumn colIslemTuru;
        private UserControls.Grid.MyGridColumn colAlan;
        private UserControls.Grid.MyGridColumn colEskiDeger;
        private UserControls.Grid.MyGridColumn colYeniDeger;
        private UserControls.Grid.MyGridColumn colKullaniciAdi;
        private DevExpress.XtraBars.BarButtonItem btnTarihAraligi;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupIslemGunlugu;
    }
}
