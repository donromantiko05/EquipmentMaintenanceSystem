using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System
{
    public partial class BorrowerManagementView : UserControl, IRoleAware
    {
        /// <summary>Admin and Staff may suspend or reinstate borrowers.</summary>
        void IRoleAware.ApplyAccess(User user)
        {
            SuspendButtonsFlowPanel.Visible = user.CanChangeBorrowerStanding;
        }

        public BorrowerManagementView()
        {
            InitializeComponent();
            UiTheme.StyleGrid(BorrowersGrid);
            UiTheme.StyleGrid(HistoryGrid);
            UiTheme.EnableStatusBadges(BorrowersGrid, "BorrowerStatusColumn");
            UiTheme.EnableStatusBadges(HistoryGrid, "HistoryStatusColumn");
            UiTheme.SelectFirstItem(StatusFilterComboBox);
            LoadSampleRows();
        }

        /// <summary>Placeholder rows so the layout can be previewed at runtime.</summary>
        private void LoadSampleRows()
        {
            BorrowersGrid.Rows.Add("STU-2024-1042", "Juan Dela Cruz", "BSIT 3-A", "0917 555 0142", "Active", "2", "1");
            BorrowersGrid.Rows.Add("STU-2024-1107", "Ana Reyes", "BSCS 2-B", "0918 555 0107", "Active", "1", "1");
            BorrowersGrid.Rows.Add("FAC-0021", "Mark Villanueva", "Engineering Dept.", "0920 555 0021", "Active", "0", "0");
            BorrowersGrid.Rows.Add("STU-2023-0988", "Liza Gomez", "BS MassComm 4-A", "0917 555 0988", "Active", "3", "0");
            BorrowersGrid.Rows.Add("STU-2025-0315", "Carlo Mendoza", "BSEE 1-C", "0919 555 0315", "Active", "1", "0");
            BorrowersGrid.Rows.Add("STU-2022-0740", "Paolo Ramos", "BSIT 4-B", "0915 555 0740", "Suspended", "0", "2");
            BorrowersGrid.Rows.Add("FAC-0034", "Grace Tan", "Science Dept.", "0921 555 0034", "Active", "1", "0");
            BorrowersGrid.Rows.Add("STU-2021-0412", "Miguel Torres", "BSCE 4-A", "0916 555 0412", "Inactive", "0", "0");

            HistoryGrid.Rows.Add("CO-2026-0158", "EQ-0007 Sony ZV-E10", "Dec 01, 2026", "Dec 05, 2026", "-", "Overdue");
            HistoryGrid.Rows.Add("CO-2026-0162", "EQ-0004 Shure SM58", "Dec 06, 2026", "Dec 10, 2026", "-", "Checked Out");
            HistoryGrid.Rows.Add("CO-2026-0121", "EQ-0001 Canon EOS 90D", "Nov 18, 2026", "Nov 21, 2026", "Nov 21, 2026", "Returned");
            HistoryGrid.Rows.Add("CO-2026-0097", "EQ-0003 Epson EB-X51", "Nov 03, 2026", "Nov 04, 2026", "Nov 04, 2026", "Returned");
            HistoryGrid.Rows.Add("CO-2026-0054", "EQ-0002 Dell Latitude 5440", "Oct 12, 2026", "Oct 19, 2026", "Oct 18, 2026", "Returned");
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            // UI stub: search to be connected to the backend later.
        }

        private void SuspendButton_Click(object sender, EventArgs e)
        {
            // UI stub: suspension to be connected to the backend later.
        }

        private void ReinstateButton_Click(object sender, EventArgs e)
        {
            // UI stub: reinstatement to be connected to the backend later.
        }
    }
}
