namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.MuhasebeFisiEditFormTable
{
    partial class MuhasebeFisKalemleriTable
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grid = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridControl();
            this.tablo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridView();
            this.colHesapKodu = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colHesapAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBorcTutari = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAlacakTutari = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colCariAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAciklama = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.SuspendLayout();
            //
            // insUptNavigator
            //
            this.insUptNavigator.Location = new System.Drawing.Point(0, 265);
            this.insUptNavigator.Size = new System.Drawing.Size(700, 24);
            //
            // grid
            //
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 0);
            this.grid.MainView = this.tablo;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(700, 265);
            this.grid.TabIndex = 1;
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
            this.colHesapKodu,
            this.colHesapAdi,
            this.colBorcTutari,
            this.colAlacakTutari,
            this.colCariAdi,
            this.colAciklama});
            this.tablo.GridControl = this.grid;
            this.tablo.Name = "tablo";
            this.tablo.OptionsBehavior.Editable = false;
            this.tablo.OptionsMenu.EnableColumnMenu = false;
            this.tablo.OptionsMenu.EnableFooterMenu = false;
            this.tablo.OptionsMenu.EnableGroupPanelMenu = false;
            this.tablo.OptionsPrint.AutoWidth = false;
            this.tablo.OptionsPrint.PrintFooter = false;
            this.tablo.OptionsPrint.PrintGroupFooter = false;
            this.tablo.OptionsView.ColumnAutoWidth = false;
            this.tablo.OptionsView.HeaderFilterButtonShowMode = DevExpress.XtraEditors.Controls.FilterButtonShowMode.Button;
            this.tablo.OptionsView.RowAutoHeight = false;
            this.tablo.OptionsView.ShowAutoFilterRow = false;
            this.tablo.OptionsView.ShowFooter = true;
            this.tablo.OptionsView.ShowGroupPanel = false;
            this.tablo.OptionsView.ShowViewCaption = true;
            this.tablo.StatusBarAciklama = "Fiş Kalemleri (salt okunur)";
            this.tablo.StatusBarKisayol = null;
            this.tablo.StatusBarKisayolAciklama = null;
            this.tablo.ViewCaption = "Fiş Kalemleri";
            //
            // colHesapKodu
            //
            this.colHesapKodu.Caption = "Hesap Kodu";
            this.colHesapKodu.FieldName = "HesapKodu";
            this.colHesapKodu.Name = "colHesapKodu";
            this.colHesapKodu.OptionsColumn.AllowEdit = false;
            this.colHesapKodu.StatusBarAciklama = null;
            this.colHesapKodu.StatusBarKisayol = null;
            this.colHesapKodu.StatusBarKisayolAciklama = null;
            this.colHesapKodu.Visible = true;
            this.colHesapKodu.VisibleIndex = 0;
            this.colHesapKodu.Width = 90;
            //
            // colHesapAdi
            //
            this.colHesapAdi.Caption = "Hesap Adı";
            this.colHesapAdi.FieldName = "HesapAdi";
            this.colHesapAdi.Name = "colHesapAdi";
            this.colHesapAdi.OptionsColumn.AllowEdit = false;
            this.colHesapAdi.StatusBarAciklama = null;
            this.colHesapAdi.StatusBarKisayol = null;
            this.colHesapAdi.StatusBarKisayolAciklama = null;
            this.colHesapAdi.Visible = true;
            this.colHesapAdi.VisibleIndex = 1;
            this.colHesapAdi.Width = 220;
            //
            // colBorcTutari
            //
            this.colBorcTutari.Caption = "Borç";
            this.colBorcTutari.DisplayFormat.FormatString = "n2";
            this.colBorcTutari.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colBorcTutari.FieldName = "BorcTutari";
            this.colBorcTutari.Name = "colBorcTutari";
            this.colBorcTutari.OptionsColumn.AllowEdit = false;
            this.colBorcTutari.StatusBarAciklama = null;
            this.colBorcTutari.StatusBarKisayol = null;
            this.colBorcTutari.StatusBarKisayolAciklama = null;
            this.colBorcTutari.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "BorcTutari", "{0:n2}")});
            this.colBorcTutari.Visible = true;
            this.colBorcTutari.VisibleIndex = 2;
            this.colBorcTutari.Width = 110;
            //
            // colAlacakTutari
            //
            this.colAlacakTutari.Caption = "Alacak";
            this.colAlacakTutari.DisplayFormat.FormatString = "n2";
            this.colAlacakTutari.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colAlacakTutari.FieldName = "AlacakTutari";
            this.colAlacakTutari.Name = "colAlacakTutari";
            this.colAlacakTutari.OptionsColumn.AllowEdit = false;
            this.colAlacakTutari.StatusBarAciklama = null;
            this.colAlacakTutari.StatusBarKisayol = null;
            this.colAlacakTutari.StatusBarKisayolAciklama = null;
            this.colAlacakTutari.Summary.AddRange(new DevExpress.XtraGrid.GridColumnSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "AlacakTutari", "{0:n2}")});
            this.colAlacakTutari.Visible = true;
            this.colAlacakTutari.VisibleIndex = 3;
            this.colAlacakTutari.Width = 110;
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
            this.colCariAdi.VisibleIndex = 4;
            this.colCariAdi.Width = 160;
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
            this.colAciklama.VisibleIndex = 5;
            this.colAciklama.Width = 200;
            //
            // MuhasebeFisKalemleriTable
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grid);
            this.Name = "MuhasebeFisKalemleriTable";
            this.Size = new System.Drawing.Size(700, 289);
            this.Controls.SetChildIndex(this.insUptNavigator, 0);
            this.Controls.SetChildIndex(this.grid, 0);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Grid.MyGridControl grid;
        private Grid.MyGridView tablo;
        private Grid.MyGridColumn colHesapKodu;
        private Grid.MyGridColumn colHesapAdi;
        private Grid.MyGridColumn colBorcTutari;
        private Grid.MyGridColumn colAlacakTutari;
        private Grid.MyGridColumn colCariAdi;
        private Grid.MyGridColumn colAciklama;
    }
}
