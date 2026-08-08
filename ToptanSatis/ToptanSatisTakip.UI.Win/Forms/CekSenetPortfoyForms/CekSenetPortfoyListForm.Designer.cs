namespace ToptanSatisTakip.UI.Win.Forms.CekSenetPortfoyForms
{
    partial class CekSenetPortfoyListForm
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
            this.colOdemeTipi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colCariAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBelgeNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTakipNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colGirisTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colVade = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTutar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTahsil = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTahsilde = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKalan = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBelgeDurumu = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBankaAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSonIslemYeri = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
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
            this.ribbonControl.Size = new System.Drawing.Size(1300, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            //
            // longNavigator
            //
            this.longNavigator.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.longNavigator.Location = new System.Drawing.Point(0, 417);
            this.longNavigator.Name = "longNavigator";
            this.longNavigator.Size = new System.Drawing.Size(1300, 24);
            this.longNavigator.TabIndex = 2;
            //
            // grid
            //
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 135);
            this.grid.MainView = this.tablo;
            this.grid.MenuManager = this.ribbonControl;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1300, 282);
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
            this.colOdemeTipi,
            this.colCariAdi,
            this.colBelgeNo,
            this.colTakipNo,
            this.colGirisTarihi,
            this.colVade,
            this.colTutar,
            this.colTahsil,
            this.colTahsilde,
            this.colKalan,
            this.colBelgeDurumu,
            this.colBankaAdi,
            this.colSonIslemYeri});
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
            this.tablo.ViewCaption = "Çek / Senet Portföyü";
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
            // colOdemeTipi
            //
            this.colOdemeTipi.Caption = "Tip";
            this.colOdemeTipi.FieldName = "OdemeTipi";
            this.colOdemeTipi.Name = "colOdemeTipi";
            this.colOdemeTipi.OptionsColumn.AllowEdit = false;
            this.colOdemeTipi.StatusBarAciklama = null;
            this.colOdemeTipi.StatusBarKisayol = null;
            this.colOdemeTipi.StatusBarKisayolAciklama = null;
            this.colOdemeTipi.Visible = true;
            this.colOdemeTipi.VisibleIndex = 0;
            this.colOdemeTipi.Width = 70;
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
            this.colCariAdi.Width = 170;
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
            this.colBelgeNo.Width = 100;
            //
            // colTakipNo
            //
            this.colTakipNo.Caption = "Takip No";
            this.colTakipNo.FieldName = "TakipNo";
            this.colTakipNo.Name = "colTakipNo";
            this.colTakipNo.OptionsColumn.AllowEdit = false;
            this.colTakipNo.StatusBarAciklama = null;
            this.colTakipNo.StatusBarKisayol = null;
            this.colTakipNo.StatusBarKisayolAciklama = null;
            this.colTakipNo.Visible = true;
            this.colTakipNo.VisibleIndex = 3;
            this.colTakipNo.Width = 90;
            //
            // colGirisTarihi
            //
            this.colGirisTarihi.Caption = "Giriş Tarihi";
            this.colGirisTarihi.DisplayFormat.FormatString = "d";
            this.colGirisTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colGirisTarihi.FieldName = "GirisTarihi";
            this.colGirisTarihi.Name = "colGirisTarihi";
            this.colGirisTarihi.OptionsColumn.AllowEdit = false;
            this.colGirisTarihi.StatusBarAciklama = null;
            this.colGirisTarihi.StatusBarKisayol = null;
            this.colGirisTarihi.StatusBarKisayolAciklama = null;
            this.colGirisTarihi.Visible = true;
            this.colGirisTarihi.VisibleIndex = 4;
            this.colGirisTarihi.Width = 90;
            //
            // colVade
            //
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
            this.colVade.VisibleIndex = 5;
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
            this.colTutar.VisibleIndex = 6;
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
            this.colTahsil.VisibleIndex = 7;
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
            this.colTahsilde.VisibleIndex = 8;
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
            this.colKalan.VisibleIndex = 9;
            this.colKalan.Width = 110;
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
            // colBankaAdi
            //
            this.colBankaAdi.Caption = "Banka";
            this.colBankaAdi.FieldName = "BankaAdi";
            this.colBankaAdi.Name = "colBankaAdi";
            this.colBankaAdi.OptionsColumn.AllowEdit = false;
            this.colBankaAdi.StatusBarAciklama = null;
            this.colBankaAdi.StatusBarKisayol = null;
            this.colBankaAdi.StatusBarKisayolAciklama = null;
            this.colBankaAdi.Visible = true;
            this.colBankaAdi.VisibleIndex = 11;
            this.colBankaAdi.Width = 120;
            //
            // colSonIslemYeri
            //
            this.colSonIslemYeri.Caption = "Son İşlem Yeri";
            this.colSonIslemYeri.FieldName = "SonIslemYeri";
            this.colSonIslemYeri.Name = "colSonIslemYeri";
            this.colSonIslemYeri.OptionsColumn.AllowEdit = false;
            this.colSonIslemYeri.StatusBarAciklama = null;
            this.colSonIslemYeri.StatusBarKisayol = null;
            this.colSonIslemYeri.StatusBarKisayolAciklama = null;
            this.colSonIslemYeri.Visible = true;
            this.colSonIslemYeri.VisibleIndex = 12;
            this.colSonIslemYeri.Width = 130;
            //
            // CekSenetPortfoyListForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1300, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "CekSenetPortfoyListForm";
            this.Text = "Çek / Senet Portföyü";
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
        private UserControls.Grid.MyGridColumn colOdemeTipi;
        private UserControls.Grid.MyGridColumn colCariAdi;
        private UserControls.Grid.MyGridColumn colBelgeNo;
        private UserControls.Grid.MyGridColumn colTakipNo;
        private UserControls.Grid.MyGridColumn colGirisTarihi;
        private UserControls.Grid.MyGridColumn colVade;
        private UserControls.Grid.MyGridColumn colTutar;
        private UserControls.Grid.MyGridColumn colTahsil;
        private UserControls.Grid.MyGridColumn colTahsilde;
        private UserControls.Grid.MyGridColumn colKalan;
        private UserControls.Grid.MyGridColumn colBelgeDurumu;
        private UserControls.Grid.MyGridColumn colBankaAdi;
        private UserControls.Grid.MyGridColumn colSonIslemYeri;
    }
}
