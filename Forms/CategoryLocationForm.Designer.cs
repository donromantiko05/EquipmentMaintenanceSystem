namespace EquipCheckoutMaintenance_System
{
    partial class CategoryLocationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.ListsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.CategoryTitleLabel = new System.Windows.Forms.Label();
            this.CategoryListBox = new System.Windows.Forms.ListBox();
            this.CategoryNameTextBox = new System.Windows.Forms.TextBox();
            this.CategoryButtonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.AddCategoryButton = new System.Windows.Forms.Button();
            this.RenameCategoryButton = new System.Windows.Forms.Button();
            this.LocationTitleLabel = new System.Windows.Forms.Label();
            this.LocationListBox = new System.Windows.Forms.ListBox();
            this.LocationNameTextBox = new System.Windows.Forms.TextBox();
            this.LocationButtonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.AddLocationButton = new System.Windows.Forms.Button();
            this.RenameLocationButton = new System.Windows.Forms.Button();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.CloseDialogButton = new System.Windows.Forms.Button();
            this.ListsLayout.SuspendLayout();
            this.CategoryButtonsPanel.SuspendLayout();
            this.LocationButtonsPanel.SuspendLayout();
            this.ButtonFlowPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // ListsLayout
            // 
            this.ListsLayout.ColumnCount = 2;
            this.ListsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.ListsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.ListsLayout.Controls.Add(this.CategoryTitleLabel, 0, 0);
            this.ListsLayout.Controls.Add(this.CategoryListBox, 0, 1);
            this.ListsLayout.Controls.Add(this.CategoryNameTextBox, 0, 2);
            this.ListsLayout.Controls.Add(this.CategoryButtonsPanel, 0, 3);
            this.ListsLayout.Controls.Add(this.LocationTitleLabel, 1, 0);
            this.ListsLayout.Controls.Add(this.LocationListBox, 1, 1);
            this.ListsLayout.Controls.Add(this.LocationNameTextBox, 1, 2);
            this.ListsLayout.Controls.Add(this.LocationButtonsPanel, 1, 3);
            this.ListsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ListsLayout.Location = new System.Drawing.Point(0, 0);
            this.ListsLayout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ListsLayout.Name = "ListsLayout";
            this.ListsLayout.Padding = new System.Windows.Forms.Padding(20, 10, 10, 10);
            this.ListsLayout.RowCount = 4;
            this.ListsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.ListsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ListsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.ListsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.ListsLayout.Size = new System.Drawing.Size(875, 547);
            this.ListsLayout.TabIndex = 0;
            // 
            // CategoryTitleLabel
            // 
            this.CategoryTitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CategoryTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F);
            this.CategoryTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.CategoryTitleLabel.Location = new System.Drawing.Point(24, 10);
            this.CategoryTitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CategoryTitleLabel.Name = "CategoryTitleLabel";
            this.CategoryTitleLabel.Size = new System.Drawing.Size(414, 50);
            this.CategoryTitleLabel.TabIndex = 1;
            this.CategoryTitleLabel.Text = "Categories";
            this.CategoryTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CategoryListBox
            // 
            this.CategoryListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CategoryListBox.FormattingEnabled = true;
            this.CategoryListBox.IntegralHeight = false;
            this.CategoryListBox.ItemHeight = 21;
            this.CategoryListBox.Location = new System.Drawing.Point(24, 64);
            this.CategoryListBox.Margin = new System.Windows.Forms.Padding(4, 4, 15, 4);
            this.CategoryListBox.Name = "CategoryListBox";
            this.CategoryListBox.Size = new System.Drawing.Size(403, 355);
            this.CategoryListBox.TabIndex = 2;
            this.CategoryListBox.SelectedIndexChanged += new System.EventHandler(this.CategoryListBox_SelectedIndexChanged);
            // 
            // CategoryNameTextBox
            // 
            this.CategoryNameTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CategoryNameTextBox.Location = new System.Drawing.Point(24, 433);
            this.CategoryNameTextBox.Margin = new System.Windows.Forms.Padding(4, 10, 15, 4);
            this.CategoryNameTextBox.MaxLength = 100;
            this.CategoryNameTextBox.Name = "CategoryNameTextBox";
            this.CategoryNameTextBox.Size = new System.Drawing.Size(403, 29);
            this.CategoryNameTextBox.TabIndex = 3;
            // 
            // CategoryButtonsPanel
            // 
            this.CategoryButtonsPanel.Controls.Add(this.AddCategoryButton);
            this.CategoryButtonsPanel.Controls.Add(this.RenameCategoryButton);
            this.CategoryButtonsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CategoryButtonsPanel.Location = new System.Drawing.Point(24, 479);
            this.CategoryButtonsPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CategoryButtonsPanel.Name = "CategoryButtonsPanel";
            this.CategoryButtonsPanel.Size = new System.Drawing.Size(414, 54);
            this.CategoryButtonsPanel.TabIndex = 4;
            // 
            // AddCategoryButton
            // 
            this.AddCategoryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.AddCategoryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddCategoryButton.FlatAppearance.BorderSize = 0;
            this.AddCategoryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddCategoryButton.ForeColor = System.Drawing.Color.White;
            this.AddCategoryButton.Location = new System.Drawing.Point(0, 0);
            this.AddCategoryButton.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.AddCategoryButton.Name = "AddCategoryButton";
            this.AddCategoryButton.Size = new System.Drawing.Size(125, 48);
            this.AddCategoryButton.TabIndex = 5;
            this.AddCategoryButton.Text = "Add";
            this.AddCategoryButton.UseVisualStyleBackColor = false;
            this.AddCategoryButton.Click += new System.EventHandler(this.AddCategoryButton_Click);
            // 
            // RenameCategoryButton
            // 
            this.RenameCategoryButton.BackColor = System.Drawing.Color.White;
            this.RenameCategoryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RenameCategoryButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.RenameCategoryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RenameCategoryButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.RenameCategoryButton.Location = new System.Drawing.Point(135, 0);
            this.RenameCategoryButton.Margin = new System.Windows.Forms.Padding(0);
            this.RenameCategoryButton.Name = "RenameCategoryButton";
            this.RenameCategoryButton.Size = new System.Drawing.Size(125, 48);
            this.RenameCategoryButton.TabIndex = 6;
            this.RenameCategoryButton.Text = "Rename";
            this.RenameCategoryButton.UseVisualStyleBackColor = false;
            this.RenameCategoryButton.Click += new System.EventHandler(this.RenameCategoryButton_Click);
            // 
            // LocationTitleLabel
            // 
            this.LocationTitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LocationTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F);
            this.LocationTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.LocationTitleLabel.Location = new System.Drawing.Point(446, 10);
            this.LocationTitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LocationTitleLabel.Name = "LocationTitleLabel";
            this.LocationTitleLabel.Size = new System.Drawing.Size(415, 50);
            this.LocationTitleLabel.TabIndex = 7;
            this.LocationTitleLabel.Text = "Storage Locations";
            this.LocationTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LocationListBox
            // 
            this.LocationListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LocationListBox.FormattingEnabled = true;
            this.LocationListBox.IntegralHeight = false;
            this.LocationListBox.ItemHeight = 21;
            this.LocationListBox.Location = new System.Drawing.Point(446, 64);
            this.LocationListBox.Margin = new System.Windows.Forms.Padding(4, 4, 15, 4);
            this.LocationListBox.Name = "LocationListBox";
            this.LocationListBox.Size = new System.Drawing.Size(404, 355);
            this.LocationListBox.TabIndex = 8;
            this.LocationListBox.SelectedIndexChanged += new System.EventHandler(this.LocationListBox_SelectedIndexChanged);
            // 
            // LocationNameTextBox
            // 
            this.LocationNameTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LocationNameTextBox.Location = new System.Drawing.Point(446, 433);
            this.LocationNameTextBox.Margin = new System.Windows.Forms.Padding(4, 10, 15, 4);
            this.LocationNameTextBox.MaxLength = 100;
            this.LocationNameTextBox.Name = "LocationNameTextBox";
            this.LocationNameTextBox.Size = new System.Drawing.Size(404, 29);
            this.LocationNameTextBox.TabIndex = 9;
            // 
            // LocationButtonsPanel
            // 
            this.LocationButtonsPanel.Controls.Add(this.AddLocationButton);
            this.LocationButtonsPanel.Controls.Add(this.RenameLocationButton);
            this.LocationButtonsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LocationButtonsPanel.Location = new System.Drawing.Point(446, 479);
            this.LocationButtonsPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.LocationButtonsPanel.Name = "LocationButtonsPanel";
            this.LocationButtonsPanel.Size = new System.Drawing.Size(415, 54);
            this.LocationButtonsPanel.TabIndex = 10;
            // 
            // AddLocationButton
            // 
            this.AddLocationButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.AddLocationButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddLocationButton.FlatAppearance.BorderSize = 0;
            this.AddLocationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddLocationButton.ForeColor = System.Drawing.Color.White;
            this.AddLocationButton.Location = new System.Drawing.Point(0, 0);
            this.AddLocationButton.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.AddLocationButton.Name = "AddLocationButton";
            this.AddLocationButton.Size = new System.Drawing.Size(125, 48);
            this.AddLocationButton.TabIndex = 11;
            this.AddLocationButton.Text = "Add";
            this.AddLocationButton.UseVisualStyleBackColor = false;
            this.AddLocationButton.Click += new System.EventHandler(this.AddLocationButton_Click);
            // 
            // RenameLocationButton
            // 
            this.RenameLocationButton.BackColor = System.Drawing.Color.White;
            this.RenameLocationButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RenameLocationButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.RenameLocationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RenameLocationButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.RenameLocationButton.Location = new System.Drawing.Point(135, 0);
            this.RenameLocationButton.Margin = new System.Windows.Forms.Padding(0);
            this.RenameLocationButton.Name = "RenameLocationButton";
            this.RenameLocationButton.Size = new System.Drawing.Size(125, 48);
            this.RenameLocationButton.TabIndex = 12;
            this.RenameLocationButton.Text = "Rename";
            this.RenameLocationButton.UseVisualStyleBackColor = false;
            this.RenameLocationButton.Click += new System.EventHandler(this.RenameLocationButton_Click);
            // 
            // ButtonFlowPanel
            // 
            this.ButtonFlowPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ButtonFlowPanel.Controls.Add(this.CloseDialogButton);
            this.ButtonFlowPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.ButtonFlowPanel.Location = new System.Drawing.Point(0, 547);
            this.ButtonFlowPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ButtonFlowPanel.Name = "ButtonFlowPanel";
            this.ButtonFlowPanel.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.ButtonFlowPanel.Size = new System.Drawing.Size(875, 78);
            this.ButtonFlowPanel.TabIndex = 13;
            // 
            // CloseDialogButton
            // 
            this.CloseDialogButton.BackColor = System.Drawing.Color.White;
            this.CloseDialogButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseDialogButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseDialogButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.CloseDialogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CloseDialogButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.CloseDialogButton.Location = new System.Drawing.Point(697, 15);
            this.CloseDialogButton.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.CloseDialogButton.Name = "CloseDialogButton";
            this.CloseDialogButton.Size = new System.Drawing.Size(138, 48);
            this.CloseDialogButton.TabIndex = 14;
            this.CloseDialogButton.Text = "Close";
            this.CloseDialogButton.UseVisualStyleBackColor = false;
            // 
            // CategoryLocationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CloseDialogButton;
            this.ClientSize = new System.Drawing.Size(875, 625);
            this.Controls.Add(this.ListsLayout);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CategoryLocationForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Categories & Locations";
            this.ListsLayout.ResumeLayout(false);
            this.ListsLayout.PerformLayout();
            this.CategoryButtonsPanel.ResumeLayout(false);
            this.LocationButtonsPanel.ResumeLayout(false);
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel ListsLayout;
        private System.Windows.Forms.Label CategoryTitleLabel;
        private System.Windows.Forms.ListBox CategoryListBox;
        private System.Windows.Forms.TextBox CategoryNameTextBox;
        private System.Windows.Forms.FlowLayoutPanel CategoryButtonsPanel;
        private System.Windows.Forms.Button AddCategoryButton;
        private System.Windows.Forms.Button RenameCategoryButton;
        private System.Windows.Forms.Label LocationTitleLabel;
        private System.Windows.Forms.ListBox LocationListBox;
        private System.Windows.Forms.TextBox LocationNameTextBox;
        private System.Windows.Forms.FlowLayoutPanel LocationButtonsPanel;
        private System.Windows.Forms.Button AddLocationButton;
        private System.Windows.Forms.Button RenameLocationButton;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button CloseDialogButton;
    }
}
