using System;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>What was done in a finished repair. These records are the service history of an item.</summary>
    public class MaintenanceRecord
    {
        /// <param name="conditionAfter">Null when the units were written off.</param>
        public MaintenanceRecord(DateTime completedOn, string workPerformed, decimal cost,
            IssueOutcome outcome, EquipmentCondition? conditionAfter)
        {
            if (cost < 0)
            {
                throw new BusinessRuleException("The cost cannot be negative.");
            }

            if (outcome == IssueOutcome.BackInService
                && (!conditionAfter.HasValue || conditionAfter == EquipmentCondition.Damaged))
            {
                throw new BusinessRuleException(
                    "Choose the condition after the repair. A damaged item cannot go back in service.");
            }

            CompletedOn = completedOn.Date;
            WorkPerformed = workPerformed;
            Cost = cost;
            Outcome = outcome;
            ConditionAfter = outcome == IssueOutcome.BackInService ? conditionAfter : null;
        }

        public DateTime CompletedOn { get; private set; }
        public string WorkPerformed { get; private set; }
        public decimal Cost { get; private set; }
        public IssueOutcome Outcome { get; private set; }
        public EquipmentCondition? ConditionAfter { get; private set; }
    }
}
