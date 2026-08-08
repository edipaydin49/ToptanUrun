namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    partial class TarihAraligiSecForm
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
            this.myDataLayoutControl1 = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyDataLayoutControl();
            this.txtBaslangic = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyDateEdit();
            this.txtBitis = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyDateEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnIptal = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            this.btnGetir = new ToptanSatisTakip.UI.Win.UserControls.Controls.MySimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.myDataLayoutControl1)).BeginInit();
            this.myDataLayoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaslangic.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaslangic.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBitis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBitis.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            //
            // myDataLayoutControl1
            //
            this.myDataLayoutControl1.Controls.Add(this.txtBitis);
            this.myDataLayoutControl1.Controls.Add(this.txtBaslangic);
            this.myDataLayoutControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.myDataLayoutControl1.Location = new System.Drawing.Point(0, 0);
            this.myDataLayoutControl1.Name = "myDataLayoutControl1";
            this.myDataLayoutControl1.OptionsFocus.EnableAutoTabOrder = false;
            this.myDataLayoutControl1.Root = this.Root;
            this.myDataLayoutControl1.Size = new System.Drawing.Size(350, 76);
            this.myDataLayoutControl1.TabIndex = 0;
            this.myDataLayoutControl1.Text = "myDataLayoutControl1";
            //
            // txtBaslangic
            //
            this.txtBaslangic.EditValue = null;
            this.txtBaslangic.EnterMoveNextControl = true;
            this.txtBaslangic.Location = new System.Drawing.Point(105, 12);
            this.txtBaslangic.Name = "txtBaslangic";
            this.txtBaslangic.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.txtBaslangic.Properties.Appearance.Options.UseTextOptions = true;
            this.txtBaslangic.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.txtBaslangic.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtBaslangic.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtBaslangic.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.txtBaslangic.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.txtBaslangic.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret;
            this.txtBaslangic.Size = new System.Drawing.Size(150, 20);
            this.txtBaslangic.StatusBarAciklama = null;
            this.txtBaslangic.StyleController = this.myDataLayoutControl1;
            this.txtBaslangic.TabIndex = 1;
            //
            // txtBitis
            //
            this.txtBitis.EditValue = null;
            this.txtBitis.EnterMoveNextControl = true;
            this.txtBitis.Location = new System.Drawing.Point(105, 36);
            this.txtBitis.Name = "txtBitis";
            this.txtBitis.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.txtBitis.Properties.Appearance.Options.UseTextOptions = true;
            this.txtBitis.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.txtBitis.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtBitis.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtBitis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.txtBitis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.txtBitis.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret;
            this.txtBitis.Size = new System.Drawing.Size(150, 20);
            this.txtBitis.StatusBarAciklama = null;
            this.txtBitis.StyleController = this.myDataLayoutControl1;
            this.txtBitis.TabIndex = 2;
            //
            // Root
            //
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2});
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
            this.Root.OptionsTableLayoutGroup.RowDefinitions.AddRange(new DevExpress.XtraLayout.RowDefinition[] {
            rowDefinition1,
            rowDefinition2});
            this.Root.Size = new System.Drawing.Size(350, 76);
            this.Root.TextVisible = false;
            //
            // layoutControlItem1
            //
            this.layoutControlItem1.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem1.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem1.Control = this.txtBaslangic;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.OptionsTableLayoutItem.RowIndex = 0;
            this.layoutControlItem1.Size = new System.Drawing.Size(350, 24);
            this.layoutControlItem1.Text = "Başlangıç Tarihi";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(90, 13);
            //
            // layoutControlItem2
            //
            this.layoutControlItem2.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem2.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem2.Control = this.txtBitis;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.OptionsTableLayoutItem.RowIndex = 1;
            this.layoutControlItem2.Size = new System.Drawing.Size(350, 24);
            this.layoutControlItem2.Text = "Bitiş Tarihi";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(90, 13);
            //
            // panelButtons
            //
            this.panelButtons.Controls.Add(this.btnGetir);
            this.panelButtons.Controls.Add(this.btnIptal);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 76);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(350, 52);
            this.panelButtons.TabIndex = 1;
            //
            // btnIptal
            //
            this.btnIptal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIptal.Location = new System.Drawing.Point(247, 11);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(90, 30);
            this.btnIptal.TabIndex = 4;
            this.btnIptal.Text = "İptal";
            //
            // btnGetir
            //
            this.btnGetir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGetir.Location = new System.Drawing.Point(147, 11);
            this.btnGetir.Name = "btnGetir";
            this.btnGetir.Size = new System.Drawing.Size(90, 30);
            this.btnGetir.TabIndex = 3;
            this.btnGetir.Text = "Rapor Al";
            //
            // TarihAraligiSecForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(350, 128);
            this.Controls.Add(this.myDataLayoutControl1);
            this.Controls.Add(this.panelButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TarihAraligiSecForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tarih Aralığı Seçiniz";
            ((System.ComponentModel.ISupportInitialize)(this.myDataLayoutControl1)).EndInit();
            this.myDataLayoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtBaslangic.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaslangic.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBitis.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBitis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private UserControls.Controls.MyDataLayoutControl myDataLayoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private UserControls.Controls.MyDateEdit txtBaslangic;
        private UserControls.Controls.MyDateEdit txtBitis;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private System.Windows.Forms.Panel panelButtons;
        private UserControls.Controls.MySimpleButton btnIptal;
        private UserControls.Controls.MySimpleButton btnGetir;
    }
}
