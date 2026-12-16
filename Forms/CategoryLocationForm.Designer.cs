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
            this.ListsLayout.RowCount = 4;
            this.ListsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.ListsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ListsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.ListsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.ListsLayout.Controls.Add(this.CategoryTitleLabel, 0, 0);
            this.ListsLayout.Controls.Add(this.CategoryListBox, 0, 1);
            this.ListsLayout.Controls.Add(this.CategoryNameTextBox, 0, 2);
            this.ListsLayout.Controls.Add(this.CategoryButtonsPanel, 0, 3);
            this.ListsLayout.Controls.Add(this.LocationTitleLabel, 1, 0);
            this.ListsLayout.Controls.Add(this.LocationListBox, 1, 1);
            this.ListsLayout.Controls.Add(this.LocationNameTextBox, 1, 2);
            this.ListsLayout.Controls.Add(this.LocationButtonsPanel, 1, 3);
            this.ListsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ListsLayout.Padding = new System.Windows.Forms.Padding(16, 8, 8, 8);
            this.ListsLayout.Name = "ListsLayout";
            this.ListsLayout.TabIndex = 0;
            //
            // CategoryTitleLabel
            //
            this.CategoryTitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CategoryTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F);
            this.CategoryTitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.CategoryTitleLabel.Text = "Categories";
            this.CategoryTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.CategoryTitleLabel.Name = "CategoryTitleLabel";
            this.CategoryTitleLabel.TabIndex = 1;
            //
            // CategoryListBox
            //
            this.CategoryListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CategoryListBox.FormattingEnabled = true;
            this.CategoryListBox.IntegralHeight = false;
            this.CategoryListBox.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.CategoryListBox.SelectedIndexChanged += new System.EventHandler(this.CategoryListBox_SelectedIndexChanged);
            this.CategoryListBox.Name = "CategoryListBox";
            this.CategoryListBox.TabIndex = 2;
            //
            // CategoryNameTextBox
            //
            this.CategoryNameTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CategoryNameTextBox.Margin = new System.Windows.Forms.Padding(3, 8, 12, 3);
            this.CategoryNameTextBox.MaxLength = 100;
            this.CategoryNameTextBox.Name = "CategoryNameTextBox";
            this.CategoryNameTextBox.TabIndex = 3;
            //
            // CategoryButtonsPanel
            //
            this.CategoryButtonsPanel.Controls.Add(this.AddCategoryButton);
            this.CategoryButtonsPanel.Controls.Add(this.RenameCategoryButton);
            this.CategoryButtonsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CategoryButtonsPanel.Margin = new System.Windows.Forms.Padding(3);
            this.CategoryButtonsPanel.Name = "CategoryButtonsPanel";
            this.CategoryButtonsPanel.TabIndex = 4;
            //
            // AddCategoryButton
            //
            this.AddCategoryButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.AddCategoryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddCategoryButton.FlatAppearance.BorderSize = 0;
            this.AddCategoryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddCategoryButton.ForeColor = System.Drawing.Color.White;
            this.AddCategoryButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.AddCategoryButton.Size = new System.Drawing.Size(100, 38);
            this.AddCategoryButton.Text = "Add";
            this.AddCategoryButton.UseVisualStyleBackColor = false;
            this.AddCategoryButton.Click += new System.EventHandler(this.AddCategoryButton_Click);
            this.AddCategoryButton.Name = "AddCategoryButton";
            this.AddCategoryButton.TabIndex = 5;
            //
            // RenameCategoryButton
            //
            this.RenameCategoryButton.BackColor = System.Drawing.Color.White;
            this.RenameCategoryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RenameCategoryButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.RenameCategoryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RenameCategoryButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.RenameCategoryButton.Margin = new System.Windows.Forms.Padding(0);
            this.RenameCategoryButton.Size = new System.Drawing.Size(100, 38);
            this.RenameCategoryButton.Text = "Rename";
            this.RenameCategoryButton.UseVisualStyleBackColor = false;
            this.RenameCategoryButton.Click += new System.EventHandler(this.RenameCategoryButton_Click);
            this.RenameCategoryButton.Name = "RenameCategoryButton";
            this.RenameCategoryButton.TabIndex = 6;
            //
            // LocationTitleLabel
            //
            this.LocationTitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LocationTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F);
            this.LocationTitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.LocationTitleLabel.Text = "Storage Locations";
            this.LocationTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LocationTitleLabel.Name = "LocationTitleLabel";
            this.LocationTitleLabel.TabIndex = 7;
            //
            // LocationListBox
            //
            this.LocationListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LocationListBox.FormattingEnabled = true;
            this.LocationListBox.IntegralHeight = false;
            this.LocationListBox.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.LocationListBox.SelectedIndexChanged += new System.EventHandler(this.LocationListBox_SelectedIndexChanged);
            this.LocationListBox.Name = "LocationListBox";
            this.LocationListBox.TabIndex = 8;
            //
            // LocationNameTextBox
            //
            this.LocationNameTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LocationNameTextBox.Margin = new System.Windows.Forms.Padding(3, 8, 12, 3);
            this.LocationNameTextBox.MaxLength = 100;
            this.LocationNameTextBox.Name = "LocationNameTextBox";
            this.LocationNameTextBox.TabIndex = 9;
            //
            // LocationButtonsPanel
            //
            this.LocationButtonsPanel.Controls.Add(this.AddLocationButton);
            this.LocationButtonsPanel.Controls.Add(this.RenameLocationButton);
            this.LocationButtonsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LocationButtonsPanel.Margin = new System.Windows.Forms.Padding(3);
            this.LocationButtonsPanel.Name = "LocationButtonsPanel";
            this.LocationButtonsPanel.TabIndex = 10;
            //
            // AddLocationButton
            //
            this.AddLocationButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.AddLocationButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddLocationButton.FlatAppearance.BorderSize = 0;
            this.AddLocationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddLocationButton.ForeColor = System.Drawing.Color.White;
            this.AddLocationButton.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.AddLocationButton.Size = new System.Drawing.Size(100, 38);
            this.AddLocationButton.Text = "Add";
            this.AddLocationButton.UseVisualStyleBackColor = false;
            this.AddLocationButton.Click += new System.EventHandler(this.AddLocationButton_Click);
            this.AddLocationButton.Name = "AddLocationButton";
            this.AddLocationButton.TabIndex = 11;
            //
            // RenameLocationButton
            //
            this.RenameLocationButton.BackColor = System.Drawing.Color.White;
            this.RenameLocationButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RenameLocationButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.RenameLocationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RenameLocationButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.RenameLocationButton.Margin = new System.Windows.Forms.Padding(0);
            this.RenameLocationButton.Size = new System.Drawing.Size(100, 38);
            this.RenameLocationButton.Text = "Rename";
            this.RenameLocationButton.UseVisualStyleBackColor = false;
            this.RenameLocationButton.Click += new System.EventHandler(this.RenameLocationButton_Click);
            this.RenameLocationButton.Name = "RenameLocationButton";
            this.RenameLocationButton.TabIndex = 12;
            //
            // ButtonFlowPanel
            //
            this.ButtonFlowPanel.Controls.Add(this.CloseDialogButton);
            this.ButtonFlowPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ButtonFlowPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.ButtonFlowPanel.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.ButtonFlowPanel.Size = new System.Drawing.Size(100, 62);
            this.ButtonFlowPanel.Name = "ButtonFlowPanel";
            this.ButtonFlowPanel.TabIndex = 13;
            //
            // CloseDialogButton
            //
            this.CloseDialogButton.BackColor = System.Drawing.Color.White;
            this.CloseDialogButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseDialogButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseDialogButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.CloseDialogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CloseDialogButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.CloseDialogButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.CloseDialogButton.Size = new System.Drawing.Size(110, 38);
            this.CloseDialogButton.Text = "Close";
            this.CloseDialogButton.UseVisualStyleBackColor = false;
            this.CloseDialogButton.Name = "CloseDialogButton";
            this.CloseDialogButton.TabIndex = 14;
            //
            // CategoryLocationForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CloseDialogButton;
            this.ClientSize = new System.Drawing.Size(700, 500);
            this.Controls.Add(this.ListsLayout);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CategoryLocationForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Categories & Locations";
            this.ListsLayout.ResumeLayout(false);
            this.ListsLayout.PerformLayout();
            this.CategoryButtonsPanel.ResumeLayout(false);
            this.CategoryButtonsPanel.PerformLayout();
            this.LocationButtonsPanel.ResumeLayout(false);
            this.LocationButtonsPanel.PerformLayout();
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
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
