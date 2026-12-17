using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>
    /// Admin and Staff screen: find, add and edit borrowers, and change their status.
    /// Only the Admin sees the Approve button. All rules are checked in BorrowerManager.
    /// </summary>
    public partial class BorrowerManagementView : UserControl, IRoleAware, IRefreshable
    {
        private const string MessageTitle = "Borrowers";
        private const string NoData = "-";

        private readonly BorrowerManager borrowerManager;
        private readonly UserManager userManager;
        private readonly CheckoutManager checkoutManager;
        private Dictionary<int, BorrowerStanding> standings = new Dictionary<int, BorrowerStanding>();
        private bool isLoading;
        private int shownBorrowerId;

        public BorrowerManagementView(BorrowerManager borrowerManager, UserManager userManager,
            CheckoutManager checkoutManager)
        {
            InitializeComponent();
            this.borrowerManager = borrowerManager;
            this.userManager = userManager;
            this.checkoutManager = checkoutManager;

            UiTheme.StyleGrid(BorrowersGrid);
            UiTheme.StyleGrid(HistoryGrid);
            UiTheme.EnableStatusBadges(BorrowersGrid, "BorrowerStatusColumn");
            UiTheme.EnableStatusBadges(HistoryGrid, "HistoryStatusColumn");
            UiTheme.SelectFirstItem(StatusFilterComboBox);
            UiTheme.GrayWhenDisabled(EditBorrowerButton, StatusHistoryButton,
                ApproveButton, SuspendButton, ReinstateButton);
        }

        private Borrower SelectedBorrower
        {
            get
            {
                return BorrowersGrid.SelectedRows.Count == 0
                    ? null
                    : BorrowersGrid.SelectedRows[0].Tag as Borrower;
            }
        }

        /// <summary>Admin and Staff may suspend or reinstate; only the Admin may approve.</summary>
        void IRoleAware.ApplyAccess(User user)
        {
            SuspendButton.Visible = user.CanChangeBorrowerStanding;
            ReinstateButton.Visible = user.CanChangeBorrowerStanding;
            ApproveButton.Visible = user.CanApproveBorrowers;
        }

        /// <summary>Loads the list again and keeps the same borrower selected if still listed.</summary>
        public void RefreshData()
        {
            Borrower previous = SelectedBorrower;

            // The first item is "All"; the others are the BorrowerStatus names.
            BorrowerStatus? status = null;
            if (StatusFilterComboBox.SelectedIndex > 0)
            {
                status = (BorrowerStatus)Enum.Parse(typeof(BorrowerStatus), StatusFilterComboBox.Text);
            }

            List<Borrower> borrowers = borrowerManager.Search(Session.CurrentUser, SearchTextBox.Text, status);
            standings = checkoutManager.GetStandings(Session.CurrentUser);

            isLoading = true;
            try
            {
                BorrowersGrid.Rows.Clear();
                foreach (Borrower borrower in borrowers)
                {
                    BorrowerStanding standing = GetStanding(borrower);
                    int index = BorrowersGrid.Rows.Add(borrower.BorrowerCode, borrower.FullName,
                        borrower.Department, borrower.ContactNo, borrower.Status.ToString(),
                        standing.ItemsOut, standing.OverdueCheckouts);
                    BorrowersGrid.Rows[index].Tag = borrower;

                    if (previous != null && borrower.BorrowerId == previous.BorrowerId)
                    {
                        BorrowersGrid.CurrentCell = BorrowersGrid.Rows[index].Cells[0];
                    }
                }
            }
            finally
            {
                isLoading = false;
            }

            ShowSelectedBorrower();
        }

        private BorrowerStanding GetStanding(Borrower borrower)
        {
            BorrowerStanding standing;
            return standings.TryGetValue(borrower.BorrowerId, out standing) ? standing : BorrowerStanding.Empty;
        }

        private void ShowHistory(Borrower borrower)
        {
            HistoryGrid.Rows.Clear();
            if (borrower == null) return;

            foreach (Checkout checkout in checkoutManager.GetCheckoutsOf(Session.CurrentUser, borrower.BorrowerId))
            {
                HistoryGrid.Rows.Add(checkout.SlipNumber,
                    checkout.Item.AssetTag + " - " + checkout.Item.EquipmentName,
                    checkout.CheckoutDate.ToString("MM/dd/yy"), checkout.DueDate.ToString("MM/dd/yy"),
                    checkout.ReturnedDate.HasValue ? checkout.ReturnedDate.Value.ToString("MM/dd/yy") : NoData,
                    checkout.DisplayStatus);
            }

            HistoryGrid.ClearSelection();
        }

        private void ShowSelectedBorrower()
        {
            Borrower borrower = SelectedBorrower;
            bool hasBorrower = borrower != null;

            // Labels treat "&" as a mnemonic prefix, so escape it for display.
            BorrowerNameLabel.Text = hasBorrower ? borrower.FullName.Replace("&", "&&") : "No borrower selected";
            BorrowerMetaLabel.Text = hasBorrower
                ? (borrower.BorrowerCode + "  |  " + borrower.Department + "  |  " + borrower.Email).Replace("&", "&&")
                : "Select a borrower from the list.";
            LimitValueLabel.Text = hasBorrower ? borrower.MaxItems + " items" : NoData;

            bool isActive = hasBorrower && borrower.Status == BorrowerStatus.Active;
            BorrowerStanding standing = hasBorrower ? GetStanding(borrower) : BorrowerStanding.Empty;

            // The same rule as the checkout itself: could they borrow one more item now?
            bool isEligible = hasBorrower && CheckoutManager.GetProblem(borrower, standing, 1) == null;
            EligibilityValueLabel.Text = !hasBorrower ? NoData : isEligible ? "Eligible" : "Not eligible";
            EligibilityValueLabel.ForeColor = isEligible ? UiTheme.Success : UiTheme.Danger;

            OverdueValueLabel.Text = hasBorrower ? standing.OverdueCheckouts.ToString() : NoData;
            ReservationsValueLabel.Text = hasBorrower ? standing.OpenReservations.ToString() : NoData;
            CheckoutsValueLabel.Text = hasBorrower ? standing.ItemsOut.ToString() : NoData;
            DamageValueLabel.Text = hasBorrower ? standing.OpenIssues.ToString() : NoData;
            ShowHistory(borrower);

            EditBorrowerButton.Enabled = hasBorrower;
            StatusHistoryButton.Enabled = hasBorrower;
            ApproveButton.Enabled = hasBorrower && borrower.Status == BorrowerStatus.Pending;
            SuspendButton.Enabled = isActive;
            ReinstateButton.Enabled = hasBorrower && borrower.Status == BorrowerStatus.Suspended;

            // Keep a half-typed reason when the same borrower is only being refreshed.
            int borrowerId = hasBorrower ? borrower.BorrowerId : 0;
            if (borrowerId != shownBorrowerId)
            {
                SuspendReasonTextBox.Clear();
            }

            shownBorrowerId = borrowerId;
            ReasonErrorProvider.Clear();
        }

        private void BorrowersGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                ShowSelectedBorrower();
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RefreshData();
            }
        }

        /// <summary>Lists the accounts that wait for approval. The dashboard uses it.</summary>
        public void ShowPending()
        {
            SearchTextBox.Clear();
            StatusFilterComboBox.Text = BorrowerStatus.Pending.ToString();
            RefreshData();
        }

        private void AddBorrowerButton_Click(object sender, EventArgs e)
        {
            AddBorrower();
        }

        /// <summary>Opens the form for a new borrower. The dashboard uses it too.</summary>
        public void AddBorrower()
        {
            // Same form and rules as sign-up: the new account starts as Pending.
            using (SignUpForm signUpForm = new SignUpForm(userManager, true))
            {
                if (signUpForm.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshData();
                }
            }
        }

        private void EditBorrowerButton_Click(object sender, EventArgs e)
        {
            Borrower borrower = SelectedBorrower;
            if (borrower == null) return;

            using (BorrowerEditorForm editorForm = new BorrowerEditorForm(borrowerManager, borrower))
            {
                if (editorForm.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshData();
                }
            }
        }

        private void StatusHistoryButton_Click(object sender, EventArgs e)
        {
            Borrower borrower = SelectedBorrower;
            if (borrower == null) return;

            List<BorrowerStatusLogEntry> entries =
                borrowerManager.GetStatusLog(Session.CurrentUser, borrower.BorrowerId);

            StringBuilder text = new StringBuilder();
            foreach (BorrowerStatusLogEntry entry in entries)
            {
                text.AppendLine(entry.ChangedAt.ToString("MMM dd, yyyy h:mm tt") + "  -  " + entry.ChangedByName);
                text.AppendLine(entry.OldStatus + " -> " + entry.NewStatus + ": " + entry.Reason);
                text.AppendLine();
            }

            MessageBox.Show(entries.Count == 0 ? "No status changes yet." : text.ToString(),
                "Status history - " + borrower.FullName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ApproveButton_Click(object sender, EventArgs e)
        {
            ChangeStatus("Approve", borrowerManager.Approve);
        }

        private void SuspendButton_Click(object sender, EventArgs e)
        {
            ChangeStatus("Suspend", borrowerManager.Suspend);
        }

        private void ReinstateButton_Click(object sender, EventArgs e)
        {
            ChangeStatus("Reinstate", borrowerManager.Reinstate);
        }

        /// <summary>
        /// Shared steps of the three status buttons: check the reason, confirm, then call the
        /// manager method that was passed in.
        /// </summary>
        private void ChangeStatus(string actionName, Action<User, int, string> managerAction)
        {
            Borrower borrower = SelectedBorrower;
            if (borrower == null) return;

            FormValidator validator = new FormValidator(ReasonErrorProvider);
            validator.Require(SuspendReasonTextBox, "Reason");
            if (!validator.ShowSummary(MessageTitle)) return;

            DialogResult answer = MessageBox.Show(actionName + " " + borrower.FullName + "?", MessageTitle,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                managerAction(Session.CurrentUser, borrower.BorrowerId, SuspendReasonTextBox.Text);
                SuspendReasonTextBox.Clear();
            }
            catch (BusinessRuleException ex)
            {
                // Usually means someone else changed this borrower first, so reload the list below.
                MessageBox.Show(ex.Message, MessageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            RefreshData();
        }
    }
}
