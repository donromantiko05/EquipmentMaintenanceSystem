namespace EquipCheckoutMaintenance_System
{
    partial class ResolveIssueForm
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
            this.DetailsLabel = new System.Windows.Forms.Label();
            this.BodyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.PhotoPanel = new System.Windows.Forms.Panel();
            this.NoPhotoLabel = new System.Windows.Forms.Label();
            this.PhotoPictureBox = new System.Windows.Forms.PictureBox();
            this.FieldsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.OutcomeLabel = new System.Windows.Forms.Label();
            this.OutcomeComboBox = new System.Windows.Forms.ComboBox();
            this.ConditionLabel = new System.Windows.Forms.Label();
            this.ConditionComboBox = new System.Windows.Forms.ComboBox();
            this.ChargeLabel = new System.Windows.Forms.Label();
            this.ChargeNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.NotesLabel = new System.Windows.Forms.Label();
            this.NotesTextBox = new System.Windows.Forms.TextBox();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SaveButton = new System.Windows.Forms.Button();
            this.CancelDialogButton = new System.Windows.Forms.Button();
            this.BodyLayout.SuspendLayout();
            this.PhotoPanel.SuspendLayout();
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
            this.TitleLabel.Size = new System.Drawing.Size(760, 46);
            this.TitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.TabIndex = 0;
            //
            // DetailsLabel
            //
            this.DetailsLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.DetailsLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.DetailsLabel.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.DetailsLabel.Size = new System.Drawing.Size(760, 140);
            this.DetailsLabel.Name = "DetailsLabel";
            this.DetailsLabel.TabIndex = 1;
            //
            // BodyLayout
            //
            this.BodyLayout.ColumnCount = 2;
            this.BodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.BodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.BodyLayout.RowCount = 1;
            this.BodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.BodyLayout.Controls.Add(this.PhotoPanel, 0, 0);
            this.BodyLayout.Controls.Add(this.FieldsLayout, 1, 0);
            this.BodyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BodyLayout.Padding = new System.Windows.Forms.Padding(14, 4, 14, 10);
            this.BodyLayout.Name = "BodyLayout";
            this.BodyLayout.TabIndex = 2;
            //
            // PhotoPanel
            //
            this.PhotoPanel.Controls.Add(this.NoPhotoLabel);
            this.PhotoPanel.Controls.Add(this.PhotoPictureBox);
            this.PhotoPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.PhotoPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PhotoPanel.Name = "PhotoPanel";
            this.PhotoPanel.TabIndex = 3;
            //
            // NoPhotoLabel
            //
            this.NoPhotoLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NoPhotoLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.NoPhotoLabel.Text = "No photo";
            this.NoPhotoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.NoPhotoLabel.Name = "NoPhotoLabel";
            this.NoPhotoLabel.TabIndex = 4;
            //
            // PhotoPictureBox
            //
            this.PhotoPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PhotoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PhotoPictureBox.Name = "PhotoPictureBox";
            this.PhotoPictureBox.TabIndex = 5;
            //
            // FieldsLayout
            //
            this.FieldsLayout.ColumnCount = 1;
            this.FieldsLayout.RowCount = 8;
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FieldsLayout.Controls.Add(this.OutcomeLabel, 0, 0);
            this.FieldsLayout.Controls.Add(this.OutcomeComboBox, 0, 1);
            this.FieldsLayout.Controls.Add(this.ConditionLabel, 0, 2);
            this.FieldsLayout.Controls.Add(this.ConditionComboBox, 0, 3);
            this.FieldsLayout.Controls.Add(this.ChargeLabel, 0, 4);
            this.FieldsLayout.Controls.Add(this.ChargeNumericUpDown, 0, 5);
            this.FieldsLayout.Controls.Add(this.NotesLabel, 0, 6);
            this.FieldsLayout.Controls.Add(this.NotesTextBox, 0, 7);
            this.FieldsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FieldsLayout.Name = "FieldsLayout";
            this.FieldsLayout.TabIndex = 6;
            //
            // OutcomeLabel
            //
            this.OutcomeLabel.AutoSize = true;
            this.OutcomeLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.OutcomeLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.OutcomeLabel.Text = "Outcome";
            this.OutcomeLabel.Name = "OutcomeLabel";
            this.OutcomeLabel.TabIndex = 7;
            //
            // OutcomeComboBox
            //
            this.OutcomeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OutcomeComboBox.FormattingEnabled = true;
            this.OutcomeComboBox.Size = new System.Drawing.Size(200, 25);
            this.OutcomeComboBox.SelectedIndexChanged += new System.EventHandler(this.OutcomeComboBox_SelectedIndexChanged);
            this.OutcomeComboBox.Name = "OutcomeComboBox";
            this.OutcomeComboBox.TabIndex = 8;
            //
            // ConditionLabel
            //
            this.ConditionLabel.AutoSize = true;
            this.ConditionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ConditionLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.ConditionLabel.Text = "Condition now (single items)";
            this.ConditionLabel.Name = "ConditionLabel";
            this.ConditionLabel.TabIndex = 9;
            //
            // ConditionComboBox
            //
            this.ConditionComboBox.Items.AddRange(new object[] {"Excellent", "Good", "Fair", "Poor"});
            this.ConditionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ConditionComboBox.FormattingEnabled = true;
            this.ConditionComboBox.Size = new System.Drawing.Size(200, 25);
            this.ConditionComboBox.Name = "ConditionComboBox";
            this.ConditionComboBox.TabIndex = 10;
            //
            // ChargeLabel
            //
            this.ChargeLabel.AutoSize = true;
            this.ChargeLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ChargeLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.ChargeLabel.Text = "Charge to the borrower (0 = none)";
            this.ChargeLabel.Name = "ChargeLabel";
            this.ChargeLabel.TabIndex = 11;
            //
            // ChargeNumericUpDown
            //
            this.ChargeNumericUpDown.DecimalPlaces = 2;
            this.ChargeNumericUpDown.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.ChargeNumericUpDown.Size = new System.Drawing.Size(130, 25);
            this.ChargeNumericUpDown.ThousandsSeparator = true;
            this.ChargeNumericUpDown.Name = "ChargeNumericUpDown";
            this.ChargeNumericUpDown.TabIndex = 12;
            //
            // NotesLabel
            //
            this.NotesLabel.AutoSize = true;
            this.NotesLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.NotesLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.NotesLabel.Text = "Resolution notes";
            this.NotesLabel.Name = "NotesLabel";
            this.NotesLabel.TabIndex = 13;
            //
            // NotesTextBox
            //
            this.NotesTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NotesTextBox.MaxLength = 300;
            this.NotesTextBox.Multiline = true;
            this.NotesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.NotesTextBox.Name = "NotesTextBox";
            this.NotesTextBox.TabIndex = 14;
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
            this.ButtonFlowPanel.TabIndex = 15;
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
            this.SaveButton.TabIndex = 16;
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
            this.CancelDialogButton.TabIndex = 17;
            //
            // ResolveIssueForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(760, 540);
            this.Controls.Add(this.BodyLayout);
            this.Controls.Add(this.DetailsLabel);
            this.Controls.Add(this.TitleLabel);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ResolveIssueForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Damage Report";
            this.BodyLayout.ResumeLayout(false);
            this.BodyLayout.PerformLayout();
            this.PhotoPanel.ResumeLayout(false);
            this.PhotoPanel.PerformLayout();
            this.FieldsLayout.ResumeLayout(false);
            this.FieldsLayout.PerformLayout();
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.Label DetailsLabel;
        private System.Windows.Forms.TableLayoutPanel BodyLayout;
        private System.Windows.Forms.Panel PhotoPanel;
        private System.Windows.Forms.Label NoPhotoLabel;
        private System.Windows.Forms.PictureBox PhotoPictureBox;
        private System.Windows.Forms.TableLayoutPanel FieldsLayout;
        private System.Windows.Forms.Label OutcomeLabel;
        private System.Windows.Forms.ComboBox OutcomeComboBox;
        private System.Windows.Forms.Label ConditionLabel;
        private System.Windows.Forms.ComboBox ConditionComboBox;
        private System.Windows.Forms.Label ChargeLabel;
        private System.Windows.Forms.NumericUpDown ChargeNumericUpDown;
        private System.Windows.Forms.Label NotesLabel;
        private System.Windows.Forms.TextBox NotesTextBox;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button CancelDialogButton;
    }
}
