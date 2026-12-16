namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>How a damage report ended. Values match the CHECK on DamageReports.Outcome.</summary>
    public enum IssueOutcome
    {
        /// <summary>Repaired, completed or found: the units can be borrowed again.</summary>
        BackInService,

        /// <summary>The units are gone or beyond repair, so they are taken off the quantity.</summary>
        WrittenOff
    }
}
