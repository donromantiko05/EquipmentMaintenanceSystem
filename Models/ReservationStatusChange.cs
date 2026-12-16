using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>A status change of a reservation that still has to be saved in ReservationStatusLog.</summary>
    public class ReservationStatusChange
    {
        public ReservationStatusChange(ReservationStatus oldStatus, ReservationStatus newStatus,
            string reason, int changedByUserId)
        {
            OldStatus = oldStatus;
            NewStatus = newStatus;
            Reason = reason;
            ChangedByUserId = changedByUserId;
        }

        public ReservationStatus OldStatus { get; private set; }
        public ReservationStatus NewStatus { get; private set; }
        public string Reason { get; private set; }
        public int ChangedByUserId { get; private set; }
    }
}
