using System;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: Anak sa EquipmentReport. Magpabilin ning bukas hangtod masulbad. Kausa ra ni masulbad.
    /// <summary>
    /// A problem found at a return. It stays open until the Admin resolves it with an outcome
    /// and an optional charge. It can only be resolved once.
    /// </summary>
    public class DamageReport : EquipmentReport
    {
        public DamageReport(int damageReportId, int equipmentId, string assetTag, string equipmentName,
            string borrowerName, DateTime reportedOn, IssueType issueType, int quantity, string notes,
            string photoPath, IssueOutcome? outcome, decimal charge, string resolutionNotes,
            int? openWorkOrderId = null)
            : base(assetTag, equipmentName)
        {
            DamageReportId = damageReportId;
            EquipmentId = equipmentId;
            BorrowerName = borrowerName;
            ReportedOn = reportedOn;
            IssueType = issueType;
            Quantity = quantity;
            Notes = notes;
            PhotoPath = photoPath;
            Outcome = outcome;
            Charge = charge;
            ResolutionNotes = resolutionNotes;
            OpenWorkOrderId = openWorkOrderId;
        }

        public int DamageReportId { get; private set; }
        public int EquipmentId { get; private set; }
        public string BorrowerName { get; private set; }
        public DateTime ReportedOn { get; private set; }
        public IssueType IssueType { get; private set; }

        /// <summary>How many units have the problem.</summary>
        public int Quantity { get; private set; }

        public string Notes { get; private set; }

        /// <summary>File name in the Photos folder, or null.</summary>
        public string PhotoPath { get; private set; }

        /// <summary>Null while the report is open.</summary>
        public IssueOutcome? Outcome { get; private set; }

        public decimal Charge { get; private set; }
        public string ResolutionNotes { get; private set; }

        /// <summary>The work order that is repairing it now, or null.</summary>
        public int? OpenWorkOrderId { get; private set; }

        public bool IsOpen
        {
            get { return !Outcome.HasValue; }
        }

        public void Resolve(IssueOutcome outcome, decimal charge, string notes)
        {
            if (!IsOpen)
            {
                throw new BusinessRuleException("This report is already resolved.");
            }

            if (charge < 0)
            {
                throw new BusinessRuleException("The charge cannot be negative.");
            }

            Outcome = outcome;
            Charge = charge;
            ResolutionNotes = notes;
        }

        public override string Describe()
        {
            string text = EnumText.ToDisplay(IssueType) + " (" + Quantity + (Quantity == 1 ? " unit" : " units") +
                "): " + Notes;
            return IsOpen ? text : text + " " + EnumText.ToDisplay(Outcome.Value) + ": " + ResolutionNotes;
        }
    }
}
