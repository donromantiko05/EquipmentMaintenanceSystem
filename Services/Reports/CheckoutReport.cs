using System;
using System.Collections.Generic;
using System.Linq;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: Anak sa ReportBase. Ipakita niini ang mga hulam nga overdue, active, umaabot ug nauli na.
    /// <summary>Overdue, active, upcoming and returned checkouts that touch the chosen dates.</summary>
    public class CheckoutReport : ReportBase
    {
        private const string Overdue = "Overdue";
        private const string Active = "Active";
        private const string Upcoming = "Upcoming";
        private const string Returned = "Returned";

        private readonly CheckoutRepository checkoutRepository;
        private readonly ReservationRepository reservationRepository;

        public CheckoutReport(EquipmentRepository equipmentRepository, CheckoutRepository checkoutRepository,
            ReservationRepository reservationRepository)
            : base(equipmentRepository)
        {
            this.checkoutRepository = checkoutRepository;
            this.reservationRepository = reservationRepository;
        }

        public override string Title
        {
            get { return "Checkouts & Overdue"; }
        }

        /// <summary>The rows are listed in this order too.</summary>
        public override List<string> StatusOptions
        {
            get { return new List<string> { Overdue, Active, Upcoming, Returned }; }
        }

        protected override List<ReportColumn> Columns
        {
            get
            {
                return new List<ReportColumn>
                {
                    new ReportColumn("Status", 85),
                    new ReportColumn("No.", 95),
                    new ReportColumn("Borrower", 110),
                    new ReportColumn("Equipment", 230),
                    new ReportColumn("Units", 60, true),
                    new ReportColumn("Pickup", 105),
                    new ReportColumn("Due", 105),
                    new ReportColumn("Returned", 105),
                    new ReportColumn("Days Late", 60, true),
                    new ReportColumn("Penalty", 80, true)
                };
            }
        }

        protected override List<object[]> BuildRows(ReportFilter filter, Dictionary<int, Equipment> items)
        {
            List<object[]> rows = new List<object[]>();

            foreach (Checkout checkout in checkoutRepository.GetAll(null))
            {
                // An item that is still out was with the borrower until today.
                DateTime end = checkout.ReturnedDate ??
                    (checkout.DueDate > AppClock.Now ? checkout.DueDate : AppClock.Now);
                if (!items.ContainsKey(checkout.Item.EquipmentId)
                    || !IsInPeriod(filter, checkout.CheckoutDate, end)) continue;

                string status = checkout.ReturnedDate.HasValue ? Returned : checkout.IsOverdue ? Overdue : Active;
                rows.Add(new object[]
                {
                    status, checkout.SlipNumber, checkout.BorrowerName,
                    checkout.Item.AssetTag + " " + checkout.Item.EquipmentName, checkout.Item.Quantity,
                    checkout.CheckoutDate, checkout.DueDate, checkout.ReturnedDate,
                    ReturnManager.CountOverdueDays(checkout.DueDate, checkout.ReturnedDate ?? AppClock.Now),
                    checkout.Penalty
                });
            }

            // An approved reservation that was not picked up yet is an upcoming checkout.
            foreach (Reservation reservation in reservationRepository.GetAll(null, false))
            {
                if (reservation.Status != ReservationStatus.Approved || reservation.ReturnDate < AppClock.Now
                    || !items.ContainsKey(reservation.EquipmentId)
                    || !IsInPeriod(filter, reservation.PickupDate, reservation.ReturnDate)) continue;

                rows.Add(new object[]
                {
                    Upcoming, "Res. " + reservation.ReservationId, reservation.BorrowerName,
                    reservation.AssetTag + " " + reservation.EquipmentName, reservation.Quantity,
                    reservation.PickupDate, reservation.ReturnDate, null, 0, 0m
                });
            }

            return rows
                .Where(row => filter.Status == null || (string)row[0] == filter.Status)
                .OrderBy(row => StatusOptions.IndexOf((string)row[0]))
                .ThenBy(row => (DateTime)row[6])
                .ToList();
        }

        protected override string Summarize(List<object[]> rows)
        {
            List<string> counts = StatusOptions.ConvertAll(status =>
                rows.Count(row => (string)row[0] == status) + " " + status.ToLowerInvariant());
            return string.Join("  |  ", counts) + "  |  Penalties " +
                ReportResult.Format(rows.Sum(row => (decimal)row[9]));
        }
    }
}
