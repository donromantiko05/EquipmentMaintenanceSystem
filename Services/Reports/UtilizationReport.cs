using System;
using System.Collections.Generic;
using System.Linq;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: Anak sa ReportBase. Ipakita niini ang kung unsa ang pinakasubsob nga hulamon.
    /// <summary>How often each item was borrowed in the chosen dates, the most borrowed first.</summary>
    public class UtilizationReport : ReportBase
    {
        private readonly CheckoutRepository checkoutRepository;

        public UtilizationReport(EquipmentRepository equipmentRepository, CheckoutRepository checkoutRepository)
            : base(equipmentRepository)
        {
            this.checkoutRepository = checkoutRepository;
        }

        public override string Title
        {
            get { return "Equipment Utilization"; }
        }

        public override List<string> StatusOptions
        {
            get { return new List<string>(); }
        }

        protected override List<ReportColumn> Columns
        {
            get
            {
                return new List<ReportColumn>
                {
                    new ReportColumn("Rank", 45, true),
                    new ReportColumn("Asset Tag", 75),
                    new ReportColumn("Equipment", 180),
                    new ReportColumn("Category", 140),
                    new ReportColumn("Units", 55, true),
                    new ReportColumn("Times Borrowed", 80, true),
                    new ReportColumn("Unit-Days Out", 80, true),
                    new ReportColumn("Utilization %", 80, true)
                };
            }
        }

        protected override List<object[]> BuildRows(ReportFilter filter, Dictionary<int, Equipment> items)
        {
            // Days that have not happened yet would make the percentage too low.
            DateTime firstDay = filter.FromDate.Date;
            DateTime lastDay = filter.ToDate.Date < AppClock.Today ? filter.ToDate.Date : AppClock.Today;
            if (firstDay > lastDay)
            {
                throw new BusinessRuleException("This report needs a From date that is today or earlier.");
            }

            int daysInPeriod = (lastDay - firstDay).Days + 1;
            ILookup<int, Checkout> checkouts = checkoutRepository.GetAll(null)
                .Where(checkout => checkout.CheckoutDate.Date <= lastDay
                    && (checkout.ReturnedDate ?? AppClock.Now).Date >= firstDay)
                .ToLookup(checkout => checkout.Item.EquipmentId);

            List<object[]> rows = new List<object[]>();
            foreach (Equipment item in items.Values
                .OrderByDescending(item => checkouts[item.EquipmentId].Count())
                .ThenBy(item => item.AssetTag))
            {
                int timesBorrowed = checkouts[item.EquipmentId].Count();
                if (timesBorrowed == 0 && item.Status == EquipmentStatus.Retired) continue;

                int unitDays = checkouts[item.EquipmentId].Sum(checkout =>
                    checkout.Item.Quantity * CountDays(checkout, firstDay, lastDay));

                // 2 units in 10 days can be borrowed for 20 unit-days. Never more than 100%: an item
                // that is returned and borrowed again on one day counts that day twice.
                decimal possibleDays = Math.Max(1, item.QuantityOnHand) * daysInPeriod;
                rows.Add(new object[]
                {
                    rows.Count + 1, item.AssetTag, item.Name, item.Category.Name, item.QuantityOnHand,
                    timesBorrowed, unitDays, Math.Min(100m, Math.Round(unitDays * 100m / possibleDays, 2))
                });
            }

            return rows;
        }

        /// <summary>The days of a checkout that fall in the period. The first and last day both count.</summary>
        private static int CountDays(Checkout checkout, DateTime firstDay, DateTime lastDay)
        {
            DateTime start = checkout.CheckoutDate.Date;
            DateTime end = (checkout.ReturnedDate ?? AppClock.Now).Date;
            if (start < firstDay) start = firstDay;
            if (end > lastDay) end = lastDay;
            return (end - start).Days + 1;
        }

        protected override string Summarize(List<object[]> rows)
        {
            int total = rows.Sum(row => (int)row[5]);
            return rows.Count + " items  |  Borrowed " + total + " times" +
                (total == 0 ? string.Empty : "  |  Most borrowed: " + rows[0][1] + " " + rows[0][2]);
        }
    }
}
