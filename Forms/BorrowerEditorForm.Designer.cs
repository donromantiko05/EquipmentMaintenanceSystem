namespace EquipCheckoutMaintenance_System
{
    partial class BorrowerEditorForm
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
            this.FieldsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.FullNameLabel = new System.Windows.Forms.Label();
            this.FullNameTextBox = new System.Windows.Forms.TextBox();
            this.BorrowerIdLabel = new System.Windows.Forms.Label();
            this.BorrowerIdTextBox = new System.Windows.Forms.TextBox();
            this.DepartmentLabel = new System.Windows.Forms.Label();
            this.DepartmentTextBox = new System.Windows.Forms.TextBox();
            this.ContactNumberLabel = new System.Windows.Forms.Label();
            this.ContactNumberTextBox = new System.Windows.Forms.TextBox();
            this.EmailLabel = new System.Windows.Forms.Label();
            this.EmailTextBox = new System.Windows.Forms.TextBox();
            this.MaxItemsLabel = new System.Windows.Forms.Label();
            this.MaxItemsNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.ButtonsFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SaveButton = new System.Windows.Forms.Button();
            this.CancelEditButton = new System.Windows.Forms.Button();
            this.EditorErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.FieldsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MaxItemsNumericUpDown)).BeginInit();
            this.ButtonsFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.EditorErrorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // FieldsLayout
            //
            this.FieldsLayout.ColumnCount = 1;
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FieldsLayout.Controls.Add(this.FullNameLabel, 0, 0);
            this.FieldsLayout.Controls.Add(this.FullNameTextBox, 0, 1);
            this.FieldsLayout.Controls.Add(this.BorrowerIdLabel, 0, 2);
            this.FieldsLayout.Controls.Add(this.BorrowerIdTextBox, 0, 3);
            this.FieldsLayout.Controls.Add(this.DepartmentLabel, 0, 4);
            this.FieldsLayout.Controls.Add(this.DepartmentTextBox, 0, 5);
            this.FieldsLayout.Controls.Add(this.ContactNumberLabel, 0, 6);
            this.FieldsLayout.Controls.Add(this.ContactNumberTextBox, 0, 7);
            this.FieldsLayout.Controls.Add(this.EmailLabel, 0, 8);
            this.FieldsLayout.Controls.Add(this.EmailTextBox, 0, 9);
            this.FieldsLayout.Controls.Add(this.MaxItemsLabel, 0, 10);
            this.FieldsLayout.Controls.Add(this.MaxItemsNumericUpDown, 0, 11);
            this.FieldsLayout.Controls.Add(this.ButtonsFlowPanel, 0, 12);
            this.FieldsLayout.RowCount = 14;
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
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FieldsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FieldsLayout.Margin = new System.Windows.Forms.Padding(0);
            this.FieldsLayout.Padding = new System.Windows.Forms.Padding(24, 14, 8, 14);
            this.FieldsLayout.Name = "FieldsLayout";
            this.FieldsLayout.TabIndex = 0;
            //
            // FullNameLabel
            //
            this.FullNameLabel.AutoSize = true;
            this.FullNameLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.FullNameLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.FullNameLabel.Name = "FullNameLabel";
            this.FullNameLabel.TabIndex = 0;
            this.FullNameLabel.Text = "Full name";
            //
            // FullNameTextBox
            //
            this.FullNameTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FullNameTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.FullNameTextBox.MaxLength = 100;
            this.FullNameTextBox.Name = "FullNameTextBox";
            this.FullNameTextBox.TabIndex = 1;
            //
            // BorrowerIdLabel
            //
            this.BorrowerIdLabel.AutoSize = true;
            this.BorrowerIdLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.BorrowerIdLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.BorrowerIdLabel.Name = "BorrowerIdLabel";
            this.BorrowerIdLabel.TabIndex = 2;
            this.BorrowerIdLabel.Text = "Borrower ID (student/employee no.)";
            //
            // BorrowerIdTextBox
            //
            this.BorrowerIdTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BorrowerIdTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.BorrowerIdTextBox.MaxLength = 30;
            this.BorrowerIdTextBox.Name = "BorrowerIdTextBox";
            this.BorrowerIdTextBox.TabIndex = 3;
            //
            // DepartmentLabel
            //
            this.DepartmentLabel.AutoSize = true;
            this.DepartmentLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.DepartmentLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.DepartmentLabel.Name = "DepartmentLabel";
            this.DepartmentLabel.TabIndex = 4;
            this.DepartmentLabel.Text = "Department/Class";
            //
            // DepartmentTextBox
            //
            this.DepartmentTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DepartmentTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.DepartmentTextBox.MaxLength = 100;
            this.DepartmentTextBox.Name = "DepartmentTextBox";
            this.DepartmentTextBox.TabIndex = 5;
            //
            // ContactNumberLabel
            //
            this.ContactNumberLabel.AutoSize = true;
            this.ContactNumberLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.ContactNumberLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.ContactNumberLabel.Name = "ContactNumberLabel";
            this.ContactNumberLabel.TabIndex = 6;
            this.ContactNumberLabel.Text = "Contact number";
            //
            // ContactNumberTextBox
            //
            this.ContactNumberTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ContactNumberTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.ContactNumberTextBox.MaxLength = 30;
            this.ContactNumberTextBox.Name = "ContactNumberTextBox";
            this.ContactNumberTextBox.TabIndex = 7;
            //
            // EmailLabel
            //
            this.EmailLabel.AutoSize = true;
            this.EmailLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.EmailLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.EmailLabel.Name = "EmailLabel";
            this.EmailLabel.TabIndex = 8;
            this.EmailLabel.Text = "Email";
            //
            // EmailTextBox
            //
            this.EmailTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EmailTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.EmailTextBox.MaxLength = 100;
            this.EmailTextBox.Name = "EmailTextBox";
            this.EmailTextBox.TabIndex = 9;
            //
            // MaxItemsLabel
            //
            this.MaxItemsLabel.AutoSize = true;
            this.MaxItemsLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.MaxItemsLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.MaxItemsLabel.Name = "MaxItemsLabel";
            this.MaxItemsLabel.TabIndex = 10;
            this.MaxItemsLabel.Text = "Borrowing limit (items)";
            //
            // MaxItemsNumericUpDown
            //
            this.MaxItemsNumericUpDown.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.MaxItemsNumericUpDown.Maximum = new decimal(new int[] {50, 0, 0, 0});
            this.MaxItemsNumericUpDown.Size = new System.Drawing.Size(90, 25);
            this.MaxItemsNumericUpDown.Value = new decimal(new int[] {1, 0, 0, 0});
            this.MaxItemsNumericUpDown.Name = "MaxItemsNumericUpDown";
            this.MaxItemsNumericUpDown.TabIndex = 11;
            //
            // ButtonsFlowPanel
            //
            this.ButtonsFlowPanel.Controls.Add(this.SaveButton);
            this.ButtonsFlowPanel.Controls.Add(this.CancelEditButton);
            this.ButtonsFlowPanel.AutoSize = true;
            this.ButtonsFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ButtonsFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ButtonsFlowPanel.Margin = new System.Windows.Forms.Padding(3, 10, 0, 0);
            this.ButtonsFlowPanel.Name = "ButtonsFlowPanel";
            this.ButtonsFlowPanel.TabIndex = 12;
            //
            // SaveButton
            //
            this.SaveButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.SaveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SaveButton.FlatAppearance.BorderSize = 0;
            this.SaveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveButton.ForeColor = System.Drawing.Color.White;
            this.SaveButton.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.SaveButton.Size = new System.Drawing.Size(130, 34);
            this.SaveButton.UseVisualStyleBackColor = false;
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.TabIndex = 0;
            this.SaveButton.Text = "Save Changes";
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            //
            // CancelEditButton
            //
            this.CancelEditButton.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.CancelEditButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CancelEditButton.FlatAppearance.BorderSize = 0;
            this.CancelEditButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelEditButton.ForeColor = System.Drawing.Color.White;
            this.CancelEditButton.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.CancelEditButton.Size = new System.Drawing.Size(100, 34);
            this.CancelEditButton.UseVisualStyleBackColor = false;
            this.CancelEditButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelEditButton.Name = "CancelEditButton";
            this.CancelEditButton.TabIndex = 1;
            this.CancelEditButton.Text = "Cancel";
            //
            // EditorErrorProvider
            //
            this.EditorErrorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.EditorErrorProvider.ContainerControl = this;
            //
            // BorrowerEditorForm
            //
            this.AcceptButton = this.SaveButton;
            this.CancelButton = this.CancelEditButton;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Borrower";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(440, 470);
            this.Controls.Add(this.FieldsLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "BorrowerEditorForm";
            this.FieldsLayout.ResumeLayout(false);
            this.FieldsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MaxItemsNumericUpDown)).EndInit();
            this.ButtonsFlowPanel.ResumeLayout(false);
            this.ButtonsFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.EditorErrorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel FieldsLayout;
        private System.Windows.Forms.Label FullNameLabel;
        private System.Windows.Forms.TextBox FullNameTextBox;
        private System.Windows.Forms.Label BorrowerIdLabel;
        private System.Windows.Forms.TextBox BorrowerIdTextBox;
        private System.Windows.Forms.Label DepartmentLabel;
        private System.Windows.Forms.TextBox DepartmentTextBox;
        private System.Windows.Forms.Label ContactNumberLabel;
        private System.Windows.Forms.TextBox ContactNumberTextBox;
        private System.Windows.Forms.Label EmailLabel;
        private System.Windows.Forms.TextBox EmailTextBox;
        private System.Windows.Forms.Label MaxItemsLabel;
        private System.Windows.Forms.NumericUpDown MaxItemsNumericUpDown;
        private System.Windows.Forms.FlowLayoutPanel ButtonsFlowPanel;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button CancelEditButton;
        private System.Windows.Forms.ErrorProvider EditorErrorProvider;
    }
}
