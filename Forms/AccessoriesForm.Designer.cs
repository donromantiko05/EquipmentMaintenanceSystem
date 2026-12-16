namespace EquipCheckoutMaintenance_System
{
    partial class AccessoriesForm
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
            this.HintLabel = new System.Windows.Forms.Label();
            this.ListPanel = new System.Windows.Forms.Panel();
            this.AccessoriesTextBox = new System.Windows.Forms.TextBox();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SaveButton = new System.Windows.Forms.Button();
            this.CancelDialogButton = new System.Windows.Forms.Button();
            this.ListPanel.SuspendLayout();
            this.ButtonFlowPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // TitleLabel
            //
            this.TitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.TitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.TitleLabel.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.TitleLabel.Size = new System.Drawing.Size(460, 46);
            this.TitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.TabIndex = 0;
            //
            // HintLabel
            //
            this.HintLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HintLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.HintLabel.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.HintLabel.Size = new System.Drawing.Size(460, 44);
            this.HintLabel.Text = "Type one accessory on each line. Staff check this list when the item is returned.";
            this.HintLabel.Name = "HintLabel";
            this.HintLabel.TabIndex = 1;
            //
            // ListPanel
            //
            this.ListPanel.Controls.Add(this.AccessoriesTextBox);
            this.ListPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ListPanel.Padding = new System.Windows.Forms.Padding(18, 2, 18, 10);
            this.ListPanel.Name = "ListPanel";
            this.ListPanel.TabIndex = 2;
            //
            // AccessoriesTextBox
            //
            this.AccessoriesTextBox.AcceptsReturn = true;
            this.AccessoriesTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AccessoriesTextBox.Multiline = true;
            this.AccessoriesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.AccessoriesTextBox.Name = "AccessoriesTextBox";
            this.AccessoriesTextBox.TabIndex = 3;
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
            this.ButtonFlowPanel.TabIndex = 4;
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
            this.SaveButton.TabIndex = 5;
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
            this.CancelDialogButton.TabIndex = 6;
            //
            // AccessoriesForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(460, 380);
            this.Controls.Add(this.ListPanel);
            this.Controls.Add(this.HintLabel);
            this.Controls.Add(this.TitleLabel);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AccessoriesForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Accessories";
            this.ListPanel.ResumeLayout(false);
            this.ListPanel.PerformLayout();
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.Label HintLabel;
        private System.Windows.Forms.Panel ListPanel;
        private System.Windows.Forms.TextBox AccessoriesTextBox;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button CancelDialogButton;
    }
}
