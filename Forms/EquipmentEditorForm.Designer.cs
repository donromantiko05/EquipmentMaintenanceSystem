namespace EquipCheckoutMaintenance_System
{
    partial class EquipmentEditorForm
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
            this.HeaderSubtitleLabel = new System.Windows.Forms.Label();
            this.HeaderTitleLabel = new System.Windows.Forms.Label();
            this.HeaderDividerPanel = new System.Windows.Forms.Panel();
            this.ButtonBarPanel = new System.Windows.Forms.Panel();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SaveButton = new System.Windows.Forms.Button();
            this.CancelDialogButton = new System.Windows.Forms.Button();
            this.BodyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.FieldsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.AssetTagLabel = new System.Windows.Forms.Label();
            this.AssetTagTextBox = new System.Windows.Forms.TextBox();
            this.NameLabel = new System.Windows.Forms.Label();
            this.NameTextBox = new System.Windows.Forms.TextBox();
            this.CategoryLabel = new System.Windows.Forms.Label();
            this.CategoryComboBox = new System.Windows.Forms.ComboBox();
            this.StorageLocationLabel = new System.Windows.Forms.Label();
            this.StorageLocationComboBox = new System.Windows.Forms.ComboBox();
            this.BrandLabel = new System.Windows.Forms.Label();
            this.BrandTextBox = new System.Windows.Forms.TextBox();
            this.ModelLabel = new System.Windows.Forms.Label();
            this.ModelTextBox = new System.Windows.Forms.TextBox();
            this.SerialNumberLabel = new System.Windows.Forms.Label();
            this.SerialNumberTextBox = new System.Windows.Forms.TextBox();
            this.QuantityLabel = new System.Windows.Forms.Label();
            this.QuantityNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.PurchaseDateLabel = new System.Windows.Forms.Label();
            this.PurchaseDatePicker = new System.Windows.Forms.DateTimePicker();
            this.CostLabel = new System.Windows.Forms.Label();
            this.CostNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.WarrantyExpiryLabel = new System.Windows.Forms.Label();
            this.WarrantyExpiryPicker = new System.Windows.Forms.DateTimePicker();
            this.ConditionLabel = new System.Windows.Forms.Label();
            this.ConditionComboBox = new System.Windows.Forms.ComboBox();
            this.StatusLabel = new System.Windows.Forms.Label();
            this.StatusComboBox = new System.Windows.Forms.ComboBox();
            this.DescriptionLabel = new System.Windows.Forms.Label();
            this.DescriptionTextBox = new System.Windows.Forms.TextBox();
            this.PhotoLayout = new System.Windows.Forms.TableLayoutPanel();
            this.PhotoLabel = new System.Windows.Forms.Label();
            this.PhotoPictureBox = new System.Windows.Forms.PictureBox();
            this.BrowsePhotoButton = new System.Windows.Forms.Button();
            this.PhotoHintLabel = new System.Windows.Forms.Label();
            this.HeaderPanel.SuspendLayout();
            this.ButtonBarPanel.SuspendLayout();
            this.ButtonFlowPanel.SuspendLayout();
            this.BodyLayout.SuspendLayout();
            this.FieldsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CostNumericUpDown)).BeginInit();
            this.PhotoLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PhotoPictureBox)).BeginInit();
            this.SuspendLayout();
            //
            // HeaderPanel
            //
            this.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.HeaderPanel.Controls.Add(this.HeaderSubtitleLabel);
            this.HeaderPanel.Controls.Add(this.HeaderTitleLabel);
            this.HeaderPanel.Controls.Add(this.HeaderDividerPanel);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.HeaderPanel.Size = new System.Drawing.Size(940, 76);
            this.HeaderPanel.TabIndex = 2;
            //
            // HeaderSubtitleLabel
            //
            this.HeaderSubtitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.HeaderSubtitleLabel.Name = "HeaderSubtitleLabel";
            this.HeaderSubtitleLabel.Size = new System.Drawing.Size(892, 24);
            this.HeaderSubtitleLabel.TabIndex = 1;
            this.HeaderSubtitleLabel.Text = "Enter the asset\'s details, specifications, and storage information.";
            //
            // HeaderTitleLabel
            //
            this.HeaderTitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderTitleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.HeaderTitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.HeaderTitleLabel.Name = "HeaderTitleLabel";
            this.HeaderTitleLabel.Size = new System.Drawing.Size(892, 44);
            this.HeaderTitleLabel.TabIndex = 0;
            this.HeaderTitleLabel.Text = "Add Equipment";
            this.HeaderTitleLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // HeaderDividerPanel
            //
            this.HeaderDividerPanel.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.HeaderDividerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.HeaderDividerPanel.Name = "HeaderDividerPanel";
            this.HeaderDividerPanel.Size = new System.Drawing.Size(892, 1);
            this.HeaderDividerPanel.TabIndex = 2;
            //
            // ButtonBarPanel
            //
            this.ButtonBarPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ButtonBarPanel.Controls.Add(this.ButtonFlowPanel);
            this.ButtonBarPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonBarPanel.Name = "ButtonBarPanel";
            this.ButtonBarPanel.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
            this.ButtonBarPanel.Size = new System.Drawing.Size(940, 64);
            this.ButtonBarPanel.TabIndex = 1;
            //
            // ButtonFlowPanel
            //
            this.ButtonFlowPanel.Controls.Add(this.SaveButton);
            this.ButtonFlowPanel.Controls.Add(this.CancelDialogButton);
            this.ButtonFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ButtonFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.ButtonFlowPanel.Name = "ButtonFlowPanel";
            this.ButtonFlowPanel.TabIndex = 0;
            //
            // SaveButton
            //
            this.SaveButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.SaveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SaveButton.FlatAppearance.BorderSize = 0;
            this.SaveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.SaveButton.ForeColor = System.Drawing.Color.White;
            this.SaveButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(140, 38);
            this.SaveButton.TabIndex = 0;
            this.SaveButton.Text = "Save Equipment";
            this.SaveButton.UseVisualStyleBackColor = false;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            //
            // CancelDialogButton
            //
            this.CancelDialogButton.BackColor = System.Drawing.Color.White;
            this.CancelDialogButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CancelDialogButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelDialogButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.CancelDialogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelDialogButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.CancelDialogButton.Margin = new System.Windows.Forms.Padding(0);
            this.CancelDialogButton.Name = "CancelDialogButton";
            this.CancelDialogButton.Size = new System.Drawing.Size(110, 38);
            this.CancelDialogButton.TabIndex = 1;
            this.CancelDialogButton.Text = "Cancel";
            this.CancelDialogButton.UseVisualStyleBackColor = false;
            //
            // BodyLayout
            //
            this.BodyLayout.ColumnCount = 2;
            this.BodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.BodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.BodyLayout.Controls.Add(this.FieldsLayout, 0, 0);
            this.BodyLayout.Controls.Add(this.PhotoLayout, 1, 0);
            this.BodyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BodyLayout.Name = "BodyLayout";
            this.BodyLayout.Padding = new System.Windows.Forms.Padding(21, 16, 21, 8);
            this.BodyLayout.RowCount = 1;
            this.BodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.BodyLayout.TabIndex = 0;
            //
            // FieldsLayout
            //
            this.FieldsLayout.ColumnCount = 4;
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.FieldsLayout.Controls.Add(this.AssetTagLabel, 0, 0);
            this.FieldsLayout.Controls.Add(this.AssetTagTextBox, 1, 0);
            this.FieldsLayout.Controls.Add(this.NameLabel, 2, 0);
            this.FieldsLayout.Controls.Add(this.NameTextBox, 3, 0);
            this.FieldsLayout.Controls.Add(this.CategoryLabel, 0, 1);
            this.FieldsLayout.Controls.Add(this.CategoryComboBox, 1, 1);
            this.FieldsLayout.Controls.Add(this.StorageLocationLabel, 2, 1);
            this.FieldsLayout.Controls.Add(this.StorageLocationComboBox, 3, 1);
            this.FieldsLayout.Controls.Add(this.BrandLabel, 0, 2);
            this.FieldsLayout.Controls.Add(this.BrandTextBox, 1, 2);
            this.FieldsLayout.Controls.Add(this.ModelLabel, 2, 2);
            this.FieldsLayout.Controls.Add(this.ModelTextBox, 3, 2);
            this.FieldsLayout.Controls.Add(this.SerialNumberLabel, 0, 3);
            this.FieldsLayout.Controls.Add(this.SerialNumberTextBox, 1, 3);
            this.FieldsLayout.Controls.Add(this.QuantityLabel, 2, 3);
            this.FieldsLayout.Controls.Add(this.QuantityNumericUpDown, 3, 3);
            this.FieldsLayout.Controls.Add(this.PurchaseDateLabel, 0, 4);
            this.FieldsLayout.Controls.Add(this.PurchaseDatePicker, 1, 4);
            this.FieldsLayout.Controls.Add(this.CostLabel, 2, 4);
            this.FieldsLayout.Controls.Add(this.CostNumericUpDown, 3, 4);
            this.FieldsLayout.Controls.Add(this.WarrantyExpiryLabel, 0, 5);
            this.FieldsLayout.Controls.Add(this.WarrantyExpiryPicker, 1, 5);
            this.FieldsLayout.Controls.Add(this.ConditionLabel, 2, 5);
            this.FieldsLayout.Controls.Add(this.ConditionComboBox, 3, 5);
            this.FieldsLayout.Controls.Add(this.StatusLabel, 0, 6);
            this.FieldsLayout.Controls.Add(this.StatusComboBox, 1, 6);
            this.FieldsLayout.Controls.Add(this.DescriptionLabel, 0, 7);
            this.FieldsLayout.Controls.Add(this.DescriptionTextBox, 1, 7);
            this.FieldsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FieldsLayout.Margin = new System.Windows.Forms.Padding(0);
            this.FieldsLayout.Name = "FieldsLayout";
            this.FieldsLayout.RowCount = 8;
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FieldsLayout.SetColumnSpan(this.DescriptionTextBox, 3);
            this.FieldsLayout.TabIndex = 0;
            //
            // AssetTagLabel
            //
            this.AssetTagLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.AssetTagLabel.AutoSize = true;
            this.AssetTagLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.AssetTagLabel.Name = "AssetTagLabel";
            this.AssetTagLabel.TabIndex = 0;
            this.AssetTagLabel.Text = "Asset Tag";
            //
            // AssetTagTextBox
            //
            this.AssetTagTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.AssetTagTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 16, 3);
            this.AssetTagTextBox.Name = "AssetTagTextBox";
            this.AssetTagTextBox.TabIndex = 1;
            this.AssetTagTextBox.Text = "EQ-0011";
            //
            // NameLabel
            //
            this.NameLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.NameLabel.AutoSize = true;
            this.NameLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.TabIndex = 2;
            this.NameLabel.Text = "Name";
            //
            // NameTextBox
            //
            this.NameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.TabIndex = 3;
            //
            // CategoryLabel
            //
            this.CategoryLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CategoryLabel.AutoSize = true;
            this.CategoryLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.CategoryLabel.Name = "CategoryLabel";
            this.CategoryLabel.TabIndex = 4;
            this.CategoryLabel.Text = "Category";
            //
            // CategoryComboBox
            //
            this.CategoryComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.CategoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CategoryComboBox.FormattingEnabled = true;
            this.CategoryComboBox.Items.AddRange(new object[] {
            "Cameras & Photography",
            "Laptops & Computers",
            "Audio Equipment",
            "Projectors & Displays",
            "Lab Instruments",
            "Power Tools",
            "Networking"});
            this.CategoryComboBox.Margin = new System.Windows.Forms.Padding(3, 3, 16, 3);
            this.CategoryComboBox.Name = "CategoryComboBox";
            this.CategoryComboBox.TabIndex = 5;
            //
            // StorageLocationLabel
            //
            this.StorageLocationLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StorageLocationLabel.AutoSize = true;
            this.StorageLocationLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.StorageLocationLabel.Name = "StorageLocationLabel";
            this.StorageLocationLabel.TabIndex = 6;
            this.StorageLocationLabel.Text = "Storage Location";
            //
            // StorageLocationComboBox
            //
            this.StorageLocationComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.StorageLocationComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.StorageLocationComboBox.FormattingEnabled = true;
            this.StorageLocationComboBox.Items.AddRange(new object[] {
            "Main Storage Room",
            "AV Room 101",
            "IT Office",
            "Science Lab B",
            "Engineering Workshop"});
            this.StorageLocationComboBox.Name = "StorageLocationComboBox";
            this.StorageLocationComboBox.TabIndex = 7;
            //
            // BrandLabel
            //
            this.BrandLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.BrandLabel.AutoSize = true;
            this.BrandLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.BrandLabel.Name = "BrandLabel";
            this.BrandLabel.TabIndex = 8;
            this.BrandLabel.Text = "Brand";
            //
            // BrandTextBox
            //
            this.BrandTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.BrandTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 16, 3);
            this.BrandTextBox.Name = "BrandTextBox";
            this.BrandTextBox.TabIndex = 9;
            //
            // ModelLabel
            //
            this.ModelLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ModelLabel.AutoSize = true;
            this.ModelLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.ModelLabel.Name = "ModelLabel";
            this.ModelLabel.TabIndex = 10;
            this.ModelLabel.Text = "Model";
            //
            // ModelTextBox
            //
            this.ModelTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ModelTextBox.Name = "ModelTextBox";
            this.ModelTextBox.TabIndex = 11;
            //
            // SerialNumberLabel
            //
            this.SerialNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.SerialNumberLabel.AutoSize = true;
            this.SerialNumberLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.SerialNumberLabel.Name = "SerialNumberLabel";
            this.SerialNumberLabel.TabIndex = 12;
            this.SerialNumberLabel.Text = "Serial Number";
            //
            // SerialNumberTextBox
            //
            this.SerialNumberTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.SerialNumberTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 16, 3);
            this.SerialNumberTextBox.Name = "SerialNumberTextBox";
            this.SerialNumberTextBox.TabIndex = 13;
            //
            // QuantityLabel
            //
            this.QuantityLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.QuantityLabel.AutoSize = true;
            this.QuantityLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.QuantityLabel.Name = "QuantityLabel";
            this.QuantityLabel.TabIndex = 14;
            this.QuantityLabel.Text = "Quantity";
            //
            // QuantityNumericUpDown
            //
            this.QuantityNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.QuantityNumericUpDown.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.QuantityNumericUpDown.Name = "QuantityNumericUpDown";
            this.QuantityNumericUpDown.Size = new System.Drawing.Size(110, 25);
            this.QuantityNumericUpDown.TabIndex = 15;
            this.QuantityNumericUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // PurchaseDateLabel
            //
            this.PurchaseDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.PurchaseDateLabel.AutoSize = true;
            this.PurchaseDateLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.PurchaseDateLabel.Name = "PurchaseDateLabel";
            this.PurchaseDateLabel.TabIndex = 16;
            this.PurchaseDateLabel.Text = "Purchase Date";
            //
            // PurchaseDatePicker
            //
            this.PurchaseDatePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.PurchaseDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.PurchaseDatePicker.Margin = new System.Windows.Forms.Padding(3, 3, 16, 3);
            this.PurchaseDatePicker.Name = "PurchaseDatePicker";
            this.PurchaseDatePicker.TabIndex = 17;
            //
            // CostLabel
            //
            this.CostLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CostLabel.AutoSize = true;
            this.CostLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.CostLabel.Name = "CostLabel";
            this.CostLabel.TabIndex = 18;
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
            this.CostNumericUpDown.Size = new System.Drawing.Size(160, 25);
            this.CostNumericUpDown.TabIndex = 19;
            this.CostNumericUpDown.ThousandsSeparator = true;
            //
            // WarrantyExpiryLabel
            //
            this.WarrantyExpiryLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.WarrantyExpiryLabel.AutoSize = true;
            this.WarrantyExpiryLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.WarrantyExpiryLabel.Name = "WarrantyExpiryLabel";
            this.WarrantyExpiryLabel.TabIndex = 20;
            this.WarrantyExpiryLabel.Text = "Warranty Expiry";
            //
            // WarrantyExpiryPicker
            //
            this.WarrantyExpiryPicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.WarrantyExpiryPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.WarrantyExpiryPicker.Margin = new System.Windows.Forms.Padding(3, 3, 16, 3);
            this.WarrantyExpiryPicker.Name = "WarrantyExpiryPicker";
            this.WarrantyExpiryPicker.TabIndex = 21;
            //
            // ConditionLabel
            //
            this.ConditionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ConditionLabel.AutoSize = true;
            this.ConditionLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.ConditionLabel.Name = "ConditionLabel";
            this.ConditionLabel.TabIndex = 22;
            this.ConditionLabel.Text = "Condition";
            //
            // ConditionComboBox
            //
            this.ConditionComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ConditionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ConditionComboBox.FormattingEnabled = true;
            this.ConditionComboBox.Items.AddRange(new object[] {
            "Excellent",
            "Good",
            "Fair",
            "Poor",
            "Damaged"});
            this.ConditionComboBox.Name = "ConditionComboBox";
            this.ConditionComboBox.TabIndex = 23;
            //
            // StatusLabel
            //
            this.StatusLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StatusLabel.AutoSize = true;
            this.StatusLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.TabIndex = 24;
            this.StatusLabel.Text = "Status";
            //
            // StatusComboBox
            //
            this.StatusComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.StatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.StatusComboBox.FormattingEnabled = true;
            this.StatusComboBox.Items.AddRange(new object[] {
            "Available",
            "Reserved",
            "Checked Out",
            "Under Maintenance",
            "Lost",
            "Retired"});
            this.StatusComboBox.Margin = new System.Windows.Forms.Padding(3, 3, 16, 3);
            this.StatusComboBox.Name = "StatusComboBox";
            this.StatusComboBox.TabIndex = 25;
            //
            // DescriptionLabel
            //
            this.DescriptionLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.DescriptionLabel.AutoSize = true;
            this.DescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.DescriptionLabel.Margin = new System.Windows.Forms.Padding(3, 12, 3, 0);
            this.DescriptionLabel.Name = "DescriptionLabel";
            this.DescriptionLabel.TabIndex = 26;
            this.DescriptionLabel.Text = "Description";
            //
            // DescriptionTextBox
            //
            this.DescriptionTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DescriptionTextBox.Margin = new System.Windows.Forms.Padding(3, 9, 3, 3);
            this.DescriptionTextBox.Multiline = true;
            this.DescriptionTextBox.Name = "DescriptionTextBox";
            this.DescriptionTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.DescriptionTextBox.TabIndex = 27;
            //
            // PhotoLayout
            //
            this.PhotoLayout.ColumnCount = 1;
            this.PhotoLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.PhotoLayout.Controls.Add(this.PhotoLabel, 0, 0);
            this.PhotoLayout.Controls.Add(this.PhotoPictureBox, 0, 1);
            this.PhotoLayout.Controls.Add(this.BrowsePhotoButton, 0, 2);
            this.PhotoLayout.Controls.Add(this.PhotoHintLabel, 0, 3);
            this.PhotoLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PhotoLayout.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.PhotoLayout.Name = "PhotoLayout";
            this.PhotoLayout.RowCount = 5;
            this.PhotoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.PhotoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.PhotoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.PhotoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.PhotoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.PhotoLayout.TabIndex = 1;
            //
            // PhotoLabel
            //
            this.PhotoLabel.AutoSize = true;
            this.PhotoLabel.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.PhotoLabel.Margin = new System.Windows.Forms.Padding(3, 10, 3, 6);
            this.PhotoLabel.Name = "PhotoLabel";
            this.PhotoLabel.TabIndex = 0;
            this.PhotoLabel.Text = "Equipment Photo";
            //
            // PhotoPictureBox
            //
            this.PhotoPictureBox.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.PhotoPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PhotoPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PhotoPictureBox.Name = "PhotoPictureBox";
            this.PhotoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PhotoPictureBox.TabIndex = 1;
            this.PhotoPictureBox.TabStop = false;
            //
            // BrowsePhotoButton
            //
            this.BrowsePhotoButton.BackColor = System.Drawing.Color.White;
            this.BrowsePhotoButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BrowsePhotoButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BrowsePhotoButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.BrowsePhotoButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BrowsePhotoButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.BrowsePhotoButton.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.BrowsePhotoButton.Name = "BrowsePhotoButton";
            this.BrowsePhotoButton.TabIndex = 2;
            this.BrowsePhotoButton.Text = "Browse...";
            this.BrowsePhotoButton.UseVisualStyleBackColor = false;
            this.BrowsePhotoButton.Click += new System.EventHandler(this.BrowsePhotoButton_Click);
            //
            // PhotoHintLabel
            //
            this.PhotoHintLabel.AutoSize = true;
            this.PhotoHintLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.PhotoHintLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.PhotoHintLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.PhotoHintLabel.Name = "PhotoHintLabel";
            this.PhotoHintLabel.TabIndex = 3;
            this.PhotoHintLabel.Text = "JPG or PNG, up to 5 MB";
            //
            // EquipmentEditorForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(940, 600);
            this.Controls.Add(this.BodyLayout);
            this.Controls.Add(this.ButtonBarPanel);
            this.Controls.Add(this.HeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EquipmentEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Equipment";
            this.HeaderPanel.ResumeLayout(false);
            this.ButtonBarPanel.ResumeLayout(false);
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
            this.BodyLayout.ResumeLayout(false);
            this.FieldsLayout.ResumeLayout(false);
            this.FieldsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CostNumericUpDown)).EndInit();
            this.PhotoLayout.ResumeLayout(false);
            this.PhotoLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PhotoPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.Label HeaderSubtitleLabel;
        private System.Windows.Forms.Label HeaderTitleLabel;
        private System.Windows.Forms.Panel HeaderDividerPanel;
        private System.Windows.Forms.Panel ButtonBarPanel;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button CancelDialogButton;
        private System.Windows.Forms.TableLayoutPanel BodyLayout;
        private System.Windows.Forms.TableLayoutPanel FieldsLayout;
        private System.Windows.Forms.Label AssetTagLabel;
        private System.Windows.Forms.TextBox AssetTagTextBox;
        private System.Windows.Forms.Label NameLabel;
        private System.Windows.Forms.TextBox NameTextBox;
        private System.Windows.Forms.Label CategoryLabel;
        private System.Windows.Forms.ComboBox CategoryComboBox;
        private System.Windows.Forms.Label StorageLocationLabel;
        private System.Windows.Forms.ComboBox StorageLocationComboBox;
        private System.Windows.Forms.Label BrandLabel;
        private System.Windows.Forms.TextBox BrandTextBox;
        private System.Windows.Forms.Label ModelLabel;
        private System.Windows.Forms.TextBox ModelTextBox;
        private System.Windows.Forms.Label SerialNumberLabel;
        private System.Windows.Forms.TextBox SerialNumberTextBox;
        private System.Windows.Forms.Label QuantityLabel;
        private System.Windows.Forms.NumericUpDown QuantityNumericUpDown;
        private System.Windows.Forms.Label PurchaseDateLabel;
        private System.Windows.Forms.DateTimePicker PurchaseDatePicker;
        private System.Windows.Forms.Label CostLabel;
        private System.Windows.Forms.NumericUpDown CostNumericUpDown;
        private System.Windows.Forms.Label WarrantyExpiryLabel;
        private System.Windows.Forms.DateTimePicker WarrantyExpiryPicker;
        private System.Windows.Forms.Label ConditionLabel;
        private System.Windows.Forms.ComboBox ConditionComboBox;
        private System.Windows.Forms.Label StatusLabel;
        private System.Windows.Forms.ComboBox StatusComboBox;
        private System.Windows.Forms.Label DescriptionLabel;
        private System.Windows.Forms.TextBox DescriptionTextBox;
        private System.Windows.Forms.TableLayoutPanel PhotoLayout;
        private System.Windows.Forms.Label PhotoLabel;
        private System.Windows.Forms.PictureBox PhotoPictureBox;
        private System.Windows.Forms.Button BrowsePhotoButton;
        private System.Windows.Forms.Label PhotoHintLabel;
    }
}
