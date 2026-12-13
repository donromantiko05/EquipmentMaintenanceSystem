using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System
{
    public partial class MainForm : Form
    {
        private readonly Dictionary<Type, UserControl> views = new Dictionary<Type, UserControl>();
        private readonly UserRole currentRole;

        public MainForm()
            : this("Guest User", "Staff")
        {
        }

        public MainForm(string userName, string role)
        {
            InitializeComponent();
            currentRole = RoleAccess.Parse(role);
            SetUserDisplay(userName, role);
            ApplyNavigationAccess();
            NavigateTo("Dashboard");
        }

        /// <summary>True when the window was closed through the Logout button.</summary>
        public bool LogoutRequested { get; private set; }

        private void SetUserDisplay(string userName, string role)
        {
            UserNameLabel.Text = userName;
            RoleBadgeLabel.Text = role;

            // Visual only: badge color per role.
            if (role.StartsWith("Admin", StringComparison.OrdinalIgnoreCase))
            {
                RoleBadgeLabel.BackColor = UiTheme.Purple;
            }
            else if (role.Equals("Borrower", StringComparison.OrdinalIgnoreCase))
            {
                RoleBadgeLabel.BackColor = UiTheme.Success;
            }
            else
            {
                RoleBadgeLabel.BackColor = UiTheme.Primary;
            }
        }

        /// <summary>Hides sidebar buttons for screens the current role may not open.</summary>
        private void ApplyNavigationAccess()
        {
            foreach (Control control in NavFlowPanel.Controls)
            {
                Button button = control as Button;
                if (button == null) continue;

                button.Visible = RoleAccess.CanOpenScreen(currentRole, Convert.ToString(button.Tag));
            }
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                NavigateTo(Convert.ToString(button.Tag));
            }
        }

        private void NavigateTo(string key)
        {
            // Guard every route (sidebar and dashboard quick actions alike).
            if (!RoleAccess.CanOpenScreen(currentRole, key))
            {
                return;
            }

            switch (key)
            {
                case "Dashboard":
                    ShowView(GetView<DashboardView>(), "Dashboard", DashboardNavButton);
                    break;
                case "Catalog":
                    ShowView(GetView<EquipmentCatalogView>(), "Equipment Catalog & Inventory", CatalogNavButton);
                    break;
                case "Borrowers":
                    ShowView(GetView<BorrowerManagementView>(), "Borrower Management", BorrowersNavButton);
                    break;
                case "Checkout":
                    ShowView(GetView<ReservationCheckoutView>(), "Reservations & Checkouts", CheckoutNavButton);
                    break;
                case "Return":
                    ShowView(GetView<ReturnConditionView>(), "Returns & Condition Assessment", ReturnsNavButton);
                    break;
                case "Maintenance":
                    ShowView(GetView<MaintenanceView>(), "Maintenance Work Orders", MaintenanceNavButton);
                    break;
                case "Reports":
                    ShowView(GetView<ReportsView>(), "Reports", ReportsNavButton);
                    break;
            }
        }

        private T GetView<T>() where T : UserControl, new()
        {
            UserControl view;
            if (!views.TryGetValue(typeof(T), out view))
            {
                view = new T();
                views.Add(typeof(T), view);

                IRoleAware roleAware = view as IRoleAware;
                if (roleAware != null)
                {
                    roleAware.ApplyRole(currentRole);
                }

                DashboardView dashboardView = view as DashboardView;
                if (dashboardView != null)
                {
                    dashboardView.QuickActionClicked += NavigateTo;
                }
            }

            return (T)view;
        }

        private void ShowView(UserControl view, string title, Button navButton)
        {
            ContentHostPanel.SuspendLayout();
            ContentHostPanel.Controls.Clear();
            view.Dock = DockStyle.Fill;
            ContentHostPanel.Controls.Add(view);
            ContentHostPanel.ResumeLayout(true);

            // Labels treat "&" as a mnemonic prefix, so escape it for display.
            ScreenTitleLabel.Text = title.Replace("&", "&&");
            HighlightNavButton(navButton);
        }

        private void HighlightNavButton(Button activeButton)
        {
            foreach (Control control in NavFlowPanel.Controls)
            {
                Button button = control as Button;
                if (button == null) continue;

                bool isActive = button == activeButton;
                button.BackColor = isActive ? UiTheme.SidebarActive : UiTheme.Sidebar;
                button.ForeColor = isActive ? System.Drawing.Color.White : UiTheme.SidebarText;
            }
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            LogoutRequested = true;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            foreach (UserControl view in views.Values)
            {
                if (!view.IsDisposed)
                {
                    view.Dispose();
                }
            }

            base.OnFormClosed(e);
        }

        private void HeaderLayout_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
