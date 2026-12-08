using System;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System
{
    public partial class StockAdjustmentForm : Form
    {
        public StockAdjustmentForm()
        {
            InitializeComponent();
            UiTheme.SelectFirstItem(AdjustmentTypeComboBox);
        }

        private void SaveAdjustmentButton_Click(object sender, EventArgs e)
        {
            // UI stub: no stock calculation or saving. Simply closes the dialog.
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
