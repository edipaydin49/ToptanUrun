namespace ToptanSatisTakip.UI.Win.Forms.SatisFaturaForms
{
    partial class CekSenetEkleForm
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
            DevExpress.XtraLayout.RowDefinition rowDefinition6 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition7 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition8 = new DevExpress.XtraLayout.RowDefinition();
            this.myDataLayoutControl1 = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyDataLayoutControl();
            this.cmbOdemeTipi = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyComboBoxEdit();
            this.txtBelgeNo = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyTextEdit();
            this.txtVade = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyDateEdit();
            this.txtTutar = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyParaEdit();
            this.txtBanka = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyButtonEdit();
            this.txtAsilBorclu = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyTextEdit();
            this.txtAciklama = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyTextEdit();
            this.txtTaksitNo = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySpinEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem8 = new DevExpress.XtraLayout.LayoutControlItem();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnIptal = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            this.btnTamam = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.myDataLayoutControl1)).BeginInit();
            this.myDataLayoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbOdemeTipi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBelgeNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVade.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVade.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTutar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBanka.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAsilBorclu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTaksitNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            //
            // myDataLayoutControl1
            //
            this.myDataLayoutControl1.Controls.Add(this.txtTaksitNo);
            this.myDataLayoutControl1.Controls.Add(this.txtAciklama);
            this.myDataLayoutControl1.Controls.Add(this.txtAsilBorclu);
            this.myDataLayoutControl1.Controls.Add(this.txtBanka);
            this.myDataLayoutControl1.Controls.Add(this.txtTutar);
            this.myDataLayoutControl1.Controls.Add(this.txtVade);
            this.myDataLayoutControl1.Controls.Add(this.txtBelgeNo);
            this.myDataLayoutControl1.Controls.Add(this.cmbOdemeTipi);
            this.myDataLayoutControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.myDataLayoutControl1.Location = new System.Drawing.Point(0, 0);
            this.myDataLayoutControl1.Name = "myDataLayoutControl1";
            this.myDataLayoutControl1.OptionsFocus.EnableAutoTabOrder = false;
            this.myDataLayoutControl1.Root = this.Root;
            this.myDataLayoutControl1.Size = new System.Drawing.Size(460, 192);
            this.myDataLayoutControl1.TabIndex = 0;
            this.myDataLayoutControl1.Text = "myDataLayoutControl1";
            //
            // cmbOdemeTipi
            //
            this.cmbOdemeTipi.EnterMoveNextControl = true;
            this.cmbOdemeTipi.Location = new System.Drawing.Point(105, 12);
            this.cmbOdemeTipi.Name = "cmbOdemeTipi";
            this.cmbOdemeTipi.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.cmbOdemeTipi.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.cmbOdemeTipi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbOdemeTipi.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbOdemeTipi.Size = new System.Drawing.Size(343, 20);
            this.cmbOdemeTipi.StatusBarAciklama = null;
            this.cmbOdemeTipi.StyleController = this.myDataLayoutControl1;
            this.cmbOdemeTipi.TabIndex = 1;
            //
            // txtBelgeNo
            //
            this.txtBelgeNo.EnterMoveNextControl = true;
            this.txtBelgeNo.Location = new System.Drawing.Point(105, 36);
            this.txtBelgeNo.Name = "txtBelgeNo";
            this.txtBelgeNo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtBelgeNo.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtBelgeNo.Properties.MaxLength = 20;
            this.txtBelgeNo.Size = new System.Drawing.Size(343, 20);
            this.txtBelgeNo.StatusBarAciklama = null;
            this.txtBelgeNo.StyleController = this.myDataLayoutControl1;
            this.txtBelgeNo.TabIndex = 2;
            //
            // txtVade
            //
            this.txtVade.EditValue = null;
            this.txtVade.EnterMoveNextControl = true;
            this.txtVade.Location = new System.Drawing.Point(105, 60);
            this.txtVade.Name = "txtVade";
            this.txtVade.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.txtVade.Properties.Appearance.Options.UseTextOptions = true;
            this.txtVade.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.txtVade.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtVade.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtVade.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.txtVade.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.txtVade.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret;
            this.txtVade.Size = new System.Drawing.Size(200, 20);
            this.txtVade.StatusBarAciklama = null;
            this.txtVade.StatusBarKisayol = "F4 :";
            this.txtVade.StatusBarKisayolAciklama = "Tarih Seç";
            this.txtVade.StyleController = this.myDataLayoutControl1;
            this.txtVade.TabIndex = 3;
            //
            // txtTutar
            //
            this.txtTutar.EnterMoveNextControl = true;
            this.txtTutar.Location = new System.Drawing.Point(105, 84);
            this.txtTutar.Name = "txtTutar";
            this.txtTutar.Size = new System.Drawing.Size(150, 20);
            this.txtTutar.StyleController = this.myDataLayoutControl1;
            this.txtTutar.TabIndex = 4;
            //
            // txtBanka
            //
            this.txtBanka.EnterMoveNextControl = true;
            this.txtBanka.Id = null;
            this.txtBanka.Location = new System.Drawing.Point(105, 108);
            this.txtBanka.Name = "txtBanka";
            this.txtBanka.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtBanka.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtBanka.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.txtBanka.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.txtBanka.Size = new System.Drawing.Size(343, 20);
            this.txtBanka.StatusBarAciklama = null;
            this.txtBanka.StatusBarKisayol = "F4 :";
            this.txtBanka.StatusBarKisayolAciklama = null;
            this.txtBanka.StyleController = this.myDataLayoutControl1;
            this.txtBanka.TabIndex = 5;
            //
            // txtAsilBorclu
            //
            this.txtAsilBorclu.EnterMoveNextControl = true;
            this.txtAsilBorclu.Location = new System.Drawing.Point(105, 132);
            this.txtAsilBorclu.Name = "txtAsilBorclu";
            this.txtAsilBorclu.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtAsilBorclu.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtAsilBorclu.Properties.MaxLength = 50;
            this.txtAsilBorclu.Size = new System.Drawing.Size(343, 20);
            this.txtAsilBorclu.StatusBarAciklama = null;
            this.txtAsilBorclu.StyleController = this.myDataLayoutControl1;
            this.txtAsilBorclu.TabIndex = 6;
            //
            // txtAciklama
            //
            this.txtAciklama.EnterMoveNextControl = true;
            this.txtAciklama.Location = new System.Drawing.Point(105, 156);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtAciklama.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtAciklama.Properties.MaxLength = 250;
            this.txtAciklama.Size = new System.Drawing.Size(343, 20);
            this.txtAciklama.StatusBarAciklama = null;
            this.txtAciklama.StyleController = this.myDataLayoutControl1;
            this.txtAciklama.TabIndex = 7;
            //
            // txtTaksitNo
            //
            this.txtTaksitNo.EditValue = 1;
            this.txtTaksitNo.EnterMoveNextControl = true;
            this.txtTaksitNo.Location = new System.Drawing.Point(105, 168);
            this.txtTaksitNo.Name = "txtTaksitNo";
            this.txtTaksitNo.Properties.MinValue = 1;
            this.txtTaksitNo.Size = new System.Drawing.Size(150, 20);
            this.txtTaksitNo.StatusBarAciklama = "Tek seferlik ödemede 1 bırakınız — taksitli ödemede kaçıncı taksit olduğunu giriniz.";
            this.txtTaksitNo.StyleController = this.myDataLayoutControl1;
            this.txtTaksitNo.TabIndex = 8;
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
            this.layoutControlItem7,
            this.layoutControlItem8});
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
            rowDefinition6.Height = 24D;
            rowDefinition6.SizeType = System.Windows.Forms.SizeType.Absolute;
            rowDefinition7.Height = 24D;
            rowDefinition7.SizeType = System.Windows.Forms.SizeType.Absolute;
            rowDefinition8.Height = 24D;
            rowDefinition8.SizeType = System.Windows.Forms.SizeType.Absolute;
            this.Root.OptionsTableLayoutGroup.RowDefinitions.AddRange(new DevExpress.XtraLayout.RowDefinition[] {
            rowDefinition1,
            rowDefinition2,
            rowDefinition3,
            rowDefinition4,
            rowDefinition5,
            rowDefinition6,
            rowDefinition7,
            rowDefinition8});
            this.Root.Size = new System.Drawing.Size(460, 192);
            this.Root.TextVisible = false;
            //
            // layoutControlItem1
            //
            this.layoutControlItem1.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem1.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem1.Control = this.cmbOdemeTipi;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.OptionsTableLayoutItem.RowIndex = 0;
            this.layoutControlItem1.Size = new System.Drawing.Size(460, 24);
            this.layoutControlItem1.Text = "Ödeme Tipi";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(90, 13);
            //
            // layoutControlItem2
            //
            this.layoutControlItem2.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem2.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem2.Control = this.txtBelgeNo;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.OptionsTableLayoutItem.RowIndex = 1;
            this.layoutControlItem2.Size = new System.Drawing.Size(460, 24);
            this.layoutControlItem2.Text = "Belge No";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(90, 13);
            //
            // layoutControlItem3
            //
            this.layoutControlItem3.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem3.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem3.Control = this.txtVade;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 48);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.OptionsTableLayoutItem.RowIndex = 2;
            this.layoutControlItem3.Size = new System.Drawing.Size(460, 24);
            this.layoutControlItem3.Text = "Vade";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(90, 13);
            //
            // layoutControlItem4
            //
            this.layoutControlItem4.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem4.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem4.Control = this.txtTutar;
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 72);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.OptionsTableLayoutItem.RowIndex = 3;
            this.layoutControlItem4.Size = new System.Drawing.Size(460, 24);
            this.layoutControlItem4.Text = "Tutar";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(90, 13);
            //
            // layoutControlItem5
            //
            this.layoutControlItem5.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem5.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem5.Control = this.txtBanka;
            this.layoutControlItem5.Location = new System.Drawing.Point(0, 96);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.OptionsTableLayoutItem.RowIndex = 4;
            this.layoutControlItem5.Size = new System.Drawing.Size(460, 24);
            this.layoutControlItem5.Text = "Banka";
            this.layoutControlItem5.TextSize = new System.Drawing.Size(90, 13);
            //
            // layoutControlItem6
            //
            this.layoutControlItem6.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem6.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem6.Control = this.txtAsilBorclu;
            this.layoutControlItem6.Location = new System.Drawing.Point(0, 120);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.OptionsTableLayoutItem.RowIndex = 5;
            this.layoutControlItem6.Size = new System.Drawing.Size(460, 24);
            this.layoutControlItem6.Text = "Asıl Borçlu";
            this.layoutControlItem6.TextSize = new System.Drawing.Size(90, 13);
            //
            // layoutControlItem7
            //
            this.layoutControlItem7.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem7.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem7.Control = this.txtAciklama;
            this.layoutControlItem7.Location = new System.Drawing.Point(0, 144);
            this.layoutControlItem7.Name = "layoutControlItem7";
            this.layoutControlItem7.OptionsTableLayoutItem.RowIndex = 6;
            this.layoutControlItem7.Size = new System.Drawing.Size(460, 24);
            this.layoutControlItem7.Text = "Açıklama";
            this.layoutControlItem7.TextSize = new System.Drawing.Size(90, 13);
            //
            // layoutControlItem8
            //
            this.layoutControlItem8.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem8.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem8.Control = this.txtTaksitNo;
            this.layoutControlItem8.Location = new System.Drawing.Point(0, 168);
            this.layoutControlItem8.Name = "layoutControlItem8";
            this.layoutControlItem8.OptionsTableLayoutItem.RowIndex = 7;
            this.layoutControlItem8.Size = new System.Drawing.Size(460, 24);
            this.layoutControlItem8.Text = "Taksit No";
            this.layoutControlItem8.TextSize = new System.Drawing.Size(90, 13);
            //
            // panelButtons
            //
            this.panelButtons.Controls.Add(this.btnTamam);
            this.panelButtons.Controls.Add(this.btnIptal);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 192);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(460, 52);
            this.panelButtons.TabIndex = 1;
            //
            // btnIptal
            //
            this.btnIptal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIptal.Location = new System.Drawing.Point(357, 11);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(90, 30);
            this.btnIptal.TabIndex = 6;
            this.btnIptal.Text = "İptal";
            //
            // btnTamam
            //
            this.btnTamam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTamam.Location = new System.Drawing.Point(257, 11);
            this.btnTamam.Name = "btnTamam";
            this.btnTamam.Size = new System.Drawing.Size(90, 30);
            this.btnTamam.TabIndex = 5;
            this.btnTamam.Text = "Tamam";
            //
            // CekSenetEkleForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 244);
            this.Controls.Add(this.myDataLayoutControl1);
            this.Controls.Add(this.panelButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CekSenetEkleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Çek/Senet Ekle";
            ((System.ComponentModel.ISupportInitialize)(this.myDataLayoutControl1)).EndInit();
            this.myDataLayoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cmbOdemeTipi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBelgeNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVade.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVade.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTutar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBanka.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAsilBorclu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTaksitNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private UserControls.Controls.MyDataLayoutControl myDataLayoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private UserControls.Controls.MyComboBoxEdit cmbOdemeTipi;
        private UserControls.Controls.MyTextEdit txtBelgeNo;
        private UserControls.Controls.MyDateEdit txtVade;
        private UserControls.Controls.MyParaEdit txtTutar;
        private UserControls.Controls.MyButtonEdit txtBanka;
        private UserControls.Controls.MyTextEdit txtAsilBorclu;
        private UserControls.Controls.MyTextEdit txtAciklama;
        private UserControls.Controls.MySpinEdit txtTaksitNo;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem8;
        private System.Windows.Forms.Panel panelButtons;
        private UserControls.Controls.MySimpleButton btnIptal;
        private UserControls.Controls.MySimpleButton btnTamam;
    }
}
