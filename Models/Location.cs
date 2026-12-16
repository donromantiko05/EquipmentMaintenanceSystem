namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>A place where equipment is stored, for example "IT Office".</summary>
    public class Location : NamedItem
    {
        public Location(int id, string name)
            : base(id, name)
        {
        }
    }
}
