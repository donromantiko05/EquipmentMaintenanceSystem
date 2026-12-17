namespace EquipCheckoutMaintenance_System
{
    partial class DashboardView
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.RootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.KpiLayout = new System.Windows.Forms.TableLayoutPanel();
            this.AvailableCardPanel = new System.Windows.Forms.Panel();
            this.AvailableValueLabel = new System.Windows.Forms.Label();
            this.AvailableCaptionLabel = new System.Windows.Forms.Label();
            this.AvailableTitleLabel = new System.Windows.Forms.Label();
            this.AvailableAccentPanel = new System.Windows.Forms.Panel();
            this.CheckedOutCardPanel = new System.Windows.Forms.Panel();
            this.CheckedOutValueLabel = new System.Windows.Forms.Label();
            this.CheckedOutCaptionLabel = new System.Windows.Forms.Label();
            this.CheckedOutTitleLabel = new System.Windows.Forms.Label();
            this.CheckedOutAccentPanel = new System.Windows.Forms.Panel();
            this.OverdueCardPanel = new System.Windows.Forms.Panel();
            this.OverdueValueLabel = new System.Windows.Forms.Label();
            this.OverdueCaptionLabel = new System.Windows.Forms.Label();
            this.OverdueTitleLabel = new System.Windows.Forms.Label();
            this.OverdueAccentPanel = new System.Windows.Forms.Panel();
            this.MaintenanceCardPanel = new System.Windows.Forms.Panel();
            this.MaintenanceValueLabel = new System.Windows.Forms.Label();
            this.MaintenanceCaptionLabel = new System.Windows.Forms.Label();
            this.MaintenanceTitleLabel = new System.Windows.Forms.Label();
            this.MaintenanceAccentPanel = new System.Windows.Forms.Panel();
            this.PendingCardPanel = new System.Windows.Forms.Panel();
            this.PendingValueLabel = new System.Windows.Forms.Label();
            this.PendingCaptionLabel = new System.Windows.Forms.Label();
            this.PendingTitleLabel = new System.Windows.Forms.Label();
            this.PendingAccentPanel = new System.Windows.Forms.Panel();
            this.BottomLayout = new System.Windows.Forms.TableLayoutPanel();
            this.AlertsCardPanel = new System.Windows.Forms.Panel();
            this.AlertsListView = new System.Windows.Forms.ListView();
            this.AlertTypeColumnHeader = new System.Windows.Forms.ColumnHeader();
            this.AlertDetailsColumnHeader = new System.Windows.Forms.ColumnHeader();
            this.AlertDateColumnHeader = new System.Windows.Forms.ColumnHeader();
            this.AlertsHeaderLabel = new System.Windows.Forms.Label();
            this.QuickActionsCardPanel = new System.Windows.Forms.Panel();
            this.QuickActionsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.RequestReservationButton = new System.Windows.Forms.Button();
            this.AddEquipmentButton = new System.Windows.Forms.Button();
            this.ApproveBorrowersButton = new System.Windows.Forms.Button();
            this.AddBorrowerButton = new System.Windows.Forms.Button();
            this.CreateMaintenanceRequestButton = new System.Windows.Forms.Button();
            this.ReviewBorrowersButton = new System.Windows.Forms.Button();
            this.GenerateReportButton = new System.Windows.Forms.Button();
            this.TestModeButton = new System.Windows.Forms.Button();
            this.QuickActionsHeaderLabel = new System.Windows.Forms.Label();
            this.RootLayout.SuspendLayout();
            this.KpiLayout.SuspendLayout();
            this.AvailableCardPanel.SuspendLayout();
            this.CheckedOutCardPanel.SuspendLayout();
            this.OverdueCardPanel.SuspendLayout();
            this.MaintenanceCardPanel.SuspendLayout();
            this.PendingCardPanel.SuspendLayout();
            this.BottomLayout.SuspendLayout();
            this.AlertsCardPanel.SuspendLayout();
            this.QuickActionsCardPanel.SuspendLayout();
            this.QuickActionsLayout.SuspendLayout();
            this.SuspendLayout();
            //
            // RootLayout
            //
            this.RootLayout.ColumnCount = 1;
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Controls.Add(this.KpiLayout, 0, 0);
            this.RootLayout.Controls.Add(this.BottomLayout, 0, 1);
            this.RootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RootLayout.Location = new System.Drawing.Point(0, 0);
            this.RootLayout.Name = "RootLayout";
            this.RootLayout.RowCount = 2;
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 128F));
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Size = new System.Drawing.Size(1080, 680);
            this.RootLayout.TabIndex = 0;
            //
            // KpiLayout
            //
            this.KpiLayout.ColumnCount = 5;
            this.KpiLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.KpiLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.KpiLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.KpiLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.KpiLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.KpiLayout.Controls.Add(this.AvailableCardPanel, 0, 0);
            this.KpiLayout.Controls.Add(this.CheckedOutCardPanel, 1, 0);
            this.KpiLayout.Controls.Add(this.OverdueCardPanel, 2, 0);
            this.KpiLayout.Controls.Add(this.MaintenanceCardPanel, 3, 0);
            this.KpiLayout.Controls.Add(this.PendingCardPanel, 4, 0);
            this.KpiLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.KpiLayout.Margin = new System.Windows.Forms.Padding(0);
            this.KpiLayout.Name = "KpiLayout";
            this.KpiLayout.RowCount = 1;
            this.KpiLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.KpiLayout.Size = new System.Drawing.Size(1080, 128);
            this.KpiLayout.TabIndex = 0;
            //
            // AvailableCardPanel
            //
            this.AvailableCardPanel.BackColor = System.Drawing.Color.White;
            this.AvailableCardPanel.Controls.Add(this.AvailableValueLabel);
            this.AvailableCardPanel.Controls.Add(this.AvailableCaptionLabel);
            this.AvailableCardPanel.Controls.Add(this.AvailableTitleLabel);
            this.AvailableCardPanel.Controls.Add(this.AvailableAccentPanel);
            this.AvailableCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AvailableCardPanel.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.AvailableCardPanel.Name = "AvailableCardPanel";
            this.AvailableCardPanel.TabIndex = 0;
            //
            // AvailableValueLabel
            //
            this.AvailableValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AvailableValueLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.AvailableValueLabel.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.AvailableValueLabel.Name = "AvailableValueLabel";
            this.AvailableValueLabel.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.AvailableValueLabel.TabIndex = 0;
            this.AvailableValueLabel.Text = "0";
            this.AvailableValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // AvailableCaptionLabel
            //
            this.AvailableCaptionLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.AvailableCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.AvailableCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.AvailableCaptionLabel.Name = "AvailableCaptionLabel";
            this.AvailableCaptionLabel.Padding = new System.Windows.Forms.Padding(14, 0, 0, 10);
            this.AvailableCaptionLabel.Size = new System.Drawing.Size(200, 32);
            this.AvailableCaptionLabel.TabIndex = 1;
            this.AvailableCaptionLabel.Text = "-";
            //
            // AvailableTitleLabel
            //
            this.AvailableTitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.AvailableTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.AvailableTitleLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.AvailableTitleLabel.Name = "AvailableTitleLabel";
            this.AvailableTitleLabel.Padding = new System.Windows.Forms.Padding(14, 12, 0, 0);
            this.AvailableTitleLabel.Size = new System.Drawing.Size(200, 36);
            this.AvailableTitleLabel.TabIndex = 2;
            this.AvailableTitleLabel.Text = "Available Equipment";
            //
            // AvailableAccentPanel
            //
            this.AvailableAccentPanel.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.AvailableAccentPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.AvailableAccentPanel.Name = "AvailableAccentPanel";
            this.AvailableAccentPanel.Size = new System.Drawing.Size(5, 128);
            this.AvailableAccentPanel.TabIndex = 3;
            //
            // CheckedOutCardPanel
            //
            this.CheckedOutCardPanel.BackColor = System.Drawing.Color.White;
            this.CheckedOutCardPanel.Controls.Add(this.CheckedOutValueLabel);
            this.CheckedOutCardPanel.Controls.Add(this.CheckedOutCaptionLabel);
            this.CheckedOutCardPanel.Controls.Add(this.CheckedOutTitleLabel);
            this.CheckedOutCardPanel.Controls.Add(this.CheckedOutAccentPanel);
            this.CheckedOutCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CheckedOutCardPanel.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.CheckedOutCardPanel.Name = "CheckedOutCardPanel";
            this.CheckedOutCardPanel.TabIndex = 1;
            //
            // CheckedOutValueLabel
            //
            this.CheckedOutValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CheckedOutValueLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.CheckedOutValueLabel.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.CheckedOutValueLabel.Name = "CheckedOutValueLabel";
            this.CheckedOutValueLabel.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.CheckedOutValueLabel.TabIndex = 0;
            this.CheckedOutValueLabel.Text = "0";
            this.CheckedOutValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // CheckedOutCaptionLabel
            //
            this.CheckedOutCaptionLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.CheckedOutCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.CheckedOutCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.CheckedOutCaptionLabel.Name = "CheckedOutCaptionLabel";
            this.CheckedOutCaptionLabel.Padding = new System.Windows.Forms.Padding(14, 0, 0, 10);
            this.CheckedOutCaptionLabel.Size = new System.Drawing.Size(200, 32);
            this.CheckedOutCaptionLabel.TabIndex = 1;
            this.CheckedOutCaptionLabel.Text = "-";
            //
            // CheckedOutTitleLabel
            //
            this.CheckedOutTitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.CheckedOutTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.CheckedOutTitleLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.CheckedOutTitleLabel.Name = "CheckedOutTitleLabel";
            this.CheckedOutTitleLabel.Padding = new System.Windows.Forms.Padding(14, 12, 0, 0);
            this.CheckedOutTitleLabel.Size = new System.Drawing.Size(200, 36);
            this.CheckedOutTitleLabel.TabIndex = 2;
            this.CheckedOutTitleLabel.Text = "Checked Out";
            //
            // CheckedOutAccentPanel
            //
            this.CheckedOutAccentPanel.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.CheckedOutAccentPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.CheckedOutAccentPanel.Name = "CheckedOutAccentPanel";
            this.CheckedOutAccentPanel.Size = new System.Drawing.Size(5, 128);
            this.CheckedOutAccentPanel.TabIndex = 3;
            //
            // OverdueCardPanel
            //
            this.OverdueCardPanel.BackColor = System.Drawing.Color.White;
            this.OverdueCardPanel.Controls.Add(this.OverdueValueLabel);
            this.OverdueCardPanel.Controls.Add(this.OverdueCaptionLabel);
            this.OverdueCardPanel.Controls.Add(this.OverdueTitleLabel);
            this.OverdueCardPanel.Controls.Add(this.OverdueAccentPanel);
            this.OverdueCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OverdueCardPanel.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.OverdueCardPanel.Name = "OverdueCardPanel";
            this.OverdueCardPanel.TabIndex = 2;
            //
            // OverdueValueLabel
            //
            this.OverdueValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OverdueValueLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.OverdueValueLabel.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.OverdueValueLabel.Name = "OverdueValueLabel";
            this.OverdueValueLabel.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.OverdueValueLabel.TabIndex = 0;
            this.OverdueValueLabel.Text = "0";
            this.OverdueValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // OverdueCaptionLabel
            //
            this.OverdueCaptionLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.OverdueCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.OverdueCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.OverdueCaptionLabel.Name = "OverdueCaptionLabel";
            this.OverdueCaptionLabel.Padding = new System.Windows.Forms.Padding(14, 0, 0, 10);
            this.OverdueCaptionLabel.Size = new System.Drawing.Size(200, 32);
            this.OverdueCaptionLabel.TabIndex = 1;
            this.OverdueCaptionLabel.Text = "needs follow-up";
            //
            // OverdueTitleLabel
            //
            this.OverdueTitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.OverdueTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.OverdueTitleLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.OverdueTitleLabel.Name = "OverdueTitleLabel";
            this.OverdueTitleLabel.Padding = new System.Windows.Forms.Padding(14, 12, 0, 0);
            this.OverdueTitleLabel.Size = new System.Drawing.Size(200, 36);
            this.OverdueTitleLabel.TabIndex = 2;
            this.OverdueTitleLabel.Text = "Overdue Items";
            //
            // OverdueAccentPanel
            //
            this.OverdueAccentPanel.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.OverdueAccentPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.OverdueAccentPanel.Name = "OverdueAccentPanel";
            this.OverdueAccentPanel.Size = new System.Drawing.Size(5, 128);
            this.OverdueAccentPanel.TabIndex = 3;
            //
            // MaintenanceCardPanel
            //
            this.MaintenanceCardPanel.BackColor = System.Drawing.Color.White;
            this.MaintenanceCardPanel.Controls.Add(this.MaintenanceValueLabel);
            this.MaintenanceCardPanel.Controls.Add(this.MaintenanceCaptionLabel);
            this.MaintenanceCardPanel.Controls.Add(this.MaintenanceTitleLabel);
            this.MaintenanceCardPanel.Controls.Add(this.MaintenanceAccentPanel);
            this.MaintenanceCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MaintenanceCardPanel.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.MaintenanceCardPanel.Name = "MaintenanceCardPanel";
            this.MaintenanceCardPanel.TabIndex = 3;
            //
            // MaintenanceValueLabel
            //
            this.MaintenanceValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MaintenanceValueLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.MaintenanceValueLabel.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.MaintenanceValueLabel.Name = "MaintenanceValueLabel";
            this.MaintenanceValueLabel.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.MaintenanceValueLabel.TabIndex = 0;
            this.MaintenanceValueLabel.Text = "0";
            this.MaintenanceValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // MaintenanceCaptionLabel
            //
            this.MaintenanceCaptionLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.MaintenanceCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.MaintenanceCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.MaintenanceCaptionLabel.Name = "MaintenanceCaptionLabel";
            this.MaintenanceCaptionLabel.Padding = new System.Windows.Forms.Padding(14, 0, 0, 10);
            this.MaintenanceCaptionLabel.Size = new System.Drawing.Size(200, 32);
            this.MaintenanceCaptionLabel.TabIndex = 1;
            this.MaintenanceCaptionLabel.Text = "-";
            //
            // MaintenanceTitleLabel
            //
            this.MaintenanceTitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.MaintenanceTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.MaintenanceTitleLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.MaintenanceTitleLabel.Name = "MaintenanceTitleLabel";
            this.MaintenanceTitleLabel.Padding = new System.Windows.Forms.Padding(14, 12, 0, 0);
            this.MaintenanceTitleLabel.Size = new System.Drawing.Size(200, 36);
            this.MaintenanceTitleLabel.TabIndex = 2;
            this.MaintenanceTitleLabel.Text = "Under Maintenance";
            //
            // MaintenanceAccentPanel
            //
            this.MaintenanceAccentPanel.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.MaintenanceAccentPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.MaintenanceAccentPanel.Name = "MaintenanceAccentPanel";
            this.MaintenanceAccentPanel.Size = new System.Drawing.Size(5, 128);
            this.MaintenanceAccentPanel.TabIndex = 3;
            //
            // PendingCardPanel
            //
            this.PendingCardPanel.BackColor = System.Drawing.Color.White;
            this.PendingCardPanel.Controls.Add(this.PendingValueLabel);
            this.PendingCardPanel.Controls.Add(this.PendingCaptionLabel);
            this.PendingCardPanel.Controls.Add(this.PendingTitleLabel);
            this.PendingCardPanel.Controls.Add(this.PendingAccentPanel);
            this.PendingCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PendingCardPanel.Margin = new System.Windows.Forms.Padding(0);
            this.PendingCardPanel.Name = "PendingCardPanel";
            this.PendingCardPanel.TabIndex = 4;
            //
            // PendingValueLabel
            //
            this.PendingValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PendingValueLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.PendingValueLabel.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.PendingValueLabel.Name = "PendingValueLabel";
            this.PendingValueLabel.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.PendingValueLabel.TabIndex = 0;
            this.PendingValueLabel.Text = "0";
            this.PendingValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PendingCaptionLabel
            //
            this.PendingCaptionLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PendingCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.PendingCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.PendingCaptionLabel.Name = "PendingCaptionLabel";
            this.PendingCaptionLabel.Padding = new System.Windows.Forms.Padding(14, 0, 0, 10);
            this.PendingCaptionLabel.Size = new System.Drawing.Size(200, 32);
            this.PendingCaptionLabel.TabIndex = 1;
            this.PendingCaptionLabel.Text = "awaiting approval";
            //
            // PendingTitleLabel
            //
            this.PendingTitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.PendingTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.PendingTitleLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.PendingTitleLabel.Name = "PendingTitleLabel";
            this.PendingTitleLabel.Padding = new System.Windows.Forms.Padding(14, 12, 0, 0);
            this.PendingTitleLabel.Size = new System.Drawing.Size(200, 36);
            this.PendingTitleLabel.TabIndex = 2;
            this.PendingTitleLabel.Text = "Pending Requests";
            //
            // PendingAccentPanel
            //
            this.PendingAccentPanel.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.PendingAccentPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.PendingAccentPanel.Name = "PendingAccentPanel";
            this.PendingAccentPanel.Size = new System.Drawing.Size(5, 128);
            this.PendingAccentPanel.TabIndex = 3;
            //
            // BottomLayout
            //
            this.BottomLayout.ColumnCount = 2;
            this.BottomLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66F));
            this.BottomLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.BottomLayout.Controls.Add(this.AlertsCardPanel, 0, 0);
            this.BottomLayout.Controls.Add(this.QuickActionsCardPanel, 1, 0);
            this.BottomLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BottomLayout.Margin = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.BottomLayout.Name = "BottomLayout";
            this.BottomLayout.RowCount = 1;
            this.BottomLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.BottomLayout.TabIndex = 1;
            //
            // AlertsCardPanel
            //
            this.AlertsCardPanel.BackColor = System.Drawing.Color.White;
            this.AlertsCardPanel.Controls.Add(this.AlertsListView);
            this.AlertsCardPanel.Controls.Add(this.AlertsHeaderLabel);
            this.AlertsCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AlertsCardPanel.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.AlertsCardPanel.Name = "AlertsCardPanel";
            this.AlertsCardPanel.Padding = new System.Windows.Forms.Padding(16);
            this.AlertsCardPanel.TabIndex = 0;
            //
            // AlertsListView
            //
            this.AlertsListView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.AlertsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.AlertTypeColumnHeader,
            this.AlertDetailsColumnHeader,
            this.AlertDateColumnHeader});
            this.AlertsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AlertsListView.FullRowSelect = true;
            this.AlertsListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.AlertsListView.HideSelection = false;
            this.AlertsListView.Name = "AlertsListView";
            this.AlertsListView.TabIndex = 1;
            this.AlertsListView.UseCompatibleStateImageBehavior = false;
            this.AlertsListView.View = System.Windows.Forms.View.Details;
            //
            // AlertTypeColumnHeader
            //
            this.AlertTypeColumnHeader.Text = "Type";
            this.AlertTypeColumnHeader.Width = 130;
            //
            // AlertDetailsColumnHeader
            //
            this.AlertDetailsColumnHeader.Text = "Details";
            this.AlertDetailsColumnHeader.Width = 440;
            //
            // AlertDateColumnHeader
            //
            this.AlertDateColumnHeader.Text = "Date";
            this.AlertDateColumnHeader.Width = 110;
            //
            // AlertsHeaderLabel
            //
            this.AlertsHeaderLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.AlertsHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.AlertsHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.AlertsHeaderLabel.Name = "AlertsHeaderLabel";
            this.AlertsHeaderLabel.Size = new System.Drawing.Size(600, 36);
            this.AlertsHeaderLabel.TabIndex = 0;
            this.AlertsHeaderLabel.Text = "Alerts && Notifications";
            //
            // QuickActionsCardPanel
            //
            this.QuickActionsCardPanel.BackColor = System.Drawing.Color.White;
            this.QuickActionsCardPanel.Controls.Add(this.QuickActionsLayout);
            this.QuickActionsCardPanel.Controls.Add(this.QuickActionsHeaderLabel);
            this.QuickActionsCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.QuickActionsCardPanel.Margin = new System.Windows.Forms.Padding(0);
            this.QuickActionsCardPanel.Name = "QuickActionsCardPanel";
            this.QuickActionsCardPanel.Padding = new System.Windows.Forms.Padding(16);
            this.QuickActionsCardPanel.TabIndex = 1;
            //
            // QuickActionsLayout
            //
            this.QuickActionsLayout.ColumnCount = 1;
            this.QuickActionsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.QuickActionsLayout.Controls.Add(this.RequestReservationButton, 0, 0);
            this.QuickActionsLayout.Controls.Add(this.AddEquipmentButton, 0, 1);
            this.QuickActionsLayout.Controls.Add(this.ApproveBorrowersButton, 0, 2);
            this.QuickActionsLayout.Controls.Add(this.GenerateReportButton, 0, 3);
            this.QuickActionsLayout.Controls.Add(this.TestModeButton, 0, 4);
            this.QuickActionsLayout.Controls.Add(this.ReviewBorrowersButton, 0, 5);
            this.QuickActionsLayout.Controls.Add(this.AddBorrowerButton, 0, 6);
            this.QuickActionsLayout.Controls.Add(this.CreateMaintenanceRequestButton, 0, 7);
            this.QuickActionsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.QuickActionsLayout.Name = "QuickActionsLayout";
            this.QuickActionsLayout.RowCount = 9;
            this.QuickActionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.QuickActionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.QuickActionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.QuickActionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.QuickActionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.QuickActionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.QuickActionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.QuickActionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.QuickActionsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.QuickActionsLayout.TabIndex = 1;
            //
            // RequestReservationButton
            //
            this.RequestReservationButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.RequestReservationButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RequestReservationButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.RequestReservationButton.FlatAppearance.BorderSize = 0;
            this.RequestReservationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RequestReservationButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.RequestReservationButton.ForeColor = System.Drawing.Color.White;
            this.RequestReservationButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.RequestReservationButton.Name = "RequestReservationButton";
            this.RequestReservationButton.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.RequestReservationButton.Size = new System.Drawing.Size(300, 42);
            this.RequestReservationButton.TabIndex = 0;
            this.RequestReservationButton.Tag = "RequestReservation";
            this.RequestReservationButton.Text = "Request Reservation";
            this.RequestReservationButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.RequestReservationButton.UseVisualStyleBackColor = false;
            this.RequestReservationButton.Click += new System.EventHandler(this.QuickActionButton_Click);
            //
            // AddEquipmentButton
            //
            this.AddEquipmentButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.AddEquipmentButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddEquipmentButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.AddEquipmentButton.FlatAppearance.BorderSize = 0;
            this.AddEquipmentButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddEquipmentButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.AddEquipmentButton.ForeColor = System.Drawing.Color.White;
            this.AddEquipmentButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.AddEquipmentButton.Name = "AddEquipmentButton";
            this.AddEquipmentButton.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.AddEquipmentButton.Size = new System.Drawing.Size(300, 42);
            this.AddEquipmentButton.TabIndex = 1;
            this.AddEquipmentButton.Tag = "AddEquipment";
            this.AddEquipmentButton.Text = "+  Add Equipment";
            this.AddEquipmentButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.AddEquipmentButton.UseVisualStyleBackColor = false;
            this.AddEquipmentButton.Click += new System.EventHandler(this.QuickActionButton_Click);
            //
            // ApproveBorrowersButton
            //
            this.ApproveBorrowersButton.BackColor = System.Drawing.Color.White;
            this.ApproveBorrowersButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ApproveBorrowersButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.ApproveBorrowersButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.ApproveBorrowersButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ApproveBorrowersButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ApproveBorrowersButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.ApproveBorrowersButton.Name = "ApproveBorrowersButton";
            this.ApproveBorrowersButton.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.ApproveBorrowersButton.Size = new System.Drawing.Size(300, 42);
            this.ApproveBorrowersButton.TabIndex = 2;
            this.ApproveBorrowersButton.Tag = "ApproveBorrowers";
            this.ApproveBorrowersButton.Text = "Approve Borrowers";
            this.ApproveBorrowersButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ApproveBorrowersButton.UseVisualStyleBackColor = false;
            this.ApproveBorrowersButton.Click += new System.EventHandler(this.QuickActionButton_Click);
            //
            // GenerateReportButton
            //
            this.GenerateReportButton.BackColor = System.Drawing.Color.White;
            this.GenerateReportButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.GenerateReportButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.GenerateReportButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.GenerateReportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GenerateReportButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.GenerateReportButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.GenerateReportButton.Name = "GenerateReportButton";
            this.GenerateReportButton.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.GenerateReportButton.Size = new System.Drawing.Size(300, 42);
            this.GenerateReportButton.TabIndex = 3;
            this.GenerateReportButton.Tag = "GenerateReport";
            this.GenerateReportButton.Text = "Generate Report";
            this.GenerateReportButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.GenerateReportButton.UseVisualStyleBackColor = false;
            this.GenerateReportButton.Click += new System.EventHandler(this.QuickActionButton_Click);
            //
            // TestModeButton
            //
            this.TestModeButton.BackColor = System.Drawing.Color.White;
            this.TestModeButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TestModeButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.TestModeButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.TestModeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TestModeButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.TestModeButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.TestModeButton.Name = "TestModeButton";
            this.TestModeButton.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.TestModeButton.Size = new System.Drawing.Size(300, 42);
            this.TestModeButton.TabIndex = 4;
            this.TestModeButton.Tag = "TestMode";
            this.TestModeButton.Text = "Test Mode";
            this.TestModeButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TestModeButton.UseVisualStyleBackColor = false;
            this.TestModeButton.Click += new System.EventHandler(this.QuickActionButton_Click);
            //
            // ReviewBorrowersButton
            //
            this.ReviewBorrowersButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.ReviewBorrowersButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ReviewBorrowersButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.ReviewBorrowersButton.FlatAppearance.BorderSize = 0;
            this.ReviewBorrowersButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReviewBorrowersButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.ReviewBorrowersButton.ForeColor = System.Drawing.Color.White;
            this.ReviewBorrowersButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.ReviewBorrowersButton.Name = "ReviewBorrowersButton";
            this.ReviewBorrowersButton.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.ReviewBorrowersButton.Size = new System.Drawing.Size(300, 42);
            this.ReviewBorrowersButton.TabIndex = 5;
            this.ReviewBorrowersButton.Tag = "ReviewBorrowers";
            this.ReviewBorrowersButton.Text = "Review Borrower Standing";
            this.ReviewBorrowersButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ReviewBorrowersButton.UseVisualStyleBackColor = false;
            this.ReviewBorrowersButton.Click += new System.EventHandler(this.QuickActionButton_Click);
            //
            // AddBorrowerButton
            //
            this.AddBorrowerButton.BackColor = System.Drawing.Color.White;
            this.AddBorrowerButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddBorrowerButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.AddBorrowerButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.AddBorrowerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddBorrowerButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.AddBorrowerButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.AddBorrowerButton.Name = "AddBorrowerButton";
            this.AddBorrowerButton.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.AddBorrowerButton.Size = new System.Drawing.Size(300, 42);
            this.AddBorrowerButton.TabIndex = 6;
            this.AddBorrowerButton.Tag = "AddBorrower";
            this.AddBorrowerButton.Text = "Add Borrower";
            this.AddBorrowerButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.AddBorrowerButton.UseVisualStyleBackColor = false;
            this.AddBorrowerButton.Click += new System.EventHandler(this.QuickActionButton_Click);
            //
            // CreateMaintenanceRequestButton
            //
            this.CreateMaintenanceRequestButton.BackColor = System.Drawing.Color.White;
            this.CreateMaintenanceRequestButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CreateMaintenanceRequestButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.CreateMaintenanceRequestButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.CreateMaintenanceRequestButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CreateMaintenanceRequestButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.CreateMaintenanceRequestButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.CreateMaintenanceRequestButton.Name = "CreateMaintenanceRequestButton";
            this.CreateMaintenanceRequestButton.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.CreateMaintenanceRequestButton.Size = new System.Drawing.Size(300, 42);
            this.CreateMaintenanceRequestButton.TabIndex = 7;
            this.CreateMaintenanceRequestButton.Tag = "CreateMaintenanceRequest";
            this.CreateMaintenanceRequestButton.Text = "Create Maintenance Request";
            this.CreateMaintenanceRequestButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.CreateMaintenanceRequestButton.UseVisualStyleBackColor = false;
            this.CreateMaintenanceRequestButton.Click += new System.EventHandler(this.QuickActionButton_Click);
            //
            // QuickActionsHeaderLabel
            //
            this.QuickActionsHeaderLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.QuickActionsHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.QuickActionsHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.QuickActionsHeaderLabel.Name = "QuickActionsHeaderLabel";
            this.QuickActionsHeaderLabel.Size = new System.Drawing.Size(300, 36);
            this.QuickActionsHeaderLabel.TabIndex = 0;
            this.QuickActionsHeaderLabel.Text = "Quick Actions";
            //
            // DashboardView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.RootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "DashboardView";
            this.Size = new System.Drawing.Size(1080, 680);
            this.RootLayout.ResumeLayout(false);
            this.KpiLayout.ResumeLayout(false);
            this.AvailableCardPanel.ResumeLayout(false);
            this.CheckedOutCardPanel.ResumeLayout(false);
            this.OverdueCardPanel.ResumeLayout(false);
            this.MaintenanceCardPanel.ResumeLayout(false);
            this.PendingCardPanel.ResumeLayout(false);
            this.BottomLayout.ResumeLayout(false);
            this.AlertsCardPanel.ResumeLayout(false);
            this.QuickActionsCardPanel.ResumeLayout(false);
            this.QuickActionsLayout.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel RootLayout;
        private System.Windows.Forms.TableLayoutPanel KpiLayout;
        private System.Windows.Forms.Panel AvailableCardPanel;
        private System.Windows.Forms.Label AvailableValueLabel;
        private System.Windows.Forms.Label AvailableCaptionLabel;
        private System.Windows.Forms.Label AvailableTitleLabel;
        private System.Windows.Forms.Panel AvailableAccentPanel;
        private System.Windows.Forms.Panel CheckedOutCardPanel;
        private System.Windows.Forms.Label CheckedOutValueLabel;
        private System.Windows.Forms.Label CheckedOutCaptionLabel;
        private System.Windows.Forms.Label CheckedOutTitleLabel;
        private System.Windows.Forms.Panel CheckedOutAccentPanel;
        private System.Windows.Forms.Panel OverdueCardPanel;
        private System.Windows.Forms.Label OverdueValueLabel;
        private System.Windows.Forms.Label OverdueCaptionLabel;
        private System.Windows.Forms.Label OverdueTitleLabel;
        private System.Windows.Forms.Panel OverdueAccentPanel;
        private System.Windows.Forms.Panel MaintenanceCardPanel;
        private System.Windows.Forms.Label MaintenanceValueLabel;
        private System.Windows.Forms.Label MaintenanceCaptionLabel;
        private System.Windows.Forms.Label MaintenanceTitleLabel;
        private System.Windows.Forms.Panel MaintenanceAccentPanel;
        private System.Windows.Forms.Panel PendingCardPanel;
        private System.Windows.Forms.Label PendingValueLabel;
        private System.Windows.Forms.Label PendingCaptionLabel;
        private System.Windows.Forms.Label PendingTitleLabel;
        private System.Windows.Forms.Panel PendingAccentPanel;
        private System.Windows.Forms.TableLayoutPanel BottomLayout;
        private System.Windows.Forms.Panel AlertsCardPanel;
        private System.Windows.Forms.ListView AlertsListView;
        private System.Windows.Forms.ColumnHeader AlertTypeColumnHeader;
        private System.Windows.Forms.ColumnHeader AlertDetailsColumnHeader;
        private System.Windows.Forms.ColumnHeader AlertDateColumnHeader;
        private System.Windows.Forms.Label AlertsHeaderLabel;
        private System.Windows.Forms.Panel QuickActionsCardPanel;
        private System.Windows.Forms.TableLayoutPanel QuickActionsLayout;
        private System.Windows.Forms.Button RequestReservationButton;
        private System.Windows.Forms.Button AddEquipmentButton;
        private System.Windows.Forms.Button ApproveBorrowersButton;
        private System.Windows.Forms.Button AddBorrowerButton;
        private System.Windows.Forms.Button CreateMaintenanceRequestButton;
        private System.Windows.Forms.Button ReviewBorrowersButton;
        private System.Windows.Forms.Button GenerateReportButton;
        private System.Windows.Forms.Button TestModeButton;
        private System.Windows.Forms.Label QuickActionsHeaderLabel;
    }
}
