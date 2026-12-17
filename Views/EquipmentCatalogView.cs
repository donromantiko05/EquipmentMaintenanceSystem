using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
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

        private const string CategoryFilter = "Category";
        private const string LocationFilter = "Location";
        private const string StatusFilter = "Status";
        private const string ConditionFilter = "Condition";

        private readonly EquipmentManager equipmentManager;

        /// <summary>
        /// The active filters and their values, for example Status -> Available. A dictionary can
        /// hold each name only once, so the same filter can never be added twice.
        /// </summary>
        private readonly Dictionary<string, object> filters = new Dictionary<string, object>();

        /// <summary>The "Status: Available x" buttons on the filter bar.</summary>
        private readonly List<Button> filterChips = new List<Button>();

        private List<EquipmentCategory> categories = new List<EquipmentCategory>();
        private List<Location> locations = new List<Location>();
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
            categories = equipmentManager.GetCategories(Session.CurrentUser);
            locations = equipmentManager.GetLocations(Session.CurrentUser);

            // A category or location may have been renamed, so show its new name.
            UseNewName(CategoryFilter, categories);
            UseNewName(LocationFilter, locations);
            ApplyFilters();
        }

        private void UseNewName(string filterName, IEnumerable<NamedItem> items)
        {
            int? id = GetFilterId(filterName);
            foreach (NamedItem item in items)
            {
                if (item.Id == id)
                {
                    filters[filterName] = item;
                }
            }
        }

        /// <summary>The value of a filter, or null when that filter was not added.</summary>
        private object GetFilter(string filterName)
        {
            object value;
            return filters.TryGetValue(filterName, out value) ? value : null;
        }

        private int? GetFilterId(string filterName)
        {
            NamedItem item = GetFilter(filterName) as NamedItem;
            return item == null ? (int?)null : item.Id;
        }

        /// <summary>Shows one chip for each active filter and loads the items that match.</summary>
        private void ApplyFilters()
        {
            FilterFlowPanel.SuspendLayout();
            foreach (Button chip in filterChips)
            {
                chip.Dispose();
            }

            filterChips.Clear();
            foreach (KeyValuePair<string, object> filter in filters)
            {
                Button chip = CreateFilterChip(filter.Key, GetText(filter.Value));
                filterChips.Add(chip);
                FilterFlowPanel.Controls.Add(chip);
            }

            // Clear Filters stays last, after the chips.
            FilterFlowPanel.Controls.SetChildIndex(ClearFiltersButton, FilterFlowPanel.Controls.Count - 1);
            FilterFlowPanel.ResumeLayout(true);
            LoadEquipment();
        }

        /// <summary>A small button such as "Status: Available x". Clicking it removes the filter.</summary>
        private Button CreateFilterChip(string filterName, string valueText)
        {
            Button chip = new Button
            {
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = UiTheme.Background,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                ForeColor = UiTheme.TextPrimary,
                MinimumSize = new Size(0, ClearFiltersButton.Height),
                Text = filterName + ": " + valueText + "  \u00D7",
                UseMnemonic = false
            };
            chip.FlatAppearance.BorderColor = UiTheme.Border;
            chip.Click += delegate
            {
                filters.Remove(filterName);
                ApplyFilters();
            };
            return chip;
        }

        /// <summary>The screen text of a filter value, which is an enum or a category or location.</summary>
        private static string GetText(object value)
        {
            Enum enumValue = value as Enum;
            return enumValue == null ? value.ToString() : EnumText.ToDisplay(enumValue);
        }

        /// <summary>Opens a menu with the four filters. Each one opens a list of its values.</summary>
        private void AddFilterButton_Click(object sender, EventArgs e)
        {
            while (AddFilterMenuStrip.Items.Count > 0)
            {
                AddFilterMenuStrip.Items[0].Dispose();
            }

            AddFilterMenu(CategoryFilter, categories);
            AddFilterMenu(LocationFilter, locations);
            AddFilterMenu(StatusFilter, Enum.GetValues(typeof(EquipmentStatus)));
            AddFilterMenu(ConditionFilter, Enum.GetValues(typeof(EquipmentCondition)));
            AddFilterMenuStrip.Show(AddFilterButton, new Point(0, AddFilterButton.Height));
        }

        /// <summary>Adds one filter to the menu. It is gray when that filter is already active.</summary>
        private void AddFilterMenu(string filterName, IEnumerable values)
        {
            ToolStripMenuItem menuItem = new ToolStripMenuItem(filterName);
            foreach (object value in values)
            {
                // Menus treat "&" as a mnemonic prefix, so escape it for display.
                menuItem.DropDownItems.Add(GetText(value).Replace("&", "&&"), null, delegate
                {
                    filters[filterName] = value;
                    ApplyFilters();
                });
            }

            menuItem.Enabled = !filters.ContainsKey(filterName) && menuItem.DropDownItems.Count > 0;
            AddFilterMenuStrip.Items.Add(menuItem);
        }

        /// <summary>Shows the items that match the filters and keeps the same item selected if still listed.</summary>
        private void LoadEquipment()
        {
            Equipment previous = SelectedEquipment;

            List<Equipment> items = equipmentManager.Search(Session.CurrentUser, SearchTextBox.Text,
                GetFilterId(CategoryFilter), GetFilterId(LocationFilter),
                GetFilter(StatusFilter) as EquipmentStatus?, GetFilter(ConditionFilter) as EquipmentCondition?);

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

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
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
            filters.Clear();
            isLoading = false;

            RefreshData();
        }

        private void AddEquipmentButton_Click(object sender, EventArgs e)
        {
            AddEquipment();
        }

        /// <summary>Opens the form for a new item. The dashboard uses it too.</summary>
        public void AddEquipment()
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
