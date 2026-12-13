using System;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System
{
    public partial class EquipmentEditorForm : Form
    {
        public EquipmentEditorForm()
            : this(false)
        {
        }

        public EquipmentEditorForm(bool isEditMode)
        {
            InitializeComponent();
            UiTheme.SelectFirstItem(CategoryComboBox, StorageLocationComboBox, ConditionComboBox, StatusComboBox);

            if (isEditMode)
            {
                Text = "Edit Equipment";
                HeaderTitleLabel.Text = "Edit Equipment";
                HeaderSubtitleLabel.Text = "Update the selected asset's details, specifications, and storage information.";
                SaveButton.Text = "Save Changes";
            }
        }

        private void BrowsePhotoButton_Click(object sender, EventArgs e)
        {
            // UI stub: photo selection to be connected later.
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // UI stub: no validation or saving. Simply closes the dialog.
            DialogResult = DialogResult.OK;
            Close();
        }

        private void HeaderTitleLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
