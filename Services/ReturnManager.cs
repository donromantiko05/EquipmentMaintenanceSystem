using System;
using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: SOLID - S: rules sa pag-uli ra (late, penalty, kondisyon, damage report).
    /// <summary>
    /// Business rules for returns. Admin and Staff record returns and reminders.
    /// Only the Admin resolves damage reports and changes the penalty rule.
    /// </summary>
    public class ReturnManager
    {
        private readonly ReturnRepository returnRepository;
        private readonly CheckoutRepository checkoutRepository;
        private readonly EquipmentRepository equipmentRepository;
        private readonly BookingRepository bookingRepository;

        public ReturnManager(ReturnRepository returnRepository, CheckoutRepository checkoutRepository,
            EquipmentRepository equipmentRepository, BookingRepository bookingRepository)
        {
            this.returnRepository = returnRepository;
            this.checkoutRepository = checkoutRepository;
            this.equipmentRepository = equipmentRepository;
            this.bookingRepository = bookingRepository;
        }

        /// <summary>Late days count by date: returning later on the due date itself is not late.</summary>
        public static int CountOverdueDays(DateTime dueDate, DateTime returnDate)
        {
            return Math.Max(0, (returnDate.Date - dueDate.Date).Days);
        }

        /// <summary>Admin and Staff: the checkouts that are still out, earliest due date first.</summary>
        public List<Checkout> GetActiveCheckouts(User actor)
        {
            RequireProcess(actor);
            return checkoutRepository.GetAll(null).FindAll(checkout => checkout.Status == CheckoutStatus.Active);
        }

        /// <summary>Admin and Staff: the checklist of things that belong with the item.</summary>
        public List<string> GetAccessories(User actor, int equipmentId)
        {
            RequireProcess(actor);
            return equipmentRepository.GetAccessories(equipmentId);
        }

        public DailyPenaltyPolicy GetPenaltyRule(User actor)
        {
            RequireProcess(actor);
            return returnRepository.GetPenaltyRule();
        }

        /// <summary>Admin: changes the rule for returns from now on. Old penalties stay the same.</summary>
        public void SetPenaltyRule(User actor, decimal ratePerDay, int graceDays)
        {
            RequireReview(actor);
            returnRepository.AddPenaltyRule(new DailyPenaltyPolicy(ratePerDay, graceDays), actor.UserId);
        }

        // BISAYA: FLOW SA RETURN: susihon ang petsa ug kondisyon -> kwentahon ang late ug penalty ->
        //   i-update ang equipment -> maghimo og work order kung damaged -> i-save tanan sa usa ka
        //   transaction.
        /// <summary>
        /// Admin and Staff: closes a checkout. Works out the late days and penalty, compares the
        /// condition, opens a damage report if there is a problem and updates the equipment.
        /// </summary>
        public ReturnRecord Complete(User actor, ReturnDetails details)
        {
            RequireProcess(actor);

            Checkout checkout = GetActive(details.CheckoutId);
            CheckDate(details, checkout);
            string notes = CheckIssue(details, checkout);

            // Read the equipment before counting. If someone changes it in between,
            // its RowVersion changes and the save below is refused.
            Equipment equipment = equipmentRepository.GetById(checkout.Item.EquipmentId);
            BookedUnits before = bookingRepository.GetBookedNow(equipment.EquipmentId);

            DamageReport damageReport = null;
            if (details.IssueType.HasValue)
            {
                damageReport = new DamageReport(0, equipment.EquipmentId, equipment.AssetTag, equipment.Name,
                    checkout.BorrowerName, details.ReturnDate, details.IssueType.Value, details.IssueQuantity,
                    notes, details.PhotoPath, null, 0, null);
            }

            int overdueDays = CountOverdueDays(checkout.DueDate, details.ReturnDate);
            // BISAYA: SOLID - O ug D: interface ang tipo sa variable, dili DailyPenaltyPolicy.
            //   Bisan unsang bag-ong rule sa penalty, dili na usbon ang pagkwenta sa ubos.
            IPenaltyPolicy penaltyPolicy = returnRepository.GetPenaltyRule();
            ReturnRecord record = new ReturnRecord(checkout, details.ReturnDate, overdueDays,
                penaltyPolicy.Calculate(overdueDays), actor.UserId,
                new ConditionReport(checkout.Item, details.Condition, details.MissingAccessories), damageReport);

            BookedUnits after = new BookedUnits(before.CheckedOut - checkout.Item.Quantity, before.Reserved,
                before.OutOfService + (damageReport == null ? 0 : damageReport.Quantity));
            equipment.CheckIn(record, after, actor);

            // BISAYA: Kung damaged, awtomatiko nga maghimo og work order. Kung nawala o kulang ang parte, dili.
            // A damaged item needs a repair. Missing parts and losses are settled in the damage report.
            MaintenanceRequest maintenanceRequest = damageReport != null && damageReport.IssueType == IssueType.Damaged
                ? MaintenanceRequest.CreateNew(equipment, damageReport.Quantity, notes, actor)
                : null;

            returnRepository.Add(record, equipment, maintenanceRequest);
            return record;
        }

        /// <summary>Admin and Staff: problems found at returns.</summary>
        public List<DamageReport> GetDamageReports(User actor, bool includeResolved)
        {
            RequireProcess(actor);
            return returnRepository.GetDamageReports(includeResolved);
        }

        /// <summary>
        /// Admin: ends a damage report. The units go back in service in the given condition,
        /// or they are written off. The charge is only recorded.
        /// </summary>
        public void Resolve(User actor, int damageReportId, IssueOutcome outcome, EquipmentCondition condition,
            decimal charge, string notes)
        {
            RequireReview(actor);
            string checkedNotes = CheckText(notes, "Resolution notes", 300);

            DamageReport report = returnRepository.GetDamageReport(damageReportId);
            if (report == null)
            {
                throw new BusinessRuleException("That report was not found.");
            }

            if (outcome == IssueOutcome.BackInService && condition == EquipmentCondition.Damaged)
            {
                throw new BusinessRuleException("A damaged item cannot go back in service. Choose its new condition.");
            }

            if (report.OpenWorkOrderId.HasValue)
            {
                throw new BusinessRuleException(
                    "This item is being repaired. Complete or cancel its work order in Maintenance first.");
            }

            report.Resolve(outcome, charge, checkedNotes);

            Equipment equipment = equipmentRepository.GetById(report.EquipmentId);
            BookedUnits before = bookingRepository.GetBookedNow(equipment.EquipmentId);
            BookedUnits after = new BookedUnits(before.CheckedOut, before.Reserved,
                before.OutOfService - report.Quantity);
            equipment.ResolveIssue(report.Quantity, outcome, condition, checkedNotes, after, actor);

            returnRepository.SaveResolution(report, equipment, actor.UserId);
        }

        /// <summary>Admin and Staff: notes that the borrower was reminded about a late item.</summary>
        public void AddReminder(User actor, int checkoutId, string notes)
        {
            RequireProcess(actor);
            string checkedNotes = CheckText(notes, "Reason", 300);
            if (!GetActive(checkoutId).IsOverdue)
            {
                throw new BusinessRuleException("This checkout is not overdue.");
            }

            returnRepository.AddReminder(checkoutId, checkedNotes, actor.UserId);
        }

        public List<DateTime> GetReminderDates(User actor, int checkoutId)
        {
            RequireProcess(actor);
            return returnRepository.GetReminderDates(checkoutId);
        }

        private Checkout GetActive(int checkoutId)
        {
            Checkout checkout = checkoutRepository.GetById(checkoutId);
            if (checkout == null)
            {
                throw new BusinessRuleException("Choose a checkout.");
            }

            if (checkout.Status != CheckoutStatus.Active)
            {
                throw new BusinessRuleException("This checkout was already returned.");
            }

            return checkout;
        }

        private static void CheckDate(ReturnDetails details, Checkout checkout)
        {
            if (details.ReturnDate > AppClock.Now)
            {
                throw new BusinessRuleException("The return date cannot be in the future.");
            }

            // The screen has no seconds, so allow the same minute as the checkout.
            if (details.ReturnDate.AddMinutes(1) <= checkout.CheckoutDate)
            {
                throw new BusinessRuleException("The return date cannot be before the checkout date.");
            }
        }

        /// <summary>Checks that the condition, the checklist and the issue agree. Returns the trimmed notes.</summary>
        private static string CheckIssue(ReturnDetails details, Checkout checkout)
        {
            int quantity = checkout.Item.Quantity;
            bool allLost = details.IssueType == IssueType.Lost && details.IssueQuantity == quantity;

            if (allLost)
            {
                details.Condition = null;
            }
            else if (!details.Condition.HasValue)
            {
                throw new BusinessRuleException("Choose the returned condition.");
            }

            if (!details.IssueType.HasValue)
            {
                if (details.Condition == EquipmentCondition.Damaged)
                {
                    throw new BusinessRuleException("The item is damaged, so choose an issue type and describe it.");
                }

                if (details.MissingAccessories.Count > 0)
                {
                    throw new BusinessRuleException("Not returned: " + string.Join(", ", details.MissingAccessories) +
                        ". Tick them if they are here, or choose an issue type and describe it.");
                }

                return null;
            }

            if (details.IssueQuantity < 1 || details.IssueQuantity > quantity)
            {
                throw new BusinessRuleException("The units with the issue must be from 1 to " + quantity + ".");
            }

            return CheckText(details.IssueNotes, "Issue notes", 500);
        }

        private static string CheckText(string text, string fieldName, int maxLength)
        {
            string trimmed = (text ?? string.Empty).Trim();
            UserManager.RequireText(trimmed, fieldName, maxLength);
            return trimmed;
        }

        private static void RequireProcess(User actor)
        {
            if (actor == null || !actor.CanProcessCheckouts)
            {
                throw new BusinessRuleException("Your account is not allowed to do this.");
            }
        }

        private static void RequireReview(User actor)
        {
            if (actor == null || !actor.CanReviewIssues)
            {
                throw new BusinessRuleException("Your account is not allowed to do this.");
            }
        }
    }
}
