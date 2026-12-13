using System;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System
{
    public partial class DashboardView : UserControl, IRoleAware
    {
        /// <summary>Hides quick actions that lead to screens or actions the user may not use.</summary>
        void IRoleAware.ApplyAccess(User user)
        {
            foreach (Control control in QuickActionsLayout.Controls)
            {
                Button button = control as Button;
                if (button == null) continue;

                button.Visible = user.CanAccess(Convert.ToString(button.Tag));
            }

            // "Add Equipment" opens the catalog, but only admins may add items.
            AddEquipmentButton.Visible = user.CanManageEquipment;

            if (!user.CanProcessCheckouts)
            {
                NewCheckoutButton.Text = "Request Reservation";
            }
        }

        /// <summary>
        /// Raised when a Quick Action button is clicked. The argument is the
        /// navigation key stored in the button's Tag (e.g. "Checkout").
        /// The main shell uses it to switch screens (UI navigation only).
        /// </summary>
        public event Action<string> QuickActionClicked;

        public DashboardView()
        {
            InitializeComponent();
            AlertsListView.Resize += AlertsListView_Resize;
        }

        /// <summary>Stretches the Details column so the list never scrolls sideways.</summary>
        private void AlertsListView_Resize(object sender, EventArgs e)
        {
            int remainingWidth = AlertsListView.ClientSize.Width
                - AlertTypeColumnHeader.Width
                - AlertDateColumnHeader.Width;
            AlertDetailsColumnHeader.Width = Math.Max(200, remainingWidth);
        }

        private void QuickActionButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            Action<string> handler = QuickActionClicked;
            if (button != null && handler != null)
            {
                handler(Convert.ToString(button.Tag));
            }
        }
    }
}
