namespace EquipCheckoutMaintenance_System.Utilities
{
    /// <summary>
    /// Thrown when an asset tag was taken by someone else just before the save.
    /// EquipmentManager catches it to try once more with the next number.
    /// </summary>
    public class DuplicateAssetTagException : BusinessRuleException
    {
        public DuplicateAssetTagException()
            : base("Another item already has that asset tag.")
        {
        }
    }
}
