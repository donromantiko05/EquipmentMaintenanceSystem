using System;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            UiTheme.SelectFirstItem(RoleComboBox);
        }

        /// <summary>Display-only name passed to the main shell header.</summary>
        public string DisplayUserName
        {
            get
            {
                string userName = UsernameTextBox.Text.Trim();
                return userName.Length > 0 ? userName : "Guest User";
            }
        }

        /// <summary>Display-only role passed to the main shell header badge.</summary>
        public string SelectedRole
        {
            get { return RoleComboBox.Text; }
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            PasswordTextBox.UseSystemPasswordChar = !ShowPasswordCheckBox.Checked;
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            // UI stub: no authentication. Simply proceeds to the main shell.
            DialogResult = DialogResult.OK;
            Close();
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
