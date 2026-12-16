namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>Where an item is in its life. Values match the CHECK on Equipment.Status.</summary>
    public enum EquipmentStatus
    {
        Available,
        Reserved,
        CheckedOut,
        UnderMaintenance,
        Lost,

        /// <summary>No longer in use. The record is kept for its history.</summary>
        Retired
    }
}
