namespace ToptanSatisTakip.UI.Win.Forms.BaseForms
{
    partial class BelgeEkleriForm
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
            this.colDosyaAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colYuklemeTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKullaniciAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnEkle = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            this.btnAc = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            this.btnSil = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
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
            this.grid.Size = new System.Drawing.Size(700, 320);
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
            this.colDosyaAdi,
            this.colYuklemeTarihi,
            this.colKullaniciAdi});
            this.tablo.GridControl = this.grid;
            this.tablo.Name = "tablo";
            this.tablo.OptionsMenu.EnableColumnMenu = false;
            this.tablo.OptionsMenu.EnableFooterMenu = false;
            this.tablo.OptionsMenu.EnableGroupPanelMenu = false;
            this.tablo.OptionsPrint.AutoWidth = false;
            this.tablo.OptionsView.ColumnAutoWidth = false;
            this.tablo.OptionsView.RowAutoHeight = false;
            this.tablo.OptionsView.ShowGroupPanel = false;
            this.tablo.OptionsView.ShowViewCaption = true;
            this.tablo.ViewCaption = "Belge Ekleri";
            //
            // colDosyaAdi
            //
            this.colDosyaAdi.Caption = "Dosya Adı";
            this.colDosyaAdi.FieldName = "DosyaAdi";
            this.colDosyaAdi.Name = "colDosyaAdi";
            this.colDosyaAdi.OptionsColumn.AllowEdit = false;
            this.colDosyaAdi.Visible = true;
            this.colDosyaAdi.VisibleIndex = 0;
            this.colDosyaAdi.Width = 350;
            //
            // colYuklemeTarihi
            //
            this.colYuklemeTarihi.Caption = "Yükleme Tarihi";
            this.colYuklemeTarihi.DisplayFormat.FormatString = "g";
            this.colYuklemeTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colYuklemeTarihi.FieldName = "YuklemeTarihi";
            this.colYuklemeTarihi.Name = "colYuklemeTarihi";
            this.colYuklemeTarihi.OptionsColumn.AllowEdit = false;
            this.colYuklemeTarihi.Visible = true;
            this.colYuklemeTarihi.VisibleIndex = 1;
            this.colYuklemeTarihi.Width = 150;
            //
            // colKullaniciAdi
            //
            this.colKullaniciAdi.Caption = "Yükleyen";
            this.colKullaniciAdi.FieldName = "KullaniciAdi";
            this.colKullaniciAdi.Name = "colKullaniciAdi";
            this.colKullaniciAdi.OptionsColumn.AllowEdit = false;
            this.colKullaniciAdi.Visible = true;
            this.colKullaniciAdi.VisibleIndex = 2;
            this.colKullaniciAdi.Width = 150;
            //
            // panelButtons
            //
            this.panelButtons.Controls.Add(this.btnKapat);
            this.panelButtons.Controls.Add(this.btnSil);
            this.panelButtons.Controls.Add(this.btnAc);
            this.panelButtons.Controls.Add(this.btnEkle);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 320);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(700, 45);
            this.panelButtons.TabIndex = 1;
            //
            // btnEkle
            //
            this.btnEkle.Location = new System.Drawing.Point(15, 8);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(100, 30);
            this.btnEkle.TabIndex = 0;
            this.btnEkle.Text = "Ekle";
            //
            // btnAc
            //
            this.btnAc.Location = new System.Drawing.Point(125, 8);
            this.btnAc.Name = "btnAc";
            this.btnAc.Size = new System.Drawing.Size(100, 30);
            this.btnAc.TabIndex = 1;
            this.btnAc.Text = "Aç";
            //
            // btnSil
            //
            this.btnSil.Location = new System.Drawing.Point(235, 8);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 30);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "Sil";
            //
            // btnKapat
            //
            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.Location = new System.Drawing.Point(597, 8);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(90, 30);
            this.btnKapat.TabIndex = 3;
            this.btnKapat.Text = "Kapat";
            //
            // BelgeEkleriForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 365);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelButtons);
            this.MinimizeBox = false;
            this.Name = "BelgeEkleriForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Belge Ekleri";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private UserControls.Grid.MyGridControl grid;
        private UserControls.Grid.MyGridView tablo;
        private UserControls.Grid.MyGridColumn colDosyaAdi;
        private UserControls.Grid.MyGridColumn colYuklemeTarihi;
        private UserControls.Grid.MyGridColumn colKullaniciAdi;
        private System.Windows.Forms.Panel panelButtons;
        private UserControls.Controls.MySimpleButton btnEkle;
        private UserControls.Controls.MySimpleButton btnAc;
        private UserControls.Controls.MySimpleButton btnSil;
        private UserControls.Controls.MySimpleButton btnKapat;
    }
}
