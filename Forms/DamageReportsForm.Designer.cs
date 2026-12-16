namespace EquipCheckoutMaintenance_System
{
    partial class DamageReportsForm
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
            this.ShowResolvedCheckBox = new System.Windows.Forms.CheckBox();
            this.ReportsGrid = new System.Windows.Forms.DataGridView();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BorrowerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IssueColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NotesColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChargeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.OpenReportButton = new System.Windows.Forms.Button();
            this.CancelDialogButton = new System.Windows.Forms.Button();
            this.ButtonFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReportsGrid)).BeginInit();
            this.SuspendLayout();
            //
            // ShowResolvedCheckBox
            //
            this.ShowResolvedCheckBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.ShowResolvedCheckBox.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.ShowResolvedCheckBox.Size = new System.Drawing.Size(1020, 44);
            this.ShowResolvedCheckBox.Text = "Show resolved reports";
            this.ShowResolvedCheckBox.UseVisualStyleBackColor = true;
            this.ShowResolvedCheckBox.CheckedChanged += new System.EventHandler(this.ShowResolvedCheckBox_CheckedChanged);
            this.ShowResolvedCheckBox.Name = "ShowResolvedCheckBox";
            this.ShowResolvedCheckBox.TabIndex = 0;
            //
            // ReportsGrid
            //
            this.ReportsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DateColumn,
            this.ItemColumn,
            this.BorrowerColumn,
            this.IssueColumn,
            this.QuantityColumn,
            this.NotesColumn,
            this.StatusColumn,
            this.ChargeColumn});
            this.ReportsGrid.AllowUserToAddRows = false;
            this.ReportsGrid.AllowUserToDeleteRows = false;
            this.ReportsGrid.AllowUserToResizeRows = false;
            this.ReportsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ReportsGrid.BackgroundColor = System.Drawing.Color.White;
            this.ReportsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ReportsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReportsGrid.MultiSelect = false;
            this.ReportsGrid.ReadOnly = true;
            this.ReportsGrid.RowHeadersVisible = false;
            this.ReportsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ReportsGrid.SelectionChanged += new System.EventHandler(this.ReportsGrid_SelectionChanged);
            this.ReportsGrid.Name = "ReportsGrid";
            this.ReportsGrid.TabIndex = 1;
            //
            // DateColumn
            //
            this.DateColumn.FillWeight = 80F;
            this.DateColumn.HeaderText = "Returned";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.Name = "DateColumn";
            //
            // ItemColumn
            //
            this.ItemColumn.FillWeight = 160F;
            this.ItemColumn.HeaderText = "Equipment";
            this.ItemColumn.ReadOnly = true;
            this.ItemColumn.Name = "ItemColumn";
            //
            // BorrowerColumn
            //
            this.BorrowerColumn.FillWeight = 95F;
            this.BorrowerColumn.HeaderText = "Borrower";
            this.BorrowerColumn.ReadOnly = true;
            this.BorrowerColumn.Name = "BorrowerColumn";
            //
            // IssueColumn
            //
            this.IssueColumn.FillWeight = 95F;
            this.IssueColumn.HeaderText = "Issue";
            this.IssueColumn.ReadOnly = true;
            this.IssueColumn.Name = "IssueColumn";
            //
            // QuantityColumn
            //
            this.QuantityColumn.FillWeight = 45F;
            this.QuantityColumn.HeaderText = "Units";
            this.QuantityColumn.ReadOnly = true;
            this.QuantityColumn.Name = "QuantityColumn";
            //
            // NotesColumn
            //
            this.NotesColumn.FillWeight = 170F;
            this.NotesColumn.HeaderText = "Notes";
            this.NotesColumn.ReadOnly = true;
            this.NotesColumn.Name = "NotesColumn";
            //
            // StatusColumn
            //
            this.StatusColumn.FillWeight = 100F;
            this.StatusColumn.HeaderText = "Status";
            this.StatusColumn.ReadOnly = true;
            this.StatusColumn.Name = "StatusColumn";
            //
            // ChargeColumn
            //
            this.ChargeColumn.FillWeight = 70F;
            this.ChargeColumn.HeaderText = "Charge";
            this.ChargeColumn.ReadOnly = true;
            this.ChargeColumn.Name = "ChargeColumn";
            //
            // ButtonFlowPanel
            //
            this.ButtonFlowPanel.Controls.Add(this.CancelDialogButton);
            this.ButtonFlowPanel.Controls.Add(this.OpenReportButton);
            this.ButtonFlowPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ButtonFlowPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.ButtonFlowPanel.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.ButtonFlowPanel.Size = new System.Drawing.Size(100, 62);
            this.ButtonFlowPanel.Name = "ButtonFlowPanel";
            this.ButtonFlowPanel.TabIndex = 2;
            //
            // OpenReportButton
            //
            this.OpenReportButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.OpenReportButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.OpenReportButton.FlatAppearance.BorderSize = 0;
            this.OpenReportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OpenReportButton.ForeColor = System.Drawing.Color.White;
            this.OpenReportButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.OpenReportButton.Size = new System.Drawing.Size(130, 38);
            this.OpenReportButton.Text = "Resolve...";
            this.OpenReportButton.UseVisualStyleBackColor = false;
            this.OpenReportButton.Click += new System.EventHandler(this.OpenReportButton_Click);
            this.OpenReportButton.Name = "OpenReportButton";
            this.OpenReportButton.TabIndex = 3;
            //
            // CancelDialogButton
            //
            this.CancelDialogButton.BackColor = System.Drawing.Color.White;
            this.CancelDialogButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CancelDialogButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelDialogButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.CancelDialogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelDialogButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.CancelDialogButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.CancelDialogButton.Size = new System.Drawing.Size(110, 38);
            this.CancelDialogButton.Text = "Close";
            this.CancelDialogButton.UseVisualStyleBackColor = false;
            this.CancelDialogButton.Name = "CancelDialogButton";
            this.CancelDialogButton.TabIndex = 4;
            //
            // DamageReportsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CancelDialogButton;
            this.ClientSize = new System.Drawing.Size(1020, 500);
            this.Controls.Add(this.ReportsGrid);
            this.Controls.Add(this.ShowResolvedCheckBox);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DamageReportsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Damage Reports";
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReportsGrid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.CheckBox ShowResolvedCheckBox;
        private System.Windows.Forms.DataGridView ReportsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BorrowerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IssueColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NotesColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StatusColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ChargeColumn;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button OpenReportButton;
        private System.Windows.Forms.Button CancelDialogButton;
    }
}
