using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Shows a damage report with its photo. The Admin chooses how it ends.</summary>
    public partial class ResolveIssueForm : Form
    {
        private readonly ReturnManager returnManager;
        private readonly DamageReport report;

        /// <param name="canResolve">False to only look at the report.</param>
        public ResolveIssueForm(ReturnManager returnManager, DamageReport report, bool canResolve)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.returnManager = returnManager;
            this.report = report;

            // Labels treat "&" as a mnemonic prefix, so escape it for display.
            TitleLabel.Text = (report.AssetTag + " - " + report.EquipmentName).Replace("&", "&&");
            DetailsLabel.Text = ("Borrower: " + report.BorrowerName + "    Returned: " +
                report.ReportedOn.ToString("MMM dd, yyyy") + Environment.NewLine + report.Describe() +
                (report.OpenWorkOrderId.HasValue
                    ? Environment.NewLine + "In repair: finish its work order in Maintenance to resolve this report."
                    : string.Empty))
                .Replace("&", "&&");
            PhotoPictureBox.Image = PhotoStore.Load(report.PhotoPath);
            NoPhotoLabel.Visible = PhotoPictureBox.Image == null;

            foreach (IssueOutcome outcome in Enum.GetValues(typeof(IssueOutcome)))
            {
                OutcomeComboBox.Items.Add(EnumText.ToDisplay(outcome));
            }

            if (report.Outcome.HasValue)
            {
                OutcomeComboBox.Text = EnumText.ToDisplay(report.Outcome.Value);
                ChargeNumericUpDown.Value = report.Charge;
                NotesTextBox.Text = report.ResolutionNotes;
            }

            OutcomeComboBox.Enabled = canResolve;
            ConditionComboBox.Enabled = false;
            ChargeNumericUpDown.Enabled = canResolve;
            NotesTextBox.ReadOnly = !canResolve;
            SaveButton.Visible = canResolve;
        }

        private void OutcomeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Only an item that can be used again needs a new condition.
            bool isBack = OutcomeComboBox.Text == EnumText.ToDisplay(IssueOutcome.BackInService);
            ConditionComboBox.Enabled = isBack && report.IsOpen;
            if (!isBack)
            {
                ConditionComboBox.SelectedIndex = -1;
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (OutcomeComboBox.SelectedIndex < 0 || (ConditionComboBox.Enabled && ConditionComboBox.SelectedIndex < 0))
            {
                MessageBox.Show(OutcomeComboBox.SelectedIndex < 0
                    ? "Choose an outcome." : "Choose the condition of the item now.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            IssueOutcome outcome = EnumText.Parse<IssueOutcome>(OutcomeComboBox.Text);

            // The condition is not used when the units are written off.
            EquipmentCondition condition = ConditionComboBox.SelectedIndex < 0
                ? EquipmentCondition.Good
                : EnumText.Parse<EquipmentCondition>(ConditionComboBox.Text);

            if (outcome == IssueOutcome.WrittenOff && MessageBox.Show(
                "Write off " + report.Quantity + " x " + report.AssetTag + "? This cannot be undone.",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                returnManager.Resolve(Session.CurrentUser, report.DamageReportId, outcome, condition,
                    ChargeNumericUpDown.Value, NotesTextBox.Text);
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
