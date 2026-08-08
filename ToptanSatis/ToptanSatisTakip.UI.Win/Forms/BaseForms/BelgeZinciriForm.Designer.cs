namespace ToptanSatisTakip.UI.Win.Forms.BaseForms
{
    partial class BelgeZinciriForm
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
            this.colBelgeTuru = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colKod = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTarih = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colCariAdi = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colTutar = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
            this.colDurum = new ToptanSatisTakip.UI.Win.UserControls.Grid.MyGridColumn();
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
            this.grid.Size = new System.Drawing.Size(760, 280);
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
            this.colBelgeTuru,
            this.colKod,
            this.colTarih,
            this.colCariAdi,
            this.colTutar,
            this.colDurum});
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
            this.tablo.ViewCaption = "Belge Hareketleri";
            //
            // colBelgeTuru
            //
            this.colBelgeTuru.Caption = "Belge Türü";
            this.colBelgeTuru.FieldName = "BelgeTuru";
            this.colBelgeTuru.Name = "colBelgeTuru";
            this.colBelgeTuru.OptionsColumn.AllowEdit = false;
            this.colBelgeTuru.Visible = true;
            this.colBelgeTuru.VisibleIndex = 0;
            this.colBelgeTuru.Width = 100;
            //
            // colKod
            //
            this.colKod.Caption = "Kod";
            this.colKod.FieldName = "Kod";
            this.colKod.Name = "colKod";
            this.colKod.OptionsColumn.AllowEdit = false;
            this.colKod.Visible = true;
            this.colKod.VisibleIndex = 1;
            this.colKod.Width = 130;
            //
            // colTarih
            //
            this.colTarih.Caption = "Tarih";
            this.colTarih.DisplayFormat.FormatString = "d";
            this.colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colTarih.FieldName = "Tarih";
            this.colTarih.Name = "colTarih";
            this.colTarih.OptionsColumn.AllowEdit = false;
            this.colTarih.Visible = true;
            this.colTarih.VisibleIndex = 2;
            this.colTarih.Width = 100;
            //
            // colCariAdi
            //
            this.colCariAdi.Caption = "Cari";
            this.colCariAdi.FieldName = "CariAdi";
            this.colCariAdi.Name = "colCariAdi";
            this.colCariAdi.OptionsColumn.AllowEdit = false;
            this.colCariAdi.Visible = true;
            this.colCariAdi.VisibleIndex = 3;
            this.colCariAdi.Width = 200;
            //
            // colTutar
            //
            this.colTutar.Caption = "Tutar";
            this.colTutar.DisplayFormat.FormatString = "n2";
            this.colTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTutar.FieldName = "Tutar";
            this.colTutar.Name = "colTutar";
            this.colTutar.OptionsColumn.AllowEdit = false;
            this.colTutar.Visible = true;
            this.colTutar.VisibleIndex = 4;
            this.colTutar.Width = 120;
            //
            // colDurum
            //
            this.colDurum.Caption = "Durum";
            this.colDurum.FieldName = "Durum";
            this.colDurum.Name = "colDurum";
            this.colDurum.OptionsColumn.AllowEdit = false;
            this.colDurum.Visible = true;
            this.colDurum.VisibleIndex = 5;
            this.colDurum.Width = 150;
            //
            // panelButtons
            //
            this.panelButtons.Controls.Add(this.btnKapat);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 280);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(760, 45);
            this.panelButtons.TabIndex = 1;
            //
            // btnKapat
            //
            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.Location = new System.Drawing.Point(657, 8);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(90, 30);
            this.btnKapat.TabIndex = 0;
            this.btnKapat.Text = "Kapat";
            //
            // BelgeZinciriForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 325);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelButtons);
            this.MinimizeBox = false;
            this.Name = "BelgeZinciriForm";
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
        private UserControls.Grid.MyGridColumn colBelgeTuru;
        private UserControls.Grid.MyGridColumn colKod;
        private UserControls.Grid.MyGridColumn colTarih;
        private UserControls.Grid.MyGridColumn colCariAdi;
        private UserControls.Grid.MyGridColumn colTutar;
        private UserControls.Grid.MyGridColumn colDurum;
        private System.Windows.Forms.Panel panelButtons;
        private UserControls.Controls.MySimpleButton btnKapat;
    }
}
