namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>An item that can be borrowed in a chosen period, and how many units are free.</summary>
    public class AvailableEquipment
    {
        public AvailableEquipment(Equipment equipment, int freeUnits)
        {
            Equipment = equipment;
            FreeUnits = freeUnits;
        }

        public Equipment Equipment { get; private set; }
        public int FreeUnits { get; private set; }
    }
}
