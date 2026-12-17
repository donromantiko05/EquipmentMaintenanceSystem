using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    // BISAYA: SOLID - I: IRefreshable ra ang gi-implement, kay walay button nga tagoon depende sa role.
    /// <summary>
    /// A borrower's own profile. They can change their contact number and email;
    /// the other details are changed by staff.
    /// </summary>
    public partial class MyProfileView : UserControl, IRefreshable
    {
        private const string MessageTitle = "My Profile";

        private readonly BorrowerManager borrowerManager;
        private Borrower shownProfile;

        public MyProfileView(BorrowerManager borrowerManager)
        {
            InitializeComponent();
            this.borrowerManager = borrowerManager;
        }

        public void RefreshData()
        {
            Borrower borrower = borrowerManager.GetOwnProfile(Session.CurrentUser);

            FullNameTextBox.Text = borrower.FullName;
            UsernameTextBox.Text = borrower.Username;
            BorrowerIdTextBox.Text = borrower.BorrowerCode;
            DepartmentTextBox.Text = borrower.Department;
            StatusTextBox.Text = borrower.Status.ToString();
            MaxItemsTextBox.Text = borrower.MaxItems + " items";
            ContactNumberTextBox.Text = borrower.ContactNo;
            EmailTextBox.Text = borrower.Email;
            shownProfile = borrower;
            ProfileErrorProvider.Clear();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            FormValidator validator = new FormValidator(ProfileErrorProvider);

            if (validator.Require(ContactNumberTextBox, "Contact number")
                && !UserManager.IsValidContactNo(ContactNumberTextBox.Text))
            {
                validator.AddError(ContactNumberTextBox, UserManager.InvalidContactMessage);
            }

            if (validator.Require(EmailTextBox, "Email") && !UserManager.IsValidEmail(EmailTextBox.Text))
            {
                validator.AddError(EmailTextBox, "Enter a valid email address.");
            }

            if (!validator.ShowSummary(MessageTitle)) return;

            string contactNo = ContactNumberTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            if (contactNo == shownProfile.ContactNo && email == shownProfile.Email)
            {
                MessageBox.Show("Nothing was changed.", MessageTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Ask first: show the new details and confirm with the current password.
            string message = "Save these changes to your profile?" + Environment.NewLine + Environment.NewLine +
                "Contact number: " + DescribeChange(shownProfile.ContactNo, contactNo) + Environment.NewLine +
                "Email: " + DescribeChange(shownProfile.Email, email);
            using (ConfirmPasswordForm confirmForm = new ConfirmPasswordForm(message,
                password => borrowerManager.UpdateOwnContact(Session.CurrentUser, contactNo, email, password)))
            {
                if (confirmForm.ShowDialog(this) != DialogResult.OK) return;
            }

            MessageBox.Show("Your profile was saved.", MessageTitle,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshData();
        }

        private static string DescribeChange(string oldValue, string newValue)
        {
            return oldValue == newValue ? "no change" : oldValue + " -> " + newValue;
        }
    }
}
