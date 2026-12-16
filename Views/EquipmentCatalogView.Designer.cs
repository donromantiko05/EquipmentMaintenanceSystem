namespace EquipCheckoutMaintenance_System
{
    partial class EquipmentCatalogView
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
            this.FilterFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SearchLabel = new System.Windows.Forms.Label();
            this.SearchTextBox = new System.Windows.Forms.TextBox();
            this.CategoryLabel = new System.Windows.Forms.Label();
            this.CategoryComboBox = new System.Windows.Forms.ComboBox();
            this.LocationLabel = new System.Windows.Forms.Label();
            this.LocationComboBox = new System.Windows.Forms.ComboBox();
            this.StatusLabel = new System.Windows.Forms.Label();
            this.StatusComboBox = new System.Windows.Forms.ComboBox();
            this.ClearFiltersButton = new System.Windows.Forms.Button();
            this.ToolbarFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.AddEquipmentButton = new System.Windows.Forms.Button();
            this.EditSelectedButton = new System.Windows.Forms.Button();
            this.StockAdjustmentButton = new System.Windows.Forms.Button();
            this.RetireButton = new System.Windows.Forms.Button();
            this.HistoryButton = new System.Windows.Forms.Button();
            this.ListsButton = new System.Windows.Forms.Button();
            this.AccessoriesButton = new System.Windows.Forms.Button();
            this.EquipmentGrid = new System.Windows.Forms.DataGridView();
            this.AssetTagColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CategoryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BrandModelColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SerialNoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LocationColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConditionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RootLayout.SuspendLayout();
            this.FilterFlowPanel.SuspendLayout();
            this.ToolbarFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.EquipmentGrid)).BeginInit();
            this.SuspendLayout();
            //
            // RootLayout
            //
            this.RootLayout.ColumnCount = 1;
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Controls.Add(this.FilterFlowPanel, 0, 0);
            this.RootLayout.Controls.Add(this.ToolbarFlowPanel, 0, 1);
            this.RootLayout.Controls.Add(this.EquipmentGrid, 0, 2);
            this.RootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RootLayout.Location = new System.Drawing.Point(0, 0);
            this.RootLayout.Name = "RootLayout";
            this.RootLayout.RowCount = 3;
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Size = new System.Drawing.Size(1080, 680);
            this.RootLayout.TabIndex = 0;
            //
            // FilterFlowPanel
            //
            this.FilterFlowPanel.AutoSize = true;
            this.FilterFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.FilterFlowPanel.BackColor = System.Drawing.Color.White;
            this.FilterFlowPanel.Controls.Add(this.SearchLabel);
            this.FilterFlowPanel.Controls.Add(this.SearchTextBox);
            this.FilterFlowPanel.Controls.Add(this.CategoryLabel);
            this.FilterFlowPanel.Controls.Add(this.CategoryComboBox);
            this.FilterFlowPanel.Controls.Add(this.LocationLabel);
            this.FilterFlowPanel.Controls.Add(this.LocationComboBox);
            this.FilterFlowPanel.Controls.Add(this.StatusLabel);
            this.FilterFlowPanel.Controls.Add(this.StatusComboBox);
            this.FilterFlowPanel.Controls.Add(this.ClearFiltersButton);
            this.FilterFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FilterFlowPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.FilterFlowPanel.Name = "FilterFlowPanel";
            this.FilterFlowPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.FilterFlowPanel.TabIndex = 0;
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
            this.SearchTextBox.TextChanged += new System.EventHandler(this.Filter_Changed);
            this.SearchTextBox.Size = new System.Drawing.Size(190, 25);
            this.SearchTextBox.TabIndex = 1;
            //
            // CategoryLabel
            //
            this.CategoryLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CategoryLabel.AutoSize = true;
            this.CategoryLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.CategoryLabel.Name = "CategoryLabel";
            this.CategoryLabel.TabIndex = 2;
            this.CategoryLabel.Text = "Category";
            //
            // CategoryComboBox
            //
            this.CategoryComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CategoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CategoryComboBox.FormattingEnabled = true;
            this.CategoryComboBox.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.CategoryComboBox.Name = "CategoryComboBox";
            this.CategoryComboBox.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            this.CategoryComboBox.Size = new System.Drawing.Size(155, 25);
            this.CategoryComboBox.TabIndex = 3;
            //
            // LocationLabel
            //
            this.LocationLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LocationLabel.AutoSize = true;
            this.LocationLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.LocationLabel.Name = "LocationLabel";
            this.LocationLabel.TabIndex = 4;
            this.LocationLabel.Text = "Location";
            //
            // LocationComboBox
            //
            this.LocationComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LocationComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LocationComboBox.FormattingEnabled = true;
            this.LocationComboBox.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.LocationComboBox.Name = "LocationComboBox";
            this.LocationComboBox.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            this.LocationComboBox.Size = new System.Drawing.Size(155, 25);
            this.LocationComboBox.TabIndex = 5;
            //
            // StatusLabel
            //
            this.StatusLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StatusLabel.AutoSize = true;
            this.StatusLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.TabIndex = 6;
            this.StatusLabel.Text = "Status";
            //
            // StatusComboBox
            //
            this.StatusComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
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
            this.StatusComboBox.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.StatusComboBox.Name = "StatusComboBox";
            this.StatusComboBox.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            this.StatusComboBox.Size = new System.Drawing.Size(135, 25);
            this.StatusComboBox.TabIndex = 7;
            //
            // ClearFiltersButton
            //
            this.ClearFiltersButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ClearFiltersButton.BackColor = System.Drawing.Color.White;
            this.ClearFiltersButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ClearFiltersButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.ClearFiltersButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClearFiltersButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ClearFiltersButton.Name = "ClearFiltersButton";
            this.ClearFiltersButton.Size = new System.Drawing.Size(110, 32);
            this.ClearFiltersButton.TabIndex = 8;
            this.ClearFiltersButton.Text = "Clear Filters";
            this.ClearFiltersButton.UseVisualStyleBackColor = false;
            this.ClearFiltersButton.Click += new System.EventHandler(this.ClearFiltersButton_Click);
            //
            // ToolbarFlowPanel
            //
            this.ToolbarFlowPanel.AutoSize = true;
            this.ToolbarFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ToolbarFlowPanel.Controls.Add(this.AddEquipmentButton);
            this.ToolbarFlowPanel.Controls.Add(this.EditSelectedButton);
            this.ToolbarFlowPanel.Controls.Add(this.StockAdjustmentButton);
            this.ToolbarFlowPanel.Controls.Add(this.RetireButton);
            this.ToolbarFlowPanel.Controls.Add(this.HistoryButton);
            this.ToolbarFlowPanel.Controls.Add(this.AccessoriesButton);
            this.ToolbarFlowPanel.Controls.Add(this.ListsButton);
            this.ToolbarFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ToolbarFlowPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.ToolbarFlowPanel.Name = "ToolbarFlowPanel";
            this.ToolbarFlowPanel.TabIndex = 1;
            //
            // AddEquipmentButton
            //
            this.AddEquipmentButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.AddEquipmentButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddEquipmentButton.FlatAppearance.BorderSize = 0;
            this.AddEquipmentButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddEquipmentButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.AddEquipmentButton.ForeColor = System.Drawing.Color.White;
            this.AddEquipmentButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.AddEquipmentButton.Name = "AddEquipmentButton";
            this.AddEquipmentButton.Size = new System.Drawing.Size(150, 36);
            this.AddEquipmentButton.TabIndex = 0;
            this.AddEquipmentButton.Text = "+ Add Equipment";
            this.AddEquipmentButton.UseVisualStyleBackColor = false;
            this.AddEquipmentButton.Click += new System.EventHandler(this.AddEquipmentButton_Click);
            //
            // EditSelectedButton
            //
            this.EditSelectedButton.BackColor = System.Drawing.Color.White;
            this.EditSelectedButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.EditSelectedButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.EditSelectedButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EditSelectedButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.EditSelectedButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.EditSelectedButton.Name = "EditSelectedButton";
            this.EditSelectedButton.Size = new System.Drawing.Size(130, 36);
            this.EditSelectedButton.TabIndex = 1;
            this.EditSelectedButton.Text = "Edit Selected";
            this.EditSelectedButton.UseVisualStyleBackColor = false;
            this.EditSelectedButton.Click += new System.EventHandler(this.EditSelectedButton_Click);
            //
            // StockAdjustmentButton
            //
            this.StockAdjustmentButton.BackColor = System.Drawing.Color.White;
            this.StockAdjustmentButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StockAdjustmentButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.StockAdjustmentButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StockAdjustmentButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.StockAdjustmentButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.StockAdjustmentButton.Name = "StockAdjustmentButton";
            this.StockAdjustmentButton.Size = new System.Drawing.Size(150, 36);
            this.StockAdjustmentButton.TabIndex = 2;
            this.StockAdjustmentButton.Text = "Stock Adjustment";
            this.StockAdjustmentButton.UseVisualStyleBackColor = false;
            this.StockAdjustmentButton.Click += new System.EventHandler(this.StockAdjustmentButton_Click);
            //
            // RetireButton
            //
            this.RetireButton.BackColor = System.Drawing.Color.White;
            this.RetireButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RetireButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(252, 165, 165);
            this.RetireButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RetireButton.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.RetireButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.RetireButton.Name = "RetireButton";
            this.RetireButton.Size = new System.Drawing.Size(110, 36);
            this.RetireButton.TabIndex = 3;
            this.RetireButton.Text = "Retire";
            this.RetireButton.UseVisualStyleBackColor = false;
            this.RetireButton.Click += new System.EventHandler(this.RetireButton_Click);
            //
            // HistoryButton
            //
            this.HistoryButton.BackColor = System.Drawing.Color.White;
            this.HistoryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HistoryButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.HistoryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HistoryButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.HistoryButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.HistoryButton.Name = "HistoryButton";
            this.HistoryButton.Size = new System.Drawing.Size(120, 36);
            this.HistoryButton.TabIndex = 4;
            this.HistoryButton.Text = "View History";
            this.HistoryButton.UseVisualStyleBackColor = false;
            this.HistoryButton.Click += new System.EventHandler(this.HistoryButton_Click);
            //
            // ListsButton
            //
            this.ListsButton.BackColor = System.Drawing.Color.White;
            this.ListsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ListsButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.ListsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ListsButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ListsButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.ListsButton.Name = "ListsButton";
            this.ListsButton.Size = new System.Drawing.Size(180, 36);
            this.ListsButton.TabIndex = 5;
            this.ListsButton.Text = "Categories && Locations";
            this.ListsButton.UseVisualStyleBackColor = false;
            this.ListsButton.Click += new System.EventHandler(this.ListsButton_Click);
            //
            // AccessoriesButton
            //
            this.AccessoriesButton.BackColor = System.Drawing.Color.White;
            this.AccessoriesButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AccessoriesButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.AccessoriesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AccessoriesButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.AccessoriesButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.AccessoriesButton.Name = "AccessoriesButton";
            this.AccessoriesButton.Size = new System.Drawing.Size(120, 36);
            this.AccessoriesButton.TabIndex = 6;
            this.AccessoriesButton.Text = "Accessories";
            this.AccessoriesButton.UseVisualStyleBackColor = false;
            this.AccessoriesButton.Click += new System.EventHandler(this.AccessoriesButton_Click);
            //
            // EquipmentGrid
            //
            this.EquipmentGrid.AllowUserToAddRows = false;
            this.EquipmentGrid.AllowUserToDeleteRows = false;
            this.EquipmentGrid.AllowUserToResizeRows = false;
            this.EquipmentGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.EquipmentGrid.BackgroundColor = System.Drawing.Color.White;
            this.EquipmentGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.EquipmentGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.EquipmentGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.AssetTagColumn,
            this.NameColumn,
            this.CategoryColumn,
            this.BrandModelColumn,
            this.SerialNoColumn,
            this.LocationColumn,
            this.QuantityColumn,
            this.ConditionColumn,
            this.StatusColumn});
            this.EquipmentGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EquipmentGrid.Margin = new System.Windows.Forms.Padding(0);
            this.EquipmentGrid.MultiSelect = false;
            this.EquipmentGrid.Name = "EquipmentGrid";
            this.EquipmentGrid.ReadOnly = true;
            this.EquipmentGrid.RowHeadersVisible = false;
            this.EquipmentGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.EquipmentGrid.SelectionChanged += new System.EventHandler(this.EquipmentGrid_SelectionChanged);
            this.EquipmentGrid.TabIndex = 2;
            //
            // AssetTagColumn
            //
            this.AssetTagColumn.FillWeight = 70F;
            this.AssetTagColumn.HeaderText = "Asset Tag";
            this.AssetTagColumn.Name = "AssetTagColumn";
            this.AssetTagColumn.ReadOnly = true;
            //
            // NameColumn
            //
            this.NameColumn.FillWeight = 160F;
            this.NameColumn.HeaderText = "Name";
            this.NameColumn.Name = "NameColumn";
            this.NameColumn.ReadOnly = true;
            //
            // CategoryColumn
            //
            this.CategoryColumn.FillWeight = 120F;
            this.CategoryColumn.HeaderText = "Category";
            this.CategoryColumn.Name = "CategoryColumn";
            this.CategoryColumn.ReadOnly = true;
            //
            // BrandModelColumn
            //
            this.BrandModelColumn.FillWeight = 110F;
            this.BrandModelColumn.HeaderText = "Brand / Model";
            this.BrandModelColumn.Name = "BrandModelColumn";
            this.BrandModelColumn.ReadOnly = true;
            //
            // SerialNoColumn
            //
            this.SerialNoColumn.FillWeight = 95F;
            this.SerialNoColumn.HeaderText = "Serial No.";
            this.SerialNoColumn.Name = "SerialNoColumn";
            this.SerialNoColumn.ReadOnly = true;
            //
            // LocationColumn
            //
            this.LocationColumn.FillWeight = 115F;
            this.LocationColumn.HeaderText = "Location";
            this.LocationColumn.Name = "LocationColumn";
            this.LocationColumn.ReadOnly = true;
            // 
            // QuantityColumn
            // 
            this.QuantityColumn.FillWeight = 45F;
            this.QuantityColumn.HeaderText = "Qty";
            this.QuantityColumn.Name = "QuantityColumn";
            this.QuantityColumn.ReadOnly = true;
            //
            // ConditionColumn
            //
            this.ConditionColumn.FillWeight = 80F;
            this.ConditionColumn.HeaderText = "Condition";
            this.ConditionColumn.Name = "ConditionColumn";
            this.ConditionColumn.ReadOnly = true;
            //
            // StatusColumn
            //
            this.StatusColumn.FillWeight = 110F;
            this.StatusColumn.HeaderText = "Status";
            this.StatusColumn.Name = "StatusColumn";
            this.StatusColumn.ReadOnly = true;
            //
            // EquipmentCatalogView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.RootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "EquipmentCatalogView";
            this.Size = new System.Drawing.Size(1080, 680);
            this.RootLayout.ResumeLayout(false);
            this.RootLayout.PerformLayout();
            this.FilterFlowPanel.ResumeLayout(false);
            this.FilterFlowPanel.PerformLayout();
            this.ToolbarFlowPanel.ResumeLayout(false);
            this.ToolbarFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.EquipmentGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel RootLayout;
        private System.Windows.Forms.FlowLayoutPanel FilterFlowPanel;
        private System.Windows.Forms.Label SearchLabel;
        private System.Windows.Forms.TextBox SearchTextBox;
        private System.Windows.Forms.Label CategoryLabel;
        private System.Windows.Forms.ComboBox CategoryComboBox;
        private System.Windows.Forms.Label LocationLabel;
        private System.Windows.Forms.ComboBox LocationComboBox;
        private System.Windows.Forms.Label StatusLabel;
        private System.Windows.Forms.ComboBox StatusComboBox;
        private System.Windows.Forms.Button ClearFiltersButton;
        private System.Windows.Forms.FlowLayoutPanel ToolbarFlowPanel;
        private System.Windows.Forms.Button AddEquipmentButton;
        private System.Windows.Forms.Button EditSelectedButton;
        private System.Windows.Forms.Button StockAdjustmentButton;
        private System.Windows.Forms.Button RetireButton;
        private System.Windows.Forms.Button HistoryButton;
        private System.Windows.Forms.Button ListsButton;
        private System.Windows.Forms.Button AccessoriesButton;
        private System.Windows.Forms.DataGridView EquipmentGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn AssetTagColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn CategoryColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BrandModelColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn SerialNoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn LocationColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConditionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StatusColumn;
    }
}
