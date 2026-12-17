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
    /// <summary>Borrower screen: ask the Admin for equipment and see the answers.</summary>
    public partial class MyRequestsView : UserControl, IRefreshable
    {
        private const string MessageTitle = "My Requests";

        // The first two items of the equipment list. The catalog items come after them.
        private const string QuestionOption = "Asking about an equipment";
        private const string OtherOption = "Request for an equipment (not in the list)";

        private readonly BorrowerRequestManager requestManager;
        private readonly EquipmentManager equipmentManager;
        private bool isLoading;

        public MyRequestsView(BorrowerRequestManager requestManager, EquipmentManager equipmentManager)
        {
            InitializeComponent();
            this.requestManager = requestManager;
            this.equipmentManager = equipmentManager;

            UiTheme.StyleGrid(RequestsGrid);
            UiTheme.EnableStatusBadges(RequestsGrid, "StatusColumn");
            UiTheme.GrayWhenDisabled(CancelRequestButton);
        }

        private BorrowerRequest SelectedRequest
        {
            get
            {
                return RequestsGrid.SelectedRows.Count == 0
                    ? null
                    : RequestsGrid.SelectedRows[0].Tag as BorrowerRequest;
            }
        }

        public void RefreshData()
        {
            BorrowerRequest previous = SelectedRequest;
            List<BorrowerRequest> requests = requestManager.GetOwn(Session.CurrentUser);

            isLoading = true;
            try
            {
                RequestsGrid.Rows.Clear();
                foreach (BorrowerRequest request in requests)
                {
                    int index = RequestsGrid.Rows.Add(
                        request.CreatedAt.ToString("MMM dd, yyyy"),
                        request.Subject,
                        request.EquipmentName ?? "-",
                        request.Status.ToString(),
                        request.RespondedByName ?? "-",
                        request.RespondedAt.HasValue ? request.RespondedAt.Value.ToString("MMM dd, yyyy") : "-");
                    RequestsGrid.Rows[index].Tag = request;

                    if (previous != null && request.RequestId == previous.RequestId)
                    {
                        RequestsGrid.CurrentCell = RequestsGrid.Rows[index].Cells[0];
                    }
                }
            }
            finally
            {
                isLoading = false;
            }

            ShowSelectedRequest();
            LoadEquipmentList();
        }

        /// <summary>True when the borrower wants to type the equipment, because it is not in the list.</summary>
        private bool IsOtherEquipment
        {
            get { return EquipmentComboBox.Text == OtherOption; }
        }

        private RequestType SelectedType
        {
            get
            {
                return EquipmentComboBox.SelectedIndex < 0 ? RequestType.General
                    : EquipmentComboBox.Text == QuestionOption ? RequestType.Question
                    : RequestType.Equipment;
            }
        }

        /// <summary>The picked or typed equipment. Empty when there is none.</summary>
        private string SelectedEquipment
        {
            get
            {
                if (IsOtherEquipment) return OtherEquipmentTextBox.Text;
                return SelectedType == RequestType.Equipment ? EquipmentComboBox.Text : string.Empty;
            }
        }

        /// <summary>Lists the two general options and the items a borrower can ask for.</summary>
        private void LoadEquipmentList()
        {
            List<Equipment> items = equipmentManager.Search(Session.CurrentUser, string.Empty, null, null, null);

            string pickedText = EquipmentComboBox.Text;
            EquipmentComboBox.Items.Clear();
            EquipmentComboBox.Items.Add(QuestionOption);
            EquipmentComboBox.Items.Add(OtherOption);
            foreach (Equipment item in items)
            {
                if (item.Status != EquipmentStatus.Lost && item.Status != EquipmentStatus.Retired)
                {
                    EquipmentComboBox.Items.Add(item.AssetTag + " - " + item.Name);
                }
            }

            EquipmentComboBox.SelectedIndex = EquipmentComboBox.Items.IndexOf(pickedText);
            ShowOtherEquipment();
        }

        private void ShowOtherEquipment()
        {
            OtherEquipmentLabel.Visible = IsOtherEquipment;
            OtherEquipmentTextBox.Visible = IsOtherEquipment;
        }

        private void EquipmentComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowOtherEquipment();
        }

        private void ShowSelectedRequest()
        {
            BorrowerRequest request = SelectedRequest;
            DetailsTextBox.Text = RequestDetailsFormatter.Format(request);
            CancelRequestButton.Enabled = request != null && request.Status == RequestStatus.Pending;
        }

        private void RequestsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                ShowSelectedRequest();
            }
        }

        private void SendButton_Click(object sender, EventArgs e)
        {
            FormValidator validator = new FormValidator(RequestErrorProvider);
            validator.Require(MessageTextBox, "Message");
            if (!validator.ShowSummary(MessageTitle)) return;

            try
            {
                requestManager.Send(Session.CurrentUser, SelectedType, SelectedEquipment,
                    SubjectTextBox.Text, MessageTextBox.Text);
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, MessageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EquipmentComboBox.SelectedIndex = -1;
            OtherEquipmentTextBox.Clear();
            SubjectTextBox.Clear();
            MessageTextBox.Clear();
            RefreshData();

            MessageBox.Show("Your request was sent to the Admin.", MessageTitle,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CancelRequestButton_Click(object sender, EventArgs e)
        {
            BorrowerRequest request = SelectedRequest;
            if (request == null) return;

            DialogResult answer = MessageBox.Show("Cancel the request \"" + request.Subject + "\"?",
                MessageTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                requestManager.Cancel(Session.CurrentUser, request.RequestId);
            }
            catch (BusinessRuleException ex)
            {
                // Usually means the Admin answered first, so reload to show the answer.
                MessageBox.Show(ex.Message, MessageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            RefreshData();
        }
    }
}
