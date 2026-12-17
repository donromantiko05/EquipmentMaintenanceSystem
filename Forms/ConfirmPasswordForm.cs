using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Shows what will change and asks for the current password before saving it.</summary>
    public partial class ConfirmPasswordForm : Form
    {
        private readonly Action<string> action;

        /// <param name="action">Receives the typed password. It may throw a BusinessRuleException.</param>
        public ConfirmPasswordForm(string message, Action<string> action)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.action = action;

            // Labels treat "&" as a mnemonic prefix, so escape it for display.
            MessageLabel.Text = message.Replace("&", "&&");
        }

        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            FormValidator validator = new FormValidator(PasswordErrorProvider);
            validator.Require(PasswordTextBox, "Current password");
            if (!validator.ShowSummary(Text)) return;

            try
            {
                action(PasswordTextBox.Text);
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PasswordTextBox.Clear();
                PasswordTextBox.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
