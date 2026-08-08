namespace ToptanSatisTakip.UI.Win.Forms.EFaturaForms
{
    partial class EFaturaListForm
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
            this.colBelgeTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colDurum = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colGonderimTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colUuid = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colEttnNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colHataMesaji = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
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
            this.ribbonControl.Size = new System.Drawing.Size(1250, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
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
            this.colBelgeTuru,
            this.colDurum,
            this.colGonderimTarihi,
            this.colUuid,
            this.colEttnNo,
            this.colHataMesaji});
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
            this.tablo.ViewCaption = "e-Belge Gönderim Kayıtları";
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
            this.colCariAdi.Width = 170;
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
            this.colBelgeTuru.VisibleIndex = 3;
            this.colBelgeTuru.Width = 100;
            //
            // colDurum
            //
            this.colDurum.Caption = "Durum";
            this.colDurum.FieldName = "Durum";
            this.colDurum.Name = "colDurum";
            this.colDurum.OptionsColumn.AllowEdit = false;
            this.colDurum.StatusBarAciklama = null;
            this.colDurum.StatusBarKisayol = null;
            this.colDurum.StatusBarKisayolAciklama = null;
            this.colDurum.Visible = true;
            this.colDurum.VisibleIndex = 4;
            this.colDurum.Width = 100;
            //
            // colGonderimTarihi
            //
            this.colGonderimTarihi.Caption = "Gönderim Tarihi";
            this.colGonderimTarihi.DisplayFormat.FormatString = "g";
            this.colGonderimTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colGonderimTarihi.FieldName = "GonderimTarihi";
            this.colGonderimTarihi.Name = "colGonderimTarihi";
            this.colGonderimTarihi.OptionsColumn.AllowEdit = false;
            this.colGonderimTarihi.StatusBarAciklama = null;
            this.colGonderimTarihi.StatusBarKisayol = null;
            this.colGonderimTarihi.StatusBarKisayolAciklama = null;
            this.colGonderimTarihi.Visible = true;
            this.colGonderimTarihi.VisibleIndex = 5;
            this.colGonderimTarihi.Width = 130;
            //
            // colUuid
            //
            this.colUuid.Caption = "UUID";
            this.colUuid.FieldName = "Uuid";
            this.colUuid.Name = "colUuid";
            this.colUuid.OptionsColumn.AllowEdit = false;
            this.colUuid.StatusBarAciklama = null;
            this.colUuid.StatusBarKisayol = null;
            this.colUuid.StatusBarKisayolAciklama = null;
            this.colUuid.Visible = true;
            this.colUuid.VisibleIndex = 6;
            this.colUuid.Width = 140;
            //
            // colEttnNo
            //
            this.colEttnNo.Caption = "Referans No";
            this.colEttnNo.FieldName = "EttnNo";
            this.colEttnNo.Name = "colEttnNo";
            this.colEttnNo.OptionsColumn.AllowEdit = false;
            this.colEttnNo.StatusBarAciklama = null;
            this.colEttnNo.StatusBarKisayol = null;
            this.colEttnNo.StatusBarKisayolAciklama = null;
            this.colEttnNo.Visible = true;
            this.colEttnNo.VisibleIndex = 7;
            this.colEttnNo.Width = 110;
            //
            // colHataMesaji
            //
            this.colHataMesaji.Caption = "Hata Mesajı";
            this.colHataMesaji.FieldName = "HataMesaji";
            this.colHataMesaji.Name = "colHataMesaji";
            this.colHataMesaji.OptionsColumn.AllowEdit = false;
            this.colHataMesaji.StatusBarAciklama = null;
            this.colHataMesaji.StatusBarKisayol = null;
            this.colHataMesaji.StatusBarKisayolAciklama = null;
            this.colHataMesaji.Visible = true;
            this.colHataMesaji.VisibleIndex = 8;
            this.colHataMesaji.Width = 260;
            //
            // EFaturaListForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "EFaturaListForm";
            this.Text = "e-Belge Gönderim Kayıtları";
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
        private UserControls.Grid.MyGridColumn colBelgeTuru;
        private UserControls.Grid.MyGridColumn colDurum;
        private UserControls.Grid.MyGridColumn colGonderimTarihi;
        private UserControls.Grid.MyGridColumn colUuid;
        private UserControls.Grid.MyGridColumn colEttnNo;
        private UserControls.Grid.MyGridColumn colHataMesaji;
    }
}
