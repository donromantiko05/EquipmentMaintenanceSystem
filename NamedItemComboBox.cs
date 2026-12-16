using System.Collections.Generic;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Fills combo boxes with categories or locations and reads the selected one.</summary>
    internal static class NamedItemComboBox
    {
        /// <summary>
        /// Fills the list and selects the item with the given ID.
        /// The optional first text (for example "All Categories") means "nothing selected".
        /// </summary>
        public static void Fill(ComboBox comboBox, string firstText, IEnumerable<NamedItem> items, int? selectedId)
        {
            comboBox.Items.Clear();
            if (firstText != null)
            {
                comboBox.Items.Add(firstText);
                comboBox.SelectedIndex = 0;
            }

            foreach (NamedItem item in items)
            {
                comboBox.Items.Add(item);
                if (item.Id == selectedId)
                {
                    comboBox.SelectedItem = item;
                }
            }
        }

        /// <summary>The ID of the selected item, or null when the first text or nothing is selected.</summary>
        public static int? GetSelectedId(ComboBox comboBox)
        {
            NamedItem item = comboBox.SelectedItem as NamedItem;
            return item == null ? (int?)null : item.Id;
        }
    }
}
