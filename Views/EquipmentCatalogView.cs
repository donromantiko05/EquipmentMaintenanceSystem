using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System
{
    public partial class EquipmentCatalogView : UserControl, IRoleAware
    {
        /// <summary>Non-admins get a read-only catalog (search and filter only).</summary>
        void IRoleAware.ApplyAccess(User user)
        {
            bool canManage = user.CanManageEquipment;
            AddEquipmentButton.Visible = canManage;
            EditSelectedButton.Visible = canManage;
            StockAdjustmentButton.Visible = canManage;
            RetireButton.Visible = canManage;
        }

        public EquipmentCatalogView()
        {
            InitializeComponent();
            UiTheme.StyleGrid(EquipmentGrid);
            UiTheme.EnableStatusBadges(EquipmentGrid, "ConditionColumn", "StatusColumn");
            UiTheme.SelectFirstItem(CategoryComboBox, LocationComboBox, StatusComboBox);
            LoadSampleRows();
        }

        /// <summary>Placeholder rows so the layout can be previewed at runtime.</summary>
        private void LoadSampleRows()
        {
            EquipmentGrid.Rows.Add("EQ-0001", "Canon EOS 90D DSLR Camera", "Cameras & Photography", "Canon / EOS 90D", "CN90D-48213", "Main Storage Room", "Excellent", "Available");
            EquipmentGrid.Rows.Add("EQ-0002", "Dell Latitude 5440 Laptop", "Laptops & Computers", "Dell / Latitude 5440", "DL5440-77120", "IT Office", "Good", "Checked Out");
            EquipmentGrid.Rows.Add("EQ-0003", "Epson EB-X51 Projector", "Projectors & Displays", "Epson / EB-X51", "EPX51-30981", "AV Room 101", "Good", "Reserved");
            EquipmentGrid.Rows.Add("EQ-0004", "Shure SM58 Microphone", "Audio Equipment", "Shure / SM58", "SH58-11873", "AV Room 101", "Fair", "Available");
            EquipmentGrid.Rows.Add("EQ-0005", "Fluke 117 Digital Multimeter", "Lab Instruments", "Fluke / 117", "FL117-55620", "Science Lab B", "Good", "Under Maintenance");
            EquipmentGrid.Rows.Add("EQ-0006", "Bosch GSB 18V Cordless Drill", "Power Tools", "Bosch / GSB 18V-55", "BS18-90234", "Engineering Workshop", "Poor", "Under Maintenance");
            EquipmentGrid.Rows.Add("EQ-0007", "Sony ZV-E10 Mirrorless Camera", "Cameras & Photography", "Sony / ZV-E10", "SNZV-66012", "Main Storage Room", "Good", "Checked Out");
            EquipmentGrid.Rows.Add("EQ-0008", "Cisco Catalyst 2960 Switch", "Networking", "Cisco / WS-C2960", "CS2960-21477", "IT Office", "Good", "Available");
            EquipmentGrid.Rows.Add("EQ-0009", "Rode NTG-2 Shotgun Microphone", "Audio Equipment", "Rode / NTG-2", "RDNTG-40933", "AV Room 101", "Poor", "Lost");
            EquipmentGrid.Rows.Add("EQ-0010", "Lenovo ThinkPad T14 Gen 1", "Laptops & Computers", "Lenovo / T14", "LNT14-12077", "IT Office", "Fair", "Retired");
        }

        private void ClearFiltersButton_Click(object sender, EventArgs e)
        {
            SearchTextBox.Clear();
            UiTheme.SelectFirstItem(CategoryComboBox, LocationComboBox, StatusComboBox);
        }

        private void AddEquipmentButton_Click(object sender, EventArgs e)
        {
            using (EquipmentEditorForm editorForm = new EquipmentEditorForm(false))
            {
                editorForm.ShowDialog(this);
            }
        }

        private void EditSelectedButton_Click(object sender, EventArgs e)
        {
            using (EquipmentEditorForm editorForm = new EquipmentEditorForm(true))
            {
                editorForm.ShowDialog(this);
            }
        }

        private void StockAdjustmentButton_Click(object sender, EventArgs e)
        {
            using (StockAdjustmentForm adjustmentForm = new StockAdjustmentForm())
            {
                adjustmentForm.ShowDialog(this);
            }
        }

        private void RetireButton_Click(object sender, EventArgs e)
        {
            // UI stub: retire action to be connected to the backend later.
        }
    }
}
