using System;
using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>One row of BorrowerStatusLog: who changed a borrower's status, when and why.</summary>
    public class BorrowerStatusLogEntry
    {
        public BorrowerStatusLogEntry(BorrowerStatus oldStatus, BorrowerStatus newStatus,
            string reason, string changedByName, DateTime changedAt)
        {
            OldStatus = oldStatus;
            NewStatus = newStatus;
            Reason = reason;
            ChangedByName = changedByName;
            ChangedAt = changedAt;
        }

        public BorrowerStatus OldStatus { get; private set; }
        public BorrowerStatus NewStatus { get; private set; }
        public string Reason { get; private set; }
        public string ChangedByName { get; private set; }
        public DateTime ChangedAt { get; private set; }
    }
}
