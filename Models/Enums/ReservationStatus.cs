namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>Progress of a reservation. Values match the CHECK on Reservations.Status.</summary>
    public enum ReservationStatus
    {
        Pending,
        Approved,
        Declined,
        Cancelled,

        /// <summary>The borrower received the item, so the reservation became a checkout.</summary>
        Fulfilled
    }
}
