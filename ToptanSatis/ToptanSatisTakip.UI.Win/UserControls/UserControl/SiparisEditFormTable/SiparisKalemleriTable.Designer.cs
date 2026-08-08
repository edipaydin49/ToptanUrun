namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.SiparisEditFormTable
{
    partial class SiparisKalemleriTable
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
            this.colStokId = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colStokAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBirimAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMiktar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBirimFiyat = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colIndirimOrani = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKdvOrani = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSatirToplami = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.repositoryStok = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.repositoryItemCalcEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.repositoryItemSpinEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).BeginInit();
            this.SuspendLayout();
            //
            // insUptNavigator
            //
            this.insUptNavigator.Location = new System.Drawing.Point(0, 265);
            this.insUptNavigator.Size = new System.Drawing.Size(760, 24);
            //
            // grid
            //
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 0);
            this.grid.MainView = this.tablo;
            this.grid.Name = "grid";
            this.grid.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryStok,
            this.repositoryItemCalcEdit1,
            this.repositoryItemSpinEdit1});
            this.grid.Size = new System.Drawing.Size(760, 265);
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
            this.colStokId,
            this.colStokAdi,
            this.colBirimAdi,
            this.colMiktar,
            this.colBirimFiyat,
            this.colIndirimOrani,
            this.colKdvOrani,
            this.colSatirToplami});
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
            this.tablo.OptionsView.ShowAutoFilterRow = false;
            this.tablo.OptionsView.ShowGroupPanel = false;
            this.tablo.OptionsView.ShowViewCaption = true;
            this.tablo.StatusBarAciklama = "Sipariş Kalemleri";
            this.tablo.StatusBarKisayol = "Shift + Insert";
            this.tablo.StatusBarKisayolAciklama = "Kalem Ekle";
            this.tablo.ViewCaption = "Sipariş Kalemleri";
            //
            // colStokId
            //
            this.colStokId.Caption = "StokId";
            this.colStokId.FieldName = "StokId";
            this.colStokId.Name = "colStokId";
            this.colStokId.OptionsColumn.ShowInCustomizationForm = false;
            this.colStokId.Visible = false;
            //
            // colStokAdi
            //
            this.colStokAdi.Caption = "Stok";
            this.colStokAdi.ColumnEdit = this.repositoryStok;
            this.colStokAdi.FieldName = "StokAdi";
            this.colStokAdi.Name = "colStokAdi";
            this.colStokAdi.OptionsColumn.AllowEdit = true;
            this.colStokAdi.StatusBarAciklama = null;
            this.colStokAdi.StatusBarKisayol = null;
            this.colStokAdi.StatusBarKisayolAciklama = null;
            this.colStokAdi.Visible = true;
            this.colStokAdi.VisibleIndex = 0;
            this.colStokAdi.Width = 220;
            //
            // colBirimAdi
            //
            this.colBirimAdi.Caption = "Birim";
            this.colBirimAdi.FieldName = "BirimAdi";
            this.colBirimAdi.Name = "colBirimAdi";
            this.colBirimAdi.OptionsColumn.AllowEdit = false;
            this.colBirimAdi.StatusBarAciklama = null;
            this.colBirimAdi.StatusBarKisayol = null;
            this.colBirimAdi.StatusBarKisayolAciklama = null;
            this.colBirimAdi.Visible = true;
            this.colBirimAdi.VisibleIndex = 1;
            this.colBirimAdi.Width = 90;
            //
            // colMiktar
            //
            this.colMiktar.Caption = "Miktar";
            this.colMiktar.ColumnEdit = this.repositoryItemCalcEdit1;
            this.colMiktar.FieldName = "Miktar";
            this.colMiktar.Name = "colMiktar";
            this.colMiktar.OptionsColumn.AllowEdit = true;
            this.colMiktar.StatusBarAciklama = null;
            this.colMiktar.StatusBarKisayol = null;
            this.colMiktar.StatusBarKisayolAciklama = null;
            this.colMiktar.Visible = true;
            this.colMiktar.VisibleIndex = 2;
            this.colMiktar.Width = 90;
            //
            // colBirimFiyat
            //
            this.colBirimFiyat.Caption = "Birim Fiyat";
            this.colBirimFiyat.ColumnEdit = this.repositoryItemCalcEdit1;
            this.colBirimFiyat.FieldName = "BirimFiyat";
            this.colBirimFiyat.Name = "colBirimFiyat";
            this.colBirimFiyat.OptionsColumn.AllowEdit = true;
            this.colBirimFiyat.StatusBarAciklama = null;
            this.colBirimFiyat.StatusBarKisayol = null;
            this.colBirimFiyat.StatusBarKisayolAciklama = null;
            this.colBirimFiyat.Visible = true;
            this.colBirimFiyat.VisibleIndex = 3;
            this.colBirimFiyat.Width = 100;
            //
            // colIndirimOrani
            //
            this.colIndirimOrani.Caption = "İndirim %";
            this.colIndirimOrani.ColumnEdit = this.repositoryItemCalcEdit1;
            this.colIndirimOrani.FieldName = "IndirimOrani";
            this.colIndirimOrani.Name = "colIndirimOrani";
            this.colIndirimOrani.OptionsColumn.AllowEdit = true;
            this.colIndirimOrani.StatusBarAciklama = null;
            this.colIndirimOrani.StatusBarKisayol = null;
            this.colIndirimOrani.StatusBarKisayolAciklama = null;
            this.colIndirimOrani.Visible = true;
            this.colIndirimOrani.VisibleIndex = 4;
            this.colIndirimOrani.Width = 80;
            //
            // colKdvOrani
            //
            this.colKdvOrani.Caption = "KDV %";
            this.colKdvOrani.ColumnEdit = this.repositoryItemSpinEdit1;
            this.colKdvOrani.FieldName = "KdvOrani";
            this.colKdvOrani.Name = "colKdvOrani";
            this.colKdvOrani.OptionsColumn.AllowEdit = true;
            this.colKdvOrani.StatusBarAciklama = null;
            this.colKdvOrani.StatusBarKisayol = null;
            this.colKdvOrani.StatusBarKisayolAciklama = null;
            this.colKdvOrani.Visible = true;
            this.colKdvOrani.VisibleIndex = 5;
            this.colKdvOrani.Width = 70;
            //
            // colSatirToplami
            //
            this.colSatirToplami.Caption = "Satır Toplamı";
            this.colSatirToplami.DisplayFormat.FormatString = "n2";
            this.colSatirToplami.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSatirToplami.FieldName = "SatirToplami";
            this.colSatirToplami.Name = "colSatirToplami";
            this.colSatirToplami.OptionsColumn.AllowEdit = false;
            this.colSatirToplami.StatusBarAciklama = null;
            this.colSatirToplami.StatusBarKisayol = null;
            this.colSatirToplami.StatusBarKisayolAciklama = null;
            this.colSatirToplami.Visible = true;
            this.colSatirToplami.VisibleIndex = 6;
            this.colSatirToplami.Width = 110;
            //
            // repositoryStok
            //
            this.repositoryStok.AutoHeight = false;
            this.repositoryStok.Name = "repositoryStok";
            this.repositoryStok.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            //
            // repositoryItemCalcEdit1
            //
            this.repositoryItemCalcEdit1.AutoHeight = false;
            this.repositoryItemCalcEdit1.DisplayFormat.FormatString = "n2";
            this.repositoryItemCalcEdit1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repositoryItemCalcEdit1.EditFormat.FormatString = "n2";
            this.repositoryItemCalcEdit1.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repositoryItemCalcEdit1.Name = "repositoryItemCalcEdit1";
            //
            // repositoryItemSpinEdit1
            //
            this.repositoryItemSpinEdit1.AutoHeight = false;
            this.repositoryItemSpinEdit1.MaxValue = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.repositoryItemSpinEdit1.Name = "repositoryItemSpinEdit1";
            //
            // SiparisKalemleriTable
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grid);
            this.Name = "SiparisKalemleriTable";
            this.Size = new System.Drawing.Size(760, 289);
            this.Controls.SetChildIndex(this.insUptNavigator, 0);
            this.Controls.SetChildIndex(this.grid, 0);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Grid.MyGridControl grid;
        private Grid.MyGridView tablo;
        private Grid.MyGridColumn colStokId;
        private Grid.MyGridColumn colStokAdi;
        private Grid.MyGridColumn colBirimAdi;
        private Grid.MyGridColumn colMiktar;
        private Grid.MyGridColumn colBirimFiyat;
        private Grid.MyGridColumn colIndirimOrani;
        private Grid.MyGridColumn colKdvOrani;
        private Grid.MyGridColumn colSatirToplami;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryStok;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit1;
    }
}
