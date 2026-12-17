using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: Anak sa EquipmentReport. Itandi ang kondisyon sa pag-uli ug sa paghulam.
    /// <summary>Compares the condition at the return with the condition at the checkout.</summary>
    public class ConditionReport : EquipmentReport
    {
        private readonly List<string> missingAccessories;

        /// <param name="returnCondition">Null when nothing came back (everything was lost).</param>
        public ConditionReport(CheckoutItem item, EquipmentCondition? returnCondition, List<string> missingAccessories)
            : base(item.AssetTag, item.EquipmentName)
        {
            CheckoutCondition = item.Condition;
            ReturnCondition = returnCondition;
            this.missingAccessories = new List<string>(missingAccessories);
        }

        public EquipmentCondition CheckoutCondition { get; private set; }
        public EquipmentCondition? ReturnCondition { get; private set; }

        /// <summary>Names separated by commas, or null when nothing is missing.</summary>
        public string MissingAccessories
        {
            get { return missingAccessories.Count == 0 ? null : string.Join(", ", missingAccessories); }
        }

        /// <summary>EquipmentCondition is listed from best to worst, so a higher value is worse.</summary>
        public bool IsWorse
        {
            get { return ReturnCondition.HasValue && ReturnCondition.Value > CheckoutCondition; }
        }

        public override string Describe()
        {
            string condition = !ReturnCondition.HasValue ? "Not returned."
                : IsWorse ? "Worse than at checkout."
                : ReturnCondition.Value == CheckoutCondition ? "Same as at checkout."
                : "Better than at checkout.";
            return MissingAccessories == null ? condition : condition + " Missing: " + MissingAccessories + ".";
        }
    }
}
