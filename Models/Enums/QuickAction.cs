namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>
    /// The shortcuts on the dashboard. The names match the Tag of each button there.
    /// Each role decides which ones it has in User.GetQuickActions.
    /// </summary>
    public enum QuickAction
    {
        // Admin
        AddEquipment,
        ApproveBorrowers,
        GenerateReport,
        TestMode,

        // Staff
        ReviewBorrowers,
        AddBorrower,
        CreateMaintenanceRequest,

        // Borrower
        RequestReservation
    }
}
