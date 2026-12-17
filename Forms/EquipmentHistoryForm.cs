using System.Collections.Generic;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Shows everything that happened to one item, newest first. Nothing can be changed here.</summary>
    public partial class EquipmentHistoryForm : Form
    {
        public EquipmentHistoryForm(Equipment equipment, List<EquipmentHistoryEntry> entries)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            UiTheme.StyleGrid(HistoryGrid);

            // Labels treat "&" as a mnemonic prefix, so escape it for display.
            ItemLabel.Text = (equipment.AssetTag + " - " + equipment.Name).Replace("&", "&&");

            foreach (EquipmentHistoryEntry entry in entries)
            {
                string change = entry.OldValue == null
                    ? entry.NewValue
                    : entry.OldValue + " -> " + entry.NewValue;
                HistoryGrid.Rows.Add(entry.EventDate.ToString("MMM dd, yyyy"),
                    EnumText.ToDisplay(entry.EventType), change, entry.Reason, entry.RecordedByName);
            }
        }
    }
}
