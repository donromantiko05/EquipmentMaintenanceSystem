namespace EquipCheckoutMaintenance_System
{
    partial class StockAdjustmentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.components = new System.ComponentModel.Container();
            this.HeaderPanel = new System.Windows.Forms.Panel();
            this.HeaderSubtitleLabel = new System.Windows.Forms.Label();
            this.HeaderTitleLabel = new System.Windows.Forms.Label();
            this.HeaderDividerPanel = new System.Windows.Forms.Panel();
            this.ButtonBarPanel = new System.Windows.Forms.Panel();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SaveAdjustmentButton = new System.Windows.Forms.Button();
            this.CancelDialogButton = new System.Windows.Forms.Button();
            this.FieldsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.AssetTagLabel = new System.Windows.Forms.Label();
            this.AssetTagTextBox = new System.Windows.Forms.TextBox();
            this.EquipmentNameLabel = new System.Windows.Forms.Label();
            this.EquipmentNameTextBox = new System.Windows.Forms.TextBox();
            this.CurrentQuantityLabel = new System.Windows.Forms.Label();
            this.CurrentQuantityValueLabel = new System.Windows.Forms.Label();
            this.AdjustmentTypeLabel = new System.Windows.Forms.Label();
            this.AdjustmentTypeComboBox = new System.Windows.Forms.ComboBox();
            this.AdjustmentQuantityLabel = new System.Windows.Forms.Label();
            this.AdjustmentQuantityNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.AdjustmentDateLabel = new System.Windows.Forms.Label();
            this.AdjustmentDatePicker = new System.Windows.Forms.DateTimePicker();
            this.AdjustmentReasonLabel = new System.Windows.Forms.Label();
            this.AdjustmentReasonTextBox = new System.Windows.Forms.TextBox();
            this.AdjustmentErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.HeaderPanel.SuspendLayout();
            this.ButtonBarPanel.SuspendLayout();
            this.ButtonFlowPanel.SuspendLayout();
            this.FieldsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AdjustmentQuantityNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AdjustmentErrorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // HeaderPanel
            //
            this.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.HeaderPanel.Controls.Add(this.HeaderSubtitleLabel);
            this.HeaderPanel.Controls.Add(this.HeaderTitleLabel);
            this.HeaderPanel.Controls.Add(this.HeaderDividerPanel);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.HeaderPanel.Size = new System.Drawing.Size(560, 76);
            this.HeaderPanel.TabIndex = 2;
            //
            // HeaderSubtitleLabel
            //
            this.HeaderSubtitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.HeaderSubtitleLabel.Name = "HeaderSubtitleLabel";
            this.HeaderSubtitleLabel.Size = new System.Drawing.Size(512, 24);
            this.HeaderSubtitleLabel.TabIndex = 1;
            this.HeaderSubtitleLabel.Text = "Record a quantity change for an inventory item.";
            //
            // HeaderTitleLabel
            //
            this.HeaderTitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderTitleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.HeaderTitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.HeaderTitleLabel.Name = "HeaderTitleLabel";
            this.HeaderTitleLabel.Size = new System.Drawing.Size(512, 44);
            this.HeaderTitleLabel.TabIndex = 0;
            this.HeaderTitleLabel.Text = "Stock Adjustment";
            this.HeaderTitleLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // HeaderDividerPanel
            //
            this.HeaderDividerPanel.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.HeaderDividerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.HeaderDividerPanel.Name = "HeaderDividerPanel";
            this.HeaderDividerPanel.Size = new System.Drawing.Size(512, 1);
            this.HeaderDividerPanel.TabIndex = 2;
            //
            // ButtonBarPanel
            //
            this.ButtonBarPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ButtonBarPanel.Controls.Add(this.ButtonFlowPanel);
            this.ButtonBarPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonBarPanel.Name = "ButtonBarPanel";
            this.ButtonBarPanel.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
            this.ButtonBarPanel.Size = new System.Drawing.Size(560, 64);
            this.ButtonBarPanel.TabIndex = 1;
            //
            // ButtonFlowPanel
            //
            this.ButtonFlowPanel.Controls.Add(this.SaveAdjustmentButton);
            this.ButtonFlowPanel.Controls.Add(this.CancelDialogButton);
            this.ButtonFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ButtonFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.ButtonFlowPanel.Name = "ButtonFlowPanel";
            this.ButtonFlowPanel.TabIndex = 0;
            //
            // SaveAdjustmentButton
            //
            this.SaveAdjustmentButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.SaveAdjustmentButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SaveAdjustmentButton.FlatAppearance.BorderSize = 0;
            this.SaveAdjustmentButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveAdjustmentButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.SaveAdjustmentButton.ForeColor = System.Drawing.Color.White;
            this.SaveAdjustmentButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.SaveAdjustmentButton.Name = "SaveAdjustmentButton";
            this.SaveAdjustmentButton.Size = new System.Drawing.Size(150, 38);
            this.SaveAdjustmentButton.TabIndex = 0;
            this.SaveAdjustmentButton.Text = "Save Adjustment";
            this.SaveAdjustmentButton.UseVisualStyleBackColor = false;
            this.SaveAdjustmentButton.Click += new System.EventHandler(this.SaveAdjustmentButton_Click);
            //
            // CancelDialogButton
            //
            this.CancelDialogButton.BackColor = System.Drawing.Color.White;
            this.CancelDialogButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CancelDialogButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelDialogButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.CancelDialogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelDialogButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.CancelDialogButton.Margin = new System.Windows.Forms.Padding(0);
            this.CancelDialogButton.Name = "CancelDialogButton";
            this.CancelDialogButton.Size = new System.Drawing.Size(110, 38);
            this.CancelDialogButton.TabIndex = 1;
            this.CancelDialogButton.Text = "Cancel";
            this.CancelDialogButton.UseVisualStyleBackColor = false;
            //
            // FieldsLayout
            //
            this.FieldsLayout.ColumnCount = 2;
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FieldsLayout.Controls.Add(this.AssetTagLabel, 0, 0);
            this.FieldsLayout.Controls.Add(this.AssetTagTextBox, 1, 0);
            this.FieldsLayout.Controls.Add(this.EquipmentNameLabel, 0, 1);
            this.FieldsLayout.Controls.Add(this.EquipmentNameTextBox, 1, 1);
            this.FieldsLayout.Controls.Add(this.CurrentQuantityLabel, 0, 2);
            this.FieldsLayout.Controls.Add(this.CurrentQuantityValueLabel, 1, 2);
            this.FieldsLayout.Controls.Add(this.AdjustmentTypeLabel, 0, 3);
            this.FieldsLayout.Controls.Add(this.AdjustmentTypeComboBox, 1, 3);
            this.FieldsLayout.Controls.Add(this.AdjustmentQuantityLabel, 0, 4);
            this.FieldsLayout.Controls.Add(this.AdjustmentQuantityNumericUpDown, 1, 4);
            this.FieldsLayout.Controls.Add(this.AdjustmentDateLabel, 0, 5);
            this.FieldsLayout.Controls.Add(this.AdjustmentDatePicker, 1, 5);
            this.FieldsLayout.Controls.Add(this.AdjustmentReasonLabel, 0, 6);
            this.FieldsLayout.Controls.Add(this.AdjustmentReasonTextBox, 1, 6);
            this.FieldsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FieldsLayout.Name = "FieldsLayout";
            this.FieldsLayout.Padding = new System.Windows.Forms.Padding(21, 14, 21, 10);
            this.FieldsLayout.RowCount = 7;
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FieldsLayout.TabIndex = 0;
            //
            // AssetTagLabel
            //
            this.AssetTagLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.AssetTagLabel.AutoSize = true;
            this.AssetTagLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.AssetTagLabel.Name = "AssetTagLabel";
            this.AssetTagLabel.TabIndex = 0;
            this.AssetTagLabel.Text = "Asset Tag";
            //
            // AssetTagTextBox
            //
            this.AssetTagTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.AssetTagTextBox.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.AssetTagTextBox.Name = "AssetTagTextBox";
            this.AssetTagTextBox.ReadOnly = true;
            this.AssetTagTextBox.TabIndex = 1;
            this.AssetTagTextBox.Text = "EQ-0004";
            //
            // EquipmentNameLabel
            //
            this.EquipmentNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.EquipmentNameLabel.AutoSize = true;
            this.EquipmentNameLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.EquipmentNameLabel.Name = "EquipmentNameLabel";
            this.EquipmentNameLabel.TabIndex = 2;
            this.EquipmentNameLabel.Text = "Equipment";
            //
            // EquipmentNameTextBox
            //
            this.EquipmentNameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.EquipmentNameTextBox.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.EquipmentNameTextBox.Name = "EquipmentNameTextBox";
            this.EquipmentNameTextBox.ReadOnly = true;
            this.EquipmentNameTextBox.TabIndex = 3;
            this.EquipmentNameTextBox.Text = "Shure SM58 Microphone";
            //
            // CurrentQuantityLabel
            //
            this.CurrentQuantityLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CurrentQuantityLabel.AutoSize = true;
            this.CurrentQuantityLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.CurrentQuantityLabel.Name = "CurrentQuantityLabel";
            this.CurrentQuantityLabel.TabIndex = 4;
            this.CurrentQuantityLabel.Text = "Current Quantity";
            //
            // CurrentQuantityValueLabel
            //
            this.CurrentQuantityValueLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CurrentQuantityValueLabel.AutoSize = true;
            this.CurrentQuantityValueLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.CurrentQuantityValueLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.CurrentQuantityValueLabel.Name = "CurrentQuantityValueLabel";
            this.CurrentQuantityValueLabel.TabIndex = 5;
            this.CurrentQuantityValueLabel.Text = "12 units";
            //
            // AdjustmentTypeLabel
            //
            this.AdjustmentTypeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.AdjustmentTypeLabel.AutoSize = true;
            this.AdjustmentTypeLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.AdjustmentTypeLabel.Name = "AdjustmentTypeLabel";
            this.AdjustmentTypeLabel.TabIndex = 6;
            this.AdjustmentTypeLabel.Text = "Adjustment Type";
            //
            // AdjustmentTypeComboBox
            //
            this.AdjustmentTypeComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.AdjustmentTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AdjustmentTypeComboBox.FormattingEnabled = true;
            this.AdjustmentTypeComboBox.Items.AddRange(new object[] {
            "Add Stock",
            "Remove Stock",
            "Inventory Correction",
            "Write-off (Damaged / Lost)"});
            this.AdjustmentTypeComboBox.Name = "AdjustmentTypeComboBox";
            this.AdjustmentTypeComboBox.TabIndex = 7;
            this.AdjustmentTypeComboBox.SelectedIndexChanged += new System.EventHandler(this.AdjustmentTypeComboBox_SelectedIndexChanged);
            //
            // AdjustmentQuantityLabel
            //
            this.AdjustmentQuantityLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.AdjustmentQuantityLabel.AutoSize = true;
            this.AdjustmentQuantityLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.AdjustmentQuantityLabel.Name = "AdjustmentQuantityLabel";
            this.AdjustmentQuantityLabel.TabIndex = 8;
            this.AdjustmentQuantityLabel.Text = "Quantity";
            //
            // AdjustmentQuantityNumericUpDown
            //
            this.AdjustmentQuantityNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.AdjustmentQuantityNumericUpDown.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.AdjustmentQuantityNumericUpDown.Name = "AdjustmentQuantityNumericUpDown";
            this.AdjustmentQuantityNumericUpDown.Size = new System.Drawing.Size(120, 25);
            this.AdjustmentQuantityNumericUpDown.TabIndex = 9;
            this.AdjustmentQuantityNumericUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // AdjustmentDateLabel
            //
            this.AdjustmentDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.AdjustmentDateLabel.AutoSize = true;
            this.AdjustmentDateLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.AdjustmentDateLabel.Name = "AdjustmentDateLabel";
            this.AdjustmentDateLabel.TabIndex = 10;
            this.AdjustmentDateLabel.Text = "Adjustment Date";
            //
            // AdjustmentDatePicker
            //
            this.AdjustmentDatePicker.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.AdjustmentDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.AdjustmentDatePicker.Name = "AdjustmentDatePicker";
            this.AdjustmentDatePicker.Size = new System.Drawing.Size(160, 25);
            this.AdjustmentDatePicker.TabIndex = 11;
            //
            // AdjustmentReasonLabel
            //
            this.AdjustmentReasonLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.AdjustmentReasonLabel.AutoSize = true;
            this.AdjustmentReasonLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.AdjustmentReasonLabel.Margin = new System.Windows.Forms.Padding(3, 12, 3, 0);
            this.AdjustmentReasonLabel.Name = "AdjustmentReasonLabel";
            this.AdjustmentReasonLabel.TabIndex = 12;
            this.AdjustmentReasonLabel.Text = "Adjustment Reason";
            //
            // AdjustmentReasonTextBox
            //
            this.AdjustmentReasonTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AdjustmentReasonTextBox.Margin = new System.Windows.Forms.Padding(3, 9, 18, 3);
            this.AdjustmentReasonTextBox.MaxLength = 300;
            this.AdjustmentReasonTextBox.Multiline = true;
            this.AdjustmentReasonTextBox.Name = "AdjustmentReasonTextBox";
            this.AdjustmentReasonTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.AdjustmentReasonTextBox.TabIndex = 13;
            // 
            // AdjustmentErrorProvider
            // 
            this.AdjustmentErrorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.AdjustmentErrorProvider.ContainerControl = this;
            //
            // StockAdjustmentForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(560, 520);
            this.Controls.Add(this.FieldsLayout);
            this.Controls.Add(this.ButtonBarPanel);
            this.Controls.Add(this.HeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StockAdjustmentForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Stock Adjustment";
            this.HeaderPanel.ResumeLayout(false);
            this.ButtonBarPanel.ResumeLayout(false);
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
            this.FieldsLayout.ResumeLayout(false);
            this.FieldsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AdjustmentQuantityNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AdjustmentErrorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.Label HeaderSubtitleLabel;
        private System.Windows.Forms.Label HeaderTitleLabel;
        private System.Windows.Forms.Panel HeaderDividerPanel;
        private System.Windows.Forms.Panel ButtonBarPanel;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button SaveAdjustmentButton;
        private System.Windows.Forms.Button CancelDialogButton;
        private System.Windows.Forms.TableLayoutPanel FieldsLayout;
        private System.Windows.Forms.Label AssetTagLabel;
        private System.Windows.Forms.TextBox AssetTagTextBox;
        private System.Windows.Forms.Label EquipmentNameLabel;
        private System.Windows.Forms.TextBox EquipmentNameTextBox;
        private System.Windows.Forms.Label CurrentQuantityLabel;
        private System.Windows.Forms.Label CurrentQuantityValueLabel;
        private System.Windows.Forms.Label AdjustmentTypeLabel;
        private System.Windows.Forms.ComboBox AdjustmentTypeComboBox;
        private System.Windows.Forms.Label AdjustmentQuantityLabel;
        private System.Windows.Forms.NumericUpDown AdjustmentQuantityNumericUpDown;
        private System.Windows.Forms.Label AdjustmentDateLabel;
        private System.Windows.Forms.DateTimePicker AdjustmentDatePicker;
        private System.Windows.Forms.Label AdjustmentReasonLabel;
        private System.Windows.Forms.TextBox AdjustmentReasonTextBox;
        private System.Windows.Forms.ErrorProvider AdjustmentErrorProvider;
    }
}
