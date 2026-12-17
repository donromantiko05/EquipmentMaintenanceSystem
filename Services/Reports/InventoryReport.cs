using System;
using System.Collections.Generic;
using System.Linq;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: Anak sa ReportBase. Ipakita niini ang gidaghanon sa items kada category ug location.
    /// <summary>The equipment by category and location, with how many items have each status now.</summary>
    public class InventoryReport : ReportBase
    {
        public InventoryReport(EquipmentRepository equipmentRepository)
            : base(equipmentRepository)
        {
        }

        public override string Title
        {
            get { return "Inventory Summary"; }
        }

        public override bool UsesDates
        {
            get { return false; }
        }

        public override List<string> StatusOptions
        {
            get { return GetNames(typeof(EquipmentStatus)); }
        }

        protected override List<ReportColumn> Columns
        {
            get
            {
                return new List<ReportColumn>
                {
                    new ReportColumn("Category", 165),
                    new ReportColumn("Location", 150),
                    new ReportColumn("Items", 55, true),
                    new ReportColumn("Units", 55, true),
                    new ReportColumn("Available", 75, true),
                    new ReportColumn("Reserved", 75, true),
                    new ReportColumn("Checked Out", 75, true),
                    new ReportColumn("In Maint.", 70, true),
                    new ReportColumn("Lost / Retired", 75, true),
                    new ReportColumn("Total Value", 100, true)
                };
            }
        }

        protected override List<object[]> BuildRows(ReportFilter filter, Dictionary<int, Equipment> items)
        {
            return items.Values
                .Where(item => filter.Status == null || EnumText.ToDisplay(item.Status) == filter.Status)
                .GroupBy(item => new { Category = item.Category.Name, Location = item.Location.Name })
                .OrderBy(group => group.Key.Category)
                .ThenBy(group => group.Key.Location)
                .Select(group => new object[]
                {
                    group.Key.Category,
                    group.Key.Location,
                    group.Count(),
                    group.Sum(item => item.QuantityOnHand),
                    group.Count(item => item.Status == EquipmentStatus.Available),
                    group.Count(item => item.Status == EquipmentStatus.Reserved),
                    group.Count(item => item.Status == EquipmentStatus.CheckedOut),
                    group.Count(item => item.Status == EquipmentStatus.UnderMaintenance),
                    group.Count(item => item.Status == EquipmentStatus.Lost || item.Status == EquipmentStatus.Retired),
                    group.Sum(item => item.Cost * item.QuantityOnHand)
                })
                .ToList();
        }

        protected override string Summarize(List<object[]> rows)
        {
            return rows.Sum(row => (int)row[2]) + " items  |  " + rows.Sum(row => (int)row[3]) +
                " units  |  Total value " + ReportResult.Format(rows.Sum(row => (decimal)row[9]));
        }
    }
}
