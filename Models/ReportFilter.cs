using System;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>What the user chose on the Reports screen. An empty choice means "all".</summary>
    public class ReportFilter
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int? CategoryId { get; set; }
        public int? LocationId { get; set; }

        /// <summary>One of the report's own statuses, or null for all.</summary>
        public string Status { get; set; }

        /// <summary>The chosen filters in words. It is printed under the title.</summary>
        public string Description { get; set; }
    }
}
