using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Admin: changes the late penalty for returns from now on.</summary>
    public partial class PenaltyRuleForm : Form
    {
        private readonly ReturnManager returnManager;

        public PenaltyRuleForm(ReturnManager returnManager)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.returnManager = returnManager;

            DailyPenaltyPolicy rule = returnManager.GetPenaltyRule(Session.CurrentUser);
            RateNumericUpDown.Maximum = DailyPenaltyPolicy.MaxRate;
            GraceDaysNumericUpDown.Maximum = DailyPenaltyPolicy.MaxGraceDays;
            RateNumericUpDown.Value = rule.RatePerDay;
            GraceDaysNumericUpDown.Value = rule.GraceDays;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                returnManager.SetPenaltyRule(Session.CurrentUser, RateNumericUpDown.Value,
                    (int)GraceDaysNumericUpDown.Value);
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
