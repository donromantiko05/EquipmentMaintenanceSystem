using System;
using System.Collections.Generic;
using System.Linq;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: Anak sa ReportBase. Ipakita niini ang mga repair ug pila ang nagasto.
    /// <summary>The maintenance schedule, the repair history and what the repairs cost.</summary>
    public class MaintenanceReport : ReportBase
    {
        private readonly MaintenanceRepository maintenanceRepository;

        public MaintenanceReport(EquipmentRepository equipmentRepository,
            MaintenanceRepository maintenanceRepository)
            : base(equipmentRepository)
        {
            this.maintenanceRepository = maintenanceRepository;
        }

        public override string Title
        {
            get { return "Maintenance & Costs"; }
        }

        public override List<string> StatusOptions
        {
            get { return GetNames(typeof(MaintenanceStatus)); }
        }

        protected override List<ReportColumn> Columns
        {
            get
            {
                return new List<ReportColumn>
                {
                    new ReportColumn("WO #", 100),
                    new ReportColumn("Equipment", 230),
                    new ReportColumn("Issue", 140),
                    new ReportColumn("Technician / Vendor", 130),
                    new ReportColumn("Scheduled", 105),
                    new ReportColumn("Completed", 105),
                    new ReportColumn("Work Performed", 140),
                    new ReportColumn("Status", 95),
                    new ReportColumn("Cost", 90, true)
                };
            }
        }

        protected override List<object[]> BuildRows(ReportFilter filter, Dictionary<int, Equipment> items)
        {
            return maintenanceRepository.GetAll()
                .Where(request => items.ContainsKey(request.EquipmentId)
                    && IsInPeriod(filter, GetDate(request), GetDate(request))
                    && (filter.Status == null || EnumText.ToDisplay(request.Status) == filter.Status))
                .OrderBy(GetDate)
                .Select(request => new object[]
                {
                    request.WorkOrderNumber, request.AssetTag + " " + request.EquipmentName,
                    request.IssueDescription, request.AssignedTo, request.ScheduledDate,
                    request.Record == null ? (DateTime?)null : request.Record.CompletedOn,
                    request.Record == null ? null : request.Record.WorkPerformed,
                    EnumText.ToDisplay(request.Status),
                    request.Record == null ? 0m : request.Record.Cost
                })
                .ToList();
        }

        /// <summary>The date used for the period: completed, or else scheduled, or else reported.</summary>
        private static DateTime GetDate(MaintenanceRequest request)
        {
            return request.Record != null
                ? request.Record.CompletedOn
                : request.ScheduledDate ?? request.ReportedAt;
        }

        protected override string Summarize(List<object[]> rows)
        {
            return rows.Count + " work orders  |  " + rows.Count(row => row[5] != null) +
                " completed  |  Total cost " + ReportResult.Format(rows.Sum(row => (decimal)row[8]));
        }
    }
}
