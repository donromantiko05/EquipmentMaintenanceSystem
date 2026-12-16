namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>How many units of an item cannot be used freely, and why.</summary>
    public class BookedUnits
    {
        public BookedUnits(int checkedOut, int reserved, int outOfService)
        {
            CheckedOut = checkedOut;
            Reserved = reserved;
            OutOfService = outOfService;
        }

        /// <summary>Units on active checkouts.</summary>
        public int CheckedOut { get; private set; }

        /// <summary>Units on approved reservations that have not ended yet.</summary>
        public int Reserved { get; private set; }

        /// <summary>Damaged, incomplete or lost units whose report is still open.</summary>
        public int OutOfService { get; private set; }

        public int Total
        {
            get { return CheckedOut + Reserved + OutOfService; }
        }
    }
}
