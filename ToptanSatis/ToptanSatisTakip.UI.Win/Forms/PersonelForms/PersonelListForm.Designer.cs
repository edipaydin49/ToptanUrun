namespace ToptanSatisTakip.UI.Win.Forms.PersonelForms
{
    partial class PersonelListForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PersonelListForm));
            this.longNavigator = new ToptanSatisTakip.UI.Win.UserControls.Controls.Navigators.LongNavigator();
            this.grid = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridControl();
            this.tablo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridView();
            this.colId = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKod = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSoyadi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTcKimlikNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTelefon = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colEmail = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSubeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colDepartmanAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colGorevi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colIseGirisTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colIstenCikisTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMaas = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAciklama = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.sagMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.SuspendLayout();
            //
            // btnGonder
            //
            //this.btnGonder.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGonder.ImageOptions.Image")));
            //this.btnGonder.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnGonder.ImageOptions.LargeImage")));
            ////
            //// btnYeniMakbuz
            ////
            //this.btnYeniMakbuz.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnYeniMakbuz.ImageOptions.Image")));
            //this.btnYeniMakbuz.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnYeniMakbuz.ImageOptions.LargeImage")));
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
            this.colId,
            this.colKod,
            this.colAdi,
            this.colSoyadi,
            this.colTcKimlikNo,
            this.colTelefon,
            this.colEmail,
            this.colSubeAdi,
            this.colDepartmanAdi,
            this.colGorevi,
            this.colIseGirisTarihi,
            this.colIstenCikisTarihi,
            this.colMaas,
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
            this.tablo.ViewCaption = "Personel Listesi";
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
            // colKod
            //
            this.colKod.AppearanceCell.Options.UseTextOptions = true;
            this.colKod.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colKod.Caption = "Kod";
            this.colKod.FieldName = "Kod";
            this.colKod.Name = "colKod";
            this.colKod.OptionsColumn.AllowEdit = false;
            this.colKod.StatusBarAciklama = null;
            this.colKod.StatusBarKisayol = null;
            this.colKod.StatusBarKisayolAciklama = null;
            this.colKod.Visible = true;
            this.colKod.VisibleIndex = 0;
            this.colKod.Width = 100;
            //
            // colAdi
            //
            this.colAdi.Caption = "Adı";
            this.colAdi.FieldName = "Adi";
            this.colAdi.Name = "colAdi";
            this.colAdi.OptionsColumn.AllowEdit = false;
            this.colAdi.StatusBarAciklama = null;
            this.colAdi.StatusBarKisayol = null;
            this.colAdi.StatusBarKisayolAciklama = null;
            this.colAdi.Visible = true;
            this.colAdi.VisibleIndex = 1;
            this.colAdi.Width = 110;
            //
            // colSoyadi
            //
            this.colSoyadi.Caption = "Soyadı";
            this.colSoyadi.FieldName = "Soyadi";
            this.colSoyadi.Name = "colSoyadi";
            this.colSoyadi.OptionsColumn.AllowEdit = false;
            this.colSoyadi.StatusBarAciklama = null;
            this.colSoyadi.StatusBarKisayol = null;
            this.colSoyadi.StatusBarKisayolAciklama = null;
            this.colSoyadi.Visible = true;
            this.colSoyadi.VisibleIndex = 2;
            this.colSoyadi.Width = 110;
            //
            // colTcKimlikNo
            //
            this.colTcKimlikNo.Caption = "TC Kimlik No";
            this.colTcKimlikNo.FieldName = "TcKimlikNo";
            this.colTcKimlikNo.Name = "colTcKimlikNo";
            this.colTcKimlikNo.OptionsColumn.AllowEdit = false;
            this.colTcKimlikNo.StatusBarAciklama = null;
            this.colTcKimlikNo.StatusBarKisayol = null;
            this.colTcKimlikNo.StatusBarKisayolAciklama = null;
            this.colTcKimlikNo.Visible = true;
            this.colTcKimlikNo.VisibleIndex = 3;
            this.colTcKimlikNo.Width = 110;
            //
            // colTelefon
            //
            this.colTelefon.Caption = "Telefon";
            this.colTelefon.FieldName = "Telefon";
            this.colTelefon.Name = "colTelefon";
            this.colTelefon.OptionsColumn.AllowEdit = false;
            this.colTelefon.StatusBarAciklama = null;
            this.colTelefon.StatusBarKisayol = null;
            this.colTelefon.StatusBarKisayolAciklama = null;
            this.colTelefon.Visible = true;
            this.colTelefon.VisibleIndex = 4;
            this.colTelefon.Width = 120;
            //
            // colEmail
            //
            this.colEmail.Caption = "E-posta";
            this.colEmail.FieldName = "Email";
            this.colEmail.Name = "colEmail";
            this.colEmail.OptionsColumn.AllowEdit = false;
            this.colEmail.StatusBarAciklama = null;
            this.colEmail.StatusBarKisayol = null;
            this.colEmail.StatusBarKisayolAciklama = null;
            this.colEmail.Visible = true;
            this.colEmail.VisibleIndex = 5;
            this.colEmail.Width = 160;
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
            this.colSubeAdi.VisibleIndex = 6;
            this.colSubeAdi.Width = 140;
            //
            // colDepartmanAdi
            //
            this.colDepartmanAdi.Caption = "Departman";
            this.colDepartmanAdi.FieldName = "DepartmanAdi";
            this.colDepartmanAdi.Name = "colDepartmanAdi";
            this.colDepartmanAdi.OptionsColumn.AllowEdit = false;
            this.colDepartmanAdi.StatusBarAciklama = null;
            this.colDepartmanAdi.StatusBarKisayol = null;
            this.colDepartmanAdi.StatusBarKisayolAciklama = null;
            this.colDepartmanAdi.Visible = true;
            this.colDepartmanAdi.VisibleIndex = 7;
            this.colDepartmanAdi.Width = 140;
            //
            // colGorevi
            //
            this.colGorevi.Caption = "Görevi";
            this.colGorevi.FieldName = "Gorevi";
            this.colGorevi.Name = "colGorevi";
            this.colGorevi.OptionsColumn.AllowEdit = false;
            this.colGorevi.StatusBarAciklama = null;
            this.colGorevi.StatusBarKisayol = null;
            this.colGorevi.StatusBarKisayolAciklama = null;
            this.colGorevi.Visible = true;
            this.colGorevi.VisibleIndex = 8;
            this.colGorevi.Width = 130;
            //
            // colIseGirisTarihi
            //
            this.colIseGirisTarihi.Caption = "İşe Giriş Tarihi";
            this.colIseGirisTarihi.DisplayFormat.FormatString = "d";
            this.colIseGirisTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colIseGirisTarihi.FieldName = "IseGirisTarihi";
            this.colIseGirisTarihi.Name = "colIseGirisTarihi";
            this.colIseGirisTarihi.OptionsColumn.AllowEdit = false;
            this.colIseGirisTarihi.StatusBarAciklama = null;
            this.colIseGirisTarihi.StatusBarKisayol = null;
            this.colIseGirisTarihi.StatusBarKisayolAciklama = null;
            this.colIseGirisTarihi.Visible = true;
            this.colIseGirisTarihi.VisibleIndex = 9;
            this.colIseGirisTarihi.Width = 100;
            //
            // colIstenCikisTarihi
            //
            this.colIstenCikisTarihi.AppearanceCell.ForeColor = System.Drawing.Color.Firebrick;
            this.colIstenCikisTarihi.AppearanceCell.Options.UseForeColor = true;
            this.colIstenCikisTarihi.Caption = "İşten Çıkış Tarihi";
            this.colIstenCikisTarihi.DisplayFormat.FormatString = "d";
            this.colIstenCikisTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colIstenCikisTarihi.FieldName = "IstenCikisTarihi";
            this.colIstenCikisTarihi.Name = "colIstenCikisTarihi";
            this.colIstenCikisTarihi.OptionsColumn.AllowEdit = false;
            this.colIstenCikisTarihi.StatusBarAciklama = null;
            this.colIstenCikisTarihi.StatusBarKisayol = null;
            this.colIstenCikisTarihi.StatusBarKisayolAciklama = null;
            this.colIstenCikisTarihi.Visible = true;
            this.colIstenCikisTarihi.VisibleIndex = 10;
            this.colIstenCikisTarihi.Width = 110;
            //
            // colMaas
            //
            this.colMaas.Caption = "Maaş";
            this.colMaas.DisplayFormat.FormatString = "n2";
            this.colMaas.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colMaas.FieldName = "Maas";
            this.colMaas.Name = "colMaas";
            this.colMaas.OptionsColumn.AllowEdit = false;
            this.colMaas.StatusBarAciklama = null;
            this.colMaas.StatusBarKisayol = null;
            this.colMaas.StatusBarKisayolAciklama = null;
            this.colMaas.Visible = true;
            this.colMaas.VisibleIndex = 11;
            this.colMaas.Width = 110;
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
            this.colAciklama.VisibleIndex = 12;
            this.colAciklama.Width = 250;
            //
            // PersonelListForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 465);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "PersonelListForm";
            this.Text = "Personel Listesi";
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
        private UserControls.Grid.MyGridColumn colKod;
        private UserControls.Grid.MyGridColumn colAdi;
        private UserControls.Grid.MyGridColumn colSoyadi;
        private UserControls.Grid.MyGridColumn colTcKimlikNo;
        private UserControls.Grid.MyGridColumn colTelefon;
        private UserControls.Grid.MyGridColumn colEmail;
        private UserControls.Grid.MyGridColumn colSubeAdi;
        private UserControls.Grid.MyGridColumn colDepartmanAdi;
        private UserControls.Grid.MyGridColumn colGorevi;
        private UserControls.Grid.MyGridColumn colIseGirisTarihi;
        private UserControls.Grid.MyGridColumn colIstenCikisTarihi;
        private UserControls.Grid.MyGridColumn colMaas;
        private UserControls.Grid.MyGridColumn colAciklama;
    }
}
