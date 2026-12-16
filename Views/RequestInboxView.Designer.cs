namespace EquipCheckoutMaintenance_System
{
    partial class RequestInboxView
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
            this.ListLayout = new System.Windows.Forms.TableLayoutPanel();
            this.FilterFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.StatusFilterLabel = new System.Windows.Forms.Label();
            this.StatusFilterComboBox = new System.Windows.Forms.ComboBox();
            this.RefreshButton = new System.Windows.Forms.Button();
            this.RequestsGrid = new System.Windows.Forms.DataGridView();
            this.ResponseCardPanel = new System.Windows.Forms.Panel();
            this.ResponseLayout = new System.Windows.Forms.TableLayoutPanel();
            this.DetailsHeaderLabel = new System.Windows.Forms.Label();
            this.DetailsTextBox = new System.Windows.Forms.TextBox();
            this.ResponseLabel = new System.Windows.Forms.Label();
            this.ResponseTextBox = new System.Windows.Forms.TextBox();
            this.ResponseButtonsFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.ApproveButton = new System.Windows.Forms.Button();
            this.DeclineButton = new System.Windows.Forms.Button();
            this.ResponseErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.SentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BorrowerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubjectColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EquipmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RootLayout.SuspendLayout();
            this.ListLayout.SuspendLayout();
            this.FilterFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.RequestsGrid)).BeginInit();
            this.ResponseCardPanel.SuspendLayout();
            this.ResponseLayout.SuspendLayout();
            this.ResponseButtonsFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ResponseErrorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // RootLayout
            //
            this.RootLayout.ColumnCount = 2;
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.RootLayout.Controls.Add(this.ListLayout, 0, 0);
            this.RootLayout.Controls.Add(this.ResponseCardPanel, 1, 0);
            this.RootLayout.RowCount = 1;
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.RootLayout.Name = "RootLayout";
            this.RootLayout.TabIndex = 0;
            //
            // ListLayout
            //
            this.ListLayout.ColumnCount = 1;
            this.ListLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ListLayout.Controls.Add(this.FilterFlowPanel, 0, 0);
            this.ListLayout.Controls.Add(this.RequestsGrid, 0, 1);
            this.ListLayout.RowCount = 2;
            this.ListLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ListLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ListLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ListLayout.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.ListLayout.Name = "ListLayout";
            this.ListLayout.TabIndex = 0;
            //
            // FilterFlowPanel
            //
            this.FilterFlowPanel.Controls.Add(this.StatusFilterLabel);
            this.FilterFlowPanel.Controls.Add(this.StatusFilterComboBox);
            this.FilterFlowPanel.Controls.Add(this.RefreshButton);
            this.FilterFlowPanel.AutoSize = true;
            this.FilterFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.FilterFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FilterFlowPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.FilterFlowPanel.BackColor = System.Drawing.Color.White;
            this.FilterFlowPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.FilterFlowPanel.Name = "FilterFlowPanel";
            this.FilterFlowPanel.TabIndex = 0;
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
            this.StatusFilterComboBox.Items.AddRange(new object[] {
            "All",
            "Pending",
            "Approved",
            "Declined",
            "Cancelled"});
            this.StatusFilterComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.StatusFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.StatusFilterComboBox.FormattingEnabled = true;
            this.StatusFilterComboBox.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.StatusFilterComboBox.Size = new System.Drawing.Size(140, 25);
            this.StatusFilterComboBox.Name = "StatusFilterComboBox";
            this.StatusFilterComboBox.TabIndex = 1;
            this.StatusFilterComboBox.SelectedIndexChanged += new System.EventHandler(this.StatusFilterComboBox_SelectedIndexChanged);
            //
            // RefreshButton
            //
            this.RefreshButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.RefreshButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RefreshButton.FlatAppearance.BorderSize = 0;
            this.RefreshButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RefreshButton.ForeColor = System.Drawing.Color.White;
            this.RefreshButton.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.RefreshButton.Size = new System.Drawing.Size(100, 34);
            this.RefreshButton.UseVisualStyleBackColor = false;
            this.RefreshButton.Name = "RefreshButton";
            this.RefreshButton.TabIndex = 2;
            this.RefreshButton.Text = "Refresh";
            this.RefreshButton.Click += new System.EventHandler(this.RefreshButton_Click);
            //
            // RequestsGrid
            //
            this.RequestsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SentColumn,
            this.BorrowerColumn,
            this.SubjectColumn,
            this.EquipmentColumn,
            this.StatusColumn});
            this.RequestsGrid.AllowUserToAddRows = false;
            this.RequestsGrid.AllowUserToDeleteRows = false;
            this.RequestsGrid.AllowUserToResizeRows = false;
            this.RequestsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.RequestsGrid.BackgroundColor = System.Drawing.Color.White;
            this.RequestsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.RequestsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RequestsGrid.Margin = new System.Windows.Forms.Padding(0);
            this.RequestsGrid.MultiSelect = false;
            this.RequestsGrid.ReadOnly = true;
            this.RequestsGrid.RowHeadersVisible = false;
            this.RequestsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.RequestsGrid.Name = "RequestsGrid";
            this.RequestsGrid.TabIndex = 1;
            this.RequestsGrid.SelectionChanged += new System.EventHandler(this.RequestsGrid_SelectionChanged);
            //
            // ResponseCardPanel
            //
            this.ResponseCardPanel.Controls.Add(this.ResponseLayout);
            this.ResponseCardPanel.BackColor = System.Drawing.Color.White;
            this.ResponseCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ResponseCardPanel.Margin = new System.Windows.Forms.Padding(0);
            this.ResponseCardPanel.Padding = new System.Windows.Forms.Padding(18);
            this.ResponseCardPanel.Name = "ResponseCardPanel";
            this.ResponseCardPanel.TabIndex = 1;
            //
            // ResponseLayout
            //
            this.ResponseLayout.ColumnCount = 1;
            this.ResponseLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ResponseLayout.Controls.Add(this.DetailsHeaderLabel, 0, 0);
            this.ResponseLayout.Controls.Add(this.DetailsTextBox, 0, 1);
            this.ResponseLayout.Controls.Add(this.ResponseLabel, 0, 2);
            this.ResponseLayout.Controls.Add(this.ResponseTextBox, 0, 3);
            this.ResponseLayout.Controls.Add(this.ResponseButtonsFlowPanel, 0, 4);
            this.ResponseLayout.RowCount = 5;
            this.ResponseLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ResponseLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ResponseLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ResponseLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.ResponseLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ResponseLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ResponseLayout.Margin = new System.Windows.Forms.Padding(0);
            this.ResponseLayout.Name = "ResponseLayout";
            this.ResponseLayout.TabIndex = 0;
            //
            // DetailsHeaderLabel
            //
            this.DetailsHeaderLabel.AutoSize = true;
            this.DetailsHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.DetailsHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.DetailsHeaderLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.DetailsHeaderLabel.Name = "DetailsHeaderLabel";
            this.DetailsHeaderLabel.TabIndex = 0;
            this.DetailsHeaderLabel.Text = "Request Details";
            //
            // DetailsTextBox
            //
            this.DetailsTextBox.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.DetailsTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DetailsTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DetailsTextBox.Multiline = true;
            this.DetailsTextBox.ReadOnly = true;
            this.DetailsTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.DetailsTextBox.TabStop = false;
            this.DetailsTextBox.Name = "DetailsTextBox";
            this.DetailsTextBox.TabIndex = 1;
            //
            // ResponseLabel
            //
            this.ResponseLabel.AutoSize = true;
            this.ResponseLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.ResponseLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.ResponseLabel.Name = "ResponseLabel";
            this.ResponseLabel.TabIndex = 2;
            this.ResponseLabel.Text = "Reply (required when declining)";
            //
            // ResponseTextBox
            //
            this.ResponseTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ResponseTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.ResponseTextBox.MaxLength = 500;
            this.ResponseTextBox.Multiline = true;
            this.ResponseTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.ResponseTextBox.Name = "ResponseTextBox";
            this.ResponseTextBox.TabIndex = 3;
            //
            // ResponseButtonsFlowPanel
            //
            this.ResponseButtonsFlowPanel.Controls.Add(this.ApproveButton);
            this.ResponseButtonsFlowPanel.Controls.Add(this.DeclineButton);
            this.ResponseButtonsFlowPanel.AutoSize = true;
            this.ResponseButtonsFlowPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ResponseButtonsFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ResponseButtonsFlowPanel.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.ResponseButtonsFlowPanel.Name = "ResponseButtonsFlowPanel";
            this.ResponseButtonsFlowPanel.TabIndex = 4;
            //
            // ApproveButton
            //
            this.ApproveButton.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.ApproveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ApproveButton.FlatAppearance.BorderSize = 0;
            this.ApproveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ApproveButton.ForeColor = System.Drawing.Color.White;
            this.ApproveButton.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.ApproveButton.Size = new System.Drawing.Size(110, 34);
            this.ApproveButton.UseVisualStyleBackColor = false;
            this.ApproveButton.Name = "ApproveButton";
            this.ApproveButton.TabIndex = 0;
            this.ApproveButton.Text = "Approve";
            this.ApproveButton.Click += new System.EventHandler(this.ApproveButton_Click);
            //
            // DeclineButton
            //
            this.DeclineButton.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.DeclineButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DeclineButton.FlatAppearance.BorderSize = 0;
            this.DeclineButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeclineButton.ForeColor = System.Drawing.Color.White;
            this.DeclineButton.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.DeclineButton.Size = new System.Drawing.Size(110, 34);
            this.DeclineButton.UseVisualStyleBackColor = false;
            this.DeclineButton.Name = "DeclineButton";
            this.DeclineButton.TabIndex = 1;
            this.DeclineButton.Text = "Decline";
            this.DeclineButton.Click += new System.EventHandler(this.DeclineButton_Click);
            //
            // ResponseErrorProvider
            //
            this.ResponseErrorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.ResponseErrorProvider.ContainerControl = this;
            //
            // SentColumn
            //
            this.SentColumn.FillWeight = 85F;
            this.SentColumn.HeaderText = "Sent";
            this.SentColumn.MinimumWidth = 105;
            this.SentColumn.Name = "SentColumn";
            this.SentColumn.ReadOnly = true;
            //
            // BorrowerColumn
            //
            this.BorrowerColumn.FillWeight = 120F;
            this.BorrowerColumn.HeaderText = "Borrower";
            this.BorrowerColumn.Name = "BorrowerColumn";
            this.BorrowerColumn.ReadOnly = true;
            //
            // SubjectColumn
            //
            this.SubjectColumn.FillWeight = 140F;
            this.SubjectColumn.HeaderText = "Subject";
            this.SubjectColumn.Name = "SubjectColumn";
            this.SubjectColumn.ReadOnly = true;
            //
            // EquipmentColumn
            //
            this.EquipmentColumn.FillWeight = 120F;
            this.EquipmentColumn.HeaderText = "Equipment";
            this.EquipmentColumn.Name = "EquipmentColumn";
            this.EquipmentColumn.ReadOnly = true;
            //
            // StatusColumn
            //
            this.StatusColumn.FillWeight = 90F;
            this.StatusColumn.HeaderText = "Status";
            this.StatusColumn.Name = "StatusColumn";
            this.StatusColumn.ReadOnly = true;
            //
            // RequestInboxView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.RootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "RequestInboxView";
            this.Size = new System.Drawing.Size(1080, 680);
            this.RootLayout.ResumeLayout(false);
            this.RootLayout.PerformLayout();
            this.ListLayout.ResumeLayout(false);
            this.ListLayout.PerformLayout();
            this.FilterFlowPanel.ResumeLayout(false);
            this.FilterFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.RequestsGrid)).EndInit();
            this.ResponseCardPanel.ResumeLayout(false);
            this.ResponseCardPanel.PerformLayout();
            this.ResponseLayout.ResumeLayout(false);
            this.ResponseLayout.PerformLayout();
            this.ResponseButtonsFlowPanel.ResumeLayout(false);
            this.ResponseButtonsFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ResponseErrorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel RootLayout;
        private System.Windows.Forms.TableLayoutPanel ListLayout;
        private System.Windows.Forms.FlowLayoutPanel FilterFlowPanel;
        private System.Windows.Forms.Label StatusFilterLabel;
        private System.Windows.Forms.ComboBox StatusFilterComboBox;
        private System.Windows.Forms.Button RefreshButton;
        private System.Windows.Forms.DataGridView RequestsGrid;
        private System.Windows.Forms.Panel ResponseCardPanel;
        private System.Windows.Forms.TableLayoutPanel ResponseLayout;
        private System.Windows.Forms.Label DetailsHeaderLabel;
        private System.Windows.Forms.TextBox DetailsTextBox;
        private System.Windows.Forms.Label ResponseLabel;
        private System.Windows.Forms.TextBox ResponseTextBox;
        private System.Windows.Forms.FlowLayoutPanel ResponseButtonsFlowPanel;
        private System.Windows.Forms.Button ApproveButton;
        private System.Windows.Forms.Button DeclineButton;
        private System.Windows.Forms.ErrorProvider ResponseErrorProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn SentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BorrowerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubjectColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn EquipmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StatusColumn;
    }
}
