namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.IndirimEditFormTable
{
    partial class IndirimUrunBilgileriTable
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
            this.colStokAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colUrunGrubuAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colUrunKategorisiAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.SuspendLayout();
            //
            // insUptNavigator
            //
            this.insUptNavigator.Location = new System.Drawing.Point(0, 265);
            this.insUptNavigator.Size = new System.Drawing.Size(618, 24);
            //
            // grid
            //
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 0);
            this.grid.MainView = this.tablo;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(618, 265);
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
            this.colStokAdi,
            this.colUrunGrubuAdi,
            this.colUrunKategorisiAdi});
            this.tablo.GridControl = this.grid;
            this.tablo.Name = "tablo";
            this.tablo.OptionsBehavior.Editable = false;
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
            this.tablo.StatusBarAciklama = "İndirim Kapsamı Satırları";
            this.tablo.StatusBarKisayol = "Shift + Insert";
            this.tablo.StatusBarKisayolAciklama = "Kapsam Satırı Ekle";
            this.tablo.ViewCaption = "İndirim Kapsamı (Stok / Ürün Grubu / Ürün Kategorisi)";
            //
            // colStokAdi
            //
            this.colStokAdi.Caption = "Stok";
            this.colStokAdi.FieldName = "StokAdi";
            this.colStokAdi.Name = "colStokAdi";
            this.colStokAdi.OptionsColumn.AllowEdit = false;
            this.colStokAdi.OptionsFilter.AllowAutoFilter = false;
            this.colStokAdi.OptionsFilter.AllowFilter = false;
            this.colStokAdi.StatusBarAciklama = null;
            this.colStokAdi.StatusBarKisayol = null;
            this.colStokAdi.StatusBarKisayolAciklama = null;
            this.colStokAdi.Visible = true;
            this.colStokAdi.VisibleIndex = 0;
            this.colStokAdi.Width = 220;
            //
            // colUrunGrubuAdi
            //
            this.colUrunGrubuAdi.Caption = "Ürün Grubu";
            this.colUrunGrubuAdi.FieldName = "UrunGrubuAdi";
            this.colUrunGrubuAdi.Name = "colUrunGrubuAdi";
            this.colUrunGrubuAdi.OptionsColumn.AllowEdit = false;
            this.colUrunGrubuAdi.OptionsFilter.AllowAutoFilter = false;
            this.colUrunGrubuAdi.OptionsFilter.AllowFilter = false;
            this.colUrunGrubuAdi.StatusBarAciklama = null;
            this.colUrunGrubuAdi.StatusBarKisayol = null;
            this.colUrunGrubuAdi.StatusBarKisayolAciklama = null;
            this.colUrunGrubuAdi.Visible = true;
            this.colUrunGrubuAdi.VisibleIndex = 1;
            this.colUrunGrubuAdi.Width = 220;
            //
            // colUrunKategorisiAdi
            //
            this.colUrunKategorisiAdi.Caption = "Ürün Kategorisi";
            this.colUrunKategorisiAdi.FieldName = "UrunKategorisiAdi";
            this.colUrunKategorisiAdi.Name = "colUrunKategorisiAdi";
            this.colUrunKategorisiAdi.OptionsColumn.AllowEdit = false;
            this.colUrunKategorisiAdi.OptionsFilter.AllowAutoFilter = false;
            this.colUrunKategorisiAdi.OptionsFilter.AllowFilter = false;
            this.colUrunKategorisiAdi.StatusBarAciklama = null;
            this.colUrunKategorisiAdi.StatusBarKisayol = null;
            this.colUrunKategorisiAdi.StatusBarKisayolAciklama = null;
            this.colUrunKategorisiAdi.Visible = true;
            this.colUrunKategorisiAdi.VisibleIndex = 2;
            this.colUrunKategorisiAdi.Width = 220;
            //
            // IndirimUrunBilgileriTable
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grid);
            this.Name = "IndirimUrunBilgileriTable";
            this.Size = new System.Drawing.Size(618, 289);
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
        private Grid.MyGridColumn colStokAdi;
        private Grid.MyGridColumn colUrunGrubuAdi;
        private Grid.MyGridColumn colUrunKategorisiAdi;
    }
}
