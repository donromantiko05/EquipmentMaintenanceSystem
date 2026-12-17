using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>
    /// Admin and Staff edit a borrower's details here. The status is not on this form:
    /// it only changes through Approve, Suspend and Reinstate, which need a reason.
    /// </summary>
    public partial class BorrowerEditorForm : Form
    {
        private readonly BorrowerManager borrowerManager;
        private readonly int borrowerId;

        public BorrowerEditorForm(BorrowerManager borrowerManager, Borrower borrower)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.borrowerManager = borrowerManager;
            borrowerId = borrower.BorrowerId;

            MaxItemsNumericUpDown.Maximum = Math.Max(BorrowerManager.MaxBorrowingLimit, borrower.MaxItems);
            FullNameTextBox.Text = borrower.FullName;
            BorrowerIdTextBox.Text = borrower.BorrowerCode;
            DepartmentTextBox.Text = borrower.Department;
            ContactNumberTextBox.Text = borrower.ContactNo;
            EmailTextBox.Text = borrower.Email;
            MaxItemsNumericUpDown.Value = borrower.MaxItems;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                borrowerManager.UpdateDetails(Session.CurrentUser, borrowerId,
                    FullNameTextBox.Text.Trim(),
                    BorrowerIdTextBox.Text.Trim(),
                    DepartmentTextBox.Text.Trim(),
                    ContactNumberTextBox.Text.Trim(),
                    EmailTextBox.Text.Trim(),
                    (int)MaxItemsNumericUpDown.Value);
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool ValidateFields()
        {
            FormValidator validator = new FormValidator(EditorErrorProvider);
            validator.Require(FullNameTextBox, "Full name");
            validator.Require(BorrowerIdTextBox, "Borrower ID");
            validator.Require(DepartmentTextBox, "Department/Class");

            if (validator.Require(ContactNumberTextBox, "Contact number")
                && !UserManager.IsValidContactNo(ContactNumberTextBox.Text))
            {
                validator.AddError(ContactNumberTextBox, UserManager.InvalidContactMessage);
            }

            if (validator.Require(EmailTextBox, "Email") && !UserManager.IsValidEmail(EmailTextBox.Text))
            {
                validator.AddError(EmailTextBox, "Enter a valid email address.");
            }

            return validator.ShowSummary(Text);
        }
    }
}
