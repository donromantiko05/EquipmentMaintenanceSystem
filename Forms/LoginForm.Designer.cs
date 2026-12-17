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
            this.LogoPictureBox = new System.Windows.Forms.PictureBox();
            this.AppSubtitleLabel = new System.Windows.Forms.Label();
            this.FormLayout = new System.Windows.Forms.TableLayoutPanel();
            this.UsernameLabel = new System.Windows.Forms.Label();
            this.UsernameTextBox = new System.Windows.Forms.TextBox();
            this.PasswordLabel = new System.Windows.Forms.Label();
            this.PasswordTextBox = new System.Windows.Forms.TextBox();
            this.ShowPasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.LoginButton = new System.Windows.Forms.Button();
            this.CreateAccountLinkLabel = new System.Windows.Forms.LinkLabel();
            this.FooterLabel = new System.Windows.Forms.Label();
            this.HeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogoPictureBox)).BeginInit();
            this.FormLayout.SuspendLayout();
            this.SuspendLayout();
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.HeaderPanel.Controls.Add(this.LogoPictureBox);
            this.HeaderPanel.Controls.Add(this.AppSubtitleLabel);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Padding = new System.Windows.Forms.Padding(80, 25, 80, 0);
            this.HeaderPanel.Size = new System.Drawing.Size(550, 200);
            this.HeaderPanel.TabIndex = 0;
            // 
            // LogoPictureBox
            // 
            this.LogoPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.LogoPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogoPictureBox.Image = global::EquipCheckoutMaintenance_System.Properties.Resources.EquipTrack_Lockup_Dark;
            this.LogoPictureBox.Location = new System.Drawing.Point(80, 25);
            this.LogoPictureBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.LogoPictureBox.Name = "LogoPictureBox";
            this.LogoPictureBox.Size = new System.Drawing.Size(390, 120);
            this.LogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LogoPictureBox.TabIndex = 0;
            this.LogoPictureBox.TabStop = false;
            // 
            // AppSubtitleLabel
            // 
            this.AppSubtitleLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.AppSubtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AppSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.AppSubtitleLabel.Location = new System.Drawing.Point(80, 145);
            this.AppSubtitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.AppSubtitleLabel.Name = "AppSubtitleLabel";
            this.AppSubtitleLabel.Size = new System.Drawing.Size(390, 55);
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
            this.FormLayout.Controls.Add(this.LoginButton, 0, 5);
            this.FormLayout.Controls.Add(this.CreateAccountLinkLabel, 0, 6);
            this.FormLayout.Controls.Add(this.FooterLabel, 0, 7);
            this.FormLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FormLayout.Location = new System.Drawing.Point(0, 200);
            this.FormLayout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.FormLayout.Name = "FormLayout";
            this.FormLayout.Padding = new System.Windows.Forms.Padding(50, 30, 50, 25);
            this.FormLayout.RowCount = 8;
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FormLayout.Size = new System.Drawing.Size(550, 500);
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
            // LoginButton
            // 
            this.LoginButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.LoginButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LoginButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LoginButton.FlatAppearance.BorderSize = 0;
            this.LoginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LoginButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.LoginButton.ForeColor = System.Drawing.Color.White;
            this.LoginButton.Location = new System.Drawing.Point(54, 262);
            this.LoginButton.Margin = new System.Windows.Forms.Padding(4, 20, 4, 4);
            this.LoginButton.Name = "LoginButton";
            this.LoginButton.Size = new System.Drawing.Size(442, 54);
            this.LoginButton.TabIndex = 5;
            this.LoginButton.Text = "Login";
            this.LoginButton.UseVisualStyleBackColor = false;
            this.LoginButton.Click += new System.EventHandler(this.LoginButton_Click);
            //
            // CreateAccountLinkLabel
            //
            this.CreateAccountLinkLabel.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.CreateAccountLinkLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CreateAccountLinkLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.CreateAccountLinkLabel.LinkArea = new System.Windows.Forms.LinkArea(23, 17);
            this.CreateAccountLinkLabel.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.CreateAccountLinkLabel.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.CreateAccountLinkLabel.Location = new System.Drawing.Point(54, 320);
            this.CreateAccountLinkLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CreateAccountLinkLabel.Name = "CreateAccountLinkLabel";
            this.CreateAccountLinkLabel.Size = new System.Drawing.Size(442, 40);
            this.CreateAccountLinkLabel.TabIndex = 6;
            this.CreateAccountLinkLabel.TabStop = true;
            this.CreateAccountLinkLabel.Text = "Don\'t have an account? Create an account";
            this.CreateAccountLinkLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CreateAccountLinkLabel.UseCompatibleTextRendering = true;
            this.CreateAccountLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.CreateAccountLinkLabel_LinkClicked);
            //
            // FooterLabel
            // 
            this.FooterLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FooterLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.FooterLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.FooterLabel.Location = new System.Drawing.Point(54, 360);
            this.FooterLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.FooterLabel.Name = "FooterLabel";
            this.FooterLabel.Size = new System.Drawing.Size(442, 115);
            this.FooterLabel.TabIndex = 7;
            this.FooterLabel.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.FooterLabel.Click += new System.EventHandler(this.FooterLabel_Click);
            // 
            // LoginForm
            // 
            this.AcceptButton = this.LoginButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(550, 700);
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
            ((System.ComponentModel.ISupportInitialize)(this.LogoPictureBox)).EndInit();
            this.FormLayout.ResumeLayout(false);
            this.FormLayout.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.PictureBox LogoPictureBox;
        private System.Windows.Forms.Label AppSubtitleLabel;
        private System.Windows.Forms.TableLayoutPanel FormLayout;
        private System.Windows.Forms.Label UsernameLabel;
        private System.Windows.Forms.TextBox UsernameTextBox;
        private System.Windows.Forms.Label PasswordLabel;
        private System.Windows.Forms.TextBox PasswordTextBox;
        private System.Windows.Forms.CheckBox ShowPasswordCheckBox;
        private System.Windows.Forms.Button LoginButton;
        private System.Windows.Forms.LinkLabel CreateAccountLinkLabel;
        private System.Windows.Forms.Label FooterLabel;
    }
}
