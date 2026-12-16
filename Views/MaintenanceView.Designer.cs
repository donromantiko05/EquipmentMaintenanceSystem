namespace EquipCheckoutMaintenance_System
{
    partial class MaintenanceView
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
            this.LeftLayout = new System.Windows.Forms.TableLayoutPanel();
            this.ToolbarFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.StatusFilterLabel = new System.Windows.Forms.Label();
            this.StatusFilterComboBox = new System.Windows.Forms.ComboBox();
            this.NewWorkOrderButton = new System.Windows.Forms.Button();
            this.ReportedBadgeLabel = new System.Windows.Forms.Label();
            this.ScheduledBadgeLabel = new System.Windows.Forms.Label();
            this.InProgressBadgeLabel = new System.Windows.Forms.Label();
            this.CompletedBadgeLabel = new System.Windows.Forms.Label();
            this.CancelledBadgeLabel = new System.Windows.Forms.Label();
            this.WorkOrdersCardPanel = new System.Windows.Forms.Panel();
            this.WorkOrdersGrid = new System.Windows.Forms.DataGridView();
            this.WoNumberColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WoAssetColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WoEquipmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WoIssueColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WoTechnicianColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WoScheduledColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WoStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WorkOrdersHeaderLabel = new System.Windows.Forms.Label();
            this.HistoryCardPanel = new System.Windows.Forms.Panel();
            this.ServiceHistoryGrid = new System.Windows.Forms.DataGridView();
            this.HistDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HistWorkOrderColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HistWorkPerformedColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HistTechnicianColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HistCostColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HistoryHeaderLabel = new System.Windows.Forms.Label();
            this.WorkOrderCardPanel = new System.Windows.Forms.Panel();
            this.WorkOrderFieldsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.WorkOrderHeaderLabel = new System.Windows.Forms.Label();
            this.AssetLabel = new System.Windows.Forms.Label();
            this.AssetComboBox = new System.Windows.Forms.ComboBox();
            this.IssueDescriptionLabel = new System.Windows.Forms.Label();
            this.UnitsLabel = new System.Windows.Forms.Label();
            this.UnitsNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.IssueDescriptionTextBox = new System.Windows.Forms.TextBox();
            this.TechnicianLabel = new System.Windows.Forms.Label();
            this.TechnicianComboBox = new System.Windows.Forms.ComboBox();
            this.ScheduledDateLabel = new System.Windows.Forms.Label();
            this.ScheduledDatePicker = new System.Windows.Forms.DateTimePicker();
            this.StartDateLabel = new System.Windows.Forms.Label();
            this.StartDatePicker = new System.Windows.Forms.DateTimePicker();
            this.CompletionDateLabel = new System.Windows.Forms.Label();
            this.CompletionDatePicker = new System.Windows.Forms.DateTimePicker();
            this.CostLabel = new System.Windows.Forms.Label();
            this.CostNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.WorkOrderStatusLabel = new System.Windows.Forms.Label();
            this.WorkOrderStatusComboBox = new System.Windows.Forms.ComboBox();
            this.WorkPerformedLabel = new System.Windows.Forms.Label();
            this.WorkPerformedTextBox = new System.Windows.Forms.TextBox();
            this.FormButtonsFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SaveWorkOrderButton = new System.Windows.Forms.Button();
            this.ClearFormButton = new System.Windows.Forms.Button();
            this.RootLayout.SuspendLayout();
            this.LeftLayout.SuspendLayout();
            this.ToolbarFlowPanel.SuspendLayout();
            this.WorkOrdersCardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WorkOrdersGrid)).BeginInit();
            this.HistoryCardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ServiceHistoryGrid)).BeginInit();
            this.WorkOrderCardPanel.SuspendLayout();
            this.WorkOrderFieldsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CostNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UnitsNumericUpDown)).BeginInit();
            this.FormButtonsFlowPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // RootLayout
            //
            this.RootLayout.ColumnCount = 2;
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61F));
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 39F));
            this.RootLayout.Controls.Add(this.LeftLayout, 0, 0);
            this.RootLayout.Controls.Add(this.WorkOrderCardPanel, 1, 0);
            this.RootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RootLayout.Name = "RootLayout";
            this.RootLayout.RowCount = 1;
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Size = new System.Drawing.Size(1080, 700);
            this.RootLayout.TabIndex = 0;
            //
            // LeftLayout
            //
            this.LeftLayout.ColumnCount = 1;
            this.LeftLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.LeftLayout.Controls.Add(this.ToolbarFlowPanel, 0, 0);
            this.LeftLayout.Controls.Add(this.WorkOrdersCardPanel, 0, 1);
            this.LeftLayout.Controls.Add(this.HistoryCardPanel, 0, 2);
            this.LeftLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LeftLayout.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.LeftLayout.Name = "LeftLayout";
            this.LeftLayout.RowCount = 3;
            this.LeftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.LeftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.LeftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.LeftLayout.TabIndex = 0;
            //
            // ToolbarFlowPanel
            //
            this.ToolbarFlowPanel.AutoSize = true;
            this.ToolbarFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ToolbarFlowPanel.BackColor = System.Drawing.Color.White;
            this.ToolbarFlowPanel.Controls.Add(this.StatusFilterLabel);
            this.ToolbarFlowPanel.Controls.Add(this.StatusFilterComboBox);
            this.ToolbarFlowPanel.Controls.Add(this.NewWorkOrderButton);
            this.ToolbarFlowPanel.Controls.Add(this.ReportedBadgeLabel);
            this.ToolbarFlowPanel.Controls.Add(this.ScheduledBadgeLabel);
            this.ToolbarFlowPanel.Controls.Add(this.InProgressBadgeLabel);
            this.ToolbarFlowPanel.Controls.Add(this.CompletedBadgeLabel);
            this.ToolbarFlowPanel.Controls.Add(this.CancelledBadgeLabel);
            this.ToolbarFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ToolbarFlowPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.ToolbarFlowPanel.Name = "ToolbarFlowPanel";
            this.ToolbarFlowPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.ToolbarFlowPanel.TabIndex = 0;
            //
            // StatusFilterLabel
            //
            this.StatusFilterLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StatusFilterLabel.AutoSize = true;
            this.StatusFilterLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.StatusFilterLabel.Name = "StatusFilterLabel";
            this.StatusFilterLabel.TabIndex = 0;
            this.StatusFilterLabel.Text = "Status";
            //
            // StatusFilterComboBox
            //
            this.StatusFilterComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StatusFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.StatusFilterComboBox.FormattingEnabled = true;
            this.StatusFilterComboBox.Items.AddRange(new object[] {
            "All",
            "Reported",
            "Scheduled",
            "In Progress",
            "Completed",
            "Cancelled"});
            this.StatusFilterComboBox.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.StatusFilterComboBox.Name = "StatusFilterComboBox";
            this.StatusFilterComboBox.SelectedIndexChanged += new System.EventHandler(this.StatusFilterComboBox_SelectedIndexChanged);
            this.StatusFilterComboBox.Size = new System.Drawing.Size(140, 25);
            this.StatusFilterComboBox.TabIndex = 1;
            //
            // NewWorkOrderButton
            //
            this.NewWorkOrderButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.NewWorkOrderButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.NewWorkOrderButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NewWorkOrderButton.FlatAppearance.BorderSize = 0;
            this.NewWorkOrderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NewWorkOrderButton.ForeColor = System.Drawing.Color.White;
            this.NewWorkOrderButton.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            this.NewWorkOrderButton.Name = "NewWorkOrderButton";
            this.NewWorkOrderButton.Size = new System.Drawing.Size(150, 32);
            this.NewWorkOrderButton.TabIndex = 2;
            this.NewWorkOrderButton.Text = "+ New Work Order";
            this.NewWorkOrderButton.UseVisualStyleBackColor = false;
            this.NewWorkOrderButton.Click += new System.EventHandler(this.NewWorkOrderButton_Click);
            //
            // ReportedBadgeLabel
            //
            this.ReportedBadgeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ReportedBadgeLabel.AutoSize = true;
            this.ReportedBadgeLabel.BackColor = System.Drawing.Color.FromArgb(254, 243, 199);
            this.ReportedBadgeLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.ReportedBadgeLabel.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.ReportedBadgeLabel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.ReportedBadgeLabel.Name = "ReportedBadgeLabel";
            this.ReportedBadgeLabel.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.ReportedBadgeLabel.TabIndex = 3;
            this.ReportedBadgeLabel.Text = "Reported 0";
            //
            // ScheduledBadgeLabel
            //
            this.ScheduledBadgeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ScheduledBadgeLabel.AutoSize = true;
            this.ScheduledBadgeLabel.BackColor = System.Drawing.Color.FromArgb(207, 250, 254);
            this.ScheduledBadgeLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.ScheduledBadgeLabel.ForeColor = System.Drawing.Color.FromArgb(14, 116, 144);
            this.ScheduledBadgeLabel.Name = "ScheduledBadgeLabel";
            this.ScheduledBadgeLabel.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.ScheduledBadgeLabel.TabIndex = 4;
            this.ScheduledBadgeLabel.Text = "Scheduled 0";
            //
            // InProgressBadgeLabel
            //
            this.InProgressBadgeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.InProgressBadgeLabel.AutoSize = true;
            this.InProgressBadgeLabel.BackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.InProgressBadgeLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.InProgressBadgeLabel.ForeColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.InProgressBadgeLabel.Name = "InProgressBadgeLabel";
            this.InProgressBadgeLabel.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.InProgressBadgeLabel.TabIndex = 5;
            this.InProgressBadgeLabel.Text = "In Progress 0";
            //
            // CompletedBadgeLabel
            //
            this.CompletedBadgeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CompletedBadgeLabel.AutoSize = true;
            this.CompletedBadgeLabel.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.CompletedBadgeLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.CompletedBadgeLabel.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.CompletedBadgeLabel.Name = "CompletedBadgeLabel";
            this.CompletedBadgeLabel.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.CompletedBadgeLabel.TabIndex = 6;
            this.CompletedBadgeLabel.Text = "Completed 0";
            //
            // CancelledBadgeLabel
            //
            this.CancelledBadgeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CancelledBadgeLabel.AutoSize = true;
            this.CancelledBadgeLabel.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.CancelledBadgeLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.CancelledBadgeLabel.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.CancelledBadgeLabel.Name = "CancelledBadgeLabel";
            this.CancelledBadgeLabel.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.CancelledBadgeLabel.TabIndex = 7;
            this.CancelledBadgeLabel.Text = "Cancelled 0";
            //
            // WorkOrdersCardPanel
            //
            this.WorkOrdersCardPanel.BackColor = System.Drawing.Color.White;
            this.WorkOrdersCardPanel.Controls.Add(this.WorkOrdersGrid);
            this.WorkOrdersCardPanel.Controls.Add(this.WorkOrdersHeaderLabel);
            this.WorkOrdersCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WorkOrdersCardPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.WorkOrdersCardPanel.Name = "WorkOrdersCardPanel";
            this.WorkOrdersCardPanel.Padding = new System.Windows.Forms.Padding(16);
            this.WorkOrdersCardPanel.TabIndex = 1;
            //
            // WorkOrdersGrid
            //
            this.WorkOrdersGrid.AllowUserToAddRows = false;
            this.WorkOrdersGrid.AllowUserToDeleteRows = false;
            this.WorkOrdersGrid.AllowUserToResizeRows = false;
            this.WorkOrdersGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.WorkOrdersGrid.BackgroundColor = System.Drawing.Color.White;
            this.WorkOrdersGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.WorkOrdersGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.WorkOrdersGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.WoNumberColumn,
            this.WoAssetColumn,
            this.WoEquipmentColumn,
            this.WoIssueColumn,
            this.WoTechnicianColumn,
            this.WoScheduledColumn,
            this.WoStatusColumn});
            this.WorkOrdersGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WorkOrdersGrid.MultiSelect = false;
            this.WorkOrdersGrid.Name = "WorkOrdersGrid";
            this.WorkOrdersGrid.SelectionChanged += new System.EventHandler(this.WorkOrdersGrid_SelectionChanged);
            this.WorkOrdersGrid.ReadOnly = true;
            this.WorkOrdersGrid.RowHeadersVisible = false;
            this.WorkOrdersGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.WorkOrdersGrid.TabIndex = 1;
            //
            // WoNumberColumn
            //
            this.WoNumberColumn.FillWeight = 98F;
            this.WoNumberColumn.HeaderText = "WO #";
            this.WoNumberColumn.Name = "WoNumberColumn";
            this.WoNumberColumn.ReadOnly = true;
            //
            // WoAssetColumn
            //
            this.WoAssetColumn.FillWeight = 76F;
            this.WoAssetColumn.HeaderText = "Asset";
            this.WoAssetColumn.Name = "WoAssetColumn";
            this.WoAssetColumn.ReadOnly = true;
            //
            // WoEquipmentColumn
            //
            this.WoEquipmentColumn.FillWeight = 100F;
            this.WoEquipmentColumn.HeaderText = "Equipment";
            this.WoEquipmentColumn.Name = "WoEquipmentColumn";
            this.WoEquipmentColumn.ReadOnly = true;
            //
            // WoIssueColumn
            //
            this.WoIssueColumn.FillWeight = 96F;
            this.WoIssueColumn.HeaderText = "Issue";
            this.WoIssueColumn.Name = "WoIssueColumn";
            this.WoIssueColumn.ReadOnly = true;
            //
            // WoTechnicianColumn
            //
            this.WoTechnicianColumn.FillWeight = 88F;
            this.WoTechnicianColumn.HeaderText = "Technician / Vendor";
            this.WoTechnicianColumn.Name = "WoTechnicianColumn";
            this.WoTechnicianColumn.ReadOnly = true;
            //
            // WoScheduledColumn
            //
            this.WoScheduledColumn.FillWeight = 80F;
            this.WoScheduledColumn.HeaderText = "Scheduled";
            this.WoScheduledColumn.Name = "WoScheduledColumn";
            this.WoScheduledColumn.ReadOnly = true;
            //
            // WoStatusColumn
            //
            this.WoStatusColumn.FillWeight = 98F;
            this.WoStatusColumn.HeaderText = "Status";
            this.WoStatusColumn.Name = "WoStatusColumn";
            this.WoStatusColumn.ReadOnly = true;
            //
            // WorkOrdersHeaderLabel
            //
            this.WorkOrdersHeaderLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.WorkOrdersHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.WorkOrdersHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.WorkOrdersHeaderLabel.Name = "WorkOrdersHeaderLabel";
            this.WorkOrdersHeaderLabel.Size = new System.Drawing.Size(600, 34);
            this.WorkOrdersHeaderLabel.TabIndex = 0;
            this.WorkOrdersHeaderLabel.Text = "Work Orders";
            //
            // HistoryCardPanel
            //
            this.HistoryCardPanel.BackColor = System.Drawing.Color.White;
            this.HistoryCardPanel.Controls.Add(this.ServiceHistoryGrid);
            this.HistoryCardPanel.Controls.Add(this.HistoryHeaderLabel);
            this.HistoryCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HistoryCardPanel.Margin = new System.Windows.Forms.Padding(0);
            this.HistoryCardPanel.Name = "HistoryCardPanel";
            this.HistoryCardPanel.Padding = new System.Windows.Forms.Padding(16);
            this.HistoryCardPanel.TabIndex = 2;
            //
            // ServiceHistoryGrid
            //
            this.ServiceHistoryGrid.AllowUserToAddRows = false;
            this.ServiceHistoryGrid.AllowUserToDeleteRows = false;
            this.ServiceHistoryGrid.AllowUserToResizeRows = false;
            this.ServiceHistoryGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ServiceHistoryGrid.BackgroundColor = System.Drawing.Color.White;
            this.ServiceHistoryGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ServiceHistoryGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ServiceHistoryGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.HistDateColumn,
            this.HistWorkOrderColumn,
            this.HistWorkPerformedColumn,
            this.HistTechnicianColumn,
            this.HistCostColumn});
            this.ServiceHistoryGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ServiceHistoryGrid.MultiSelect = false;
            this.ServiceHistoryGrid.Name = "ServiceHistoryGrid";
            this.ServiceHistoryGrid.ReadOnly = true;
            this.ServiceHistoryGrid.RowHeadersVisible = false;
            this.ServiceHistoryGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ServiceHistoryGrid.TabIndex = 1;
            //
            // HistDateColumn
            //
            this.HistDateColumn.FillWeight = 80F;
            this.HistDateColumn.HeaderText = "Date";
            this.HistDateColumn.Name = "HistDateColumn";
            this.HistDateColumn.ReadOnly = true;
            //
            // HistWorkOrderColumn
            //
            this.HistWorkOrderColumn.FillWeight = 90F;
            this.HistWorkOrderColumn.HeaderText = "WO #";
            this.HistWorkOrderColumn.Name = "HistWorkOrderColumn";
            this.HistWorkOrderColumn.ReadOnly = true;
            //
            // HistWorkPerformedColumn
            //
            this.HistWorkPerformedColumn.FillWeight = 190F;
            this.HistWorkPerformedColumn.HeaderText = "Work Performed";
            this.HistWorkPerformedColumn.Name = "HistWorkPerformedColumn";
            this.HistWorkPerformedColumn.ReadOnly = true;
            //
            // HistTechnicianColumn
            //
            this.HistTechnicianColumn.FillWeight = 115F;
            this.HistTechnicianColumn.HeaderText = "Technician / Vendor";
            this.HistTechnicianColumn.Name = "HistTechnicianColumn";
            this.HistTechnicianColumn.ReadOnly = true;
            //
            // HistCostColumn
            //
            this.HistCostColumn.FillWeight = 70F;
            this.HistCostColumn.HeaderText = "Cost";
            this.HistCostColumn.Name = "HistCostColumn";
            this.HistCostColumn.ReadOnly = true;
            //
            // HistoryHeaderLabel
            //
            this.HistoryHeaderLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HistoryHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.HistoryHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.HistoryHeaderLabel.Name = "HistoryHeaderLabel";
            this.HistoryHeaderLabel.Size = new System.Drawing.Size(600, 34);
            this.HistoryHeaderLabel.TabIndex = 0;
            this.HistoryHeaderLabel.Text = "Asset Service History";
            //
            // WorkOrderCardPanel
            //
            this.WorkOrderCardPanel.BackColor = System.Drawing.Color.White;
            this.WorkOrderCardPanel.Controls.Add(this.WorkOrderFieldsLayout);
            this.WorkOrderCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WorkOrderCardPanel.Margin = new System.Windows.Forms.Padding(0);
            this.WorkOrderCardPanel.Name = "WorkOrderCardPanel";
            this.WorkOrderCardPanel.Padding = new System.Windows.Forms.Padding(16);
            this.WorkOrderCardPanel.TabIndex = 1;
            //
            // WorkOrderFieldsLayout
            //
            this.WorkOrderFieldsLayout.ColumnCount = 2;
            this.WorkOrderFieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 135F));
            this.WorkOrderFieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.WorkOrderFieldsLayout.Controls.Add(this.WorkOrderHeaderLabel, 0, 0);
            this.WorkOrderFieldsLayout.Controls.Add(this.AssetLabel, 0, 1);
            this.WorkOrderFieldsLayout.Controls.Add(this.AssetComboBox, 1, 1);
            this.WorkOrderFieldsLayout.Controls.Add(this.UnitsLabel, 0, 2);
            this.WorkOrderFieldsLayout.Controls.Add(this.UnitsNumericUpDown, 1, 2);
            this.WorkOrderFieldsLayout.Controls.Add(this.IssueDescriptionLabel, 0, 3);
            this.WorkOrderFieldsLayout.Controls.Add(this.IssueDescriptionTextBox, 1, 3);
            this.WorkOrderFieldsLayout.Controls.Add(this.TechnicianLabel, 0, 4);
            this.WorkOrderFieldsLayout.Controls.Add(this.TechnicianComboBox, 1, 4);
            this.WorkOrderFieldsLayout.Controls.Add(this.ScheduledDateLabel, 0, 5);
            this.WorkOrderFieldsLayout.Controls.Add(this.ScheduledDatePicker, 1, 5);
            this.WorkOrderFieldsLayout.Controls.Add(this.StartDateLabel, 0, 6);
            this.WorkOrderFieldsLayout.Controls.Add(this.StartDatePicker, 1, 6);
            this.WorkOrderFieldsLayout.Controls.Add(this.CompletionDateLabel, 0, 7);
            this.WorkOrderFieldsLayout.Controls.Add(this.CompletionDatePicker, 1, 7);
            this.WorkOrderFieldsLayout.Controls.Add(this.CostLabel, 0, 8);
            this.WorkOrderFieldsLayout.Controls.Add(this.CostNumericUpDown, 1, 8);
            this.WorkOrderFieldsLayout.Controls.Add(this.WorkOrderStatusLabel, 0, 9);
            this.WorkOrderFieldsLayout.Controls.Add(this.WorkOrderStatusComboBox, 1, 9);
            this.WorkOrderFieldsLayout.Controls.Add(this.WorkPerformedLabel, 0, 10);
            this.WorkOrderFieldsLayout.Controls.Add(this.WorkPerformedTextBox, 1, 10);
            this.WorkOrderFieldsLayout.Controls.Add(this.FormButtonsFlowPanel, 0, 11);
            this.WorkOrderFieldsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WorkOrderFieldsLayout.Name = "WorkOrderFieldsLayout";
            this.WorkOrderFieldsLayout.RowCount = 12;
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.WorkOrderFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.WorkOrderFieldsLayout.SetColumnSpan(this.WorkOrderHeaderLabel, 2);
            this.WorkOrderFieldsLayout.SetColumnSpan(this.FormButtonsFlowPanel, 2);
            this.WorkOrderFieldsLayout.TabIndex = 0;
            //
            // WorkOrderHeaderLabel
            //
            this.WorkOrderHeaderLabel.AutoSize = true;
            this.WorkOrderHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.WorkOrderHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.WorkOrderHeaderLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 10);
            this.WorkOrderHeaderLabel.Name = "WorkOrderHeaderLabel";
            this.WorkOrderHeaderLabel.TabIndex = 0;
            this.WorkOrderHeaderLabel.Text = "New Work Order";
            //
            // AssetLabel
            //
            this.AssetLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.AssetLabel.AutoSize = true;
            this.AssetLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.AssetLabel.Name = "AssetLabel";
            this.AssetLabel.TabIndex = 1;
            this.AssetLabel.Text = "Asset";
            //
            // AssetComboBox
            //
            this.AssetComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.AssetComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AssetComboBox.FormattingEnabled = true;
            this.AssetComboBox.Name = "AssetComboBox";
            this.AssetComboBox.SelectedIndexChanged += new System.EventHandler(this.AssetComboBox_SelectedIndexChanged);
            this.AssetComboBox.TabIndex = 2;
            // 
            // UnitsLabel
            // 
            this.UnitsLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.UnitsLabel.AutoSize = true;
            this.UnitsLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.UnitsLabel.Name = "UnitsLabel";
            this.UnitsLabel.TabIndex = 3;
            this.UnitsLabel.Text = "Units";
            // 
            // UnitsNumericUpDown
            // 
            this.UnitsNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.UnitsNumericUpDown.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.UnitsNumericUpDown.Name = "UnitsNumericUpDown";
            this.UnitsNumericUpDown.Size = new System.Drawing.Size(100, 25);
            this.UnitsNumericUpDown.TabIndex = 4;
            this.UnitsNumericUpDown.Value = new decimal(new int[] {1, 0, 0, 0});
            //
            // IssueDescriptionLabel
            //
            this.IssueDescriptionLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.IssueDescriptionLabel.AutoSize = true;
            this.IssueDescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.IssueDescriptionLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.IssueDescriptionLabel.Name = "IssueDescriptionLabel";
            this.IssueDescriptionLabel.TabIndex = 5;
            this.IssueDescriptionLabel.Text = "Issue Description";
            //
            // IssueDescriptionTextBox
            //
            this.IssueDescriptionTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.IssueDescriptionTextBox.Multiline = true;
            this.IssueDescriptionTextBox.Name = "IssueDescriptionTextBox";
            this.IssueDescriptionTextBox.MaxLength = 500;
            this.IssueDescriptionTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.IssueDescriptionTextBox.TabIndex = 6;
            //
            // TechnicianLabel
            //
            this.TechnicianLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.TechnicianLabel.AutoSize = true;
            this.TechnicianLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.TechnicianLabel.Name = "TechnicianLabel";
            this.TechnicianLabel.TabIndex = 7;
            this.TechnicianLabel.Text = "Technician / Vendor";
            //
            // TechnicianComboBox
            //
            this.TechnicianComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.TechnicianComboBox.FormattingEnabled = true;
            this.TechnicianComboBox.Name = "TechnicianComboBox";
            this.TechnicianComboBox.MaxLength = 100;
            this.TechnicianComboBox.TabIndex = 8;
            //
            // ScheduledDateLabel
            //
            this.ScheduledDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ScheduledDateLabel.AutoSize = true;
            this.ScheduledDateLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.ScheduledDateLabel.Name = "ScheduledDateLabel";
            this.ScheduledDateLabel.TabIndex = 9;
            this.ScheduledDateLabel.Text = "Scheduled Date";
            //
            // ScheduledDatePicker
            //
            this.ScheduledDatePicker.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ScheduledDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.ScheduledDatePicker.Name = "ScheduledDatePicker";
            this.ScheduledDatePicker.Size = new System.Drawing.Size(160, 25);
            this.ScheduledDatePicker.TabIndex = 10;
            //
            // StartDateLabel
            //
            this.StartDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StartDateLabel.AutoSize = true;
            this.StartDateLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.StartDateLabel.Name = "StartDateLabel";
            this.StartDateLabel.TabIndex = 11;
            this.StartDateLabel.Text = "Start Date";
            //
            // StartDatePicker
            //
            this.StartDatePicker.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StartDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.StartDatePicker.Name = "StartDatePicker";
            this.StartDatePicker.Size = new System.Drawing.Size(160, 25);
            this.StartDatePicker.TabIndex = 12;
            //
            // CompletionDateLabel
            //
            this.CompletionDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CompletionDateLabel.AutoSize = true;
            this.CompletionDateLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.CompletionDateLabel.Name = "CompletionDateLabel";
            this.CompletionDateLabel.TabIndex = 13;
            this.CompletionDateLabel.Text = "Completion Date";
            //
            // CompletionDatePicker
            //
            this.CompletionDatePicker.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CompletionDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.CompletionDatePicker.Name = "CompletionDatePicker";
            this.CompletionDatePicker.Enabled = false;
            this.CompletionDatePicker.Size = new System.Drawing.Size(160, 25);
            this.CompletionDatePicker.TabIndex = 14;
            //
            // CostLabel
            //
            this.CostLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CostLabel.AutoSize = true;
            this.CostLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.CostLabel.Name = "CostLabel";
            this.CostLabel.TabIndex = 15;
            this.CostLabel.Text = "Cost";
            //
            // CostNumericUpDown
            //
            this.CostNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CostNumericUpDown.DecimalPlaces = 2;
            this.CostNumericUpDown.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.CostNumericUpDown.Name = "CostNumericUpDown";
            this.CostNumericUpDown.Enabled = false;
            this.CostNumericUpDown.Size = new System.Drawing.Size(160, 25);
            this.CostNumericUpDown.TabIndex = 16;
            this.CostNumericUpDown.ThousandsSeparator = true;
            //
            // WorkOrderStatusLabel
            //
            this.WorkOrderStatusLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.WorkOrderStatusLabel.AutoSize = true;
            this.WorkOrderStatusLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.WorkOrderStatusLabel.Name = "WorkOrderStatusLabel";
            this.WorkOrderStatusLabel.TabIndex = 17;
            this.WorkOrderStatusLabel.Text = "Status";
            //
            // WorkOrderStatusComboBox
            //
            this.WorkOrderStatusComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.WorkOrderStatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.WorkOrderStatusComboBox.FormattingEnabled = true;
            this.WorkOrderStatusComboBox.Name = "WorkOrderStatusComboBox";
            this.WorkOrderStatusComboBox.SelectedIndexChanged += new System.EventHandler(this.WorkOrderStatusComboBox_SelectedIndexChanged);
            this.WorkOrderStatusComboBox.Size = new System.Drawing.Size(160, 25);
            this.WorkOrderStatusComboBox.TabIndex = 18;
            //
            // WorkPerformedLabel
            //
            this.WorkPerformedLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.WorkPerformedLabel.AutoSize = true;
            this.WorkPerformedLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.WorkPerformedLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.WorkPerformedLabel.Name = "WorkPerformedLabel";
            this.WorkPerformedLabel.TabIndex = 19;
            this.WorkPerformedLabel.Text = "Work Performed";
            //
            // WorkPerformedTextBox
            //
            this.WorkPerformedTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WorkPerformedTextBox.Multiline = true;
            this.WorkPerformedTextBox.Name = "WorkPerformedTextBox";
            this.WorkPerformedTextBox.ReadOnly = true;
            this.WorkPerformedTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.WorkPerformedTextBox.TabIndex = 20;
            //
            // FormButtonsFlowPanel
            //
            this.FormButtonsFlowPanel.AutoSize = true;
            this.FormButtonsFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.FormButtonsFlowPanel.Controls.Add(this.SaveWorkOrderButton);
            this.FormButtonsFlowPanel.Controls.Add(this.ClearFormButton);
            this.FormButtonsFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FormButtonsFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.FormButtonsFlowPanel.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.FormButtonsFlowPanel.Name = "FormButtonsFlowPanel";
            this.FormButtonsFlowPanel.TabIndex = 21;
            //
            // SaveWorkOrderButton
            //
            this.SaveWorkOrderButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.SaveWorkOrderButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SaveWorkOrderButton.FlatAppearance.BorderSize = 0;
            this.SaveWorkOrderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveWorkOrderButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.SaveWorkOrderButton.ForeColor = System.Drawing.Color.White;
            this.SaveWorkOrderButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.SaveWorkOrderButton.Name = "SaveWorkOrderButton";
            this.SaveWorkOrderButton.Size = new System.Drawing.Size(150, 38);
            this.SaveWorkOrderButton.TabIndex = 0;
            this.SaveWorkOrderButton.Text = "Save Work Order";
            this.SaveWorkOrderButton.UseVisualStyleBackColor = false;
            this.SaveWorkOrderButton.Click += new System.EventHandler(this.SaveWorkOrderButton_Click);
            //
            // ClearFormButton
            //
            this.ClearFormButton.BackColor = System.Drawing.Color.White;
            this.ClearFormButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ClearFormButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.ClearFormButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClearFormButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ClearFormButton.Margin = new System.Windows.Forms.Padding(0);
            this.ClearFormButton.Name = "ClearFormButton";
            this.ClearFormButton.Size = new System.Drawing.Size(90, 38);
            this.ClearFormButton.TabIndex = 1;
            this.ClearFormButton.Text = "Clear";
            this.ClearFormButton.UseVisualStyleBackColor = false;
            this.ClearFormButton.Click += new System.EventHandler(this.ClearFormButton_Click);
            //
            // MaintenanceView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.RootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "MaintenanceView";
            this.Size = new System.Drawing.Size(1080, 700);
            this.RootLayout.ResumeLayout(false);
            this.LeftLayout.ResumeLayout(false);
            this.LeftLayout.PerformLayout();
            this.ToolbarFlowPanel.ResumeLayout(false);
            this.ToolbarFlowPanel.PerformLayout();
            this.WorkOrdersCardPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.WorkOrdersGrid)).EndInit();
            this.HistoryCardPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ServiceHistoryGrid)).EndInit();
            this.WorkOrderCardPanel.ResumeLayout(false);
            this.WorkOrderFieldsLayout.ResumeLayout(false);
            this.WorkOrderFieldsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CostNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UnitsNumericUpDown)).EndInit();
            this.FormButtonsFlowPanel.ResumeLayout(false);
            this.FormButtonsFlowPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel RootLayout;
        private System.Windows.Forms.TableLayoutPanel LeftLayout;
        private System.Windows.Forms.FlowLayoutPanel ToolbarFlowPanel;
        private System.Windows.Forms.Label StatusFilterLabel;
        private System.Windows.Forms.ComboBox StatusFilterComboBox;
        private System.Windows.Forms.Button NewWorkOrderButton;
        private System.Windows.Forms.Label ReportedBadgeLabel;
        private System.Windows.Forms.Label ScheduledBadgeLabel;
        private System.Windows.Forms.Label InProgressBadgeLabel;
        private System.Windows.Forms.Label CompletedBadgeLabel;
        private System.Windows.Forms.Label CancelledBadgeLabel;
        private System.Windows.Forms.Panel WorkOrdersCardPanel;
        private System.Windows.Forms.DataGridView WorkOrdersGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn WoNumberColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn WoAssetColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn WoEquipmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn WoIssueColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn WoTechnicianColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn WoScheduledColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn WoStatusColumn;
        private System.Windows.Forms.Label WorkOrdersHeaderLabel;
        private System.Windows.Forms.Panel HistoryCardPanel;
        private System.Windows.Forms.DataGridView ServiceHistoryGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn HistDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HistWorkOrderColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HistWorkPerformedColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HistTechnicianColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HistCostColumn;
        private System.Windows.Forms.Label HistoryHeaderLabel;
        private System.Windows.Forms.Panel WorkOrderCardPanel;
        private System.Windows.Forms.TableLayoutPanel WorkOrderFieldsLayout;
        private System.Windows.Forms.Label WorkOrderHeaderLabel;
        private System.Windows.Forms.Label AssetLabel;
        private System.Windows.Forms.ComboBox AssetComboBox;
        private System.Windows.Forms.Label IssueDescriptionLabel;
        private System.Windows.Forms.Label UnitsLabel;
        private System.Windows.Forms.NumericUpDown UnitsNumericUpDown;
        private System.Windows.Forms.TextBox IssueDescriptionTextBox;
        private System.Windows.Forms.Label TechnicianLabel;
        private System.Windows.Forms.ComboBox TechnicianComboBox;
        private System.Windows.Forms.Label ScheduledDateLabel;
        private System.Windows.Forms.DateTimePicker ScheduledDatePicker;
        private System.Windows.Forms.Label StartDateLabel;
        private System.Windows.Forms.DateTimePicker StartDatePicker;
        private System.Windows.Forms.Label CompletionDateLabel;
        private System.Windows.Forms.DateTimePicker CompletionDatePicker;
        private System.Windows.Forms.Label CostLabel;
        private System.Windows.Forms.NumericUpDown CostNumericUpDown;
        private System.Windows.Forms.Label WorkOrderStatusLabel;
        private System.Windows.Forms.ComboBox WorkOrderStatusComboBox;
        private System.Windows.Forms.Label WorkPerformedLabel;
        private System.Windows.Forms.TextBox WorkPerformedTextBox;
        private System.Windows.Forms.FlowLayoutPanel FormButtonsFlowPanel;
        private System.Windows.Forms.Button SaveWorkOrderButton;
        private System.Windows.Forms.Button ClearFormButton;
    }
}
