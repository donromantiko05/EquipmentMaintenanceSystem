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
    /// <summary>
    /// Admin and Staff screen: choose an active checkout, check the item and its accessories,
    /// and complete the return. All rules are checked in ReturnManager.
    /// </summary>
    public partial class ReturnConditionView : UserControl, IRoleAware, IRefreshable
    {
        private const string MessageTitle = "Returns";
        private const string NoData = "-";
        private const string NoIssue = "None";
        private const string DateFormat = "MMM dd, yyyy";

        private readonly ReturnManager returnManager;
        private List<Checkout> checkouts = new List<Checkout>();
        private IPenaltyPolicy penaltyPolicy;
        private string pickedPhotoPath;
        private bool isLoading;

        public ReturnConditionView(ReturnManager returnManager)
        {
            InitializeComponent();
            this.returnManager = returnManager;

            UiTheme.GrayWhenDisabled(CompleteReturnButton, ReminderButton);
            IssueTypeComboBox.Items.Add(NoIssue);
            foreach (IssueType issueType in Enum.GetValues(typeof(IssueType)))
            {
                IssueTypeComboBox.Items.Add(EnumText.ToDisplay(issueType));
            }
        }

        private Checkout SelectedCheckout
        {
            get
            {
                int index = ActiveCheckoutComboBox.SelectedIndex;
                return index < 0 ? null : checkouts[index];
            }
        }

        /// <summary>Only the Admin can change the penalty rule.</summary>
        void IRoleAware.ApplyAccess(User user)
        {
            PenaltyRuleButton.Visible = user.CanReviewIssues;
        }

        /// <summary>Loads the active checkouts and keeps the same one selected if it is still out.</summary>
        public void RefreshData()
        {
            Checkout previous = SelectedCheckout;
            List<Checkout> active = returnManager.GetActiveCheckouts(Session.CurrentUser);
            penaltyPolicy = returnManager.GetPenaltyRule(Session.CurrentUser);

            int selectedIndex = -1;
            isLoading = true;
            try
            {
                checkouts = active;
                ActiveCheckoutComboBox.Items.Clear();
                foreach (Checkout checkout in checkouts)
                {
                    if (previous != null && checkout.CheckoutId == previous.CheckoutId)
                    {
                        selectedIndex = ActiveCheckoutComboBox.Items.Count;
                    }

                    ActiveCheckoutComboBox.Items.Add((checkout.IsOverdue ? "OVERDUE  |  " : string.Empty) +
                        checkout.SlipNumber + "  |  " + checkout.Item.AssetTag + " " +
                        checkout.Item.EquipmentName + "  |  " + checkout.BorrowerName);
                }

                ActiveCheckoutComboBox.SelectedIndex = selectedIndex;
            }
            finally
            {
                isLoading = false;
            }

            // Keep what was typed when the same checkout is only being refreshed.
            if (selectedIndex < 0)
            {
                ShowCheckout();
            }
            else
            {
                UpdatePenalty();
            }
        }

        /// <summary>Fills the screen for the selected checkout, or clears it when there is none.</summary>
        private void ShowCheckout()
        {
            Checkout checkout = SelectedCheckout;
            bool hasCheckout = checkout != null;

            SummaryBorrowerValueLabel.Text = hasCheckout ? Escape(checkout.BorrowerName) : NoData;
            SummaryAssetValueLabel.Text = hasCheckout
                ? Escape(checkout.Item.AssetTag + "  " + checkout.Item.EquipmentName +
                    (checkout.Item.Quantity > 1 ? "  x" + checkout.Item.Quantity : string.Empty))
                : NoData;
            SummaryCheckoutDateValueLabel.Text = hasCheckout ? checkout.CheckoutDate.ToString(DateFormat) : NoData;
            SummaryDueDateValueLabel.Text = hasCheckout ? checkout.DueDate.ToString(DateFormat) : NoData;
            SummaryDueDateValueLabel.ForeColor =
                hasCheckout && checkout.IsOverdue ? UiTheme.Danger : UiTheme.TextPrimary;
            SummaryConditionValueLabel.Text = hasCheckout ? checkout.Item.Condition.ToString() : NoData;

            AtCheckoutCaptionLabel.Text = "AT CHECKOUT" +
                (hasCheckout ? "  |  " + checkout.CheckoutDate.ToString(DateFormat) : string.Empty);
            AtCheckoutConditionLabel.Text = SummaryConditionValueLabel.Text;
            AtCheckoutNotesLabel.Text = hasCheckout ? Escape("Issued by " + checkout.IssuedByName) : string.Empty;

            isLoading = true;
            try
            {
                FillAccessories(checkout);
                ActualReturnDatePicker.Value = AppClock.Now;
                ReturnedConditionComboBox.SelectedIndex = -1;
                IssueTypeComboBox.SelectedIndex = 0;
                IssueQuantityNumericUpDown.Maximum = hasCheckout ? checkout.Item.Quantity : 1;
                IssueQuantityNumericUpDown.Value = 1;
                IssueNotesTextBox.Clear();
                SetPhoto(null, null);
            }
            finally
            {
                isLoading = false;
            }

            ReturnDetailsCardPanel.Enabled = hasCheckout;
            IssueCardPanel.Enabled = hasCheckout;
            CompleteReturnButton.Enabled = hasCheckout;
            ReminderButton.Enabled = hasCheckout && checkout.IsOverdue;
            ShowHint();
            UpdatePenalty();
            UpdateComparison();
        }

        /// <summary>The checklist comes from the item's own accessory list. Staff tick what came back.</summary>
        private void FillAccessories(Checkout checkout)
        {
            while (AccessoriesFlowPanel.Controls.Count > 0)
            {
                AccessoriesFlowPanel.Controls[0].Dispose();
            }

            if (checkout == null) return;

            List<string> names = returnManager.GetAccessories(Session.CurrentUser, checkout.Item.EquipmentId);
            if (names.Count == 0)
            {
                AccessoriesFlowPanel.Controls.Add(new Label
                {
                    AutoSize = true,
                    ForeColor = UiTheme.TextMuted,
                    Text = "No accessories are listed for this item."
                });
            }

            foreach (string name in names)
            {
                CheckBox checkBox = new CheckBox { AutoSize = true, Text = name, UseMnemonic = false };
                checkBox.CheckedChanged += Input_Changed;
                AccessoriesFlowPanel.Controls.Add(checkBox);
            }
        }

        private List<string> GetMissingAccessories()
        {
            List<string> missing = new List<string>();
            foreach (Control control in AccessoriesFlowPanel.Controls)
            {
                CheckBox checkBox = control as CheckBox;
                if (checkBox != null && !checkBox.Checked)
                {
                    missing.Add(checkBox.Text);
                }
            }

            return missing;
        }

        private void ShowHint()
        {
            Checkout checkout = SelectedCheckout;
            if (checkout == null)
            {
                LookupHintLabel.Text = checkouts.Count == 0
                    ? "Nothing is checked out right now."
                    : "Select an active checkout to begin the return.";
                return;
            }

            List<DateTime> reminders = returnManager.GetReminderDates(Session.CurrentUser, checkout.CheckoutId);
            LookupHintLabel.Text = reminders.Count == 0
                ? (checkout.IsOverdue ? "Not reminded yet." : "Not late.")
                : "Reminded " + reminders.Count + "x, last on " + reminders[0].ToString(DateFormat) + ".";
        }

        private void UpdatePenalty()
        {
            Checkout checkout = SelectedCheckout;
            int days = checkout == null
                ? 0
                : ReturnManager.CountOverdueDays(checkout.DueDate, ActualReturnDatePicker.Value);
            OverdueDaysValueLabel.Text = days + (days == 1 ? " day" : " days");
            PenaltyValueLabel.Text = penaltyPolicy.Calculate(days).ToString("N2");
            PenaltyToolTip.SetToolTip(PenaltyValueLabel, penaltyPolicy.Description);
        }

        /// <summary>Compares the chosen condition with the condition at checkout.</summary>
        private void UpdateComparison()
        {
            Checkout checkout = SelectedCheckout;
            AtReturnCaptionLabel.Text = "AT RETURN" +
                (checkout == null ? string.Empty : "  |  " + ActualReturnDatePicker.Value.ToString(DateFormat));

            if (checkout == null || ReturnedConditionComboBox.SelectedIndex < 0)
            {
                AtReturnConditionLabel.Text = NoData;
                AtReturnConditionLabel.ForeColor = UiTheme.TextPrimary;
                AtReturnNotesLabel.Text = checkout == null ? string.Empty : "Choose the returned condition.";
                return;
            }

            ConditionReport report = new ConditionReport(checkout.Item,
                EnumText.Parse<EquipmentCondition>(ReturnedConditionComboBox.Text), GetMissingAccessories());
            AtReturnConditionLabel.Text = ReturnedConditionComboBox.Text;
            AtReturnConditionLabel.ForeColor = report.IsWorse ? UiTheme.Danger : UiTheme.Success;
            AtReturnNotesLabel.Text = Escape(report.Describe());
        }

        private void ActiveCheckoutComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                ShowCheckout();
            }
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                UpdatePenalty();
                UpdateComparison();
            }
        }

        private void IssueTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool hasIssue = IssueTypeComboBox.SelectedIndex > 0;
            IssueQuantityNumericUpDown.Enabled = hasIssue;
            IssueNotesTextBox.Enabled = hasIssue;
            AttachPhotoButton.Enabled = hasIssue;
        }

        private void AttachPhotoButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose a photo of the issue";
                dialog.Filter = "Pictures (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    SetPhoto(dialog.FileName, PhotoStore.LoadPicked(dialog.FileName));
                }
                catch (BusinessRuleException ex)
                {
                    ShowWarning(ex.Message);
                }
            }
        }

        private void SetPhoto(string path, System.Drawing.Image image)
        {
            if (IssuePhotoPictureBox.Image != null)
            {
                IssuePhotoPictureBox.Image.Dispose();
            }

            IssuePhotoPictureBox.Image = image;
            pickedPhotoPath = path;
        }

        private void ReminderButton_Click(object sender, EventArgs e)
        {
            Checkout checkout = SelectedCheckout;
            if (checkout == null) return;

            using (ReasonForm reasonForm = new ReasonForm("Record Reminder",
                "Write how you reminded " + checkout.BorrowerName + " about " + checkout.Item.AssetTag +
                ", for example \"Called by phone\". The app does not send a message.",
                "Save",
                note => returnManager.AddReminder(Session.CurrentUser, checkout.CheckoutId, note)))
            {
                if (reasonForm.ShowDialog(this) == DialogResult.OK)
                {
                    ShowHint();
                }
            }
        }

        private void DamageReportsButton_Click(object sender, EventArgs e)
        {
            using (DamageReportsForm reportsForm = new DamageReportsForm(returnManager))
            {
                reportsForm.ShowDialog(this);
            }
        }

        private void PenaltyRuleButton_Click(object sender, EventArgs e)
        {
            using (PenaltyRuleForm ruleForm = new PenaltyRuleForm(returnManager))
            {
                if (ruleForm.ShowDialog(this) == DialogResult.OK)
                {
                    penaltyPolicy = returnManager.GetPenaltyRule(Session.CurrentUser);
                    UpdatePenalty();
                }
            }
        }

        private void CompleteReturnButton_Click(object sender, EventArgs e)
        {
            Checkout checkout = SelectedCheckout;
            if (checkout == null) return;

            ReturnRecord record = Complete(ReadDetails(checkout));
            if (record == null) return;

            string message = checkout.Item.AssetTag + " was returned." +
                "\nLate days: " + record.OverdueDays + "\nPenalty: " + record.Penalty.ToString("N2");
            if (record.DamageReport != null)
            {
                message += record.DamageReport.IssueType == IssueType.Damaged
                    ? "\nA damage report and a work order were opened for the Admin."
                    : "\nA damage report was opened for the Admin to review.";
            }

            MessageBox.Show(message, MessageTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshData();
        }

        private ReturnDetails ReadDetails(Checkout checkout)
        {
            ReturnDetails details = new ReturnDetails
            {
                CheckoutId = checkout.CheckoutId,
                ReturnDate = ActualReturnDatePicker.Value,
                MissingAccessories = GetMissingAccessories()
            };

            if (ReturnedConditionComboBox.SelectedIndex >= 0)
            {
                details.Condition = EnumText.Parse<EquipmentCondition>(ReturnedConditionComboBox.Text);
            }

            if (IssueTypeComboBox.SelectedIndex > 0)
            {
                details.IssueType = EnumText.Parse<IssueType>(IssueTypeComboBox.Text);
                details.IssueQuantity = (int)IssueQuantityNumericUpDown.Value;
                details.IssueNotes = IssueNotesTextBox.Text;
            }

            return details;
        }

        /// <summary>Saves the photo and the return. Returns null when a rule was broken; the typed values stay.</summary>
        private ReturnRecord Complete(ReturnDetails details)
        {
            bool isSaved = false;
            try
            {
                if (details.IssueType.HasValue && pickedPhotoPath != null)
                {
                    details.PhotoPath = PhotoStore.Save(pickedPhotoPath);
                }

                ReturnRecord record = returnManager.Complete(Session.CurrentUser, details);
                isSaved = true;
                return record;
            }
            catch (BusinessRuleException ex)
            {
                ShowWarning(ex.Message);
                return null;
            }
            catch (System.IO.IOException)
            {
                ShowWarning("The photo could not be copied. Choose it again.");
                return null;
            }
            finally
            {
                // Do not leave an unused copy of the photo when saving failed.
                if (!isSaved && details.PhotoPath != null)
                {
                    PhotoStore.Discard(details.PhotoPath);
                }
            }
        }

        /// <summary>Labels treat "&amp;" as a mnemonic prefix, so escape it for display.</summary>
        private static string Escape(string text)
        {
            return text.Replace("&", "&&");
        }

        private static void ShowWarning(string message)
        {
            MessageBox.Show(message, MessageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
