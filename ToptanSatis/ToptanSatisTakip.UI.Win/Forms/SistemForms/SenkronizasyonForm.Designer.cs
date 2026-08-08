namespace ToptanSatisTakip.UI.Win.Forms.SistemForms
{
    partial class SenkronizasyonForm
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
            DevExpress.XtraLayout.ColumnDefinition columnDefinition1 = new DevExpress.XtraLayout.ColumnDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition1 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition2 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition3 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition4 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition5 = new DevExpress.XtraLayout.RowDefinition();
            this.myDataLayoutControl1 = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyDataLayoutControl();
            this.cmbYetkilendirme = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyComboBoxEdit();
            this.txtSunucu = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyTextEdit();
            this.txtVeritabani = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyTextEdit();
            this.txtKullaniciAdi = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyTextEdit();
            this.txtSifre = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyTextEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.memoSonuc = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyMemoEdit();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnKapat = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            this.btnBulutaAktar = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            this.btnKaydet = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            this.btnBaglantiTest = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.myDataLayoutControl1)).BeginInit();
            this.myDataLayoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbYetkilendirme.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSunucu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVeritabani.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoSonuc.Properties)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            //
            // myDataLayoutControl1
            //
            this.myDataLayoutControl1.Controls.Add(this.txtSifre);
            this.myDataLayoutControl1.Controls.Add(this.txtKullaniciAdi);
            this.myDataLayoutControl1.Controls.Add(this.txtVeritabani);
            this.myDataLayoutControl1.Controls.Add(this.txtSunucu);
            this.myDataLayoutControl1.Controls.Add(this.cmbYetkilendirme);
            this.myDataLayoutControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.myDataLayoutControl1.Location = new System.Drawing.Point(0, 0);
            this.myDataLayoutControl1.Name = "myDataLayoutControl1";
            this.myDataLayoutControl1.OptionsFocus.EnableAutoTabOrder = false;
            this.myDataLayoutControl1.Root = this.Root;
            this.myDataLayoutControl1.Size = new System.Drawing.Size(620, 120);
            this.myDataLayoutControl1.TabIndex = 0;
            this.myDataLayoutControl1.Text = "myDataLayoutControl1";
            //
            // cmbYetkilendirme
            //
            this.cmbYetkilendirme.EnterMoveNextControl = true;
            this.cmbYetkilendirme.Location = new System.Drawing.Point(135, 12);
            this.cmbYetkilendirme.Name = "cmbYetkilendirme";
            this.cmbYetkilendirme.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.cmbYetkilendirme.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.cmbYetkilendirme.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbYetkilendirme.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbYetkilendirme.Size = new System.Drawing.Size(473, 20);
            this.cmbYetkilendirme.StatusBarAciklama = null;
            this.cmbYetkilendirme.StyleController = this.myDataLayoutControl1;
            this.cmbYetkilendirme.TabIndex = 1;
            //
            // txtSunucu
            //
            this.txtSunucu.EnterMoveNextControl = true;
            this.txtSunucu.Location = new System.Drawing.Point(135, 36);
            this.txtSunucu.Name = "txtSunucu";
            this.txtSunucu.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtSunucu.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtSunucu.Properties.MaxLength = 100;
            this.txtSunucu.Size = new System.Drawing.Size(473, 20);
            this.txtSunucu.StatusBarAciklama = "Örn: 85.105.xx.xx veya sunucuadi.example.com";
            this.txtSunucu.StyleController = this.myDataLayoutControl1;
            this.txtSunucu.TabIndex = 2;
            //
            // txtVeritabani
            //
            this.txtVeritabani.EnterMoveNextControl = true;
            this.txtVeritabani.Location = new System.Drawing.Point(135, 60);
            this.txtVeritabani.Name = "txtVeritabani";
            this.txtVeritabani.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtVeritabani.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtVeritabani.Properties.MaxLength = 100;
            this.txtVeritabani.Size = new System.Drawing.Size(473, 20);
            this.txtVeritabani.StatusBarAciklama = null;
            this.txtVeritabani.StyleController = this.myDataLayoutControl1;
            this.txtVeritabani.TabIndex = 3;
            //
            // txtKullaniciAdi
            //
            this.txtKullaniciAdi.EnterMoveNextControl = true;
            this.txtKullaniciAdi.Location = new System.Drawing.Point(135, 84);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtKullaniciAdi.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtKullaniciAdi.Properties.MaxLength = 100;
            this.txtKullaniciAdi.Size = new System.Drawing.Size(473, 20);
            this.txtKullaniciAdi.StatusBarAciklama = null;
            this.txtKullaniciAdi.StyleController = this.myDataLayoutControl1;
            this.txtKullaniciAdi.TabIndex = 4;
            //
            // txtSifre
            //
            this.txtSifre.EnterMoveNextControl = true;
            this.txtSifre.Location = new System.Drawing.Point(135, 108);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtSifre.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtSifre.Properties.MaxLength = 100;
            this.txtSifre.Properties.PasswordChar = '*';
            this.txtSifre.Properties.UseSystemPasswordChar = true;
            this.txtSifre.Size = new System.Drawing.Size(473, 20);
            this.txtSifre.StatusBarAciklama = "Güvenlik gereği kaydedilmiş şifre geri gösterilmez — değiştirmek için yeniden giriniz.";
            this.txtSifre.StyleController = this.myDataLayoutControl1;
            this.txtSifre.TabIndex = 5;
            //
            // Root
            //
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem3,
            this.layoutControlItem4,
            this.layoutControlItem5});
            this.Root.LayoutMode = DevExpress.XtraLayout.Utils.LayoutMode.Table;
            this.Root.Name = "Root";
            columnDefinition1.SizeType = System.Windows.Forms.SizeType.Percent;
            columnDefinition1.Width = 100D;
            this.Root.OptionsTableLayoutGroup.ColumnDefinitions.AddRange(new DevExpress.XtraLayout.ColumnDefinition[] {
            columnDefinition1});
            rowDefinition1.Height = 24D;
            rowDefinition1.SizeType = System.Windows.Forms.SizeType.Absolute;
            rowDefinition2.Height = 24D;
            rowDefinition2.SizeType = System.Windows.Forms.SizeType.Absolute;
            rowDefinition3.Height = 24D;
            rowDefinition3.SizeType = System.Windows.Forms.SizeType.Absolute;
            rowDefinition4.Height = 24D;
            rowDefinition4.SizeType = System.Windows.Forms.SizeType.Absolute;
            rowDefinition5.Height = 24D;
            rowDefinition5.SizeType = System.Windows.Forms.SizeType.Absolute;
            this.Root.OptionsTableLayoutGroup.RowDefinitions.AddRange(new DevExpress.XtraLayout.RowDefinition[] {
            rowDefinition1,
            rowDefinition2,
            rowDefinition3,
            rowDefinition4,
            rowDefinition5});
            this.Root.Size = new System.Drawing.Size(620, 120);
            this.Root.TextVisible = false;
            //
            // layoutControlItem1
            //
            this.layoutControlItem1.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem1.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem1.Control = this.cmbYetkilendirme;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.OptionsTableLayoutItem.RowIndex = 0;
            this.layoutControlItem1.Size = new System.Drawing.Size(620, 24);
            this.layoutControlItem1.Text = "Kimlik Doğrulama";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(120, 13);
            //
            // layoutControlItem2
            //
            this.layoutControlItem2.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem2.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem2.Control = this.txtSunucu;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.OptionsTableLayoutItem.RowIndex = 1;
            this.layoutControlItem2.Size = new System.Drawing.Size(620, 24);
            this.layoutControlItem2.Text = "Sunucu Adresi";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(120, 13);
            //
            // layoutControlItem3
            //
            this.layoutControlItem3.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem3.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem3.Control = this.txtVeritabani;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 48);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.OptionsTableLayoutItem.RowIndex = 2;
            this.layoutControlItem3.Size = new System.Drawing.Size(620, 24);
            this.layoutControlItem3.Text = "Veritabanı Adı";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(120, 13);
            //
            // layoutControlItem4
            //
            this.layoutControlItem4.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem4.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem4.Control = this.txtKullaniciAdi;
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 72);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.OptionsTableLayoutItem.RowIndex = 3;
            this.layoutControlItem4.Size = new System.Drawing.Size(620, 24);
            this.layoutControlItem4.Text = "Kullanıcı Adı";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(120, 13);
            //
            // layoutControlItem5
            //
            this.layoutControlItem5.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem5.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem5.Control = this.txtSifre;
            this.layoutControlItem5.Location = new System.Drawing.Point(0, 96);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.OptionsTableLayoutItem.RowIndex = 4;
            this.layoutControlItem5.Size = new System.Drawing.Size(620, 24);
            this.layoutControlItem5.Text = "Şifre";
            this.layoutControlItem5.TextSize = new System.Drawing.Size(120, 13);
            //
            // memoSonuc
            //
            this.memoSonuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoSonuc.Location = new System.Drawing.Point(0, 120);
            this.memoSonuc.Name = "memoSonuc";
            this.memoSonuc.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.memoSonuc.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.memoSonuc.Properties.MaxLength = 0;
            this.memoSonuc.Properties.ReadOnly = true;
            this.memoSonuc.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.memoSonuc.Size = new System.Drawing.Size(620, 220);
            this.memoSonuc.StatusBarAciklama = "Aktarım sonucu (kaç kayıt aktarıldı, hangi tablolar).";
            this.memoSonuc.TabIndex = 6;
            //
            // panelButtons
            //
            this.panelButtons.Controls.Add(this.btnKapat);
            this.panelButtons.Controls.Add(this.btnBulutaAktar);
            this.panelButtons.Controls.Add(this.btnKaydet);
            this.panelButtons.Controls.Add(this.btnBaglantiTest);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 340);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(620, 52);
            this.panelButtons.TabIndex = 1;
            //
            // btnBaglantiTest
            //
            this.btnBaglantiTest.Location = new System.Drawing.Point(10, 11);
            this.btnBaglantiTest.Name = "btnBaglantiTest";
            this.btnBaglantiTest.Size = new System.Drawing.Size(150, 30);
            this.btnBaglantiTest.TabIndex = 7;
            this.btnBaglantiTest.Text = "Bağlantıyı Test Et";
            //
            // btnKaydet
            //
            this.btnKaydet.Location = new System.Drawing.Point(170, 11);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(90, 30);
            this.btnKaydet.TabIndex = 8;
            this.btnKaydet.Text = "Kaydet";
            //
            // btnBulutaAktar
            //
            this.btnBulutaAktar.Location = new System.Drawing.Point(270, 11);
            this.btnBulutaAktar.Name = "btnBulutaAktar";
            this.btnBulutaAktar.Size = new System.Drawing.Size(130, 30);
            this.btnBulutaAktar.TabIndex = 9;
            this.btnBulutaAktar.Text = "Buluta Aktar";
            //
            // btnKapat
            //
            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.Location = new System.Drawing.Point(510, 11);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(100, 30);
            this.btnKapat.TabIndex = 10;
            this.btnKapat.Text = "Kapat";
            //
            // SenkronizasyonForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 392);
            this.Controls.Add(this.memoSonuc);
            this.Controls.Add(this.myDataLayoutControl1);
            this.Controls.Add(this.panelButtons);
            this.MinimizeBox = false;
            this.Name = "SenkronizasyonForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bulut Senkronizasyonu";
            ((System.ComponentModel.ISupportInitialize)(this.myDataLayoutControl1)).EndInit();
            this.myDataLayoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cmbYetkilendirme.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSunucu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVeritabani.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoSonuc.Properties)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private UserControls.Controls.MyDataLayoutControl myDataLayoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private UserControls.Controls.MyComboBoxEdit cmbYetkilendirme;
        private UserControls.Controls.MyTextEdit txtSunucu;
        private UserControls.Controls.MyTextEdit txtVeritabani;
        private UserControls.Controls.MyTextEdit txtKullaniciAdi;
        private UserControls.Controls.MyTextEdit txtSifre;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private UserControls.Controls.MyMemoEdit memoSonuc;
        private System.Windows.Forms.Panel panelButtons;
        private UserControls.Controls.MySimpleButton btnKapat;
        private UserControls.Controls.MySimpleButton btnBulutaAktar;
        private UserControls.Controls.MySimpleButton btnKaydet;
        private UserControls.Controls.MySimpleButton btnBaglantiTest;
    }
}
