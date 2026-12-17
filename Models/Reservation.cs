using System;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: Ang status mausab ra pinaagi sa Approve, Decline, Cancel ug Fulfill (encapsulation).
    /// <summary>
    /// A borrower wants a quantity of one item for a period. The status only changes through
    /// Approve, Decline, Cancel and Fulfill, and each of them also makes a log entry.
    /// </summary>
    public class Reservation
    {
        public Reservation(int reservationId, int borrowerId, string borrowerCode, string borrowerName,
            int equipmentId, string assetTag, string equipmentName, int quantity, DateTime pickupDate,
            DateTime returnDate, ReservationStatus status, int createdByUserId, string lastNote)
        {
            ReservationId = reservationId;
            BorrowerId = borrowerId;
            BorrowerCode = borrowerCode;
            BorrowerName = borrowerName;
            EquipmentId = equipmentId;
            AssetTag = assetTag;
            EquipmentName = equipmentName;
            Quantity = quantity;
            PickupDate = pickupDate;
            ReturnDate = returnDate;
            Status = status;
            CreatedByUserId = createdByUserId;
            LastNote = lastNote;
        }

        public int ReservationId { get; private set; }
        public int BorrowerId { get; private set; }
        public string BorrowerCode { get; private set; }
        public string BorrowerName { get; private set; }
        public int EquipmentId { get; private set; }
        public string AssetTag { get; private set; }
        public string EquipmentName { get; private set; }
        public int Quantity { get; private set; }
        public DateTime PickupDate { get; private set; }
        public DateTime ReturnDate { get; private set; }
        public ReservationStatus Status { get; private set; }
        public int CreatedByUserId { get; private set; }

        /// <summary>The reason of the latest status change, or null while it is still new.</summary>
        public string LastNote { get; private set; }

        /// <summary>The status change that still has to be saved, or null.</summary>
        public ReservationStatusChange NewChange { get; private set; }

        /// <summary>Pending and Approved reservations can still be cancelled.</summary>
        public bool IsOpen
        {
            get { return Status == ReservationStatus.Pending || Status == ReservationStatus.Approved; }
        }

        /// <summary>Builds a new Pending reservation and checks the dates and quantity.</summary>
        public static Reservation CreateNew(Borrower borrower, Equipment equipment, int quantity,
            DateTime pickupDate, DateTime returnDate, User createdBy)
        {
            if (quantity < 1)
            {
                throw new BusinessRuleException("Enter a quantity of at least 1.");
            }

            // Test mode may use any pickup date. All other rules stay the same.
            if (!AppClock.IsTestMode && pickupDate.Date < AppClock.Today)
            {
                throw new BusinessRuleException("The pickup date cannot be in the past.");
            }

            if (returnDate <= pickupDate || returnDate <= AppClock.Now)
            {
                throw new BusinessRuleException("The return date must be after the pickup date and not in the past.");
            }

            return new Reservation(0, borrower.BorrowerId, borrower.BorrowerCode, borrower.FullName,
                equipment.EquipmentId, equipment.AssetTag, equipment.Name, quantity, pickupDate, returnDate,
                ReservationStatus.Pending, createdBy.UserId, null);
        }

        /// <summary>Pending -> Approved.</summary>
        public void Approve(User actor)
        {
            RequireStatus(ReservationStatus.Pending, "approved");
            RequireNotExpired();
            ChangeStatus(ReservationStatus.Approved, "Approved", actor);
        }

        /// <summary>Pending -> Declined.</summary>
        public void Decline(string reason, User actor)
        {
            RequireStatus(ReservationStatus.Pending, "declined");
            ChangeStatus(ReservationStatus.Declined, reason, actor);
        }

        /// <summary>Pending or Approved -> Cancelled.</summary>
        public void Cancel(string reason, User actor)
        {
            if (!IsOpen)
            {
                throw new BusinessRuleException("This reservation is already " + Status + ".");
            }

            ChangeStatus(ReservationStatus.Cancelled, reason, actor);
        }

        /// <summary>Approved -> Fulfilled, when the item is handed over.</summary>
        public void Fulfill(User actor)
        {
            RequireStatus(ReservationStatus.Approved, "checked out");
            RequireNotExpired();
            ChangeStatus(ReservationStatus.Fulfilled, "Checked out", actor);
        }

        private void RequireStatus(ReservationStatus requiredStatus, string actionName)
        {
            if (Status != requiredStatus)
            {
                throw new BusinessRuleException("Only " + requiredStatus + " reservations can be " +
                    actionName + ". This one is " + Status + ".");
            }
        }

        private void RequireNotExpired()
        {
            if (ReturnDate <= AppClock.Now)
            {
                throw new BusinessRuleException("The return date of this reservation has already passed.");
            }
        }

        private void ChangeStatus(ReservationStatus newStatus, string reason, User actor)
        {
            NewChange = new ReservationStatusChange(Status, newStatus, reason, actor.UserId);
            Status = newStatus;
            LastNote = reason;
        }
    }
}
