using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>
    /// The Admin adds and renames categories and storage locations here.
    /// There is no delete, because equipment and its history may still use them.
    /// </summary>
    public partial class CategoryLocationForm : Form
    {
        private readonly EquipmentManager equipmentManager;

        public CategoryLocationForm(EquipmentManager equipmentManager)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.equipmentManager = equipmentManager;
            LoadLists();
        }

        private void LoadLists()
        {
            FillList(CategoryListBox, equipmentManager.GetCategories(Session.CurrentUser));
            FillList(LocationListBox, equipmentManager.GetLocations(Session.CurrentUser));
            CategoryNameTextBox.Clear();
            LocationNameTextBox.Clear();
            RenameCategoryButton.Enabled = false;
            RenameLocationButton.Enabled = false;
        }

        private static void FillList(ListBox listBox, IEnumerable<NamedItem> items)
        {
            listBox.Items.Clear();
            foreach (NamedItem item in items)
            {
                listBox.Items.Add(item);
            }
        }

        private void CategoryListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSelected(CategoryListBox, CategoryNameTextBox, RenameCategoryButton);
        }

        private void LocationListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSelected(LocationListBox, LocationNameTextBox, RenameLocationButton);
        }

        private static void ShowSelected(ListBox listBox, TextBox textBox, Button renameButton)
        {
            NamedItem item = listBox.SelectedItem as NamedItem;
            renameButton.Enabled = item != null;
            if (item != null)
            {
                textBox.Text = item.Name;
            }
        }

        private void AddCategoryButton_Click(object sender, EventArgs e)
        {
            Save(() => equipmentManager.AddCategory(Session.CurrentUser, CategoryNameTextBox.Text));
        }

        private void RenameCategoryButton_Click(object sender, EventArgs e)
        {
            NamedItem item = (NamedItem)CategoryListBox.SelectedItem;
            Save(() => equipmentManager.RenameCategory(Session.CurrentUser, item.Id, CategoryNameTextBox.Text));
        }

        private void AddLocationButton_Click(object sender, EventArgs e)
        {
            Save(() => equipmentManager.AddLocation(Session.CurrentUser, LocationNameTextBox.Text));
        }

        private void RenameLocationButton_Click(object sender, EventArgs e)
        {
            NamedItem item = (NamedItem)LocationListBox.SelectedItem;
            Save(() => equipmentManager.RenameLocation(Session.CurrentUser, item.Id, LocationNameTextBox.Text));
        }

        /// <summary>Shared by the four buttons: runs the change, then loads both lists again.</summary>
        private void Save(Action change)
        {
            try
            {
                change();
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadLists();
        }
    }
}
