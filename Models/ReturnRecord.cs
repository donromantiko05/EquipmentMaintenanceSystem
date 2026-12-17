using System;

namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: Relasyon: naay usa ka ConditionReport kanunay, ug DamageReport kung naa ray problema.
    /// <summary>A finished return: when it came back, how late, the penalty and what was found.</summary>
    public class ReturnRecord
    {
        public ReturnRecord(Checkout checkout, DateTime returnDate, int overdueDays, decimal penalty,
            int receivedByUserId, ConditionReport conditionReport, DamageReport damageReport)
        {
            Checkout = checkout;
            ReturnDate = returnDate;
            OverdueDays = overdueDays;
            Penalty = penalty;
            ReceivedByUserId = receivedByUserId;
            ConditionReport = conditionReport;
            DamageReport = damageReport;
        }

        public Checkout Checkout { get; private set; }
        public DateTime ReturnDate { get; private set; }
        public int OverdueDays { get; private set; }
        public decimal Penalty { get; private set; }
        public int ReceivedByUserId { get; private set; }
        public ConditionReport ConditionReport { get; private set; }

        /// <summary>Null when there was no problem.</summary>
        public DamageReport DamageReport { get; private set; }
    }
}
