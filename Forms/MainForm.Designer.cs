namespace EquipCheckoutMaintenance_System
{
    partial class MainForm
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
            this.SidebarPanel = new System.Windows.Forms.Panel();
            this.NavFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.DashboardNavButton = new System.Windows.Forms.Button();
            this.CatalogNavButton = new System.Windows.Forms.Button();
            this.BorrowersNavButton = new System.Windows.Forms.Button();
            this.CheckoutNavButton = new System.Windows.Forms.Button();
            this.ReturnsNavButton = new System.Windows.Forms.Button();
            this.MaintenanceNavButton = new System.Windows.Forms.Button();
            this.ReportsNavButton = new System.Windows.Forms.Button();
            this.RequestsNavButton = new System.Windows.Forms.Button();
            this.LogoutButton = new System.Windows.Forms.Button();
            this.BrandPanel = new System.Windows.Forms.Panel();
            this.BrandLogoPictureBox = new System.Windows.Forms.PictureBox();
            this.HeaderPanel = new System.Windows.Forms.Panel();
            this.HeaderLayout = new System.Windows.Forms.TableLayoutPanel();
            this.ScreenTitleLabel = new System.Windows.Forms.Label();
            this.UserInfoFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.UserNameLabel = new System.Windows.Forms.Label();
            this.RoleBadgeLabel = new System.Windows.Forms.Label();
            this.RoleBadgeToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.HeaderDividerPanel = new System.Windows.Forms.Panel();
            this.ContentHostPanel = new System.Windows.Forms.Panel();
            this.TestModeBannerPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.TestModeLabel = new System.Windows.Forms.Label();
            this.TurnOffTestModeLinkLabel = new System.Windows.Forms.LinkLabel();
            this.SidebarPanel.SuspendLayout();
            this.NavFlowPanel.SuspendLayout();
            this.BrandPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BrandLogoPictureBox)).BeginInit();
            this.HeaderPanel.SuspendLayout();
            this.HeaderLayout.SuspendLayout();
            this.UserInfoFlowPanel.SuspendLayout();
            this.TestModeBannerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // SidebarPanel
            // 
            this.SidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.SidebarPanel.Controls.Add(this.NavFlowPanel);
            this.SidebarPanel.Controls.Add(this.LogoutButton);
            this.SidebarPanel.Controls.Add(this.BrandPanel);
            this.SidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.SidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.SidebarPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.SidebarPanel.Name = "SidebarPanel";
            this.SidebarPanel.Size = new System.Drawing.Size(300, 1025);
            this.SidebarPanel.TabIndex = 2;
            // 
            // NavFlowPanel
            // 
            this.NavFlowPanel.Controls.Add(this.DashboardNavButton);
            this.NavFlowPanel.Controls.Add(this.CatalogNavButton);
            this.NavFlowPanel.Controls.Add(this.BorrowersNavButton);
            this.NavFlowPanel.Controls.Add(this.CheckoutNavButton);
            this.NavFlowPanel.Controls.Add(this.ReturnsNavButton);
            this.NavFlowPanel.Controls.Add(this.MaintenanceNavButton);
            this.NavFlowPanel.Controls.Add(this.ReportsNavButton);
            this.NavFlowPanel.Controls.Add(this.RequestsNavButton);
            this.NavFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NavFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.NavFlowPanel.Location = new System.Drawing.Point(0, 95);
            this.NavFlowPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.NavFlowPanel.Name = "NavFlowPanel";
            this.NavFlowPanel.Padding = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.NavFlowPanel.Size = new System.Drawing.Size(300, 865);
            this.NavFlowPanel.TabIndex = 1;
            this.NavFlowPanel.WrapContents = false;
            // 
            // DashboardNavButton
            // 
            this.DashboardNavButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DashboardNavButton.FlatAppearance.BorderSize = 0;
            this.DashboardNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.DashboardNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DashboardNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.DashboardNavButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.DashboardNavButton.Location = new System.Drawing.Point(0, 15);
            this.DashboardNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.DashboardNavButton.Name = "DashboardNavButton";
            this.DashboardNavButton.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.DashboardNavButton.Size = new System.Drawing.Size(300, 58);
            this.DashboardNavButton.TabIndex = 0;
            this.DashboardNavButton.Tag = "Dashboard";
            this.DashboardNavButton.Text = "Dashboard";
            this.DashboardNavButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.DashboardNavButton.UseVisualStyleBackColor = false;
            this.DashboardNavButton.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // CatalogNavButton
            // 
            this.CatalogNavButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CatalogNavButton.FlatAppearance.BorderSize = 0;
            this.CatalogNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.CatalogNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CatalogNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CatalogNavButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.CatalogNavButton.Location = new System.Drawing.Point(0, 73);
            this.CatalogNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.CatalogNavButton.Name = "CatalogNavButton";
            this.CatalogNavButton.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.CatalogNavButton.Size = new System.Drawing.Size(300, 58);
            this.CatalogNavButton.TabIndex = 1;
            this.CatalogNavButton.Tag = "Catalog";
            this.CatalogNavButton.Text = "Equipment Catalog";
            this.CatalogNavButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.CatalogNavButton.UseVisualStyleBackColor = false;
            this.CatalogNavButton.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // BorrowersNavButton
            // 
            this.BorrowersNavButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BorrowersNavButton.FlatAppearance.BorderSize = 0;
            this.BorrowersNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.BorrowersNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BorrowersNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BorrowersNavButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.BorrowersNavButton.Location = new System.Drawing.Point(0, 131);
            this.BorrowersNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.BorrowersNavButton.Name = "BorrowersNavButton";
            this.BorrowersNavButton.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.BorrowersNavButton.Size = new System.Drawing.Size(300, 58);
            this.BorrowersNavButton.TabIndex = 2;
            this.BorrowersNavButton.Tag = "Borrowers";
            this.BorrowersNavButton.Text = "Borrowers";
            this.BorrowersNavButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BorrowersNavButton.UseVisualStyleBackColor = false;
            this.BorrowersNavButton.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // CheckoutNavButton
            // 
            this.CheckoutNavButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CheckoutNavButton.FlatAppearance.BorderSize = 0;
            this.CheckoutNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.CheckoutNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CheckoutNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CheckoutNavButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.CheckoutNavButton.Location = new System.Drawing.Point(0, 189);
            this.CheckoutNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.CheckoutNavButton.Name = "CheckoutNavButton";
            this.CheckoutNavButton.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.CheckoutNavButton.Size = new System.Drawing.Size(300, 58);
            this.CheckoutNavButton.TabIndex = 3;
            this.CheckoutNavButton.Tag = "Checkout";
            this.CheckoutNavButton.Text = "Reservations && Checkouts";
            this.CheckoutNavButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.CheckoutNavButton.UseVisualStyleBackColor = false;
            this.CheckoutNavButton.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // ReturnsNavButton
            // 
            this.ReturnsNavButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ReturnsNavButton.FlatAppearance.BorderSize = 0;
            this.ReturnsNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.ReturnsNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReturnsNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ReturnsNavButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.ReturnsNavButton.Location = new System.Drawing.Point(0, 247);
            this.ReturnsNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.ReturnsNavButton.Name = "ReturnsNavButton";
            this.ReturnsNavButton.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.ReturnsNavButton.Size = new System.Drawing.Size(300, 58);
            this.ReturnsNavButton.TabIndex = 4;
            this.ReturnsNavButton.Tag = "Return";
            this.ReturnsNavButton.Text = "Returns && Condition";
            this.ReturnsNavButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ReturnsNavButton.UseVisualStyleBackColor = false;
            this.ReturnsNavButton.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // MaintenanceNavButton
            // 
            this.MaintenanceNavButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MaintenanceNavButton.FlatAppearance.BorderSize = 0;
            this.MaintenanceNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.MaintenanceNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MaintenanceNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MaintenanceNavButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.MaintenanceNavButton.Location = new System.Drawing.Point(0, 305);
            this.MaintenanceNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.MaintenanceNavButton.Name = "MaintenanceNavButton";
            this.MaintenanceNavButton.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.MaintenanceNavButton.Size = new System.Drawing.Size(300, 58);
            this.MaintenanceNavButton.TabIndex = 5;
            this.MaintenanceNavButton.Tag = "Maintenance";
            this.MaintenanceNavButton.Text = "Maintenance";
            this.MaintenanceNavButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.MaintenanceNavButton.UseVisualStyleBackColor = false;
            this.MaintenanceNavButton.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // ReportsNavButton
            // 
            this.ReportsNavButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ReportsNavButton.FlatAppearance.BorderSize = 0;
            this.ReportsNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.ReportsNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReportsNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ReportsNavButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.ReportsNavButton.Location = new System.Drawing.Point(0, 363);
            this.ReportsNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.ReportsNavButton.Name = "ReportsNavButton";
            this.ReportsNavButton.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.ReportsNavButton.Size = new System.Drawing.Size(300, 58);
            this.ReportsNavButton.TabIndex = 6;
            this.ReportsNavButton.Tag = "Reports";
            this.ReportsNavButton.Text = "Reports";
            this.ReportsNavButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ReportsNavButton.UseVisualStyleBackColor = false;
            this.ReportsNavButton.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // RequestsNavButton
            // 
            this.RequestsNavButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RequestsNavButton.FlatAppearance.BorderSize = 0;
            this.RequestsNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.RequestsNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RequestsNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.RequestsNavButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.RequestsNavButton.Location = new System.Drawing.Point(0, 421);
            this.RequestsNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.RequestsNavButton.Name = "RequestsNavButton";
            this.RequestsNavButton.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.RequestsNavButton.Size = new System.Drawing.Size(300, 58);
            this.RequestsNavButton.TabIndex = 7;
            this.RequestsNavButton.Tag = "Requests";
            this.RequestsNavButton.Text = "Borrower Requests";
            this.RequestsNavButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.RequestsNavButton.UseVisualStyleBackColor = false;
            this.RequestsNavButton.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // LogoutButton
            // 
            this.LogoutButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LogoutButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.LogoutButton.FlatAppearance.BorderSize = 0;
            this.LogoutButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.LogoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LogoutButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.LogoutButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.LogoutButton.Location = new System.Drawing.Point(0, 960);
            this.LogoutButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.LogoutButton.Name = "LogoutButton";
            this.LogoutButton.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.LogoutButton.Size = new System.Drawing.Size(300, 65);
            this.LogoutButton.TabIndex = 2;
            this.LogoutButton.Text = "Logout";
            this.LogoutButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LogoutButton.UseVisualStyleBackColor = false;
            this.LogoutButton.Click += new System.EventHandler(this.LogoutButton_Click);
            // 
            // BrandPanel
            // 
            this.BrandPanel.Controls.Add(this.BrandLogoPictureBox);
            this.BrandPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.BrandPanel.Location = new System.Drawing.Point(0, 0);
            this.BrandPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BrandPanel.Name = "BrandPanel";
            this.BrandPanel.Padding = new System.Windows.Forms.Padding(25, 14, 25, 14);
            this.BrandPanel.Size = new System.Drawing.Size(300, 95);
            this.BrandPanel.TabIndex = 0;
            // 
            // BrandLogoPictureBox
            // 
            this.BrandLogoPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.BrandLogoPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BrandLogoPictureBox.Image = global::EquipCheckoutMaintenance_System.Properties.Resources.EquipTrack_Lockup_Dark;
            this.BrandLogoPictureBox.Location = new System.Drawing.Point(25, 14);
            this.BrandLogoPictureBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BrandLogoPictureBox.Name = "BrandLogoPictureBox";
            this.BrandLogoPictureBox.Size = new System.Drawing.Size(250, 67);
            this.BrandLogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.BrandLogoPictureBox.TabIndex = 0;
            this.BrandLogoPictureBox.TabStop = false;
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.HeaderPanel.Controls.Add(this.HeaderLayout);
            this.HeaderPanel.Controls.Add(this.HeaderDividerPanel);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.Location = new System.Drawing.Point(300, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Padding = new System.Windows.Forms.Padding(30, 0, 30, 0);
            this.HeaderPanel.Size = new System.Drawing.Size(1400, 80);
            this.HeaderPanel.TabIndex = 1;
            // 
            // HeaderLayout
            // 
            this.HeaderLayout.ColumnCount = 2;
            this.HeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.HeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.HeaderLayout.Controls.Add(this.ScreenTitleLabel, 0, 0);
            this.HeaderLayout.Controls.Add(this.UserInfoFlowPanel, 1, 0);
            this.HeaderLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HeaderLayout.Location = new System.Drawing.Point(30, 0);
            this.HeaderLayout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.HeaderLayout.Name = "HeaderLayout";
            this.HeaderLayout.RowCount = 1;
            this.HeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.HeaderLayout.Size = new System.Drawing.Size(1340, 79);
            this.HeaderLayout.TabIndex = 0;
            this.HeaderLayout.Paint += new System.Windows.Forms.PaintEventHandler(this.HeaderLayout_Paint);
            // 
            // ScreenTitleLabel
            // 
            this.ScreenTitleLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ScreenTitleLabel.AutoSize = true;
            this.ScreenTitleLabel.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.ScreenTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ScreenTitleLabel.Location = new System.Drawing.Point(4, 22);
            this.ScreenTitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ScreenTitleLabel.Name = "ScreenTitleLabel";
            this.ScreenTitleLabel.Size = new System.Drawing.Size(141, 35);
            this.ScreenTitleLabel.TabIndex = 0;
            this.ScreenTitleLabel.Text = "Dashboard";
            // 
            // UserInfoFlowPanel
            // 
            this.UserInfoFlowPanel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.UserInfoFlowPanel.AutoSize = true;
            this.UserInfoFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.UserInfoFlowPanel.Controls.Add(this.UserNameLabel);
            this.UserInfoFlowPanel.Controls.Add(this.RoleBadgeLabel);
            this.UserInfoFlowPanel.Location = new System.Drawing.Point(969, 25);
            this.UserInfoFlowPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.UserInfoFlowPanel.Name = "UserInfoFlowPanel";
            this.UserInfoFlowPanel.Size = new System.Drawing.Size(367, 29);
            this.UserInfoFlowPanel.TabIndex = 1;
            this.UserInfoFlowPanel.WrapContents = false;
            // 
            // UserNameLabel
            // 
            this.UserNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.UserNameLabel.AutoSize = true;
            this.UserNameLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.UserNameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.UserNameLabel.Location = new System.Drawing.Point(4, 3);
            this.UserNameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 12, 0);
            this.UserNameLabel.Name = "UserNameLabel";
            this.UserNameLabel.Size = new System.Drawing.Size(125, 23);
            this.UserNameLabel.TabIndex = 0;
            this.UserNameLabel.Text = "Juan Dela Cruz";
            // 
            // RoleBadgeLabel
            // 
            this.RoleBadgeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.RoleBadgeLabel.AutoSize = true;
            this.RoleBadgeLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.RoleBadgeLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.RoleBadgeLabel.ForeColor = System.Drawing.Color.White;
            this.RoleBadgeLabel.Location = new System.Drawing.Point(141, 0);
            this.RoleBadgeLabel.Margin = new System.Windows.Forms.Padding(0);
            this.RoleBadgeLabel.Name = "RoleBadgeLabel";
            this.RoleBadgeLabel.Padding = new System.Windows.Forms.Padding(12, 5, 12, 5);
            this.RoleBadgeLabel.Size = new System.Drawing.Size(226, 29);
            this.RoleBadgeLabel.TabIndex = 1;
            this.RoleBadgeLabel.Text = "Admin / Equipment Manager";
            // 
            // HeaderDividerPanel
            // 
            this.HeaderDividerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.HeaderDividerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.HeaderDividerPanel.Location = new System.Drawing.Point(30, 79);
            this.HeaderDividerPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.HeaderDividerPanel.Name = "HeaderDividerPanel";
            this.HeaderDividerPanel.Size = new System.Drawing.Size(1340, 1);
            this.HeaderDividerPanel.TabIndex = 1;
            // 
            // ContentHostPanel
            // 
            this.ContentHostPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ContentHostPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ContentHostPanel.Location = new System.Drawing.Point(300, 80);
            this.ContentHostPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ContentHostPanel.Name = "ContentHostPanel";
            this.ContentHostPanel.Padding = new System.Windows.Forms.Padding(25, 25, 25, 25);
            this.ContentHostPanel.Size = new System.Drawing.Size(1400, 945);
            this.ContentHostPanel.TabIndex = 0;
            // 
            // TestModeBannerPanel
            // 
            this.TestModeBannerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(204)))), ((int)(((byte)(21)))));
            this.TestModeBannerPanel.Controls.Add(this.TestModeLabel);
            this.TestModeBannerPanel.Controls.Add(this.TurnOffTestModeLinkLabel);
            this.TestModeBannerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TestModeBannerPanel.Location = new System.Drawing.Point(0, 0);
            this.TestModeBannerPanel.Name = "TestModeBannerPanel";
            this.TestModeBannerPanel.Padding = new System.Windows.Forms.Padding(20, 8, 20, 8);
            this.TestModeBannerPanel.Size = new System.Drawing.Size(1700, 42);
            this.TestModeBannerPanel.TabIndex = 3;
            this.TestModeBannerPanel.Visible = false;
            this.TestModeBannerPanel.WrapContents = false;
            // 
            // TestModeLabel
            // 
            this.TestModeLabel.AutoSize = true;
            this.TestModeLabel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.TestModeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.TestModeLabel.Name = "TestModeLabel";
            this.TestModeLabel.TabIndex = 0;
            this.TestModeLabel.Text = "TEST MODE";
            // 
            // TurnOffTestModeLinkLabel
            // 
            this.TurnOffTestModeLinkLabel.AutoSize = true;
            this.TurnOffTestModeLinkLabel.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.TurnOffTestModeLinkLabel.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.TurnOffTestModeLinkLabel.Name = "TurnOffTestModeLinkLabel";
            this.TurnOffTestModeLinkLabel.TabIndex = 1;
            this.TurnOffTestModeLinkLabel.TabStop = true;
            this.TurnOffTestModeLinkLabel.Text = "Turn off";
            this.TurnOffTestModeLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.TurnOffTestModeLinkLabel_LinkClicked);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1700, 1025);
            this.Controls.Add(this.ContentHostPanel);
            this.Controls.Add(this.HeaderPanel);
            this.Controls.Add(this.SidebarPanel);
            this.Controls.Add(this.TestModeBannerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1470, 888);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Equipment Checkout and Maintenance System";
            this.SidebarPanel.ResumeLayout(false);
            this.NavFlowPanel.ResumeLayout(false);
            this.BrandPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.BrandLogoPictureBox)).EndInit();
            this.HeaderPanel.ResumeLayout(false);
            this.HeaderLayout.ResumeLayout(false);
            this.HeaderLayout.PerformLayout();
            this.UserInfoFlowPanel.ResumeLayout(false);
            this.UserInfoFlowPanel.PerformLayout();
            this.TestModeBannerPanel.ResumeLayout(false);
            this.TestModeBannerPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel SidebarPanel;
        private System.Windows.Forms.FlowLayoutPanel NavFlowPanel;
        private System.Windows.Forms.Button DashboardNavButton;
        private System.Windows.Forms.Button CatalogNavButton;
        private System.Windows.Forms.Button BorrowersNavButton;
        private System.Windows.Forms.Button CheckoutNavButton;
        private System.Windows.Forms.Button ReturnsNavButton;
        private System.Windows.Forms.Button MaintenanceNavButton;
        private System.Windows.Forms.Button ReportsNavButton;
        private System.Windows.Forms.Button RequestsNavButton;
        private System.Windows.Forms.Button LogoutButton;
        private System.Windows.Forms.Panel BrandPanel;
        private System.Windows.Forms.PictureBox BrandLogoPictureBox;
        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.TableLayoutPanel HeaderLayout;
        private System.Windows.Forms.Label ScreenTitleLabel;
        private System.Windows.Forms.FlowLayoutPanel UserInfoFlowPanel;
        private System.Windows.Forms.Label UserNameLabel;
        private System.Windows.Forms.Label RoleBadgeLabel;
        private System.Windows.Forms.ToolTip RoleBadgeToolTip;
        private System.Windows.Forms.Panel HeaderDividerPanel;
        private System.Windows.Forms.Panel ContentHostPanel;
        private System.Windows.Forms.FlowLayoutPanel TestModeBannerPanel;
        private System.Windows.Forms.Label TestModeLabel;
        private System.Windows.Forms.LinkLabel TurnOffTestModeLinkLabel;
    }
}
