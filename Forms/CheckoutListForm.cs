using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Lists current and past checkouts. Pick one to show its slip again.</summary>
    public partial class CheckoutListForm : Form
    {
        public CheckoutListForm(List<Checkout> checkouts)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            UiTheme.StyleGrid(CheckoutsGrid);
            UiTheme.EnableStatusBadges(CheckoutsGrid, "StatusColumn");

            foreach (Checkout checkout in checkouts)
            {
                int index = CheckoutsGrid.Rows.Add(checkout.SlipNumber, checkout.BorrowerName,
                    checkout.Item.AssetTag + " - " + checkout.Item.EquipmentName, checkout.Item.Quantity,
                    checkout.CheckoutDate.ToString("MMM dd, yyyy"), checkout.DueDate.ToString("MMM dd, yyyy"),
                    checkout.DisplayStatus, checkout.IsOverdue ? checkout.OverdueDays.ToString() : "-");
                CheckoutsGrid.Rows[index].Tag = checkout;
            }

            ShowSlipButton.Enabled = checkouts.Count > 0;
        }

        /// <summary>The checkout the user picked, or null when the window was just closed.</summary>
        public Checkout SelectedCheckout { get; private set; }

        private void ShowSlipButton_Click(object sender, EventArgs e)
        {
            if (CheckoutsGrid.SelectedRows.Count == 0) return;

            SelectedCheckout = (Checkout)CheckoutsGrid.SelectedRows[0].Tag;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
