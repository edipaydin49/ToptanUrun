namespace ToptanSatisTakip.UI.Win.Forms.MasrafHareketiForms
{
    partial class MasrafHareketiListForm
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
            this.colTarih = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMasrafMerkeziAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMasrafTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colPlasiyerAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colHesapTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colHesapAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTutar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSubeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAciklama = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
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
            this.ribbonControl.Size = new System.Drawing.Size(1150, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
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
            this.colKod,
            this.colTarih,
            this.colMasrafMerkeziAdi,
            this.colMasrafTuru,
            this.colPlasiyerAdi,
            this.colHesapTuru,
            this.colHesapAdi,
            this.colTutar,
            this.colSubeAdi,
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
            this.tablo.ViewCaption = "Masraf Girişleri";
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
            this.colKod.Caption = "Masraf No";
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
            // colTarih
            //
            this.colTarih.Caption = "Tarih";
            this.colTarih.DisplayFormat.FormatString = "d";
            this.colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colTarih.FieldName = "Tarih";
            this.colTarih.Name = "colTarih";
            this.colTarih.OptionsColumn.AllowEdit = false;
            this.colTarih.StatusBarAciklama = null;
            this.colTarih.StatusBarKisayol = null;
            this.colTarih.StatusBarKisayolAciklama = null;
            this.colTarih.Visible = true;
            this.colTarih.VisibleIndex = 1;
            this.colTarih.Width = 90;
            //
            // colMasrafMerkeziAdi
            //
            this.colMasrafMerkeziAdi.Caption = "Masraf Merkezi";
            this.colMasrafMerkeziAdi.FieldName = "MasrafMerkeziAdi";
            this.colMasrafMerkeziAdi.Name = "colMasrafMerkeziAdi";
            this.colMasrafMerkeziAdi.OptionsColumn.AllowEdit = false;
            this.colMasrafMerkeziAdi.StatusBarAciklama = null;
            this.colMasrafMerkeziAdi.StatusBarKisayol = null;
            this.colMasrafMerkeziAdi.StatusBarKisayolAciklama = null;
            this.colMasrafMerkeziAdi.Visible = true;
            this.colMasrafMerkeziAdi.VisibleIndex = 2;
            this.colMasrafMerkeziAdi.Width = 140;
            //
            // colMasrafTuru
            //
            this.colMasrafTuru.Caption = "Masraf Türü";
            this.colMasrafTuru.FieldName = "MasrafTuru";
            this.colMasrafTuru.Name = "colMasrafTuru";
            this.colMasrafTuru.OptionsColumn.AllowEdit = false;
            this.colMasrafTuru.StatusBarAciklama = null;
            this.colMasrafTuru.StatusBarKisayol = null;
            this.colMasrafTuru.StatusBarKisayolAciklama = null;
            this.colMasrafTuru.Visible = true;
            this.colMasrafTuru.VisibleIndex = 3;
            this.colMasrafTuru.Width = 110;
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
            this.colPlasiyerAdi.Width = 140;
            //
            // colHesapTuru
            //
            this.colHesapTuru.Caption = "Hesap Türü";
            this.colHesapTuru.FieldName = "HesapTuru";
            this.colHesapTuru.Name = "colHesapTuru";
            this.colHesapTuru.OptionsColumn.AllowEdit = false;
            this.colHesapTuru.StatusBarAciklama = null;
            this.colHesapTuru.StatusBarKisayol = null;
            this.colHesapTuru.StatusBarKisayolAciklama = null;
            this.colHesapTuru.Visible = true;
            this.colHesapTuru.VisibleIndex = 5;
            this.colHesapTuru.Width = 90;
            //
            // colHesapAdi
            //
            this.colHesapAdi.Caption = "Hesap";
            this.colHesapAdi.FieldName = "HesapAdi";
            this.colHesapAdi.Name = "colHesapAdi";
            this.colHesapAdi.OptionsColumn.AllowEdit = false;
            this.colHesapAdi.StatusBarAciklama = null;
            this.colHesapAdi.StatusBarKisayol = null;
            this.colHesapAdi.StatusBarKisayolAciklama = null;
            this.colHesapAdi.Visible = true;
            this.colHesapAdi.VisibleIndex = 6;
            this.colHesapAdi.Width = 140;
            //
            // colTutar
            //
            this.colTutar.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.colTutar.AppearanceCell.Options.UseFont = true;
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
            this.colTutar.VisibleIndex = 7;
            this.colTutar.Width = 110;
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
            this.colSubeAdi.VisibleIndex = 8;
            this.colSubeAdi.Width = 110;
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
            this.colAciklama.VisibleIndex = 9;
            this.colAciklama.Width = 200;
            //
            // MasrafHareketiListForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "MasrafHareketiListForm";
            this.Text = "Masraf Girişleri";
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
        private UserControls.Grid.MyGridColumn colTarih;
        private UserControls.Grid.MyGridColumn colMasrafMerkeziAdi;
        private UserControls.Grid.MyGridColumn colMasrafTuru;
        private UserControls.Grid.MyGridColumn colPlasiyerAdi;
        private UserControls.Grid.MyGridColumn colHesapTuru;
        private UserControls.Grid.MyGridColumn colHesapAdi;
        private UserControls.Grid.MyGridColumn colTutar;
        private UserControls.Grid.MyGridColumn colSubeAdi;
        private UserControls.Grid.MyGridColumn colAciklama;
    }
}
