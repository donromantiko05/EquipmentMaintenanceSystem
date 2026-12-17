using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    // BISAYA: Screen ra ni: mokuha sa gi-type ug motawag sa manager. Duha ka interface ang gi-implement:
    //   IRoleAware (tago sa button depende sa role) ug IRefreshable (pag-load sa datos).
    /// <summary>
    /// Reserve and check out equipment. The form on the right works in two ways:
    /// select an available item to make a NEW reservation or walk-in checkout, or select a
    /// reservation to approve, decline, cancel or check it out.
    /// Borrowers tick up to five items and request them together.
    /// All rules are checked in ReservationManager and CheckoutManager.
    /// </summary>
    public partial class ReservationCheckoutView : UserControl, IRoleAware, IRefreshable
    {
        private const string MessageTitle = "Reservations & Checkouts";
        private const int PickupHour = 9;
        private const int ReturnHour = 17;

        private readonly EquipmentManager equipmentManager;
        private readonly BorrowerManager borrowerManager;
        private readonly ReservationManager reservationManager;
        private readonly CheckoutManager checkoutManager;

        /// <summary>
        /// Items a borrower ticked, with the units of each. They stay picked when the list is filtered.
        /// </summary>
        private readonly List<RequestedItem> pickedItems = new List<RequestedItem>();

        /// <summary>Units the logged-in borrower can still reserve.</summary>
        private int remainingUnits;

        private List<Borrower> borrowers = new List<Borrower>();
        private bool canProcess;
        private bool isLoading;

        /// <summary>The slip in the preview, or null when no slip is shown.</summary>
        private Checkout shownCheckout;

        public ReservationCheckoutView(EquipmentManager equipmentManager, BorrowerManager borrowerManager,
            ReservationManager reservationManager, CheckoutManager checkoutManager)
        {
            InitializeComponent();
            this.equipmentManager = equipmentManager;
            this.borrowerManager = borrowerManager;
            this.reservationManager = reservationManager;
            this.checkoutManager = checkoutManager;

            UiTheme.StyleGrid(AvailableGrid);
            UiTheme.StyleGrid(ReservationsGrid);
            UiTheme.EnableStatusBadges(AvailableGrid, "AvailConditionColumn");
            UiTheme.EnableStatusBadges(ReservationsGrid, "ReservationStatusColumn");
            UiTheme.GrayWhenDisabled(CreateReservationButton, ApproveButton, DeclineButton,
                ProcessCheckoutButton, CancelReservationButton, PrintSlipButton);

            PickupFilterDatePicker.Value = AppClock.Today;
            ReturnFilterDatePicker.Value = AppClock.Today.AddDays(1);
            BorrowerComboBox.DisplayMember = "DisplayName";
            QuantityNumericUpDown.ValueChanged += QuantityNumericUpDown_ValueChanged;
        }

        private AvailableEquipment SelectedItem
        {
            get
            {
                return AvailableGrid.SelectedRows.Count == 0
                    ? null
                    : AvailableGrid.SelectedRows[0].Tag as AvailableEquipment;
            }
        }

        /// <summary>What a new reservation is for: the ticked items of a borrower, or the one row staff selected.</summary>
        private List<RequestedItem> ChosenItems
        {
            get
            {
                if (!canProcess) return pickedItems;

                AvailableEquipment item = SelectedItem;
                return item == null
                    ? new List<RequestedItem>()
                    : new List<RequestedItem> { new RequestedItem(item.Equipment, (int)QuantityNumericUpDown.Value) };
            }
        }

        /// <summary>The ticked item whose row is selected. Its units are shown in the Quantity box.</summary>
        private RequestedItem SelectedPick
        {
            get { return SelectedItem == null ? null : FindPicked(SelectedItem); }
        }

        private int PickedUnits
        {
            get { return pickedItems.Sum(picked => picked.Quantity); }
        }

        private Reservation SelectedReservation
        {
            get
            {
                return ReservationsGrid.SelectedRows.Count == 0
                    ? null
                    : ReservationsGrid.SelectedRows[0].Tag as Reservation;
            }
        }

        /// <summary>Borrowers may only request reservations for themselves.</summary>
        void IRoleAware.ApplyAccess(User user)
        {
            canProcess = user.CanProcessCheckouts;

            ApproveButton.Visible = canProcess;
            DeclineButton.Visible = canProcess;
            ProcessCheckoutButton.Visible = canProcess;
            ReservationBorrowerColumn.Visible = canProcess;

            // Staff-only fields: who issued it, condition at handover.
            IssuingStaffLabel.Visible = canProcess;
            IssuingStaffTextBox.Visible = canProcess;
            CheckoutConditionLabel.Visible = canProcess;
            CheckoutConditionComboBox.Visible = canProcess;
            IssuingStaffTextBox.Text = user.FullName;

            if (!canProcess)
            {
                AvailPickColumn.Visible = true;
                CreateReservationButton.Text = "Request Reservation";
                ReservationsHeaderLabel.Text = "My Reservations";
                ViewCheckoutsButton.Text = "My Checkouts";
            }
        }

        public void RefreshData()
        {
            // The app may have been left open since yesterday. Test mode keeps any date.
            if (!AppClock.IsTestMode && PickupFilterDatePicker.Value.Date < AppClock.Today)
            {
                PickupFilterDatePicker.Value = AppClock.Today;
            }

            if (ReturnFilterDatePicker.Value.Date < PickupFilterDatePicker.Value.Date)
            {
                ReturnFilterDatePicker.Value = PickupFilterDatePicker.Value.Date.AddDays(1);
            }

            NamedItemComboBox.Fill(CategoryComboBox, "All Categories",
                equipmentManager.GetCategories(Session.CurrentUser),
                NamedItemComboBox.GetSelectedId(CategoryComboBox));
            NamedItemComboBox.Fill(LocationComboBox, "All Locations",
                equipmentManager.GetLocations(Session.CurrentUser),
                NamedItemComboBox.GetSelectedId(LocationComboBox));

            Borrower self = Session.CurrentUser as Borrower;
            borrowers = self != null
                ? new List<Borrower> { self }
                : borrowerManager.Search(Session.CurrentUser, string.Empty, BorrowerStatus.Active);

            pickedItems.Clear();
            ReloadLists(null);
        }

        /// <summary>Lists the items that are free in the chosen dates, and copies those dates to the form.</summary>
        private void LoadAvailable()
        {
            DateTime firstDay = PickupFilterDatePicker.Value.Date;
            DateTime lastDay = ReturnFilterDatePicker.Value.Date;
            List<AvailableEquipment> items = reservationManager.SearchAvailable(Session.CurrentUser,
                NamedItemComboBox.GetSelectedId(CategoryComboBox),
                NamedItemComboBox.GetSelectedId(LocationComboBox), firstDay, lastDay);

            isLoading = true;
            try
            {
                AvailableGrid.Rows.Clear();
                foreach (AvailableEquipment item in items)
                {
                    int index = AvailableGrid.Rows.Add(FindPicked(item) != null, item.Equipment.AssetTag, item.Equipment.Name,
                        item.Equipment.Category.Name, item.Equipment.Location.Name,
                        item.Equipment.Condition.ToString(), item.FreeUnits);
                    AvailableGrid.Rows[index].Tag = item;
                }

                AvailableGrid.ClearSelection();
            }
            finally
            {
                isLoading = false;
            }

            UseSearchDates();
        }

        /// <summary>Copies the searched dates to the form, as 9:00 AM pickup and 5:00 PM return.</summary>
        private void UseSearchDates()
        {
            PickupDatePicker.Value = PickupFilterDatePicker.Value.Date.AddHours(PickupHour);
            ReturnDatePicker.Value = ReturnFilterDatePicker.Value.Date.AddHours(ReturnHour);
        }

        private RequestedItem FindPicked(AvailableEquipment item)
        {
            return pickedItems.Find(picked => picked.Equipment.EquipmentId == item.Equipment.EquipmentId);
        }

        private void AvailableGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Clicking a ticked row outside its box only selects it, so its quantity can be changed.
            DataGridViewRow row = AvailableGrid.Rows[e.RowIndex];
            if (e.ColumnIndex == AvailPickColumn.Index || FindPicked((AvailableEquipment)row.Tag) == null)
            {
                TogglePick(row);
            }
        }

        private void AvailableGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && AvailableGrid.SelectedRows.Count > 0)
            {
                e.Handled = true;
                TogglePick(AvailableGrid.SelectedRows[0]);
            }
        }

        /// <summary>Borrowers only: ticks or unticks an item, up to the borrowing limit.</summary>
        private void TogglePick(DataGridViewRow row)
        {
            if (canProcess) return;

            AvailableEquipment item = (AvailableEquipment)row.Tag;
            RequestedItem picked = FindPicked(item);
            if (picked != null)
            {
                pickedItems.Remove(picked);
            }
            else if (PickedUnits >= remainingUnits)
            {
                ShowWarning("This is over your borrowing limit. Units you can still reserve: " + remainingUnits +
                    ".\nEvery unit counts, including what you already reserved or borrowed.");
                return;
            }
            else
            {
                pickedItems.Add(new RequestedItem(item.Equipment, 1));
            }

            row.Cells[AvailPickColumn.Index].Value = picked == null;
            ShowSelection();
        }

        /// <summary>Borrowers only: saves the typed quantity in the ticked item.</summary>
        private void QuantityNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            RequestedItem picked = SelectedPick;
            if (isLoading || canProcess || picked == null) return;

            picked.Quantity = (int)QuantityNumericUpDown.Value;
            ShowPicked();
        }

        /// <param name="selectedId">The reservation to select afterwards, or null for none.</param>
        private void LoadReservations(int? selectedId)
        {
            List<Reservation> reservations =
                reservationManager.GetReservations(Session.CurrentUser, ShowClosedCheckBox.Checked);

            isLoading = true;
            try
            {
                ReservationsGrid.Rows.Clear();
                foreach (Reservation reservation in reservations)
                {
                    int index = ReservationsGrid.Rows.Add(reservation.ReservationId, reservation.BorrowerName,
                        reservation.AssetTag + " - " + reservation.EquipmentName, reservation.Quantity,
                        reservation.PickupDate.ToString("MMM dd"), reservation.ReturnDate.ToString("MMM dd"),
                        reservation.Status.ToString());
                    ReservationsGrid.Rows[index].Tag = reservation;
                }

                ReservationsGrid.ClearSelection();
                foreach (DataGridViewRow row in ReservationsGrid.Rows)
                {
                    if (((Reservation)row.Tag).ReservationId == selectedId)
                    {
                        AvailableGrid.ClearSelection();
                        ReservationsGrid.CurrentCell = row.Cells[0];
                        row.Selected = true;
                    }
                }
            }
            finally
            {
                isLoading = false;
            }
        }

        private void AvailableGrid_SelectionChanged(object sender, EventArgs e)
        {
            SelectOnlyIn(AvailableGrid, ReservationsGrid);
        }

        private void ReservationsGrid_SelectionChanged(object sender, EventArgs e)
        {
            SelectOnlyIn(ReservationsGrid, AvailableGrid);
        }

        /// <summary>Only one of the two lists can have a selected row, so the form always has one meaning.</summary>
        private void SelectOnlyIn(DataGridView grid, DataGridView otherGrid)
        {
            if (isLoading || grid.SelectedRows.Count == 0) return;

            isLoading = true;
            otherGrid.ClearSelection();
            isLoading = false;

            ShowSelection();
        }

        /// <summary>Fills the form from the selected reservation or item and enables the buttons that apply.</summary>
        private void ShowSelection()
        {
            Reservation reservation = SelectedReservation;
            List<RequestedItem> items = ChosenItems;
            bool isNew = reservation == null;

            // Coming back from a reservation: replace its dates. Otherwise keep the dates that were typed.
            if (isNew && !PickupDatePicker.Enabled)
            {
                UseSearchDates();
            }

            BorrowerComboBox.Enabled = isNew && canProcess;
            QuantityNumericUpDown.Enabled = isNew && (canProcess || SelectedPick != null);
            PickupDatePicker.Enabled = isNew;
            ReturnDatePicker.Enabled = isNew;
            CheckoutConditionComboBox.SelectedIndex = -1;

            if (isNew)
            {
                ShowNewForm(items);
            }
            else
            {
                ShowReservation(reservation);
            }

            bool isPending = !isNew && reservation.Status == ReservationStatus.Pending;
            bool isApproved = !isNew && reservation.Status == ReservationStatus.Approved;
            CreateReservationButton.Enabled = isNew && items.Count > 0;
            ApproveButton.Enabled = isPending;
            DeclineButton.Enabled = isPending;
            CancelReservationButton.Enabled = isPending || isApproved;
            ProcessCheckoutButton.Enabled = isApproved || (isNew && items.Count > 0);
            CheckoutConditionComboBox.Enabled = ProcessCheckoutButton.Enabled;
        }

        /// <param name="items">The chosen items; empty when nothing is chosen yet.</param>
        private void ShowNewForm(List<RequestedItem> items)
        {
            CheckoutHeaderLabel.Text = canProcess ? "New Reservation or Checkout" : "New Reservation";
            FillBorrowers();

            // Staff have one selected item. A borrower can tick several, and edits the one that is selected.
            RequestedItem current = canProcess ? items.FirstOrDefault() : SelectedPick;
            ItemTextBox.Text = current != null ? current.Equipment.AssetTag + " - " + current.Equipment.Name
                : items.Count == 0 ? "Select an item from the list"
                : "Click a ticked item to set its quantity";
            ShowQuantity(current);

            if (!canProcess && items.Count > 0)
            {
                ShowPicked();
            }
            else
            {
                ShowPreview("Checkout Slip", "Select a reservation to see its details." + Environment.NewLine +
                    "After a checkout, the slip appears here.", null);
            }
        }

        /// <summary>Shows the units of the current item. The box cannot go over the free units or the limit.</summary>
        private void ShowQuantity(RequestedItem current)
        {
            int maximum = current == null ? 1 : SelectedItem.FreeUnits;
            if (current != null && !canProcess)
            {
                int otherUnits = PickedUnits - current.Quantity;
                maximum = Math.Max(1, Math.Min(maximum, remainingUnits - otherUnits));
            }

            isLoading = true;
            QuantityNumericUpDown.Maximum = maximum;
            QuantityNumericUpDown.Value = canProcess || current == null ? 1 : Math.Min(current.Quantity, maximum);
            isLoading = false;
        }

        /// <summary>Borrowers only: lists the ticked items and counts their units against the limit.</summary>
        private void ShowPicked()
        {
            ShowPreview("Selected Equipment (" + PickedUnits + " of " + remainingUnits + " units)",
                ListItems(pickedItems), null);
        }

        private static string ListItems(List<RequestedItem> items)
        {
            List<string> lines = new List<string>();
            foreach (RequestedItem item in items)
            {
                lines.Add(item.Quantity + " x " + item.Equipment.AssetTag + "  " + item.Equipment.Name);
            }

            return string.Join(Environment.NewLine, lines);
        }

        private void ShowReservation(Reservation reservation)
        {
            CheckoutHeaderLabel.Text = "Reservation No. " + reservation.ReservationId + " - " + reservation.Status;
            BorrowerComboBox.Items.Clear();
            BorrowerComboBox.Items.Add(reservation.BorrowerCode + " - " + reservation.BorrowerName);
            BorrowerComboBox.SelectedIndex = 0;
            ItemTextBox.Text = reservation.AssetTag + " - " + reservation.EquipmentName;
            QuantityNumericUpDown.Maximum = reservation.Quantity;
            QuantityNumericUpDown.Value = reservation.Quantity;
            PickupDatePicker.Value = reservation.PickupDate;
            ReturnDatePicker.Value = reservation.ReturnDate;
            ShowPreview("Reservation Details", CheckoutSlipFormatter.Format(reservation), null);
        }

        /// <summary>Fills the borrower list and keeps the borrower that was chosen before.</summary>
        private void FillBorrowers()
        {
            Borrower previous = BorrowerComboBox.SelectedItem as Borrower;

            BorrowerComboBox.Items.Clear();
            foreach (Borrower borrower in borrowers)
            {
                BorrowerComboBox.Items.Add(borrower);
                if (!canProcess || (previous != null && borrower.BorrowerId == previous.BorrowerId))
                {
                    BorrowerComboBox.SelectedItem = borrower;
                }
            }
        }

        private void ShowPreview(string header, string text, Checkout checkout)
        {
            SlipHeaderLabel.Text = header;
            SlipPreviewLabel.Text = text;
            shownCheckout = checkout;
            PrintSlipButton.Enabled = checkout != null;
        }

        private void SearchAvailabilityButton_Click(object sender, EventArgs e)
        {
            Run(() => ReloadLists(null));
        }

        private void ShowClosedCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            Reservation selected = SelectedReservation;
            LoadReservations(selected == null ? (int?)null : selected.ReservationId);
            ShowSelection();
        }

        private void CreateReservationButton_Click(object sender, EventArgs e)
        {
            List<RequestedItem> items = ChosenItems;
            if (items.Count == 0) return;

            Borrower borrower = GetChosenBorrower();
            if (borrower == null) return;

            Run(() =>
            {
                List<int> reservationIds = reservationManager.CreateMany(Session.CurrentUser, borrower.BorrowerId,
                    items, PickupDatePicker.Value, ReturnDatePicker.Value);
                pickedItems.Clear();
                ReloadLists(reservationIds[0]);
            });
        }

        private void ApproveButton_Click(object sender, EventArgs e)
        {
            Reservation reservation = SelectedReservation;
            if (reservation == null) return;

            Run(() =>
            {
                reservationManager.Approve(Session.CurrentUser, reservation.ReservationId);
                ReloadLists(reservation.ReservationId);
            });
        }

        private void DeclineButton_Click(object sender, EventArgs e)
        {
            CloseReservation("Decline", reservationManager.Decline);
        }

        private void CancelReservationButton_Click(object sender, EventArgs e)
        {
            CloseReservation("Cancel", reservationManager.Cancel);
        }

        /// <summary>Decline and Cancel work the same way: ask for a reason, then call the manager.</summary>
        private void CloseReservation(string actionName, Action<User, int, string> managerAction)
        {
            Reservation reservation = SelectedReservation;
            if (reservation == null) return;

            using (ReasonForm reasonForm = new ReasonForm(actionName + " Reservation",
                actionName + " reservation No. " + reservation.ReservationId + " of " + reservation.BorrowerName +
                " for " + reservation.AssetTag + " - " + reservation.EquipmentName + "?",
                "Confirm",
                reason => managerAction(Session.CurrentUser, reservation.ReservationId, reason)))
            {
                if (reasonForm.ShowDialog(this) == DialogResult.OK)
                {
                    Run(() => ReloadLists(null));
                }
            }
        }

        // BISAYA: FLOW 1 - Gi-click sa Staff o Admin ang "Process Checkout".
        //   Ang form mosusi ra kung naay napili ug mangayo og kumpirmasyon (Yes/No).
        private void ProcessCheckoutButton_Click(object sender, EventArgs e)
        {
            Reservation reservation = SelectedReservation;
            AvailableEquipment item = SelectedItem;
            if (reservation == null && item == null) return;

            // A reservation already knows its borrower; a walk-in needs one from the list.
            Borrower borrower = reservation == null ? GetChosenBorrower() : null;
            if (reservation == null && borrower == null) return;

            if (CheckoutConditionComboBox.SelectedIndex < 0)
            {
                ShowWarning("Check the item and choose its condition first.");
                return;
            }

            DialogResult answer = MessageBox.Show("Hand over " + QuantityNumericUpDown.Value + " x " +
                ItemTextBox.Text + " now?\n\nBorrower: " + BorrowerComboBox.Text +
                "\nDue: " + ReturnDatePicker.Value.ToString("MMM dd, yyyy h:mm tt"),
                MessageTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            Run(() => CheckOut(reservation, item, borrower));
        }

        private void CheckOut(Reservation reservation, AvailableEquipment item, Borrower borrower)
        {
            EquipmentCondition condition = EnumText.Parse<EquipmentCondition>(CheckoutConditionComboBox.Text);
            // BISAYA: FLOW 2 - Ipasa sa CheckoutManager. Duha ka klase: naay reservation, o walk-in.
            //   Ang tinuod nga mga rules didto susihon, dili diri sa form.
            Checkout checkout = reservation != null
                ? checkoutManager.CheckOutReservation(Session.CurrentUser, reservation.ReservationId, condition)
                : checkoutManager.CheckOutWalkIn(Session.CurrentUser, borrower.BorrowerId,
                    item.Equipment.EquipmentId, (int)QuantityNumericUpDown.Value, ReturnDatePicker.Value, condition);

            // BISAYA: FLOW 7 - Nahuman na ug na-save. I-load pag-usab ang mga lista ug ipakita ang slip.
            ReloadLists(null);
            ShowSlip(checkout);
        }

        private void ViewCheckoutsButton_Click(object sender, EventArgs e)
        {
            using (CheckoutListForm listForm =
                new CheckoutListForm(checkoutManager.GetCheckouts(Session.CurrentUser)))
            {
                if (listForm.ShowDialog(this) == DialogResult.OK)
                {
                    ShowSlip(listForm.SelectedCheckout);
                }
            }
        }

        private void PrintSlipButton_Click(object sender, EventArgs e)
        {
            if (shownCheckout == null) return;

            try
            {
                SlipPrinter.ShowPreview(this, shownCheckout.SlipNumber, CheckoutSlipFormatter.Format(shownCheckout));
            }
            catch (System.Drawing.Printing.InvalidPrinterException)
            {
                ShowWarning("No printer was found on this computer.");
            }
        }

        private void ShowSlip(Checkout checkout)
        {
            ShowPreview("Checkout Slip", CheckoutSlipFormatter.Format(checkout), checkout);

            // On a small window the slip is below the form, so scroll down to it.
            RightScrollPanel.ScrollControlIntoView(SlipCardPanel);
        }

        private Borrower GetChosenBorrower()
        {
            Borrower borrower = BorrowerComboBox.SelectedItem as Borrower;
            if (borrower == null)
            {
                ShowWarning("Choose a borrower first.");
            }

            return borrower;
        }

        private void ReloadLists(int? selectedReservationId)
        {
            Borrower self = Session.CurrentUser as Borrower;
            if (self != null)
            {
                remainingUnits = reservationManager.GetRemainingUnits(self);
                AvailableHeaderLabel.Text = "Available Equipment - units you can still reserve: " + remainingUnits;
            }

            LoadAvailable();
            LoadReservations(selectedReservationId);
            ShowSelection();
        }

        // BISAYA: Kung naay rule nga nalapas, ang manager mo-throw ug diri saluon (catch) para ipakita ang mensahe.
        /// <summary>Runs an action and shows a warning when it breaks a rule. The typed values stay.</summary>
        private static void Run(Action action)
        {
            try
            {
                action();
            }
            catch (BusinessRuleException ex)
            {
                ShowWarning(ex.Message);
            }
        }

        private static void ShowWarning(string message)
        {
            MessageBox.Show(message, MessageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
