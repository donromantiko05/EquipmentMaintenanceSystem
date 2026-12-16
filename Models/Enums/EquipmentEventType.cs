namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>What happened to an item. Values match the CHECK on EquipmentHistory.EventType.</summary>
    public enum EquipmentEventType
    {
        Acquisition,
        Transfer,
        StockAdjustment,
        WriteOff,
        ConditionChange,
        StatusChange,

        /// <summary>The item was handed to a borrower (a change of custody).</summary>
        Checkout,

        /// <summary>The item came back from a borrower, or was reported lost.</summary>
        Return,

        /// <summary>A work order was opened or ended.</summary>
        Maintenance
    }
}
