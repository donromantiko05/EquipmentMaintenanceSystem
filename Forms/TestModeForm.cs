using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Admin: turns test mode on or off and picks the date to pretend it is.</summary>
    public partial class TestModeForm : Form
    {
        public TestModeForm()
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            PretendDatePicker.Value = AppClock.Now;
            EnableCheckBox.Checked = AppClock.IsTestMode;
        }

        private void EnableCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            PretendDatePicker.Enabled = EnableCheckBox.Checked;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (EnableCheckBox.Checked)
                {
                    AppClock.TurnOn(Session.CurrentUser, PretendDatePicker.Value);
                }
                else
                {
                    AppClock.TurnOff();
                }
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
