namespace EquipCheckoutMaintenance_System
{
    partial class BorrowerManagementView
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
            this.components = new System.ComponentModel.Container();
            this.RootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.LeftLayout = new System.Windows.Forms.TableLayoutPanel();
            this.SearchFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SearchLabel = new System.Windows.Forms.Label();
            this.SearchTextBox = new System.Windows.Forms.TextBox();
            this.StatusFilterLabel = new System.Windows.Forms.Label();
            this.StatusFilterComboBox = new System.Windows.Forms.ComboBox();
            this.SearchButton = new System.Windows.Forms.Button();
            this.AddBorrowerButton = new System.Windows.Forms.Button();
            this.EditBorrowerButton = new System.Windows.Forms.Button();
            this.StatusHistoryButton = new System.Windows.Forms.Button();
            this.ApproveButton = new System.Windows.Forms.Button();
            this.ReasonErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.BorrowersGrid = new System.Windows.Forms.DataGridView();
            this.BorrowerIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BorrowerNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DepartmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContactColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BorrowerStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ActiveCheckoutsColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OverdueColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProfileCardPanel = new System.Windows.Forms.Panel();
            this.ProfileLayout = new System.Windows.Forms.TableLayoutPanel();
            this.ProfileHeaderLabel = new System.Windows.Forms.Label();
            this.BorrowerNameLabel = new System.Windows.Forms.Label();
            this.BorrowerMetaLabel = new System.Windows.Forms.Label();
            this.StandingLayout = new System.Windows.Forms.TableLayoutPanel();
            this.LimitTilePanel = new System.Windows.Forms.Panel();
            this.LimitValueLabel = new System.Windows.Forms.Label();
            this.LimitCaptionLabel = new System.Windows.Forms.Label();
            this.EligibilityTilePanel = new System.Windows.Forms.Panel();
            this.EligibilityValueLabel = new System.Windows.Forms.Label();
            this.EligibilityCaptionLabel = new System.Windows.Forms.Label();
            this.OverdueTilePanel = new System.Windows.Forms.Panel();
            this.OverdueValueLabel = new System.Windows.Forms.Label();
            this.OverdueCaptionLabel = new System.Windows.Forms.Label();
            this.DamageTilePanel = new System.Windows.Forms.Panel();
            this.DamageValueLabel = new System.Windows.Forms.Label();
            this.DamageCaptionLabel = new System.Windows.Forms.Label();
            this.ReservationsTilePanel = new System.Windows.Forms.Panel();
            this.ReservationsValueLabel = new System.Windows.Forms.Label();
            this.ReservationsCaptionLabel = new System.Windows.Forms.Label();
            this.CheckoutsTilePanel = new System.Windows.Forms.Panel();
            this.CheckoutsValueLabel = new System.Windows.Forms.Label();
            this.CheckoutsCaptionLabel = new System.Windows.Forms.Label();
            this.SuspendSectionLabel = new System.Windows.Forms.Label();
            this.SuspendReasonLabel = new System.Windows.Forms.Label();
            this.SuspendReasonTextBox = new System.Windows.Forms.TextBox();
            this.SuspendButtonsFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendButton = new System.Windows.Forms.Button();
            this.ReinstateButton = new System.Windows.Forms.Button();
            this.HistoryHeaderLabel = new System.Windows.Forms.Label();
            this.HistoryGrid = new System.Windows.Forms.DataGridView();
            this.HistoryCheckoutIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HistoryEquipmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HistoryCheckoutDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HistoryDueDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HistoryReturnedColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HistoryStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RootLayout.SuspendLayout();
            this.LeftLayout.SuspendLayout();
            this.SearchFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BorrowersGrid)).BeginInit();
            this.ProfileCardPanel.SuspendLayout();
            this.ProfileLayout.SuspendLayout();
            this.StandingLayout.SuspendLayout();
            this.LimitTilePanel.SuspendLayout();
            this.EligibilityTilePanel.SuspendLayout();
            this.OverdueTilePanel.SuspendLayout();
            this.DamageTilePanel.SuspendLayout();
            this.ReservationsTilePanel.SuspendLayout();
            this.CheckoutsTilePanel.SuspendLayout();
            this.SuspendButtonsFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HistoryGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReasonErrorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // RootLayout
            //
            this.RootLayout.ColumnCount = 2;
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 57F));
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.RootLayout.Controls.Add(this.LeftLayout, 0, 0);
            this.RootLayout.Controls.Add(this.ProfileCardPanel, 1, 0);
            this.RootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RootLayout.Name = "RootLayout";
            this.RootLayout.RowCount = 1;
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Size = new System.Drawing.Size(1080, 680);
            this.RootLayout.TabIndex = 0;
            //
            // LeftLayout
            //
            this.LeftLayout.ColumnCount = 1;
            this.LeftLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.LeftLayout.Controls.Add(this.SearchFlowPanel, 0, 0);
            this.LeftLayout.Controls.Add(this.BorrowersGrid, 0, 1);
            this.LeftLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LeftLayout.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.LeftLayout.Name = "LeftLayout";
            this.LeftLayout.RowCount = 2;
            this.LeftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.LeftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.LeftLayout.TabIndex = 0;
            //
            // SearchFlowPanel
            //
            this.SearchFlowPanel.AutoSize = true;
            this.SearchFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SearchFlowPanel.BackColor = System.Drawing.Color.White;
            this.SearchFlowPanel.Controls.Add(this.SearchLabel);
            this.SearchFlowPanel.Controls.Add(this.SearchTextBox);
            this.SearchFlowPanel.Controls.Add(this.StatusFilterLabel);
            this.SearchFlowPanel.Controls.Add(this.StatusFilterComboBox);
            this.SearchFlowPanel.Controls.Add(this.SearchButton);
            this.SearchFlowPanel.Controls.Add(this.AddBorrowerButton);
            this.SearchFlowPanel.Controls.Add(this.EditBorrowerButton);
            this.SearchFlowPanel.Controls.Add(this.StatusHistoryButton);
            this.SearchFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SearchFlowPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.SearchFlowPanel.Name = "SearchFlowPanel";
            this.SearchFlowPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.SearchFlowPanel.TabIndex = 0;
            //
            // SearchLabel
            //
            this.SearchLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.SearchLabel.AutoSize = true;
            this.SearchLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.SearchLabel.Name = "SearchLabel";
            this.SearchLabel.TabIndex = 0;
            this.SearchLabel.Text = "Search";
            //
            // SearchTextBox
            //
            this.SearchTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.SearchTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.SearchTextBox.Name = "SearchTextBox";
            this.SearchTextBox.Size = new System.Drawing.Size(180, 25);
            this.SearchTextBox.TabIndex = 1;
            this.SearchTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SearchTextBox_KeyDown);
            //
            // StatusFilterLabel
            //
            this.StatusFilterLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StatusFilterLabel.AutoSize = true;
            this.StatusFilterLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.StatusFilterLabel.Name = "StatusFilterLabel";
            this.StatusFilterLabel.TabIndex = 2;
            this.StatusFilterLabel.Text = "Status";
            //
            // StatusFilterComboBox
            //
            this.StatusFilterComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StatusFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.StatusFilterComboBox.FormattingEnabled = true;
            this.StatusFilterComboBox.Items.AddRange(new object[] {
            "All",
            "Pending",
            "Active",
            "Suspended",
            "Inactive"});
            this.StatusFilterComboBox.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.StatusFilterComboBox.Name = "StatusFilterComboBox";
            this.StatusFilterComboBox.Size = new System.Drawing.Size(140, 25);
            this.StatusFilterComboBox.TabIndex = 3;
            //
            // SearchButton
            //
            this.SearchButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.SearchButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.SearchButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SearchButton.FlatAppearance.BorderSize = 0;
            this.SearchButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SearchButton.ForeColor = System.Drawing.Color.White;
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(100, 32);
            this.SearchButton.TabIndex = 4;
            this.SearchButton.Text = "Search";
            this.SearchButton.UseVisualStyleBackColor = false;
            this.SearchButton.Click += new System.EventHandler(this.SearchButton_Click);
            //
            // AddBorrowerButton
            //
            this.AddBorrowerButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.AddBorrowerButton.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.AddBorrowerButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddBorrowerButton.FlatAppearance.BorderSize = 0;
            this.AddBorrowerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddBorrowerButton.ForeColor = System.Drawing.Color.White;
            this.AddBorrowerButton.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.AddBorrowerButton.Name = "AddBorrowerButton";
            this.AddBorrowerButton.Size = new System.Drawing.Size(120, 32);
            this.AddBorrowerButton.TabIndex = 5;
            this.AddBorrowerButton.Text = "Add Borrower";
            this.AddBorrowerButton.UseVisualStyleBackColor = false;
            this.AddBorrowerButton.Click += new System.EventHandler(this.AddBorrowerButton_Click);
            //
            // EditBorrowerButton
            //
            this.EditBorrowerButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.EditBorrowerButton.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.EditBorrowerButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.EditBorrowerButton.FlatAppearance.BorderSize = 0;
            this.EditBorrowerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EditBorrowerButton.ForeColor = System.Drawing.Color.White;
            this.EditBorrowerButton.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.EditBorrowerButton.Name = "EditBorrowerButton";
            this.EditBorrowerButton.Size = new System.Drawing.Size(120, 32);
            this.EditBorrowerButton.TabIndex = 6;
            this.EditBorrowerButton.Text = "Edit Selected";
            this.EditBorrowerButton.UseVisualStyleBackColor = false;
            this.EditBorrowerButton.Click += new System.EventHandler(this.EditBorrowerButton_Click);
            //
            // StatusHistoryButton
            //
            this.StatusHistoryButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StatusHistoryButton.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.StatusHistoryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StatusHistoryButton.FlatAppearance.BorderSize = 0;
            this.StatusHistoryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StatusHistoryButton.ForeColor = System.Drawing.Color.White;
            this.StatusHistoryButton.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.StatusHistoryButton.Name = "StatusHistoryButton";
            this.StatusHistoryButton.Size = new System.Drawing.Size(120, 32);
            this.StatusHistoryButton.TabIndex = 7;
            this.StatusHistoryButton.Text = "Status History";
            this.StatusHistoryButton.UseVisualStyleBackColor = false;
            this.StatusHistoryButton.Click += new System.EventHandler(this.StatusHistoryButton_Click);
            //
            // BorrowersGrid
            //
            this.BorrowersGrid.AllowUserToAddRows = false;
            this.BorrowersGrid.AllowUserToDeleteRows = false;
            this.BorrowersGrid.AllowUserToResizeRows = false;
            this.BorrowersGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.BorrowersGrid.BackgroundColor = System.Drawing.Color.White;
            this.BorrowersGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.BorrowersGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.BorrowersGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.BorrowerIdColumn,
            this.BorrowerNameColumn,
            this.DepartmentColumn,
            this.ContactColumn,
            this.BorrowerStatusColumn,
            this.ActiveCheckoutsColumn,
            this.OverdueColumn});
            this.BorrowersGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BorrowersGrid.Margin = new System.Windows.Forms.Padding(0);
            this.BorrowersGrid.MultiSelect = false;
            this.BorrowersGrid.Name = "BorrowersGrid";
            this.BorrowersGrid.ReadOnly = true;
            this.BorrowersGrid.RowHeadersVisible = false;
            this.BorrowersGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.BorrowersGrid.TabIndex = 1;
            this.BorrowersGrid.SelectionChanged += new System.EventHandler(this.BorrowersGrid_SelectionChanged);
            //
            // BorrowerIdColumn
            //
            this.BorrowerIdColumn.FillWeight = 105F;
            this.BorrowerIdColumn.HeaderText = "Borrower ID";
            this.BorrowerIdColumn.Name = "BorrowerIdColumn";
            this.BorrowerIdColumn.ReadOnly = true;
            //
            // BorrowerNameColumn
            //
            this.BorrowerNameColumn.FillWeight = 120F;
            this.BorrowerNameColumn.HeaderText = "Name";
            this.BorrowerNameColumn.Name = "BorrowerNameColumn";
            this.BorrowerNameColumn.ReadOnly = true;
            //
            // DepartmentColumn
            //
            this.DepartmentColumn.FillWeight = 105F;
            this.DepartmentColumn.HeaderText = "Department / Class";
            this.DepartmentColumn.Name = "DepartmentColumn";
            this.DepartmentColumn.ReadOnly = true;
            //
            // ContactColumn
            //
            this.ContactColumn.FillWeight = 105F;
            this.ContactColumn.HeaderText = "Contact";
            this.ContactColumn.Name = "ContactColumn";
            this.ContactColumn.ReadOnly = true;
            //
            // BorrowerStatusColumn
            //
            this.BorrowerStatusColumn.FillWeight = 95F;
            this.BorrowerStatusColumn.HeaderText = "Status";
            this.BorrowerStatusColumn.Name = "BorrowerStatusColumn";
            this.BorrowerStatusColumn.ReadOnly = true;
            //
            // ActiveCheckoutsColumn
            //
            this.ActiveCheckoutsColumn.FillWeight = 70F;
            this.ActiveCheckoutsColumn.HeaderText = "Active Checkouts";
            this.ActiveCheckoutsColumn.Name = "ActiveCheckoutsColumn";
            this.ActiveCheckoutsColumn.ReadOnly = true;
            //
            // OverdueColumn
            //
            this.OverdueColumn.FillWeight = 80F;
            this.OverdueColumn.HeaderText = "Overdue";
            this.OverdueColumn.Name = "OverdueColumn";
            this.OverdueColumn.ReadOnly = true;
            //
            // ProfileCardPanel
            //
            this.ProfileCardPanel.BackColor = System.Drawing.Color.White;
            this.ProfileCardPanel.Controls.Add(this.ProfileLayout);
            this.ProfileCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProfileCardPanel.Margin = new System.Windows.Forms.Padding(0);
            this.ProfileCardPanel.Name = "ProfileCardPanel";
            this.ProfileCardPanel.Padding = new System.Windows.Forms.Padding(18);
            this.ProfileCardPanel.TabIndex = 1;
            //
            // ProfileLayout
            //
            this.ProfileLayout.ColumnCount = 1;
            this.ProfileLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ProfileLayout.Controls.Add(this.ProfileHeaderLabel, 0, 0);
            this.ProfileLayout.Controls.Add(this.BorrowerNameLabel, 0, 1);
            this.ProfileLayout.Controls.Add(this.BorrowerMetaLabel, 0, 2);
            this.ProfileLayout.Controls.Add(this.StandingLayout, 0, 3);
            this.ProfileLayout.Controls.Add(this.SuspendSectionLabel, 0, 4);
            this.ProfileLayout.Controls.Add(this.SuspendReasonLabel, 0, 5);
            this.ProfileLayout.Controls.Add(this.SuspendReasonTextBox, 0, 6);
            this.ProfileLayout.Controls.Add(this.SuspendButtonsFlowPanel, 0, 7);
            this.ProfileLayout.Controls.Add(this.HistoryHeaderLabel, 0, 8);
            this.ProfileLayout.Controls.Add(this.HistoryGrid, 0, 9);
            this.ProfileLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProfileLayout.Name = "ProfileLayout";
            this.ProfileLayout.RowCount = 10;
            this.ProfileLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.ProfileLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.ProfileLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.ProfileLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 136F));
            this.ProfileLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.ProfileLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.ProfileLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.ProfileLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.ProfileLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.ProfileLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ProfileLayout.TabIndex = 0;
            //
            // ProfileHeaderLabel
            //
            this.ProfileHeaderLabel.AutoSize = true;
            this.ProfileHeaderLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.ProfileHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ProfileHeaderLabel.Name = "ProfileHeaderLabel";
            this.ProfileHeaderLabel.TabIndex = 0;
            this.ProfileHeaderLabel.Text = "BORROWER STANDING && PROFILE";
            //
            // BorrowerNameLabel
            //
            this.BorrowerNameLabel.AutoSize = true;
            this.BorrowerNameLabel.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.BorrowerNameLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.BorrowerNameLabel.Name = "BorrowerNameLabel";
            this.BorrowerNameLabel.TabIndex = 1;
            this.BorrowerNameLabel.Text = "Juan Dela Cruz";
            //
            // BorrowerMetaLabel
            //
            this.BorrowerMetaLabel.AutoSize = true;
            this.BorrowerMetaLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.BorrowerMetaLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 10);
            this.BorrowerMetaLabel.Name = "BorrowerMetaLabel";
            this.BorrowerMetaLabel.TabIndex = 2;
            this.BorrowerMetaLabel.Text = "STU-2024-1042  |  BSIT 3-A  |  juan.delacruz@school.edu";
            //
            // StandingLayout
            //
            this.StandingLayout.ColumnCount = 3;
            this.StandingLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.StandingLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.StandingLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.StandingLayout.Controls.Add(this.LimitTilePanel, 0, 0);
            this.StandingLayout.Controls.Add(this.EligibilityTilePanel, 1, 0);
            this.StandingLayout.Controls.Add(this.OverdueTilePanel, 2, 0);
            this.StandingLayout.Controls.Add(this.DamageTilePanel, 0, 1);
            this.StandingLayout.Controls.Add(this.ReservationsTilePanel, 1, 1);
            this.StandingLayout.Controls.Add(this.CheckoutsTilePanel, 2, 1);
            this.StandingLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.StandingLayout.Margin = new System.Windows.Forms.Padding(0);
            this.StandingLayout.Name = "StandingLayout";
            this.StandingLayout.RowCount = 2;
            this.StandingLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.StandingLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.StandingLayout.TabIndex = 3;
            //
            // LimitTilePanel
            //
            this.LimitTilePanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.LimitTilePanel.Controls.Add(this.LimitValueLabel);
            this.LimitTilePanel.Controls.Add(this.LimitCaptionLabel);
            this.LimitTilePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LimitTilePanel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
            this.LimitTilePanel.Name = "LimitTilePanel";
            this.LimitTilePanel.Padding = new System.Windows.Forms.Padding(10, 6, 6, 4);
            this.LimitTilePanel.TabIndex = 0;
            //
            // LimitValueLabel
            //
            this.LimitValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LimitValueLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.LimitValueLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.LimitValueLabel.Name = "LimitValueLabel";
            this.LimitValueLabel.TabIndex = 1;
            this.LimitValueLabel.Text = "3 items";
            this.LimitValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // LimitCaptionLabel
            //
            this.LimitCaptionLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.LimitCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LimitCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.LimitCaptionLabel.Name = "LimitCaptionLabel";
            this.LimitCaptionLabel.Size = new System.Drawing.Size(120, 18);
            this.LimitCaptionLabel.TabIndex = 0;
            this.LimitCaptionLabel.Text = "Borrowing Limit";
            //
            // EligibilityTilePanel
            //
            this.EligibilityTilePanel.BackColor = System.Drawing.Color.FromArgb(240, 253, 244);
            this.EligibilityTilePanel.Controls.Add(this.EligibilityValueLabel);
            this.EligibilityTilePanel.Controls.Add(this.EligibilityCaptionLabel);
            this.EligibilityTilePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EligibilityTilePanel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
            this.EligibilityTilePanel.Name = "EligibilityTilePanel";
            this.EligibilityTilePanel.Padding = new System.Windows.Forms.Padding(10, 6, 6, 4);
            this.EligibilityTilePanel.TabIndex = 1;
            //
            // EligibilityValueLabel
            //
            this.EligibilityValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EligibilityValueLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.EligibilityValueLabel.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.EligibilityValueLabel.Name = "EligibilityValueLabel";
            this.EligibilityValueLabel.TabIndex = 1;
            this.EligibilityValueLabel.Text = "Eligible";
            this.EligibilityValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // EligibilityCaptionLabel
            //
            this.EligibilityCaptionLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.EligibilityCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.EligibilityCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.EligibilityCaptionLabel.Name = "EligibilityCaptionLabel";
            this.EligibilityCaptionLabel.Size = new System.Drawing.Size(120, 18);
            this.EligibilityCaptionLabel.TabIndex = 0;
            this.EligibilityCaptionLabel.Text = "Eligibility";
            //
            // OverdueTilePanel
            //
            this.OverdueTilePanel.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            this.OverdueTilePanel.Controls.Add(this.OverdueValueLabel);
            this.OverdueTilePanel.Controls.Add(this.OverdueCaptionLabel);
            this.OverdueTilePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OverdueTilePanel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
            this.OverdueTilePanel.Name = "OverdueTilePanel";
            this.OverdueTilePanel.Padding = new System.Windows.Forms.Padding(10, 6, 6, 4);
            this.OverdueTilePanel.TabIndex = 2;
            //
            // OverdueValueLabel
            //
            this.OverdueValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OverdueValueLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.OverdueValueLabel.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.OverdueValueLabel.Name = "OverdueValueLabel";
            this.OverdueValueLabel.TabIndex = 1;
            this.OverdueValueLabel.Text = "1 item";
            this.OverdueValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // OverdueCaptionLabel
            //
            this.OverdueCaptionLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.OverdueCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.OverdueCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.OverdueCaptionLabel.Name = "OverdueCaptionLabel";
            this.OverdueCaptionLabel.Size = new System.Drawing.Size(120, 18);
            this.OverdueCaptionLabel.TabIndex = 0;
            this.OverdueCaptionLabel.Text = "Overdue Items";
            //
            // DamageTilePanel
            //
            this.DamageTilePanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.DamageTilePanel.Controls.Add(this.DamageValueLabel);
            this.DamageTilePanel.Controls.Add(this.DamageCaptionLabel);
            this.DamageTilePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DamageTilePanel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
            this.DamageTilePanel.Name = "DamageTilePanel";
            this.DamageTilePanel.Padding = new System.Windows.Forms.Padding(10, 6, 6, 4);
            this.DamageTilePanel.TabIndex = 3;
            //
            // DamageValueLabel
            //
            this.DamageValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DamageValueLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.DamageValueLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.DamageValueLabel.Name = "DamageValueLabel";
            this.DamageValueLabel.TabIndex = 1;
            this.DamageValueLabel.Text = "None";
            this.DamageValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // DamageCaptionLabel
            //
            this.DamageCaptionLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.DamageCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.DamageCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.DamageCaptionLabel.Name = "DamageCaptionLabel";
            this.DamageCaptionLabel.Size = new System.Drawing.Size(120, 18);
            this.DamageCaptionLabel.TabIndex = 0;
            this.DamageCaptionLabel.Text = "Unresolved Damage";
            //
            // ReservationsTilePanel
            //
            this.ReservationsTilePanel.BackColor = System.Drawing.Color.FromArgb(236, 254, 255);
            this.ReservationsTilePanel.Controls.Add(this.ReservationsValueLabel);
            this.ReservationsTilePanel.Controls.Add(this.ReservationsCaptionLabel);
            this.ReservationsTilePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReservationsTilePanel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
            this.ReservationsTilePanel.Name = "ReservationsTilePanel";
            this.ReservationsTilePanel.Padding = new System.Windows.Forms.Padding(10, 6, 6, 4);
            this.ReservationsTilePanel.TabIndex = 4;
            //
            // ReservationsValueLabel
            //
            this.ReservationsValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReservationsValueLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.ReservationsValueLabel.ForeColor = System.Drawing.Color.FromArgb(8, 145, 178);
            this.ReservationsValueLabel.Name = "ReservationsValueLabel";
            this.ReservationsValueLabel.TabIndex = 1;
            this.ReservationsValueLabel.Text = "2";
            this.ReservationsValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ReservationsCaptionLabel
            //
            this.ReservationsCaptionLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.ReservationsCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.ReservationsCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.ReservationsCaptionLabel.Name = "ReservationsCaptionLabel";
            this.ReservationsCaptionLabel.Size = new System.Drawing.Size(120, 18);
            this.ReservationsCaptionLabel.TabIndex = 0;
            this.ReservationsCaptionLabel.Text = "Active Reservations";
            //
            // CheckoutsTilePanel
            //
            this.CheckoutsTilePanel.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.CheckoutsTilePanel.Controls.Add(this.CheckoutsValueLabel);
            this.CheckoutsTilePanel.Controls.Add(this.CheckoutsCaptionLabel);
            this.CheckoutsTilePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CheckoutsTilePanel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
            this.CheckoutsTilePanel.Name = "CheckoutsTilePanel";
            this.CheckoutsTilePanel.Padding = new System.Windows.Forms.Padding(10, 6, 6, 4);
            this.CheckoutsTilePanel.TabIndex = 5;
            //
            // CheckoutsValueLabel
            //
            this.CheckoutsValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CheckoutsValueLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.CheckoutsValueLabel.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.CheckoutsValueLabel.Name = "CheckoutsValueLabel";
            this.CheckoutsValueLabel.TabIndex = 1;
            this.CheckoutsValueLabel.Text = "2 of 3";
            this.CheckoutsValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // CheckoutsCaptionLabel
            //
            this.CheckoutsCaptionLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.CheckoutsCaptionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.CheckoutsCaptionLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.CheckoutsCaptionLabel.Name = "CheckoutsCaptionLabel";
            this.CheckoutsCaptionLabel.Size = new System.Drawing.Size(120, 18);
            this.CheckoutsCaptionLabel.TabIndex = 0;
            this.CheckoutsCaptionLabel.Text = "Active Checkouts";
            //
            // SuspendSectionLabel
            //
            this.SuspendSectionLabel.AutoSize = true;
            this.SuspendSectionLabel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.SuspendSectionLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.SuspendSectionLabel.Margin = new System.Windows.Forms.Padding(3, 12, 3, 4);
            this.SuspendSectionLabel.Name = "SuspendSectionLabel";
            this.SuspendSectionLabel.TabIndex = 4;
            this.SuspendSectionLabel.Text = "Change Status";
            //
            // SuspendReasonLabel
            //
            this.SuspendReasonLabel.AutoSize = true;
            this.SuspendReasonLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.SuspendReasonLabel.Name = "SuspendReasonLabel";
            this.SuspendReasonLabel.TabIndex = 5;
            this.SuspendReasonLabel.Text = "Reason (required)";
            //
            // SuspendReasonTextBox
            //
            this.SuspendReasonTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SuspendReasonTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.SuspendReasonTextBox.MaxLength = 300;
            this.SuspendReasonTextBox.Multiline = true;
            this.SuspendReasonTextBox.Name = "SuspendReasonTextBox";
            this.SuspendReasonTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.SuspendReasonTextBox.TabIndex = 6;
            //
            // SuspendButtonsFlowPanel
            //
            this.SuspendButtonsFlowPanel.AutoSize = true;
            this.SuspendButtonsFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SuspendButtonsFlowPanel.Controls.Add(this.ApproveButton);
            this.SuspendButtonsFlowPanel.Controls.Add(this.SuspendButton);
            this.SuspendButtonsFlowPanel.Controls.Add(this.ReinstateButton);
            this.SuspendButtonsFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SuspendButtonsFlowPanel.Name = "SuspendButtonsFlowPanel";
            this.SuspendButtonsFlowPanel.TabIndex = 7;
            //
            // ApproveButton
            //
            this.ApproveButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.ApproveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ApproveButton.FlatAppearance.BorderSize = 0;
            this.ApproveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ApproveButton.ForeColor = System.Drawing.Color.White;
            this.ApproveButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.ApproveButton.Name = "ApproveButton";
            this.ApproveButton.Size = new System.Drawing.Size(100, 34);
            this.ApproveButton.TabIndex = 0;
            this.ApproveButton.Text = "Approve";
            this.ApproveButton.UseVisualStyleBackColor = false;
            this.ApproveButton.Click += new System.EventHandler(this.ApproveButton_Click);
            //
            // SuspendButton
            //
            this.SuspendButton.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.SuspendButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SuspendButton.FlatAppearance.BorderSize = 0;
            this.SuspendButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SuspendButton.ForeColor = System.Drawing.Color.White;
            this.SuspendButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.SuspendButton.Name = "SuspendButton";
            this.SuspendButton.Size = new System.Drawing.Size(100, 34);
            this.SuspendButton.TabIndex = 1;
            this.SuspendButton.Text = "Suspend";
            this.SuspendButton.UseVisualStyleBackColor = false;
            this.SuspendButton.Click += new System.EventHandler(this.SuspendButton_Click);
            //
            // ReinstateButton
            //
            this.ReinstateButton.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.ReinstateButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ReinstateButton.FlatAppearance.BorderSize = 0;
            this.ReinstateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReinstateButton.ForeColor = System.Drawing.Color.White;
            this.ReinstateButton.Margin = new System.Windows.Forms.Padding(0);
            this.ReinstateButton.Name = "ReinstateButton";
            this.ReinstateButton.Size = new System.Drawing.Size(100, 34);
            this.ReinstateButton.TabIndex = 2;
            this.ReinstateButton.Text = "Reinstate";
            this.ReinstateButton.UseVisualStyleBackColor = false;
            this.ReinstateButton.Click += new System.EventHandler(this.ReinstateButton_Click);
            //
            // HistoryHeaderLabel
            //
            this.HistoryHeaderLabel.AutoSize = true;
            this.HistoryHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.HistoryHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.HistoryHeaderLabel.Margin = new System.Windows.Forms.Padding(3, 14, 3, 6);
            this.HistoryHeaderLabel.Name = "HistoryHeaderLabel";
            this.HistoryHeaderLabel.TabIndex = 8;
            this.HistoryHeaderLabel.Text = "Checkout History";
            //
            // HistoryGrid
            //
            this.HistoryGrid.AllowUserToAddRows = false;
            this.HistoryGrid.AllowUserToDeleteRows = false;
            this.HistoryGrid.AllowUserToResizeRows = false;
            this.HistoryGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.HistoryGrid.BackgroundColor = System.Drawing.Color.White;
            this.HistoryGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.HistoryGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.HistoryGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.HistoryCheckoutIdColumn,
            this.HistoryEquipmentColumn,
            this.HistoryCheckoutDateColumn,
            this.HistoryDueDateColumn,
            this.HistoryReturnedColumn,
            this.HistoryStatusColumn});
            this.HistoryGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HistoryGrid.MultiSelect = false;
            this.HistoryGrid.Name = "HistoryGrid";
            this.HistoryGrid.ReadOnly = true;
            this.HistoryGrid.RowHeadersVisible = false;
            this.HistoryGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.HistoryGrid.TabIndex = 9;
            //
            // HistoryCheckoutIdColumn
            //
            this.HistoryCheckoutIdColumn.FillWeight = 115F;
            this.HistoryCheckoutIdColumn.HeaderText = "Checkout ID";
            this.HistoryCheckoutIdColumn.Name = "HistoryCheckoutIdColumn";
            this.HistoryCheckoutIdColumn.ReadOnly = true;
            //
            // HistoryEquipmentColumn
            //
            this.HistoryEquipmentColumn.FillWeight = 108F;
            this.HistoryEquipmentColumn.HeaderText = "Equipment";
            this.HistoryEquipmentColumn.Name = "HistoryEquipmentColumn";
            this.HistoryEquipmentColumn.ReadOnly = true;
            //
            // HistoryCheckoutDateColumn
            //
            this.HistoryCheckoutDateColumn.FillWeight = 102F;
            this.HistoryCheckoutDateColumn.HeaderText = "Checked Out";
            this.HistoryCheckoutDateColumn.Name = "HistoryCheckoutDateColumn";
            this.HistoryCheckoutDateColumn.ReadOnly = true;
            //
            // HistoryDueDateColumn
            //
            this.HistoryDueDateColumn.FillWeight = 102F;
            this.HistoryDueDateColumn.HeaderText = "Due";
            this.HistoryDueDateColumn.Name = "HistoryDueDateColumn";
            this.HistoryDueDateColumn.ReadOnly = true;
            //
            // HistoryReturnedColumn
            //
            this.HistoryReturnedColumn.FillWeight = 92F;
            this.HistoryReturnedColumn.HeaderText = "Returned";
            this.HistoryReturnedColumn.Name = "HistoryReturnedColumn";
            this.HistoryReturnedColumn.ReadOnly = true;
            //
            // HistoryStatusColumn
            //
            this.HistoryStatusColumn.FillWeight = 95F;
            this.HistoryStatusColumn.HeaderText = "Status";
            this.HistoryStatusColumn.Name = "HistoryStatusColumn";
            this.HistoryStatusColumn.ReadOnly = true;
            //
            // ReasonErrorProvider
            //
            this.ReasonErrorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.ReasonErrorProvider.ContainerControl = this;
            //
            // BorrowerManagementView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.RootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "BorrowerManagementView";
            this.Size = new System.Drawing.Size(1080, 680);
            this.RootLayout.ResumeLayout(false);
            this.LeftLayout.ResumeLayout(false);
            this.LeftLayout.PerformLayout();
            this.SearchFlowPanel.ResumeLayout(false);
            this.SearchFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BorrowersGrid)).EndInit();
            this.ProfileCardPanel.ResumeLayout(false);
            this.ProfileLayout.ResumeLayout(false);
            this.ProfileLayout.PerformLayout();
            this.StandingLayout.ResumeLayout(false);
            this.LimitTilePanel.ResumeLayout(false);
            this.EligibilityTilePanel.ResumeLayout(false);
            this.OverdueTilePanel.ResumeLayout(false);
            this.DamageTilePanel.ResumeLayout(false);
            this.ReservationsTilePanel.ResumeLayout(false);
            this.CheckoutsTilePanel.ResumeLayout(false);
            this.SuspendButtonsFlowPanel.ResumeLayout(false);
            this.SuspendButtonsFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HistoryGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReasonErrorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel RootLayout;
        private System.Windows.Forms.TableLayoutPanel LeftLayout;
        private System.Windows.Forms.FlowLayoutPanel SearchFlowPanel;
        private System.Windows.Forms.Label SearchLabel;
        private System.Windows.Forms.TextBox SearchTextBox;
        private System.Windows.Forms.Label StatusFilterLabel;
        private System.Windows.Forms.ComboBox StatusFilterComboBox;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Button AddBorrowerButton;
        private System.Windows.Forms.Button EditBorrowerButton;
        private System.Windows.Forms.Button StatusHistoryButton;
        private System.Windows.Forms.Button ApproveButton;
        private System.Windows.Forms.ErrorProvider ReasonErrorProvider;
        private System.Windows.Forms.DataGridView BorrowersGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn BorrowerIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BorrowerNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DepartmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ContactColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BorrowerStatusColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ActiveCheckoutsColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn OverdueColumn;
        private System.Windows.Forms.Panel ProfileCardPanel;
        private System.Windows.Forms.TableLayoutPanel ProfileLayout;
        private System.Windows.Forms.Label ProfileHeaderLabel;
        private System.Windows.Forms.Label BorrowerNameLabel;
        private System.Windows.Forms.Label BorrowerMetaLabel;
        private System.Windows.Forms.TableLayoutPanel StandingLayout;
        private System.Windows.Forms.Panel LimitTilePanel;
        private System.Windows.Forms.Label LimitValueLabel;
        private System.Windows.Forms.Label LimitCaptionLabel;
        private System.Windows.Forms.Panel EligibilityTilePanel;
        private System.Windows.Forms.Label EligibilityValueLabel;
        private System.Windows.Forms.Label EligibilityCaptionLabel;
        private System.Windows.Forms.Panel OverdueTilePanel;
        private System.Windows.Forms.Label OverdueValueLabel;
        private System.Windows.Forms.Label OverdueCaptionLabel;
        private System.Windows.Forms.Panel DamageTilePanel;
        private System.Windows.Forms.Label DamageValueLabel;
        private System.Windows.Forms.Label DamageCaptionLabel;
        private System.Windows.Forms.Panel ReservationsTilePanel;
        private System.Windows.Forms.Label ReservationsValueLabel;
        private System.Windows.Forms.Label ReservationsCaptionLabel;
        private System.Windows.Forms.Panel CheckoutsTilePanel;
        private System.Windows.Forms.Label CheckoutsValueLabel;
        private System.Windows.Forms.Label CheckoutsCaptionLabel;
        private System.Windows.Forms.Label SuspendSectionLabel;
        private System.Windows.Forms.Label SuspendReasonLabel;
        private System.Windows.Forms.TextBox SuspendReasonTextBox;
        private System.Windows.Forms.FlowLayoutPanel SuspendButtonsFlowPanel;
        private System.Windows.Forms.Button SuspendButton;
        private System.Windows.Forms.Button ReinstateButton;
        private System.Windows.Forms.Label HistoryHeaderLabel;
        private System.Windows.Forms.DataGridView HistoryGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn HistoryCheckoutIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HistoryEquipmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HistoryCheckoutDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HistoryDueDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HistoryReturnedColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn HistoryStatusColumn;
    }
}
