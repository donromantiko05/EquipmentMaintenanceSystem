namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>A group of equipment, for example "Audio Equipment".</summary>
    public class EquipmentCategory : NamedItem
    {
        public EquipmentCategory(int id, string name)
            : base(id, name)
        {
        }
    }
}
