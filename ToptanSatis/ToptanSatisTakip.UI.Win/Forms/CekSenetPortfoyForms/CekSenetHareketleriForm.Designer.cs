namespace ToptanSatisTakip.UI.Win.Forms.CekSenetPortfoyForms
{
    partial class CekSenetHareketleriForm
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
            this.grid = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridControl();
            this.tablo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridView();
            this.colIslemTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBelgeDurumu = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colIslemOncesiTutar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colIslemTutari = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colMakbuzNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSubeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKullaniciAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnKapat = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // grid
            // 
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 0);
            this.grid.MainView = this.tablo;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(972, 369);
            this.grid.TabIndex = 0;
            this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.tablo});
            // 
            // tablo
            // 
            this.tablo.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Maroon;
            this.tablo.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.tablo.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.tablo.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.tablo.Appearance.ViewCaption.ForeColor = System.Drawing.Color.Maroon;
            this.tablo.Appearance.ViewCaption.Options.UseForeColor = true;
            this.tablo.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colIslemTarihi,
            this.colBelgeDurumu,
            this.colIslemOncesiTutar,
            this.colIslemTutari,
            this.colMakbuzNo,
            this.colSubeAdi,
            this.colKullaniciAdi});
            this.tablo.GridControl = this.grid;
            this.tablo.Name = "tablo";
            this.tablo.OptionsMenu.EnableColumnMenu = false;
            this.tablo.OptionsMenu.EnableFooterMenu = false;
            this.tablo.OptionsMenu.EnableGroupPanelMenu = false;
            this.tablo.OptionsPrint.AutoWidth = false;
            this.tablo.OptionsView.ColumnAutoWidth = false;
            this.tablo.OptionsView.ShowGroupPanel = false;
            this.tablo.OptionsView.ShowViewCaption = true;
            this.tablo.StatusBarAciklama = null;
            this.tablo.StatusBarKisayol = null;
            this.tablo.StatusBarKisayolAciklama = null;
            this.tablo.ViewCaption = "Belge Hareketleri";
            // 
            // colIslemTarihi
            // 
            this.colIslemTarihi.Caption = "İşlem Tarihi";
            this.colIslemTarihi.DisplayFormat.FormatString = "g";
            this.colIslemTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colIslemTarihi.FieldName = "IslemTarihi";
            this.colIslemTarihi.Name = "colIslemTarihi";
            this.colIslemTarihi.OptionsColumn.AllowEdit = false;
            this.colIslemTarihi.StatusBarAciklama = null;
            this.colIslemTarihi.StatusBarKisayol = null;
            this.colIslemTarihi.StatusBarKisayolAciklama = null;
            this.colIslemTarihi.Visible = true;
            this.colIslemTarihi.VisibleIndex = 0;
            this.colIslemTarihi.Width = 130;
            // 
            // colBelgeDurumu
            // 
            this.colBelgeDurumu.Caption = "Durum";
            this.colBelgeDurumu.FieldName = "BelgeDurumu";
            this.colBelgeDurumu.Name = "colBelgeDurumu";
            this.colBelgeDurumu.OptionsColumn.AllowEdit = false;
            this.colBelgeDurumu.StatusBarAciklama = null;
            this.colBelgeDurumu.StatusBarKisayol = null;
            this.colBelgeDurumu.StatusBarKisayolAciklama = null;
            this.colBelgeDurumu.Visible = true;
            this.colBelgeDurumu.VisibleIndex = 1;
            this.colBelgeDurumu.Width = 200;
            // 
            // colIslemOncesiTutar
            // 
            this.colIslemOncesiTutar.Caption = "İşlem Öncesi Tutar";
            this.colIslemOncesiTutar.DisplayFormat.FormatString = "n2";
            this.colIslemOncesiTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colIslemOncesiTutar.FieldName = "IslemOncesiTutar";
            this.colIslemOncesiTutar.Name = "colIslemOncesiTutar";
            this.colIslemOncesiTutar.OptionsColumn.AllowEdit = false;
            this.colIslemOncesiTutar.StatusBarAciklama = null;
            this.colIslemOncesiTutar.StatusBarKisayol = null;
            this.colIslemOncesiTutar.StatusBarKisayolAciklama = null;
            this.colIslemOncesiTutar.Visible = true;
            this.colIslemOncesiTutar.VisibleIndex = 2;
            this.colIslemOncesiTutar.Width = 130;
            // 
            // colIslemTutari
            // 
            this.colIslemTutari.Caption = "İşlem Tutarı";
            this.colIslemTutari.DisplayFormat.FormatString = "n2";
            this.colIslemTutari.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colIslemTutari.FieldName = "IslemTutari";
            this.colIslemTutari.Name = "colIslemTutari";
            this.colIslemTutari.OptionsColumn.AllowEdit = false;
            this.colIslemTutari.StatusBarAciklama = null;
            this.colIslemTutari.StatusBarKisayol = null;
            this.colIslemTutari.StatusBarKisayolAciklama = null;
            this.colIslemTutari.Visible = true;
            this.colIslemTutari.VisibleIndex = 3;
            this.colIslemTutari.Width = 110;
            // 
            // colMakbuzNo
            // 
            this.colMakbuzNo.Caption = "Makbuz No";
            this.colMakbuzNo.FieldName = "MakbuzNo";
            this.colMakbuzNo.Name = "colMakbuzNo";
            this.colMakbuzNo.OptionsColumn.AllowEdit = false;
            this.colMakbuzNo.StatusBarAciklama = null;
            this.colMakbuzNo.StatusBarKisayol = null;
            this.colMakbuzNo.StatusBarKisayolAciklama = null;
            this.colMakbuzNo.Visible = true;
            this.colMakbuzNo.VisibleIndex = 4;
            this.colMakbuzNo.Width = 110;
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
            this.colSubeAdi.VisibleIndex = 5;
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
            this.colKullaniciAdi.VisibleIndex = 6;
            this.colKullaniciAdi.Width = 130;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnKapat);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 369);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(972, 45);
            this.panelButtons.TabIndex = 1;
            // 
            // btnKapat
            // 
            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.Location = new System.Drawing.Point(869, 8);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(90, 30);
            this.btnKapat.StatusBarAciklama = null;
            this.btnKapat.TabIndex = 0;
            this.btnKapat.Text = "Kapat";
            // 
            // CekSenetHareketleriForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 414);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelButtons);
            this.MinimizeBox = false;
            this.Name = "CekSenetHareketleriForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Belge Hareketleri";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private UserControls.Grid.MyGridControl grid;
        private UserControls.Grid.MyGridView tablo;
        private UserControls.Grid.MyGridColumn colIslemTarihi;
        private UserControls.Grid.MyGridColumn colBelgeDurumu;
        private UserControls.Grid.MyGridColumn colIslemOncesiTutar;
        private UserControls.Grid.MyGridColumn colIslemTutari;
        private UserControls.Grid.MyGridColumn colMakbuzNo;
        private UserControls.Grid.MyGridColumn colSubeAdi;
        private UserControls.Grid.MyGridColumn colKullaniciAdi;
        private System.Windows.Forms.Panel panelButtons;
        private UserControls.Controls.MySimpleButton btnKapat;
    }
}
