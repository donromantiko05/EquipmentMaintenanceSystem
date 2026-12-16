namespace EquipCheckoutMaintenance_System
{
    partial class PenaltyRuleForm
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
            this.FieldsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.RateLabel = new System.Windows.Forms.Label();
            this.RateNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.GraceDaysLabel = new System.Windows.Forms.Label();
            this.GraceDaysNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.HintLabel = new System.Windows.Forms.Label();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SaveButton = new System.Windows.Forms.Button();
            this.CancelDialogButton = new System.Windows.Forms.Button();
            this.FieldsLayout.SuspendLayout();
            this.ButtonFlowPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // FieldsLayout
            //
            this.FieldsLayout.ColumnCount = 1;
            this.FieldsLayout.RowCount = 5;
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.Controls.Add(this.RateLabel, 0, 0);
            this.FieldsLayout.Controls.Add(this.RateNumericUpDown, 0, 1);
            this.FieldsLayout.Controls.Add(this.GraceDaysLabel, 0, 2);
            this.FieldsLayout.Controls.Add(this.GraceDaysNumericUpDown, 0, 3);
            this.FieldsLayout.Controls.Add(this.HintLabel, 0, 4);
            this.FieldsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FieldsLayout.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.FieldsLayout.Name = "FieldsLayout";
            this.FieldsLayout.TabIndex = 0;
            //
            // RateLabel
            //
            this.RateLabel.AutoSize = true;
            this.RateLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.RateLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.RateLabel.Text = "Penalty for each late day";
            this.RateLabel.Name = "RateLabel";
            this.RateLabel.TabIndex = 1;
            //
            // RateNumericUpDown
            //
            this.RateNumericUpDown.DecimalPlaces = 2;
            this.RateNumericUpDown.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.RateNumericUpDown.Size = new System.Drawing.Size(130, 25);
            this.RateNumericUpDown.ThousandsSeparator = true;
            this.RateNumericUpDown.Name = "RateNumericUpDown";
            this.RateNumericUpDown.TabIndex = 2;
            //
            // GraceDaysLabel
            //
            this.GraceDaysLabel.AutoSize = true;
            this.GraceDaysLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.GraceDaysLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.GraceDaysLabel.Text = "Free late days (grace period)";
            this.GraceDaysLabel.Name = "GraceDaysLabel";
            this.GraceDaysLabel.TabIndex = 3;
            //
            // GraceDaysNumericUpDown
            //
            this.GraceDaysNumericUpDown.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.GraceDaysNumericUpDown.Size = new System.Drawing.Size(130, 25);
            this.GraceDaysNumericUpDown.Name = "GraceDaysNumericUpDown";
            this.GraceDaysNumericUpDown.TabIndex = 4;
            //
            // HintLabel
            //
            this.HintLabel.AutoSize = true;
            this.HintLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.HintLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.HintLabel.Text = "Used for returns from now on. Old penalties do not change.";
            this.HintLabel.Name = "HintLabel";
            this.HintLabel.TabIndex = 5;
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
            this.ButtonFlowPanel.TabIndex = 6;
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
            this.SaveButton.TabIndex = 7;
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
            this.CancelDialogButton.Text = "Cancel";
            this.CancelDialogButton.UseVisualStyleBackColor = false;
            this.CancelDialogButton.Name = "CancelDialogButton";
            this.CancelDialogButton.TabIndex = 8;
            //
            // PenaltyRuleForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(400, 250);
            this.Controls.Add(this.FieldsLayout);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PenaltyRuleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Late Penalty Rule";
            this.FieldsLayout.ResumeLayout(false);
            this.FieldsLayout.PerformLayout();
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel FieldsLayout;
        private System.Windows.Forms.Label RateLabel;
        private System.Windows.Forms.NumericUpDown RateNumericUpDown;
        private System.Windows.Forms.Label GraceDaysLabel;
        private System.Windows.Forms.NumericUpDown GraceDaysNumericUpDown;
        private System.Windows.Forms.Label HintLabel;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button CancelDialogButton;
    }
}
