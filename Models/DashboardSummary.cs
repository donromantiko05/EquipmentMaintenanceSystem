using System.Collections.Generic;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>The numbers and alerts on the dashboard. For a borrower they are only about that borrower.</summary>
    public class DashboardSummary
    {
        /// <summary>Items that are not retired.</summary>
        public int TotalItems { get; set; }

        public int AvailableItems { get; set; }
        public int ItemsInMaintenance { get; set; }
        public int OpenWorkOrders { get; set; }

        public int UnitsCheckedOut { get; set; }
        public int DueToday { get; set; }
        public int OverdueCheckouts { get; set; }

        /// <summary>Everything that waits for an answer.</summary>
        public int PendingRequests { get; set; }

        public List<DashboardAlert> Alerts { get; set; }
    }
}
