using System;

namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: Ginikanan sa EquipmentCategory ug Location, kay pareho ra silang naay Id ug Name.
    //   Busa dili na kinahanglan nga sulaton og kaduha ang parehong code.
    /// <summary>Base class for simple lists that only have an ID and a name.</summary>
    public abstract class NamedItem
    {
        protected NamedItem(int id, string name)
        {
            Id = id;
            Name = name;
        }

        /// <summary>0 while the item is new and not saved yet.</summary>
        public int Id { get; private set; }
        public string Name { get; private set; }

        /// <summary>Removes extra spaces: "  Audio   Equipment " becomes "Audio Equipment".</summary>
        public static string CleanName(string name)
        {
            string[] words = (name ?? string.Empty).Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", words);
        }

        /// <summary>Compares names, ignoring capital letters and extra spaces.</summary>
        public bool HasName(string name)
        {
            return string.Equals(CleanName(Name), CleanName(name), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Stores the ID that the database gave to a new item.</summary>
        public void SetNewId(int id)
        {
            if (Id != 0)
            {
                throw new InvalidOperationException("This item already has an ID.");
            }

            Id = id;
        }

        /// <summary>Combo boxes and list boxes show this text.</summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
