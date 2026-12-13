namespace EquipCheckoutMaintenance_System
{
    partial class LoginForm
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
            this.HeaderPanel = new System.Windows.Forms.Panel();
            this.AppTitleLabel = new System.Windows.Forms.Label();
            this.AppSubtitleLabel = new System.Windows.Forms.Label();
            this.FormLayout = new System.Windows.Forms.TableLayoutPanel();
            this.UsernameLabel = new System.Windows.Forms.Label();
            this.UsernameTextBox = new System.Windows.Forms.TextBox();
            this.PasswordLabel = new System.Windows.Forms.Label();
            this.PasswordTextBox = new System.Windows.Forms.TextBox();
            this.ShowPasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.RoleLabel = new System.Windows.Forms.Label();
            this.RoleComboBox = new System.Windows.Forms.ComboBox();
            this.LoginButton = new System.Windows.Forms.Button();
            this.FooterLabel = new System.Windows.Forms.Label();
            this.HeaderPanel.SuspendLayout();
            this.FormLayout.SuspendLayout();
            this.SuspendLayout();
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.HeaderPanel.Controls.Add(this.AppTitleLabel);
            this.HeaderPanel.Controls.Add(this.AppSubtitleLabel);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(550, 200);
            this.HeaderPanel.TabIndex = 0;
            // 
            // AppTitleLabel
            // 
            this.AppTitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AppTitleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.AppTitleLabel.ForeColor = System.Drawing.Color.White;
            this.AppTitleLabel.Location = new System.Drawing.Point(0, 0);
            this.AppTitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.AppTitleLabel.Name = "AppTitleLabel";
            this.AppTitleLabel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.AppTitleLabel.Size = new System.Drawing.Size(550, 145);
            this.AppTitleLabel.TabIndex = 0;
            this.AppTitleLabel.Text = "Equipment Checkout &&\r\nMaintenance System";
            this.AppTitleLabel.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // AppSubtitleLabel
            // 
            this.AppSubtitleLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.AppSubtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AppSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.AppSubtitleLabel.Location = new System.Drawing.Point(0, 145);
            this.AppSubtitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.AppSubtitleLabel.Name = "AppSubtitleLabel";
            this.AppSubtitleLabel.Size = new System.Drawing.Size(550, 55);
            this.AppSubtitleLabel.TabIndex = 1;
            this.AppSubtitleLabel.Text = "Sign in to continue";
            this.AppSubtitleLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // FormLayout
            // 
            this.FormLayout.ColumnCount = 1;
            this.FormLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FormLayout.Controls.Add(this.UsernameLabel, 0, 0);
            this.FormLayout.Controls.Add(this.UsernameTextBox, 0, 1);
            this.FormLayout.Controls.Add(this.PasswordLabel, 0, 2);
            this.FormLayout.Controls.Add(this.PasswordTextBox, 0, 3);
            this.FormLayout.Controls.Add(this.ShowPasswordCheckBox, 0, 4);
            this.FormLayout.Controls.Add(this.RoleLabel, 0, 5);
            this.FormLayout.Controls.Add(this.RoleComboBox, 0, 6);
            this.FormLayout.Controls.Add(this.LoginButton, 0, 7);
            this.FormLayout.Controls.Add(this.FooterLabel, 0, 8);
            this.FormLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FormLayout.Location = new System.Drawing.Point(0, 200);
            this.FormLayout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.FormLayout.Name = "FormLayout";
            this.FormLayout.Padding = new System.Windows.Forms.Padding(50, 30, 50, 25);
            this.FormLayout.RowCount = 9;
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FormLayout.Size = new System.Drawing.Size(550, 550);
            this.FormLayout.TabIndex = 1;
            this.FormLayout.Paint += new System.Windows.Forms.PaintEventHandler(this.FormLayout_Paint);
            // 
            // UsernameLabel
            // 
            this.UsernameLabel.AutoSize = true;
            this.UsernameLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.UsernameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.UsernameLabel.Location = new System.Drawing.Point(54, 40);
            this.UsernameLabel.Margin = new System.Windows.Forms.Padding(4, 10, 4, 2);
            this.UsernameLabel.Name = "UsernameLabel";
            this.UsernameLabel.Size = new System.Drawing.Size(87, 23);
            this.UsernameLabel.TabIndex = 0;
            this.UsernameLabel.Text = "Username";
            // 
            // UsernameTextBox
            // 
            this.UsernameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.UsernameTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.UsernameTextBox.Location = new System.Drawing.Point(54, 74);
            this.UsernameTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.UsernameTextBox.Name = "UsernameTextBox";
            this.UsernameTextBox.Size = new System.Drawing.Size(442, 32);
            this.UsernameTextBox.TabIndex = 1;
            this.UsernameTextBox.TextChanged += new System.EventHandler(this.UsernameTextBox_TextChanged);
            // 
            // PasswordLabel
            // 
            this.PasswordLabel.AutoSize = true;
            this.PasswordLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.PasswordLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.PasswordLabel.Location = new System.Drawing.Point(54, 125);
            this.PasswordLabel.Margin = new System.Windows.Forms.Padding(4, 10, 4, 2);
            this.PasswordLabel.Name = "PasswordLabel";
            this.PasswordLabel.Size = new System.Drawing.Size(82, 23);
            this.PasswordLabel.TabIndex = 2;
            this.PasswordLabel.Text = "Password";
            // 
            // PasswordTextBox
            // 
            this.PasswordTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.PasswordTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.PasswordTextBox.Location = new System.Drawing.Point(54, 159);
            this.PasswordTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.PasswordTextBox.Name = "PasswordTextBox";
            this.PasswordTextBox.Size = new System.Drawing.Size(442, 32);
            this.PasswordTextBox.TabIndex = 3;
            this.PasswordTextBox.UseSystemPasswordChar = true;
            // 
            // ShowPasswordCheckBox
            // 
            this.ShowPasswordCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ShowPasswordCheckBox.AutoSize = true;
            this.ShowPasswordCheckBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ShowPasswordCheckBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.ShowPasswordCheckBox.Location = new System.Drawing.Point(54, 207);
            this.ShowPasswordCheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ShowPasswordCheckBox.Name = "ShowPasswordCheckBox";
            this.ShowPasswordCheckBox.Size = new System.Drawing.Size(149, 27);
            this.ShowPasswordCheckBox.TabIndex = 4;
            this.ShowPasswordCheckBox.Text = "Show password";
            this.ShowPasswordCheckBox.UseVisualStyleBackColor = true;
            this.ShowPasswordCheckBox.CheckedChanged += new System.EventHandler(this.ShowPasswordCheckBox_CheckedChanged);
            // 
            // RoleLabel
            // 
            this.RoleLabel.AutoSize = true;
            this.RoleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.RoleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.RoleLabel.Location = new System.Drawing.Point(54, 247);
            this.RoleLabel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 2);
            this.RoleLabel.Name = "RoleLabel";
            this.RoleLabel.Size = new System.Drawing.Size(44, 23);
            this.RoleLabel.TabIndex = 5;
            this.RoleLabel.Text = "Role";
            // 
            // RoleComboBox
            // 
            this.RoleComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.RoleComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.RoleComboBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.RoleComboBox.FormattingEnabled = true;
            this.RoleComboBox.Items.AddRange(new object[] {
            "Admin / Equipment Manager",
            "Staff",
            "Borrower"});
            this.RoleComboBox.Location = new System.Drawing.Point(54, 280);
            this.RoleComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.RoleComboBox.Name = "RoleComboBox";
            this.RoleComboBox.Size = new System.Drawing.Size(442, 33);
            this.RoleComboBox.TabIndex = 6;
            // 
            // LoginButton
            // 
            this.LoginButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.LoginButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LoginButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoginButton.FlatAppearance.BorderSize = 0;
            this.LoginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LoginButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.LoginButton.ForeColor = System.Drawing.Color.White;
            this.LoginButton.Location = new System.Drawing.Point(54, 342);
            this.LoginButton.Margin = new System.Windows.Forms.Padding(4, 20, 4, 4);
            this.LoginButton.Name = "LoginButton";
            this.LoginButton.Size = new System.Drawing.Size(442, 54);
            this.LoginButton.TabIndex = 7;
            this.LoginButton.Text = "Login";
            this.LoginButton.UseVisualStyleBackColor = false;
            this.LoginButton.Click += new System.EventHandler(this.LoginButton_Click);
            // 
            // FooterLabel
            // 
            this.FooterLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FooterLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.FooterLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.FooterLabel.Location = new System.Drawing.Point(54, 400);
            this.FooterLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.FooterLabel.Name = "FooterLabel";
            this.FooterLabel.Size = new System.Drawing.Size(442, 125);
            this.FooterLabel.TabIndex = 8;
            this.FooterLabel.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.FooterLabel.Click += new System.EventHandler(this.FooterLabel_Click);
            // 
            // LoginForm
            // 
            this.AcceptButton = this.LoginButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(550, 750);
            this.Controls.Add(this.FormLayout);
            this.Controls.Add(this.HeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sign In - Equipment Checkout and Maintenance System";
            this.HeaderPanel.ResumeLayout(false);
            this.FormLayout.ResumeLayout(false);
            this.FormLayout.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.Label AppTitleLabel;
        private System.Windows.Forms.Label AppSubtitleLabel;
        private System.Windows.Forms.TableLayoutPanel FormLayout;
        private System.Windows.Forms.Label UsernameLabel;
        private System.Windows.Forms.TextBox UsernameTextBox;
        private System.Windows.Forms.Label PasswordLabel;
        private System.Windows.Forms.TextBox PasswordTextBox;
        private System.Windows.Forms.CheckBox ShowPasswordCheckBox;
        private System.Windows.Forms.Label RoleLabel;
        private System.Windows.Forms.ComboBox RoleComboBox;
        private System.Windows.Forms.Button LoginButton;
        private System.Windows.Forms.Label FooterLabel;
    }
}
