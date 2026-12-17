using System;
using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: SOLID - S: rules sa reservation ra. Naggamit pud ni sa AvailabilityChecker, pareho sa
    //   CheckoutManager.
    /// <summary>
    /// Business rules for reservations. Borrowers reserve for themselves and cancel their own;
    /// Admin and Staff reserve for anyone, and approve, decline or cancel.
    /// </summary>
    public class ReservationManager
    {
        private const int MaxReasonLength = 300;

        private readonly ReservationRepository reservationRepository;
        private readonly EquipmentRepository equipmentRepository;
        private readonly BorrowerRepository borrowerRepository;
        private readonly AvailabilityChecker availabilityChecker;

        public ReservationManager(ReservationRepository reservationRepository,
            EquipmentRepository equipmentRepository, BorrowerRepository borrowerRepository,
            AvailabilityChecker availabilityChecker)
        {
            this.reservationRepository = reservationRepository;
            this.equipmentRepository = equipmentRepository;
            this.borrowerRepository = borrowerRepository;
            this.availabilityChecker = availabilityChecker;
        }

        /// <summary>Everyone: lists items that are free from the start of one day to the end of another.</summary>
        public List<AvailableEquipment> SearchAvailable(User actor, int? categoryId, int? locationId,
            DateTime firstDay, DateTime lastDay)
        {
            RequirePermission(actor != null && actor.CanAccess(AppModule.Checkout));
            if (!AppClock.IsTestMode && firstDay.Date < AppClock.Today)
            {
                throw new BusinessRuleException("The pickup date cannot be in the past.");
            }

            if (lastDay.Date < firstDay.Date)
            {
                throw new BusinessRuleException("The return date cannot be before the pickup date.");
            }

            return availabilityChecker.Search(categoryId, locationId, firstDay.Date, lastDay.Date.AddDays(1));
        }

        /// <summary>Borrowers get only their own reservations; Admin and Staff get everyone's.</summary>
        public List<Reservation> GetReservations(User actor, bool includeClosed)
        {
            Borrower self = actor as Borrower;
            RequirePermission(self != null || CanProcess(actor));
            return reservationRepository.GetAll(self == null ? (int?)null : self.BorrowerId, includeClosed);
        }

        /// <summary>Makes a Pending reservation for one item and returns its ReservationId.</summary>
        public int Create(User actor, int borrowerId, int equipmentId, int quantity,
            DateTime pickupDate, DateTime returnDate)
        {
            RequestedItem item = new RequestedItem(GetEquipment(equipmentId), quantity);
            return CreateMany(actor, borrowerId, new List<RequestedItem> { item }, pickupDate, returnDate)[0];
        }

        /// <summary>
        /// How many more units a borrower can reserve. Units are counted, not kinds of items:
        /// 4 microphones use 4 of the limit.
        /// </summary>
        public int GetRemainingUnits(Borrower borrower)
        {
            // Read the borrower again: an Admin may have changed the limit since the login.
            Borrower current = borrowerRepository.GetById(borrower.BorrowerId);
            return Math.Max(0, current.MaxItems - availabilityChecker.GetUnitsHeldBy(current.BorrowerId));
        }

        /// <summary>
        /// Makes one Pending reservation per item, so staff can approve or decline each item.
        /// All of them are saved, or none. A borrower always reserves for themselves: the
        /// borrowerId is only used when Admin or Staff make the reservation.
        /// </summary>
        public List<int> CreateMany(User actor, int borrowerId, List<RequestedItem> items,
            DateTime pickupDate, DateTime returnDate)
        {
            Borrower self = actor as Borrower;
            RequirePermission(self != null || CanProcess(actor));

            if (items.Count == 0)
            {
                throw new BusinessRuleException("Choose at least one item.");
            }

            Borrower borrower = GetActiveBorrower(self == null ? borrowerId : self.BorrowerId);
            List<Reservation> reservations = new List<Reservation>();
            HashSet<int> usedIds = new HashSet<int>();
            int requestedUnits = 0;
            foreach (RequestedItem item in items)
            {
                if (!usedIds.Add(item.Equipment.EquipmentId))
                {
                    throw new BusinessRuleException("The same item was chosen twice.");
                }

                // Read the item again: it may have changed since it was shown on the screen.
                Equipment equipment = GetEquipment(item.Equipment.EquipmentId);
                Reservation reservation = Reservation.CreateNew(borrower, equipment, item.Quantity,
                    pickupDate, returnDate, actor);

                if (reservationRepository.HasDuplicate(reservation))
                {
                    throw new BusinessRuleException(borrower.FullName + " already has a reservation for " +
                        equipment.AssetTag + " during those dates.");
                }

                availabilityChecker.RequireFree(equipment, item.Quantity, pickupDate, returnDate, null);
                reservations.Add(reservation);
                requestedUnits += item.Quantity;
            }

            int heldUnits = availabilityChecker.GetUnitsHeldBy(borrower.BorrowerId);
            if (heldUnits + requestedUnits > borrower.MaxItems)
            {
                throw new BusinessRuleException("The borrowing limit of " + borrower.FullName + " is " +
                    borrower.MaxItems + " units. " + heldUnits + " already reserved or borrowed, so " +
                    requestedUnits + " more is over the limit.");
            }

            return reservationRepository.AddAll(reservations);
        }

        /// <summary>
        /// Admin and Staff: approves a Pending reservation. Availability is checked again, because
        /// another reservation may have been approved since this one was made.
        /// </summary>
        public void Approve(User actor, int reservationId)
        {
            RequirePermission(CanProcess(actor));

            Reservation reservation = GetExisting(reservationId);
            reservation.Approve(actor);
            GetActiveBorrower(reservation.BorrowerId);

            // Read the equipment before the bookings. If someone books it in between,
            // its RowVersion changes and the save below is refused.
            Equipment equipment = GetEquipment(reservation.EquipmentId);
            availabilityChecker.RequireFree(equipment, reservation.Quantity,
                reservation.PickupDate, reservation.ReturnDate, reservationId);

            BookedUnits now = availabilityChecker.GetBookedNow(equipment.EquipmentId);
            equipment.UpdateBookingStatus(new BookedUnits(now.CheckedOut,
                now.Reserved + reservation.Quantity, now.OutOfService),
                "Reservation " + reservationId + " approved", actor);
            reservationRepository.SaveStatus(reservation, equipment);
        }

        /// <summary>Admin and Staff: declines a Pending reservation. A reason is required.</summary>
        public void Decline(User actor, int reservationId, string reason)
        {
            RequirePermission(CanProcess(actor));
            string checkedReason = CheckReason(reason);

            Reservation reservation = GetExisting(reservationId);
            reservation.Decline(checkedReason, actor);
            reservationRepository.SaveStatus(reservation, null);
        }

        /// <summary>
        /// Cancels a Pending or Approved reservation. Borrowers can only cancel their own.
        /// Cancelling an approved one frees the equipment again.
        /// </summary>
        public void Cancel(User actor, int reservationId, string reason)
        {
            Borrower self = actor as Borrower;
            RequirePermission(self != null || CanProcess(actor));
            string checkedReason = CheckReason(reason);

            Reservation reservation = GetExisting(reservationId);
            RequirePermission(self == null || reservation.BorrowerId == self.BorrowerId);

            bool wasApproved = reservation.Status == ReservationStatus.Approved;
            reservation.Cancel(checkedReason, actor);

            Equipment equipment = null;
            if (wasApproved)
            {
                equipment = GetEquipment(reservation.EquipmentId);
                BookedUnits now = availabilityChecker.GetBookedNow(equipment.EquipmentId);

                // A reservation that already ended is not counted any more, so do not subtract it.
                int released = reservation.ReturnDate > AppClock.Now ? reservation.Quantity : 0;
                equipment.UpdateBookingStatus(new BookedUnits(now.CheckedOut,
                    now.Reserved - released, now.OutOfService),
                    "Reservation " + reservationId + " cancelled", actor);
            }

            reservationRepository.SaveStatus(reservation, equipment);
        }

        private Reservation GetExisting(int reservationId)
        {
            Reservation reservation = reservationRepository.GetById(reservationId);
            if (reservation == null)
            {
                throw new BusinessRuleException("That reservation was not found.");
            }

            return reservation;
        }

        private Equipment GetEquipment(int equipmentId)
        {
            Equipment equipment = equipmentRepository.GetById(equipmentId);
            if (equipment == null)
            {
                throw new BusinessRuleException("That item was not found.");
            }

            return equipment;
        }

        /// <summary>Reads the borrower again: they may have been suspended after logging in.</summary>
        private Borrower GetActiveBorrower(int borrowerId)
        {
            Borrower borrower = borrowerRepository.GetById(borrowerId);
            if (borrower == null)
            {
                throw new BusinessRuleException("Choose a borrower.");
            }

            if (borrower.Status != BorrowerStatus.Active)
            {
                throw new BusinessRuleException(borrower.FullName + " is " + borrower.Status +
                    ". Only active borrowers can reserve equipment.");
            }

            return borrower;
        }

        private static bool CanProcess(User actor)
        {
            return actor != null && actor.CanProcessCheckouts;
        }

        private static void RequirePermission(bool allowed)
        {
            if (!allowed)
            {
                throw new BusinessRuleException("Your account is not allowed to do this.");
            }
        }

        private static string CheckReason(string reason)
        {
            string trimmed = (reason ?? string.Empty).Trim();
            UserManager.RequireText(trimmed, "Reason", MaxReasonLength);
            return trimmed;
        }
    }
}
