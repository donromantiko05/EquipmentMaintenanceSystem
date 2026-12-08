using System;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System
{
    public partial class MaintenanceView : UserControl
    {
        public MaintenanceView()
        {
            InitializeComponent();
            UiTheme.StyleGrid(WorkOrdersGrid);
            UiTheme.StyleGrid(ServiceHistoryGrid);
            UiTheme.EnableStatusBadges(WorkOrdersGrid, "WoStatusColumn");
            UiTheme.SelectFirstItem(StatusFilterComboBox, AssetComboBox, TechnicianComboBox);
            WorkOrderStatusComboBox.SelectedIndex = 2; // Sample state: "In Progress"
            LoadSampleRows();
        }

        /// <summary>Placeholder rows so the layout can be previewed at runtime.</summary>
        private void LoadSampleRows()
        {
            WorkOrdersGrid.Rows.Add("WO-2026-0042", "EQ-0005", "Fluke 117 Digital Multimeter", "Calibration drift on voltage reading", "MetroCal Services", "Dec 09, 2026", "In Progress");
            WorkOrdersGrid.Rows.Add("WO-2026-0043", "EQ-0006", "Bosch GSB 18V Cordless Drill", "Motor overheating under load", "R. Aquino (In-house)", "Dec 10, 2026", "Scheduled");
            WorkOrdersGrid.Rows.Add("WO-2026-0044", "EQ-0007", "Sony ZV-E10 Mirrorless Camera", "Scratch on LCD screen after return", "-", "-", "Reported");
            WorkOrdersGrid.Rows.Add("WO-2026-0039", "EQ-0003", "Epson EB-X51 Projector", "Lamp replacement", "R. Aquino (In-house)", "Nov 28, 2026", "Completed");
            WorkOrdersGrid.Rows.Add("WO-2026-0037", "EQ-0002", "Dell Latitude 5440 Laptop", "Keyboard keys unresponsive", "Dell Service Center", "Nov 20, 2026", "Completed");
            WorkOrdersGrid.Rows.Add("WO-2026-0035", "EQ-0009", "Rode NTG-2 Shotgun Microphone", "Cable connector loose", "-", "Nov 15, 2026", "Cancelled");

            ServiceHistoryGrid.Rows.Add("Dec 09, 2026", "WO-2026-0042", "Calibration in progress", "MetroCal Services", "1,800.00");
            ServiceHistoryGrid.Rows.Add("Jun 14, 2026", "WO-2026-0018", "Annual calibration and certificate renewal", "MetroCal Services", "1,650.00");
            ServiceHistoryGrid.Rows.Add("Feb 02, 2026", "WO-2026-0004", "Replaced test leads and fuse", "R. Aquino (In-house)", "420.00");
            ServiceHistoryGrid.Rows.Add("Jun 10, 2025", "WO-2025-0051", "Annual calibration", "MetroCal Services", "1,600.00");
        }

        private void NewWorkOrderButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }

        private void ClearFormButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }

        private void SaveWorkOrderButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }
    }
}
