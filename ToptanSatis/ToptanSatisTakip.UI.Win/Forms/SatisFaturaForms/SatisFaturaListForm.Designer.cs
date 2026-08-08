namespace ToptanSatisTakip.UI.Win.Forms.SatisFaturaForms
{
    partial class SatisFaturaListForm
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
            this.colKod = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colFaturaTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colFaturaTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colCariAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colPlasiyerAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSubeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colGenelToplam = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKdvTutari = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colIptal = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colIptalTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAciklama = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.btnEFaturaGonder = new DevExpress.XtraBars.BarButtonItem();
            this.btnEkler = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroupEFatura = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroupEkler = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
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
            this.ribbonControl.Items.Add(this.btnEFaturaGonder);
            this.ribbonControl.Items.Add(this.btnEkler);
            this.ribbonControl.Size = new System.Drawing.Size(1230, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            //
            // btnEFaturaGonder
            //
            this.btnEFaturaGonder.Caption = "e-Belge Gönder";
            this.btnEFaturaGonder.Id = 100;
            this.btnEFaturaGonder.Name = "btnEFaturaGonder";
            //
            // btnEkler
            //
            this.btnEkler.Caption = "Ekler";
            this.btnEkler.Id = 101;
            this.btnEkler.Name = "btnEkler";
            //
            // ribbonPageGroupEFatura
            //
            this.ribbonPageGroupEFatura.ItemLinks.Add(this.btnEFaturaGonder);
            this.ribbonPageGroupEFatura.Name = "ribbonPageGroupEFatura";
            this.ribbonPageGroupEFatura.Text = "e-Dönüşüm";
            this.ribbonPage1.Groups.Add(this.ribbonPageGroupEFatura);
            //
            // ribbonPageGroupEkler
            //
            this.ribbonPageGroupEkler.ItemLinks.Add(this.btnEkler);
            this.ribbonPageGroupEkler.Name = "ribbonPageGroupEkler";
            this.ribbonPageGroupEkler.Text = "Belge Ekleri";
            this.ribbonPage1.Groups.Add(this.ribbonPageGroupEkler);
            //
            // longNavigator
            //
            this.longNavigator.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.longNavigator.Location = new System.Drawing.Point(0, 417);
            this.longNavigator.Name = "longNavigator";
            this.longNavigator.Size = new System.Drawing.Size(1230, 24);
            this.longNavigator.TabIndex = 2;
            //
            // grid
            //
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 135);
            this.grid.MainView = this.tablo;
            this.grid.MenuManager = this.ribbonControl;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1230, 282);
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
            this.colFaturaTuru,
            this.colFaturaTarihi,
            this.colCariAdi,
            this.colPlasiyerAdi,
            this.colSubeAdi,
            this.colGenelToplam,
            this.colKdvTutari,
            this.colIptal,
            this.colIptalTarihi,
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
            this.tablo.ViewCaption = "Satış Faturaları";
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
            this.colKod.Caption = "Fatura No";
            this.colKod.FieldName = "Kod";
            this.colKod.Name = "colKod";
            this.colKod.OptionsColumn.AllowEdit = false;
            this.colKod.StatusBarAciklama = null;
            this.colKod.StatusBarKisayol = null;
            this.colKod.StatusBarKisayolAciklama = null;
            this.colKod.Visible = true;
            this.colKod.VisibleIndex = 0;
            this.colKod.Width = 120;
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
            this.colFaturaTuru.VisibleIndex = 1;
            this.colFaturaTuru.Width = 120;
            //
            // colFaturaTarihi
            //
            this.colFaturaTarihi.Caption = "Fatura Tarihi";
            this.colFaturaTarihi.DisplayFormat.FormatString = "d";
            this.colFaturaTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colFaturaTarihi.FieldName = "FaturaTarihi";
            this.colFaturaTarihi.Name = "colFaturaTarihi";
            this.colFaturaTarihi.OptionsColumn.AllowEdit = false;
            this.colFaturaTarihi.StatusBarAciklama = null;
            this.colFaturaTarihi.StatusBarKisayol = null;
            this.colFaturaTarihi.StatusBarKisayolAciklama = null;
            this.colFaturaTarihi.Visible = true;
            this.colFaturaTarihi.VisibleIndex = 2;
            this.colFaturaTarihi.Width = 100;
            //
            // colCariAdi
            //
            this.colCariAdi.Caption = "Cari";
            this.colCariAdi.FieldName = "CariAdi";
            this.colCariAdi.Name = "colCariAdi";
            this.colCariAdi.OptionsColumn.AllowEdit = false;
            this.colCariAdi.StatusBarAciklama = null;
            this.colCariAdi.StatusBarKisayol = null;
            this.colCariAdi.StatusBarKisayolAciklama = null;
            this.colCariAdi.Visible = true;
            this.colCariAdi.VisibleIndex = 3;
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
            this.colPlasiyerAdi.VisibleIndex = 4;
            this.colPlasiyerAdi.Width = 130;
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
            this.colSubeAdi.VisibleIndex = 5;
            this.colSubeAdi.Width = 120;
            //
            // colGenelToplam
            //
            this.colGenelToplam.Caption = "Genel Toplam";
            this.colGenelToplam.DisplayFormat.FormatString = "n2";
            this.colGenelToplam.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colGenelToplam.FieldName = "GenelToplam";
            this.colGenelToplam.Name = "colGenelToplam";
            this.colGenelToplam.OptionsColumn.AllowEdit = false;
            this.colGenelToplam.StatusBarAciklama = null;
            this.colGenelToplam.StatusBarKisayol = null;
            this.colGenelToplam.StatusBarKisayolAciklama = null;
            this.colGenelToplam.Visible = true;
            this.colGenelToplam.VisibleIndex = 6;
            this.colGenelToplam.Width = 110;
            //
            // colKdvTutari
            //
            this.colKdvTutari.Caption = "KDV Tutarı";
            this.colKdvTutari.DisplayFormat.FormatString = "n2";
            this.colKdvTutari.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colKdvTutari.FieldName = "KdvTutari";
            this.colKdvTutari.Name = "colKdvTutari";
            this.colKdvTutari.OptionsColumn.AllowEdit = false;
            this.colKdvTutari.StatusBarAciklama = null;
            this.colKdvTutari.StatusBarKisayol = null;
            this.colKdvTutari.StatusBarKisayolAciklama = null;
            this.colKdvTutari.Visible = true;
            this.colKdvTutari.VisibleIndex = 7;
            this.colKdvTutari.Width = 100;
            //
            // colIptal
            //
            this.colIptal.Caption = "İptal";
            this.colIptal.FieldName = "Iptal";
            this.colIptal.Name = "colIptal";
            this.colIptal.OptionsColumn.AllowEdit = false;
            this.colIptal.StatusBarAciklama = null;
            this.colIptal.StatusBarKisayol = null;
            this.colIptal.StatusBarKisayolAciklama = null;
            this.colIptal.Visible = true;
            this.colIptal.VisibleIndex = 8;
            this.colIptal.Width = 60;
            //
            // colIptalTarihi
            //
            this.colIptalTarihi.Caption = "İptal Tarihi";
            this.colIptalTarihi.DisplayFormat.FormatString = "d";
            this.colIptalTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colIptalTarihi.FieldName = "IptalTarihi";
            this.colIptalTarihi.Name = "colIptalTarihi";
            this.colIptalTarihi.OptionsColumn.AllowEdit = false;
            this.colIptalTarihi.StatusBarAciklama = null;
            this.colIptalTarihi.StatusBarKisayol = null;
            this.colIptalTarihi.StatusBarKisayolAciklama = null;
            this.colIptalTarihi.Visible = true;
            this.colIptalTarihi.VisibleIndex = 9;
            this.colIptalTarihi.Width = 100;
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
            this.colAciklama.VisibleIndex = 10;
            this.colAciklama.Width = 200;
            //
            // SatisFaturaListForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1230, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "SatisFaturaListForm";
            this.Text = "Satış Faturası Listesi";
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
        private UserControls.Grid.MyGridColumn colFaturaTuru;
        private UserControls.Grid.MyGridColumn colFaturaTarihi;
        private UserControls.Grid.MyGridColumn colCariAdi;
        private UserControls.Grid.MyGridColumn colPlasiyerAdi;
        private UserControls.Grid.MyGridColumn colSubeAdi;
        private UserControls.Grid.MyGridColumn colGenelToplam;
        private UserControls.Grid.MyGridColumn colKdvTutari;
        private UserControls.Grid.MyGridColumn colIptal;
        private UserControls.Grid.MyGridColumn colIptalTarihi;
        private UserControls.Grid.MyGridColumn colAciklama;
        private DevExpress.XtraBars.BarButtonItem btnEFaturaGonder;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupEFatura;
        private DevExpress.XtraBars.BarButtonItem btnEkler;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupEkler;
    }
}
