namespace ToptanSatisTakip.UI.Win.Forms.OdemeBilgileriForms
{
    partial class OdemeBilgileriListForm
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
            this.colFaturaNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colCariAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSubeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTaksitNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colVade = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTutar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTahsil = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTahsilde = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKalan = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colDurumAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBelgeDurumu = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAciklama = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.btnHatirlatma = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageGroupHatirlatma = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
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
            this.ribbonControl.Items.Add(this.btnHatirlatma);
            this.ribbonControl.Size = new System.Drawing.Size(1150, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            //
            // btnHatirlatma
            //
            this.btnHatirlatma.Caption = "Hatırlatma Önizle/Kopyala";
            this.btnHatirlatma.Id = 100;
            this.btnHatirlatma.Name = "btnHatirlatma";
            //
            // ribbonPageGroupHatirlatma
            //
            this.ribbonPageGroupHatirlatma.ItemLinks.Add(this.btnHatirlatma);
            this.ribbonPageGroupHatirlatma.Name = "ribbonPageGroupHatirlatma";
            this.ribbonPageGroupHatirlatma.Text = "Ödeme Hatırlatma";
            this.ribbonPage1.Groups.Add(this.ribbonPageGroupHatirlatma);
            //
            // longNavigator
            //
            this.longNavigator.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.longNavigator.Location = new System.Drawing.Point(0, 417);
            this.longNavigator.Name = "longNavigator";
            this.longNavigator.Size = new System.Drawing.Size(1150, 24);
            this.longNavigator.TabIndex = 2;
            //
            // grid
            //
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 135);
            this.grid.MainView = this.tablo;
            this.grid.MenuManager = this.ribbonControl;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1150, 282);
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
            this.colFaturaNo,
            this.colCariAdi,
            this.colSubeAdi,
            this.colTaksitNo,
            this.colVade,
            this.colTutar,
            this.colTahsil,
            this.colTahsilde,
            this.colKalan,
            this.colDurumAdi,
            this.colBelgeDurumu,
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
            this.tablo.OptionsView.RowAutoHeight = false;
            this.tablo.OptionsView.ShowAutoFilterRow = true;
            this.tablo.OptionsView.ShowGroupPanel = false;
            this.tablo.OptionsView.ShowViewCaption = true;
            this.tablo.StatusBarAciklama = null;
            this.tablo.StatusBarKisayol = null;
            this.tablo.StatusBarKisayolAciklama = null;
            this.tablo.ViewCaption = "Vadesi Geçen Ödemeler";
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
            // colFaturaNo
            //
            this.colFaturaNo.AppearanceCell.Options.UseTextOptions = true;
            this.colFaturaNo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colFaturaNo.Caption = "Fatura No";
            this.colFaturaNo.FieldName = "FaturaNo";
            this.colFaturaNo.Name = "colFaturaNo";
            this.colFaturaNo.OptionsColumn.AllowEdit = false;
            this.colFaturaNo.StatusBarAciklama = null;
            this.colFaturaNo.StatusBarKisayol = null;
            this.colFaturaNo.StatusBarKisayolAciklama = null;
            this.colFaturaNo.Visible = true;
            this.colFaturaNo.VisibleIndex = 0;
            this.colFaturaNo.Width = 110;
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
            this.colCariAdi.VisibleIndex = 1;
            this.colCariAdi.Width = 180;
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
            this.colSubeAdi.VisibleIndex = 2;
            this.colSubeAdi.Width = 110;
            //
            // colTaksitNo
            //
            this.colTaksitNo.AppearanceCell.Options.UseTextOptions = true;
            this.colTaksitNo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTaksitNo.Caption = "Taksit No";
            this.colTaksitNo.FieldName = "TaksitNo";
            this.colTaksitNo.Name = "colTaksitNo";
            this.colTaksitNo.OptionsColumn.AllowEdit = false;
            this.colTaksitNo.StatusBarAciklama = null;
            this.colTaksitNo.StatusBarKisayol = null;
            this.colTaksitNo.StatusBarKisayolAciklama = null;
            this.colTaksitNo.Visible = true;
            this.colTaksitNo.VisibleIndex = 3;
            this.colTaksitNo.Width = 70;
            //
            // colVade
            //
            this.colVade.AppearanceCell.ForeColor = System.Drawing.Color.Firebrick;
            this.colVade.AppearanceCell.Options.UseForeColor = true;
            this.colVade.Caption = "Vade";
            this.colVade.DisplayFormat.FormatString = "d";
            this.colVade.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colVade.FieldName = "Vade";
            this.colVade.Name = "colVade";
            this.colVade.OptionsColumn.AllowEdit = false;
            this.colVade.StatusBarAciklama = null;
            this.colVade.StatusBarKisayol = null;
            this.colVade.StatusBarKisayolAciklama = null;
            this.colVade.Visible = true;
            this.colVade.VisibleIndex = 4;
            this.colVade.Width = 90;
            //
            // colTutar
            //
            this.colTutar.Caption = "Tutar";
            this.colTutar.DisplayFormat.FormatString = "n2";
            this.colTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTutar.FieldName = "Tutar";
            this.colTutar.Name = "colTutar";
            this.colTutar.OptionsColumn.AllowEdit = false;
            this.colTutar.StatusBarAciklama = null;
            this.colTutar.StatusBarKisayol = null;
            this.colTutar.StatusBarKisayolAciklama = null;
            this.colTutar.Visible = true;
            this.colTutar.VisibleIndex = 5;
            this.colTutar.Width = 100;
            //
            // colTahsil
            //
            this.colTahsil.Caption = "Tahsil";
            this.colTahsil.DisplayFormat.FormatString = "n2";
            this.colTahsil.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTahsil.FieldName = "Tahsil";
            this.colTahsil.Name = "colTahsil";
            this.colTahsil.OptionsColumn.AllowEdit = false;
            this.colTahsil.StatusBarAciklama = null;
            this.colTahsil.StatusBarKisayol = null;
            this.colTahsil.StatusBarKisayolAciklama = null;
            this.colTahsil.Visible = true;
            this.colTahsil.VisibleIndex = 6;
            this.colTahsil.Width = 100;
            //
            // colTahsilde
            //
            this.colTahsilde.Caption = "Tahsilde";
            this.colTahsilde.DisplayFormat.FormatString = "n2";
            this.colTahsilde.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTahsilde.FieldName = "Tahsilde";
            this.colTahsilde.Name = "colTahsilde";
            this.colTahsilde.OptionsColumn.AllowEdit = false;
            this.colTahsilde.StatusBarAciklama = null;
            this.colTahsilde.StatusBarKisayol = null;
            this.colTahsilde.StatusBarKisayolAciklama = null;
            this.colTahsilde.Visible = true;
            this.colTahsilde.VisibleIndex = 7;
            this.colTahsilde.Width = 100;
            //
            // colKalan
            //
            this.colKalan.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.colKalan.AppearanceCell.ForeColor = System.Drawing.Color.Firebrick;
            this.colKalan.AppearanceCell.Options.UseFont = true;
            this.colKalan.AppearanceCell.Options.UseForeColor = true;
            this.colKalan.Caption = "Kalan";
            this.colKalan.DisplayFormat.FormatString = "n2";
            this.colKalan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colKalan.FieldName = "Kalan";
            this.colKalan.Name = "colKalan";
            this.colKalan.OptionsColumn.AllowEdit = false;
            this.colKalan.StatusBarAciklama = null;
            this.colKalan.StatusBarKisayol = null;
            this.colKalan.StatusBarKisayolAciklama = null;
            this.colKalan.Visible = true;
            this.colKalan.VisibleIndex = 8;
            this.colKalan.Width = 110;
            //
            // colDurumAdi
            //
            this.colDurumAdi.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.colDurumAdi.AppearanceCell.Options.UseFont = true;
            this.colDurumAdi.Caption = "Durum";
            this.colDurumAdi.FieldName = "DurumAdi";
            this.colDurumAdi.Name = "colDurumAdi";
            this.colDurumAdi.OptionsColumn.AllowEdit = false;
            this.colDurumAdi.StatusBarAciklama = null;
            this.colDurumAdi.StatusBarKisayol = null;
            this.colDurumAdi.StatusBarKisayolAciklama = null;
            this.colDurumAdi.Visible = true;
            this.colDurumAdi.VisibleIndex = 9;
            this.colDurumAdi.Width = 110;
            //
            // colBelgeDurumu
            //
            this.colBelgeDurumu.Caption = "Belge Durumu";
            this.colBelgeDurumu.FieldName = "BelgeDurumu";
            this.colBelgeDurumu.Name = "colBelgeDurumu";
            this.colBelgeDurumu.OptionsColumn.AllowEdit = false;
            this.colBelgeDurumu.StatusBarAciklama = null;
            this.colBelgeDurumu.StatusBarKisayol = null;
            this.colBelgeDurumu.StatusBarKisayolAciklama = null;
            this.colBelgeDurumu.Visible = true;
            this.colBelgeDurumu.VisibleIndex = 10;
            this.colBelgeDurumu.Width = 160;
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
            this.colAciklama.Width = 180;
            //
            // OdemeBilgileriListForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "OdemeBilgileriListForm";
            this.Text = "Vadesi Geçen Ödemeler";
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
        private UserControls.Grid.MyGridColumn colFaturaNo;
        private UserControls.Grid.MyGridColumn colCariAdi;
        private UserControls.Grid.MyGridColumn colSubeAdi;
        private UserControls.Grid.MyGridColumn colTaksitNo;
        private UserControls.Grid.MyGridColumn colVade;
        private UserControls.Grid.MyGridColumn colTutar;
        private UserControls.Grid.MyGridColumn colTahsil;
        private UserControls.Grid.MyGridColumn colTahsilde;
        private UserControls.Grid.MyGridColumn colKalan;
        private UserControls.Grid.MyGridColumn colDurumAdi;
        private UserControls.Grid.MyGridColumn colBelgeDurumu;
        private UserControls.Grid.MyGridColumn colAciklama;
        private DevExpress.XtraBars.BarButtonItem btnHatirlatma;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupHatirlatma;
    }
}
