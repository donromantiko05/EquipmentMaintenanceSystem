using System;
using System.Collections.Generic;
using System.Linq;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    /// <summary>Gives the reports to Admin and Staff, and the dashboard to everyone.</summary>
    public class ReportManager
    {
        /// <summary>Scheduled maintenance is shown this many days before its date.</summary>
        private const int MaintenanceAlertDays = 7;

        private readonly EquipmentRepository equipmentRepository;
        private readonly CheckoutRepository checkoutRepository;
        private readonly ReservationRepository reservationRepository;
        private readonly ReturnRepository returnRepository;
        private readonly MaintenanceRepository maintenanceRepository;
        private readonly BorrowerRepository borrowerRepository;
        private readonly BorrowerRequestRepository requestRepository;
        private readonly List<ReportBase> reports;

        public ReportManager(EquipmentRepository equipmentRepository, CheckoutRepository checkoutRepository,
            ReservationRepository reservationRepository, ReturnRepository returnRepository,
            MaintenanceRepository maintenanceRepository, BorrowerRepository borrowerRepository,
            BorrowerRequestRepository requestRepository)
        {
            this.equipmentRepository = equipmentRepository;
            this.checkoutRepository = checkoutRepository;
            this.reservationRepository = reservationRepository;
            this.returnRepository = returnRepository;
            this.maintenanceRepository = maintenanceRepository;
            this.borrowerRepository = borrowerRepository;
            this.requestRepository = requestRepository;

            // BISAYA: SOLID - L: List<ReportBase> ni, pero ang sulod kay mga anak. Pareho ra sila og gamit.
            //   SOLID - O: para sa bag-ong report, usa ra ka linya ang idugang diri.
            // To add a report, write a class that inherits from ReportBase and add it here.
            reports = new List<ReportBase>
            {
                new InventoryReport(equipmentRepository),
                new CheckoutReport(equipmentRepository, checkoutRepository, reservationRepository),
                new UtilizationReport(equipmentRepository, checkoutRepository),
                new MaintenanceReport(equipmentRepository, maintenanceRepository)
            };
        }

        public List<ReportBase> GetReports(User actor)
        {
            RequireReports(actor);
            return reports;
        }

        public ReportResult Generate(User actor, ReportBase report, ReportFilter filter)
        {
            RequireReports(actor);
            return report.Generate(filter);
        }

        /// <summary>Admin and Staff see everything. A borrower sees only their own checkouts and requests.</summary>
        public DashboardSummary GetDashboard(User actor)
        {
            if (actor == null || !actor.CanAccess(AppModule.Dashboard))
            {
                throw new BusinessRuleException("Your account is not allowed to do this.");
            }

            Borrower self = actor as Borrower;
            int? borrowerId = self == null ? (int?)null : self.BorrowerId;

            List<Equipment> items = equipmentRepository.Search(string.Empty, null, null, null)
                .FindAll(item => item.Status != EquipmentStatus.Retired);
            List<Checkout> active = checkoutRepository.GetAll(borrowerId)
                .FindAll(checkout => checkout.Status == CheckoutStatus.Active);

            DashboardSummary summary = new DashboardSummary
            {
                TotalItems = items.Count,
                AvailableItems = items.Count(item => item.Status == EquipmentStatus.Available),
                ItemsInMaintenance = items.Count(item => item.Status == EquipmentStatus.UnderMaintenance),
                UnitsCheckedOut = active.Sum(checkout => checkout.Item.Quantity),
                DueToday = active.Count(IsDueToday),
                OverdueCheckouts = active.Count(checkout => checkout.IsOverdue),
                Alerts = new List<DashboardAlert>()
            };

            AddCheckoutAlerts(summary, active);
            AddReservationAlerts(summary, reservationRepository.GetAll(borrowerId, false), self != null);
            AddRequestAlerts(summary, actor, self);
            if (self == null)
            {
                AddRepairAlerts(summary);
            }

            summary.Alerts = summary.Alerts
                .OrderBy(alert => alert.Type)
                .ThenBy(alert => alert.Date ?? DateTime.MaxValue)
                .ToList();
            return summary;
        }

        private static bool IsDueToday(Checkout checkout)
        {
            return checkout.DueDate.Date == AppClock.Today;
        }

        private static void AddCheckoutAlerts(DashboardSummary summary, List<Checkout> active)
        {
            foreach (Checkout checkout in active)
            {
                string details = checkout.Item.AssetTag + " " + checkout.Item.EquipmentName + " - " +
                    checkout.BorrowerName;
                if (checkout.IsOverdue)
                {
                    summary.Alerts.Add(new DashboardAlert(AlertType.Overdue, details + " (" +
                        checkout.OverdueDays + (checkout.OverdueDays == 1 ? " day late)" : " days late)"),
                        checkout.DueDate));
                }
                else if (IsDueToday(checkout))
                {
                    summary.Alerts.Add(new DashboardAlert(AlertType.DueToday, details, checkout.DueDate));
                }
            }
        }

        /// <summary>Pending reservations, and approved ones that can be picked up today.</summary>
        private static void AddReservationAlerts(DashboardSummary summary, List<Reservation> reservations,
            bool isBorrower)
        {
            foreach (Reservation reservation in reservations)
            {
                string details = "Reservation " + reservation.ReservationId + ": " + reservation.Quantity + " x " +
                    reservation.AssetTag + " " + reservation.EquipmentName +
                    (isBorrower ? string.Empty : " for " + reservation.BorrowerName);

                if (reservation.Status == ReservationStatus.Pending)
                {
                    summary.PendingRequests++;
                    summary.Alerts.Add(new DashboardAlert(AlertType.PendingRequest, details, reservation.PickupDate));
                }
                else if (reservation.PickupDate.Date <= AppClock.Today && reservation.ReturnDate > AppClock.Now)
                {
                    summary.Alerts.Add(new DashboardAlert(AlertType.Pickup, details, reservation.PickupDate));
                }
            }
        }

        /// <summary>Messages from borrowers and new accounts. Only the Admin can answer these.</summary>
        private void AddRequestAlerts(DashboardSummary summary, User actor, Borrower self)
        {
            if (self != null)
            {
                AddRequests(summary, requestRepository.GetByBorrower(self.BorrowerId)
                    .FindAll(request => request.Status == RequestStatus.Pending));
                return;
            }

            if (actor.CanRespondToRequests)
            {
                AddRequests(summary, requestRepository.GetAll(RequestStatus.Pending));
            }

            if (actor.CanApproveBorrowers)
            {
                foreach (Borrower borrower in borrowerRepository.Search(string.Empty, BorrowerStatus.Pending))
                {
                    summary.PendingRequests++;
                    summary.Alerts.Add(new DashboardAlert(AlertType.PendingRequest,
                        "New account: " + borrower.DisplayName, null));
                }
            }
        }

        private static void AddRequests(DashboardSummary summary, List<BorrowerRequest> requests)
        {
            foreach (BorrowerRequest request in requests)
            {
                summary.PendingRequests++;
                summary.Alerts.Add(new DashboardAlert(AlertType.PendingRequest,
                    "Request from " + request.BorrowerName + ": " + request.Subject, request.CreatedAt));
            }
        }

        /// <summary>Open damage reports that have no work order, new work orders, and scheduled ones.</summary>
        private void AddRepairAlerts(DashboardSummary summary)
        {
            foreach (DamageReport report in returnRepository.GetDamageReports(false))
            {
                if (report.OpenWorkOrderId.HasValue) continue;

                summary.Alerts.Add(new DashboardAlert(AlertType.OpenIssue, report.AssetTag + " " +
                    report.EquipmentName + " - " + EnumText.ToDisplay(report.IssueType) + ", " +
                    report.BorrowerName, report.ReportedOn));
            }

            foreach (MaintenanceRequest request in maintenanceRepository.GetAll().Where(request => request.IsOpen))
            {
                summary.OpenWorkOrders++;
                string details = request.WorkOrderNumber + ": " + request.AssetTag + " " + request.EquipmentName;

                if (request.Status == MaintenanceStatus.Reported)
                {
                    summary.Alerts.Add(new DashboardAlert(AlertType.Maintenance, details + " needs a schedule",
                        request.ReportedAt));
                }
                else if (request.Status == MaintenanceStatus.Scheduled
                    && request.ScheduledDate <= AppClock.Today.AddDays(MaintenanceAlertDays))
                {
                    summary.Alerts.Add(new DashboardAlert(AlertType.Maintenance, details + " with " +
                        request.AssignedTo, request.ScheduledDate));
                }
            }
        }

        private static void RequireReports(User actor)
        {
            if (actor == null || !actor.CanAccess(AppModule.Reports))
            {
                throw new BusinessRuleException("Your account is not allowed to do this.");
            }
        }
    }
}
