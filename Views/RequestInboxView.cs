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
    /// <summary>Admin screen: answer the requests sent by borrowers. Pending ones come first.</summary>
    public partial class RequestInboxView : UserControl, IRefreshable
    {
        private const string MessageTitle = "Borrower Requests";

        private readonly BorrowerRequestManager requestManager;
        private bool isLoading;
        private int shownRequestId;

        public RequestInboxView(BorrowerRequestManager requestManager)
        {
            InitializeComponent();
            this.requestManager = requestManager;

            UiTheme.StyleGrid(RequestsGrid);
            UiTheme.EnableStatusBadges(RequestsGrid, "StatusColumn");
            UiTheme.GrayWhenDisabled(ApproveButton, DeclineButton);

            // MainForm calls RefreshData when the screen is shown, so do not load here.
            isLoading = true;
            UiTheme.SelectFirstItem(StatusFilterComboBox);
            isLoading = false;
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

            // The first item is "All"; the others are the RequestStatus names.
            RequestStatus? status = null;
            if (StatusFilterComboBox.SelectedIndex > 0)
            {
                status = (RequestStatus)Enum.Parse(typeof(RequestStatus), StatusFilterComboBox.Text);
            }

            List<BorrowerRequest> requests = requestManager.GetInbox(Session.CurrentUser, status);

            isLoading = true;
            try
            {
                RequestsGrid.Rows.Clear();
                foreach (BorrowerRequest request in requests)
                {
                    int index = RequestsGrid.Rows.Add(
                        request.CreatedAt.ToString("MMM dd, yyyy"),
                        request.BorrowerName,
                        request.Subject,
                        request.EquipmentName ?? "-",
                        request.Status.ToString());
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
        }

        private void ShowSelectedRequest()
        {
            BorrowerRequest request = SelectedRequest;
            bool isPending = request != null && request.Status == RequestStatus.Pending;

            DetailsTextBox.Text = RequestDetailsFormatter.Format(request);

            // Keep a half-typed reply when the same request is only being refreshed.
            int requestId = request == null ? 0 : request.RequestId;
            if (requestId != shownRequestId || !isPending)
            {
                ResponseTextBox.Clear();
            }

            shownRequestId = requestId;
            ResponseTextBox.Enabled = isPending;
            ApproveButton.Enabled = isPending;
            DeclineButton.Enabled = isPending;
            ResponseErrorProvider.Clear();
        }

        private void RequestsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                ShowSelectedRequest();
            }
        }

        private void StatusFilterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                RefreshData();
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void ApproveButton_Click(object sender, EventArgs e)
        {
            ResponseErrorProvider.Clear();
            Respond("Approve", requestManager.Approve);
        }

        private void DeclineButton_Click(object sender, EventArgs e)
        {
            FormValidator validator = new FormValidator(ResponseErrorProvider);
            validator.Require(ResponseTextBox, "A reason for declining");
            if (!validator.ShowSummary(MessageTitle)) return;

            Respond("Decline", requestManager.Decline);
        }

        /// <summary>Shared steps of both buttons: confirm, then call the manager method passed in.</summary>
        private void Respond(string actionName, Action<User, int, string> managerAction)
        {
            BorrowerRequest request = SelectedRequest;
            if (request == null) return;

            DialogResult answer = MessageBox.Show(
                actionName + " the request \"" + request.Subject + "\" from " + request.BorrowerName + "?",
                MessageTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                managerAction(Session.CurrentUser, request.RequestId, ResponseTextBox.Text);
            }
            catch (BusinessRuleException ex)
            {
                // Usually means the borrower cancelled first, so reload to show the current state.
                MessageBox.Show(ex.Message, MessageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            RefreshData();
        }
    }
}
