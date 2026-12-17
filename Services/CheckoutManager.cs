using System;
using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: SOLID - S: rules sa checkout ra ang naa diri. Walay SQL ug walay MessageBox.
    //   Relasyon: naggamit ni og 4 ka repository ug sa AvailabilityChecker (association, "uses a").
    /// <summary>
    /// Business rules for handing over equipment. Only Admin and Staff can process a checkout,
    /// and the person who is logged in is always recorded as the issuing staff.
    /// </summary>
    public class CheckoutManager
    {
        private readonly CheckoutRepository checkoutRepository;
        private readonly ReservationRepository reservationRepository;
        private readonly EquipmentRepository equipmentRepository;
        private readonly BorrowerRepository borrowerRepository;
        private readonly AvailabilityChecker availabilityChecker;

        public CheckoutManager(CheckoutRepository checkoutRepository, ReservationRepository reservationRepository,
            EquipmentRepository equipmentRepository, BorrowerRepository borrowerRepository,
            AvailabilityChecker availabilityChecker)
        {
            this.checkoutRepository = checkoutRepository;
            this.reservationRepository = reservationRepository;
            this.equipmentRepository = equipmentRepository;
            this.borrowerRepository = borrowerRepository;
            this.availabilityChecker = availabilityChecker;
        }

        /// <summary>Admin and Staff: hands over the item of an Approved reservation.</summary>
        public Checkout CheckOutReservation(User actor, int reservationId, EquipmentCondition condition)
        {
            RequireProcess(actor);

            Reservation reservation = reservationRepository.GetById(reservationId);
            if (reservation == null)
            {
                throw new BusinessRuleException("That reservation was not found.");
            }

            reservation.Fulfill(actor);
            return CheckOut(actor, reservation.BorrowerId, reservation.EquipmentId, reservation.Quantity,
                reservation.ReturnDate, condition, reservation);
        }

        /// <summary>Admin and Staff: hands over an item right away, without a reservation.</summary>
        public Checkout CheckOutWalkIn(User actor, int borrowerId, int equipmentId, int quantity,
            DateTime dueDate, EquipmentCondition condition)
        {
            RequireProcess(actor);
            if (quantity < 1)
            {
                throw new BusinessRuleException("Enter a quantity of at least 1.");
            }

            return CheckOut(actor, borrowerId, equipmentId, quantity, dueDate, condition, null);
        }

        /// <summary>Borrowers get only their own checkouts; Admin and Staff get everyone's.</summary>
        public List<Checkout> GetCheckouts(User actor)
        {
            Borrower self = actor as Borrower;
            RequirePermission(self != null || CanProcess(actor));
            return checkoutRepository.GetAll(self == null ? (int?)null : self.BorrowerId);
        }

        /// <summary>Admin and Staff: the current and past checkouts of one borrower.</summary>
        public List<Checkout> GetCheckoutsOf(User actor, int borrowerId)
        {
            RequireProcess(actor);
            return checkoutRepository.GetAll(borrowerId);
        }

        /// <summary>Admin and Staff: what every borrower has out, overdue and reserved, by BorrowerId.</summary>
        public Dictionary<int, BorrowerStanding> GetStandings(User actor)
        {
            RequireProcess(actor);
            return checkoutRepository.GetStandings(null);
        }

        // BISAYA: FLOW 3 - Susihon ang borrower. Null ang ibalik kung walay problema.
        //   Kinahanglan: Active, walay overdue, dili molapas sa limit, ug walay wala pa masulbad nga damage.
        /// <summary>
        /// Why this borrower cannot borrow more items now, or null when they can.
        /// The borrower screen and the checkout itself both use this rule.
        /// </summary>
        public static string GetProblem(Borrower borrower, BorrowerStanding standing, int newItems)
        {
            if (borrower.Status != BorrowerStatus.Active)
            {
                return borrower.FullName + " is " + borrower.Status + ". Only active borrowers can borrow.";
            }

            if (standing.OverdueCheckouts > 0)
            {
                return borrower.FullName + " has overdue equipment that must be returned first.";
            }

            if (standing.ItemsOut + newItems > borrower.MaxItems)
            {
                return borrower.FullName + " has " + standing.ItemsOut + " of " + borrower.MaxItems +
                    " allowed items, so " + newItems + " more is over the limit.";
            }

            if (standing.OpenIssues > 0)
            {
                return borrower.FullName + " has an unresolved damage, loss or missing accessory report.";
            }

            return null;
        }

        /// <summary>The steps shared by both kinds of checkout: check every rule, then save everything together.</summary>
        private Checkout CheckOut(User actor, int borrowerId, int equipmentId, int quantity, DateTime dueDate,
            EquipmentCondition condition, Reservation reservation)
        {
            Borrower borrower = borrowerRepository.GetById(borrowerId);
            if (borrower == null)
            {
                throw new BusinessRuleException("Choose a borrower.");
            }

            string problem = GetProblem(borrower, checkoutRepository.GetStandings(borrowerId)[borrowerId], quantity);
            if (problem != null)
            {
                throw new BusinessRuleException(problem);
            }

            DateTime now = AppClock.Now;
            if (dueDate <= now)
            {
                throw new BusinessRuleException("The return date must be later than now.");
            }

            if (condition == EquipmentCondition.Damaged)
            {
                throw new BusinessRuleException("Damaged equipment cannot be checked out.");
            }

            // Read the equipment before the bookings. If someone books it in between,
            // its RowVersion changes and the save below is refused.
            Equipment equipment = equipmentRepository.GetById(equipmentId);
            if (equipment == null)
            {
                throw new BusinessRuleException("That item was not found.");
            }

            int? reservationId = reservation == null ? (int?)null : reservation.ReservationId;
            // BISAYA: FLOW 4 - Susihon kung libre ba ang item niadtong mga petsa.
            //   Ang reservation nga giproseso karon dili iapil og ihap, para dili niya babagan ang iyang
            //   kaugalingon.
            availabilityChecker.RequireFree(equipment, quantity, now, dueDate, reservationId);

            CheckoutItem item = new CheckoutItem(equipment.EquipmentId, equipment.AssetTag, equipment.Name,
                quantity, condition);
            Checkout checkout = new Checkout(0, borrower.BorrowerId, borrower.BorrowerCode, borrower.FullName,
                reservationId, now, dueDate, actor.UserId, actor.FullName, CheckoutStatus.Active, item);

            // The reserved units become checked-out units.
            BookedUnits booked = availabilityChecker.GetBookedNow(equipmentId);
            // BISAYA: FLOW 5 - Ang Equipment mismo ang mosulat sa iyang history ug mo-usab sa iyang status.
            //   Wala ta mag "equipment.Status = ..." diri, kay private ang set niini (encapsulation).
            equipment.CheckOut(checkout, actor);
            equipment.UpdateBookingStatus(
                new BookedUnits(booked.CheckedOut + quantity,
                    booked.Reserved - (reservation == null ? 0 : reservation.Quantity), booked.OutOfService),
                "Checked out to " + borrower.BorrowerCode, actor);

            // BISAYA: FLOW 6 - Pasado na sa tanang rules, busa ipa-save na sa repository.
            int checkoutId = checkoutRepository.Add(checkout, equipment, reservation);
            return checkoutRepository.GetById(checkoutId);
        }

        private static bool CanProcess(User actor)
        {
            return actor != null && actor.CanProcessCheckouts;
        }

        // BISAYA: Susihon pag-usab ang permiso diri. Ang pagtago sa button dili igo nga proteksyon.
        private static void RequireProcess(User actor)
        {
            RequirePermission(CanProcess(actor));
        }

        private static void RequirePermission(bool allowed)
        {
            if (!allowed)
            {
                throw new BusinessRuleException("Your account is not allowed to do this.");
            }
        }
    }
}
