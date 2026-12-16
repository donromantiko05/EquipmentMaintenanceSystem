using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>
    /// Everyone can search the catalog and open an item's details. Only the Admin can change
    /// equipment. All rules are checked in EquipmentManager.
    /// </summary>
    public partial class EquipmentCatalogView : UserControl, IRoleAware, IRefreshable
    {
        private const string NoData = "-";

        private readonly EquipmentManager equipmentManager;
        private bool canManage;
        private bool isLoading;

        public EquipmentCatalogView(EquipmentManager equipmentManager)
        {
            InitializeComponent();
            this.equipmentManager = equipmentManager;

            UiTheme.StyleGrid(EquipmentGrid);
            UiTheme.EnableStatusBadges(EquipmentGrid, "ConditionColumn", "StatusColumn");
            UiTheme.GrayWhenDisabled(EditSelectedButton, StockAdjustmentButton, RetireButton, HistoryButton,
                AccessoriesButton);

            isLoading = true;
            UiTheme.SelectFirstItem(StatusComboBox);
            isLoading = false;
        }

        private Equipment SelectedEquipment
        {
            get
            {
                return EquipmentGrid.SelectedRows.Count == 0
                    ? null
                    : EquipmentGrid.SelectedRows[0].Tag as Equipment;
            }
        }

        /// <summary>Non-admins get a read-only catalog: search, filter and view details.</summary>
        void IRoleAware.ApplyAccess(User user)
        {
            canManage = user.CanManageEquipment;
            AddEquipmentButton.Visible = canManage;
            StockAdjustmentButton.Visible = canManage;
            RetireButton.Visible = canManage;
            ListsButton.Visible = canManage;
            AccessoriesButton.Visible = canManage;
            HistoryButton.Visible = user.CanViewEquipmentHistory;
            UpdateButtons();
        }

        /// <summary>Loads the filter lists and the equipment again, keeping the chosen filters.</summary>
        public void RefreshData()
        {
            List<EquipmentCategory> categories = equipmentManager.GetCategories(Session.CurrentUser);
            List<Location> locations = equipmentManager.GetLocations(Session.CurrentUser);

            isLoading = true;
            try
            {
                NamedItemComboBox.Fill(CategoryComboBox, "All Categories", categories,
                    NamedItemComboBox.GetSelectedId(CategoryComboBox));
                NamedItemComboBox.Fill(LocationComboBox, "All Locations", locations,
                    NamedItemComboBox.GetSelectedId(LocationComboBox));
            }
            finally
            {
                isLoading = false;
            }

            LoadEquipment();
        }

        /// <summary>Shows the items that match the filters and keeps the same item selected if still listed.</summary>
        private void LoadEquipment()
        {
            Equipment previous = SelectedEquipment;

            // The first item is "All"; the others are the EquipmentStatus names.
            EquipmentStatus? status = null;
            if (StatusComboBox.SelectedIndex > 0)
            {
                status = EnumText.Parse<EquipmentStatus>(StatusComboBox.Text);
            }

            List<Equipment> items = equipmentManager.Search(Session.CurrentUser, SearchTextBox.Text,
                NamedItemComboBox.GetSelectedId(CategoryComboBox),
                NamedItemComboBox.GetSelectedId(LocationComboBox), status);

            isLoading = true;
            try
            {
                EquipmentGrid.Rows.Clear();
                foreach (Equipment item in items)
                {
                    int index = EquipmentGrid.Rows.Add(item.AssetTag, item.Name, item.Category.Name,
                        FormatBrandModel(item), item.SerialNumber ?? NoData, item.Location.Name,
                        item.QuantityOnHand, item.Condition.ToString(), EnumText.ToDisplay(item.Status));
                    EquipmentGrid.Rows[index].Tag = item;

                    if (previous != null && item.EquipmentId == previous.EquipmentId)
                    {
                        EquipmentGrid.CurrentCell = EquipmentGrid.Rows[index].Cells[0];
                    }
                }
            }
            finally
            {
                isLoading = false;
            }

            UpdateButtons();
        }

        private static string FormatBrandModel(Equipment item)
        {
            if (item.Brand != null && item.Model != null)
            {
                return item.Brand + " / " + item.Model;
            }

            return item.Brand ?? item.Model ?? NoData;
        }

        private void UpdateButtons()
        {
            Equipment item = SelectedEquipment;
            bool canChange = item != null && item.Status != EquipmentStatus.Retired;

            // Retired items can only be viewed, like every item for non-admins.
            EditSelectedButton.Text = canManage && (item == null || canChange) ? "Edit Selected" : "View Details";
            EditSelectedButton.Enabled = item != null;
            HistoryButton.Enabled = item != null;
            StockAdjustmentButton.Enabled = canChange;
            RetireButton.Enabled = canChange;
            AccessoriesButton.Enabled = canChange;
        }

        private void EquipmentGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                UpdateButtons();
            }
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                LoadEquipment();
            }
        }

        private void ClearFiltersButton_Click(object sender, EventArgs e)
        {
            isLoading = true;
            SearchTextBox.Clear();
            UiTheme.SelectFirstItem(CategoryComboBox, LocationComboBox, StatusComboBox);
            isLoading = false;

            RefreshData();
        }

        private void AddEquipmentButton_Click(object sender, EventArgs e)
        {
            ShowDialogAndRefresh(new EquipmentEditorForm(equipmentManager));
        }

        private void EditSelectedButton_Click(object sender, EventArgs e)
        {
            Equipment item = SelectedEquipment;
            if (item == null) return;

            bool readOnly = !canManage || item.Status == EquipmentStatus.Retired;
            ShowDialogAndRefresh(new EquipmentEditorForm(equipmentManager, item, readOnly));
        }

        private void StockAdjustmentButton_Click(object sender, EventArgs e)
        {
            Equipment item = SelectedEquipment;
            if (item == null) return;

            ShowDialogAndRefresh(new StockAdjustmentForm(equipmentManager, item));
        }

        private void RetireButton_Click(object sender, EventArgs e)
        {
            Equipment item = SelectedEquipment;
            if (item == null) return;

            ShowDialogAndRefresh(new ReasonForm("Retire Equipment",
                "Retire " + item.AssetTag + " - " + item.Name + "? This cannot be undone. " +
                "The item stays in the list with its history.",
                "Retire",
                reason => equipmentManager.Retire(Session.CurrentUser, item.EquipmentId, reason)));
        }

        private void AccessoriesButton_Click(object sender, EventArgs e)
        {
            Equipment item = SelectedEquipment;
            if (item == null) return;

            ShowDialogAndRefresh(new AccessoriesForm(equipmentManager, item));
        }

        private void HistoryButton_Click(object sender, EventArgs e)
        {
            Equipment item = SelectedEquipment;
            if (item == null) return;

            List<EquipmentHistoryEntry> entries =
                equipmentManager.GetHistory(Session.CurrentUser, item.EquipmentId);
            using (EquipmentHistoryForm historyForm = new EquipmentHistoryForm(item, entries))
            {
                historyForm.ShowDialog(this);
            }
        }

        private void ListsButton_Click(object sender, EventArgs e)
        {
            using (CategoryLocationForm listsForm = new CategoryLocationForm(equipmentManager))
            {
                listsForm.ShowDialog(this);
            }

            RefreshData();
        }

        private void ShowDialogAndRefresh(Form dialog)
        {
            using (dialog)
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshData();
                }
            }
        }
    }
}
