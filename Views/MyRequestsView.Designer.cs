namespace EquipCheckoutMaintenance_System
{
    partial class MyRequestsView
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
            this.NewRequestCardPanel = new System.Windows.Forms.Panel();
            this.NewRequestLayout = new System.Windows.Forms.TableLayoutPanel();
            this.NewRequestHeaderLabel = new System.Windows.Forms.Label();
            this.EquipmentLabel = new System.Windows.Forms.Label();
            this.EquipmentComboBox = new System.Windows.Forms.ComboBox();
            this.OtherEquipmentLabel = new System.Windows.Forms.Label();
            this.OtherEquipmentTextBox = new System.Windows.Forms.TextBox();
            this.SubjectLabel = new System.Windows.Forms.Label();
            this.SubjectTextBox = new System.Windows.Forms.TextBox();
            this.MessageLabel = new System.Windows.Forms.Label();
            this.MessageTextBox = new System.Windows.Forms.TextBox();
            this.SendButton = new System.Windows.Forms.Button();
            this.ListCardPanel = new System.Windows.Forms.Panel();
            this.ListLayout = new System.Windows.Forms.TableLayoutPanel();
            this.ListHeaderLabel = new System.Windows.Forms.Label();
            this.RequestsGrid = new System.Windows.Forms.DataGridView();
            this.DetailsLabel = new System.Windows.Forms.Label();
            this.DetailsTextBox = new System.Windows.Forms.TextBox();
            this.CancelRequestButton = new System.Windows.Forms.Button();
            this.RequestErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.SentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubjectColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EquipmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RespondedByColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RespondedAtColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RootLayout.SuspendLayout();
            this.NewRequestCardPanel.SuspendLayout();
            this.NewRequestLayout.SuspendLayout();
            this.ListCardPanel.SuspendLayout();
            this.ListLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.RequestsGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RequestErrorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // RootLayout
            //
            this.RootLayout.ColumnCount = 2;
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.RootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
            this.RootLayout.Controls.Add(this.NewRequestCardPanel, 0, 0);
            this.RootLayout.Controls.Add(this.ListCardPanel, 1, 0);
            this.RootLayout.RowCount = 1;
            this.RootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.RootLayout.Name = "RootLayout";
            this.RootLayout.TabIndex = 0;
            //
            // NewRequestCardPanel
            //
            this.NewRequestCardPanel.Controls.Add(this.NewRequestLayout);
            this.NewRequestCardPanel.BackColor = System.Drawing.Color.White;
            this.NewRequestCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NewRequestCardPanel.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.NewRequestCardPanel.Padding = new System.Windows.Forms.Padding(18);
            this.NewRequestCardPanel.Name = "NewRequestCardPanel";
            this.NewRequestCardPanel.TabIndex = 0;
            //
            // NewRequestLayout
            //
            this.NewRequestLayout.ColumnCount = 1;
            this.NewRequestLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.NewRequestLayout.Controls.Add(this.NewRequestHeaderLabel, 0, 0);
            this.NewRequestLayout.Controls.Add(this.EquipmentLabel, 0, 1);
            this.NewRequestLayout.Controls.Add(this.EquipmentComboBox, 0, 2);
            this.NewRequestLayout.Controls.Add(this.OtherEquipmentLabel, 0, 3);
            this.NewRequestLayout.Controls.Add(this.OtherEquipmentTextBox, 0, 4);
            this.NewRequestLayout.Controls.Add(this.SubjectLabel, 0, 5);
            this.NewRequestLayout.Controls.Add(this.SubjectTextBox, 0, 6);
            this.NewRequestLayout.Controls.Add(this.MessageLabel, 0, 7);
            this.NewRequestLayout.Controls.Add(this.MessageTextBox, 0, 8);
            this.NewRequestLayout.Controls.Add(this.SendButton, 0, 9);
            this.NewRequestLayout.RowCount = 10;
            this.NewRequestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.NewRequestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.NewRequestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.NewRequestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.NewRequestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.NewRequestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.NewRequestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.NewRequestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.NewRequestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.NewRequestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.NewRequestLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NewRequestLayout.Margin = new System.Windows.Forms.Padding(0);
            this.NewRequestLayout.Name = "NewRequestLayout";
            this.NewRequestLayout.TabIndex = 0;
            //
            // NewRequestHeaderLabel
            //
            this.NewRequestHeaderLabel.AutoSize = true;
            this.NewRequestHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.NewRequestHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.NewRequestHeaderLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.NewRequestHeaderLabel.Name = "NewRequestHeaderLabel";
            this.NewRequestHeaderLabel.TabIndex = 0;
            this.NewRequestHeaderLabel.Text = "Ask the Admin";
            //
            // EquipmentLabel
            //
            this.EquipmentLabel.AutoSize = true;
            this.EquipmentLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.EquipmentLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.EquipmentLabel.Name = "EquipmentLabel";
            this.EquipmentLabel.TabIndex = 1;
            this.EquipmentLabel.Text = "Equipment (optional)";
            //
            // EquipmentComboBox
            //
            this.EquipmentComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.EquipmentComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.EquipmentComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EquipmentComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.EquipmentComboBox.FormattingEnabled = true;
            this.EquipmentComboBox.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.EquipmentComboBox.Name = "EquipmentComboBox";
            this.EquipmentComboBox.TabIndex = 2;
            this.EquipmentComboBox.SelectedIndexChanged += new System.EventHandler(this.EquipmentComboBox_SelectedIndexChanged);
            //
            // OtherEquipmentLabel
            //
            this.OtherEquipmentLabel.AutoSize = true;
            this.OtherEquipmentLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.OtherEquipmentLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.OtherEquipmentLabel.Name = "OtherEquipmentLabel";
            this.OtherEquipmentLabel.TabIndex = 3;
            this.OtherEquipmentLabel.Text = "Which equipment or type do you want?";
            //
            // OtherEquipmentTextBox
            //
            this.OtherEquipmentTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OtherEquipmentTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.OtherEquipmentTextBox.MaxLength = 150;
            this.OtherEquipmentTextBox.Name = "OtherEquipmentTextBox";
            this.OtherEquipmentTextBox.TabIndex = 4;
            //
            // SubjectLabel
            //
            this.SubjectLabel.AutoSize = true;
            this.SubjectLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.SubjectLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.SubjectLabel.Name = "SubjectLabel";
            this.SubjectLabel.TabIndex = 5;
            this.SubjectLabel.Text = "Subject (optional)";
            //
            // SubjectTextBox
            //
            this.SubjectTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SubjectTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.SubjectTextBox.MaxLength = 100;
            this.SubjectTextBox.Name = "SubjectTextBox";
            this.SubjectTextBox.TabIndex = 6;
            //
            // MessageLabel
            //
            this.MessageLabel.AutoSize = true;
            this.MessageLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.MessageLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.MessageLabel.Name = "MessageLabel";
            this.MessageLabel.TabIndex = 7;
            this.MessageLabel.Text = "Message";
            //
            // MessageTextBox
            //
            this.MessageTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MessageTextBox.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.MessageTextBox.MaxLength = 1000;
            this.MessageTextBox.Multiline = true;
            this.MessageTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.MessageTextBox.Name = "MessageTextBox";
            this.MessageTextBox.TabIndex = 8;
            //
            // SendButton
            //
            this.SendButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.SendButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SendButton.FlatAppearance.BorderSize = 0;
            this.SendButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SendButton.ForeColor = System.Drawing.Color.White;
            this.SendButton.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.SendButton.Size = new System.Drawing.Size(130, 34);
            this.SendButton.UseVisualStyleBackColor = false;
            this.SendButton.Name = "SendButton";
            this.SendButton.TabIndex = 9;
            this.SendButton.Text = "Send Request";
            this.SendButton.Click += new System.EventHandler(this.SendButton_Click);
            //
            // ListCardPanel
            //
            this.ListCardPanel.Controls.Add(this.ListLayout);
            this.ListCardPanel.BackColor = System.Drawing.Color.White;
            this.ListCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ListCardPanel.Margin = new System.Windows.Forms.Padding(0);
            this.ListCardPanel.Padding = new System.Windows.Forms.Padding(18);
            this.ListCardPanel.Name = "ListCardPanel";
            this.ListCardPanel.TabIndex = 1;
            //
            // ListLayout
            //
            this.ListLayout.ColumnCount = 1;
            this.ListLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ListLayout.Controls.Add(this.ListHeaderLabel, 0, 0);
            this.ListLayout.Controls.Add(this.RequestsGrid, 0, 1);
            this.ListLayout.Controls.Add(this.DetailsLabel, 0, 2);
            this.ListLayout.Controls.Add(this.DetailsTextBox, 0, 3);
            this.ListLayout.Controls.Add(this.CancelRequestButton, 0, 4);
            this.ListLayout.RowCount = 5;
            this.ListLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ListLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.ListLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ListLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.ListLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ListLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ListLayout.Margin = new System.Windows.Forms.Padding(0);
            this.ListLayout.Name = "ListLayout";
            this.ListLayout.TabIndex = 0;
            //
            // ListHeaderLabel
            //
            this.ListHeaderLabel.AutoSize = true;
            this.ListHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.ListHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ListHeaderLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.ListHeaderLabel.Name = "ListHeaderLabel";
            this.ListHeaderLabel.TabIndex = 0;
            this.ListHeaderLabel.Text = "My Requests";
            //
            // RequestsGrid
            //
            this.RequestsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SentColumn,
            this.SubjectColumn,
            this.EquipmentColumn,
            this.StatusColumn,
            this.RespondedByColumn,
            this.RespondedAtColumn});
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
            // DetailsLabel
            //
            this.DetailsLabel.AutoSize = true;
            this.DetailsLabel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.DetailsLabel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.DetailsLabel.Name = "DetailsLabel";
            this.DetailsLabel.TabIndex = 2;
            this.DetailsLabel.Text = "Details and reply";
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
            this.DetailsTextBox.TabIndex = 3;
            //
            // CancelRequestButton
            //
            this.CancelRequestButton.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.CancelRequestButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CancelRequestButton.FlatAppearance.BorderSize = 0;
            this.CancelRequestButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelRequestButton.ForeColor = System.Drawing.Color.White;
            this.CancelRequestButton.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.CancelRequestButton.Size = new System.Drawing.Size(130, 34);
            this.CancelRequestButton.UseVisualStyleBackColor = false;
            this.CancelRequestButton.Name = "CancelRequestButton";
            this.CancelRequestButton.TabIndex = 4;
            this.CancelRequestButton.Text = "Cancel Request";
            this.CancelRequestButton.Click += new System.EventHandler(this.CancelRequestButton_Click);
            //
            // RequestErrorProvider
            //
            this.RequestErrorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.RequestErrorProvider.ContainerControl = this;
            //
            // SentColumn
            //
            this.SentColumn.FillWeight = 80F;
            this.SentColumn.HeaderText = "Sent";
            this.SentColumn.MinimumWidth = 105;
            this.SentColumn.Name = "SentColumn";
            this.SentColumn.ReadOnly = true;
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
            this.StatusColumn.FillWeight = 85F;
            this.StatusColumn.HeaderText = "Status";
            this.StatusColumn.MinimumWidth = 100;
            this.StatusColumn.Name = "StatusColumn";
            this.StatusColumn.ReadOnly = true;
            //
            // RespondedByColumn
            //
            this.RespondedByColumn.FillWeight = 110F;
            this.RespondedByColumn.HeaderText = "Answered By";
            this.RespondedByColumn.Name = "RespondedByColumn";
            this.RespondedByColumn.ReadOnly = true;
            //
            // RespondedAtColumn
            //
            this.RespondedAtColumn.FillWeight = 90F;
            this.RespondedAtColumn.HeaderText = "Answered On";
            this.RespondedAtColumn.MinimumWidth = 105;
            this.RespondedAtColumn.Name = "RespondedAtColumn";
            this.RespondedAtColumn.ReadOnly = true;
            //
            // MyRequestsView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.RootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "MyRequestsView";
            this.Size = new System.Drawing.Size(1080, 680);
            this.RootLayout.ResumeLayout(false);
            this.RootLayout.PerformLayout();
            this.NewRequestCardPanel.ResumeLayout(false);
            this.NewRequestCardPanel.PerformLayout();
            this.NewRequestLayout.ResumeLayout(false);
            this.NewRequestLayout.PerformLayout();
            this.ListCardPanel.ResumeLayout(false);
            this.ListCardPanel.PerformLayout();
            this.ListLayout.ResumeLayout(false);
            this.ListLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.RequestsGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RequestErrorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel RootLayout;
        private System.Windows.Forms.Panel NewRequestCardPanel;
        private System.Windows.Forms.TableLayoutPanel NewRequestLayout;
        private System.Windows.Forms.Label NewRequestHeaderLabel;
        private System.Windows.Forms.Label EquipmentLabel;
        private System.Windows.Forms.ComboBox EquipmentComboBox;
        private System.Windows.Forms.Label OtherEquipmentLabel;
        private System.Windows.Forms.TextBox OtherEquipmentTextBox;
        private System.Windows.Forms.Label SubjectLabel;
        private System.Windows.Forms.TextBox SubjectTextBox;
        private System.Windows.Forms.Label MessageLabel;
        private System.Windows.Forms.TextBox MessageTextBox;
        private System.Windows.Forms.Button SendButton;
        private System.Windows.Forms.Panel ListCardPanel;
        private System.Windows.Forms.TableLayoutPanel ListLayout;
        private System.Windows.Forms.Label ListHeaderLabel;
        private System.Windows.Forms.DataGridView RequestsGrid;
        private System.Windows.Forms.Label DetailsLabel;
        private System.Windows.Forms.TextBox DetailsTextBox;
        private System.Windows.Forms.Button CancelRequestButton;
        private System.Windows.Forms.ErrorProvider RequestErrorProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn SentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubjectColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn EquipmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StatusColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RespondedByColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RespondedAtColumn;
    }
}
