namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>What a borrower has right now. Used for eligibility and the borrower screen.</summary>
    public class BorrowerStanding
    {
        /// <summary>Used for borrowers who have nothing checked out or reserved.</summary>
        public static readonly BorrowerStanding Empty = new BorrowerStanding(0, 0, 0, 0);

        public BorrowerStanding(int itemsOut, int overdueCheckouts, int openReservations, int openIssues)
        {
            ItemsOut = itemsOut;
            OverdueCheckouts = overdueCheckouts;
            OpenReservations = openReservations;
            OpenIssues = openIssues;
        }

        /// <summary>Units the borrower has now. This counts towards the borrowing limit.</summary>
        public int ItemsOut { get; private set; }

        public int OverdueCheckouts { get; private set; }

        /// <summary>Pending and Approved reservations.</summary>
        public int OpenReservations { get; private set; }

        /// <summary>Unresolved damage, loss or missing accessories.</summary>
        public int OpenIssues { get; private set; }
    }
}
