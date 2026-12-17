using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    public partial class LoginForm : Form
    {
        private readonly UserManager userManager;

        public LoginForm(UserManager userManager)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.userManager = userManager;
        }

        /// <summary>The account that logged in. Set only when the dialog returns OK.</summary>
        public User AuthenticatedUser { get; private set; }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            PasswordTextBox.UseSystemPasswordChar = !ShowPasswordCheckBox.Checked;
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (UsernameTextBox.Text.Trim().Length == 0 || PasswordTextBox.Text.Length == 0)
            {
                MessageBox.Show("Enter your username and password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // BISAYA: Ang form kay mokuha ra sa gi-type. Ang manager ang mosusi kung sakto ba.
                //   Ang role (Admin, Staff, Borrower) gikan sa database, dili pilion sa login.
                // The manager checks the password and reads the role from the database.
                User user = userManager.Authenticate(UsernameTextBox.Text, PasswordTextBox.Text);

                Session.Start(user);
                AuthenticatedUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PasswordTextBox.Clear();
                PasswordTextBox.Focus();
            }
        }

        private void CreateAccountLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (SignUpForm signUpForm = new SignUpForm(userManager))
            {
                if (signUpForm.ShowDialog(this) == DialogResult.OK)
                {
                    // Back on the login screen with the new username ready.
                    UsernameTextBox.Text = signUpForm.CreatedUsername;
                    PasswordTextBox.Clear();
                    PasswordTextBox.Focus();
                }
            }
        }

        private void UsernameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void FooterLabel_Click(object sender, EventArgs e)
        {

        }

        private void FormLayout_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
