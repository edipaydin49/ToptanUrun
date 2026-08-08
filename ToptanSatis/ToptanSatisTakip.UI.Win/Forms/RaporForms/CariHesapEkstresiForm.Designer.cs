namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    partial class CariHesapEkstresiForm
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
            this.colBelgeTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBelgeTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBelgeNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAciklama = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBorc = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAlacak = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBakiye = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSubeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.btnParametreSec = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroupCariEkstre = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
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
            this.ribbonControl.Items.Add(this.btnParametreSec);
            this.ribbonControl.Size = new System.Drawing.Size(1100, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            //
            // btnParametreSec
            //
            this.btnParametreSec.Caption = "Parametreler";
            this.btnParametreSec.Id = 100;
            this.btnParametreSec.Name = "btnParametreSec";
            //
            // ribbonPageGroupCariEkstre
            //
            this.ribbonPageGroupCariEkstre.ItemLinks.Add(this.btnParametreSec);
            this.ribbonPageGroupCariEkstre.Name = "ribbonPageGroupCariEkstre";
            this.ribbonPageGroupCariEkstre.Text = "Rapor Parametreleri";
            this.ribbonPage1.Groups.Add(this.ribbonPageGroupCariEkstre);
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
            this.colBelgeTarihi,
            this.colBelgeTuru,
            this.colBelgeNo,
            this.colAciklama,
            this.colBorc,
            this.colAlacak,
            this.colBakiye,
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
            this.tablo.ViewCaption = "Cari Hesap Ekstresi";
            //
            // colBelgeTarihi
            //
            this.colBelgeTarihi.Caption = "Tarih";
            this.colBelgeTarihi.DisplayFormat.FormatString = "d";
            this.colBelgeTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colBelgeTarihi.FieldName = "BelgeTarihi";
            this.colBelgeTarihi.Name = "colBelgeTarihi";
            this.colBelgeTarihi.OptionsColumn.AllowEdit = false;
            this.colBelgeTarihi.StatusBarAciklama = null;
            this.colBelgeTarihi.StatusBarKisayol = null;
            this.colBelgeTarihi.StatusBarKisayolAciklama = null;
            this.colBelgeTarihi.Visible = true;
            this.colBelgeTarihi.VisibleIndex = 0;
            this.colBelgeTarihi.Width = 90;
            //
            // colBelgeTuru
            //
            this.colBelgeTuru.Caption = "Belge Türü";
            this.colBelgeTuru.FieldName = "BelgeTuru";
            this.colBelgeTuru.Name = "colBelgeTuru";
            this.colBelgeTuru.OptionsColumn.AllowEdit = false;
            this.colBelgeTuru.StatusBarAciklama = null;
            this.colBelgeTuru.StatusBarKisayol = null;
            this.colBelgeTuru.StatusBarKisayolAciklama = null;
            this.colBelgeTuru.Visible = true;
            this.colBelgeTuru.VisibleIndex = 1;
            this.colBelgeTuru.Width = 90;
            //
            // colBelgeNo
            //
            this.colBelgeNo.Caption = "Belge No";
            this.colBelgeNo.FieldName = "BelgeNo";
            this.colBelgeNo.Name = "colBelgeNo";
            this.colBelgeNo.OptionsColumn.AllowEdit = false;
            this.colBelgeNo.StatusBarAciklama = null;
            this.colBelgeNo.StatusBarKisayol = null;
            this.colBelgeNo.StatusBarKisayolAciklama = null;
            this.colBelgeNo.Visible = true;
            this.colBelgeNo.VisibleIndex = 2;
            this.colBelgeNo.Width = 120;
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
            this.colAciklama.VisibleIndex = 3;
            this.colAciklama.Width = 200;
            //
            // colBorc
            //
            this.colBorc.AppearanceCell.Options.UseTextOptions = true;
            this.colBorc.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colBorc.Caption = "Borç";
            this.colBorc.DisplayFormat.FormatString = "n2";
            this.colBorc.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colBorc.FieldName = "Borc";
            this.colBorc.Name = "colBorc";
            this.colBorc.OptionsColumn.AllowEdit = false;
            this.colBorc.StatusBarAciklama = null;
            this.colBorc.StatusBarKisayol = null;
            this.colBorc.StatusBarKisayolAciklama = null;
            this.colBorc.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Borc", "{0:n2}")});
            this.colBorc.Visible = true;
            this.colBorc.VisibleIndex = 4;
            this.colBorc.Width = 100;
            //
            // colAlacak
            //
            this.colAlacak.AppearanceCell.Options.UseTextOptions = true;
            this.colAlacak.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colAlacak.Caption = "Alacak";
            this.colAlacak.DisplayFormat.FormatString = "n2";
            this.colAlacak.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colAlacak.FieldName = "Alacak";
            this.colAlacak.Name = "colAlacak";
            this.colAlacak.OptionsColumn.AllowEdit = false;
            this.colAlacak.StatusBarAciklama = null;
            this.colAlacak.StatusBarKisayol = null;
            this.colAlacak.StatusBarKisayolAciklama = null;
            this.colAlacak.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Alacak", "{0:n2}")});
            this.colAlacak.Visible = true;
            this.colAlacak.VisibleIndex = 5;
            this.colAlacak.Width = 100;
            //
            // colBakiye
            //
            this.colBakiye.AppearanceCell.Options.UseTextOptions = true;
            this.colBakiye.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colBakiye.Caption = "Bakiye";
            this.colBakiye.DisplayFormat.FormatString = "n2";
            this.colBakiye.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colBakiye.FieldName = "Bakiye";
            this.colBakiye.Name = "colBakiye";
            this.colBakiye.OptionsColumn.AllowEdit = false;
            this.colBakiye.StatusBarAciklama = null;
            this.colBakiye.StatusBarKisayol = null;
            this.colBakiye.StatusBarKisayolAciklama = null;
            this.colBakiye.Visible = true;
            this.colBakiye.VisibleIndex = 6;
            this.colBakiye.Width = 110;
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
            // CariHesapEkstresiForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "CariHesapEkstresiForm";
            this.Text = "Cari Hesap Ekstresi";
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
        private UserControls.Grid.MyGridColumn colBelgeTarihi;
        private UserControls.Grid.MyGridColumn colBelgeTuru;
        private UserControls.Grid.MyGridColumn colBelgeNo;
        private UserControls.Grid.MyGridColumn colAciklama;
        private UserControls.Grid.MyGridColumn colBorc;
        private UserControls.Grid.MyGridColumn colAlacak;
        private UserControls.Grid.MyGridColumn colBakiye;
        private UserControls.Grid.MyGridColumn colSubeAdi;
        private DevExpress.XtraBars.BarButtonItem btnParametreSec;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupCariEkstre;
    }
}
