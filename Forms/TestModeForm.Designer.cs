namespace EquipCheckoutMaintenance_System
{
    partial class TestModeForm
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
            this.EnableCheckBox = new System.Windows.Forms.CheckBox();
            this.PretendDateLabel = new System.Windows.Forms.Label();
            this.PretendDatePicker = new System.Windows.Forms.DateTimePicker();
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
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FieldsLayout.Controls.Add(this.EnableCheckBox, 0, 0);
            this.FieldsLayout.Controls.Add(this.PretendDateLabel, 0, 1);
            this.FieldsLayout.Controls.Add(this.PretendDatePicker, 0, 2);
            this.FieldsLayout.Controls.Add(this.HintLabel, 0, 3);
            this.FieldsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FieldsLayout.Name = "FieldsLayout";
            this.FieldsLayout.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
            this.FieldsLayout.RowCount = 4;
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FieldsLayout.TabIndex = 0;
            //
            // EnableCheckBox
            //
            this.EnableCheckBox.AutoSize = true;
            this.EnableCheckBox.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.EnableCheckBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.EnableCheckBox.Name = "EnableCheckBox";
            this.EnableCheckBox.TabIndex = 0;
            this.EnableCheckBox.Text = "Enable test mode";
            this.EnableCheckBox.UseVisualStyleBackColor = true;
            this.EnableCheckBox.CheckedChanged += new System.EventHandler(this.EnableCheckBox_CheckedChanged);
            //
            // PretendDateLabel
            //
            this.PretendDateLabel.AutoSize = true;
            this.PretendDateLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.PretendDateLabel.Margin = new System.Windows.Forms.Padding(3, 12, 3, 2);
            this.PretendDateLabel.Name = "PretendDateLabel";
            this.PretendDateLabel.TabIndex = 1;
            this.PretendDateLabel.Text = "Pretend today is";
            //
            // PretendDatePicker
            //
            this.PretendDatePicker.CustomFormat = "MMM dd, yyyy  h:mm tt";
            this.PretendDatePicker.Enabled = false;
            this.PretendDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.PretendDatePicker.Name = "PretendDatePicker";
            this.PretendDatePicker.Size = new System.Drawing.Size(220, 25);
            this.PretendDatePicker.TabIndex = 2;
            //
            // HintLabel
            //
            this.HintLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HintLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.HintLabel.Margin = new System.Windows.Forms.Padding(3, 12, 3, 2);
            this.HintLabel.Name = "HintLabel";
            this.HintLabel.TabIndex = 3;
            this.HintLabel.Text = "Overdue items, late days and penalties are worked out for this date. Anything you save is " +
                "really saved, with this date. Test mode ends when the app closes.";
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
            this.ButtonFlowPanel.TabIndex = 1;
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
            this.SaveButton.TabIndex = 0;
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
            this.CancelDialogButton.TabIndex = 1;
            //
            // TestModeForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.AcceptButton = this.SaveButton;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(420, 270);
            this.Controls.Add(this.FieldsLayout);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TestModeForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Test Mode";
            this.FieldsLayout.ResumeLayout(false);
            this.FieldsLayout.PerformLayout();
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel FieldsLayout;
        private System.Windows.Forms.CheckBox EnableCheckBox;
        private System.Windows.Forms.Label PretendDateLabel;
        private System.Windows.Forms.DateTimePicker PretendDatePicker;
        private System.Windows.Forms.Label HintLabel;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button CancelDialogButton;
    }
}
