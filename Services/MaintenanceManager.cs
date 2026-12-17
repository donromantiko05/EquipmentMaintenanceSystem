using System;
using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: SOLID - S: rules sa maintenance ra. Admin ug Staff maka-report; Admin ra ang maka-usab sa status.
    /// <summary>
    /// Business rules for maintenance. Admin and Staff report problems and view work orders.
    /// Only the Admin schedules, starts, completes and cancels them.
    /// </summary>
    public class MaintenanceManager
    {
        private readonly MaintenanceRepository maintenanceRepository;
        private readonly EquipmentRepository equipmentRepository;
        private readonly BookingRepository bookingRepository;
        private readonly ReturnRepository returnRepository;

        public MaintenanceManager(MaintenanceRepository maintenanceRepository,
            EquipmentRepository equipmentRepository, BookingRepository bookingRepository,
            ReturnRepository returnRepository)
        {
            this.maintenanceRepository = maintenanceRepository;
            this.equipmentRepository = equipmentRepository;
            this.bookingRepository = bookingRepository;
            this.returnRepository = returnRepository;
        }

        public List<MaintenanceRequest> GetRequests(User actor)
        {
            RequireAccess(actor);
            return maintenanceRepository.GetAll();
        }

        /// <summary>The completed repairs of one item.</summary>
        public List<MaintenanceRequest> GetServiceHistory(User actor, int equipmentId)
        {
            RequireAccess(actor);
            return maintenanceRepository.GetServiceHistory(equipmentId);
        }

        public List<string> GetAssignees(User actor)
        {
            RequireAccess(actor);
            return maintenanceRepository.GetAssignees();
        }

        /// <summary>The items that can be reported: everything that is not lost or retired.</summary>
        public List<Equipment> GetEquipment(User actor)
        {
            RequireAccess(actor);
            return equipmentRepository.Search(string.Empty, null, null, null).FindAll(item =>
                item.Status != EquipmentStatus.Lost && item.Status != EquipmentStatus.Retired);
        }

        /// <summary>
        /// Admin and Staff: reports a problem. The units cannot be booked until the work order is
        /// completed or cancelled. Returns the new RequestId.
        /// </summary>
        public int Create(User actor, int equipmentId, int quantity, string issueDescription)
        {
            RequireAccess(actor);
            string issue = CheckText(issueDescription, "Issue description", 500);

            // Read the equipment before counting. If someone changes it in between,
            // its RowVersion changes and the save below is refused.
            Equipment equipment = equipmentRepository.GetById(equipmentId);
            if (equipment == null)
            {
                throw new BusinessRuleException("Choose the equipment.");
            }

            BookedUnits before = bookingRepository.GetBookedNow(equipmentId);
            int unitsHere = equipment.QuantityOnHand - before.CheckedOut - before.OutOfService;
            if (quantity < 1)
            {
                throw new BusinessRuleException("The quantity must be at least 1.");
            }

            if (quantity > unitsHere)
            {
                throw new BusinessRuleException("Units of " + equipment.AssetTag + " that can be sent to maintenance: " +
                    Math.Max(0, unitsHere) + ". The others are checked out or already have an open issue.");
            }

            MaintenanceRequest request = MaintenanceRequest.CreateNew(equipment, quantity, issue, actor);
            equipment.SendToMaintenance(quantity, "Problem reported", new BookedUnits(before.CheckedOut,
                before.Reserved, before.OutOfService + quantity), actor);
            return maintenanceRepository.Add(request, equipment, actor.UserId);
        }

        /// <summary>Admin: sets the technician or vendor and the date.</summary>
        public void Schedule(User actor, int requestId, string assignedTo, DateTime date)
        {
            RequireManage(actor);
            string name = CheckText(assignedTo, "Technician / Vendor", 100);
            MaintenanceRequest request = GetExisting(requestId);
            MaintenanceStatus oldStatus = request.Status;

            request.Schedule(name, date);
            maintenanceRepository.SaveStatus(request, oldStatus,
                "Scheduled for " + date.ToString("MMM dd, yyyy") + " with " + name, null, null, actor.UserId);
        }

        /// <summary>Admin: the repair has started.</summary>
        public void Start(User actor, int requestId, DateTime date)
        {
            RequireManage(actor);
            MaintenanceRequest request = GetExisting(requestId);
            MaintenanceStatus oldStatus = request.Status;

            request.Start(date);
            maintenanceRepository.SaveStatus(request, oldStatus, "Work started", null, null, actor.UserId);
        }

        // BISAYA: FLOW SA PAG-REPAIR: Reported -> Scheduled -> In Progress -> Completed.
        //   Pagkahuman: masulbad ang damage report (kung naa), ug ang item mobalik sa serbisyo o i-write off.
        /// <summary>
        /// Admin: finishes the repair. The units go back in service or are written off, and the
        /// damage report that started it, if any, is resolved at the same time.
        /// </summary>
        /// <param name="charge">What the borrower owes. Only used when there is a damage report.</param>
        public void Complete(User actor, int requestId, MaintenanceRecord record, decimal charge)
        {
            RequireManage(actor);
            string work = CheckText(record.WorkPerformed, "Work performed", 300);
            MaintenanceRequest request = GetExisting(requestId);
            MaintenanceStatus oldStatus = request.Status;

            request.Complete(new MaintenanceRecord(record.CompletedOn, work, record.Cost, record.Outcome,
                record.ConditionAfter));

            DamageReport damageReport = null;
            if (request.DamageReportId.HasValue)
            {
                damageReport = returnRepository.GetDamageReport(request.DamageReportId.Value);
                damageReport.Resolve(record.Outcome, charge, work);
            }

            Equipment equipment = equipmentRepository.GetById(request.EquipmentId);
            equipment.EndMaintenance(request, GetBookedWithout(request), actor);
            maintenanceRepository.SaveStatus(request, oldStatus, work, equipment, damageReport, actor.UserId);
        }

        /// <summary>
        /// Admin: stops a work order. If it came from a damaged return, the damage report stays open,
        /// so the item stays unavailable until the Admin resolves that report.
        /// </summary>
        public void Cancel(User actor, int requestId, string reason)
        {
            RequireManage(actor);
            string checkedReason = CheckText(reason, "Reason", 300);
            MaintenanceRequest request = GetExisting(requestId);
            MaintenanceStatus oldStatus = request.Status;
            request.Cancel(checkedReason);

            Equipment equipment = null;
            if (!request.DamageReportId.HasValue)
            {
                equipment = equipmentRepository.GetById(request.EquipmentId);
                equipment.EndMaintenance(request, GetBookedWithout(request), actor);
            }

            maintenanceRepository.SaveStatus(request, oldStatus, checkedReason, equipment, null, actor.UserId);
        }

        /// <summary>The units in use once this work order is finished.</summary>
        private BookedUnits GetBookedWithout(MaintenanceRequest request)
        {
            BookedUnits now = bookingRepository.GetBookedNow(request.EquipmentId);
            return new BookedUnits(now.CheckedOut, now.Reserved, now.OutOfService - request.Quantity);
        }

        private MaintenanceRequest GetExisting(int requestId)
        {
            MaintenanceRequest request = maintenanceRepository.GetById(requestId);
            if (request == null)
            {
                throw new BusinessRuleException("That work order was not found.");
            }

            return request;
        }

        private static string CheckText(string text, string fieldName, int maxLength)
        {
            string trimmed = (text ?? string.Empty).Trim();
            UserManager.RequireText(trimmed, fieldName, maxLength);
            return trimmed;
        }

        private static void RequireAccess(User actor)
        {
            if (actor == null || !actor.CanAccess(AppModule.Maintenance))
            {
                throw new BusinessRuleException("Your account is not allowed to do this.");
            }
        }

        private static void RequireManage(User actor)
        {
            if (actor == null || !actor.CanManageMaintenance)
            {
                throw new BusinessRuleException("Your account is not allowed to do this.");
            }
        }
    }
}
