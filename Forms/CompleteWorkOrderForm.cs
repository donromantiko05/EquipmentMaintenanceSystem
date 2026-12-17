using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Admin: records the work, the cost and the result when a repair is finished.</summary>
    public partial class CompleteWorkOrderForm : Form
    {
        private readonly MaintenanceManager maintenanceManager;
        private readonly MaintenanceRequest request;

        public CompleteWorkOrderForm(MaintenanceManager maintenanceManager, MaintenanceRequest request)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.maintenanceManager = maintenanceManager;
            this.request = request;

            // Labels treat "&" as a mnemonic prefix, so escape it for display.
            TitleLabel.Text = (request.WorkOrderNumber + "  |  " + request.AssetTag + " - " + request.EquipmentName)
                .Replace("&", "&&");
            CompletionDatePicker.Value = AppClock.Today;
            foreach (IssueOutcome outcome in Enum.GetValues(typeof(IssueOutcome)))
            {
                OutcomeComboBox.Items.Add(EnumText.ToDisplay(outcome));
            }

            // Only damage found at a return has a borrower to charge.
            ChargeLabel.Visible = request.DamageReportId.HasValue;
            ChargeNumericUpDown.Visible = request.DamageReportId.HasValue;
        }

        private void OutcomeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionComboBox.Enabled = OutcomeComboBox.Text == EnumText.ToDisplay(IssueOutcome.BackInService);
            if (!ConditionComboBox.Enabled)
            {
                ConditionComboBox.SelectedIndex = -1;
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (OutcomeComboBox.SelectedIndex < 0)
            {
                ShowWarning("Choose an outcome.");
                return;
            }

            IssueOutcome outcome = EnumText.Parse<IssueOutcome>(OutcomeComboBox.Text);
            if (outcome == IssueOutcome.WrittenOff && MessageBox.Show(
                "Write off " + request.Quantity + " x " + request.AssetTag + "? This cannot be undone.",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                EquipmentCondition? condition = ConditionComboBox.SelectedIndex < 0
                    ? (EquipmentCondition?)null
                    : EnumText.Parse<EquipmentCondition>(ConditionComboBox.Text);
                MaintenanceRecord record = new MaintenanceRecord(CompletionDatePicker.Value,
                    WorkPerformedTextBox.Text, CostNumericUpDown.Value, outcome, condition);
                maintenanceManager.Complete(Session.CurrentUser, request.RequestId, record,
                    ChargeNumericUpDown.Value);
            }
            catch (BusinessRuleException ex)
            {
                ShowWarning(ex.Message);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
