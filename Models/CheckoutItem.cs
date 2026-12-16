using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>One item on a checkout: what was handed over, how many and in what condition.</summary>
    public class CheckoutItem
    {
        public CheckoutItem(int equipmentId, string assetTag, string equipmentName, int quantity,
            EquipmentCondition condition)
        {
            EquipmentId = equipmentId;
            AssetTag = assetTag;
            EquipmentName = equipmentName;
            Quantity = quantity;
            Condition = condition;
        }

        public int EquipmentId { get; private set; }
        public string AssetTag { get; private set; }
        public string EquipmentName { get; private set; }
        public int Quantity { get; private set; }

        /// <summary>Condition when it was handed over. ConditionReport compares it at the return.</summary>
        public EquipmentCondition Condition { get; private set; }
    }
}
