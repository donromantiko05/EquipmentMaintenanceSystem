using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>The first screen after login: the current numbers, what needs attention, and shortcuts.</summary>
    public partial class DashboardView : UserControl, IRoleAware, IRefreshable
    {
        private const int MaintenanceCardColumn = 3;

        private readonly ReportManager reportManager;

        /// <summary>Shows only the quick actions of this role.</summary>
        void IRoleAware.ApplyAccess(User user)
        {
            List<QuickAction> actions = user.GetQuickActions();
            foreach (Control button in QuickActionsLayout.Controls)
            {
                button.Visible = actions.Contains(GetAction(button));
            }

            if (!user.CanProcessCheckouts)
            {
                CheckedOutTitleLabel.Text = "My Checkouts";
                OverdueTitleLabel.Text = "My Overdue Items";
                PendingTitleLabel.Text = "My Pending Requests";
                OverdueCaptionLabel.Text = "past the due date";

                // Borrowers do not work with maintenance, so the other cards share its space.
                MaintenanceCardPanel.Visible = false;
                KpiLayout.ColumnStyles[MaintenanceCardColumn].Width = 0;
            }
        }

        /// <summary>Loads the numbers and alerts. ReportManager limits a borrower to their own data.</summary>
        public void RefreshData()
        {
            DashboardSummary summary = reportManager.GetDashboard(Session.CurrentUser);

            AvailableValueLabel.Text = summary.AvailableItems.ToString();
            AvailableCaptionLabel.Text = "of " + summary.TotalItems + " items";
            CheckedOutValueLabel.Text = summary.UnitsCheckedOut.ToString();
            CheckedOutCaptionLabel.Text = summary.DueToday + " due back today";
            OverdueValueLabel.Text = summary.OverdueCheckouts.ToString();
            MaintenanceValueLabel.Text = summary.ItemsInMaintenance.ToString();
            MaintenanceCaptionLabel.Text = summary.OpenWorkOrders + " open work orders";
            PendingValueLabel.Text = summary.PendingRequests.ToString();

            AlertsListView.BeginUpdate();
            AlertsListView.Items.Clear();
            foreach (DashboardAlert alert in summary.Alerts)
            {
                ListViewItem item = new ListViewItem(new[]
                {
                    EnumText.ToDisplay(alert.Type),
                    alert.Details,
                    alert.Date.HasValue ? alert.Date.Value.ToString("MMM dd, yyyy") : "-"
                });
                item.ForeColor = GetAlertColor(alert.Type);
                AlertsListView.Items.Add(item);
            }

            if (summary.Alerts.Count == 0)
            {
                AlertsListView.Items.Add(new ListViewItem(new[] { "-", "Nothing needs your attention.", "-" }));
            }

            AlertsListView.EndUpdate();
        }

        private static Color GetAlertColor(AlertType type)
        {
            switch (type)
            {
                case AlertType.Overdue:
                case AlertType.OpenIssue:
                    return UiTheme.Danger;
                case AlertType.DueToday:
                    return UiTheme.Primary;
                case AlertType.PendingRequest:
                    return UiTheme.Purple;
                case AlertType.Maintenance:
                    return UiTheme.Warning;
                default:
                    return UiTheme.Success;
            }
        }

        /// <summary>
        /// Raised when a Quick Action button is clicked.
        /// The main window opens the screen or dialog for it.
        /// </summary>
        public event Action<QuickAction> QuickActionClicked;

        public DashboardView(ReportManager reportManager)
        {
            InitializeComponent();
            this.reportManager = reportManager;
            AlertsListView.Resize += AlertsListView_Resize;
        }

        /// <summary>Stretches the Details column so the list never scrolls sideways.</summary>
        private void AlertsListView_Resize(object sender, EventArgs e)
        {
            int remainingWidth = AlertsListView.ClientSize.Width
                - AlertTypeColumnHeader.Width
                - AlertDateColumnHeader.Width;
            AlertDetailsColumnHeader.Width = Math.Max(200, remainingWidth);
        }

        private void QuickActionButton_Click(object sender, EventArgs e)
        {
            Action<QuickAction> handler = QuickActionClicked;
            if (handler != null)
            {
                handler(GetAction((Control)sender));
            }
        }

        /// <summary>The action of a button is the name in its Tag, for example "AddBorrower".</summary>
        private static QuickAction GetAction(Control button)
        {
            return EnumText.Parse<QuickAction>(Convert.ToString(button.Tag));
        }
    }
}
