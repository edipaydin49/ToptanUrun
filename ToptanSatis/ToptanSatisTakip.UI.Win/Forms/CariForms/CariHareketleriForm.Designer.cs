namespace ToptanSatisTakip.UI.Win.Forms.CariForms
{
    partial class CariHareketleriForm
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
            this.panelUst = new System.Windows.Forms.Panel();
            this.lblCariAdi = new System.Windows.Forms.Label();
            this.pnlBakiye = new System.Windows.Forms.Panel();
            this.lblBakiyeDeger = new System.Windows.Forms.Label();
            this.lblBakiyeBaslik = new System.Windows.Forms.Label();
            this.pnlVadesiGecen = new System.Windows.Forms.Panel();
            this.lblVadesiGecenDeger = new System.Windows.Forms.Label();
            this.lblVadesiGecenBaslik = new System.Windows.Forms.Label();
            this.pnlLimit = new System.Windows.Forms.Panel();
            this.lblLimitDeger = new System.Windows.Forms.Label();
            this.lblLimitBaslik = new System.Windows.Forms.Label();
            this.grid = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridControl();
            this.tablo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridView();
            this.colBelgeTarihi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBelgeTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBelgeNo = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAciklama = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBorc = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colAlacak = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colBakiye = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colSubeAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.lblTarihAraligi = new System.Windows.Forms.Label();
            this.btnTarihAraligi = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            this.btnKapat = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            this.panelUst.SuspendLayout();
            this.pnlBakiye.SuspendLayout();
            this.pnlVadesiGecen.SuspendLayout();
            this.pnlLimit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            //
            // panelUst
            //
            this.panelUst.Controls.Add(this.pnlLimit);
            this.panelUst.Controls.Add(this.pnlVadesiGecen);
            this.panelUst.Controls.Add(this.pnlBakiye);
            this.panelUst.Controls.Add(this.lblCariAdi);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(900, 150);
            this.panelUst.TabIndex = 0;
            //
            // lblCariAdi
            //
            this.lblCariAdi.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblCariAdi.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblCariAdi.Location = new System.Drawing.Point(20, 10);
            this.lblCariAdi.Name = "lblCariAdi";
            this.lblCariAdi.Size = new System.Drawing.Size(860, 25);
            this.lblCariAdi.TabIndex = 0;
            //
            // pnlBakiye
            //
            this.pnlBakiye.BackColor = System.Drawing.Color.White;
            this.pnlBakiye.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBakiye.Controls.Add(this.lblBakiyeDeger);
            this.pnlBakiye.Controls.Add(this.lblBakiyeBaslik);
            this.pnlBakiye.Location = new System.Drawing.Point(20, 45);
            this.pnlBakiye.Name = "pnlBakiye";
            this.pnlBakiye.Size = new System.Drawing.Size(270, 90);
            this.pnlBakiye.TabIndex = 1;
            //
            // lblBakiyeDeger
            //
            this.lblBakiyeDeger.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblBakiyeDeger.Location = new System.Drawing.Point(15, 40);
            this.lblBakiyeDeger.Name = "lblBakiyeDeger";
            this.lblBakiyeDeger.Size = new System.Drawing.Size(240, 35);
            this.lblBakiyeDeger.TabIndex = 1;
            this.lblBakiyeDeger.Text = "0,00 ₺";
            //
            // lblBakiyeBaslik
            //
            this.lblBakiyeBaslik.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblBakiyeBaslik.ForeColor = System.Drawing.Color.Maroon;
            this.lblBakiyeBaslik.Location = new System.Drawing.Point(15, 10);
            this.lblBakiyeBaslik.Name = "lblBakiyeBaslik";
            this.lblBakiyeBaslik.Size = new System.Drawing.Size(240, 20);
            this.lblBakiyeBaslik.TabIndex = 0;
            this.lblBakiyeBaslik.Text = "Bakiye";
            //
            // pnlVadesiGecen
            //
            this.pnlVadesiGecen.BackColor = System.Drawing.Color.White;
            this.pnlVadesiGecen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlVadesiGecen.Controls.Add(this.lblVadesiGecenDeger);
            this.pnlVadesiGecen.Controls.Add(this.lblVadesiGecenBaslik);
            this.pnlVadesiGecen.Location = new System.Drawing.Point(310, 45);
            this.pnlVadesiGecen.Name = "pnlVadesiGecen";
            this.pnlVadesiGecen.Size = new System.Drawing.Size(270, 90);
            this.pnlVadesiGecen.TabIndex = 2;
            //
            // lblVadesiGecenDeger
            //
            this.lblVadesiGecenDeger.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblVadesiGecenDeger.Location = new System.Drawing.Point(15, 40);
            this.lblVadesiGecenDeger.Name = "lblVadesiGecenDeger";
            this.lblVadesiGecenDeger.Size = new System.Drawing.Size(240, 35);
            this.lblVadesiGecenDeger.TabIndex = 1;
            this.lblVadesiGecenDeger.Text = "0,00 ₺";
            //
            // lblVadesiGecenBaslik
            //
            this.lblVadesiGecenBaslik.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblVadesiGecenBaslik.ForeColor = System.Drawing.Color.Maroon;
            this.lblVadesiGecenBaslik.Location = new System.Drawing.Point(15, 10);
            this.lblVadesiGecenBaslik.Name = "lblVadesiGecenBaslik";
            this.lblVadesiGecenBaslik.Size = new System.Drawing.Size(240, 20);
            this.lblVadesiGecenBaslik.TabIndex = 0;
            this.lblVadesiGecenBaslik.Text = "Vadesi Geçen Tutar";
            //
            // pnlLimit
            //
            this.pnlLimit.BackColor = System.Drawing.Color.White;
            this.pnlLimit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLimit.Controls.Add(this.lblLimitDeger);
            this.pnlLimit.Controls.Add(this.lblLimitBaslik);
            this.pnlLimit.Location = new System.Drawing.Point(600, 45);
            this.pnlLimit.Name = "pnlLimit";
            this.pnlLimit.Size = new System.Drawing.Size(270, 90);
            this.pnlLimit.TabIndex = 3;
            //
            // lblLimitDeger
            //
            this.lblLimitDeger.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblLimitDeger.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblLimitDeger.Location = new System.Drawing.Point(15, 40);
            this.lblLimitDeger.Name = "lblLimitDeger";
            this.lblLimitDeger.Size = new System.Drawing.Size(240, 35);
            this.lblLimitDeger.TabIndex = 1;
            this.lblLimitDeger.Text = "0,00 ₺";
            //
            // lblLimitBaslik
            //
            this.lblLimitBaslik.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblLimitBaslik.ForeColor = System.Drawing.Color.Maroon;
            this.lblLimitBaslik.Location = new System.Drawing.Point(15, 10);
            this.lblLimitBaslik.Name = "lblLimitBaslik";
            this.lblLimitBaslik.Size = new System.Drawing.Size(240, 20);
            this.lblLimitBaslik.TabIndex = 0;
            this.lblLimitBaslik.Text = "Kullanılabilir Limit";
            //
            // grid
            //
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 150);
            this.grid.MainView = this.tablo;
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(900, 305);
            this.grid.TabIndex = 1;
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
            this.colBelgeTarihi,
            this.colBelgeTuru,
            this.colBelgeNo,
            this.colAciklama,
            this.colBorc,
            this.colAlacak,
            this.colBakiye,
            this.colSubeAdi});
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
            this.tablo.ViewCaption = "Cari Hareketleri";
            //
            // colBelgeTarihi
            //
            this.colBelgeTarihi.Caption = "Tarih";
            this.colBelgeTarihi.DisplayFormat.FormatString = "d";
            this.colBelgeTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colBelgeTarihi.FieldName = "BelgeTarihi";
            this.colBelgeTarihi.Name = "colBelgeTarihi";
            this.colBelgeTarihi.OptionsColumn.AllowEdit = false;
            this.colBelgeTarihi.Visible = true;
            this.colBelgeTarihi.VisibleIndex = 0;
            this.colBelgeTarihi.Width = 100;
            //
            // colBelgeTuru
            //
            this.colBelgeTuru.Caption = "Belge Türü";
            this.colBelgeTuru.FieldName = "BelgeTuru";
            this.colBelgeTuru.Name = "colBelgeTuru";
            this.colBelgeTuru.OptionsColumn.AllowEdit = false;
            this.colBelgeTuru.Visible = true;
            this.colBelgeTuru.VisibleIndex = 1;
            this.colBelgeTuru.Width = 150;
            //
            // colBelgeNo
            //
            this.colBelgeNo.Caption = "Belge No";
            this.colBelgeNo.FieldName = "BelgeNo";
            this.colBelgeNo.Name = "colBelgeNo";
            this.colBelgeNo.OptionsColumn.AllowEdit = false;
            this.colBelgeNo.Visible = true;
            this.colBelgeNo.VisibleIndex = 2;
            this.colBelgeNo.Width = 130;
            //
            // colAciklama
            //
            this.colAciklama.Caption = "Açıklama";
            this.colAciklama.FieldName = "Aciklama";
            this.colAciklama.Name = "colAciklama";
            this.colAciklama.OptionsColumn.AllowEdit = false;
            this.colAciklama.Visible = true;
            this.colAciklama.VisibleIndex = 3;
            this.colAciklama.Width = 180;
            //
            // colBorc
            //
            this.colBorc.Caption = "Borç";
            this.colBorc.DisplayFormat.FormatString = "n2";
            this.colBorc.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colBorc.FieldName = "Borc";
            this.colBorc.Name = "colBorc";
            this.colBorc.OptionsColumn.AllowEdit = false;
            this.colBorc.Visible = true;
            this.colBorc.VisibleIndex = 4;
            this.colBorc.Width = 110;
            //
            // colAlacak
            //
            this.colAlacak.Caption = "Alacak";
            this.colAlacak.DisplayFormat.FormatString = "n2";
            this.colAlacak.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colAlacak.FieldName = "Alacak";
            this.colAlacak.Name = "colAlacak";
            this.colAlacak.OptionsColumn.AllowEdit = false;
            this.colAlacak.Visible = true;
            this.colAlacak.VisibleIndex = 5;
            this.colAlacak.Width = 110;
            //
            // colBakiye
            //
            this.colBakiye.Caption = "Bakiye";
            this.colBakiye.DisplayFormat.FormatString = "n2";
            this.colBakiye.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colBakiye.FieldName = "Bakiye";
            this.colBakiye.Name = "colBakiye";
            this.colBakiye.OptionsColumn.AllowEdit = false;
            this.colBakiye.Visible = true;
            this.colBakiye.VisibleIndex = 6;
            this.colBakiye.Width = 110;
            //
            // colSubeAdi
            //
            this.colSubeAdi.Caption = "Şube";
            this.colSubeAdi.FieldName = "SubeAdi";
            this.colSubeAdi.Name = "colSubeAdi";
            this.colSubeAdi.OptionsColumn.AllowEdit = false;
            this.colSubeAdi.Visible = true;
            this.colSubeAdi.VisibleIndex = 7;
            this.colSubeAdi.Width = 110;
            //
            // panelButtons
            //
            this.panelButtons.Controls.Add(this.lblTarihAraligi);
            this.panelButtons.Controls.Add(this.btnTarihAraligi);
            this.panelButtons.Controls.Add(this.btnKapat);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 455);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(900, 45);
            this.panelButtons.TabIndex = 2;
            //
            // lblTarihAraligi
            //
            this.lblTarihAraligi.Location = new System.Drawing.Point(15, 14);
            this.lblTarihAraligi.Name = "lblTarihAraligi";
            this.lblTarihAraligi.Size = new System.Drawing.Size(320, 20);
            this.lblTarihAraligi.TabIndex = 0;
            this.lblTarihAraligi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnTarihAraligi
            //
            this.btnTarihAraligi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTarihAraligi.Location = new System.Drawing.Point(647, 8);
            this.btnTarihAraligi.Name = "btnTarihAraligi";
            this.btnTarihAraligi.Size = new System.Drawing.Size(140, 30);
            this.btnTarihAraligi.TabIndex = 1;
            this.btnTarihAraligi.Text = "Tarih Aralığı Değiştir";
            //
            // btnKapat
            //
            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.Location = new System.Drawing.Point(797, 8);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(90, 30);
            this.btnKapat.TabIndex = 2;
            this.btnKapat.Text = "Kapat";
            //
            // CariHareketleriForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelUst);
            this.Controls.Add(this.panelButtons);
            this.MinimizeBox = false;
            this.Name = "CariHareketleriForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cari Hareketleri";
            this.panelUst.ResumeLayout(false);
            this.pnlBakiye.ResumeLayout(false);
            this.pnlVadesiGecen.ResumeLayout(false);
            this.pnlLimit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelUst;
        private System.Windows.Forms.Label lblCariAdi;
        private System.Windows.Forms.Panel pnlBakiye;
        private System.Windows.Forms.Label lblBakiyeDeger;
        private System.Windows.Forms.Label lblBakiyeBaslik;
        private System.Windows.Forms.Panel pnlVadesiGecen;
        private System.Windows.Forms.Label lblVadesiGecenDeger;
        private System.Windows.Forms.Label lblVadesiGecenBaslik;
        private System.Windows.Forms.Panel pnlLimit;
        private System.Windows.Forms.Label lblLimitDeger;
        private System.Windows.Forms.Label lblLimitBaslik;
        private UserControls.Grid.MyGridControl grid;
        private UserControls.Grid.MyGridView tablo;
        private UserControls.Grid.MyGridColumn colBelgeTarihi;
        private UserControls.Grid.MyGridColumn colBelgeTuru;
        private UserControls.Grid.MyGridColumn colBelgeNo;
        private UserControls.Grid.MyGridColumn colAciklama;
        private UserControls.Grid.MyGridColumn colBorc;
        private UserControls.Grid.MyGridColumn colAlacak;
        private UserControls.Grid.MyGridColumn colBakiye;
        private UserControls.Grid.MyGridColumn colSubeAdi;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Label lblTarihAraligi;
        private UserControls.Controls.MySimpleButton btnTarihAraligi;
        private UserControls.Controls.MySimpleButton btnKapat;
    }
}
