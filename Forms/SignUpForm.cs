using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>
    /// Lets a borrower create their own account. There is no role choice:
    /// sign-up always makes a Borrower with status Pending.
    /// Admin and Staff accounts are created by an Admin, not here.
    /// Staff also use this form to register a borrower (openedByStaff).
    /// </summary>
    public partial class SignUpForm : Form
    {
        private readonly UserManager userManager;

        public SignUpForm(UserManager userManager, bool openedByStaff = false)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.userManager = userManager;

            HeaderPanel.BackColor = UiTheme.Primary;
            CreateAccountButton.BackColor = UiTheme.Primary;

            if (openedByStaff)
            {
                Text = "Add Borrower";
                TitleLabel.Text = "Add a Borrower";
                SubtitleLabel.Text = "An admin must approve the account before the borrower can log in.";
                BackToLoginButton.Text = "Cancel";
            }
        }

        /// <summary>The username of the new account, so the login screen can fill it in.</summary>
        public string CreatedUsername { get; private set; }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            PasswordTextBox.UseSystemPasswordChar = !ShowPasswordCheckBox.Checked;
            ConfirmPasswordTextBox.UseSystemPasswordChar = !ShowPasswordCheckBox.Checked;
        }

        private void CreateAccountButton_Click(object sender, EventArgs e)
        {
            List<string> errors = ValidateFields();
            if (errors.Count > 0)
            {
                MessageBox.Show("Please fix the following:\n\n- " + string.Join("\n- ", errors),
                    "Create an account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Borrower borrower = Borrower.CreateSignUp(
                UsernameTextBox.Text.Trim(),
                FullNameTextBox.Text.Trim(),
                BorrowerIdTextBox.Text.Trim(),
                DepartmentTextBox.Text.Trim(),
                ContactNumberTextBox.Text.Trim(),
                EmailTextBox.Text.Trim());

            try
            {
                // The manager checks the rules again and saves Users + Borrowers in one transaction.
                userManager.RegisterBorrower(borrower, PasswordTextBox.Text, ConfirmPasswordTextBox.Text);
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, "Create an account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Account created. An admin must approve it before it can be used to log in.",
                "Create an account", MessageBoxButtons.OK, MessageBoxIcon.Information);

            CreatedUsername = borrower.Username;
            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Checks every field, puts an error icon next to each wrong one,
        /// and returns the list of problems (empty when everything is fine).
        /// </summary>
        private List<string> ValidateFields()
        {
            SignUpErrorProvider.Clear();
            List<string> errors = new List<string>();

            RequireField(FullNameTextBox, "Full name", errors);
            bool hasBorrowerId = RequireField(BorrowerIdTextBox, "Borrower ID", errors);
            RequireField(DepartmentTextBox, "Department/Class", errors);
            if (RequireField(ContactNumberTextBox, "Contact number", errors)
                && !UserManager.IsValidContactNo(ContactNumberTextBox.Text))
            {
                AddError(ContactNumberTextBox, UserManager.InvalidContactMessage, errors);
            }

            bool hasEmail = RequireField(EmailTextBox, "Email", errors);
            bool hasUsername = RequireField(UsernameTextBox, "Username", errors);
            bool hasPassword = RequireField(PasswordTextBox, "Password", errors);
            bool hasConfirm = RequireField(ConfirmPasswordTextBox, "Confirm password", errors);

            if (hasEmail && !UserManager.IsValidEmail(EmailTextBox.Text))
            {
                AddError(EmailTextBox, "Enter a valid email address, for example juan@school.edu.", errors);
            }

            string passwordProblem = UserManager.GetPasswordProblem(PasswordTextBox.Text);
            if (hasPassword && passwordProblem != null)
            {
                AddError(PasswordTextBox, passwordProblem, errors);
            }

            if (hasPassword && hasConfirm && PasswordTextBox.Text != ConfirmPasswordTextBox.Text)
            {
                AddError(ConfirmPasswordTextBox, "The passwords do not match.", errors);
            }

            // These two ask the database, so only run them when the field is filled in.
            if (hasUsername && userManager.IsUsernameTaken(UsernameTextBox.Text))
            {
                AddError(UsernameTextBox, "That username is already taken.", errors);
            }

            if (hasBorrowerId && userManager.IsBorrowerCodeTaken(BorrowerIdTextBox.Text))
            {
                AddError(BorrowerIdTextBox, "That Borrower ID is already registered.", errors);
            }

            return errors;
        }

        /// <summary>Marks the field if it is empty. Returns true when it has a value.</summary>
        private bool RequireField(TextBox textBox, string fieldName, List<string> errors)
        {
            if (textBox.Text.Trim().Length > 0)
            {
                return true;
            }

            AddError(textBox, fieldName + " is required.", errors);
            return false;
        }

        private void AddError(Control control, string message, List<string> errors)
        {
            SignUpErrorProvider.SetError(control, message);
            errors.Add(message);
        }
    }
}
