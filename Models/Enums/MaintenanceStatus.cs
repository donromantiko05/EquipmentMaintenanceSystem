namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>The steps of a work order, in order. Cancelled can follow any step before Completed.</summary>
    public enum MaintenanceStatus
    {
        Reported,
        Scheduled,
        InProgress,
        Completed,
        Cancelled
    }
}
