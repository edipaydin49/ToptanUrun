namespace ToptanSatisTakip.UI.Win.Forms.MuhasebeFisiForms
{
    partial class MuhasebeFisiListForm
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
            this.colFisTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colFisTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKaynakBelgeNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSubeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKullaniciAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colToplamBorc = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colToplamAlacak = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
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
            this.colFisTuru,
            this.colFisTarihi,
            this.colKaynakBelgeNo,
            this.colSubeAdi,
            this.colKullaniciAdi,
            this.colToplamBorc,
            this.colToplamAlacak,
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
            this.tablo.ViewCaption = "Muhasebe Fişleri";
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
            this.colKod.Caption = "Fiş No";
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
            // colFisTuru
            //
            this.colFisTuru.Caption = "Fiş Türü";
            this.colFisTuru.FieldName = "FisTuru";
            this.colFisTuru.Name = "colFisTuru";
            this.colFisTuru.OptionsColumn.AllowEdit = false;
            this.colFisTuru.StatusBarAciklama = null;
            this.colFisTuru.StatusBarKisayol = null;
            this.colFisTuru.StatusBarKisayolAciklama = null;
            this.colFisTuru.Visible = true;
            this.colFisTuru.VisibleIndex = 1;
            this.colFisTuru.Width = 150;
            //
            // colFisTarihi
            //
            this.colFisTarihi.Caption = "Fiş Tarihi";
            this.colFisTarihi.DisplayFormat.FormatString = "d";
            this.colFisTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colFisTarihi.FieldName = "FisTarihi";
            this.colFisTarihi.Name = "colFisTarihi";
            this.colFisTarihi.OptionsColumn.AllowEdit = false;
            this.colFisTarihi.StatusBarAciklama = null;
            this.colFisTarihi.StatusBarKisayol = null;
            this.colFisTarihi.StatusBarKisayolAciklama = null;
            this.colFisTarihi.Visible = true;
            this.colFisTarihi.VisibleIndex = 2;
            this.colFisTarihi.Width = 100;
            //
            // colKaynakBelgeNo
            //
            this.colKaynakBelgeNo.Caption = "Kaynak Belge No";
            this.colKaynakBelgeNo.FieldName = "KaynakBelgeNo";
            this.colKaynakBelgeNo.Name = "colKaynakBelgeNo";
            this.colKaynakBelgeNo.OptionsColumn.AllowEdit = false;
            this.colKaynakBelgeNo.StatusBarAciklama = null;
            this.colKaynakBelgeNo.StatusBarKisayol = null;
            this.colKaynakBelgeNo.StatusBarKisayolAciklama = null;
            this.colKaynakBelgeNo.Visible = true;
            this.colKaynakBelgeNo.VisibleIndex = 3;
            this.colKaynakBelgeNo.Width = 130;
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
            this.colSubeAdi.VisibleIndex = 4;
            this.colSubeAdi.Width = 110;
            //
            // colKullaniciAdi
            //
            this.colKullaniciAdi.Caption = "Kullanıcı";
            this.colKullaniciAdi.FieldName = "KullaniciAdi";
            this.colKullaniciAdi.Name = "colKullaniciAdi";
            this.colKullaniciAdi.OptionsColumn.AllowEdit = false;
            this.colKullaniciAdi.StatusBarAciklama = null;
            this.colKullaniciAdi.StatusBarKisayol = null;
            this.colKullaniciAdi.StatusBarKisayolAciklama = null;
            this.colKullaniciAdi.Visible = true;
            this.colKullaniciAdi.VisibleIndex = 5;
            this.colKullaniciAdi.Width = 140;
            //
            // colToplamBorc
            //
            this.colToplamBorc.Caption = "Toplam Borç";
            this.colToplamBorc.DisplayFormat.FormatString = "n2";
            this.colToplamBorc.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colToplamBorc.FieldName = "ToplamBorc";
            this.colToplamBorc.Name = "colToplamBorc";
            this.colToplamBorc.OptionsColumn.AllowEdit = false;
            this.colToplamBorc.StatusBarAciklama = null;
            this.colToplamBorc.StatusBarKisayol = null;
            this.colToplamBorc.StatusBarKisayolAciklama = null;
            this.colToplamBorc.Visible = true;
            this.colToplamBorc.VisibleIndex = 6;
            this.colToplamBorc.Width = 110;
            //
            // colToplamAlacak
            //
            this.colToplamAlacak.Caption = "Toplam Alacak";
            this.colToplamAlacak.DisplayFormat.FormatString = "n2";
            this.colToplamAlacak.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colToplamAlacak.FieldName = "ToplamAlacak";
            this.colToplamAlacak.Name = "colToplamAlacak";
            this.colToplamAlacak.OptionsColumn.AllowEdit = false;
            this.colToplamAlacak.StatusBarAciklama = null;
            this.colToplamAlacak.StatusBarKisayol = null;
            this.colToplamAlacak.StatusBarKisayolAciklama = null;
            this.colToplamAlacak.Visible = true;
            this.colToplamAlacak.VisibleIndex = 7;
            this.colToplamAlacak.Width = 110;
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
            this.colAciklama.VisibleIndex = 8;
            this.colAciklama.Width = 220;
            //
            // MuhasebeFisiListForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 441);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "MuhasebeFisiListForm";
            this.Text = "Muhasebe Fişleri";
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
        private UserControls.Grid.MyGridColumn colFisTuru;
        private UserControls.Grid.MyGridColumn colFisTarihi;
        private UserControls.Grid.MyGridColumn colKaynakBelgeNo;
        private UserControls.Grid.MyGridColumn colSubeAdi;
        private UserControls.Grid.MyGridColumn colKullaniciAdi;
        private UserControls.Grid.MyGridColumn colToplamBorc;
        private UserControls.Grid.MyGridColumn colToplamAlacak;
        private UserControls.Grid.MyGridColumn colAciklama;
    }
}
