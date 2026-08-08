namespace ToptanSatisTakip.UI.Win.Forms.SatinAlmaIrsaliyeForms
{
    partial class SatinAlmaIrsaliyeEditForm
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
            DevExpress.XtraLayout.ColumnDefinition columnDefinition2 = new DevExpress.XtraLayout.ColumnDefinition();
            DevExpress.XtraLayout.ColumnDefinition columnDefinition3 = new DevExpress.XtraLayout.ColumnDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition1 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition2 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition3 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition4 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition5 = new DevExpress.XtraLayout.RowDefinition();
            this.myDataLayoutControl1 = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyDataLayoutControl();
            this.txtAciklama = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyMemoEdit();
            this.txtIrsaliyeTarihi = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyDateEdit();
            this.txtSube = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyButtonEdit();
            this.txtCari = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyButtonEdit();
            this.txtIrsaliyeNo = new ToptanSatisTakip.UI.Win.UserControls.Controls.MyKodTextEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.satinAlmaIrsaliyeKalemleriTable = new ToptanSatisTakip.UI.Win.UserControls.UserControl.SatinAlmaIrsaliyeEditFormTable.SatinAlmaIrsaliyeKalemleriTable();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.myDataLayoutControl1)).BeginInit();
            this.myDataLayoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIrsaliyeTarihi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIrsaliyeTarihi.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSube.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCari.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIrsaliyeNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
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
            this.ribbonControl.Size = new System.Drawing.Size(650, 135);
            this.ribbonControl.Toolbar.ShowCustomizeItem = false;
            // 
            // myDataLayoutControl1
            // 
            this.myDataLayoutControl1.Controls.Add(this.txtAciklama);
            this.myDataLayoutControl1.Controls.Add(this.txtIrsaliyeTarihi);
            this.myDataLayoutControl1.Controls.Add(this.txtSube);
            this.myDataLayoutControl1.Controls.Add(this.txtCari);
            this.myDataLayoutControl1.Controls.Add(this.txtIrsaliyeNo);
            this.myDataLayoutControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.myDataLayoutControl1.Location = new System.Drawing.Point(0, 135);
            this.myDataLayoutControl1.Name = "myDataLayoutControl1";
            this.myDataLayoutControl1.OptionsFocus.EnableAutoTabOrder = false;
            this.myDataLayoutControl1.Root = this.Root;
            this.myDataLayoutControl1.Size = new System.Drawing.Size(650, 160);
            this.myDataLayoutControl1.TabIndex = 2;
            this.myDataLayoutControl1.Text = "myDataLayoutControl1";
            // 
            // txtAciklama
            // 
            this.txtAciklama.EnterMoveNextControl = true;
            this.txtAciklama.Location = new System.Drawing.Point(88, 108);
            this.txtAciklama.MenuManager = this.ribbonControl;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtAciklama.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtAciklama.Properties.MaxLength = 500;
            this.txtAciklama.Size = new System.Drawing.Size(460, 40);
            this.txtAciklama.StatusBarAciklama = "Açıklama Giriniz.";
            this.txtAciklama.StyleController = this.myDataLayoutControl1;
            this.txtAciklama.TabIndex = 7;
            // 
            // txtIrsaliyeTarihi
            // 
            this.txtIrsaliyeTarihi.EditValue = null;
            this.txtIrsaliyeTarihi.EnterMoveNextControl = true;
            this.txtIrsaliyeTarihi.Location = new System.Drawing.Point(88, 84);
            this.txtIrsaliyeTarihi.MenuManager = this.ribbonControl;
            this.txtIrsaliyeTarihi.Name = "txtIrsaliyeTarihi";
            this.txtIrsaliyeTarihi.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.txtIrsaliyeTarihi.Properties.Appearance.Options.UseTextOptions = true;
            this.txtIrsaliyeTarihi.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.txtIrsaliyeTarihi.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtIrsaliyeTarihi.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtIrsaliyeTarihi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.txtIrsaliyeTarihi.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.txtIrsaliyeTarihi.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret;
            this.txtIrsaliyeTarihi.Size = new System.Drawing.Size(220, 20);
            this.txtIrsaliyeTarihi.StatusBarAciklama = null;
            this.txtIrsaliyeTarihi.StatusBarKisayol = "F4 :";
            this.txtIrsaliyeTarihi.StatusBarKisayolAciklama = "Tarih Seç";
            this.txtIrsaliyeTarihi.StyleController = this.myDataLayoutControl1;
            this.txtIrsaliyeTarihi.TabIndex = 6;
            // 
            // txtSube
            // 
            this.txtSube.EnterMoveNextControl = true;
            this.txtSube.Id = null;
            this.txtSube.Location = new System.Drawing.Point(88, 60);
            this.txtSube.MenuManager = this.ribbonControl;
            this.txtSube.Name = "txtSube";
            this.txtSube.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtSube.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtSube.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.txtSube.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.txtSube.Size = new System.Drawing.Size(220, 20);
            this.txtSube.StatusBarAciklama = null;
            this.txtSube.StatusBarKisayol = "F4 :";
            this.txtSube.StatusBarKisayolAciklama = null;
            this.txtSube.StyleController = this.myDataLayoutControl1;
            this.txtSube.TabIndex = 5;
            // 
            // txtCari
            // 
            this.txtCari.EnterMoveNextControl = true;
            this.txtCari.Id = null;
            this.txtCari.Location = new System.Drawing.Point(88, 36);
            this.txtCari.MenuManager = this.ribbonControl;
            this.txtCari.Name = "txtCari";
            this.txtCari.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtCari.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtCari.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.txtCari.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.txtCari.Size = new System.Drawing.Size(220, 20);
            this.txtCari.StatusBarAciklama = null;
            this.txtCari.StatusBarKisayol = "F4 :";
            this.txtCari.StatusBarKisayolAciklama = null;
            this.txtCari.StyleController = this.myDataLayoutControl1;
            this.txtCari.TabIndex = 4;
            // 
            // txtIrsaliyeNo
            // 
            this.txtIrsaliyeNo.EnterMoveNextControl = true;
            this.txtIrsaliyeNo.Location = new System.Drawing.Point(88, 12);
            this.txtIrsaliyeNo.MenuManager = this.ribbonControl;
            this.txtIrsaliyeNo.Name = "txtIrsaliyeNo";
            this.txtIrsaliyeNo.Properties.Appearance.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.txtIrsaliyeNo.Properties.Appearance.Options.UseBackColor = true;
            this.txtIrsaliyeNo.Properties.Appearance.Options.UseTextOptions = true;
            this.txtIrsaliyeNo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.txtIrsaliyeNo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.LightCyan;
            this.txtIrsaliyeNo.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtIrsaliyeNo.Properties.MaxLength = 40;
            this.txtIrsaliyeNo.Size = new System.Drawing.Size(220, 20);
            this.txtIrsaliyeNo.StatusBarAciklama = "Kod Giriniz";
            this.txtIrsaliyeNo.StyleController = this.myDataLayoutControl1;
            this.txtIrsaliyeNo.TabIndex = 3;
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
            columnDefinition1.SizeType = System.Windows.Forms.SizeType.Absolute;
            columnDefinition1.Width = 300D;
            columnDefinition2.SizeType = System.Windows.Forms.SizeType.Percent;
            columnDefinition2.Width = 100D;
            columnDefinition3.SizeType = System.Windows.Forms.SizeType.Absolute;
            columnDefinition3.Width = 90D;
            this.Root.OptionsTableLayoutGroup.ColumnDefinitions.AddRange(new DevExpress.XtraLayout.ColumnDefinition[] {
            columnDefinition1,
            columnDefinition2,
            columnDefinition3});
            rowDefinition1.Height = 24D;
            rowDefinition1.SizeType = System.Windows.Forms.SizeType.Absolute;
            rowDefinition2.Height = 24D;
            rowDefinition2.SizeType = System.Windows.Forms.SizeType.Absolute;
            rowDefinition3.Height = 24D;
            rowDefinition3.SizeType = System.Windows.Forms.SizeType.Absolute;
            rowDefinition4.Height = 24D;
            rowDefinition4.SizeType = System.Windows.Forms.SizeType.Absolute;
            rowDefinition5.Height = 40D;
            rowDefinition5.SizeType = System.Windows.Forms.SizeType.Absolute;
            this.Root.OptionsTableLayoutGroup.RowDefinitions.AddRange(new DevExpress.XtraLayout.RowDefinition[] {
            rowDefinition1,
            rowDefinition2,
            rowDefinition3,
            rowDefinition4,
            rowDefinition5});
            this.Root.Size = new System.Drawing.Size(650, 160);
            this.Root.TextVisible = false;
            // 
            // satinAlmaIrsaliyeKalemleriTable
            // 
            this.satinAlmaIrsaliyeKalemleriTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.satinAlmaIrsaliyeKalemleriTable.Location = new System.Drawing.Point(0, 295);
            this.satinAlmaIrsaliyeKalemleriTable.Name = "satinAlmaIrsaliyeKalemleriTable";
            this.satinAlmaIrsaliyeKalemleriTable.Size = new System.Drawing.Size(650, 214);
            this.satinAlmaIrsaliyeKalemleriTable.TabIndex = 3;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem1.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem1.Control = this.txtIrsaliyeNo;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(300, 24);
            this.layoutControlItem1.Text = "İrsaliye No";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(64, 13);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem2.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem2.Control = this.txtCari;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.OptionsTableLayoutItem.RowIndex = 1;
            this.layoutControlItem2.Size = new System.Drawing.Size(300, 24);
            this.layoutControlItem2.Text = "Tedarikçi";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(64, 13);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem3.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem3.Control = this.txtSube;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 48);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.OptionsTableLayoutItem.RowIndex = 2;
            this.layoutControlItem3.Size = new System.Drawing.Size(300, 24);
            this.layoutControlItem3.Text = "Şube";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(64, 13);
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem4.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem4.Control = this.txtIrsaliyeTarihi;
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 72);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.OptionsTableLayoutItem.RowIndex = 3;
            this.layoutControlItem4.Size = new System.Drawing.Size(300, 24);
            this.layoutControlItem4.Text = "İrsaliye Tarihi";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(64, 13);
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.AppearanceItemCaption.ForeColor = System.Drawing.Color.Maroon;
            this.layoutControlItem5.AppearanceItemCaption.Options.UseForeColor = true;
            this.layoutControlItem5.Control = this.txtAciklama;
            this.layoutControlItem5.Location = new System.Drawing.Point(0, 96);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.OptionsTableLayoutItem.ColumnSpan = 2;
            this.layoutControlItem5.OptionsTableLayoutItem.RowIndex = 4;
            this.layoutControlItem5.Size = new System.Drawing.Size(540, 44);
            this.layoutControlItem5.Text = "Açıklama";
            this.layoutControlItem5.TextSize = new System.Drawing.Size(64, 13);
            // 
            // SatinAlmaIrsaliyeEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 533);
            this.Controls.Add(this.satinAlmaIrsaliyeKalemleriTable);
            this.Controls.Add(this.myDataLayoutControl1);
            this.IconOptions.ShowIcon = false;
            this.Name = "SatinAlmaIrsaliyeEditForm";
            this.Text = "Satın Alma İrsaliye Kartı";
            this.Controls.SetChildIndex(this.ribbonControl, 0);
            this.Controls.SetChildIndex(this.myDataLayoutControl1, 0);
            this.Controls.SetChildIndex(this.satinAlmaIrsaliyeKalemleriTable, 0);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.myDataLayoutControl1)).EndInit();
            this.myDataLayoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIrsaliyeTarihi.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIrsaliyeTarihi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSube.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCari.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIrsaliyeNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UserControls.Controls.MyDataLayoutControl myDataLayoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private UserControls.Controls.MyMemoEdit txtAciklama;
        private UserControls.Controls.MyDateEdit txtIrsaliyeTarihi;
        private UserControls.Controls.MyButtonEdit txtSube;
        private UserControls.Controls.MyButtonEdit txtCari;
        private UserControls.Controls.MyKodTextEdit txtIrsaliyeNo;
        private UserControls.UserControl.SatinAlmaIrsaliyeEditFormTable.SatinAlmaIrsaliyeKalemleriTable satinAlmaIrsaliyeKalemleriTable;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
    }
}
