using System;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: Relasyon: ang Checkout naay usa ka CheckoutItem (composition, "has a").
    //   Ang overdue kwentahon ra gikan sa due date ug petsa karon. Dili ni i-save sa database.
    /// <summary>Equipment handed to a borrower by a staff member, until the due date.</summary>
    public class Checkout
    {
        public Checkout(int checkoutId, int borrowerId, string borrowerCode, string borrowerName,
            int? reservationId, DateTime checkoutDate, DateTime dueDate, int issuedByUserId,
            string issuedByName, CheckoutStatus status, CheckoutItem item,
            DateTime? returnedDate = null, decimal penalty = 0)
        {
            CheckoutId = checkoutId;
            BorrowerId = borrowerId;
            BorrowerCode = borrowerCode;
            BorrowerName = borrowerName;
            ReservationId = reservationId;
            CheckoutDate = checkoutDate;
            DueDate = dueDate;
            IssuedByUserId = issuedByUserId;
            IssuedByName = issuedByName;
            Status = status;
            Item = item;
            ReturnedDate = returnedDate;
            Penalty = penalty;
        }

        public int CheckoutId { get; private set; }
        public int BorrowerId { get; private set; }
        public string BorrowerCode { get; private set; }
        public string BorrowerName { get; private set; }

        /// <summary>The reservation it came from, or null for a walk-in.</summary>
        public int? ReservationId { get; private set; }

        public DateTime CheckoutDate { get; private set; }
        public DateTime DueDate { get; private set; }
        public int IssuedByUserId { get; private set; }
        public string IssuedByName { get; private set; }
        public CheckoutStatus Status { get; private set; }

        /// <summary>The equipment on this checkout. The app makes one checkout per item.</summary>
        public CheckoutItem Item { get; private set; }

        /// <summary>Null while it is still out.</summary>
        public DateTime? ReturnedDate { get; private set; }

        /// <summary>The late penalty recorded at the return.</summary>
        public decimal Penalty { get; private set; }

        /// <summary>The number printed on the slip, for example CO-000012.</summary>
        public string SlipNumber
        {
            get { return "CO-" + CheckoutId.ToString("D6"); }
        }

        /// <summary>Worked out every time, never stored.</summary>
        public bool IsOverdue
        {
            get { return Status == CheckoutStatus.Active && DueDate.Date < AppClock.Today; }
        }

        public int OverdueDays
        {
            get { return IsOverdue ? (AppClock.Today - DueDate.Date).Days : 0; }
        }

        /// <summary>Active, Overdue or Returned.</summary>
        public string DisplayStatus
        {
            get { return IsOverdue ? "Overdue" : Status.ToString(); }
        }
    }
}
