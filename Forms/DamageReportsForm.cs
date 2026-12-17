using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Problems found at returns. Staff can view them; only the Admin can resolve them.</summary>
    public partial class DamageReportsForm : Form
    {
        private readonly ReturnManager returnManager;
        private readonly bool canResolve;

        public DamageReportsForm(ReturnManager returnManager)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.returnManager = returnManager;
            canResolve = Session.CurrentUser.CanReviewIssues;

            UiTheme.StyleGrid(ReportsGrid);
            UiTheme.EnableStatusBadges(ReportsGrid, "StatusColumn");
            LoadReports();
        }

        private DamageReport SelectedReport
        {
            get
            {
                return ReportsGrid.SelectedRows.Count == 0 ? null : ReportsGrid.SelectedRows[0].Tag as DamageReport;
            }
        }

        private void LoadReports()
        {
            ReportsGrid.Rows.Clear();
            foreach (DamageReport report in
                returnManager.GetDamageReports(Session.CurrentUser, ShowResolvedCheckBox.Checked))
            {
                int index = ReportsGrid.Rows.Add(report.ReportedOn.ToString("MMM dd, yyyy"),
                    report.AssetTag + " - " + report.EquipmentName, report.BorrowerName,
                    EnumText.ToDisplay(report.IssueType), report.Quantity, report.Notes,
                    GetStatus(report),
                    report.IsOpen ? "-" : report.Charge.ToString("N2"));
                ReportsGrid.Rows[index].Tag = report;
            }

            UpdateButton();
        }

        private static string GetStatus(DamageReport report)
        {
            if (!report.IsOpen) return EnumText.ToDisplay(report.Outcome.Value);
            return report.OpenWorkOrderId.HasValue ? "In Repair" : "Open";
        }

        /// <summary>An item in repair is resolved by its work order, not here.</summary>
        private bool CanResolve(DamageReport report)
        {
            return canResolve && report.IsOpen && !report.OpenWorkOrderId.HasValue;
        }

        private void UpdateButton()
        {
            DamageReport report = SelectedReport;
            OpenReportButton.Enabled = report != null;
            OpenReportButton.Text = report != null && CanResolve(report) ? "Resolve..." : "View Details";
        }

        private void ReportsGrid_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButton();
        }

        private void ShowResolvedCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void OpenReportButton_Click(object sender, EventArgs e)
        {
            DamageReport report = SelectedReport;
            if (report == null) return;

            using (ResolveIssueForm resolveForm =
                new ResolveIssueForm(returnManager, report, CanResolve(report)))
            {
                if (resolveForm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadReports();
                }
            }
        }
    }
}
