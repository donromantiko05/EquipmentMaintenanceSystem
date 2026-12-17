using System;
using System.Collections.Generic;
using System.Linq;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: Inheritance: ginikanan sa 4 ka report (Inventory, Checkout, Utilization, Maintenance).
    //   SOLID - O (Open/Closed): para sa bag-ong report, bag-ong class ra. Dili na usbon kini nga file.
    /// <summary>
    /// The steps every report shares: check the dates, find the items, build the rows, add a summary.
    /// Each report only fills in its own parts (Template Method pattern). A new report is a new
    /// class; nothing here has to change.
    /// </summary>
    public abstract class ReportBase
    {
        private readonly EquipmentRepository equipmentRepository;

        protected ReportBase(EquipmentRepository equipmentRepository)
        {
            this.equipmentRepository = equipmentRepository;
        }

        public abstract string Title { get; }

        /// <summary>False for a report that shows the situation now.</summary>
        public virtual bool UsesDates
        {
            get { return true; }
        }

        /// <summary>The choices of the Status filter. Empty when the report has none.</summary>
        public abstract List<string> StatusOptions { get; }

        protected abstract List<ReportColumn> Columns { get; }

        // BISAYA: Template Method: ang mga lakang naa diri ug pareho sa tanang report.
        //   Ang BuildRows() ug Summarize() ra ang lahi, ug ang anak nga class ang mosulat niana.
        public ReportResult Generate(ReportFilter filter)
        {
            if (UsesDates && filter.FromDate.Date > filter.ToDate.Date)
            {
                throw new BusinessRuleException("The From date cannot be after the To date.");
            }

            // The category and location filters work on the item, so they are the same in every report.
            Dictionary<int, Equipment> items = equipmentRepository
                .Search(string.Empty, filter.CategoryId, filter.LocationId, null)
                .ToDictionary(item => item.EquipmentId);

            List<object[]> rows = BuildRows(filter, items);
            string period = UsesDates
                ? ReportResult.Format(filter.FromDate) + " - " + ReportResult.Format(filter.ToDate)
                : "As of " + ReportResult.Format(AppClock.Today);
            return new ReportResult(Title, period + "  |  " + filter.Description, Columns, rows, Summarize(rows));
        }

        /// <param name="items">The items that match the category and location filters, by EquipmentId.</param>
        protected abstract List<object[]> BuildRows(ReportFilter filter, Dictionary<int, Equipment> items);

        protected abstract string Summarize(List<object[]> rows);

        /// <summary>True when the two periods share at least one day.</summary>
        protected static bool IsInPeriod(ReportFilter filter, DateTime start, DateTime end)
        {
            return start.Date <= filter.ToDate.Date && end.Date >= filter.FromDate.Date;
        }

        /// <summary>The names of an enum as the screens show them.</summary>
        protected static List<string> GetNames(Type enumType)
        {
            return Enum.GetValues(enumType).Cast<Enum>().Select(EnumText.ToDisplay).ToList();
        }
    }
}
