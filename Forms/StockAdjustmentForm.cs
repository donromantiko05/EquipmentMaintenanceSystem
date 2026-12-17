using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>The Admin adds, removes, corrects or writes off units of one item, with a reason.</summary>
    public partial class StockAdjustmentForm : Form
    {
        private readonly EquipmentManager equipmentManager;
        private readonly int equipmentId;

        public StockAdjustmentForm(EquipmentManager equipmentManager, Equipment equipment)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.equipmentManager = equipmentManager;
            equipmentId = equipment.EquipmentId;

            AssetTagTextBox.Text = equipment.AssetTag;
            EquipmentNameTextBox.Text = equipment.Name;
            CurrentQuantityValueLabel.Text = equipment.QuantityOnHand +
                (equipment.QuantityOnHand == 1 ? " unit" : " units");
            AdjustmentDatePicker.Value = AppClock.Today;
            if (!AppClock.IsTestMode)
            {
                AdjustmentDatePicker.MaxDate = AppClock.Today;
            }

            UiTheme.SelectFirstItem(AdjustmentTypeComboBox);
        }

        /// <summary>The list has the same order as the StockAdjustmentType enum.</summary>
        private StockAdjustmentType SelectedType
        {
            get { return (StockAdjustmentType)AdjustmentTypeComboBox.SelectedIndex; }
        }

        private void AdjustmentTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // A correction asks for the real count; the others ask how many to add or take away.
            AdjustmentQuantityLabel.Text = SelectedType == StockAdjustmentType.InventoryCorrection
                ? "Counted Quantity"
                : "Quantity";
        }

        private void SaveAdjustmentButton_Click(object sender, EventArgs e)
        {
            FormValidator validator = new FormValidator(AdjustmentErrorProvider);
            validator.Require(AdjustmentReasonTextBox, "Reason");
            if (!validator.ShowSummary(Text)) return;

            try
            {
                equipmentManager.AdjustStock(Session.CurrentUser, equipmentId, SelectedType,
                    (int)AdjustmentQuantityNumericUpDown.Value, AdjustmentDatePicker.Value,
                    AdjustmentReasonTextBox.Text);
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
