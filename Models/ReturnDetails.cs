using System;
using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>What staff typed on the return screen, before the rules are checked.</summary>
    public class ReturnDetails
    {
        public ReturnDetails()
        {
            MissingAccessories = new List<string>();
        }

        public int CheckoutId { get; set; }
        public DateTime ReturnDate { get; set; }

        /// <summary>Null when every unit was lost.</summary>
        public EquipmentCondition? Condition { get; set; }

        public List<string> MissingAccessories { get; set; }

        /// <summary>Null when there is no problem.</summary>
        public IssueType? IssueType { get; set; }

        public int IssueQuantity { get; set; }
        public string IssueNotes { get; set; }
        public string PhotoPath { get; set; }
    }
}
