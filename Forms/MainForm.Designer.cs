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
            this.SidebarPanel = new System.Windows.Forms.Panel();
            this.NavFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.DashboardNavButton = new System.Windows.Forms.Button();
            this.CatalogNavButton = new System.Windows.Forms.Button();
            this.BorrowersNavButton = new System.Windows.Forms.Button();
            this.CheckoutNavButton = new System.Windows.Forms.Button();
            this.ReturnsNavButton = new System.Windows.Forms.Button();
            this.MaintenanceNavButton = new System.Windows.Forms.Button();
            this.ReportsNavButton = new System.Windows.Forms.Button();
            this.LogoutButton = new System.Windows.Forms.Button();
            this.BrandPanel = new System.Windows.Forms.Panel();
            this.BrandSubtitleLabel = new System.Windows.Forms.Label();
            this.BrandTitleLabel = new System.Windows.Forms.Label();
            this.HeaderPanel = new System.Windows.Forms.Panel();
            this.HeaderLayout = new System.Windows.Forms.TableLayoutPanel();
            this.ScreenTitleLabel = new System.Windows.Forms.Label();
            this.UserInfoFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.UserNameLabel = new System.Windows.Forms.Label();
            this.RoleBadgeLabel = new System.Windows.Forms.Label();
            this.HeaderDividerPanel = new System.Windows.Forms.Panel();
            this.ContentHostPanel = new System.Windows.Forms.Panel();
            this.SidebarPanel.SuspendLayout();
            this.NavFlowPanel.SuspendLayout();
            this.BrandPanel.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            this.HeaderLayout.SuspendLayout();
            this.UserInfoFlowPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // SidebarPanel
            //
            this.SidebarPanel.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.SidebarPanel.Controls.Add(this.NavFlowPanel);
            this.SidebarPanel.Controls.Add(this.LogoutButton);
            this.SidebarPanel.Controls.Add(this.BrandPanel);
            this.SidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.SidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.SidebarPanel.Name = "SidebarPanel";
            this.SidebarPanel.Size = new System.Drawing.Size(240, 820);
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
            this.NavFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NavFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.NavFlowPanel.Location = new System.Drawing.Point(0, 76);
            this.NavFlowPanel.Name = "NavFlowPanel";
            this.NavFlowPanel.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.NavFlowPanel.Size = new System.Drawing.Size(240, 692);
            this.NavFlowPanel.TabIndex = 1;
            this.NavFlowPanel.WrapContents = false;
            //
            // DashboardNavButton
            //
            this.DashboardNavButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DashboardNavButton.FlatAppearance.BorderSize = 0;
            this.DashboardNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.DashboardNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DashboardNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.DashboardNavButton.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.DashboardNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.DashboardNavButton.Name = "DashboardNavButton";
            this.DashboardNavButton.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.DashboardNavButton.Size = new System.Drawing.Size(240, 46);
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
            this.CatalogNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.CatalogNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CatalogNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CatalogNavButton.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.CatalogNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.CatalogNavButton.Name = "CatalogNavButton";
            this.CatalogNavButton.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.CatalogNavButton.Size = new System.Drawing.Size(240, 46);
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
            this.BorrowersNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.BorrowersNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BorrowersNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BorrowersNavButton.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.BorrowersNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.BorrowersNavButton.Name = "BorrowersNavButton";
            this.BorrowersNavButton.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.BorrowersNavButton.Size = new System.Drawing.Size(240, 46);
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
            this.CheckoutNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.CheckoutNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CheckoutNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CheckoutNavButton.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.CheckoutNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.CheckoutNavButton.Name = "CheckoutNavButton";
            this.CheckoutNavButton.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.CheckoutNavButton.Size = new System.Drawing.Size(240, 46);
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
            this.ReturnsNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.ReturnsNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReturnsNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ReturnsNavButton.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.ReturnsNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.ReturnsNavButton.Name = "ReturnsNavButton";
            this.ReturnsNavButton.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.ReturnsNavButton.Size = new System.Drawing.Size(240, 46);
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
            this.MaintenanceNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.MaintenanceNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MaintenanceNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MaintenanceNavButton.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.MaintenanceNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.MaintenanceNavButton.Name = "MaintenanceNavButton";
            this.MaintenanceNavButton.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.MaintenanceNavButton.Size = new System.Drawing.Size(240, 46);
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
            this.ReportsNavButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.ReportsNavButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReportsNavButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ReportsNavButton.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.ReportsNavButton.Margin = new System.Windows.Forms.Padding(0);
            this.ReportsNavButton.Name = "ReportsNavButton";
            this.ReportsNavButton.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.ReportsNavButton.Size = new System.Drawing.Size(240, 46);
            this.ReportsNavButton.TabIndex = 6;
            this.ReportsNavButton.Tag = "Reports";
            this.ReportsNavButton.Text = "Reports";
            this.ReportsNavButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ReportsNavButton.UseVisualStyleBackColor = false;
            this.ReportsNavButton.Click += new System.EventHandler(this.NavButton_Click);
            //
            // LogoutButton
            //
            this.LogoutButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LogoutButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.LogoutButton.FlatAppearance.BorderSize = 0;
            this.LogoutButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.LogoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LogoutButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.LogoutButton.ForeColor = System.Drawing.Color.FromArgb(248, 113, 113);
            this.LogoutButton.Location = new System.Drawing.Point(0, 768);
            this.LogoutButton.Name = "LogoutButton";
            this.LogoutButton.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.LogoutButton.Size = new System.Drawing.Size(240, 52);
            this.LogoutButton.TabIndex = 2;
            this.LogoutButton.Text = "Logout";
            this.LogoutButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LogoutButton.UseVisualStyleBackColor = false;
            this.LogoutButton.Click += new System.EventHandler(this.LogoutButton_Click);
            //
            // BrandPanel
            //
            this.BrandPanel.Controls.Add(this.BrandSubtitleLabel);
            this.BrandPanel.Controls.Add(this.BrandTitleLabel);
            this.BrandPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.BrandPanel.Location = new System.Drawing.Point(0, 0);
            this.BrandPanel.Name = "BrandPanel";
            this.BrandPanel.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.BrandPanel.Size = new System.Drawing.Size(240, 76);
            this.BrandPanel.TabIndex = 0;
            //
            // BrandSubtitleLabel
            //
            this.BrandSubtitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.BrandSubtitleLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.BrandSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.BrandSubtitleLabel.Location = new System.Drawing.Point(20, 44);
            this.BrandSubtitleLabel.Name = "BrandSubtitleLabel";
            this.BrandSubtitleLabel.Size = new System.Drawing.Size(220, 22);
            this.BrandSubtitleLabel.TabIndex = 1;
            this.BrandSubtitleLabel.Text = "Checkout && Maintenance System";
            //
            // BrandTitleLabel
            //
            this.BrandTitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.BrandTitleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.BrandTitleLabel.ForeColor = System.Drawing.Color.White;
            this.BrandTitleLabel.Location = new System.Drawing.Point(20, 0);
            this.BrandTitleLabel.Name = "BrandTitleLabel";
            this.BrandTitleLabel.Size = new System.Drawing.Size(220, 44);
            this.BrandTitleLabel.TabIndex = 0;
            this.BrandTitleLabel.Text = "EquipTrack";
            this.BrandTitleLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // HeaderPanel
            //
            this.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.HeaderPanel.Controls.Add(this.HeaderLayout);
            this.HeaderPanel.Controls.Add(this.HeaderDividerPanel);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.Location = new System.Drawing.Point(240, 0);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.HeaderPanel.Size = new System.Drawing.Size(1120, 64);
            this.HeaderPanel.TabIndex = 1;
            //
            // HeaderLayout
            //
            this.HeaderLayout.ColumnCount = 2;
            this.HeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.HeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.HeaderLayout.Controls.Add(this.ScreenTitleLabel, 0, 0);
            this.HeaderLayout.Controls.Add(this.UserInfoFlowPanel, 1, 0);
            this.HeaderLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HeaderLayout.Location = new System.Drawing.Point(24, 0);
            this.HeaderLayout.Name = "HeaderLayout";
            this.HeaderLayout.RowCount = 1;
            this.HeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.HeaderLayout.Size = new System.Drawing.Size(1072, 63);
            this.HeaderLayout.TabIndex = 0;
            //
            // ScreenTitleLabel
            //
            this.ScreenTitleLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ScreenTitleLabel.AutoSize = true;
            this.ScreenTitleLabel.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.ScreenTitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ScreenTitleLabel.Name = "ScreenTitleLabel";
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
            this.UserInfoFlowPanel.Name = "UserInfoFlowPanel";
            this.UserInfoFlowPanel.TabIndex = 1;
            this.UserInfoFlowPanel.WrapContents = false;
            //
            // UserNameLabel
            //
            this.UserNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.UserNameLabel.AutoSize = true;
            this.UserNameLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.UserNameLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.UserNameLabel.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.UserNameLabel.Name = "UserNameLabel";
            this.UserNameLabel.TabIndex = 0;
            this.UserNameLabel.Text = "Juan Dela Cruz";
            //
            // RoleBadgeLabel
            //
            this.RoleBadgeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.RoleBadgeLabel.AutoSize = true;
            this.RoleBadgeLabel.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.RoleBadgeLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.RoleBadgeLabel.ForeColor = System.Drawing.Color.White;
            this.RoleBadgeLabel.Margin = new System.Windows.Forms.Padding(0);
            this.RoleBadgeLabel.Name = "RoleBadgeLabel";
            this.RoleBadgeLabel.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.RoleBadgeLabel.TabIndex = 1;
            this.RoleBadgeLabel.Text = "Admin / Equipment Manager";
            //
            // HeaderDividerPanel
            //
            this.HeaderDividerPanel.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.HeaderDividerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.HeaderDividerPanel.Location = new System.Drawing.Point(24, 63);
            this.HeaderDividerPanel.Name = "HeaderDividerPanel";
            this.HeaderDividerPanel.Size = new System.Drawing.Size(1072, 1);
            this.HeaderDividerPanel.TabIndex = 1;
            //
            // ContentHostPanel
            //
            this.ContentHostPanel.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ContentHostPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ContentHostPanel.Location = new System.Drawing.Point(240, 64);
            this.ContentHostPanel.Name = "ContentHostPanel";
            this.ContentHostPanel.Padding = new System.Windows.Forms.Padding(20);
            this.ContentHostPanel.Size = new System.Drawing.Size(1120, 756);
            this.ContentHostPanel.TabIndex = 0;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1360, 820);
            this.Controls.Add(this.ContentHostPanel);
            this.Controls.Add(this.HeaderPanel);
            this.Controls.Add(this.SidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(1180, 720);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Equipment Checkout and Maintenance System";
            this.SidebarPanel.ResumeLayout(false);
            this.NavFlowPanel.ResumeLayout(false);
            this.NavFlowPanel.PerformLayout();
            this.BrandPanel.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            this.HeaderLayout.ResumeLayout(false);
            this.HeaderLayout.PerformLayout();
            this.UserInfoFlowPanel.ResumeLayout(false);
            this.UserInfoFlowPanel.PerformLayout();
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
        private System.Windows.Forms.Button LogoutButton;
        private System.Windows.Forms.Panel BrandPanel;
        private System.Windows.Forms.Label BrandSubtitleLabel;
        private System.Windows.Forms.Label BrandTitleLabel;
        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.TableLayoutPanel HeaderLayout;
        private System.Windows.Forms.Label ScreenTitleLabel;
        private System.Windows.Forms.FlowLayoutPanel UserInfoFlowPanel;
        private System.Windows.Forms.Label UserNameLabel;
        private System.Windows.Forms.Label RoleBadgeLabel;
        private System.Windows.Forms.Panel HeaderDividerPanel;
        private System.Windows.Forms.Panel ContentHostPanel;
    }
}
