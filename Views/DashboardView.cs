using System;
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

        /// <summary>Hides quick actions that lead to screens or actions the user may not use.</summary>
        void IRoleAware.ApplyAccess(User user)
        {
            foreach (Control control in QuickActionsLayout.Controls)
            {
                Button button = control as Button;
                if (button == null) continue;

                button.Visible = user.CanAccess(Convert.ToString(button.Tag));
            }

            // "Add Equipment" opens the catalog, but only admins may add items.
            AddEquipmentButton.Visible = user.CanManageEquipment;

            if (!user.CanProcessCheckouts)
            {
                NewCheckoutButton.Text = "Request Reservation";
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
        /// Raised when a Quick Action button is clicked. The argument is the
        /// navigation key stored in the button's Tag (e.g. "Checkout").
        /// The main shell uses it to switch screens (UI navigation only).
        /// </summary>
        public event Action<string> QuickActionClicked;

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
            Button button = sender as Button;
            Action<string> handler = QuickActionClicked;
            if (button != null && handler != null)
            {
                handler(Convert.ToString(button.Tag));
            }
        }
    }
}
