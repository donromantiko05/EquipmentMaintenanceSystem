using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    // BISAYA: Ang main window. Ang sidebar ug ang agianan sa matag screen naa diri. Walay SQL ug walay rules diri.
    public partial class MainForm : Form
    {
        private readonly Dictionary<Type, UserControl> views = new Dictionary<Type, UserControl>();
        private readonly User currentUser;
        private readonly UserManager userManager;
        private readonly BorrowerManager borrowerManager;
        private readonly BorrowerRequestManager requestManager;
        private readonly EquipmentManager equipmentManager;
        private readonly ReservationManager reservationManager;
        private readonly CheckoutManager checkoutManager;
        private readonly ReturnManager returnManager;
        private readonly MaintenanceManager maintenanceManager;
        private readonly ReportManager reportManager;

        /// <summary>The screen that is open now, for example "Dashboard".</summary>
        private string currentKey;

        /// <param name="currentUser">The account that logged in. Its role came from the database.</param>
        public MainForm(User currentUser, UserManager userManager, BorrowerManager borrowerManager,
            BorrowerRequestManager requestManager, EquipmentManager equipmentManager,
            ReservationManager reservationManager, CheckoutManager checkoutManager, ReturnManager returnManager,
            MaintenanceManager maintenanceManager, ReportManager reportManager)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.currentUser = currentUser;
            this.userManager = userManager;
            this.borrowerManager = borrowerManager;
            this.requestManager = requestManager;
            this.equipmentManager = equipmentManager;
            this.reservationManager = reservationManager;
            this.checkoutManager = checkoutManager;
            this.returnManager = returnManager;
            this.maintenanceManager = maintenanceManager;
            this.reportManager = reportManager;
            SetUserDisplay();
            ApplyNavigationAccess();
            ShowTestModeBanner();
            NavigateTo("Dashboard");
        }

        /// <summary>True when the window was closed through the Logout button.</summary>
        public bool LogoutRequested { get; private set; }

        private void SetUserDisplay()
        {
            UserNameLabel.Text = currentUser.FullName;
            RoleBadgeLabel.Text = currentUser.Role.ToString();

            // A borrower opens their profile by clicking the badge, like the account button on websites.
            if (currentUser.CanAccess("Profile"))
            {
                RoleBadgeLabel.Cursor = Cursors.Hand;
                RoleBadgeLabel.Click += delegate { NavigateTo("Profile"); };
                RoleBadgeToolTip.SetToolTip(RoleBadgeLabel, "Open my profile");
            }

            // Visual only: badge color per role.
            switch (currentUser.Role)
            {
                case UserRole.Admin:
                    RoleBadgeLabel.BackColor = UiTheme.Purple;
                    break;
                case UserRole.Borrower:
                    RoleBadgeLabel.BackColor = UiTheme.Success;
                    break;
                default:
                    RoleBadgeLabel.BackColor = UiTheme.Primary;
                    break;
            }
        }

        /// <summary>Hides sidebar buttons for screens the current user may not open.</summary>
        private void ApplyNavigationAccess()
        {
            foreach (Control control in NavFlowPanel.Controls)
            {
                Button button = control as Button;
                if (button == null) continue;

                button.Visible = currentUser.CanAccess(Convert.ToString(button.Tag));
            }

            // Same button, different screen: the Admin gets the inbox, a borrower their own list.
            RequestsNavButton.Text = currentUser.CanRespondToRequests ? "Borrower Requests" : "My Requests";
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
            // BISAYA: Guwardiya: pangutan-on ang user object kung pwede ba niya ablihan ang screen. Kung dili,
            //   mohunong diri.
            // Guard every route (sidebar and dashboard quick actions alike).
            if (!currentUser.CanAccess(key))
            {
                return;
            }

            switch (key)
            {
                case "Dashboard":
                    ShowView(GetView(() => new DashboardView(reportManager)), "Dashboard", DashboardNavButton);
                    break;
                case "Catalog":
                    ShowView(GetView(() => new EquipmentCatalogView(equipmentManager)), "Equipment Catalog & Inventory", CatalogNavButton);
                    break;
                case "Borrowers":
                    ShowView(GetView(() => new BorrowerManagementView(borrowerManager, userManager, checkoutManager)),
                        "Borrower Management", BorrowersNavButton);
                    break;
                case "Checkout":
                    ShowView(GetView(() => new ReservationCheckoutView(equipmentManager, borrowerManager,
                        reservationManager, checkoutManager)), "Reservations & Checkouts", CheckoutNavButton);
                    break;
                case "Return":
                    ShowView(GetView(() => new ReturnConditionView(returnManager)), "Returns & Condition Assessment", ReturnsNavButton);
                    break;
                case "Maintenance":
                    ShowView(GetView(() => new MaintenanceView(maintenanceManager)), "Maintenance Work Orders", MaintenanceNavButton);
                    break;
                case "Reports":
                    ShowView(GetView(() => new ReportsView(reportManager, equipmentManager)), "Reports", ReportsNavButton);
                    break;
                case "Requests":
                    if (currentUser.CanRespondToRequests)
                    {
                        ShowView(GetView(() => new RequestInboxView(requestManager)),
                            "Borrower Requests", RequestsNavButton);
                    }
                    else
                    {
                        ShowView(GetView(() => new MyRequestsView(requestManager, equipmentManager)),
                            "My Requests", RequestsNavButton);
                    }
                    break;
                case "Profile":
                    ShowView(GetView(() => new MyProfileView(borrowerManager)), "My Profile", null);
                    break;
            }

            currentKey = key;
        }

        /// <summary>Opens the screen or dialog of a dashboard shortcut.</summary>
        private void RunQuickAction(QuickAction action)
        {
            switch (action)
            {
                case QuickAction.AddEquipment:
                    OpenScreen<EquipmentCatalogView>("Catalog").AddEquipment();
                    break;
                case QuickAction.ApproveBorrowers:
                    OpenScreen<BorrowerManagementView>("Borrowers").ShowPending();
                    break;
                case QuickAction.GenerateReport:
                    NavigateTo("Reports");
                    break;
                case QuickAction.TestMode:
                    ShowTestModeDialog();
                    break;
                case QuickAction.ReviewBorrowers:
                    NavigateTo("Borrowers");
                    break;
                case QuickAction.AddBorrower:
                    OpenScreen<BorrowerManagementView>("Borrowers").AddBorrower();
                    break;
                case QuickAction.CreateMaintenanceRequest:
                    OpenScreen<MaintenanceView>("Maintenance").StartNewRequest();
                    break;
                case QuickAction.RequestReservation:
                    NavigateTo("Checkout");
                    break;
            }
        }

        /// <summary>Opens a screen and returns it, so a shortcut can go straight to its task.</summary>
        private T OpenScreen<T>(string key) where T : UserControl
        {
            NavigateTo(key);
            return (T)views[typeof(T)];
        }

        private void ShowTestModeDialog()
        {
            using (TestModeForm testModeForm = new TestModeForm())
            {
                if (testModeForm.ShowDialog(this) != DialogResult.OK) return;
            }

            ApplyTestMode();
        }

        private void TurnOffTestModeLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AppClock.TurnOff();
            ApplyTestMode();
        }

        private void ShowTestModeBanner()
        {
            TestModeBannerPanel.Visible = AppClock.IsTestMode;
            TestModeLabel.Text = "TEST MODE \u2013 today is set to " + AppClock.Today.ToString("MMM dd, yyyy");
        }

        /// <summary>
        /// Shows or hides the banner and builds the screens again, so every date on them starts at the
        /// new "today". BeginInvoke waits until the clicked button is done, because its screen is disposed.
        /// </summary>
        private void ApplyTestMode()
        {
            ShowTestModeBanner();
            BeginInvoke((Action)delegate
            {
                DisposeViews();
                NavigateTo(currentKey);
            });
        }

        private void DisposeViews()
        {
            ContentHostPanel.Controls.Clear();
            foreach (UserControl view in views.Values)
            {
                view.Dispose();
            }

            views.Clear();
        }

        // BISAYA: Himoon ra ang screen sa unang abli, unya itago para magamit pag-usab.
        //   Ang manager nga kinahanglan sa screen ihatag pinaagi sa constructor (dependency injection).
        /// <summary>
        /// Returns the screen of this type, creating it only the first time. The create function
        /// passes in the managers the screen needs (constructor injection).
        /// </summary>
        private T GetView<T>(Func<T> create) where T : UserControl
        {
            UserControl view;
            if (!views.TryGetValue(typeof(T), out view))
            {
                view = create();
                views.Add(typeof(T), view);

                // BISAYA: SOLID - I: ang screen nga naay IRoleAware ra ang tawgon. Ang wala niini, laktawan lang.
                IRoleAware roleAware = view as IRoleAware;
                if (roleAware != null)
                {
                    roleAware.ApplyAccess(currentUser);
                }

                DashboardView dashboardView = view as DashboardView;
                if (dashboardView != null)
                {
                    dashboardView.QuickActionClicked += RunQuickAction;
                }
            }

            return (T)view;
        }

        /// <param name="navButton">The sidebar button to highlight, or null when the screen has none.</param>
        private void ShowView(UserControl view, string title, Button navButton)
        {
            // BISAYA: Interface ang gamit, dili pangalan sa screen. Busa pareho ra ang code para sa tanang screen:
            //   mo-load og bag-ong datos gikan sa database kada abli.
            // Load fresh data first: if the database fails, the current screen stays open.
            IRefreshable refreshable = view as IRefreshable;
            if (refreshable != null)
            {
                refreshable.RefreshData();
            }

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
            DialogResult answer = MessageBox.Show("Are you sure you want to log out?", "Log Out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            LogoutRequested = true;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DisposeViews();
            base.OnFormClosed(e);
        }

        private void HeaderLayout_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
