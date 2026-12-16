namespace EquipCheckoutMaintenance_System
{
    partial class ConfirmPasswordForm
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
            this.components = new System.ComponentModel.Container();
            this.MessageLabel = new System.Windows.Forms.Label();
            this.PasswordLabel = new System.Windows.Forms.Label();
            this.PasswordPanel = new System.Windows.Forms.Panel();
            this.PasswordTextBox = new System.Windows.Forms.TextBox();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.ConfirmButton = new System.Windows.Forms.Button();
            this.CancelDialogButton = new System.Windows.Forms.Button();
            this.PasswordErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.PasswordPanel.SuspendLayout();
            this.ButtonFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PasswordErrorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // MessageLabel
            //
            this.MessageLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.MessageLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.MessageLabel.Padding = new System.Windows.Forms.Padding(16, 14, 16, 0);
            this.MessageLabel.Size = new System.Drawing.Size(480, 130);
            this.MessageLabel.Name = "MessageLabel";
            this.MessageLabel.TabIndex = 0;
            //
            // PasswordLabel
            //
            this.PasswordLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.PasswordLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.PasswordLabel.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.PasswordLabel.Size = new System.Drawing.Size(480, 24);
            this.PasswordLabel.Text = "Enter your current password to save";
            this.PasswordLabel.Name = "PasswordLabel";
            this.PasswordLabel.TabIndex = 1;
            //
            // PasswordPanel
            //
            this.PasswordPanel.Controls.Add(this.PasswordTextBox);
            this.PasswordPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PasswordPanel.Padding = new System.Windows.Forms.Padding(18, 2, 30, 10);
            this.PasswordPanel.Name = "PasswordPanel";
            this.PasswordPanel.TabIndex = 2;
            //
            // PasswordTextBox
            //
            this.PasswordTextBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.PasswordTextBox.MaxLength = 100;
            this.PasswordTextBox.UseSystemPasswordChar = true;
            this.PasswordTextBox.Name = "PasswordTextBox";
            this.PasswordTextBox.TabIndex = 3;
            //
            // ButtonFlowPanel
            //
            this.ButtonFlowPanel.Controls.Add(this.ConfirmButton);
            this.ButtonFlowPanel.Controls.Add(this.CancelDialogButton);
            this.ButtonFlowPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ButtonFlowPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.ButtonFlowPanel.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.ButtonFlowPanel.Size = new System.Drawing.Size(100, 62);
            this.ButtonFlowPanel.Name = "ButtonFlowPanel";
            this.ButtonFlowPanel.TabIndex = 4;
            //
            // ConfirmButton
            //
            this.ConfirmButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.ConfirmButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ConfirmButton.FlatAppearance.BorderSize = 0;
            this.ConfirmButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ConfirmButton.ForeColor = System.Drawing.Color.White;
            this.ConfirmButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.ConfirmButton.Size = new System.Drawing.Size(130, 38);
            this.ConfirmButton.Text = "Save Changes";
            this.ConfirmButton.UseVisualStyleBackColor = false;
            this.ConfirmButton.Click += new System.EventHandler(this.ConfirmButton_Click);
            this.ConfirmButton.Name = "ConfirmButton";
            this.ConfirmButton.TabIndex = 5;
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
            // PasswordErrorProvider
            //
            this.PasswordErrorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.PasswordErrorProvider.ContainerControl = this;
            //
            // ConfirmPasswordForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.AcceptButton = this.ConfirmButton;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(480, 290);
            this.Controls.Add(this.PasswordPanel);
            this.Controls.Add(this.PasswordLabel);
            this.Controls.Add(this.MessageLabel);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConfirmPasswordForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Confirm Changes";
            this.PasswordPanel.ResumeLayout(false);
            this.PasswordPanel.PerformLayout();
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PasswordErrorProvider)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label MessageLabel;
        private System.Windows.Forms.Label PasswordLabel;
        private System.Windows.Forms.Panel PasswordPanel;
        private System.Windows.Forms.TextBox PasswordTextBox;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button ConfirmButton;
        private System.Windows.Forms.Button CancelDialogButton;
        private System.Windows.Forms.ErrorProvider PasswordErrorProvider;
    }
}
