using System;
using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: Ang work order. Relasyon: naay usa ka MaintenanceRecord kung nahuman na ang repair.
    /// <summary>
    /// A work order. It moves Reported, Scheduled, In Progress, Completed, one step at a time,
    /// and can be cancelled before it is completed.
    /// </summary>
    public class MaintenanceRequest
    {
        public MaintenanceRequest(int requestId, int equipmentId, string assetTag, string equipmentName,
            int? damageReportId, int quantity, string issueDescription, MaintenanceStatus status,
            string assignedTo, DateTime? scheduledDate, DateTime? startedOn, string reportedByName,
            DateTime reportedAt, MaintenanceRecord record, string cancelReason)
        {
            RequestId = requestId;
            EquipmentId = equipmentId;
            AssetTag = assetTag;
            EquipmentName = equipmentName;
            DamageReportId = damageReportId;
            Quantity = quantity;
            IssueDescription = issueDescription;
            Status = status;
            AssignedTo = assignedTo;
            ScheduledDate = scheduledDate;
            StartedOn = startedOn;
            ReportedByName = reportedByName;
            ReportedAt = reportedAt;
            Record = record;
            CancelReason = cancelReason;
        }

        /// <summary>Makes a new request, with the status Reported.</summary>
        public static MaintenanceRequest CreateNew(Equipment equipment, int quantity, string issueDescription,
            User reportedBy)
        {
            return new MaintenanceRequest(0, equipment.EquipmentId, equipment.AssetTag, equipment.Name, null,
                quantity, issueDescription, MaintenanceStatus.Reported, null, null, null,
                reportedBy.FullName, AppClock.Now, null, null);
        }

        public int RequestId { get; private set; }
        public int EquipmentId { get; private set; }
        public string AssetTag { get; private set; }
        public string EquipmentName { get; private set; }

        /// <summary>The damage report of a return, or null when the problem was reported directly.</summary>
        public int? DamageReportId { get; private set; }

        public int Quantity { get; private set; }
        public string IssueDescription { get; private set; }
        public MaintenanceStatus Status { get; private set; }

        /// <summary>The technician or vendor. Null until it is scheduled.</summary>
        public string AssignedTo { get; private set; }

        public DateTime? ScheduledDate { get; private set; }
        public DateTime? StartedOn { get; private set; }
        public string ReportedByName { get; private set; }
        public DateTime ReportedAt { get; private set; }

        /// <summary>The work that was done. Null until it is completed.</summary>
        public MaintenanceRecord Record { get; private set; }

        public string CancelReason { get; private set; }

        public string WorkOrderNumber
        {
            get { return "WO-" + RequestId.ToString("D6"); }
        }

        /// <summary>While this is true, the units cannot be booked.</summary>
        public bool IsOpen
        {
            get { return Status != MaintenanceStatus.Completed && Status != MaintenanceStatus.Cancelled; }
        }

        // BISAYA: Usa ra ka lakang kada usab. Dili pwede molukso, ehemplo Reported diretso sa Completed.
        /// <summary>The statuses this request can move to now.</summary>
        public List<MaintenanceStatus> GetNextStatuses()
        {
            List<MaintenanceStatus> next = new List<MaintenanceStatus>();
            if (IsOpen)
            {
                // The enum is in the order of the steps, so the next step is one higher.
                next.Add(Status + 1);
                next.Add(MaintenanceStatus.Cancelled);
            }

            return next;
        }

        /// <summary>Sets who does the work and when. A scheduled request can be scheduled again.</summary>
        public void Schedule(string assignedTo, DateTime date)
        {
            if (Status != MaintenanceStatus.Scheduled)
            {
                RequireNext(MaintenanceStatus.Scheduled);
            }

            if (date.Date < AppClock.Today)
            {
                throw new BusinessRuleException("The scheduled date cannot be in the past.");
            }

            AssignedTo = assignedTo;
            ScheduledDate = date.Date;
            Status = MaintenanceStatus.Scheduled;
        }

        public void Start(DateTime date)
        {
            RequireNext(MaintenanceStatus.InProgress);
            RequireDate(date, ReportedAt, "The start date", "the day it was reported");
            StartedOn = date.Date;
            Status = MaintenanceStatus.InProgress;
        }

        public void Complete(MaintenanceRecord record)
        {
            RequireNext(MaintenanceStatus.Completed);
            RequireDate(record.CompletedOn, StartedOn.Value, "The completion date", "the start date");
            Record = record;
            Status = MaintenanceStatus.Completed;
        }

        public void Cancel(string reason)
        {
            RequireNext(MaintenanceStatus.Cancelled);
            CancelReason = reason;
            Status = MaintenanceStatus.Cancelled;
        }

        private void RequireNext(MaintenanceStatus newStatus)
        {
            if (!GetNextStatuses().Contains(newStatus))
            {
                throw new BusinessRuleException("A work order that is " + EnumText.ToDisplay(Status) +
                    " cannot become " + EnumText.ToDisplay(newStatus) + ".");
            }
        }

        private static void RequireDate(DateTime date, DateTime earliest, string name, string earliestName)
        {
            if (date.Date > AppClock.Today)
            {
                throw new BusinessRuleException(name + " cannot be in the future.");
            }

            if (date.Date < earliest.Date)
            {
                throw new BusinessRuleException(name + " cannot be before " + earliestName + ".");
            }
        }
    }
}
