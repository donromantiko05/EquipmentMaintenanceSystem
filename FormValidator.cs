using System.Collections.Generic;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>
    /// Collects the mistakes on a form: puts an error icon next to each wrong field
    /// and shows one summary message. Used by the borrower and request screens.
    /// </summary>
    internal sealed class FormValidator
    {
        private readonly ErrorProvider errorProvider;
        private readonly List<string> errors = new List<string>();

        public FormValidator(ErrorProvider errorProvider)
        {
            this.errorProvider = errorProvider;
            errorProvider.Clear();
        }

        /// <summary>Adds an error if the text box is empty. Returns true when it has a value.</summary>
        public bool Require(TextBox textBox, string fieldName)
        {
            if (textBox.Text.Trim().Length > 0)
            {
                return true;
            }

            AddError(textBox, fieldName + " is required.");
            return false;
        }

        public void AddError(Control control, string message)
        {
            errorProvider.SetError(control, message);
            errors.Add(message);
        }

        /// <summary>Shows the summary if there are errors. Returns true when everything is fine.</summary>
        public bool ShowSummary(string title)
        {
            if (errors.Count == 0)
            {
                return true;
            }

            MessageBox.Show("Please fix the following:\n\n- " + string.Join("\n- ", errors),
                title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
}
