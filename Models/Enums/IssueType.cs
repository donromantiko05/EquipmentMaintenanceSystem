namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>What was wrong at a return. Values match the CHECK on DamageReports.IssueType.</summary>
    public enum IssueType
    {
        Damaged,
        MissingAccessory,
        Lost
    }
}
