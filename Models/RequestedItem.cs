namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>One item in a reservation request, with its own number of units.</summary>
    public class RequestedItem
    {
        public RequestedItem(Equipment equipment, int quantity)
        {
            Equipment = equipment;
            Quantity = quantity;
        }

        public Equipment Equipment { get; private set; }

        public int Quantity { get; set; }
    }
}
