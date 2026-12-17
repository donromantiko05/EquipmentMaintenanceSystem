using System;
using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: OOP - Encapsulation: ang datos ug ang rules sa usa ka item naa ra sa usa ka class.
    //   Relasyon: ang Equipment naay EquipmentCategory, naay Location, ug daghan og EquipmentHistoryEntry.
    /// <summary>
    /// An item in the inventory. Location, condition, quantity and status have private setters:
    /// they only change through the methods below. Each method checks the rule and adds
    /// a history entry, so a change can never be saved without its history (encapsulation).
    /// </summary>
    public class Equipment
    {
        private readonly List<EquipmentHistoryEntry> newHistory = new List<EquipmentHistoryEntry>();

        public Equipment(int equipmentId, string assetTag, EquipmentDetails details, Location location,
            int quantityOnHand, EquipmentCondition condition, EquipmentStatus status, byte[] rowVersion)
        {
            EquipmentId = equipmentId;
            AssetTag = assetTag;
            Location = location;
            QuantityOnHand = quantityOnHand;
            Condition = condition;
            Status = status;
            RowVersion = rowVersion;
            SetDetails(details);
        }

        public int EquipmentId { get; private set; }

        /// <summary>The code on the item's label. It never changes after the item is added.</summary>
        public string AssetTag { get; private set; }

        public string Name { get; private set; }
        public string Description { get; private set; }
        public EquipmentCategory Category { get; private set; }
        public Location Location { get; private set; }
        public string Brand { get; private set; }
        public string Model { get; private set; }
        public string SerialNumber { get; private set; }
        public DateTime? PurchaseDate { get; private set; }
        public decimal Cost { get; private set; }
        public DateTime? WarrantyExpiry { get; private set; }
        public string PhotoPath { get; private set; }
        public int QuantityOnHand { get; private set; }
        public EquipmentCondition Condition { get; private set; }
        // BISAYA: "private set": ang Equipment ra ang maka-usab sa iyang status, pinaagi sa mga method sa ubos.
        public EquipmentStatus Status { get; private set; }

        /// <summary>
        /// False for lost, retired, damaged and under-maintenance items. Reserved and Checked Out are
        /// allowed here, because those items can still be booked for other dates.
        /// </summary>
        public bool IsBorrowable
        {
            get
            {
                return Status != EquipmentStatus.UnderMaintenance
                    && Status != EquipmentStatus.Lost
                    && Status != EquipmentStatus.Retired
                    && Condition != EquipmentCondition.Damaged;
            }
        }

        /// <summary>Changes on every save, so the repository notices if someone else saved first.</summary>
        public byte[] RowVersion { get; private set; }

        /// <summary>History made by the methods below that still has to be saved.</summary>
        public IEnumerable<EquipmentHistoryEntry> NewHistory
        {
            get { return newHistory; }
        }

        /// <summary>Builds a new Available item together with its Acquisition entry.</summary>
        public static Equipment Acquire(string assetTag, EquipmentDetails details, Location location,
            int quantity, EquipmentCondition condition, string reason, User recordedBy)
        {
            if (quantity < 1)
            {
                throw new BusinessRuleException("The quantity of a new item must be at least 1.");
            }

            CheckSerialQuantity(details.SerialNumber, quantity);

            Equipment equipment = new Equipment(0, assetTag, details, location, quantity, condition,
                EquipmentStatus.Available, null);
            equipment.AddHistory(EquipmentEventType.Acquisition, null, "Quantity " + quantity, reason,
                details.PurchaseDate ?? AppClock.Today, recordedBy);
            return equipment;
        }

        /// <summary>Changes the descriptive fields. These need no reason.</summary>
        public void UpdateDetails(EquipmentDetails details)
        {
            RequireNotRetired();
            CheckSerialQuantity(details.SerialNumber, QuantityOnHand);
            SetDetails(details);
        }

        /// <summary>Moves the item to another storage location.</summary>
        public void Transfer(Location newLocation, string reason, User recordedBy)
        {
            RequireNotRetired();
            if (newLocation.Id == Location.Id) return;

            AddHistory(EquipmentEventType.Transfer, Location.Name, newLocation.Name, reason,
                AppClock.Today, recordedBy);
            Location = newLocation;
        }

        public void ChangeCondition(EquipmentCondition newCondition, string reason, User recordedBy)
        {
            RequireNotRetired();
            if (newCondition == Condition) return;

            AddHistory(EquipmentEventType.ConditionChange, Condition.ToString(), newCondition.ToString(),
                reason, AppClock.Today, recordedBy);
            Condition = newCondition;
        }

        /// <summary>
        /// Adds, removes, corrects or writes off units.
        /// Writing off the last unit also retires the item, because nothing is left to use.
        /// Units that are checked out or reserved cannot be taken away.
        /// </summary>
        public void AdjustStock(StockAdjustmentType type, int quantity, DateTime date, string reason,
            User recordedBy, BookedUnits booked)
        {
            RequireNotRetired();

            int newQuantity = CalculateNewQuantity(type, quantity);
            if (newQuantity == QuantityOnHand)
            {
                throw new BusinessRuleException("The quantity is already " + QuantityOnHand + ".");
            }

            if (newQuantity < 0)
            {
                throw new BusinessRuleException("Only " + QuantityOnHand + " on hand, so " + quantity +
                    " cannot be taken away.");
            }

            if (newQuantity < QuantityOnHand)
            {
                RequireNotInMaintenance("reduced");
                if (newQuantity < booked.Total)
                {
                    throw new BusinessRuleException(booked.CheckedOut + " checked out and " + booked.Reserved +
                        " reserved and " + booked.OutOfService + " with an open issue, so the quantity cannot go below " + booked.Total + ".");
                }
            }

            CheckSerialQuantity(SerialNumber, newQuantity);

            EquipmentEventType eventType = type == StockAdjustmentType.WriteOff
                ? EquipmentEventType.WriteOff
                : EquipmentEventType.StockAdjustment;
            AddHistory(eventType, "Quantity " + QuantityOnHand, "Quantity " + newQuantity, reason, date, recordedBy);
            QuantityOnHand = newQuantity;

            if (type == StockAdjustmentType.WriteOff && newQuantity == 0)
            {
                ChangeStatus(EquipmentStatus.Retired, reason, date, recordedBy);
            }

            UpdateBookingStatus(booked, reason, recordedBy);
        }

        /// <summary>Takes the item out of use for good. The record and its history stay.</summary>
        public void Retire(string reason, User recordedBy, BookedUnits booked)
        {
            RequireNotRetired();
            RequireNotInMaintenance("retired");
            if (booked.Total > 0)
            {
                throw new BusinessRuleException(AssetTag + " cannot be retired now: " + booked.CheckedOut +
                    " checked out and " + booked.Reserved + " reserved and " +
                    booked.OutOfService + " with an open issue.");
            }

            ChangeStatus(EquipmentStatus.Retired, reason, AppClock.Today, recordedBy);
        }

        // BISAYA: Babagan ang item nga Lost, Retired, Damaged o Under Maintenance. Dili ni mahulam.
        /// <summary>Stops lost, retired, damaged or under-maintenance items from being borrowed.</summary>
        public void RequireBorrowable()
        {
            if (!IsBorrowable)
            {
                string problem = Condition == EquipmentCondition.Damaged && Status != EquipmentStatus.Retired
                    ? "Damaged"
                    : EnumText.ToDisplay(Status);
                throw new BusinessRuleException(AssetTag + " is " + problem + " and cannot be borrowed.");
            }
        }

        /// <summary>
        /// Records that units were handed to a borrower. For a single item the condition seen at
        /// checkout also becomes the item's condition; for many identical units it does not.
        /// </summary>
        public void CheckOut(Checkout checkout, User recordedBy)
        {
            RequireBorrowable();
            int quantity = checkout.Item.Quantity;

            AddHistory(EquipmentEventType.Checkout, "In storage",
                quantity + (quantity == 1 ? " unit" : " units") + " to " + checkout.BorrowerCode,
                "Due " + checkout.DueDate.ToString("MMM dd, yyyy h:mm tt"), AppClock.Today, recordedBy);

            if (QuantityOnHand == 1)
            {
                ChangeCondition(checkout.Item.Condition, "Seen at checkout", recordedBy);
            }
        }

        /// <summary>
        /// Records that units came back. With an issue, those units stay out of service until the
        /// report is resolved; when no usable unit is left, the item is Under Maintenance or Lost.
        /// </summary>
        /// <param name="booked">The units in use after this return.</param>
        public void CheckIn(ReturnRecord record, BookedUnits booked, User recordedBy)
        {
            DamageReport issue = record.DamageReport;
            EquipmentCondition? condition = record.ConditionReport.ReturnCondition;
            int quantity = record.Checkout.Item.Quantity;
            string reason = "Return of " + record.Checkout.SlipNumber;

            string result = !condition.HasValue ? "Lost" : quantity + (quantity == 1 ? " unit" : " units") + " returned";
            if (issue != null && condition.HasValue)
            {
                result += ", " + issue.Quantity + " " + EnumText.ToDisplay(issue.IssueType);
            }

            AddHistory(EquipmentEventType.Return, "With " + record.Checkout.BorrowerCode, result,
                reason, record.ReturnDate.Date, recordedBy);

            // Many identical units share one condition, so one returned unit does not change it.
            if (QuantityOnHand == 1 && condition.HasValue)
            {
                ChangeCondition(condition.Value, reason, recordedBy);
            }

            if (issue != null && booked.OutOfService >= QuantityOnHand)
            {
                EquipmentStatus status = issue.IssueType == IssueType.Lost
                    ? EquipmentStatus.Lost
                    : EquipmentStatus.UnderMaintenance;
                ChangeStatus(status, reason, record.ReturnDate.Date, recordedBy);
                return;
            }

            UpdateBookingStatus(booked, reason, recordedBy);
        }

        /// <summary>
        /// Ends an issue: the units are written off, or they go back in service.
        /// Writing off the last unit also retires the item.
        /// </summary>
        /// <param name="newCondition">Used only for a single item that goes back in service.</param>
        /// <param name="booked">The units in use after this issue is resolved.</param>
        public void ResolveIssue(int quantity, IssueOutcome outcome, EquipmentCondition? newCondition,
            string reason, BookedUnits booked, User recordedBy)
        {
            if (outcome == IssueOutcome.WrittenOff)
            {
                int newQuantity = Math.Max(0, QuantityOnHand - quantity);
                AddHistory(EquipmentEventType.WriteOff, "Quantity " + QuantityOnHand, "Quantity " + newQuantity,
                    reason, AppClock.Today, recordedBy);
                QuantityOnHand = newQuantity;

                if (newQuantity == 0)
                {
                    ChangeStatus(EquipmentStatus.Retired, reason, AppClock.Today, recordedBy);
                    return;
                }
            }
            else if (QuantityOnHand == 1 && newCondition.HasValue)
            {
                ChangeCondition(newCondition.Value, reason, recordedBy);
            }

            UpdateAfterIssue(booked, reason, recordedBy);
        }

        /// <summary>
        /// Takes units out of service for a repair. When no usable unit is left, the item is
        /// Under Maintenance.
        /// </summary>
        /// <param name="booked">The units in use, with the repair included.</param>
        public void SendToMaintenance(int quantity, string reason, BookedUnits booked, User recordedBy)
        {
            RequireNotRetired();
            AddHistory(EquipmentEventType.Maintenance, null, quantity + (quantity == 1 ? " unit" : " units") +
                " out of service", reason, AppClock.Today, recordedBy);

            if (booked.OutOfService >= QuantityOnHand)
            {
                ChangeStatus(EquipmentStatus.UnderMaintenance, reason, AppClock.Today, recordedBy);
                return;
            }

            UpdateBookingStatus(booked, reason, recordedBy);
        }

        /// <summary>Records that a work order was completed or cancelled, and frees or writes off its units.</summary>
        /// <param name="booked">The units in use without this repair.</param>
        public void EndMaintenance(MaintenanceRequest request, BookedUnits booked, User recordedBy)
        {
            string result = request.WorkOrderNumber + " " + EnumText.ToDisplay(request.Status);
            if (request.Record == null)
            {
                AddHistory(EquipmentEventType.Maintenance, null, result, request.CancelReason,
                    AppClock.Today, recordedBy);
                UpdateAfterIssue(booked, request.CancelReason, recordedBy);
                return;
            }

            AddHistory(EquipmentEventType.Maintenance, null, result, request.Record.WorkPerformed,
                request.Record.CompletedOn, recordedBy);
            ResolveIssue(request.Quantity, request.Record.Outcome, request.Record.ConditionAfter,
                request.Record.WorkPerformed, booked, recordedBy);
        }

        /// <summary>Makes the item usable again once at least one unit is in service.</summary>
        private void UpdateAfterIssue(BookedUnits booked, string reason, User recordedBy)
        {
            if (booked.OutOfService < QuantityOnHand && Status != EquipmentStatus.Retired)
            {
                SetBookingStatus(booked, reason, recordedBy);
            }
        }

        /// <summary>
        /// Sets Available, Reserved or Checked Out from the units in use.
        /// Lost, Retired and Under Maintenance are never changed here.
        /// </summary>
        public void UpdateBookingStatus(BookedUnits booked, string reason, User recordedBy)
        {
            if (Status != EquipmentStatus.UnderMaintenance
                && Status != EquipmentStatus.Lost
                && Status != EquipmentStatus.Retired)
            {
                SetBookingStatus(booked, reason, recordedBy);
            }
        }

        // BISAYA: Diri kwentahon ang status gikan sa gidaghanon: Checked Out, Reserved o Available.
        /// <summary>
        /// Checked Out means no unit is left because borrowers have them; Reserved means the rest is
        /// promised to someone; otherwise at least one unit is Available.
        /// </summary>
        private void SetBookingStatus(BookedUnits booked, string reason, User recordedBy)
        {
            EquipmentStatus newStatus = EquipmentStatus.Available;
            if (booked.CheckedOut > 0 && booked.CheckedOut + booked.OutOfService >= QuantityOnHand)
            {
                newStatus = EquipmentStatus.CheckedOut;
            }
            else if (booked.Reserved > 0 && booked.Total >= QuantityOnHand)
            {
                newStatus = EquipmentStatus.Reserved;
            }

            if (newStatus != Status)
            {
                ChangeStatus(newStatus, reason, AppClock.Today, recordedBy);
            }
        }

        private int CalculateNewQuantity(StockAdjustmentType type, int quantity)
        {
            if (type == StockAdjustmentType.InventoryCorrection)
            {
                return quantity;
            }

            if (quantity < 1)
            {
                throw new BusinessRuleException("Enter a quantity of at least 1.");
            }

            return type == StockAdjustmentType.AddStock
                ? QuantityOnHand + quantity
                : QuantityOnHand - quantity;
        }

        // BISAYA: Kada usab sa status naay history. Busa makita kanunay kung kinsa, kanus-a ug ngano.
        private void ChangeStatus(EquipmentStatus newStatus, string reason, DateTime date, User recordedBy)
        {
            AddHistory(EquipmentEventType.StatusChange, EnumText.ToDisplay(Status),
                EnumText.ToDisplay(newStatus), reason, date, recordedBy);
            Status = newStatus;
        }

        private void RequireNotRetired()
        {
            if (Status == EquipmentStatus.Retired)
            {
                throw new BusinessRuleException(AssetTag + " is retired and can no longer be changed.");
            }
        }

        /// <summary>A repair must be finished first.</summary>
        private void RequireNotInMaintenance(string actionName)
        {
            if (Status == EquipmentStatus.UnderMaintenance)
            {
                throw new BusinessRuleException(AssetTag + " is " + EnumText.ToDisplay(Status) +
                    ", so it cannot be " + actionName + " now.");
            }
        }

        private static void CheckSerialQuantity(string serialNumber, int quantity)
        {
            if (serialNumber != null && quantity > 1)
            {
                throw new BusinessRuleException(
                    "A serial number belongs to one unit, so the quantity cannot be more than 1. " +
                    "Leave the serial number empty for items tracked by quantity.");
            }
        }

        private void AddHistory(EquipmentEventType eventType, string oldValue, string newValue,
            string reason, DateTime date, User recordedBy)
        {
            newHistory.Add(new EquipmentHistoryEntry(eventType, oldValue, newValue, reason, date,
                recordedBy.UserId, recordedBy.FullName));
        }

        private void SetDetails(EquipmentDetails details)
        {
            Name = details.Name;
            Description = details.Description;
            Category = details.Category;
            Brand = details.Brand;
            Model = details.Model;
            SerialNumber = details.SerialNumber;
            PurchaseDate = details.PurchaseDate;
            Cost = details.Cost;
            WarrantyExpiry = details.WarrantyExpiry;
            PhotoPath = details.PhotoPath;
        }
    }
}
