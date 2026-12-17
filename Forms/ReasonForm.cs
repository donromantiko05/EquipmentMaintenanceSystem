using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Asks for a reason, then runs the action it was given (for example Retire).</summary>
    public partial class ReasonForm : Form
    {
        private readonly Action<string> action;

        /// <param name="action">Receives the typed reason. It may throw a BusinessRuleException.</param>
        public ReasonForm(string title, string message, string buttonText, Action<string> action)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.action = action;

            Text = title;
            ConfirmButton.Text = buttonText;

            // Labels treat "&" as a mnemonic prefix, so escape it for display.
            MessageLabel.Text = message.Replace("&", "&&");
        }

        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            FormValidator validator = new FormValidator(ReasonErrorProvider);
            validator.Require(ReasonTextBox, "Reason");
            if (!validator.ShowSummary(Text)) return;

            try
            {
                action(ReasonTextBox.Text);
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
