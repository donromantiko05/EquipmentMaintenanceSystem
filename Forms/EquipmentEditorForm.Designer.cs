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
            this.components = new System.ComponentModel.Container();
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
            this.CategoryTextBox = new System.Windows.Forms.TextBox();
            this.StorageLocationLabel = new System.Windows.Forms.Label();
            this.StorageLocationTextBox = new System.Windows.Forms.TextBox();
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
            this.ReasonLabel = new System.Windows.Forms.Label();
            this.ReasonTextBox = new System.Windows.Forms.TextBox();
            this.DescriptionLabel = new System.Windows.Forms.Label();
            this.DescriptionTextBox = new System.Windows.Forms.TextBox();
            this.PhotoLayout = new System.Windows.Forms.TableLayoutPanel();
            this.PhotoLabel = new System.Windows.Forms.Label();
            this.PhotoPictureBox = new System.Windows.Forms.PictureBox();
            this.BrowsePhotoButton = new System.Windows.Forms.Button();
            this.PhotoHintLabel = new System.Windows.Forms.Label();
            this.EditorErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.HeaderPanel.SuspendLayout();
            this.ButtonBarPanel.SuspendLayout();
            this.ButtonFlowPanel.SuspendLayout();
            this.BodyLayout.SuspendLayout();
            this.FieldsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CostNumericUpDown)).BeginInit();
            this.PhotoLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PhotoPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EditorErrorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.HeaderPanel.Controls.Add(this.HeaderSubtitleLabel);
            this.HeaderPanel.Controls.Add(this.HeaderTitleLabel);
            this.HeaderPanel.Controls.Add(this.HeaderDividerPanel);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(4);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Padding = new System.Windows.Forms.Padding(30, 0, 30, 0);
            this.HeaderPanel.Size = new System.Drawing.Size(1175, 95);
            this.HeaderPanel.TabIndex = 2;
            // 
            // HeaderSubtitleLabel
            // 
            this.HeaderSubtitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.HeaderSubtitleLabel.Location = new System.Drawing.Point(30, 55);
            this.HeaderSubtitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.HeaderSubtitleLabel.Name = "HeaderSubtitleLabel";
            this.HeaderSubtitleLabel.Size = new System.Drawing.Size(1115, 30);
            this.HeaderSubtitleLabel.TabIndex = 1;
            this.HeaderSubtitleLabel.Text = "Enter the asset\'s details, specifications, and storage information.";
            // 
            // HeaderTitleLabel
            // 
            this.HeaderTitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderTitleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.HeaderTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.HeaderTitleLabel.Location = new System.Drawing.Point(30, 0);
            this.HeaderTitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.HeaderTitleLabel.Name = "HeaderTitleLabel";
            this.HeaderTitleLabel.Size = new System.Drawing.Size(1115, 55);
            this.HeaderTitleLabel.TabIndex = 0;
            this.HeaderTitleLabel.Text = "Add Equipment";
            this.HeaderTitleLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // HeaderDividerPanel
            // 
            this.HeaderDividerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.HeaderDividerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.HeaderDividerPanel.Location = new System.Drawing.Point(30, 94);
            this.HeaderDividerPanel.Margin = new System.Windows.Forms.Padding(4);
            this.HeaderDividerPanel.Name = "HeaderDividerPanel";
            this.HeaderDividerPanel.Size = new System.Drawing.Size(1115, 1);
            this.HeaderDividerPanel.TabIndex = 2;
            // 
            // ButtonBarPanel
            // 
            this.ButtonBarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ButtonBarPanel.Controls.Add(this.ButtonFlowPanel);
            this.ButtonBarPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonBarPanel.Location = new System.Drawing.Point(0, 670);
            this.ButtonBarPanel.Margin = new System.Windows.Forms.Padding(4);
            this.ButtonBarPanel.Name = "ButtonBarPanel";
            this.ButtonBarPanel.Padding = new System.Windows.Forms.Padding(30, 15, 30, 15);
            this.ButtonBarPanel.Size = new System.Drawing.Size(1175, 80);
            this.ButtonBarPanel.TabIndex = 1;
            // 
            // ButtonFlowPanel
            // 
            this.ButtonFlowPanel.Controls.Add(this.SaveButton);
            this.ButtonFlowPanel.Controls.Add(this.CancelDialogButton);
            this.ButtonFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ButtonFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.ButtonFlowPanel.Location = new System.Drawing.Point(30, 15);
            this.ButtonFlowPanel.Margin = new System.Windows.Forms.Padding(4);
            this.ButtonFlowPanel.Name = "ButtonFlowPanel";
            this.ButtonFlowPanel.Size = new System.Drawing.Size(1115, 50);
            this.ButtonFlowPanel.TabIndex = 0;
            // 
            // SaveButton
            // 
            this.SaveButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.SaveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SaveButton.FlatAppearance.BorderSize = 0;
            this.SaveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.SaveButton.ForeColor = System.Drawing.Color.White;
            this.SaveButton.Location = new System.Drawing.Point(940, 0);
            this.SaveButton.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(175, 48);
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
            this.CancelDialogButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.CancelDialogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelDialogButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.CancelDialogButton.Location = new System.Drawing.Point(792, 0);
            this.CancelDialogButton.Margin = new System.Windows.Forms.Padding(0);
            this.CancelDialogButton.Name = "CancelDialogButton";
            this.CancelDialogButton.Size = new System.Drawing.Size(138, 48);
            this.CancelDialogButton.TabIndex = 1;
            this.CancelDialogButton.Text = "Cancel";
            this.CancelDialogButton.UseVisualStyleBackColor = false;
            // 
            // BodyLayout
            // 
            this.BodyLayout.ColumnCount = 2;
            this.BodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.BodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.BodyLayout.Controls.Add(this.FieldsLayout, 0, 0);
            this.BodyLayout.Controls.Add(this.PhotoLayout, 1, 0);
            this.BodyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BodyLayout.Location = new System.Drawing.Point(0, 95);
            this.BodyLayout.Margin = new System.Windows.Forms.Padding(4);
            this.BodyLayout.Name = "BodyLayout";
            this.BodyLayout.Padding = new System.Windows.Forms.Padding(26, 20, 26, 10);
            this.BodyLayout.RowCount = 1;
            this.BodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.BodyLayout.Size = new System.Drawing.Size(1175, 575);
            this.BodyLayout.TabIndex = 0;
            // 
            // FieldsLayout
            // 
            this.FieldsLayout.ColumnCount = 4;
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 148F));
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 162F));
            this.FieldsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.FieldsLayout.Controls.Add(this.AssetTagLabel, 0, 0);
            this.FieldsLayout.Controls.Add(this.AssetTagTextBox, 1, 0);
            this.FieldsLayout.Controls.Add(this.NameLabel, 2, 0);
            this.FieldsLayout.Controls.Add(this.NameTextBox, 3, 0);
            this.FieldsLayout.Controls.Add(this.CategoryLabel, 0, 1);
            this.FieldsLayout.Controls.Add(this.CategoryTextBox, 1, 1);
            this.FieldsLayout.Controls.Add(this.StorageLocationLabel, 2, 1);
            this.FieldsLayout.Controls.Add(this.StorageLocationTextBox, 3, 1);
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
            this.FieldsLayout.Controls.Add(this.ReasonLabel, 2, 6);
            this.FieldsLayout.Controls.Add(this.ReasonTextBox, 3, 6);
            this.FieldsLayout.Controls.Add(this.DescriptionLabel, 0, 7);
            this.FieldsLayout.Controls.Add(this.DescriptionTextBox, 1, 7);
            this.FieldsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FieldsLayout.Location = new System.Drawing.Point(26, 20);
            this.FieldsLayout.Margin = new System.Windows.Forms.Padding(0);
            this.FieldsLayout.Name = "FieldsLayout";
            this.FieldsLayout.RowCount = 8;
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.FieldsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.FieldsLayout.Size = new System.Drawing.Size(823, 545);
            this.FieldsLayout.TabIndex = 0;
            // 
            // AssetTagLabel
            // 
            this.AssetTagLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.AssetTagLabel.AutoSize = true;
            this.AssetTagLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.AssetTagLabel.Location = new System.Drawing.Point(4, 14);
            this.AssetTagLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.AssetTagLabel.Name = "AssetTagLabel";
            this.AssetTagLabel.Size = new System.Drawing.Size(81, 23);
            this.AssetTagLabel.TabIndex = 0;
            this.AssetTagLabel.Text = "Asset Tag";
            // 
            // AssetTagTextBox
            // 
            this.AssetTagTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.AssetTagTextBox.Location = new System.Drawing.Point(152, 11);
            this.AssetTagTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 20, 4);
            this.AssetTagTextBox.MaxLength = 30;
            this.AssetTagTextBox.Name = "AssetTagTextBox";
            this.AssetTagTextBox.ReadOnly = true;
            this.AssetTagTextBox.Size = new System.Drawing.Size(232, 29);
            this.AssetTagTextBox.TabIndex = 1;
            this.AssetTagTextBox.TabStop = false;
            // 
            // NameLabel
            // 
            this.NameLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.NameLabel.AutoSize = true;
            this.NameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.NameLabel.Location = new System.Drawing.Point(408, 14);
            this.NameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(56, 23);
            this.NameLabel.TabIndex = 2;
            this.NameLabel.Text = "Name";
            // 
            // NameTextBox
            // 
            this.NameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.NameTextBox.Location = new System.Drawing.Point(570, 11);
            this.NameTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.NameTextBox.MaxLength = 100;
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.Size = new System.Drawing.Size(249, 29);
            this.NameTextBox.TabIndex = 3;
            this.NameTextBox.TextChanged += new System.EventHandler(this.NameTextBox_TextChanged);
            // 
            // CategoryLabel
            // 
            this.CategoryLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CategoryLabel.AutoSize = true;
            this.CategoryLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.CategoryLabel.Location = new System.Drawing.Point(4, 66);
            this.CategoryLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CategoryLabel.Name = "CategoryLabel";
            this.CategoryLabel.Size = new System.Drawing.Size(79, 23);
            this.CategoryLabel.TabIndex = 4;
            this.CategoryLabel.Text = "Category";
            // 
            // CategoryTextBox
            // 
            this.CategoryTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.CategoryTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.CategoryTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.CategoryTextBox.Location = new System.Drawing.Point(152, 63);
            this.CategoryTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 20, 4);
            this.CategoryTextBox.MaxLength = 100;
            this.CategoryTextBox.Name = "CategoryTextBox";
            this.CategoryTextBox.Size = new System.Drawing.Size(232, 29);
            this.CategoryTextBox.TabIndex = 5;
            // 
            // StorageLocationLabel
            // 
            this.StorageLocationLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StorageLocationLabel.AutoSize = true;
            this.StorageLocationLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.StorageLocationLabel.Location = new System.Drawing.Point(408, 66);
            this.StorageLocationLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.StorageLocationLabel.Name = "StorageLocationLabel";
            this.StorageLocationLabel.Size = new System.Drawing.Size(138, 23);
            this.StorageLocationLabel.TabIndex = 6;
            this.StorageLocationLabel.Text = "Storage Location";
            // 
            // StorageLocationTextBox
            // 
            this.StorageLocationTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.StorageLocationTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.StorageLocationTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.StorageLocationTextBox.Location = new System.Drawing.Point(570, 63);
            this.StorageLocationTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.StorageLocationTextBox.MaxLength = 100;
            this.StorageLocationTextBox.Name = "StorageLocationTextBox";
            this.StorageLocationTextBox.Size = new System.Drawing.Size(249, 29);
            this.StorageLocationTextBox.TabIndex = 7;
            // 
            // BrandLabel
            // 
            this.BrandLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.BrandLabel.AutoSize = true;
            this.BrandLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.BrandLabel.Location = new System.Drawing.Point(4, 118);
            this.BrandLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.BrandLabel.Name = "BrandLabel";
            this.BrandLabel.Size = new System.Drawing.Size(55, 23);
            this.BrandLabel.TabIndex = 8;
            this.BrandLabel.Text = "Brand";
            // 
            // BrandTextBox
            // 
            this.BrandTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.BrandTextBox.Location = new System.Drawing.Point(152, 115);
            this.BrandTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 20, 4);
            this.BrandTextBox.MaxLength = 50;
            this.BrandTextBox.Name = "BrandTextBox";
            this.BrandTextBox.Size = new System.Drawing.Size(232, 29);
            this.BrandTextBox.TabIndex = 9;
            // 
            // ModelLabel
            // 
            this.ModelLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ModelLabel.AutoSize = true;
            this.ModelLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.ModelLabel.Location = new System.Drawing.Point(408, 118);
            this.ModelLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ModelLabel.Name = "ModelLabel";
            this.ModelLabel.Size = new System.Drawing.Size(58, 23);
            this.ModelLabel.TabIndex = 10;
            this.ModelLabel.Text = "Model";
            // 
            // ModelTextBox
            // 
            this.ModelTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ModelTextBox.Location = new System.Drawing.Point(570, 115);
            this.ModelTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.ModelTextBox.MaxLength = 50;
            this.ModelTextBox.Name = "ModelTextBox";
            this.ModelTextBox.Size = new System.Drawing.Size(249, 29);
            this.ModelTextBox.TabIndex = 11;
            // 
            // SerialNumberLabel
            // 
            this.SerialNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.SerialNumberLabel.AutoSize = true;
            this.SerialNumberLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.SerialNumberLabel.Location = new System.Drawing.Point(4, 170);
            this.SerialNumberLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.SerialNumberLabel.Name = "SerialNumberLabel";
            this.SerialNumberLabel.Size = new System.Drawing.Size(119, 23);
            this.SerialNumberLabel.TabIndex = 12;
            this.SerialNumberLabel.Text = "Serial Number";
            // 
            // SerialNumberTextBox
            // 
            this.SerialNumberTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.SerialNumberTextBox.Location = new System.Drawing.Point(152, 167);
            this.SerialNumberTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 20, 4);
            this.SerialNumberTextBox.MaxLength = 50;
            this.SerialNumberTextBox.Name = "SerialNumberTextBox";
            this.SerialNumberTextBox.Size = new System.Drawing.Size(232, 29);
            this.SerialNumberTextBox.TabIndex = 13;
            // 
            // QuantityLabel
            // 
            this.QuantityLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.QuantityLabel.AutoSize = true;
            this.QuantityLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.QuantityLabel.Location = new System.Drawing.Point(408, 170);
            this.QuantityLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.QuantityLabel.Name = "QuantityLabel";
            this.QuantityLabel.Size = new System.Drawing.Size(76, 23);
            this.QuantityLabel.TabIndex = 14;
            this.QuantityLabel.Text = "Quantity";
            // 
            // QuantityNumericUpDown
            // 
            this.QuantityNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.QuantityNumericUpDown.Location = new System.Drawing.Point(570, 167);
            this.QuantityNumericUpDown.Margin = new System.Windows.Forms.Padding(4);
            this.QuantityNumericUpDown.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.QuantityNumericUpDown.Name = "QuantityNumericUpDown";
            this.QuantityNumericUpDown.Size = new System.Drawing.Size(150, 29);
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
            this.PurchaseDateLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.PurchaseDateLabel.Location = new System.Drawing.Point(4, 222);
            this.PurchaseDateLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.PurchaseDateLabel.Name = "PurchaseDateLabel";
            this.PurchaseDateLabel.Size = new System.Drawing.Size(120, 23);
            this.PurchaseDateLabel.TabIndex = 16;
            this.PurchaseDateLabel.Text = "Purchase Date";
            // 
            // PurchaseDatePicker
            // 
            this.PurchaseDatePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.PurchaseDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.PurchaseDatePicker.Location = new System.Drawing.Point(152, 219);
            this.PurchaseDatePicker.Margin = new System.Windows.Forms.Padding(4, 4, 20, 4);
            this.PurchaseDatePicker.Name = "PurchaseDatePicker";
            this.PurchaseDatePicker.ShowCheckBox = true;
            this.PurchaseDatePicker.Size = new System.Drawing.Size(232, 29);
            this.PurchaseDatePicker.TabIndex = 17;
            // 
            // CostLabel
            // 
            this.CostLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CostLabel.AutoSize = true;
            this.CostLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.CostLabel.Location = new System.Drawing.Point(408, 222);
            this.CostLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CostLabel.Name = "CostLabel";
            this.CostLabel.Size = new System.Drawing.Size(44, 23);
            this.CostLabel.TabIndex = 18;
            this.CostLabel.Text = "Cost";
            // 
            // CostNumericUpDown
            // 
            this.CostNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.CostNumericUpDown.DecimalPlaces = 2;
            this.CostNumericUpDown.Location = new System.Drawing.Point(570, 219);
            this.CostNumericUpDown.Margin = new System.Windows.Forms.Padding(4);
            this.CostNumericUpDown.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.CostNumericUpDown.Name = "CostNumericUpDown";
            this.CostNumericUpDown.Size = new System.Drawing.Size(180, 29);
            this.CostNumericUpDown.TabIndex = 19;
            this.CostNumericUpDown.ThousandsSeparator = true;
            // 
            // WarrantyExpiryLabel
            // 
            this.WarrantyExpiryLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.WarrantyExpiryLabel.AutoSize = true;
            this.WarrantyExpiryLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.WarrantyExpiryLabel.Location = new System.Drawing.Point(4, 274);
            this.WarrantyExpiryLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.WarrantyExpiryLabel.Name = "WarrantyExpiryLabel";
            this.WarrantyExpiryLabel.Size = new System.Drawing.Size(129, 23);
            this.WarrantyExpiryLabel.TabIndex = 20;
            this.WarrantyExpiryLabel.Text = "Warranty Expiry";
            // 
            // WarrantyExpiryPicker
            // 
            this.WarrantyExpiryPicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.WarrantyExpiryPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.WarrantyExpiryPicker.Location = new System.Drawing.Point(152, 271);
            this.WarrantyExpiryPicker.Margin = new System.Windows.Forms.Padding(4, 4, 20, 4);
            this.WarrantyExpiryPicker.Name = "WarrantyExpiryPicker";
            this.WarrantyExpiryPicker.ShowCheckBox = true;
            this.WarrantyExpiryPicker.Size = new System.Drawing.Size(232, 29);
            this.WarrantyExpiryPicker.TabIndex = 21;
            // 
            // ConditionLabel
            // 
            this.ConditionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ConditionLabel.AutoSize = true;
            this.ConditionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.ConditionLabel.Location = new System.Drawing.Point(408, 274);
            this.ConditionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ConditionLabel.Name = "ConditionLabel";
            this.ConditionLabel.Size = new System.Drawing.Size(85, 23);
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
            this.ConditionComboBox.Location = new System.Drawing.Point(570, 271);
            this.ConditionComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.ConditionComboBox.Name = "ConditionComboBox";
            this.ConditionComboBox.Size = new System.Drawing.Size(249, 29);
            this.ConditionComboBox.TabIndex = 23;
            // 
            // StatusLabel
            // 
            this.StatusLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StatusLabel.AutoSize = true;
            this.StatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.StatusLabel.Location = new System.Drawing.Point(4, 326);
            this.StatusLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.Size = new System.Drawing.Size(56, 23);
            this.StatusLabel.TabIndex = 24;
            this.StatusLabel.Text = "Status";
            // 
            // StatusComboBox
            // 
            this.StatusComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.StatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.StatusComboBox.Enabled = false;
            this.StatusComboBox.FormattingEnabled = true;
            this.StatusComboBox.Items.AddRange(new object[] {
            "Available",
            "Reserved",
            "Checked Out",
            "Under Maintenance",
            "Lost",
            "Retired"});
            this.StatusComboBox.Location = new System.Drawing.Point(152, 323);
            this.StatusComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 20, 4);
            this.StatusComboBox.Name = "StatusComboBox";
            this.StatusComboBox.Size = new System.Drawing.Size(232, 29);
            this.StatusComboBox.TabIndex = 25;
            // 
            // ReasonLabel
            // 
            this.ReasonLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ReasonLabel.AutoSize = true;
            this.ReasonLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.ReasonLabel.Location = new System.Drawing.Point(408, 326);
            this.ReasonLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ReasonLabel.Name = "ReasonLabel";
            this.ReasonLabel.Size = new System.Drawing.Size(65, 23);
            this.ReasonLabel.TabIndex = 26;
            this.ReasonLabel.Text = "Reason";
            // 
            // ReasonTextBox
            // 
            this.ReasonTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ReasonTextBox.Location = new System.Drawing.Point(570, 323);
            this.ReasonTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.ReasonTextBox.MaxLength = 300;
            this.ReasonTextBox.Name = "ReasonTextBox";
            this.ReasonTextBox.Size = new System.Drawing.Size(249, 29);
            this.ReasonTextBox.TabIndex = 27;
            // 
            // DescriptionLabel
            // 
            this.DescriptionLabel.AutoSize = true;
            this.DescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.DescriptionLabel.Location = new System.Drawing.Point(4, 379);
            this.DescriptionLabel.Margin = new System.Windows.Forms.Padding(4, 15, 4, 0);
            this.DescriptionLabel.Name = "DescriptionLabel";
            this.DescriptionLabel.Size = new System.Drawing.Size(96, 23);
            this.DescriptionLabel.TabIndex = 28;
            this.DescriptionLabel.Text = "Description";
            // 
            // DescriptionTextBox
            // 
            this.FieldsLayout.SetColumnSpan(this.DescriptionTextBox, 3);
            this.DescriptionTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DescriptionTextBox.Location = new System.Drawing.Point(152, 375);
            this.DescriptionTextBox.Margin = new System.Windows.Forms.Padding(4, 11, 4, 4);
            this.DescriptionTextBox.MaxLength = 1000;
            this.DescriptionTextBox.Multiline = true;
            this.DescriptionTextBox.Name = "DescriptionTextBox";
            this.DescriptionTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.DescriptionTextBox.Size = new System.Drawing.Size(667, 166);
            this.DescriptionTextBox.TabIndex = 29;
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
            this.PhotoLayout.Location = new System.Drawing.Point(869, 20);
            this.PhotoLayout.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.PhotoLayout.Name = "PhotoLayout";
            this.PhotoLayout.RowCount = 5;
            this.PhotoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.PhotoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 262F));
            this.PhotoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.PhotoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.PhotoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.PhotoLayout.Size = new System.Drawing.Size(280, 545);
            this.PhotoLayout.TabIndex = 1;
            // 
            // PhotoLabel
            // 
            this.PhotoLabel.AutoSize = true;
            this.PhotoLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.PhotoLabel.Location = new System.Drawing.Point(4, 12);
            this.PhotoLabel.Margin = new System.Windows.Forms.Padding(4, 12, 4, 8);
            this.PhotoLabel.Name = "PhotoLabel";
            this.PhotoLabel.Size = new System.Drawing.Size(144, 23);
            this.PhotoLabel.TabIndex = 0;
            this.PhotoLabel.Text = "Equipment Photo";
            // 
            // PhotoPictureBox
            // 
            this.PhotoPictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.PhotoPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PhotoPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PhotoPictureBox.Location = new System.Drawing.Point(4, 47);
            this.PhotoPictureBox.Margin = new System.Windows.Forms.Padding(4);
            this.PhotoPictureBox.Name = "PhotoPictureBox";
            this.PhotoPictureBox.Size = new System.Drawing.Size(272, 254);
            this.PhotoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PhotoPictureBox.TabIndex = 1;
            this.PhotoPictureBox.TabStop = false;
            // 
            // BrowsePhotoButton
            // 
            this.BrowsePhotoButton.BackColor = System.Drawing.Color.White;
            this.BrowsePhotoButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BrowsePhotoButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BrowsePhotoButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.BrowsePhotoButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BrowsePhotoButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.BrowsePhotoButton.Location = new System.Drawing.Point(4, 315);
            this.BrowsePhotoButton.Margin = new System.Windows.Forms.Padding(4, 10, 4, 4);
            this.BrowsePhotoButton.Name = "BrowsePhotoButton";
            this.BrowsePhotoButton.Size = new System.Drawing.Size(272, 46);
            this.BrowsePhotoButton.TabIndex = 2;
            this.BrowsePhotoButton.Text = "Browse...";
            this.BrowsePhotoButton.UseVisualStyleBackColor = false;
            this.BrowsePhotoButton.Click += new System.EventHandler(this.BrowsePhotoButton_Click);
            // 
            // PhotoHintLabel
            // 
            this.PhotoHintLabel.AutoSize = true;
            this.PhotoHintLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.PhotoHintLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.PhotoHintLabel.Location = new System.Drawing.Point(4, 373);
            this.PhotoHintLabel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.PhotoHintLabel.Name = "PhotoHintLabel";
            this.PhotoHintLabel.Size = new System.Drawing.Size(158, 19);
            this.PhotoHintLabel.TabIndex = 3;
            this.PhotoHintLabel.Text = "JPG or PNG, up to 5 MB";
            // 
            // EditorErrorProvider
            // 
            this.EditorErrorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.EditorErrorProvider.ContainerControl = this;
            // 
            // EquipmentEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(1175, 750);
            this.Controls.Add(this.BodyLayout);
            this.Controls.Add(this.ButtonBarPanel);
            this.Controls.Add(this.HeaderPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EquipmentEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Equipment";
            this.HeaderPanel.ResumeLayout(false);
            this.ButtonBarPanel.ResumeLayout(false);
            this.ButtonFlowPanel.ResumeLayout(false);
            this.BodyLayout.ResumeLayout(false);
            this.FieldsLayout.ResumeLayout(false);
            this.FieldsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CostNumericUpDown)).EndInit();
            this.PhotoLayout.ResumeLayout(false);
            this.PhotoLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PhotoPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EditorErrorProvider)).EndInit();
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
        private System.Windows.Forms.TextBox CategoryTextBox;
        private System.Windows.Forms.Label StorageLocationLabel;
        private System.Windows.Forms.TextBox StorageLocationTextBox;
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
        private System.Windows.Forms.Label ReasonLabel;
        private System.Windows.Forms.TextBox ReasonTextBox;
        private System.Windows.Forms.ErrorProvider EditorErrorProvider;
        private System.Windows.Forms.Label DescriptionLabel;
        private System.Windows.Forms.TextBox DescriptionTextBox;
        private System.Windows.Forms.TableLayoutPanel PhotoLayout;
        private System.Windows.Forms.Label PhotoLabel;
        private System.Windows.Forms.PictureBox PhotoPictureBox;
        private System.Windows.Forms.Button BrowsePhotoButton;
        private System.Windows.Forms.Label PhotoHintLabel;
    }
}
