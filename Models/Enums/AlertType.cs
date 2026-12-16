namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>Kinds of dashboard alerts, the most urgent first. The dashboard lists them in this order.</summary>
    public enum AlertType
    {
        Overdue,
        DueToday,
        OpenIssue,
        PendingRequest,
        Maintenance,
        Pickup
    }
}
