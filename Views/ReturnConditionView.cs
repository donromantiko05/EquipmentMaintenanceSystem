using System;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System
{
    public partial class ReturnConditionView : UserControl
    {
        public ReturnConditionView()
        {
            InitializeComponent();
            UiTheme.SelectFirstItem(ActiveCheckoutComboBox, IssueTypeComboBox);
            ReturnedConditionComboBox.SelectedIndex = 2; // Sample state: "Fair"
        }

        private void LoadCheckoutButton_Click(object sender, EventArgs e)
        {
            // UI stub: checkout lookup to be connected to the backend later.
        }

        private void AttachPhotoButton_Click(object sender, EventArgs e)
        {
            // UI stub: photo attachment to be connected later.
        }

        private void LogIssueButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }

        private void CompleteReturnButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }
    }
}
