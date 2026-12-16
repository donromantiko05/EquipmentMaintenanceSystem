namespace EquipCheckoutMaintenance_System
{
    partial class CheckoutListForm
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
            this.TitleLabel = new System.Windows.Forms.Label();
            this.CheckoutsGrid = new System.Windows.Forms.DataGridView();
            this.SlipColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BorrowerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CheckoutDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DueDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OverdueDaysColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ButtonFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.ShowSlipButton = new System.Windows.Forms.Button();
            this.CloseDialogButton = new System.Windows.Forms.Button();
            this.ButtonFlowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CheckoutsGrid)).BeginInit();
            this.SuspendLayout();
            //
            // TitleLabel
            //
            this.TitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TitleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.TitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.TitleLabel.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.TitleLabel.Size = new System.Drawing.Size(980, 56);
            this.TitleLabel.Text = "Current and Past Checkouts";
            this.TitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.TabIndex = 0;
            //
            // CheckoutsGrid
            //
            this.CheckoutsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlipColumn,
            this.BorrowerColumn,
            this.ItemColumn,
            this.QuantityColumn,
            this.CheckoutDateColumn,
            this.DueDateColumn,
            this.StatusColumn,
            this.OverdueDaysColumn});
            this.CheckoutsGrid.AllowUserToAddRows = false;
            this.CheckoutsGrid.AllowUserToDeleteRows = false;
            this.CheckoutsGrid.AllowUserToResizeRows = false;
            this.CheckoutsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.CheckoutsGrid.BackgroundColor = System.Drawing.Color.White;
            this.CheckoutsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.CheckoutsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CheckoutsGrid.MultiSelect = false;
            this.CheckoutsGrid.ReadOnly = true;
            this.CheckoutsGrid.RowHeadersVisible = false;
            this.CheckoutsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.CheckoutsGrid.Name = "CheckoutsGrid";
            this.CheckoutsGrid.TabIndex = 1;
            //
            // SlipColumn
            //
            this.SlipColumn.FillWeight = 75F;
            this.SlipColumn.HeaderText = "Slip No.";
            this.SlipColumn.ReadOnly = true;
            this.SlipColumn.Name = "SlipColumn";
            //
            // BorrowerColumn
            //
            this.BorrowerColumn.FillWeight = 100F;
            this.BorrowerColumn.HeaderText = "Borrower";
            this.BorrowerColumn.ReadOnly = true;
            this.BorrowerColumn.Name = "BorrowerColumn";
            //
            // ItemColumn
            //
            this.ItemColumn.FillWeight = 170F;
            this.ItemColumn.HeaderText = "Equipment";
            this.ItemColumn.ReadOnly = true;
            this.ItemColumn.Name = "ItemColumn";
            //
            // QuantityColumn
            //
            this.QuantityColumn.FillWeight = 35F;
            this.QuantityColumn.HeaderText = "Qty";
            this.QuantityColumn.ReadOnly = true;
            this.QuantityColumn.Name = "QuantityColumn";
            //
            // CheckoutDateColumn
            //
            this.CheckoutDateColumn.FillWeight = 85F;
            this.CheckoutDateColumn.HeaderText = "Checked Out";
            this.CheckoutDateColumn.ReadOnly = true;
            this.CheckoutDateColumn.Name = "CheckoutDateColumn";
            //
            // DueDateColumn
            //
            this.DueDateColumn.FillWeight = 85F;
            this.DueDateColumn.HeaderText = "Due";
            this.DueDateColumn.ReadOnly = true;
            this.DueDateColumn.Name = "DueDateColumn";
            //
            // StatusColumn
            //
            this.StatusColumn.FillWeight = 85F;
            this.StatusColumn.HeaderText = "Status";
            this.StatusColumn.ReadOnly = true;
            this.StatusColumn.Name = "StatusColumn";
            //
            // OverdueDaysColumn
            //
            this.OverdueDaysColumn.FillWeight = 60F;
            this.OverdueDaysColumn.HeaderText = "Days Late";
            this.OverdueDaysColumn.ReadOnly = true;
            this.OverdueDaysColumn.Name = "OverdueDaysColumn";
            //
            // ButtonFlowPanel
            //
            this.ButtonFlowPanel.Controls.Add(this.CloseDialogButton);
            this.ButtonFlowPanel.Controls.Add(this.ShowSlipButton);
            this.ButtonFlowPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ButtonFlowPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ButtonFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.ButtonFlowPanel.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.ButtonFlowPanel.Size = new System.Drawing.Size(100, 62);
            this.ButtonFlowPanel.Name = "ButtonFlowPanel";
            this.ButtonFlowPanel.TabIndex = 2;
            //
            // ShowSlipButton
            //
            this.ShowSlipButton.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.ShowSlipButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ShowSlipButton.FlatAppearance.BorderSize = 0;
            this.ShowSlipButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ShowSlipButton.ForeColor = System.Drawing.Color.White;
            this.ShowSlipButton.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.ShowSlipButton.Size = new System.Drawing.Size(120, 38);
            this.ShowSlipButton.Text = "Show Slip";
            this.ShowSlipButton.UseVisualStyleBackColor = false;
            this.ShowSlipButton.Click += new System.EventHandler(this.ShowSlipButton_Click);
            this.ShowSlipButton.Name = "ShowSlipButton";
            this.ShowSlipButton.TabIndex = 3;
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
            this.CloseDialogButton.TabIndex = 4;
            //
            // CheckoutListForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CloseDialogButton;
            this.ClientSize = new System.Drawing.Size(980, 500);
            this.Controls.Add(this.CheckoutsGrid);
            this.Controls.Add(this.TitleLabel);
            this.Controls.Add(this.ButtonFlowPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CheckoutListForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Checkouts";
            this.ButtonFlowPanel.ResumeLayout(false);
            this.ButtonFlowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CheckoutsGrid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.DataGridView CheckoutsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlipColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn BorrowerColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn CheckoutDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DueDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StatusColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn OverdueDaysColumn;
        private System.Windows.Forms.FlowLayoutPanel ButtonFlowPanel;
        private System.Windows.Forms.Button ShowSlipButton;
        private System.Windows.Forms.Button CloseDialogButton;
    }
}
