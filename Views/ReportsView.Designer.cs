namespace EquipCheckoutMaintenance_System
{
    partial class ReportsView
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
            this.FilterCardPanel = new System.Windows.Forms.Panel();
            this.FilterLayout = new System.Windows.Forms.TableLayoutPanel();
            this.FilterHeaderLabel = new System.Windows.Forms.Label();
            this.ReportTypeLabel = new System.Windows.Forms.Label();
            this.ReportTypeComboBox = new System.Windows.Forms.ComboBox();
            this.FromDateLabel = new System.Windows.Forms.Label();
            this.FromDatePicker = new System.Windows.Forms.DateTimePicker();
            this.ToDateLabel = new System.Windows.Forms.Label();
            this.ToDatePicker = new System.Windows.Forms.DateTimePicker();
            this.CategoryLabel = new System.Windows.Forms.Label();
            this.CategoryComboBox = new System.Windows.Forms.ComboBox();
            this.LocationLabel = new System.Windows.Forms.Label();
            this.LocationComboBox = new System.Windows.Forms.ComboBox();
            this.StatusLabel = new System.Windows.Forms.Label();
            this.StatusComboBox = new System.Windows.Forms.ComboBox();
            this.GeneratePreviewButton = new System.Windows.Forms.Button();
            this.PreviewCardPanel = new System.Windows.Forms.Panel();
            this.PreviewLayout = new System.Windows.Forms.TableLayoutPanel();
            this.PreviewHeaderLayout = new System.Windows.Forms.TableLayoutPanel();
            this.ReportTitleFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.ReportTitleLabel = new System.Windows.Forms.Label();
            this.ReportSubtitleLabel = new System.Windows.Forms.Label();
            this.ExportFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.ExportPdfButton = new System.Windows.Forms.Button();
            this.ExportExcelButton = new System.Windows.Forms.Button();
            this.ExportCsvButton = new System.Windows.Forms.Button();
            this.PrintButton = new System.Windows.Forms.Button();
            this.PreviewGrid = new System.Windows.Forms.DataGridView();
            this.RptCategoryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RptTotalColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RptAvailableColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RptCheckedOutColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RptMaintenanceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RptRetiredLostColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RptValueColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PreviewFooterLabel = new System.Windows.Forms.Label();
            this.RootLayout.SuspendLayout();
            this.FilterCardPanel.SuspendLayout();
            this.FilterLayout.SuspendLayout();
            this.PreviewCardPanel.SuspendLayout();
            this.PreviewLayout.SuspendLayout();
            this.PreviewHeaderLayout.SuspendLayout();
            this.ReportTitleFlowPanel.SuspendLayout();
            this.ExportFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PreviewGrid)).BeginInit();
            this.SuspendLayout();
            //
            // RootLayout
            //
            this.RootLayout.ColumnCount = 2;
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 290F));
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Controls.Add(this.FilterCardPanel, 0, 0);
            this.RootLayout.Controls.Add(this.PreviewCardPanel, 1, 0);
            this.RootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RootLayout.Name = "RootLayout";
            this.RootLayout.RowCount = 1;
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Size = new System.Drawing.Size(1080, 680);
            this.RootLayout.TabIndex = 0;
            //
            // FilterCardPanel
            //
            this.FilterCardPanel.BackColor = System.Drawing.Color.White;
            this.FilterCardPanel.Controls.Add(this.FilterLayout);
            this.FilterCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FilterCardPanel.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.FilterCardPanel.Name = "FilterCardPanel";
            this.FilterCardPanel.Padding = new System.Windows.Forms.Padding(16);
            this.FilterCardPanel.TabIndex = 0;
            //
            // FilterLayout
            //
            this.FilterLayout.ColumnCount = 1;
            this.FilterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FilterLayout.Controls.Add(this.FilterHeaderLabel, 0, 0);
            this.FilterLayout.Controls.Add(this.ReportTypeLabel, 0, 1);
            this.FilterLayout.Controls.Add(this.ReportTypeComboBox, 0, 2);
            this.FilterLayout.Controls.Add(this.FromDateLabel, 0, 3);
            this.FilterLayout.Controls.Add(this.FromDatePicker, 0, 4);
            this.FilterLayout.Controls.Add(this.ToDateLabel, 0, 5);
            this.FilterLayout.Controls.Add(this.ToDatePicker, 0, 6);
            this.FilterLayout.Controls.Add(this.CategoryLabel, 0, 7);
            this.FilterLayout.Controls.Add(this.CategoryComboBox, 0, 8);
            this.FilterLayout.Controls.Add(this.LocationLabel, 0, 9);
            this.FilterLayout.Controls.Add(this.LocationComboBox, 0, 10);
            this.FilterLayout.Controls.Add(this.StatusLabel, 0, 11);
            this.FilterLayout.Controls.Add(this.StatusComboBox, 0, 12);
            this.FilterLayout.Controls.Add(this.GeneratePreviewButton, 0, 13);
            this.FilterLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FilterLayout.Name = "FilterLayout";
            this.FilterLayout.RowCount = 15;
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.FilterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FilterLayout.TabIndex = 0;
            //
            // FilterHeaderLabel
            //
            this.FilterHeaderLabel.AutoSize = true;
            this.FilterHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.FilterHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.FilterHeaderLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 8);
            this.FilterHeaderLabel.Name = "FilterHeaderLabel";
            this.FilterHeaderLabel.TabIndex = 0;
            this.FilterHeaderLabel.Text = "Report Filters";
            //
            // ReportTypeLabel
            //
            this.ReportTypeLabel.AutoSize = true;
            this.ReportTypeLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.ReportTypeLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.ReportTypeLabel.Name = "ReportTypeLabel";
            this.ReportTypeLabel.TabIndex = 1;
            this.ReportTypeLabel.Text = "Report Type";
            //
            // ReportTypeComboBox
            //
            this.ReportTypeComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ReportTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ReportTypeComboBox.FormattingEnabled = true;
            this.ReportTypeComboBox.Items.AddRange(new object[] {
            "Inventory Summary",
            "Checkouts & Overdue",
            "Equipment Utilization",
            "Maintenance & Costs"});
            this.ReportTypeComboBox.Name = "ReportTypeComboBox";
            this.ReportTypeComboBox.TabIndex = 2;
            //
            // FromDateLabel
            //
            this.FromDateLabel.AutoSize = true;
            this.FromDateLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.FromDateLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.FromDateLabel.Name = "FromDateLabel";
            this.FromDateLabel.TabIndex = 3;
            this.FromDateLabel.Text = "From Date";
            //
            // FromDatePicker
            //
            this.FromDatePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.FromDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FromDatePicker.Name = "FromDatePicker";
            this.FromDatePicker.TabIndex = 4;
            //
            // ToDateLabel
            //
            this.ToDateLabel.AutoSize = true;
            this.ToDateLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.ToDateLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.ToDateLabel.Name = "ToDateLabel";
            this.ToDateLabel.TabIndex = 5;
            this.ToDateLabel.Text = "To Date";
            //
            // ToDatePicker
            //
            this.ToDatePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ToDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.ToDatePicker.Name = "ToDatePicker";
            this.ToDatePicker.TabIndex = 6;
            //
            // CategoryLabel
            //
            this.CategoryLabel.AutoSize = true;
            this.CategoryLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.CategoryLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.CategoryLabel.Name = "CategoryLabel";
            this.CategoryLabel.TabIndex = 7;
            this.CategoryLabel.Text = "Category";
            //
            // CategoryComboBox
            //
            this.CategoryComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.CategoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CategoryComboBox.FormattingEnabled = true;
            this.CategoryComboBox.Items.AddRange(new object[] {
            "All Categories",
            "Cameras & Photography",
            "Laptops & Computers",
            "Audio Equipment",
            "Projectors & Displays",
            "Lab Instruments",
            "Power Tools",
            "Networking"});
            this.CategoryComboBox.Name = "CategoryComboBox";
            this.CategoryComboBox.TabIndex = 8;
            //
            // LocationLabel
            //
            this.LocationLabel.AutoSize = true;
            this.LocationLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.LocationLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.LocationLabel.Name = "LocationLabel";
            this.LocationLabel.TabIndex = 9;
            this.LocationLabel.Text = "Location";
            //
            // LocationComboBox
            //
            this.LocationComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.LocationComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LocationComboBox.FormattingEnabled = true;
            this.LocationComboBox.Items.AddRange(new object[] {
            "All Locations",
            "Main Storage Room",
            "AV Room 101",
            "IT Office",
            "Science Lab B",
            "Engineering Workshop"});
            this.LocationComboBox.Name = "LocationComboBox";
            this.LocationComboBox.TabIndex = 10;
            //
            // StatusLabel
            //
            this.StatusLabel.AutoSize = true;
            this.StatusLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.StatusLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.TabIndex = 11;
            this.StatusLabel.Text = "Status";
            //
            // StatusComboBox
            //
            this.StatusComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.StatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.StatusComboBox.FormattingEnabled = true;
            this.StatusComboBox.Items.AddRange(new object[] {
            "All",
            "Available",
            "Reserved",
            "Checked Out",
            "Under Maintenance",
            "Lost",
            "Retired"});
            this.StatusComboBox.Name = "StatusComboBox";
            this.StatusComboBox.TabIndex = 12;
            //
            // GeneratePreviewButton
            //
            this.GeneratePreviewButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.GeneratePreviewButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.GeneratePreviewButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GeneratePreviewButton.FlatAppearance.BorderSize = 0;
            this.GeneratePreviewButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GeneratePreviewButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.GeneratePreviewButton.ForeColor = System.Drawing.Color.White;
            this.GeneratePreviewButton.Margin = new System.Windows.Forms.Padding(3, 16, 3, 3);
            this.GeneratePreviewButton.Name = "GeneratePreviewButton";
            this.GeneratePreviewButton.TabIndex = 13;
            this.GeneratePreviewButton.Text = "Generate Preview";
            this.GeneratePreviewButton.UseVisualStyleBackColor = false;
            this.GeneratePreviewButton.Click += new System.EventHandler(this.GeneratePreviewButton_Click);
            //
            // PreviewCardPanel
            //
            this.PreviewCardPanel.BackColor = System.Drawing.Color.White;
            this.PreviewCardPanel.Controls.Add(this.PreviewLayout);
            this.PreviewCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PreviewCardPanel.Margin = new System.Windows.Forms.Padding(0);
            this.PreviewCardPanel.Name = "PreviewCardPanel";
            this.PreviewCardPanel.Padding = new System.Windows.Forms.Padding(16);
            this.PreviewCardPanel.TabIndex = 1;
            //
            // PreviewLayout
            //
            this.PreviewLayout.ColumnCount = 1;
            this.PreviewLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.PreviewLayout.Controls.Add(this.PreviewHeaderLayout, 0, 0);
            this.PreviewLayout.Controls.Add(this.PreviewGrid, 0, 1);
            this.PreviewLayout.Controls.Add(this.PreviewFooterLabel, 0, 2);
            this.PreviewLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PreviewLayout.Name = "PreviewLayout";
            this.PreviewLayout.RowCount = 3;
            this.PreviewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.PreviewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.PreviewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.PreviewLayout.TabIndex = 0;
            //
            // PreviewHeaderLayout
            //
            this.PreviewHeaderLayout.AutoSize = true;
            this.PreviewHeaderLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PreviewHeaderLayout.ColumnCount = 2;
            this.PreviewHeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.PreviewHeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.PreviewHeaderLayout.Controls.Add(this.ReportTitleFlowPanel, 0, 0);
            this.PreviewHeaderLayout.Controls.Add(this.ExportFlowPanel, 1, 0);
            this.PreviewHeaderLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PreviewHeaderLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.PreviewHeaderLayout.Name = "PreviewHeaderLayout";
            this.PreviewHeaderLayout.RowCount = 1;
            this.PreviewHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.PreviewHeaderLayout.TabIndex = 0;
            //
            // ReportTitleFlowPanel
            //
            this.ReportTitleFlowPanel.AutoSize = true;
            this.ReportTitleFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ReportTitleFlowPanel.Controls.Add(this.ReportTitleLabel);
            this.ReportTitleFlowPanel.Controls.Add(this.ReportSubtitleLabel);
            this.ReportTitleFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReportTitleFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.ReportTitleFlowPanel.Margin = new System.Windows.Forms.Padding(0);
            this.ReportTitleFlowPanel.Name = "ReportTitleFlowPanel";
            this.ReportTitleFlowPanel.TabIndex = 0;
            this.ReportTitleFlowPanel.WrapContents = false;
            //
            // ReportTitleLabel
            //
            this.ReportTitleLabel.AutoSize = true;
            this.ReportTitleLabel.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.ReportTitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ReportTitleLabel.Name = "ReportTitleLabel";
            this.ReportTitleLabel.TabIndex = 0;
            this.ReportTitleLabel.Text = "Inventory Summary";
            //
            // ReportSubtitleLabel
            //
            this.ReportSubtitleLabel.AutoSize = true;
            this.ReportSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ReportSubtitleLabel.Name = "ReportSubtitleLabel";
            this.ReportSubtitleLabel.TabIndex = 1;
            this.ReportSubtitleLabel.Text = "Dec 01, 2026 - Dec 08, 2026  |  All categories  |  All locations";
            //
            // ExportFlowPanel
            //
            this.ExportFlowPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ExportFlowPanel.AutoSize = true;
            this.ExportFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ExportFlowPanel.Controls.Add(this.ExportPdfButton);
            this.ExportFlowPanel.Controls.Add(this.ExportExcelButton);
            this.ExportFlowPanel.Controls.Add(this.ExportCsvButton);
            this.ExportFlowPanel.Controls.Add(this.PrintButton);
            this.ExportFlowPanel.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.ExportFlowPanel.Name = "ExportFlowPanel";
            this.ExportFlowPanel.TabIndex = 1;
            this.ExportFlowPanel.WrapContents = false;
            //
            // ExportPdfButton
            //
            this.ExportPdfButton.BackColor = System.Drawing.Color.White;
            this.ExportPdfButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ExportPdfButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.ExportPdfButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExportPdfButton.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.ExportPdfButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.ExportPdfButton.Name = "ExportPdfButton";
            this.ExportPdfButton.Size = new System.Drawing.Size(100, 34);
            this.ExportPdfButton.TabIndex = 0;
            this.ExportPdfButton.Text = "Export PDF";
            this.ExportPdfButton.UseVisualStyleBackColor = false;
            this.ExportPdfButton.Click += new System.EventHandler(this.ExportPdfButton_Click);
            //
            // ExportExcelButton
            //
            this.ExportExcelButton.BackColor = System.Drawing.Color.White;
            this.ExportExcelButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ExportExcelButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.ExportExcelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExportExcelButton.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.ExportExcelButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.ExportExcelButton.Name = "ExportExcelButton";
            this.ExportExcelButton.Size = new System.Drawing.Size(105, 34);
            this.ExportExcelButton.TabIndex = 1;
            this.ExportExcelButton.Text = "Export Excel";
            this.ExportExcelButton.UseVisualStyleBackColor = false;
            this.ExportExcelButton.Click += new System.EventHandler(this.ExportExcelButton_Click);
            //
            // ExportCsvButton
            //
            this.ExportCsvButton.BackColor = System.Drawing.Color.White;
            this.ExportCsvButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ExportCsvButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.ExportCsvButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExportCsvButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ExportCsvButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.ExportCsvButton.Name = "ExportCsvButton";
            this.ExportCsvButton.Size = new System.Drawing.Size(100, 34);
            this.ExportCsvButton.TabIndex = 2;
            this.ExportCsvButton.Text = "Export CSV";
            this.ExportCsvButton.UseVisualStyleBackColor = false;
            this.ExportCsvButton.Click += new System.EventHandler(this.ExportCsvButton_Click);
            //
            // PrintButton
            //
            this.PrintButton.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.PrintButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PrintButton.FlatAppearance.BorderSize = 0;
            this.PrintButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PrintButton.ForeColor = System.Drawing.Color.White;
            this.PrintButton.Margin = new System.Windows.Forms.Padding(0);
            this.PrintButton.Name = "PrintButton";
            this.PrintButton.Size = new System.Drawing.Size(85, 34);
            this.PrintButton.TabIndex = 3;
            this.PrintButton.Text = "Print";
            this.PrintButton.UseVisualStyleBackColor = false;
            this.PrintButton.Click += new System.EventHandler(this.PrintButton_Click);
            //
            // PreviewGrid
            //
            this.PreviewGrid.AllowUserToAddRows = false;
            this.PreviewGrid.AllowUserToDeleteRows = false;
            this.PreviewGrid.AllowUserToResizeRows = false;
            this.PreviewGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.PreviewGrid.BackgroundColor = System.Drawing.Color.White;
            this.PreviewGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.PreviewGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.PreviewGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.RptCategoryColumn,
            this.RptTotalColumn,
            this.RptAvailableColumn,
            this.RptCheckedOutColumn,
            this.RptMaintenanceColumn,
            this.RptRetiredLostColumn,
            this.RptValueColumn});
            this.PreviewGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PreviewGrid.MultiSelect = false;
            this.PreviewGrid.Name = "PreviewGrid";
            this.PreviewGrid.ReadOnly = true;
            this.PreviewGrid.RowHeadersVisible = false;
            this.PreviewGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.PreviewGrid.TabIndex = 1;
            //
            // RptCategoryColumn
            //
            this.RptCategoryColumn.FillWeight = 150F;
            this.RptCategoryColumn.HeaderText = "Category";
            this.RptCategoryColumn.Name = "RptCategoryColumn";
            this.RptCategoryColumn.ReadOnly = true;
            //
            // RptTotalColumn
            //
            this.RptTotalColumn.FillWeight = 70F;
            this.RptTotalColumn.HeaderText = "Total Items";
            this.RptTotalColumn.Name = "RptTotalColumn";
            this.RptTotalColumn.ReadOnly = true;
            //
            // RptAvailableColumn
            //
            this.RptAvailableColumn.FillWeight = 70F;
            this.RptAvailableColumn.HeaderText = "Available";
            this.RptAvailableColumn.Name = "RptAvailableColumn";
            this.RptAvailableColumn.ReadOnly = true;
            //
            // RptCheckedOutColumn
            //
            this.RptCheckedOutColumn.FillWeight = 75F;
            this.RptCheckedOutColumn.HeaderText = "Checked Out";
            this.RptCheckedOutColumn.Name = "RptCheckedOutColumn";
            this.RptCheckedOutColumn.ReadOnly = true;
            //
            // RptMaintenanceColumn
            //
            this.RptMaintenanceColumn.FillWeight = 90F;
            this.RptMaintenanceColumn.HeaderText = "Under Maintenance";
            this.RptMaintenanceColumn.Name = "RptMaintenanceColumn";
            this.RptMaintenanceColumn.ReadOnly = true;
            //
            // RptRetiredLostColumn
            //
            this.RptRetiredLostColumn.FillWeight = 80F;
            this.RptRetiredLostColumn.HeaderText = "Retired / Lost";
            this.RptRetiredLostColumn.Name = "RptRetiredLostColumn";
            this.RptRetiredLostColumn.ReadOnly = true;
            //
            // RptValueColumn
            //
            this.RptValueColumn.FillWeight = 100F;
            this.RptValueColumn.HeaderText = "Total Value";
            this.RptValueColumn.Name = "RptValueColumn";
            this.RptValueColumn.ReadOnly = true;
            //
            // PreviewFooterLabel
            //
            this.PreviewFooterLabel.AutoSize = true;
            this.PreviewFooterLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.PreviewFooterLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.PreviewFooterLabel.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.PreviewFooterLabel.Name = "PreviewFooterLabel";
            this.PreviewFooterLabel.TabIndex = 2;
            this.PreviewFooterLabel.Text = "Preview  |  7 categories  |  248 assets  |  Sample data shown";
            //
            // ReportsView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.RootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "ReportsView";
            this.Size = new System.Drawing.Size(1080, 680);
            this.RootLayout.ResumeLayout(false);
            this.FilterCardPanel.ResumeLayout(false);
            this.FilterLayout.ResumeLayout(false);
            this.FilterLayout.PerformLayout();
            this.PreviewCardPanel.ResumeLayout(false);
            this.PreviewLayout.ResumeLayout(false);
            this.PreviewLayout.PerformLayout();
            this.PreviewHeaderLayout.ResumeLayout(false);
            this.PreviewHeaderLayout.PerformLayout();
            this.ReportTitleFlowPanel.ResumeLayout(false);
            this.ReportTitleFlowPanel.PerformLayout();
            this.ExportFlowPanel.ResumeLayout(false);
            this.ExportFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PreviewGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel RootLayout;
        private System.Windows.Forms.Panel FilterCardPanel;
        private System.Windows.Forms.TableLayoutPanel FilterLayout;
        private System.Windows.Forms.Label FilterHeaderLabel;
        private System.Windows.Forms.Label ReportTypeLabel;
        private System.Windows.Forms.ComboBox ReportTypeComboBox;
        private System.Windows.Forms.Label FromDateLabel;
        private System.Windows.Forms.DateTimePicker FromDatePicker;
        private System.Windows.Forms.Label ToDateLabel;
        private System.Windows.Forms.DateTimePicker ToDatePicker;
        private System.Windows.Forms.Label CategoryLabel;
        private System.Windows.Forms.ComboBox CategoryComboBox;
        private System.Windows.Forms.Label LocationLabel;
        private System.Windows.Forms.ComboBox LocationComboBox;
        private System.Windows.Forms.Label StatusLabel;
        private System.Windows.Forms.ComboBox StatusComboBox;
        private System.Windows.Forms.Button GeneratePreviewButton;
        private System.Windows.Forms.Panel PreviewCardPanel;
        private System.Windows.Forms.TableLayoutPanel PreviewLayout;
        private System.Windows.Forms.TableLayoutPanel PreviewHeaderLayout;
        private System.Windows.Forms.FlowLayoutPanel ReportTitleFlowPanel;
        private System.Windows.Forms.Label ReportTitleLabel;
        private System.Windows.Forms.Label ReportSubtitleLabel;
        private System.Windows.Forms.FlowLayoutPanel ExportFlowPanel;
        private System.Windows.Forms.Button ExportPdfButton;
        private System.Windows.Forms.Button ExportExcelButton;
        private System.Windows.Forms.Button ExportCsvButton;
        private System.Windows.Forms.Button PrintButton;
        private System.Windows.Forms.DataGridView PreviewGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn RptCategoryColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RptTotalColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RptAvailableColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RptCheckedOutColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RptMaintenanceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RptRetiredLostColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RptValueColumn;
        private System.Windows.Forms.Label PreviewFooterLabel;
    }
}
