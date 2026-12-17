namespace EquipCheckoutMaintenance_System
{
    partial class SignUpForm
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
            this.HeaderPanel = new System.Windows.Forms.Panel();
            this.TitleLayout = new System.Windows.Forms.TableLayoutPanel();
            this.LogoPictureBox = new System.Windows.Forms.PictureBox();
            this.TitleLabel = new System.Windows.Forms.Label();
            this.SubtitleLabel = new System.Windows.Forms.Label();
            this.FieldsPanel = new System.Windows.Forms.Panel();
            this.FormLayout = new System.Windows.Forms.TableLayoutPanel();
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
            this.UsernameLabel = new System.Windows.Forms.Label();
            this.UsernameTextBox = new System.Windows.Forms.TextBox();
            this.PasswordLabel = new System.Windows.Forms.Label();
            this.PasswordTextBox = new System.Windows.Forms.TextBox();
            this.ConfirmPasswordLabel = new System.Windows.Forms.Label();
            this.ConfirmPasswordTextBox = new System.Windows.Forms.TextBox();
            this.ShowPasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.ButtonsPanel = new System.Windows.Forms.Panel();
            this.CreateAccountButton = new System.Windows.Forms.Button();
            this.BackToLoginButton = new System.Windows.Forms.Button();
            this.SignUpErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.HeaderPanel.SuspendLayout();
            this.TitleLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogoPictureBox)).BeginInit();
            this.FieldsPanel.SuspendLayout();
            this.FormLayout.SuspendLayout();
            this.ButtonsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SignUpErrorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // HeaderPanel
            //
            this.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.HeaderPanel.Controls.Add(this.TitleLayout);
            this.HeaderPanel.Controls.Add(this.SubtitleLabel);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(600, 130);
            this.HeaderPanel.TabIndex = 0;
            //
            // TitleLayout
            //
            this.TitleLayout.ColumnCount = 4;
            this.TitleLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TitleLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.TitleLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.TitleLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TitleLayout.Controls.Add(this.LogoPictureBox, 1, 0);
            this.TitleLayout.Controls.Add(this.TitleLabel, 2, 0);
            this.TitleLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TitleLayout.Location = new System.Drawing.Point(0, 0);
            this.TitleLayout.Margin = new System.Windows.Forms.Padding(0);
            this.TitleLayout.Name = "TitleLayout";
            this.TitleLayout.Padding = new System.Windows.Forms.Padding(0, 14, 0, 4);
            this.TitleLayout.RowCount = 1;
            this.TitleLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TitleLayout.Size = new System.Drawing.Size(600, 80);
            this.TitleLayout.TabIndex = 0;
            //
            // LogoPictureBox
            //
            this.LogoPictureBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LogoPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.LogoPictureBox.Image = global::EquipCheckoutMaintenance_System.Properties.Resources.EquipTrack_Mark_64;
            this.LogoPictureBox.Location = new System.Drawing.Point(99, 19);
            this.LogoPictureBox.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.LogoPictureBox.Name = "LogoPictureBox";
            this.LogoPictureBox.Size = new System.Drawing.Size(52, 52);
            this.LogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LogoPictureBox.TabIndex = 0;
            this.LogoPictureBox.TabStop = false;
            //
            // TitleLabel
            //
            this.TitleLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TitleLabel.AutoSize = true;
            this.TitleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.TitleLabel.ForeColor = System.Drawing.Color.White;
            this.TitleLabel.Location = new System.Drawing.Point(161, 26);
            this.TitleLabel.Margin = new System.Windows.Forms.Padding(0);
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.Size = new System.Drawing.Size(340, 37);
            this.TitleLabel.TabIndex = 1;
            this.TitleLabel.Text = "Create a Borrower Account";
            //
            // SubtitleLabel
            //
            this.SubtitleLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.SubtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.SubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.SubtitleLabel.Location = new System.Drawing.Point(0, 80);
            this.SubtitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.SubtitleLabel.Name = "SubtitleLabel";
            this.SubtitleLabel.Size = new System.Drawing.Size(600, 50);
            this.SubtitleLabel.TabIndex = 1;
            this.SubtitleLabel.Text = "An admin must approve your account before you can log in.";
            this.SubtitleLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // FieldsPanel
            //
            this.FieldsPanel.AutoScroll = true;
            this.FieldsPanel.Controls.Add(this.FormLayout);
            this.FieldsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FieldsPanel.Location = new System.Drawing.Point(0, 130);
            this.FieldsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.FieldsPanel.Name = "FieldsPanel";
            this.FieldsPanel.Size = new System.Drawing.Size(600, 430);
            this.FieldsPanel.TabIndex = 1;
            //
            // FormLayout
            //
            this.FormLayout.AutoSize = true;
            this.FormLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.FormLayout.ColumnCount = 1;
            this.FormLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FormLayout.Controls.Add(this.FullNameLabel, 0, 0);
            this.FormLayout.Controls.Add(this.FullNameTextBox, 0, 1);
            this.FormLayout.Controls.Add(this.BorrowerIdLabel, 0, 2);
            this.FormLayout.Controls.Add(this.BorrowerIdTextBox, 0, 3);
            this.FormLayout.Controls.Add(this.DepartmentLabel, 0, 4);
            this.FormLayout.Controls.Add(this.DepartmentTextBox, 0, 5);
            this.FormLayout.Controls.Add(this.ContactNumberLabel, 0, 6);
            this.FormLayout.Controls.Add(this.ContactNumberTextBox, 0, 7);
            this.FormLayout.Controls.Add(this.EmailLabel, 0, 8);
            this.FormLayout.Controls.Add(this.EmailTextBox, 0, 9);
            this.FormLayout.Controls.Add(this.UsernameLabel, 0, 10);
            this.FormLayout.Controls.Add(this.UsernameTextBox, 0, 11);
            this.FormLayout.Controls.Add(this.PasswordLabel, 0, 12);
            this.FormLayout.Controls.Add(this.PasswordTextBox, 0, 13);
            this.FormLayout.Controls.Add(this.ConfirmPasswordLabel, 0, 14);
            this.FormLayout.Controls.Add(this.ConfirmPasswordTextBox, 0, 15);
            this.FormLayout.Controls.Add(this.ShowPasswordCheckBox, 0, 16);
            this.FormLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.FormLayout.Location = new System.Drawing.Point(0, 0);
            this.FormLayout.Margin = new System.Windows.Forms.Padding(0);
            this.FormLayout.Name = "FormLayout";
            this.FormLayout.Padding = new System.Windows.Forms.Padding(66, 12, 40, 12);
            this.FormLayout.RowCount = 17;
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FormLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.FormLayout.Size = new System.Drawing.Size(600, 664);
            this.FormLayout.TabIndex = 0;
            //
            // FullNameLabel
            //
            this.FullNameLabel.AutoSize = true;
            this.FullNameLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.FullNameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.FullNameLabel.Location = new System.Drawing.Point(70, 20);
            this.FullNameLabel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 2);
            this.FullNameLabel.Name = "FullNameLabel";
            this.FullNameLabel.Size = new System.Drawing.Size(85, 23);
            this.FullNameLabel.TabIndex = 0;
            this.FullNameLabel.Text = "Full name";
            //
            // FullNameTextBox
            //
            this.FullNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.FullNameTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.FullNameTextBox.Location = new System.Drawing.Point(70, 50);
            this.FullNameTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.FullNameTextBox.MaxLength = 100;
            this.FullNameTextBox.Name = "FullNameTextBox";
            this.FullNameTextBox.Size = new System.Drawing.Size(460, 32);
            this.FullNameTextBox.TabIndex = 1;
            //
            // BorrowerIdLabel
            //
            this.BorrowerIdLabel.AutoSize = true;
            this.BorrowerIdLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.BorrowerIdLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.BorrowerIdLabel.Location = new System.Drawing.Point(70, 95);
            this.BorrowerIdLabel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 2);
            this.BorrowerIdLabel.Name = "BorrowerIdLabel";
            this.BorrowerIdLabel.Size = new System.Drawing.Size(270, 23);
            this.BorrowerIdLabel.TabIndex = 2;
            this.BorrowerIdLabel.Text = "Borrower ID (student/employee no.)";
            //
            // BorrowerIdTextBox
            //
            this.BorrowerIdTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.BorrowerIdTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.BorrowerIdTextBox.Location = new System.Drawing.Point(70, 125);
            this.BorrowerIdTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BorrowerIdTextBox.MaxLength = 30;
            this.BorrowerIdTextBox.Name = "BorrowerIdTextBox";
            this.BorrowerIdTextBox.Size = new System.Drawing.Size(460, 32);
            this.BorrowerIdTextBox.TabIndex = 3;
            //
            // DepartmentLabel
            //
            this.DepartmentLabel.AutoSize = true;
            this.DepartmentLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.DepartmentLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.DepartmentLabel.Location = new System.Drawing.Point(70, 170);
            this.DepartmentLabel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 2);
            this.DepartmentLabel.Name = "DepartmentLabel";
            this.DepartmentLabel.Size = new System.Drawing.Size(148, 23);
            this.DepartmentLabel.TabIndex = 4;
            this.DepartmentLabel.Text = "Department/Class";
            //
            // DepartmentTextBox
            //
            this.DepartmentTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.DepartmentTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.DepartmentTextBox.Location = new System.Drawing.Point(70, 200);
            this.DepartmentTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DepartmentTextBox.MaxLength = 100;
            this.DepartmentTextBox.Name = "DepartmentTextBox";
            this.DepartmentTextBox.Size = new System.Drawing.Size(460, 32);
            this.DepartmentTextBox.TabIndex = 5;
            //
            // ContactNumberLabel
            //
            this.ContactNumberLabel.AutoSize = true;
            this.ContactNumberLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.ContactNumberLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.ContactNumberLabel.Location = new System.Drawing.Point(70, 245);
            this.ContactNumberLabel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 2);
            this.ContactNumberLabel.Name = "ContactNumberLabel";
            this.ContactNumberLabel.Size = new System.Drawing.Size(134, 23);
            this.ContactNumberLabel.TabIndex = 6;
            this.ContactNumberLabel.Text = "Contact number";
            //
            // ContactNumberTextBox
            //
            this.ContactNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ContactNumberTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.ContactNumberTextBox.Location = new System.Drawing.Point(70, 275);
            this.ContactNumberTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ContactNumberTextBox.MaxLength = 30;
            this.ContactNumberTextBox.Name = "ContactNumberTextBox";
            this.ContactNumberTextBox.Size = new System.Drawing.Size(460, 32);
            this.ContactNumberTextBox.TabIndex = 7;
            //
            // EmailLabel
            //
            this.EmailLabel.AutoSize = true;
            this.EmailLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.EmailLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.EmailLabel.Location = new System.Drawing.Point(70, 320);
            this.EmailLabel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 2);
            this.EmailLabel.Name = "EmailLabel";
            this.EmailLabel.Size = new System.Drawing.Size(51, 23);
            this.EmailLabel.TabIndex = 8;
            this.EmailLabel.Text = "Email";
            //
            // EmailTextBox
            //
            this.EmailTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.EmailTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.EmailTextBox.Location = new System.Drawing.Point(70, 350);
            this.EmailTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.EmailTextBox.MaxLength = 100;
            this.EmailTextBox.Name = "EmailTextBox";
            this.EmailTextBox.Size = new System.Drawing.Size(460, 32);
            this.EmailTextBox.TabIndex = 9;
            //
            // UsernameLabel
            //
            this.UsernameLabel.AutoSize = true;
            this.UsernameLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.UsernameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.UsernameLabel.Location = new System.Drawing.Point(70, 395);
            this.UsernameLabel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 2);
            this.UsernameLabel.Name = "UsernameLabel";
            this.UsernameLabel.Size = new System.Drawing.Size(87, 23);
            this.UsernameLabel.TabIndex = 10;
            this.UsernameLabel.Text = "Username";
            //
            // UsernameTextBox
            //
            this.UsernameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.UsernameTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.UsernameTextBox.Location = new System.Drawing.Point(70, 425);
            this.UsernameTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.UsernameTextBox.MaxLength = 50;
            this.UsernameTextBox.Name = "UsernameTextBox";
            this.UsernameTextBox.Size = new System.Drawing.Size(460, 32);
            this.UsernameTextBox.TabIndex = 11;
            //
            // PasswordLabel
            //
            this.PasswordLabel.AutoSize = true;
            this.PasswordLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.PasswordLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.PasswordLabel.Location = new System.Drawing.Point(70, 470);
            this.PasswordLabel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 2);
            this.PasswordLabel.Name = "PasswordLabel";
            this.PasswordLabel.Size = new System.Drawing.Size(290, 23);
            this.PasswordLabel.TabIndex = 12;
            this.PasswordLabel.Text = "Password (at least 8 characters, 1 number, 1 symbol)";
            //
            // PasswordTextBox
            //
            this.PasswordTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PasswordTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.PasswordTextBox.Location = new System.Drawing.Point(70, 500);
            this.PasswordTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.PasswordTextBox.MaxLength = 128;
            this.PasswordTextBox.Name = "PasswordTextBox";
            this.PasswordTextBox.Size = new System.Drawing.Size(460, 32);
            this.PasswordTextBox.TabIndex = 13;
            this.PasswordTextBox.UseSystemPasswordChar = true;
            //
            // ConfirmPasswordLabel
            //
            this.ConfirmPasswordLabel.AutoSize = true;
            this.ConfirmPasswordLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.ConfirmPasswordLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.ConfirmPasswordLabel.Location = new System.Drawing.Point(70, 545);
            this.ConfirmPasswordLabel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 2);
            this.ConfirmPasswordLabel.Name = "ConfirmPasswordLabel";
            this.ConfirmPasswordLabel.Size = new System.Drawing.Size(149, 23);
            this.ConfirmPasswordLabel.TabIndex = 14;
            this.ConfirmPasswordLabel.Text = "Confirm password";
            //
            // ConfirmPasswordTextBox
            //
            this.ConfirmPasswordTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ConfirmPasswordTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.ConfirmPasswordTextBox.Location = new System.Drawing.Point(70, 575);
            this.ConfirmPasswordTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ConfirmPasswordTextBox.MaxLength = 128;
            this.ConfirmPasswordTextBox.Name = "ConfirmPasswordTextBox";
            this.ConfirmPasswordTextBox.Size = new System.Drawing.Size(460, 32);
            this.ConfirmPasswordTextBox.TabIndex = 15;
            this.ConfirmPasswordTextBox.UseSystemPasswordChar = true;
            //
            // ShowPasswordCheckBox
            //
            this.ShowPasswordCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ShowPasswordCheckBox.AutoSize = true;
            this.ShowPasswordCheckBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ShowPasswordCheckBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.ShowPasswordCheckBox.Location = new System.Drawing.Point(70, 618);
            this.ShowPasswordCheckBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ShowPasswordCheckBox.Name = "ShowPasswordCheckBox";
            this.ShowPasswordCheckBox.Size = new System.Drawing.Size(158, 27);
            this.ShowPasswordCheckBox.TabIndex = 16;
            this.ShowPasswordCheckBox.Text = "Show passwords";
            this.ShowPasswordCheckBox.UseVisualStyleBackColor = true;
            this.ShowPasswordCheckBox.CheckedChanged += new System.EventHandler(this.ShowPasswordCheckBox_CheckedChanged);
            //
            // ButtonsPanel
            //
            this.ButtonsPanel.Controls.Add(this.CreateAccountButton);
            this.ButtonsPanel.Controls.Add(this.BackToLoginButton);
            this.ButtonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonsPanel.Location = new System.Drawing.Point(0, 560);
            this.ButtonsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.ButtonsPanel.Name = "ButtonsPanel";
            this.ButtonsPanel.Size = new System.Drawing.Size(600, 80);
            this.ButtonsPanel.TabIndex = 2;
            //
            // CreateAccountButton
            //
            this.CreateAccountButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.CreateAccountButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CreateAccountButton.FlatAppearance.BorderSize = 0;
            this.CreateAccountButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CreateAccountButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.CreateAccountButton.ForeColor = System.Drawing.Color.White;
            this.CreateAccountButton.Location = new System.Drawing.Point(70, 14);
            this.CreateAccountButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CreateAccountButton.Name = "CreateAccountButton";
            this.CreateAccountButton.Size = new System.Drawing.Size(225, 50);
            this.CreateAccountButton.TabIndex = 0;
            this.CreateAccountButton.Text = "Create Account";
            this.CreateAccountButton.UseVisualStyleBackColor = false;
            this.CreateAccountButton.Click += new System.EventHandler(this.CreateAccountButton_Click);
            //
            // BackToLoginButton
            //
            this.BackToLoginButton.BackColor = System.Drawing.Color.White;
            this.BackToLoginButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BackToLoginButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BackToLoginButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.BackToLoginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BackToLoginButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.BackToLoginButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.BackToLoginButton.Location = new System.Drawing.Point(305, 14);
            this.BackToLoginButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BackToLoginButton.Name = "BackToLoginButton";
            this.BackToLoginButton.Size = new System.Drawing.Size(225, 50);
            this.BackToLoginButton.TabIndex = 1;
            this.BackToLoginButton.Text = "Back to Login";
            this.BackToLoginButton.UseVisualStyleBackColor = false;
            //
            // SignUpErrorProvider
            //
            this.SignUpErrorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.SignUpErrorProvider.ContainerControl = this;
            //
            // SignUpForm
            //
            this.AcceptButton = this.CreateAccountButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.BackToLoginButton;
            this.ClientSize = new System.Drawing.Size(600, 640);
            this.Controls.Add(this.FieldsPanel);
            this.Controls.Add(this.ButtonsPanel);
            this.Controls.Add(this.HeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SignUpForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Create an Account - Equipment Checkout and Maintenance System";
            this.HeaderPanel.ResumeLayout(false);
            this.TitleLayout.ResumeLayout(false);
            this.TitleLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogoPictureBox)).EndInit();
            this.FieldsPanel.ResumeLayout(false);
            this.FieldsPanel.PerformLayout();
            this.FormLayout.ResumeLayout(false);
            this.FormLayout.PerformLayout();
            this.ButtonsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.SignUpErrorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.TableLayoutPanel TitleLayout;
        private System.Windows.Forms.PictureBox LogoPictureBox;
        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.Label SubtitleLabel;
        private System.Windows.Forms.Panel FieldsPanel;
        private System.Windows.Forms.TableLayoutPanel FormLayout;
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
        private System.Windows.Forms.Label UsernameLabel;
        private System.Windows.Forms.TextBox UsernameTextBox;
        private System.Windows.Forms.Label PasswordLabel;
        private System.Windows.Forms.TextBox PasswordTextBox;
        private System.Windows.Forms.Label ConfirmPasswordLabel;
        private System.Windows.Forms.TextBox ConfirmPasswordTextBox;
        private System.Windows.Forms.CheckBox ShowPasswordCheckBox;
        private System.Windows.Forms.Panel ButtonsPanel;
        private System.Windows.Forms.Button CreateAccountButton;
        private System.Windows.Forms.Button BackToLoginButton;
        private System.Windows.Forms.ErrorProvider SignUpErrorProvider;
    }
}
