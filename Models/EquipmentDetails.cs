using System;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>
    /// The descriptive fields of an item, passed together from the editor form to the manager.
    /// Location, condition, quantity and status are not here because changing them
    /// needs a reason and a history row.
    /// </summary>
    public class EquipmentDetails
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public EquipmentCategory Category { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        /// <summary>Null for identical or consumable items that are tracked by quantity.</summary>
        public string SerialNumber { get; set; }

        public DateTime? PurchaseDate { get; set; }

        /// <summary>Cost of one unit.</summary>
        public decimal Cost { get; set; }

        public DateTime? WarrantyExpiry { get; set; }

        /// <summary>File name inside the Photos folder, or null when there is no photo.</summary>
        public string PhotoPath { get; set; }
    }
}
