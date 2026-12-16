namespace EquipCheckoutMaintenance_System
{
    partial class EquipmentHistoryForm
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
            this.ItemLabel = new System.Windows.Forms.Label();
            this.HistoryGrid = new System.Windows.Forms.DataGridView();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EventColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChangeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReasonColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RecordedByColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.CloseDialogButton = new System.Windows.Forms.Button();
            this.ButtonFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HistoryGrid)).BeginInit();
            this.SuspendLayout();
            //
            // ItemLabel
            //
            this.ItemLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.ItemLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.ItemLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ItemLabel.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.ItemLabel.Size = new System.Drawing.Size(980, 56);
            this.ItemLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ItemLabel.Name = "ItemLabel";
            this.ItemLabel.TabIndex = 0;
            //
            // HistoryGrid
            //
            this.HistoryGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DateColumn,
            this.EventColumn,
            this.ChangeColumn,
            this.ReasonColumn,
            this.RecordedByColumn});
            this.HistoryGrid.AllowUserToAddRows = false;
            this.HistoryGrid.AllowUserToDeleteRows = false;
            this.HistoryGrid.AllowUserToResizeRows = false;
            this.HistoryGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.HistoryGrid.BackgroundColor = System.Drawing.Color.White;
            this.HistoryGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.HistoryGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HistoryGrid.MultiSelect = false;
            this.HistoryGrid.ReadOnly = true;
            this.HistoryGrid.RowHeadersVisible = false;
            this.HistoryGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.HistoryGrid.Name = "HistoryGrid";
            this.HistoryGrid.TabIndex = 1;
            //
            // DateColumn
            //
            this.DateColumn.FillWeight = 80F;
            this.DateColumn.HeaderText = "Date";
            this.DateColumn.ReadOnly = true;
            this.DateColumn.Name = "DateColumn";
            //
            // EventColumn
            //
            this.EventColumn.FillWeight = 95F;
            this.EventColumn.HeaderText = "Event";
            this.EventColumn.ReadOnly = true;
            this.EventColumn.Name = "EventColumn";
            //
            // ChangeColumn
            //
            this.ChangeColumn.FillWeight = 190F;
            this.ChangeColumn.HeaderText = "Change";
            this.ChangeColumn.ReadOnly = true;
            this.ChangeColumn.Name = "ChangeColumn";
            //
            // ReasonColumn
            //
            this.ReasonColumn.FillWeight = 190F;
            this.ReasonColumn.HeaderText = "Reason";
            this.ReasonColumn.ReadOnly = true;
            this.ReasonColumn.Name = "ReasonColumn";
            //
            // RecordedByColumn
            //
            this.RecordedByColumn.FillWeight = 100F;
            this.RecordedByColumn.HeaderText = "Recorded By";
            this.RecordedByColumn.ReadOnly = true;
            this.RecordedByColumn.Name = "RecordedByColumn";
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
            this.ButtonFlowPanel.TabIndex = 2;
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
            this.CloseDialogButton.TabIndex = 3;
            //
            // EquipmentHistoryForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CloseDialogButton;
            this.ClientSize = new System.Drawing.Size(980, 500);
            this.Controls.Add(this.HistoryGrid);
            this.Controls.Add(this.ItemLabel);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EquipmentHistoryForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Equipment History";
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HistoryGrid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label ItemLabel;
        private System.Windows.Forms.DataGridView HistoryGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn EventColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ChangeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReasonColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RecordedByColumn;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button CloseDialogButton;
    }
}
