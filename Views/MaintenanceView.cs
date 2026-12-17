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
    // BISAYA: Duha ka interface ang gi-implement: IRoleAware ug IRefreshable.
    //   Ang Staff maka-report ra og problema; ang Admin ra ang maka-usab sa status.
    /// <summary>
    /// Admin and Staff screen for work orders. Staff report problems and follow the progress;
    /// the Admin moves a work order to its next status. All rules are checked in MaintenanceManager.
    /// </summary>
    public partial class MaintenanceView : UserControl, IRoleAware, IRefreshable
    {
        private const string MessageTitle = "Maintenance";
        private const string DateFormat = "MMM dd, yyyy";

        /// <summary>A date picker cannot be empty, so this format shows nothing.</summary>
        private const string EmptyDateFormat = " ";

        private readonly MaintenanceManager maintenanceManager;
        private List<MaintenanceRequest> requests = new List<MaintenanceRequest>();
        private List<Equipment> equipment = new List<Equipment>();
        private bool canManage;
        private bool isLoading;

        /// <summary>The work order in the form, or null while a new one is being typed.</summary>
        private MaintenanceRequest shownRequest;

        public MaintenanceView(MaintenanceManager maintenanceManager)
        {
            InitializeComponent();
            this.maintenanceManager = maintenanceManager;

            UiTheme.StyleGrid(WorkOrdersGrid);
            UiTheme.StyleGrid(ServiceHistoryGrid);
            UiTheme.EnableStatusBadges(WorkOrdersGrid, "WoStatusColumn");
            UiTheme.GrayWhenDisabled(SaveWorkOrderButton);

            isLoading = true;
            StatusFilterComboBox.SelectedIndex = 0;
            isLoading = false;
        }

        private MaintenanceRequest SelectedRequest
        {
            get
            {
                return WorkOrdersGrid.SelectedRows.Count == 0
                    ? null
                    : WorkOrdersGrid.SelectedRows[0].Tag as MaintenanceRequest;
            }
        }

        private Equipment SelectedEquipment
        {
            get { return AssetComboBox.SelectedIndex < 0 ? null : equipment[AssetComboBox.SelectedIndex]; }
        }

        /// <summary>Only the Admin can move a work order to another status.</summary>
        void IRoleAware.ApplyAccess(User user)
        {
            canManage = user.CanManageMaintenance;
        }

        /// <summary>Loads the work orders. The open form, or a report that is being typed, stays.</summary>
        public void RefreshData()
        {
            string typedAsset = AssetComboBox.Text;
            equipment = maintenanceManager.GetEquipment(Session.CurrentUser);
            if (shownRequest == null)
            {
                FillAssets(typedAsset);
            }

            ReloadRequests(shownRequest == null ? (int?)null : shownRequest.RequestId);
        }

        /// <param name="selectedId">The work order to show afterwards, or null to keep the new form.</param>
        private void ReloadRequests(int? selectedId)
        {
            requests = maintenanceManager.GetRequests(Session.CurrentUser);
            ShowCounts();
            FillGrid(selectedId);

            if (selectedId.HasValue)
            {
                ShowRequest(requests.Find(request => request.RequestId == selectedId));
            }
            else
            {
                UpdateNewForm();
            }
        }

        private void ShowCounts()
        {
            ShowCount(ReportedBadgeLabel, MaintenanceStatus.Reported);
            ShowCount(ScheduledBadgeLabel, MaintenanceStatus.Scheduled);
            ShowCount(InProgressBadgeLabel, MaintenanceStatus.InProgress);
            ShowCount(CompletedBadgeLabel, MaintenanceStatus.Completed);
            ShowCount(CancelledBadgeLabel, MaintenanceStatus.Cancelled);
        }

        private void ShowCount(Label label, MaintenanceStatus status)
        {
            label.Text = EnumText.ToDisplay(status) + " " + requests.Count(request => request.Status == status);
        }

        private void FillGrid(int? selectedId)
        {
            isLoading = true;
            try
            {
                WorkOrdersGrid.Rows.Clear();
                foreach (MaintenanceRequest request in requests)
                {
                    string status = EnumText.ToDisplay(request.Status);
                    if (StatusFilterComboBox.SelectedIndex > 0 && StatusFilterComboBox.Text != status) continue;

                    int index = WorkOrdersGrid.Rows.Add(request.WorkOrderNumber, request.AssetTag,
                        request.EquipmentName, request.IssueDescription, request.AssignedTo ?? "-",
                        request.ScheduledDate.HasValue ? request.ScheduledDate.Value.ToString("MMM dd") : "-",
                        status);
                    WorkOrdersGrid.Rows[index].Tag = request;
                }

                WorkOrdersGrid.ClearSelection();
                foreach (DataGridViewRow row in WorkOrdersGrid.Rows)
                {
                    if (((MaintenanceRequest)row.Tag).RequestId == selectedId)
                    {
                        WorkOrdersGrid.CurrentCell = row.Cells[0];
                        row.Selected = true;
                    }
                }
            }
            finally
            {
                isLoading = false;
            }
        }

        /// <summary>Clears the form for a new report.</summary>
        private void StartNew()
        {
            shownRequest = null;
            isLoading = true;
            WorkOrdersGrid.ClearSelection();
            isLoading = false;

            IssueDescriptionTextBox.Clear();
            TechnicianComboBox.Text = string.Empty;
            WorkPerformedTextBox.Clear();
            CostNumericUpDown.Value = 0;
            FillAssets(string.Empty);
            UnitsNumericUpDown.Value = 1;
            UpdateNewForm();
        }

        /// <summary>Sets which fields can be used for a new report, without clearing what was typed.</summary>
        private void UpdateNewForm()
        {
            WorkOrderHeaderLabel.Text = "New Work Order";
            WorkPerformedLabel.Text = "Work Performed";
            ShowDate(CompletionDatePicker, null);
            FillStatuses(MaintenanceStatus.Reported, new List<MaintenanceStatus>());
            UpdateFields();
            ShowHistory();
        }

        private void ShowRequest(MaintenanceRequest request)
        {
            shownRequest = request;
            WorkOrderHeaderLabel.Text = "Work Order  |  " + request.WorkOrderNumber;

            isLoading = true;
            AssetComboBox.Items.Clear();
            AssetComboBox.Items.Add(request.AssetTag + " - " + request.EquipmentName);
            AssetComboBox.SelectedIndex = 0;
            isLoading = false;

            UnitsNumericUpDown.Maximum = request.Quantity;
            UnitsNumericUpDown.Value = request.Quantity;
            IssueDescriptionTextBox.Text = request.IssueDescription;
            TechnicianComboBox.Items.Clear();
            TechnicianComboBox.Items.AddRange(maintenanceManager.GetAssignees(Session.CurrentUser).ToArray());
            TechnicianComboBox.Text = request.AssignedTo ?? string.Empty;
            ShowDate(CompletionDatePicker, request.Record == null ? (DateTime?)null : request.Record.CompletedOn);
            CostNumericUpDown.Value = request.Record == null ? 0 : request.Record.Cost;

            bool isCancelled = request.Status == MaintenanceStatus.Cancelled;
            WorkPerformedLabel.Text = isCancelled ? "Cancel Reason" : "Work Performed";
            WorkPerformedTextBox.Text = isCancelled ? request.CancelReason
                : request.Record == null ? string.Empty : request.Record.WorkPerformed;

            FillStatuses(request.Status, canManage ? request.GetNextStatuses() : new List<MaintenanceStatus>());
            UpdateFields();
            ShowHistory();
        }

        /// <summary>Lists the current status and the ones it can move to.</summary>
        private void FillStatuses(MaintenanceStatus current, List<MaintenanceStatus> nextStatuses)
        {
            isLoading = true;
            WorkOrderStatusComboBox.Items.Clear();
            WorkOrderStatusComboBox.Items.Add(EnumText.ToDisplay(current));
            foreach (MaintenanceStatus status in nextStatuses)
            {
                WorkOrderStatusComboBox.Items.Add(EnumText.ToDisplay(status));
            }

            WorkOrderStatusComboBox.SelectedIndex = 0;
            isLoading = false;
        }

        /// <summary>Enables only the fields that a new report, or the chosen status, needs.</summary>
        private void UpdateFields()
        {
            bool isNew = shownRequest == null;
            bool canChange = !isNew && canManage && shownRequest.IsOpen;
            MaintenanceStatus chosen = EnumText.Parse<MaintenanceStatus>(WorkOrderStatusComboBox.Text);
            bool isScheduling = canChange && chosen == MaintenanceStatus.Scheduled;
            bool isStarting = canChange && chosen == MaintenanceStatus.InProgress && chosen != shownRequest.Status;

            AssetComboBox.Enabled = isNew;
            UnitsNumericUpDown.Enabled = isNew;
            IssueDescriptionTextBox.ReadOnly = !isNew;
            TechnicianComboBox.Enabled = isScheduling;
            SetDate(ScheduledDatePicker, isScheduling, isNew ? null : shownRequest.ScheduledDate);
            SetDate(StartDatePicker, isStarting, isNew ? null : shownRequest.StartedOn);
            WorkOrderStatusComboBox.Enabled = canChange;

            // A scheduled work order can be saved again with another technician or date.
            SaveWorkOrderButton.Enabled = isNew || isScheduling || (canChange && chosen != shownRequest.Status);
        }

        /// <summary>Shows the saved date. A date that is needed now starts at today.</summary>
        private static void SetDate(DateTimePicker picker, bool isEnabled, DateTime? savedDate)
        {
            picker.Enabled = isEnabled;
            ShowDate(picker, isEnabled && !savedDate.HasValue ? AppClock.Today : savedDate);
        }

        private static void ShowDate(DateTimePicker picker, DateTime? date)
        {
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = date.HasValue ? DateFormat : EmptyDateFormat;
            if (date.HasValue)
            {
                picker.Value = date.Value;
            }
        }

        /// <param name="selectedText">The item to select again, if it is still in the list.</param>
        private void FillAssets(string selectedText)
        {
            isLoading = true;
            AssetComboBox.Items.Clear();
            foreach (Equipment item in equipment)
            {
                AssetComboBox.Items.Add(item.AssetTag + " - " + item.Name);
            }

            AssetComboBox.SelectedIndex = AssetComboBox.Items.IndexOf(selectedText);
            isLoading = false;
            LimitUnits();
        }

        private void LimitUnits()
        {
            Equipment item = SelectedEquipment;
            UnitsNumericUpDown.Maximum = item == null ? 1 : Math.Max(1, item.QuantityOnHand);
        }

        /// <summary>Shows the finished repairs of the item in the form.</summary>
        private void ShowHistory()
        {
            ServiceHistoryGrid.Rows.Clear();
            if (shownRequest == null && SelectedEquipment == null)
            {
                HistoryHeaderLabel.Text = "Asset Service History";
                return;
            }

            int equipmentId = shownRequest != null ? shownRequest.EquipmentId : SelectedEquipment.EquipmentId;
            decimal totalCost = 0;
            foreach (MaintenanceRequest request in
                maintenanceManager.GetServiceHistory(Session.CurrentUser, equipmentId))
            {
                totalCost += request.Record.Cost;
                ServiceHistoryGrid.Rows.Add(request.Record.CompletedOn.ToString(DateFormat),
                    request.WorkOrderNumber, request.Record.WorkPerformed, request.AssignedTo,
                    request.Record.Cost.ToString("N2"));
            }

            ServiceHistoryGrid.ClearSelection();

            // Labels treat "&" as a mnemonic prefix, so escape it for display.
            HistoryHeaderLabel.Text = ("Service History  -  " + AssetComboBox.Text +
                "  (total cost " + totalCost.ToString("N2") + ")").Replace("&", "&&");
        }

        private void StatusFilterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                FillGrid(shownRequest == null ? (int?)null : shownRequest.RequestId);
            }
        }

        private void WorkOrdersGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (!isLoading && SelectedRequest != null)
            {
                ShowRequest(SelectedRequest);
            }
        }

        private void AssetComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                LimitUnits();
                ShowHistory();
            }
        }

        private void WorkOrderStatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                UpdateFields();
            }
        }

        private void NewWorkOrderButton_Click(object sender, EventArgs e)
        {
            StartNewRequest();
        }

        /// <summary>Clears the form so a new request can be typed. The dashboard uses it too.</summary>
        public void StartNewRequest()
        {
            StartNew();
            AssetComboBox.Focus();
        }

        private void ClearFormButton_Click(object sender, EventArgs e)
        {
            StartNew();
        }

        private void SaveWorkOrderButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (shownRequest == null)
                {
                    SaveNew();
                }
                else if (SaveStatus(shownRequest))
                {
                    ReloadRequests(shownRequest.RequestId);
                }
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, MessageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SaveNew()
        {
            Equipment item = SelectedEquipment;
            if (item == null)
            {
                throw new BusinessRuleException("Choose the equipment.");
            }

            ReloadRequests(maintenanceManager.Create(Session.CurrentUser, item.EquipmentId,
                (int)UnitsNumericUpDown.Value, IssueDescriptionTextBox.Text));
        }

        /// <summary>Moves the work order to the chosen status. Returns false when a dialog was closed.</summary>
        private bool SaveStatus(MaintenanceRequest request)
        {
            switch (EnumText.Parse<MaintenanceStatus>(WorkOrderStatusComboBox.Text))
            {
                case MaintenanceStatus.Scheduled:
                    maintenanceManager.Schedule(Session.CurrentUser, request.RequestId,
                        TechnicianComboBox.Text, ScheduledDatePicker.Value);
                    return true;

                case MaintenanceStatus.InProgress:
                    maintenanceManager.Start(Session.CurrentUser, request.RequestId, StartDatePicker.Value);
                    return true;

                case MaintenanceStatus.Completed:
                    return ShowDialogAndDispose(new CompleteWorkOrderForm(maintenanceManager, request));

                case MaintenanceStatus.Cancelled:
                    return ShowDialogAndDispose(new ReasonForm("Cancel Work Order",
                        "Cancel " + request.WorkOrderNumber + " for " + request.AssetTag + "?" +
                        (request.DamageReportId.HasValue
                            ? " Its damage report stays open until it is resolved in Returns."
                            : string.Empty),
                        "Confirm",
                        reason => maintenanceManager.Cancel(Session.CurrentUser, request.RequestId, reason)));

                default:
                    return false;
            }
        }

        private bool ShowDialogAndDispose(Form dialog)
        {
            using (dialog)
            {
                return dialog.ShowDialog(this) == DialogResult.OK;
            }
        }
    }
}
