using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System
{
    public partial class ReservationCheckoutView : UserControl, IRoleAware
    {
        /// <summary>Borrowers may only request reservations for themselves.</summary>
        void IRoleAware.ApplyAccess(User user)
        {
            bool canProcess = user.CanProcessCheckouts;

            ApproveButton.Visible = canProcess;
            DeclineButton.Visible = canProcess;
            ProcessCheckoutButton.Visible = canProcess;

            // Staff-only fields: who is borrowing, who issued it, condition at handover.
            BorrowerComboBox.Enabled = canProcess;
            IssuingStaffLabel.Visible = canProcess;
            IssuingStaffTextBox.Visible = canProcess;
            CheckoutConditionLabel.Visible = canProcess;
            CheckoutConditionComboBox.Visible = canProcess;

            if (!canProcess)
            {
                CreateReservationButton.Text = "Request Reservation";
            }
        }

        public ReservationCheckoutView()
        {
            InitializeComponent();
            UiTheme.StyleGrid(AvailableGrid);
            UiTheme.EnableStatusBadges(AvailableGrid, "AvailConditionColumn");
            UiTheme.SelectFirstItem(CategoryComboBox, LocationComboBox, BorrowerComboBox, CheckoutConditionComboBox);
            LoadSampleRows();
        }

        /// <summary>Placeholder rows so the layout can be previewed at runtime.</summary>
        private void LoadSampleRows()
        {
            AvailableGrid.Rows.Add("EQ-0001", "Canon EOS 90D DSLR Camera", "Cameras & Photography", "Main Storage Room", "Excellent", "2");
            AvailableGrid.Rows.Add("EQ-0004", "Shure SM58 Microphone", "Audio Equipment", "AV Room 101", "Fair", "9");
            AvailableGrid.Rows.Add("EQ-0008", "Cisco Catalyst 2960 Switch", "Networking", "IT Office", "Good", "3");
            AvailableGrid.Rows.Add("EQ-0011", "Epson EB-W52 Projector", "Projectors & Displays", "AV Room 101", "Good", "4");
            AvailableGrid.Rows.Add("EQ-0012", "Arduino Uno Starter Kit", "Lab Instruments", "Science Lab B", "Excellent", "15");
            AvailableGrid.Rows.Add("EQ-0013", "HP ProBook 450 G9 Laptop", "Laptops & Computers", "IT Office", "Good", "6");
            AvailableGrid.Rows.Add("EQ-0014", "Makita Angle Grinder", "Power Tools", "Engineering Workshop", "Good", "2");
        }

        private void SearchAvailabilityButton_Click(object sender, EventArgs e)
        {
            // UI stub: availability search to be connected to the backend later.
        }

        private void CreateReservationButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }

        private void ApproveButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }

        private void DeclineButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }

        private void ProcessCheckoutButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }
    }
}
