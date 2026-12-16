using System;
using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>One line in the alerts list of the dashboard.</summary>
    public class DashboardAlert
    {
        public DashboardAlert(AlertType type, string details, DateTime? date)
        {
            Type = type;
            Details = details;
            Date = date;
        }

        public AlertType Type { get; private set; }
        public string Details { get; private set; }

        /// <summary>Null when the alert has no date.</summary>
        public DateTime? Date { get; private set; }
    }
}
