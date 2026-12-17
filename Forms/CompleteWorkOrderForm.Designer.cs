namespace EquipCheckoutMaintenance_System
{
    partial class CompleteWorkOrderForm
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
            this.TitleLabel = new System.Windows.Forms.Label();
            this.FieldsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.CompletionDateLabel = new System.Windows.Forms.Label();
            this.CompletionDatePicker = new System.Windows.Forms.DateTimePicker();
            this.OutcomeLabel = new System.Windows.Forms.Label();
            this.OutcomeComboBox = new System.Windows.Forms.ComboBox();
            this.ConditionLabel = new System.Windows.Forms.Label();
            this.ConditionComboBox = new System.Windows.Forms.ComboBox();
            this.CostLabel = new System.Windows.Forms.Label();
            this.CostNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.ChargeLabel = new System.Windows.Forms.Label();
            this.ChargeNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.WorkPerformedLabel = new System.Windows.Forms.Label();
            this.WorkPerformedTextBox = new System.Windows.Forms.TextBox();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.CancelDialogButton = new System.Windows.Forms.Button();
            this.SaveButton = new System.Windows.Forms.Button();
            this.FieldsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CostNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ChargeNumericUpDown)).BeginInit();
            this.ButtonFlowPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // TitleLabel
            // 
            this.TitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.TitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.TitleLabel.Location = new System.Drawing.Point(0, 0);
            this.TitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.TitleLabel.Size = new System.Drawing.Size(625, 58);
            this.TitleLabel.TabIndex = 0;
            this.TitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FieldsLayout
            // 
            this.FieldsLayout.ColumnCount = 1;
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.FieldsLayout.Controls.Add(this.CompletionDateLabel, 0, 0);
            this.FieldsLayout.Controls.Add(this.CompletionDatePicker, 0, 1);
            this.FieldsLayout.Controls.Add(this.OutcomeLabel, 0, 2);
            this.FieldsLayout.Controls.Add(this.OutcomeComboBox, 0, 3);
            this.FieldsLayout.Controls.Add(this.ConditionLabel, 0, 4);
            this.FieldsLayout.Controls.Add(this.ConditionComboBox, 0, 5);
            this.FieldsLayout.Controls.Add(this.CostLabel, 0, 6);
            this.FieldsLayout.Controls.Add(this.CostNumericUpDown, 0, 7);
            this.FieldsLayout.Controls.Add(this.ChargeLabel, 0, 8);
            this.FieldsLayout.Controls.Add(this.ChargeNumericUpDown, 0, 9);
            this.FieldsLayout.Controls.Add(this.WorkPerformedLabel, 0, 10);
            this.FieldsLayout.Controls.Add(this.WorkPerformedTextBox, 0, 11);
            this.FieldsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FieldsLayout.Location = new System.Drawing.Point(0, 58);
            this.FieldsLayout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.FieldsLayout.Name = "FieldsLayout";
            this.FieldsLayout.Padding = new System.Windows.Forms.Padding(20, 0, 20, 12);
            this.FieldsLayout.RowCount = 12;
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FieldsLayout.Size = new System.Drawing.Size(625, 576);
            this.FieldsLayout.TabIndex = 1;
            // 
            // CompletionDateLabel
            // 
            this.CompletionDateLabel.AutoSize = true;
            this.CompletionDateLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.CompletionDateLabel.Location = new System.Drawing.Point(24, 10);
            this.CompletionDateLabel.Margin = new System.Windows.Forms.Padding(4, 10, 4, 2);
            this.CompletionDateLabel.Name = "CompletionDateLabel";
            this.CompletionDateLabel.Size = new System.Drawing.Size(138, 23);
            this.CompletionDateLabel.TabIndex = 2;
            this.CompletionDateLabel.Text = "Completion date";
            // 
            // CompletionDatePicker
            // 
            this.CompletionDatePicker.CustomFormat = "MMM dd, yyyy";
            this.CompletionDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.CompletionDatePicker.Location = new System.Drawing.Point(24, 39);
            this.CompletionDatePicker.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CompletionDatePicker.Name = "CompletionDatePicker";
            this.CompletionDatePicker.Size = new System.Drawing.Size(199, 29);
            this.CompletionDatePicker.TabIndex = 3;
            // 
            // OutcomeLabel
            // 
            this.OutcomeLabel.AutoSize = true;
            this.OutcomeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.OutcomeLabel.Location = new System.Drawing.Point(24, 82);
            this.OutcomeLabel.Margin = new System.Windows.Forms.Padding(4, 10, 4, 2);
            this.OutcomeLabel.Name = "OutcomeLabel";
            this.OutcomeLabel.Size = new System.Drawing.Size(81, 23);
            this.OutcomeLabel.TabIndex = 4;
            this.OutcomeLabel.Text = "Outcome";
            // 
            // OutcomeComboBox
            // 
            this.OutcomeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OutcomeComboBox.FormattingEnabled = true;
            this.OutcomeComboBox.Location = new System.Drawing.Point(24, 111);
            this.OutcomeComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.OutcomeComboBox.Name = "OutcomeComboBox";
            this.OutcomeComboBox.Size = new System.Drawing.Size(274, 29);
            this.OutcomeComboBox.TabIndex = 5;
            this.OutcomeComboBox.SelectedIndexChanged += new System.EventHandler(this.OutcomeComboBox_SelectedIndexChanged);
            // 
            // ConditionLabel
            // 
            this.ConditionLabel.AutoSize = true;
            this.ConditionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.ConditionLabel.Location = new System.Drawing.Point(24, 154);
            this.ConditionLabel.Margin = new System.Windows.Forms.Padding(4, 10, 4, 2);
            this.ConditionLabel.Name = "ConditionLabel";
            this.ConditionLabel.Size = new System.Drawing.Size(204, 23);
            this.ConditionLabel.TabIndex = 6;
            this.ConditionLabel.Text = "Condition after the repair";
            // 
            // ConditionComboBox
            // 
            this.ConditionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ConditionComboBox.Enabled = false;
            this.ConditionComboBox.FormattingEnabled = true;
            this.ConditionComboBox.Items.AddRange(new object[] {
            "Excellent",
            "Good",
            "Fair",
            "Poor"});
            this.ConditionComboBox.Location = new System.Drawing.Point(24, 183);
            this.ConditionComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ConditionComboBox.Name = "ConditionComboBox";
            this.ConditionComboBox.Size = new System.Drawing.Size(274, 29);
            this.ConditionComboBox.TabIndex = 7;
            // 
            // CostLabel
            // 
            this.CostLabel.AutoSize = true;
            this.CostLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.CostLabel.Location = new System.Drawing.Point(24, 226);
            this.CostLabel.Margin = new System.Windows.Forms.Padding(4, 10, 4, 2);
            this.CostLabel.Name = "CostLabel";
            this.CostLabel.Size = new System.Drawing.Size(94, 23);
            this.CostLabel.TabIndex = 8;
            this.CostLabel.Text = "Repair cost";
            // 
            // CostNumericUpDown
            // 
            this.CostNumericUpDown.DecimalPlaces = 2;
            this.CostNumericUpDown.Location = new System.Drawing.Point(24, 255);
            this.CostNumericUpDown.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CostNumericUpDown.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.CostNumericUpDown.Name = "CostNumericUpDown";
            this.CostNumericUpDown.Size = new System.Drawing.Size(162, 29);
            this.CostNumericUpDown.TabIndex = 9;
            this.CostNumericUpDown.ThousandsSeparator = true;
            // 
            // ChargeLabel
            // 
            this.ChargeLabel.AutoSize = true;
            this.ChargeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.ChargeLabel.Location = new System.Drawing.Point(24, 298);
            this.ChargeLabel.Margin = new System.Windows.Forms.Padding(4, 10, 4, 2);
            this.ChargeLabel.Name = "ChargeLabel";
            this.ChargeLabel.Size = new System.Drawing.Size(275, 23);
            this.ChargeLabel.TabIndex = 10;
            this.ChargeLabel.Text = "Charge to the borrower (0 = none)";
            // 
            // ChargeNumericUpDown
            // 
            this.ChargeNumericUpDown.DecimalPlaces = 2;
            this.ChargeNumericUpDown.Location = new System.Drawing.Point(24, 327);
            this.ChargeNumericUpDown.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ChargeNumericUpDown.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.ChargeNumericUpDown.Name = "ChargeNumericUpDown";
            this.ChargeNumericUpDown.Size = new System.Drawing.Size(162, 29);
            this.ChargeNumericUpDown.TabIndex = 11;
            this.ChargeNumericUpDown.ThousandsSeparator = true;
            // 
            // WorkPerformedLabel
            // 
            this.WorkPerformedLabel.AutoSize = true;
            this.WorkPerformedLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.WorkPerformedLabel.Location = new System.Drawing.Point(24, 370);
            this.WorkPerformedLabel.Margin = new System.Windows.Forms.Padding(4, 10, 4, 2);
            this.WorkPerformedLabel.Name = "WorkPerformedLabel";
            this.WorkPerformedLabel.Size = new System.Drawing.Size(134, 23);
            this.WorkPerformedLabel.TabIndex = 12;
            this.WorkPerformedLabel.Text = "Work performed";
            // 
            // WorkPerformedTextBox
            // 
            this.WorkPerformedTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WorkPerformedTextBox.Location = new System.Drawing.Point(24, 399);
            this.WorkPerformedTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.WorkPerformedTextBox.MaxLength = 300;
            this.WorkPerformedTextBox.Multiline = true;
            this.WorkPerformedTextBox.Name = "WorkPerformedTextBox";
            this.WorkPerformedTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.WorkPerformedTextBox.Size = new System.Drawing.Size(577, 161);
            this.WorkPerformedTextBox.TabIndex = 13;
            // 
            // ButtonFlowPanel
            // 
            this.ButtonFlowPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ButtonFlowPanel.Controls.Add(this.CancelDialogButton);
            this.ButtonFlowPanel.Controls.Add(this.SaveButton);
            this.ButtonFlowPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.ButtonFlowPanel.Location = new System.Drawing.Point(0, 634);
            this.ButtonFlowPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ButtonFlowPanel.Name = "ButtonFlowPanel";
            this.ButtonFlowPanel.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.ButtonFlowPanel.Size = new System.Drawing.Size(625, 78);
            this.ButtonFlowPanel.TabIndex = 14;
            // 
            // CancelDialogButton
            // 
            this.CancelDialogButton.BackColor = System.Drawing.Color.White;
            this.CancelDialogButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CancelDialogButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelDialogButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.CancelDialogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelDialogButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.CancelDialogButton.Location = new System.Drawing.Point(447, 15);
            this.CancelDialogButton.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.CancelDialogButton.Name = "CancelDialogButton";
            this.CancelDialogButton.Size = new System.Drawing.Size(138, 48);
            this.CancelDialogButton.TabIndex = 16;
            this.CancelDialogButton.Text = "Close";
            this.CancelDialogButton.UseVisualStyleBackColor = false;
            // 
            // SaveButton
            // 
            this.SaveButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.SaveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SaveButton.FlatAppearance.BorderSize = 0;
            this.SaveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveButton.ForeColor = System.Drawing.Color.White;
            this.SaveButton.Location = new System.Drawing.Point(287, 15);
            this.SaveButton.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(150, 48);
            this.SaveButton.TabIndex = 15;
            this.SaveButton.Text = "Save";
            this.SaveButton.UseVisualStyleBackColor = false;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // CompleteWorkOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(625, 712);
            this.Controls.Add(this.FieldsLayout);
            this.Controls.Add(this.TitleLabel);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CompleteWorkOrderForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Complete Work Order";
            this.FieldsLayout.ResumeLayout(false);
            this.FieldsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CostNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ChargeNumericUpDown)).EndInit();
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.TableLayoutPanel FieldsLayout;
        private System.Windows.Forms.Label CompletionDateLabel;
        private System.Windows.Forms.DateTimePicker CompletionDatePicker;
        private System.Windows.Forms.Label OutcomeLabel;
        private System.Windows.Forms.ComboBox OutcomeComboBox;
        private System.Windows.Forms.Label ConditionLabel;
        private System.Windows.Forms.ComboBox ConditionComboBox;
        private System.Windows.Forms.Label CostLabel;
        private System.Windows.Forms.NumericUpDown CostNumericUpDown;
        private System.Windows.Forms.Label ChargeLabel;
        private System.Windows.Forms.NumericUpDown ChargeNumericUpDown;
        private System.Windows.Forms.Label WorkPerformedLabel;
        private System.Windows.Forms.TextBox WorkPerformedTextBox;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button CancelDialogButton;
    }
}
