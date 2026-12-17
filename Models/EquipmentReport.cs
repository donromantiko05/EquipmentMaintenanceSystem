namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: Inheritance: ginikanan sa ConditionReport ug DamageReport.
    //   Polymorphism: matag anak naay kaugalingong Describe().
    /// <summary>
    /// Base class for what staff write about an item when it comes back.
    /// Each kind of report describes itself in its own way (polymorphism).
    /// </summary>
    public abstract class EquipmentReport
    {
        protected EquipmentReport(string assetTag, string equipmentName)
        {
            AssetTag = assetTag;
            EquipmentName = equipmentName;
        }

        public string AssetTag { get; private set; }
        public string EquipmentName { get; private set; }

        /// <summary>One or two sentences for the screen.</summary>
        public abstract string Describe();
    }
}
