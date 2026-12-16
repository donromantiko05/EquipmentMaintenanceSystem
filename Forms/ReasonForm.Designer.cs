namespace EquipCheckoutMaintenance_System
{
    partial class ReasonForm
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
            this.ReasonLabel = new System.Windows.Forms.Label();
            this.ReasonPanel = new System.Windows.Forms.Panel();
            this.ReasonTextBox = new System.Windows.Forms.TextBox();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.ConfirmButton = new System.Windows.Forms.Button();
            this.CancelDialogButton = new System.Windows.Forms.Button();
            this.ReasonErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.ReasonPanel.SuspendLayout();
            this.ButtonFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReasonErrorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // MessageLabel
            //
            this.MessageLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.MessageLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.MessageLabel.Padding = new System.Windows.Forms.Padding(16, 14, 16, 0);
            this.MessageLabel.Size = new System.Drawing.Size(480, 82);
            this.MessageLabel.Name = "MessageLabel";
            this.MessageLabel.TabIndex = 0;
            //
            // ReasonLabel
            //
            this.ReasonLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.ReasonLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ReasonLabel.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.ReasonLabel.Size = new System.Drawing.Size(480, 24);
            this.ReasonLabel.Text = "Reason";
            this.ReasonLabel.Name = "ReasonLabel";
            this.ReasonLabel.TabIndex = 1;
            //
            // ReasonPanel
            //
            this.ReasonPanel.Controls.Add(this.ReasonTextBox);
            this.ReasonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReasonPanel.Padding = new System.Windows.Forms.Padding(18, 2, 30, 10);
            this.ReasonPanel.Name = "ReasonPanel";
            this.ReasonPanel.TabIndex = 2;
            //
            // ReasonTextBox
            //
            this.ReasonTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReasonTextBox.MaxLength = 300;
            this.ReasonTextBox.Multiline = true;
            this.ReasonTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.ReasonTextBox.Name = "ReasonTextBox";
            this.ReasonTextBox.TabIndex = 3;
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
            this.ConfirmButton.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.ConfirmButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ConfirmButton.FlatAppearance.BorderSize = 0;
            this.ConfirmButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ConfirmButton.ForeColor = System.Drawing.Color.White;
            this.ConfirmButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.ConfirmButton.Size = new System.Drawing.Size(120, 38);
            this.ConfirmButton.Text = "OK";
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
            // ReasonErrorProvider
            //
            this.ReasonErrorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.ReasonErrorProvider.ContainerControl = this;
            //
            // ReasonForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(480, 300);
            this.Controls.Add(this.ReasonPanel);
            this.Controls.Add(this.ReasonLabel);
            this.Controls.Add(this.MessageLabel);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReasonForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reason";
            this.ReasonPanel.ResumeLayout(false);
            this.ReasonPanel.PerformLayout();
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReasonErrorProvider)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label MessageLabel;
        private System.Windows.Forms.Label ReasonLabel;
        private System.Windows.Forms.Panel ReasonPanel;
        private System.Windows.Forms.TextBox ReasonTextBox;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button ConfirmButton;
        private System.Windows.Forms.Button CancelDialogButton;
        private System.Windows.Forms.ErrorProvider ReasonErrorProvider;
    }
}
