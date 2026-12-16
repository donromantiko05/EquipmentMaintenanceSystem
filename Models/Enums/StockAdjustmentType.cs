namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>Ways to change a quantity. Same order as the list in StockAdjustmentForm.</summary>
    public enum StockAdjustmentType
    {
        AddStock,
        RemoveStock,

        /// <summary>The typed number is the real count, not a difference.</summary>
        InventoryCorrection,

        /// <summary>Units that are damaged or lost for good.</summary>
        WriteOff
    }
}
