namespace ToptanSatisTakip.UI.Win.Forms.StokForms
{
    partial class StokListForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StokListForm));
            this.longNavigator = new ToptanSatisTakip.UI.Win.UserControls.Controls.Navigators.LongNavigator();
            this.grid = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridControl();
            this.tablo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridView();
            this.colId = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKod = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBarkod = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colStokAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colUrunGrubuAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMarkaAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBirimAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colUrunTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colPaketAdedi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colPaketlemeTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colCuvaldakiPaketAdedi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAlisFiyati = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSatisFiyati = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKdvSekli = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKdvOrani = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colOzelKod1Adi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colOzelKod2Adi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAciklama = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMevcutMiktar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.sagMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGonder
            // 
            this.btnGonder.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGonder.ImageOptions.Image")));
            this.btnGonder.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnGonder.ImageOptions.LargeImage")));
            // 
            // btnYeniMakbuz
            // 
            this.btnYeniMakbuz.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnYeniMakbuz.ImageOptions.Image")));
            this.btnYeniMakbuz.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("btnYeniMakbuz.ImageOptions.LargeImage")));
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
            this.ribbonControl.Size = new System.Drawing.Size(1316, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            // 
            // longNavigator
            // 
            this.longNavigator.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.longNavigator.Location = new System.Drawing.Point(0, 428);
            this.longNavigator.Name = "longNavigator";
            this.longNavigator.Size = new System.Drawing.Size(1316, 24);
            this.longNavigator.TabIndex = 2;
            // 
            // grid
            // 
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 135);
            this.grid.MainView = this.tablo;
            this.grid.MenuManager = this.ribbonControl;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(1316, 293);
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
            this.colBarkod,
            this.colStokAdi,
            this.colUrunGrubuAdi,
            this.colMarkaAdi,
            this.colBirimAdi,
            this.colUrunTuru,
            this.colPaketAdedi,
            this.colPaketlemeTuru,
            this.colCuvaldakiPaketAdedi,
            this.colAlisFiyati,
            this.colSatisFiyati,
            this.colKdvSekli,
            this.colKdvOrani,
            this.colOzelKod1Adi,
            this.colOzelKod2Adi,
            this.colAciklama,
            this.colMevcutMiktar});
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
            this.tablo.ViewCaption = "Stok Listesi";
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
            this.colKod.Caption = "Kod";
            this.colKod.FieldName = "Kod";
            this.colKod.Name = "colKod";
            this.colKod.OptionsColumn.AllowEdit = false;
            this.colKod.StatusBarAciklama = null;
            this.colKod.StatusBarKisayol = null;
            this.colKod.StatusBarKisayolAciklama = null;
            this.colKod.Visible = true;
            this.colKod.VisibleIndex = 0;
            // 
            // colBarkod
            // 
            this.colBarkod.Caption = "Barkod";
            this.colBarkod.FieldName = "Barkod";
            this.colBarkod.Name = "colBarkod";
            this.colBarkod.OptionsColumn.AllowEdit = false;
            this.colBarkod.StatusBarAciklama = null;
            this.colBarkod.StatusBarKisayol = null;
            this.colBarkod.StatusBarKisayolAciklama = null;
            this.colBarkod.Visible = true;
            this.colBarkod.VisibleIndex = 1;
            this.colBarkod.Width = 100;
            // 
            // colStokAdi
            // 
            this.colStokAdi.Caption = "Stok Adı";
            this.colStokAdi.FieldName = "StokAdi";
            this.colStokAdi.Name = "colStokAdi";
            this.colStokAdi.OptionsColumn.AllowEdit = false;
            this.colStokAdi.StatusBarAciklama = null;
            this.colStokAdi.StatusBarKisayol = null;
            this.colStokAdi.StatusBarKisayolAciklama = null;
            this.colStokAdi.Visible = true;
            this.colStokAdi.VisibleIndex = 2;
            this.colStokAdi.Width = 150;
            // 
            // colUrunGrubuAdi
            // 
            this.colUrunGrubuAdi.Caption = "Ürün Grubu Adı";
            this.colUrunGrubuAdi.FieldName = "UrunGrubuAdi";
            this.colUrunGrubuAdi.Name = "colUrunGrubuAdi";
            this.colUrunGrubuAdi.OptionsColumn.AllowEdit = false;
            this.colUrunGrubuAdi.StatusBarAciklama = null;
            this.colUrunGrubuAdi.StatusBarKisayol = null;
            this.colUrunGrubuAdi.StatusBarKisayolAciklama = null;
            this.colUrunGrubuAdi.Visible = true;
            this.colUrunGrubuAdi.VisibleIndex = 3;
            this.colUrunGrubuAdi.Width = 100;
            // 
            // colMarkaAdi
            // 
            this.colMarkaAdi.Caption = "Marka Adı";
            this.colMarkaAdi.FieldName = "MarkaAdi";
            this.colMarkaAdi.Name = "colMarkaAdi";
            this.colMarkaAdi.OptionsColumn.AllowEdit = false;
            this.colMarkaAdi.StatusBarAciklama = null;
            this.colMarkaAdi.StatusBarKisayol = null;
            this.colMarkaAdi.StatusBarKisayolAciklama = null;
            this.colMarkaAdi.Visible = true;
            this.colMarkaAdi.VisibleIndex = 4;
            this.colMarkaAdi.Width = 100;
            // 
            // colBirimAdi
            // 
            this.colBirimAdi.Caption = "Birim Adı";
            this.colBirimAdi.FieldName = "BirimAdi";
            this.colBirimAdi.Name = "colBirimAdi";
            this.colBirimAdi.OptionsColumn.AllowEdit = false;
            this.colBirimAdi.StatusBarAciklama = null;
            this.colBirimAdi.StatusBarKisayol = null;
            this.colBirimAdi.StatusBarKisayolAciklama = null;
            this.colBirimAdi.Visible = true;
            this.colBirimAdi.VisibleIndex = 5;
            this.colBirimAdi.Width = 100;
            // 
            // colUrunTuru
            // 
            this.colUrunTuru.Caption = "Ürün Türü";
            this.colUrunTuru.FieldName = "UrunTuru";
            this.colUrunTuru.Name = "colUrunTuru";
            this.colUrunTuru.OptionsColumn.AllowEdit = false;
            this.colUrunTuru.StatusBarAciklama = null;
            this.colUrunTuru.StatusBarKisayol = null;
            this.colUrunTuru.StatusBarKisayolAciklama = null;
            this.colUrunTuru.Visible = true;
            this.colUrunTuru.VisibleIndex = 6;
            this.colUrunTuru.Width = 100;
            // 
            // colPaketAdedi
            // 
            this.colPaketAdedi.Caption = "Paketleme Adedi";
            this.colPaketAdedi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPaketAdedi.FieldName = "PaketAdedi";
            this.colPaketAdedi.Name = "colPaketAdedi";
            this.colPaketAdedi.OptionsColumn.AllowEdit = false;
            this.colPaketAdedi.StatusBarAciklama = null;
            this.colPaketAdedi.StatusBarKisayol = null;
            this.colPaketAdedi.StatusBarKisayolAciklama = null;
            this.colPaketAdedi.Visible = true;
            this.colPaketAdedi.VisibleIndex = 8;
            this.colPaketAdedi.Width = 100;
            // 
            // colPaketlemeTuru
            // 
            this.colPaketlemeTuru.Caption = "Paketleme Türü";
            this.colPaketlemeTuru.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPaketlemeTuru.FieldName = "PaketlemeTuru";
            this.colPaketlemeTuru.Name = "colPaketlemeTuru";
            this.colPaketlemeTuru.OptionsColumn.AllowEdit = false;
            this.colPaketlemeTuru.StatusBarAciklama = null;
            this.colPaketlemeTuru.StatusBarKisayol = null;
            this.colPaketlemeTuru.StatusBarKisayolAciklama = null;
            this.colPaketlemeTuru.Visible = true;
            this.colPaketlemeTuru.VisibleIndex = 7;
            this.colPaketlemeTuru.Width = 100;
            // 
            // colCuvaldakiPaketAdedi
            // 
            this.colCuvaldakiPaketAdedi.Caption = "Çuvaldaki Paket Adedi";
            this.colCuvaldakiPaketAdedi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCuvaldakiPaketAdedi.FieldName = "CuvaldakiPaketAdedi";
            this.colCuvaldakiPaketAdedi.Name = "colCuvaldakiPaketAdedi";
            this.colCuvaldakiPaketAdedi.OptionsColumn.AllowEdit = false;
            this.colCuvaldakiPaketAdedi.StatusBarAciklama = null;
            this.colCuvaldakiPaketAdedi.StatusBarKisayol = null;
            this.colCuvaldakiPaketAdedi.StatusBarKisayolAciklama = null;
            this.colCuvaldakiPaketAdedi.Visible = true;
            this.colCuvaldakiPaketAdedi.VisibleIndex = 9;
            // 
            // colAlisFiyati
            // 
            this.colAlisFiyati.Caption = "Alış Fiyatı";
            this.colAlisFiyati.DisplayFormat.FormatString = "n2";
            this.colAlisFiyati.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colAlisFiyati.FieldName = "AlisFiyati";
            this.colAlisFiyati.Name = "colAlisFiyati";
            this.colAlisFiyati.OptionsColumn.AllowEdit = false;
            this.colAlisFiyati.StatusBarAciklama = null;
            this.colAlisFiyati.StatusBarKisayol = null;
            this.colAlisFiyati.StatusBarKisayolAciklama = null;
            this.colAlisFiyati.Visible = true;
            this.colAlisFiyati.VisibleIndex = 10;
            // 
            // colSatisFiyati
            // 
            this.colSatisFiyati.Caption = "Satış Fiyat";
            this.colSatisFiyati.DisplayFormat.FormatString = "n2";
            this.colSatisFiyati.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSatisFiyati.FieldName = "SatisFiyati";
            this.colSatisFiyati.Name = "colSatisFiyati";
            this.colSatisFiyati.OptionsColumn.AllowEdit = false;
            this.colSatisFiyati.StatusBarAciklama = null;
            this.colSatisFiyati.StatusBarKisayol = null;
            this.colSatisFiyati.StatusBarKisayolAciklama = null;
            this.colSatisFiyati.Visible = true;
            this.colSatisFiyati.VisibleIndex = 11;
            // 
            // colKdvSekli
            // 
            this.colKdvSekli.Caption = "KDV Şekli";
            this.colKdvSekli.FieldName = "KdvSekli";
            this.colKdvSekli.Name = "colKdvSekli";
            this.colKdvSekli.OptionsColumn.AllowEdit = false;
            this.colKdvSekli.StatusBarAciklama = null;
            this.colKdvSekli.StatusBarKisayol = null;
            this.colKdvSekli.StatusBarKisayolAciklama = null;
            this.colKdvSekli.Visible = true;
            this.colKdvSekli.VisibleIndex = 12;
            // 
            // colKdvOrani
            // 
            this.colKdvOrani.Caption = "KDV Oranı";
            this.colKdvOrani.DisplayFormat.FormatString = "n2";
            this.colKdvOrani.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colKdvOrani.FieldName = "KdvOrani";
            this.colKdvOrani.Name = "colKdvOrani";
            this.colKdvOrani.OptionsColumn.AllowEdit = false;
            this.colKdvOrani.StatusBarAciklama = null;
            this.colKdvOrani.StatusBarKisayol = null;
            this.colKdvOrani.StatusBarKisayolAciklama = null;
            this.colKdvOrani.Visible = true;
            this.colKdvOrani.VisibleIndex = 13;
            // 
            // colOzelKod1Adi
            // 
            this.colOzelKod1Adi.Caption = "Özel Kod - 1";
            this.colOzelKod1Adi.FieldName = "OzelKod1Adi";
            this.colOzelKod1Adi.Name = "colOzelKod1Adi";
            this.colOzelKod1Adi.OptionsColumn.AllowEdit = false;
            this.colOzelKod1Adi.StatusBarAciklama = null;
            this.colOzelKod1Adi.StatusBarKisayol = null;
            this.colOzelKod1Adi.StatusBarKisayolAciklama = null;
            this.colOzelKod1Adi.Visible = true;
            this.colOzelKod1Adi.VisibleIndex = 14;
            this.colOzelKod1Adi.Width = 100;
            // 
            // colOzelKod2Adi
            // 
            this.colOzelKod2Adi.Caption = "Özel Kod - 2";
            this.colOzelKod2Adi.FieldName = "OzelKod2Adi";
            this.colOzelKod2Adi.Name = "colOzelKod2Adi";
            this.colOzelKod2Adi.OptionsColumn.AllowEdit = false;
            this.colOzelKod2Adi.StatusBarAciklama = null;
            this.colOzelKod2Adi.StatusBarKisayol = null;
            this.colOzelKod2Adi.StatusBarKisayolAciklama = null;
            this.colOzelKod2Adi.Visible = true;
            this.colOzelKod2Adi.VisibleIndex = 15;
            this.colOzelKod2Adi.Width = 100;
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
            this.colAciklama.VisibleIndex = 16;
            this.colAciklama.Width = 250;
            //
            // colMevcutMiktar
            //
            this.colMevcutMiktar.AppearanceCell.Options.UseTextOptions = true;
            this.colMevcutMiktar.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colMevcutMiktar.Caption = "Mevcut Miktar";
            this.colMevcutMiktar.DisplayFormat.FormatString = "n2";
            this.colMevcutMiktar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colMevcutMiktar.FieldName = "MevcutMiktar";
            this.colMevcutMiktar.Name = "colMevcutMiktar";
            this.colMevcutMiktar.OptionsColumn.AllowEdit = false;
            this.colMevcutMiktar.StatusBarAciklama = null;
            this.colMevcutMiktar.StatusBarKisayol = null;
            this.colMevcutMiktar.StatusBarKisayolAciklama = null;
            this.colMevcutMiktar.Visible = true;
            this.colMevcutMiktar.VisibleIndex = 17;
            this.colMevcutMiktar.Width = 100;
            //
            // StokListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1316, 476);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.longNavigator);
            this.IconOptions.ShowIcon = false;
            this.Name = "StokListForm";
            this.Text = "StokListForm";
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
        private UserControls.Grid.MyGridColumn colBarkod;
        private UserControls.Grid.MyGridColumn colStokAdi;
        private UserControls.Grid.MyGridColumn colUrunGrubuAdi;
        private UserControls.Grid.MyGridColumn colMarkaAdi;
        private UserControls.Grid.MyGridColumn colBirimAdi;
        private UserControls.Grid.MyGridColumn colUrunTuru;
        private UserControls.Grid.MyGridColumn colPaketAdedi;
        private UserControls.Grid.MyGridColumn colPaketlemeTuru;
        private UserControls.Grid.MyGridColumn colCuvaldakiPaketAdedi;
        private UserControls.Grid.MyGridColumn colAlisFiyati;
        private UserControls.Grid.MyGridColumn colSatisFiyati;
        private UserControls.Grid.MyGridColumn colKdvSekli;
        private UserControls.Grid.MyGridColumn colKdvOrani;
        private UserControls.Grid.MyGridColumn colOzelKod1Adi;
        private UserControls.Grid.MyGridColumn colOzelKod2Adi;
        private UserControls.Grid.MyGridColumn colAciklama;
        private UserControls.Grid.MyGridColumn colMevcutMiktar;
    }
}