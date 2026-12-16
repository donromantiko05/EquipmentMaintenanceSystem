namespace EquipCheckoutMaintenance_System
{
    partial class ReservationCheckoutView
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
            this.SearchFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.CategoryLabel = new System.Windows.Forms.Label();
            this.CategoryComboBox = new System.Windows.Forms.ComboBox();
            this.LocationLabel = new System.Windows.Forms.Label();
            this.LocationComboBox = new System.Windows.Forms.ComboBox();
            this.PickupFilterLabel = new System.Windows.Forms.Label();
            this.PickupFilterDatePicker = new System.Windows.Forms.DateTimePicker();
            this.ReturnFilterLabel = new System.Windows.Forms.Label();
            this.ReturnFilterDatePicker = new System.Windows.Forms.DateTimePicker();
            this.SearchAvailabilityButton = new System.Windows.Forms.Button();
            this.BodyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.AvailableCardPanel = new System.Windows.Forms.Panel();
            this.AvailableGrid = new System.Windows.Forms.DataGridView();
            this.AvailPickColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.AvailAssetTagColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AvailNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AvailCategoryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AvailLocationColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AvailConditionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AvailQuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AvailableHeaderLabel = new System.Windows.Forms.Label();
            this.LeftLayout = new System.Windows.Forms.TableLayoutPanel();
            this.ReservationsCardPanel = new System.Windows.Forms.Panel();
            this.ReservationsGrid = new System.Windows.Forms.DataGridView();
            this.ReservationNoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReservationBorrowerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReservationItemColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReservationQuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReservationPickupColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReservationReturnColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReservationStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ShowClosedCheckBox = new System.Windows.Forms.CheckBox();
            this.ReservationsHeaderLabel = new System.Windows.Forms.Label();
            this.CancelReservationButton = new System.Windows.Forms.Button();
            this.SlipButtonsFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.PrintSlipButton = new System.Windows.Forms.Button();
            this.ViewCheckoutsButton = new System.Windows.Forms.Button();
            this.RightScrollPanel = new System.Windows.Forms.Panel();
            this.RightLayout = new System.Windows.Forms.TableLayoutPanel();
            this.CheckoutCardPanel = new System.Windows.Forms.Panel();
            this.CheckoutFieldsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.BorrowerLabel = new System.Windows.Forms.Label();
            this.BorrowerComboBox = new System.Windows.Forms.ComboBox();
            this.ItemLabel = new System.Windows.Forms.Label();
            this.ItemTextBox = new System.Windows.Forms.TextBox();
            this.QuantityLabel = new System.Windows.Forms.Label();
            this.QuantityNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.PickupDateLabel = new System.Windows.Forms.Label();
            this.PickupDatePicker = new System.Windows.Forms.DateTimePicker();
            this.ReturnDateLabel = new System.Windows.Forms.Label();
            this.ReturnDatePicker = new System.Windows.Forms.DateTimePicker();
            this.IssuingStaffLabel = new System.Windows.Forms.Label();
            this.IssuingStaffTextBox = new System.Windows.Forms.TextBox();
            this.CheckoutConditionLabel = new System.Windows.Forms.Label();
            this.CheckoutConditionComboBox = new System.Windows.Forms.ComboBox();
            this.ActionButtonsFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.CreateReservationButton = new System.Windows.Forms.Button();
            this.ApproveButton = new System.Windows.Forms.Button();
            this.DeclineButton = new System.Windows.Forms.Button();
            this.ProcessCheckoutButton = new System.Windows.Forms.Button();
            this.CheckoutHeaderLabel = new System.Windows.Forms.Label();
            this.SlipCardPanel = new System.Windows.Forms.Panel();
            this.SlipPreviewPanel = new System.Windows.Forms.Panel();
            this.SlipPreviewLabel = new System.Windows.Forms.Label();
            this.SlipHeaderLabel = new System.Windows.Forms.Label();
            this.RootLayout.SuspendLayout();
            this.SearchFlowPanel.SuspendLayout();
            this.BodyLayout.SuspendLayout();
            this.AvailableCardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AvailableGrid)).BeginInit();
            this.LeftLayout.SuspendLayout();
            this.ReservationsCardPanel.SuspendLayout();
            this.SlipButtonsFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReservationsGrid)).BeginInit();
            this.RightScrollPanel.SuspendLayout();
            this.RightLayout.SuspendLayout();
            this.CheckoutCardPanel.SuspendLayout();
            this.CheckoutFieldsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityNumericUpDown)).BeginInit();
            this.ActionButtonsFlowPanel.SuspendLayout();
            this.SlipCardPanel.SuspendLayout();
            this.SlipPreviewPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // RootLayout
            //
            this.RootLayout.ColumnCount = 1;
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Controls.Add(this.SearchFlowPanel, 0, 0);
            this.RootLayout.Controls.Add(this.BodyLayout, 0, 1);
            this.RootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RootLayout.Name = "RootLayout";
            this.RootLayout.RowCount = 2;
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Size = new System.Drawing.Size(1080, 680);
            this.RootLayout.TabIndex = 0;
            //
            // SearchFlowPanel
            //
            this.SearchFlowPanel.AutoSize = true;
            this.SearchFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SearchFlowPanel.BackColor = System.Drawing.Color.White;
            this.SearchFlowPanel.Controls.Add(this.CategoryLabel);
            this.SearchFlowPanel.Controls.Add(this.CategoryComboBox);
            this.SearchFlowPanel.Controls.Add(this.LocationLabel);
            this.SearchFlowPanel.Controls.Add(this.LocationComboBox);
            this.SearchFlowPanel.Controls.Add(this.PickupFilterLabel);
            this.SearchFlowPanel.Controls.Add(this.PickupFilterDatePicker);
            this.SearchFlowPanel.Controls.Add(this.ReturnFilterLabel);
            this.SearchFlowPanel.Controls.Add(this.ReturnFilterDatePicker);
            this.SearchFlowPanel.Controls.Add(this.SearchAvailabilityButton);
            this.SearchFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SearchFlowPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.SearchFlowPanel.Name = "SearchFlowPanel";
            this.SearchFlowPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.SearchFlowPanel.TabIndex = 0;
            //
            // CategoryLabel
            //
            this.CategoryLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CategoryLabel.AutoSize = true;
            this.CategoryLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.CategoryLabel.Name = "CategoryLabel";
            this.CategoryLabel.TabIndex = 0;
            this.CategoryLabel.Text = "Category";
            //
            // CategoryComboBox
            //
            this.CategoryComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CategoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CategoryComboBox.FormattingEnabled = true;
            this.CategoryComboBox.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.CategoryComboBox.Name = "CategoryComboBox";
            this.CategoryComboBox.Size = new System.Drawing.Size(150, 25);
            this.CategoryComboBox.TabIndex = 1;
            //
            // LocationLabel
            //
            this.LocationLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LocationLabel.AutoSize = true;
            this.LocationLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.LocationLabel.Name = "LocationLabel";
            this.LocationLabel.TabIndex = 2;
            this.LocationLabel.Text = "Location";
            //
            // LocationComboBox
            //
            this.LocationComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LocationComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LocationComboBox.FormattingEnabled = true;
            this.LocationComboBox.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.LocationComboBox.Name = "LocationComboBox";
            this.LocationComboBox.Size = new System.Drawing.Size(150, 25);
            this.LocationComboBox.TabIndex = 3;
            //
            // PickupFilterLabel
            //
            this.PickupFilterLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PickupFilterLabel.AutoSize = true;
            this.PickupFilterLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.PickupFilterLabel.Name = "PickupFilterLabel";
            this.PickupFilterLabel.TabIndex = 4;
            this.PickupFilterLabel.Text = "Pickup Date";
            //
            // PickupFilterDatePicker
            //
            this.PickupFilterDatePicker.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PickupFilterDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.PickupFilterDatePicker.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.PickupFilterDatePicker.Name = "PickupFilterDatePicker";
            this.PickupFilterDatePicker.Size = new System.Drawing.Size(115, 25);
            this.PickupFilterDatePicker.TabIndex = 5;
            //
            // ReturnFilterLabel
            //
            this.ReturnFilterLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ReturnFilterLabel.AutoSize = true;
            this.ReturnFilterLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.ReturnFilterLabel.Name = "ReturnFilterLabel";
            this.ReturnFilterLabel.TabIndex = 6;
            this.ReturnFilterLabel.Text = "Return Date";
            //
            // ReturnFilterDatePicker
            //
            this.ReturnFilterDatePicker.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ReturnFilterDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.ReturnFilterDatePicker.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.ReturnFilterDatePicker.Name = "ReturnFilterDatePicker";
            this.ReturnFilterDatePicker.Size = new System.Drawing.Size(115, 25);
            this.ReturnFilterDatePicker.TabIndex = 7;
            //
            // SearchAvailabilityButton
            //
            this.SearchAvailabilityButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.SearchAvailabilityButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.SearchAvailabilityButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SearchAvailabilityButton.FlatAppearance.BorderSize = 0;
            this.SearchAvailabilityButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SearchAvailabilityButton.ForeColor = System.Drawing.Color.White;
            this.SearchAvailabilityButton.Name = "SearchAvailabilityButton";
            this.SearchAvailabilityButton.Size = new System.Drawing.Size(100, 32);
            this.SearchAvailabilityButton.TabIndex = 8;
            this.SearchAvailabilityButton.Text = "Search";
            this.SearchAvailabilityButton.UseVisualStyleBackColor = false;
            this.SearchAvailabilityButton.Click += new System.EventHandler(this.SearchAvailabilityButton_Click);
            //
            // BodyLayout
            //
            this.BodyLayout.ColumnCount = 2;
            this.BodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.BodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.BodyLayout.Controls.Add(this.LeftLayout, 0, 0);
            this.BodyLayout.Controls.Add(this.RightScrollPanel, 1, 0);
            this.BodyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BodyLayout.Margin = new System.Windows.Forms.Padding(0);
            this.BodyLayout.Name = "BodyLayout";
            this.BodyLayout.RowCount = 1;
            this.BodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.BodyLayout.TabIndex = 1;
            //
            // AvailableCardPanel
            //
            this.AvailableCardPanel.BackColor = System.Drawing.Color.White;
            this.AvailableCardPanel.Controls.Add(this.AvailableGrid);
            this.AvailableCardPanel.Controls.Add(this.AvailableHeaderLabel);
            this.AvailableCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AvailableCardPanel.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.AvailableCardPanel.Name = "AvailableCardPanel";
            this.AvailableCardPanel.Padding = new System.Windows.Forms.Padding(16);
            this.AvailableCardPanel.TabIndex = 0;
            //
            // AvailableGrid
            //
            this.AvailableGrid.AllowUserToAddRows = false;
            this.AvailableGrid.AllowUserToDeleteRows = false;
            this.AvailableGrid.AllowUserToResizeRows = false;
            this.AvailableGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.AvailableGrid.BackgroundColor = System.Drawing.Color.White;
            this.AvailableGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.AvailableGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.AvailableGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.AvailPickColumn,
            this.AvailAssetTagColumn,
            this.AvailNameColumn,
            this.AvailCategoryColumn,
            this.AvailLocationColumn,
            this.AvailConditionColumn,
            this.AvailQuantityColumn});
            this.AvailableGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AvailableGrid.MultiSelect = false;
            this.AvailableGrid.Name = "AvailableGrid";
            this.AvailableGrid.SelectionChanged += new System.EventHandler(this.AvailableGrid_SelectionChanged);
            this.AvailableGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.AvailableGrid_CellClick);
            this.AvailableGrid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AvailableGrid_KeyDown);
            this.AvailableGrid.ReadOnly = true;
            this.AvailableGrid.RowHeadersVisible = false;
            this.AvailableGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.AvailableGrid.TabIndex = 1;
            //
            // AvailPickColumn
            //
            this.AvailPickColumn.FillWeight = 52F;
            this.AvailPickColumn.HeaderText = "Pick";
            this.AvailPickColumn.Name = "AvailPickColumn";
            this.AvailPickColumn.ReadOnly = true;
            this.AvailPickColumn.Visible = false;
            //
            // AvailAssetTagColumn
            //
            this.AvailAssetTagColumn.FillWeight = 90F;
            this.AvailAssetTagColumn.HeaderText = "Asset Tag";
            this.AvailAssetTagColumn.Name = "AvailAssetTagColumn";
            this.AvailAssetTagColumn.ReadOnly = true;
            //
            // AvailNameColumn
            //
            this.AvailNameColumn.FillWeight = 150F;
            this.AvailNameColumn.HeaderText = "Name";
            this.AvailNameColumn.Name = "AvailNameColumn";
            this.AvailNameColumn.ReadOnly = true;
            //
            // AvailCategoryColumn
            //
            this.AvailCategoryColumn.FillWeight = 105F;
            this.AvailCategoryColumn.HeaderText = "Category";
            this.AvailCategoryColumn.Name = "AvailCategoryColumn";
            this.AvailCategoryColumn.ReadOnly = true;
            //
            // AvailLocationColumn
            //
            this.AvailLocationColumn.FillWeight = 105F;
            this.AvailLocationColumn.HeaderText = "Location";
            this.AvailLocationColumn.Name = "AvailLocationColumn";
            this.AvailLocationColumn.ReadOnly = true;
            //
            // AvailConditionColumn
            //
            this.AvailConditionColumn.FillWeight = 95F;
            this.AvailConditionColumn.HeaderText = "Condition";
            this.AvailConditionColumn.Name = "AvailConditionColumn";
            this.AvailConditionColumn.ReadOnly = true;
            //
            // AvailQuantityColumn
            //
            this.AvailQuantityColumn.FillWeight = 50F;
            this.AvailQuantityColumn.HeaderText = "Free";
            this.AvailQuantityColumn.Name = "AvailQuantityColumn";
            this.AvailQuantityColumn.ReadOnly = true;
            //
            // AvailableHeaderLabel
            //
            this.AvailableHeaderLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.AvailableHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.AvailableHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.AvailableHeaderLabel.Name = "AvailableHeaderLabel";
            this.AvailableHeaderLabel.Size = new System.Drawing.Size(500, 36);
            this.AvailableHeaderLabel.TabIndex = 0;
            this.AvailableHeaderLabel.Text = "Available Equipment";
            // 
            // LeftLayout
            // 
            this.LeftLayout.ColumnCount = 1;
            this.LeftLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.LeftLayout.Controls.Add(this.AvailableCardPanel, 0, 0);
            this.LeftLayout.Controls.Add(this.ReservationsCardPanel, 0, 1);
            this.LeftLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LeftLayout.Margin = new System.Windows.Forms.Padding(0);
            this.LeftLayout.Name = "LeftLayout";
            this.LeftLayout.RowCount = 2;
            this.LeftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.LeftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.LeftLayout.TabIndex = 0;
            //
            // ReservationsCardPanel
            //
            this.ReservationsCardPanel.BackColor = System.Drawing.Color.White;
            this.ReservationsCardPanel.Controls.Add(this.ReservationsGrid);
            this.ReservationsCardPanel.Controls.Add(this.ShowClosedCheckBox);
            this.ReservationsCardPanel.Controls.Add(this.ReservationsHeaderLabel);
            this.ReservationsCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReservationsCardPanel.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.ReservationsCardPanel.Name = "ReservationsCardPanel";
            this.ReservationsCardPanel.Padding = new System.Windows.Forms.Padding(16);
            this.ReservationsCardPanel.TabIndex = 1;
            //
            // ReservationsGrid
            //
            this.ReservationsGrid.AllowUserToAddRows = false;
            this.ReservationsGrid.AllowUserToDeleteRows = false;
            this.ReservationsGrid.AllowUserToResizeRows = false;
            this.ReservationsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ReservationsGrid.BackgroundColor = System.Drawing.Color.White;
            this.ReservationsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ReservationsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ReservationsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ReservationNoColumn,
            this.ReservationBorrowerColumn,
            this.ReservationItemColumn,
            this.ReservationQuantityColumn,
            this.ReservationPickupColumn,
            this.ReservationReturnColumn,
            this.ReservationStatusColumn});
            this.ReservationsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReservationsGrid.MultiSelect = false;
            this.ReservationsGrid.Name = "ReservationsGrid";
            this.ReservationsGrid.SelectionChanged += new System.EventHandler(this.ReservationsGrid_SelectionChanged);
            this.ReservationsGrid.ReadOnly = true;
            this.ReservationsGrid.RowHeadersVisible = false;
            this.ReservationsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ReservationsGrid.TabIndex = 1;
            // 
            // ReservationNoColumn
            // 
            this.ReservationNoColumn.FillWeight = 35F;
            this.ReservationNoColumn.HeaderText = "No.";
            this.ReservationNoColumn.Name = "ReservationNoColumn";
            this.ReservationNoColumn.ReadOnly = true;
            // 
            // ReservationBorrowerColumn
            // 
            this.ReservationBorrowerColumn.FillWeight = 85F;
            this.ReservationBorrowerColumn.HeaderText = "Borrower";
            this.ReservationBorrowerColumn.Name = "ReservationBorrowerColumn";
            this.ReservationBorrowerColumn.ReadOnly = true;
            // 
            // ReservationItemColumn
            // 
            this.ReservationItemColumn.FillWeight = 120F;
            this.ReservationItemColumn.HeaderText = "Equipment";
            this.ReservationItemColumn.Name = "ReservationItemColumn";
            this.ReservationItemColumn.ReadOnly = true;
            // 
            // ReservationQuantityColumn
            // 
            this.ReservationQuantityColumn.FillWeight = 35F;
            this.ReservationQuantityColumn.HeaderText = "Qty";
            this.ReservationQuantityColumn.Name = "ReservationQuantityColumn";
            this.ReservationQuantityColumn.ReadOnly = true;
            // 
            // ReservationPickupColumn
            // 
            this.ReservationPickupColumn.FillWeight = 68F;
            this.ReservationPickupColumn.HeaderText = "Pickup";
            this.ReservationPickupColumn.Name = "ReservationPickupColumn";
            this.ReservationPickupColumn.ReadOnly = true;
            // 
            // ReservationReturnColumn
            // 
            this.ReservationReturnColumn.FillWeight = 68F;
            this.ReservationReturnColumn.HeaderText = "Return";
            this.ReservationReturnColumn.Name = "ReservationReturnColumn";
            this.ReservationReturnColumn.ReadOnly = true;
            // 
            // ReservationStatusColumn
            // 
            this.ReservationStatusColumn.FillWeight = 85F;
            this.ReservationStatusColumn.HeaderText = "Status";
            this.ReservationStatusColumn.Name = "ReservationStatusColumn";
            this.ReservationStatusColumn.ReadOnly = true;
            // 
            // ShowClosedCheckBox
            // 
            this.ShowClosedCheckBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.ShowClosedCheckBox.Name = "ShowClosedCheckBox";
            this.ShowClosedCheckBox.Size = new System.Drawing.Size(500, 26);
            this.ShowClosedCheckBox.TabIndex = 1;
            this.ShowClosedCheckBox.Text = "Show declined, cancelled and fulfilled";
            this.ShowClosedCheckBox.UseVisualStyleBackColor = true;
            this.ShowClosedCheckBox.CheckedChanged += new System.EventHandler(this.ShowClosedCheckBox_CheckedChanged);
            //
            // ReservationsHeaderLabel
            //
            this.ReservationsHeaderLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.ReservationsHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.ReservationsHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ReservationsHeaderLabel.Name = "ReservationsHeaderLabel";
            this.ReservationsHeaderLabel.Size = new System.Drawing.Size(500, 36);
            this.ReservationsHeaderLabel.TabIndex = 0;
            this.ReservationsHeaderLabel.Text = "Reservations";
            //
            // RightScrollPanel
            //
            this.RightScrollPanel.AutoScroll = true;
            this.RightScrollPanel.AutoScrollMinSize = new System.Drawing.Size(0, 780);
            this.RightScrollPanel.Controls.Add(this.RightLayout);
            this.RightScrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RightScrollPanel.Margin = new System.Windows.Forms.Padding(0);
            this.RightScrollPanel.Name = "RightScrollPanel";
            this.RightScrollPanel.TabIndex = 1;
            //
            // RightLayout
            //
            this.RightLayout.ColumnCount = 1;
            this.RightLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RightLayout.Controls.Add(this.CheckoutCardPanel, 0, 0);
            this.RightLayout.Controls.Add(this.SlipCardPanel, 0, 1);
            this.RightLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RightLayout.Margin = new System.Windows.Forms.Padding(0);
            this.RightLayout.Name = "RightLayout";
            this.RightLayout.RowCount = 2;
            this.RightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 440F));
            this.RightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RightLayout.TabIndex = 1;
            //
            // CancelReservationButton
            //
            this.CancelReservationButton.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.CancelReservationButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CancelReservationButton.FlatAppearance.BorderSize = 0;
            this.CancelReservationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelReservationButton.ForeColor = System.Drawing.Color.White;
            this.CancelReservationButton.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.CancelReservationButton.Name = "CancelReservationButton";
            this.CancelReservationButton.Size = new System.Drawing.Size(150, 36);
            this.CancelReservationButton.TabIndex = 4;
            this.CancelReservationButton.Text = "Cancel Reservation";
            this.CancelReservationButton.UseVisualStyleBackColor = false;
            this.CancelReservationButton.Click += new System.EventHandler(this.CancelReservationButton_Click);
            //
            // PrintSlipButton
            //
            this.PrintSlipButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.PrintSlipButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PrintSlipButton.FlatAppearance.BorderSize = 0;
            this.PrintSlipButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PrintSlipButton.ForeColor = System.Drawing.Color.White;
            this.PrintSlipButton.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.PrintSlipButton.Name = "PrintSlipButton";
            this.PrintSlipButton.Size = new System.Drawing.Size(110, 36);
            this.PrintSlipButton.TabIndex = 0;
            this.PrintSlipButton.Text = "Print Slip";
            this.PrintSlipButton.UseVisualStyleBackColor = false;
            this.PrintSlipButton.Click += new System.EventHandler(this.PrintSlipButton_Click);
            //
            // ViewCheckoutsButton
            //
            this.ViewCheckoutsButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.ViewCheckoutsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ViewCheckoutsButton.FlatAppearance.BorderSize = 0;
            this.ViewCheckoutsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ViewCheckoutsButton.ForeColor = System.Drawing.Color.White;
            this.ViewCheckoutsButton.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.ViewCheckoutsButton.Name = "ViewCheckoutsButton";
            this.ViewCheckoutsButton.Size = new System.Drawing.Size(130, 36);
            this.ViewCheckoutsButton.TabIndex = 1;
            this.ViewCheckoutsButton.Text = "View Checkouts";
            this.ViewCheckoutsButton.UseVisualStyleBackColor = false;
            this.ViewCheckoutsButton.Click += new System.EventHandler(this.ViewCheckoutsButton_Click);
            // 
            // SlipButtonsFlowPanel
            // 
            this.SlipButtonsFlowPanel.Controls.Add(this.PrintSlipButton);
            this.SlipButtonsFlowPanel.Controls.Add(this.ViewCheckoutsButton);
            this.SlipButtonsFlowPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.SlipButtonsFlowPanel.Name = "SlipButtonsFlowPanel";
            this.SlipButtonsFlowPanel.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.SlipButtonsFlowPanel.Size = new System.Drawing.Size(440, 50);
            this.SlipButtonsFlowPanel.TabIndex = 2;
            //
            // CheckoutCardPanel
            //
            this.CheckoutCardPanel.BackColor = System.Drawing.Color.White;
            this.CheckoutCardPanel.Controls.Add(this.CheckoutFieldsLayout);
            this.CheckoutCardPanel.Controls.Add(this.CheckoutHeaderLabel);
            this.CheckoutCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CheckoutCardPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.CheckoutCardPanel.Name = "CheckoutCardPanel";
            this.CheckoutCardPanel.Padding = new System.Windows.Forms.Padding(16);
            this.CheckoutCardPanel.TabIndex = 0;
            //
            // CheckoutFieldsLayout
            //
            this.CheckoutFieldsLayout.ColumnCount = 2;
            this.CheckoutFieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.CheckoutFieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.CheckoutFieldsLayout.Controls.Add(this.BorrowerLabel, 0, 0);
            this.CheckoutFieldsLayout.Controls.Add(this.BorrowerComboBox, 1, 0);
            this.CheckoutFieldsLayout.Controls.Add(this.ItemLabel, 0, 1);
            this.CheckoutFieldsLayout.Controls.Add(this.ItemTextBox, 1, 1);
            this.CheckoutFieldsLayout.Controls.Add(this.QuantityLabel, 0, 2);
            this.CheckoutFieldsLayout.Controls.Add(this.QuantityNumericUpDown, 1, 2);
            this.CheckoutFieldsLayout.Controls.Add(this.PickupDateLabel, 0, 3);
            this.CheckoutFieldsLayout.Controls.Add(this.PickupDatePicker, 1, 3);
            this.CheckoutFieldsLayout.Controls.Add(this.ReturnDateLabel, 0, 4);
            this.CheckoutFieldsLayout.Controls.Add(this.ReturnDatePicker, 1, 4);
            this.CheckoutFieldsLayout.Controls.Add(this.IssuingStaffLabel, 0, 5);
            this.CheckoutFieldsLayout.Controls.Add(this.IssuingStaffTextBox, 1, 5);
            this.CheckoutFieldsLayout.Controls.Add(this.CheckoutConditionLabel, 0, 6);
            this.CheckoutFieldsLayout.Controls.Add(this.CheckoutConditionComboBox, 1, 6);
            this.CheckoutFieldsLayout.Controls.Add(this.ActionButtonsFlowPanel, 0, 7);
            this.CheckoutFieldsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CheckoutFieldsLayout.Name = "CheckoutFieldsLayout";
            this.CheckoutFieldsLayout.RowCount = 9;
            this.CheckoutFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.CheckoutFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.CheckoutFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.CheckoutFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.CheckoutFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.CheckoutFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.CheckoutFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.CheckoutFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.CheckoutFieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.CheckoutFieldsLayout.SetColumnSpan(this.ActionButtonsFlowPanel, 2);
            this.CheckoutFieldsLayout.TabIndex = 1;
            //
            // BorrowerLabel
            //
            this.BorrowerLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.BorrowerLabel.AutoSize = true;
            this.BorrowerLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.BorrowerLabel.Name = "BorrowerLabel";
            this.BorrowerLabel.TabIndex = 0;
            this.BorrowerLabel.Text = "Borrower";
            //
            // BorrowerComboBox
            //
            this.BorrowerComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.BorrowerComboBox.FormattingEnabled = true;
            this.BorrowerComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.BorrowerComboBox.Name = "BorrowerComboBox";
            this.BorrowerComboBox.TabIndex = 1;
            //
            // ItemLabel
            //
            this.ItemLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ItemLabel.AutoSize = true;
            this.ItemLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.ItemLabel.Name = "ItemLabel";
            this.ItemLabel.TabIndex = 2;
            this.ItemLabel.Text = "Equipment Item";
            //
            // ItemTextBox
            //
            this.ItemTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ItemTextBox.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ItemTextBox.Name = "ItemTextBox";
            this.ItemTextBox.ReadOnly = true;
            this.ItemTextBox.TabIndex = 3;
            //
            // QuantityLabel
            //
            this.QuantityLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.QuantityLabel.AutoSize = true;
            this.QuantityLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.QuantityLabel.Name = "QuantityLabel";
            this.QuantityLabel.TabIndex = 4;
            this.QuantityLabel.Text = "Quantity";
            //
            // QuantityNumericUpDown
            //
            this.QuantityNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.QuantityNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.QuantityNumericUpDown.Name = "QuantityNumericUpDown";
            this.QuantityNumericUpDown.Size = new System.Drawing.Size(100, 25);
            this.QuantityNumericUpDown.TabIndex = 5;
            this.QuantityNumericUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // PickupDateLabel
            //
            this.PickupDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PickupDateLabel.AutoSize = true;
            this.PickupDateLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.PickupDateLabel.Name = "PickupDateLabel";
            this.PickupDateLabel.TabIndex = 6;
            this.PickupDateLabel.Text = "Pickup Date";
            //
            // PickupDatePicker
            //
            this.PickupDatePicker.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PickupDatePicker.CustomFormat = "MMM dd, yyyy  hh:mm tt";
            this.PickupDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.PickupDatePicker.Name = "PickupDatePicker";
            this.PickupDatePicker.Size = new System.Drawing.Size(210, 25);
            this.PickupDatePicker.TabIndex = 7;
            //
            // ReturnDateLabel
            //
            this.ReturnDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ReturnDateLabel.AutoSize = true;
            this.ReturnDateLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.ReturnDateLabel.Name = "ReturnDateLabel";
            this.ReturnDateLabel.TabIndex = 8;
            this.ReturnDateLabel.Text = "Return Date";
            //
            // ReturnDatePicker
            //
            this.ReturnDatePicker.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ReturnDatePicker.CustomFormat = "MMM dd, yyyy  hh:mm tt";
            this.ReturnDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.ReturnDatePicker.Name = "ReturnDatePicker";
            this.ReturnDatePicker.Size = new System.Drawing.Size(210, 25);
            this.ReturnDatePicker.TabIndex = 9;
            //
            // IssuingStaffLabel
            //
            this.IssuingStaffLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.IssuingStaffLabel.AutoSize = true;
            this.IssuingStaffLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.IssuingStaffLabel.Name = "IssuingStaffLabel";
            this.IssuingStaffLabel.TabIndex = 10;
            this.IssuingStaffLabel.Text = "Issuing Staff";
            //
            // IssuingStaffTextBox
            //
            this.IssuingStaffTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.IssuingStaffTextBox.Name = "IssuingStaffTextBox";
            this.IssuingStaffTextBox.TabIndex = 11;
            //
            // CheckoutConditionLabel
            //
            this.CheckoutConditionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CheckoutConditionLabel.AutoSize = true;
            this.CheckoutConditionLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.CheckoutConditionLabel.Name = "CheckoutConditionLabel";
            this.CheckoutConditionLabel.TabIndex = 12;
            this.CheckoutConditionLabel.Text = "Checkout Condition";
            //
            // CheckoutConditionComboBox
            //
            this.CheckoutConditionComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CheckoutConditionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CheckoutConditionComboBox.FormattingEnabled = true;
            this.CheckoutConditionComboBox.Items.AddRange(new object[] {
            "Excellent",
            "Good",
            "Fair",
            "Poor"});
            this.CheckoutConditionComboBox.Name = "CheckoutConditionComboBox";
            this.CheckoutConditionComboBox.Size = new System.Drawing.Size(160, 25);
            this.CheckoutConditionComboBox.TabIndex = 13;
            //
            // ActionButtonsFlowPanel
            //
            this.ActionButtonsFlowPanel.AutoSize = true;
            this.ActionButtonsFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ActionButtonsFlowPanel.Controls.Add(this.CreateReservationButton);
            this.ActionButtonsFlowPanel.Controls.Add(this.ApproveButton);
            this.ActionButtonsFlowPanel.Controls.Add(this.DeclineButton);
            this.ActionButtonsFlowPanel.Controls.Add(this.ProcessCheckoutButton);
            this.ActionButtonsFlowPanel.Controls.Add(this.CancelReservationButton);
            this.ActionButtonsFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ActionButtonsFlowPanel.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.ActionButtonsFlowPanel.Name = "ActionButtonsFlowPanel";
            this.ActionButtonsFlowPanel.TabIndex = 14;
            //
            // CreateReservationButton
            //
            this.CreateReservationButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.CreateReservationButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CreateReservationButton.FlatAppearance.BorderSize = 0;
            this.CreateReservationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CreateReservationButton.ForeColor = System.Drawing.Color.White;
            this.CreateReservationButton.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.CreateReservationButton.Name = "CreateReservationButton";
            this.CreateReservationButton.Size = new System.Drawing.Size(140, 36);
            this.CreateReservationButton.TabIndex = 0;
            this.CreateReservationButton.Text = "Create Reservation";
            this.CreateReservationButton.UseVisualStyleBackColor = false;
            this.CreateReservationButton.Click += new System.EventHandler(this.CreateReservationButton_Click);
            //
            // ApproveButton
            //
            this.ApproveButton.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.ApproveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ApproveButton.FlatAppearance.BorderSize = 0;
            this.ApproveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ApproveButton.ForeColor = System.Drawing.Color.White;
            this.ApproveButton.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.ApproveButton.Name = "ApproveButton";
            this.ApproveButton.Size = new System.Drawing.Size(90, 36);
            this.ApproveButton.TabIndex = 1;
            this.ApproveButton.Text = "Approve";
            this.ApproveButton.UseVisualStyleBackColor = false;
            this.ApproveButton.Click += new System.EventHandler(this.ApproveButton_Click);
            //
            // DeclineButton
            //
            this.DeclineButton.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.DeclineButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DeclineButton.FlatAppearance.BorderSize = 0;
            this.DeclineButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeclineButton.ForeColor = System.Drawing.Color.White;
            this.DeclineButton.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.DeclineButton.Name = "DeclineButton";
            this.DeclineButton.Size = new System.Drawing.Size(90, 36);
            this.DeclineButton.TabIndex = 2;
            this.DeclineButton.Text = "Decline";
            this.DeclineButton.UseVisualStyleBackColor = false;
            this.DeclineButton.Click += new System.EventHandler(this.DeclineButton_Click);
            //
            // ProcessCheckoutButton
            //
            this.ProcessCheckoutButton.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.ProcessCheckoutButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ProcessCheckoutButton.FlatAppearance.BorderSize = 0;
            this.ProcessCheckoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ProcessCheckoutButton.ForeColor = System.Drawing.Color.White;
            this.ProcessCheckoutButton.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.ProcessCheckoutButton.Name = "ProcessCheckoutButton";
            this.ProcessCheckoutButton.Size = new System.Drawing.Size(140, 36);
            this.ProcessCheckoutButton.TabIndex = 3;
            this.ProcessCheckoutButton.Text = "Process Checkout";
            this.ProcessCheckoutButton.UseVisualStyleBackColor = false;
            this.ProcessCheckoutButton.Click += new System.EventHandler(this.ProcessCheckoutButton_Click);
            //
            // CheckoutHeaderLabel
            //
            this.CheckoutHeaderLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.CheckoutHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.CheckoutHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.CheckoutHeaderLabel.Name = "CheckoutHeaderLabel";
            this.CheckoutHeaderLabel.Size = new System.Drawing.Size(440, 36);
            this.CheckoutHeaderLabel.TabIndex = 0;
            this.CheckoutHeaderLabel.Text = "Reservation && Checkout";
            //
            // SlipCardPanel
            //
            this.SlipCardPanel.BackColor = System.Drawing.Color.White;
            this.SlipCardPanel.Controls.Add(this.SlipPreviewPanel);
            this.SlipCardPanel.Controls.Add(this.SlipHeaderLabel);
            this.SlipCardPanel.Controls.Add(this.SlipButtonsFlowPanel);
            this.SlipCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SlipCardPanel.Margin = new System.Windows.Forms.Padding(0);
            this.SlipCardPanel.Name = "SlipCardPanel";
            this.SlipCardPanel.Padding = new System.Windows.Forms.Padding(16);
            this.SlipCardPanel.TabIndex = 1;
            //
            // SlipPreviewPanel
            //
            this.SlipPreviewPanel.AutoScroll = true;
            this.SlipPreviewPanel.BackColor = System.Drawing.Color.FromArgb(254, 252, 232);
            this.SlipPreviewPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SlipPreviewPanel.Controls.Add(this.SlipPreviewLabel);
            this.SlipPreviewPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SlipPreviewPanel.Name = "SlipPreviewPanel";
            this.SlipPreviewPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.SlipPreviewPanel.TabIndex = 1;
            //
            // SlipPreviewLabel
            //
            this.SlipPreviewLabel.AutoSize = true;
            this.SlipPreviewLabel.Font = new System.Drawing.Font("Consolas", 9F);
            this.SlipPreviewLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.SlipPreviewLabel.Location = new System.Drawing.Point(12, 10);
            this.SlipPreviewLabel.Name = "SlipPreviewLabel";
            this.SlipPreviewLabel.TabIndex = 0;
            this.SlipPreviewLabel.UseMnemonic = false;
            //
            // SlipHeaderLabel
            //
            this.SlipHeaderLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.SlipHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.SlipHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.SlipHeaderLabel.Name = "SlipHeaderLabel";
            this.SlipHeaderLabel.Size = new System.Drawing.Size(440, 36);
            this.SlipHeaderLabel.TabIndex = 0;
            this.SlipHeaderLabel.Text = "Checkout Slip Preview";
            //
            // ReservationCheckoutView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.RootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "ReservationCheckoutView";
            this.Size = new System.Drawing.Size(1080, 720);
            this.RootLayout.ResumeLayout(false);
            this.RootLayout.PerformLayout();
            this.SearchFlowPanel.ResumeLayout(false);
            this.SearchFlowPanel.PerformLayout();
            this.BodyLayout.ResumeLayout(false);
            this.AvailableCardPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AvailableGrid)).EndInit();
            this.LeftLayout.ResumeLayout(false);
            this.ReservationsCardPanel.ResumeLayout(false);
            this.SlipButtonsFlowPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ReservationsGrid)).EndInit();
            this.RightScrollPanel.ResumeLayout(false);
            this.RightLayout.ResumeLayout(false);
            this.CheckoutCardPanel.ResumeLayout(false);
            this.CheckoutFieldsLayout.ResumeLayout(false);
            this.CheckoutFieldsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityNumericUpDown)).EndInit();
            this.ActionButtonsFlowPanel.ResumeLayout(false);
            this.ActionButtonsFlowPanel.PerformLayout();
            this.SlipCardPanel.ResumeLayout(false);
            this.SlipPreviewPanel.ResumeLayout(false);
            this.SlipPreviewPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel RootLayout;
        private System.Windows.Forms.FlowLayoutPanel SearchFlowPanel;
        private System.Windows.Forms.Label CategoryLabel;
        private System.Windows.Forms.ComboBox CategoryComboBox;
        private System.Windows.Forms.Label LocationLabel;
        private System.Windows.Forms.ComboBox LocationComboBox;
        private System.Windows.Forms.Label PickupFilterLabel;
        private System.Windows.Forms.DateTimePicker PickupFilterDatePicker;
        private System.Windows.Forms.Label ReturnFilterLabel;
        private System.Windows.Forms.DateTimePicker ReturnFilterDatePicker;
        private System.Windows.Forms.Button SearchAvailabilityButton;
        private System.Windows.Forms.TableLayoutPanel BodyLayout;
        private System.Windows.Forms.Panel AvailableCardPanel;
        private System.Windows.Forms.DataGridView AvailableGrid;
        private System.Windows.Forms.DataGridViewCheckBoxColumn AvailPickColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AvailAssetTagColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AvailNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AvailCategoryColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AvailLocationColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AvailConditionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AvailQuantityColumn;
        private System.Windows.Forms.Label AvailableHeaderLabel;
        private System.Windows.Forms.TableLayoutPanel LeftLayout;
        private System.Windows.Forms.Panel ReservationsCardPanel;
        private System.Windows.Forms.DataGridView ReservationsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReservationNoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReservationBorrowerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReservationItemColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReservationQuantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReservationPickupColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReservationReturnColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReservationStatusColumn;
        private System.Windows.Forms.CheckBox ShowClosedCheckBox;
        private System.Windows.Forms.Label ReservationsHeaderLabel;
        private System.Windows.Forms.Button CancelReservationButton;
        private System.Windows.Forms.FlowLayoutPanel SlipButtonsFlowPanel;
        private System.Windows.Forms.Button PrintSlipButton;
        private System.Windows.Forms.Button ViewCheckoutsButton;
        private System.Windows.Forms.Panel RightScrollPanel;
        private System.Windows.Forms.TableLayoutPanel RightLayout;
        private System.Windows.Forms.Panel CheckoutCardPanel;
        private System.Windows.Forms.TableLayoutPanel CheckoutFieldsLayout;
        private System.Windows.Forms.Label BorrowerLabel;
        private System.Windows.Forms.ComboBox BorrowerComboBox;
        private System.Windows.Forms.Label ItemLabel;
        private System.Windows.Forms.TextBox ItemTextBox;
        private System.Windows.Forms.Label QuantityLabel;
        private System.Windows.Forms.NumericUpDown QuantityNumericUpDown;
        private System.Windows.Forms.Label PickupDateLabel;
        private System.Windows.Forms.DateTimePicker PickupDatePicker;
        private System.Windows.Forms.Label ReturnDateLabel;
        private System.Windows.Forms.DateTimePicker ReturnDatePicker;
        private System.Windows.Forms.Label IssuingStaffLabel;
        private System.Windows.Forms.TextBox IssuingStaffTextBox;
        private System.Windows.Forms.Label CheckoutConditionLabel;
        private System.Windows.Forms.ComboBox CheckoutConditionComboBox;
        private System.Windows.Forms.FlowLayoutPanel ActionButtonsFlowPanel;
        private System.Windows.Forms.Button CreateReservationButton;
        private System.Windows.Forms.Button ApproveButton;
        private System.Windows.Forms.Button DeclineButton;
        private System.Windows.Forms.Button ProcessCheckoutButton;
        private System.Windows.Forms.Label CheckoutHeaderLabel;
        private System.Windows.Forms.Panel SlipCardPanel;
        private System.Windows.Forms.Panel SlipPreviewPanel;
        private System.Windows.Forms.Label SlipPreviewLabel;
        private System.Windows.Forms.Label SlipHeaderLabel;
    }
}
