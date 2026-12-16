namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>Progress of a borrower request. Values match the CHECK on BorrowerRequests.Status.</summary>
    public enum RequestStatus
    {
        /// <summary>Sent by the borrower and waiting for an answer.</summary>
        Pending,
        Approved,
        Declined,

        /// <summary>Withdrawn by the borrower before it was answered.</summary>
        Cancelled
    }
}
