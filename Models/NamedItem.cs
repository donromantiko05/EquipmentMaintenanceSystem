namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>Base class for simple lists that only have an ID and a name.</summary>
    public abstract class NamedItem
    {
        protected NamedItem(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public int Id { get; private set; }
        public string Name { get; private set; }

        /// <summary>Combo boxes and list boxes show this text.</summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
