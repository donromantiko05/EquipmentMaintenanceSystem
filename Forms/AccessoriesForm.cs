using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Admin: edits what belongs with an item. Staff check this list when it is returned.</summary>
    public partial class AccessoriesForm : Form
    {
        private readonly EquipmentManager equipmentManager;
        private readonly Equipment equipment;

        public AccessoriesForm(EquipmentManager equipmentManager, Equipment equipment)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.equipmentManager = equipmentManager;
            this.equipment = equipment;

            // Labels treat "&" as a mnemonic prefix, so escape it for display.
            TitleLabel.Text = (equipment.AssetTag + " - " + equipment.Name).Replace("&", "&&");
            AccessoriesTextBox.Lines =
                equipmentManager.GetAccessories(Session.CurrentUser, equipment.EquipmentId).ToArray();

            // Put the cursor at the end, so typing does not replace the whole list.
            AccessoriesTextBox.SelectionStart = AccessoriesTextBox.TextLength;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                equipmentManager.SetAccessories(Session.CurrentUser, equipment.EquipmentId, AccessoriesTextBox.Lines);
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
