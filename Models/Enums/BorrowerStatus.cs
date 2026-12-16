namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>Borrower account standing. Values match the CHECK on Borrowers.Status.</summary>
    public enum BorrowerStatus
    {
        /// <summary>Signed up and waiting for the Admin to approve the account.</summary>
        Pending,
        Active,
        Suspended,
        Inactive
    }
}
