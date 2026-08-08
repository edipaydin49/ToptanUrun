namespace ToptanSatisTakip.UI.Win.GeneralForms
{
    partial class MesajAyarlariEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DevExpress.XtraLayout.ColumnDefinition columnDefinition1 = new DevExpress.XtraLayout.ColumnDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition1 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition2 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition3 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition4 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition5 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition6 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition7 = new DevExpress.XtraLayout.RowDefinition();
            this.myDataLayoutControl1 = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyDataLayoutControl();
            this.txtKod = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyKodTextEdit();
            this.txtSaglayici = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyTextEdit();
            this.txtApiAnahtari = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyTextEdit();
            this.txtGonderenNumara = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyTextEdit();
            this.tglAktif = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyToggleSwitch();
            this.txtSablonMetni = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyMemoEdit();
            this.lblBilgi = new DevExpress.XtraEditors.LabelControl();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.myDataLayoutControl1)).BeginInit();
            this.myDataLayoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtKod.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSaglayici.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtApiAnahtari.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGonderenNumara.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tglAktif.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSablonMetni.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).BeginInit();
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
            this.ribbonControl.Size = new System.Drawing.Size(560, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            //
            // myDataLayoutControl1
            //
            this.myDataLayoutControl1.Controls.Add(this.lblBilgi);
            this.myDataLayoutControl1.Controls.Add(this.txtSablonMetni);
            this.myDataLayoutControl1.Controls.Add(this.tglAktif);
            this.myDataLayoutControl1.Controls.Add(this.txtGonderenNumara);
            this.myDataLayoutControl1.Controls.Add(this.txtApiAnahtari);
            this.myDataLayoutControl1.Controls.Add(this.txtSaglayici);
            this.myDataLayoutControl1.Controls.Add(this.txtKod);
            this.myDataLayoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.myDataLayoutControl1.Location = new System.Drawing.Point(0, 135);
            this.myDataLayoutControl1.Name = "myDataLayoutControl1";
            this.myDataLayoutControl1.OptionsFocus.EnableAutoTabOrder = false;
            this.myDataLayoutControl1.Root = this.Root;
            this.myDataLayoutControl1.Size = new System.Drawing.Size(560, 305);
            this.myDataLayoutControl1.TabIndex = 2;
            this.myDataLayoutControl1.Text = "myDataLayoutControl1";
            //
            // txtKod
            //
            this.txtKod.EnterMoveNextControl = true;
            this.txtKod.Location = new System.Drawing.Point(140, 12);
            this.txtKod.MenuManager = this.ribbonControl;
            this.txtKod.Name = "txtKod";
            this.txtKod.Properties.Appearance.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.txtKod.Properties.Appearance.Options.UseBackColor = true;
            this.txtKod.Properties.Appearance.Options.UseTextOptions = true;
            this.txtKod.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.txtKod.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtKod.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtKod.Properties.MaxLength = 30;
            this.txtKod.Properties.ReadOnly = true;
            this.txtKod.Size = new System.Drawing.Size(200, 20);
            this.txtKod.StatusBarAciklama = null;
            this.txtKod.StyleController = this.myDataLayoutControl1;
            this.txtKod.TabIndex = 3;
            //
            // txtSaglayici
            //
            this.txtSaglayici.EnterMoveNextControl = true;
            this.txtSaglayici.Location = new System.Drawing.Point(140, 36);
            this.txtSaglayici.MenuManager = this.ribbonControl;
            this.txtSaglayici.Name = "txtSaglayici";
            this.txtSaglayici.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtSaglayici.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtSaglayici.Properties.MaxLength = 50;
            this.txtSaglayici.Size = new System.Drawing.Size(408, 20);
            this.txtSaglayici.StatusBarAciklama = "Bilgi amaçlı — örn. Twilio, Netgsm, İleti Merkezi (isteğe bağlı).";
            this.txtSaglayici.StyleController = this.myDataLayoutControl1;
            this.txtSaglayici.TabIndex = 4;
            //
            // txtApiAnahtari
            //
            this.txtApiAnahtari.EnterMoveNextControl = true;
            this.txtApiAnahtari.Location = new System.Drawing.Point(140, 60);
            this.txtApiAnahtari.MenuManager = this.ribbonControl;
            this.txtApiAnahtari.Name = "txtApiAnahtari";
            this.txtApiAnahtari.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtApiAnahtari.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtApiAnahtari.Properties.MaxLength = 500;
            this.txtApiAnahtari.Properties.UseSystemPasswordChar = true;
            this.txtApiAnahtari.Size = new System.Drawing.Size(408, 20);
            this.txtApiAnahtari.StatusBarAciklama = "Boş bırakılırsa mevcut API anahtarı değişmez.";
            this.txtApiAnahtari.StyleController = this.myDataLayoutControl1;
            this.txtApiAnahtari.TabIndex = 5;
            //
            // txtGonderenNumara
            //
            this.txtGonderenNumara.EnterMoveNextControl = true;
            this.txtGonderenNumara.Location = new System.Drawing.Point(140, 84);
            this.txtGonderenNumara.MenuManager = this.ribbonControl;
            this.txtGonderenNumara.Name = "txtGonderenNumara";
            this.txtGonderenNumara.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtGonderenNumara.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtGonderenNumara.Properties.MaxLength = 20;
            this.txtGonderenNumara.Size = new System.Drawing.Size(200, 20);
            this.txtGonderenNumara.StatusBarAciklama = "SMS/WhatsApp gönderiminde kullanılacak numara (isteğe bağlı).";
            this.txtGonderenNumara.StyleController = this.myDataLayoutControl1;
            this.txtGonderenNumara.TabIndex = 6;
            //
            // tglAktif
            //
            this.tglAktif.EnterMoveNextControl = true;
            this.tglAktif.Location = new System.Drawing.Point(140, 108);
            this.tglAktif.MenuManager = this.ribbonControl;
            this.tglAktif.Name = "tglAktif";
            this.tglAktif.Properties.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.tglAktif.Properties.Appearance.Options.UseForeColor = true;
            this.tglAktif.Properties.AutoHeight = false;
            this.tglAktif.Properties.AutoWidth = true;
            this.tglAktif.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.tglAktif.Properties.OffText = "Pasif";
            this.tglAktif.Properties.OnText = "Aktif";
            this.tglAktif.Size = new System.Drawing.Size(77, 20);
            this.tglAktif.StatusBarAciklama = "Pasifken \"Gönder\" butonu kapalı kalır — sadece önizleme/kopyalama yapılabilir.";
            this.tglAktif.StyleController = this.myDataLayoutControl1;
            this.tglAktif.TabIndex = 7;
            //
            // txtSablonMetni
            //
            this.txtSablonMetni.EnterMoveNextControl = true;
            this.txtSablonMetni.Location = new System.Drawing.Point(140, 132);
            this.txtSablonMetni.MenuManager = this.ribbonControl;
            this.txtSablonMetni.Name = "txtSablonMetni";
            this.txtSablonMetni.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtSablonMetni.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtSablonMetni.Properties.MaxLength = 1000;
            this.txtSablonMetni.Size = new System.Drawing.Size(408, 60);
            this.txtSablonMetni.StatusBarAciklama = "Boş bırakılırsa varsayılan şablon kullanılır.";
            this.txtSablonMetni.StyleController = this.myDataLayoutControl1;
            this.txtSablonMetni.TabIndex = 8;
            //
            // lblBilgi
            //
            this.lblBilgi.AllowHtmlString = false;
            this.lblBilgi.Appearance.Options.UseTextOptions = true;
            this.lblBilgi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblBilgi.Location = new System.Drawing.Point(12, 196);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(536, 97);
            this.lblBilgi.StyleController = this.myDataLayoutControl1;
            this.lblBilgi.TabIndex = 9;
            this.lblBilgi.Text = "Kullanılabilecek placeholder\'lar: {CariAdi}, {FaturaNo}, {Tutar}, {Vade}.\r\n\r\n" +
                "Şu an gerçek bir SMS/WhatsApp API sağlayıcısı entegre edilmediğinden \"Gönder\" " +
                "her zaman başarısız döner — Vadesi Geçen Ödemeler ekranındaki \"Hatırlatma " +
                "Önizle/Kopyala\" ile mesajı panoya kopyalayıp elle gönderebilirsiniz.";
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
            this.layoutControlItem5,
            this.layoutControlItem6,
            this.layoutControlItem7});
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
            rowDefinition6.Height = 64D;
            rowDefinition6.SizeType = System.Windows.Forms.SizeType.Absolute;
            rowDefinition7.Height = 100D;
            rowDefinition7.SizeType = System.Windows.Forms.SizeType.Percent;
            this.Root.OptionsTableLayoutGroup.RowDefinitions.AddRange(new DevExpress.XtraLayout.RowDefinition[] {
            rowDefinition1,
            rowDefinition2,
            rowDefinition3,
            rowDefinition4,
            rowDefinition5,
            rowDefinition6,
            rowDefinition7});
            this.Root.Size = new System.Drawing.Size(560, 305);
            this.Root.TextVisible = false;
            //
            // layoutControlItem1
            //
            this.layoutControlItem1.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem1.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem1.Control = this.txtKod;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.OptionsTableLayoutItem.RowIndex = 0;
            this.layoutControlItem1.Size = new System.Drawing.Size(560, 24);
            this.layoutControlItem1.Text = "Kod";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(120, 13);
            //
            // layoutControlItem2
            //
            this.layoutControlItem2.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem2.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem2.Control = this.txtSaglayici;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.OptionsTableLayoutItem.RowIndex = 1;
            this.layoutControlItem2.Size = new System.Drawing.Size(560, 24);
            this.layoutControlItem2.Text = "Sağlayıcı";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(120, 13);
            //
            // layoutControlItem3
            //
            this.layoutControlItem3.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem3.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem3.Control = this.txtApiAnahtari;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 48);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.OptionsTableLayoutItem.RowIndex = 2;
            this.layoutControlItem3.Size = new System.Drawing.Size(560, 24);
            this.layoutControlItem3.Text = "API Anahtarı";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(120, 13);
            //
            // layoutControlItem4
            //
            this.layoutControlItem4.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem4.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem4.Control = this.txtGonderenNumara;
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 72);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.OptionsTableLayoutItem.RowIndex = 3;
            this.layoutControlItem4.Size = new System.Drawing.Size(560, 24);
            this.layoutControlItem4.Text = "Gönderen Numara";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(120, 13);
            //
            // layoutControlItem5
            //
            this.layoutControlItem5.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem5.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem5.Control = this.tglAktif;
            this.layoutControlItem5.Location = new System.Drawing.Point(0, 96);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.OptionsTableLayoutItem.RowIndex = 4;
            this.layoutControlItem5.Size = new System.Drawing.Size(560, 24);
            this.layoutControlItem5.Text = "Durum";
            this.layoutControlItem5.TextSize = new System.Drawing.Size(120, 13);
            //
            // layoutControlItem6
            //
            this.layoutControlItem6.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem6.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem6.Control = this.txtSablonMetni;
            this.layoutControlItem6.Location = new System.Drawing.Point(0, 120);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.OptionsTableLayoutItem.RowIndex = 5;
            this.layoutControlItem6.Size = new System.Drawing.Size(560, 64);
            this.layoutControlItem6.Text = "Mesaj Şablonu";
            this.layoutControlItem6.TextSize = new System.Drawing.Size(120, 13);
            //
            // layoutControlItem7
            //
            this.layoutControlItem7.Control = this.lblBilgi;
            this.layoutControlItem7.Location = new System.Drawing.Point(0, 184);
            this.layoutControlItem7.Name = "layoutControlItem7";
            this.layoutControlItem7.OptionsTableLayoutItem.RowIndex = 6;
            this.layoutControlItem7.Size = new System.Drawing.Size(560, 121);
            this.layoutControlItem7.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem7.TextVisible = false;
            //
            // MesajAyarlariEditForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 440);
            this.Controls.Add(this.myDataLayoutControl1);
            this.IconOptions.ShowIcon = false;
            this.Name = "MesajAyarlariEditForm";
            this.Text = "WhatsApp/SMS Hatırlatma Ayarları";
            this.Controls.SetChildIndex(this.ribbonControl, 0);
            this.Controls.SetChildIndex(this.myDataLayoutControl1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.myDataLayoutControl1)).EndInit();
            this.myDataLayoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtKod.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSaglayici.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtApiAnahtari.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGonderenNumara.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tglAktif.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSablonMetni.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private UserControls.Controls.MyDataLayoutControl myDataLayoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private UserControls.Controls.MyKodTextEdit txtKod;
        private UserControls.Controls.MyTextEdit txtSaglayici;
        private UserControls.Controls.MyTextEdit txtApiAnahtari;
        private UserControls.Controls.MyTextEdit txtGonderenNumara;
        private UserControls.Controls.MyToggleSwitch tglAktif;
        private UserControls.Controls.MyMemoEdit txtSablonMetni;
        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
    }
}
