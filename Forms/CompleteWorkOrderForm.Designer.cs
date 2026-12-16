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
            this.SaveButton = new System.Windows.Forms.Button();
            this.CancelDialogButton = new System.Windows.Forms.Button();
            this.FieldsLayout.SuspendLayout();
            this.ButtonFlowPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // TitleLabel
            //
            this.TitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.TitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.TitleLabel.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.TitleLabel.Size = new System.Drawing.Size(500, 46);
            this.TitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.TabIndex = 0;
            //
            // FieldsLayout
            //
            this.FieldsLayout.ColumnCount = 1;
            this.FieldsLayout.RowCount = 12;
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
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
            this.FieldsLayout.Padding = new System.Windows.Forms.Padding(16, 0, 16, 10);
            this.FieldsLayout.Name = "FieldsLayout";
            this.FieldsLayout.TabIndex = 1;
            //
            // CompletionDateLabel
            //
            this.CompletionDateLabel.AutoSize = true;
            this.CompletionDateLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.CompletionDateLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.CompletionDateLabel.Text = "Completion date";
            this.CompletionDateLabel.Name = "CompletionDateLabel";
            this.CompletionDateLabel.TabIndex = 2;
            //
            // CompletionDatePicker
            //
            this.CompletionDatePicker.CustomFormat = "MMM dd, yyyy";
            this.CompletionDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.CompletionDatePicker.Size = new System.Drawing.Size(160, 25);
            this.CompletionDatePicker.Name = "CompletionDatePicker";
            this.CompletionDatePicker.TabIndex = 3;
            //
            // OutcomeLabel
            //
            this.OutcomeLabel.AutoSize = true;
            this.OutcomeLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.OutcomeLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.OutcomeLabel.Text = "Outcome";
            this.OutcomeLabel.Name = "OutcomeLabel";
            this.OutcomeLabel.TabIndex = 4;
            //
            // OutcomeComboBox
            //
            this.OutcomeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OutcomeComboBox.FormattingEnabled = true;
            this.OutcomeComboBox.Size = new System.Drawing.Size(220, 25);
            this.OutcomeComboBox.SelectedIndexChanged += new System.EventHandler(this.OutcomeComboBox_SelectedIndexChanged);
            this.OutcomeComboBox.Name = "OutcomeComboBox";
            this.OutcomeComboBox.TabIndex = 5;
            //
            // ConditionLabel
            //
            this.ConditionLabel.AutoSize = true;
            this.ConditionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ConditionLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.ConditionLabel.Text = "Condition after the repair";
            this.ConditionLabel.Name = "ConditionLabel";
            this.ConditionLabel.TabIndex = 6;
            //
            // ConditionComboBox
            //
            this.ConditionComboBox.Items.AddRange(new object[] {"Excellent", "Good", "Fair", "Poor"});
            this.ConditionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ConditionComboBox.Enabled = false;
            this.ConditionComboBox.FormattingEnabled = true;
            this.ConditionComboBox.Size = new System.Drawing.Size(220, 25);
            this.ConditionComboBox.Name = "ConditionComboBox";
            this.ConditionComboBox.TabIndex = 7;
            //
            // CostLabel
            //
            this.CostLabel.AutoSize = true;
            this.CostLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.CostLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.CostLabel.Text = "Repair cost";
            this.CostLabel.Name = "CostLabel";
            this.CostLabel.TabIndex = 8;
            //
            // CostNumericUpDown
            //
            this.CostNumericUpDown.DecimalPlaces = 2;
            this.CostNumericUpDown.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.CostNumericUpDown.Size = new System.Drawing.Size(130, 25);
            this.CostNumericUpDown.ThousandsSeparator = true;
            this.CostNumericUpDown.Name = "CostNumericUpDown";
            this.CostNumericUpDown.TabIndex = 9;
            //
            // ChargeLabel
            //
            this.ChargeLabel.AutoSize = true;
            this.ChargeLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ChargeLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.ChargeLabel.Text = "Charge to the borrower (0 = none)";
            this.ChargeLabel.Name = "ChargeLabel";
            this.ChargeLabel.TabIndex = 10;
            //
            // ChargeNumericUpDown
            //
            this.ChargeNumericUpDown.DecimalPlaces = 2;
            this.ChargeNumericUpDown.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.ChargeNumericUpDown.Size = new System.Drawing.Size(130, 25);
            this.ChargeNumericUpDown.ThousandsSeparator = true;
            this.ChargeNumericUpDown.Name = "ChargeNumericUpDown";
            this.ChargeNumericUpDown.TabIndex = 11;
            //
            // WorkPerformedLabel
            //
            this.WorkPerformedLabel.AutoSize = true;
            this.WorkPerformedLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.WorkPerformedLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.WorkPerformedLabel.Text = "Work performed";
            this.WorkPerformedLabel.Name = "WorkPerformedLabel";
            this.WorkPerformedLabel.TabIndex = 12;
            //
            // WorkPerformedTextBox
            //
            this.WorkPerformedTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WorkPerformedTextBox.MaxLength = 300;
            this.WorkPerformedTextBox.Multiline = true;
            this.WorkPerformedTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.WorkPerformedTextBox.Name = "WorkPerformedTextBox";
            this.WorkPerformedTextBox.TabIndex = 13;
            //
            // ButtonFlowPanel
            //
            this.ButtonFlowPanel.Controls.Add(this.CancelDialogButton);
            this.ButtonFlowPanel.Controls.Add(this.SaveButton);
            this.ButtonFlowPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ButtonFlowPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.ButtonFlowPanel.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.ButtonFlowPanel.Size = new System.Drawing.Size(100, 62);
            this.ButtonFlowPanel.Name = "ButtonFlowPanel";
            this.ButtonFlowPanel.TabIndex = 14;
            //
            // SaveButton
            //
            this.SaveButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.SaveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SaveButton.FlatAppearance.BorderSize = 0;
            this.SaveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveButton.ForeColor = System.Drawing.Color.White;
            this.SaveButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.SaveButton.Size = new System.Drawing.Size(120, 38);
            this.SaveButton.Text = "Save";
            this.SaveButton.UseVisualStyleBackColor = false;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.TabIndex = 15;
            //
            // CancelDialogButton
            //
            this.CancelDialogButton.BackColor = System.Drawing.Color.White;
            this.CancelDialogButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CancelDialogButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelDialogButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.CancelDialogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelDialogButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.CancelDialogButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.CancelDialogButton.Size = new System.Drawing.Size(110, 38);
            this.CancelDialogButton.Text = "Close";
            this.CancelDialogButton.UseVisualStyleBackColor = false;
            this.CancelDialogButton.Name = "CancelDialogButton";
            this.CancelDialogButton.TabIndex = 16;
            //
            // CompleteWorkOrderForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(500, 570);
            this.Controls.Add(this.FieldsLayout);
            this.Controls.Add(this.TitleLabel);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CompleteWorkOrderForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Complete Work Order";
            this.FieldsLayout.ResumeLayout(false);
            this.FieldsLayout.PerformLayout();
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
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
