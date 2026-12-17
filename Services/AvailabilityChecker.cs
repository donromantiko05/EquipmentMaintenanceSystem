using System;
using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: Usa ra ka lugar para sa rule sa availability. Gamiton ni sa ReservationManager ug CheckoutManager,
    //   busa dili gyud magkalahi ang ilang tubag.
    /// <summary>
    /// The availability rule, in one place: units on hand minus the units already booked in an
    /// overlapping period. Reservations and checkouts both use it, so they can never disagree.
    /// </summary>
    public class AvailabilityChecker
    {
        private readonly EquipmentRepository equipmentRepository;
        private readonly BookingRepository bookingRepository;

        public AvailabilityChecker(EquipmentRepository equipmentRepository, BookingRepository bookingRepository)
        {
            this.equipmentRepository = equipmentRepository;
            this.bookingRepository = bookingRepository;
        }

        /// <summary>Lists the items with at least one free unit in the period.</summary>
        public List<AvailableEquipment> Search(int? categoryId, int? locationId, DateTime start, DateTime end)
        {
            Dictionary<int, int> bookedUnits = bookingRepository.GetBookedUnits(start, end, null);
            List<AvailableEquipment> available = new List<AvailableEquipment>();

            foreach (Equipment item in equipmentRepository.Search(string.Empty, categoryId, locationId, null))
            {
                int freeUnits = CountFree(item, bookedUnits);
                if (item.IsBorrowable && freeUnits > 0)
                {
                    available.Add(new AvailableEquipment(item, freeUnits));
                }
            }

            return available;
        }

        /// <summary>Throws a clear message when the item cannot be borrowed in this period.</summary>
        /// <param name="ignoredReservationId">The reservation being processed, so it does not block itself.</param>
        public void RequireFree(Equipment equipment, int quantity, DateTime start, DateTime end,
            int? ignoredReservationId)
        {
            equipment.RequireBorrowable();

            int freeUnits = CountFree(equipment, bookingRepository.GetBookedUnits(start, end, ignoredReservationId));
            if (quantity > freeUnits)
            {
                throw new BusinessRuleException(freeUnits <= 0
                    ? equipment.AssetTag + " is already booked during those dates."
                    : "Only " + freeUnits + " of " + equipment.AssetTag + " free during those dates.");
            }
        }

        /// <summary>Units checked out or reserved now, used to set the equipment status.</summary>
        public BookedUnits GetBookedNow(int equipmentId)
        {
            return bookingRepository.GetBookedNow(equipmentId);
        }

        /// <summary>Units a borrower has out or reserved, used for the borrowing limit.</summary>
        public int GetUnitsHeldBy(int borrowerId)
        {
            return bookingRepository.GetUnitsHeldBy(borrowerId);
        }

        // BISAYA: Libre = tanan nga naa, minus ang gi-reserve, gihulam o gi-repair.
        private static int CountFree(Equipment equipment, Dictionary<int, int> bookedUnits)
        {
            int booked;
            bookedUnits.TryGetValue(equipment.EquipmentId, out booked);
            return equipment.QuantityOnHand - booked;
        }
    }
}
