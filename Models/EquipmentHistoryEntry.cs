using System;
using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>One row of an item's history: what changed, when, why and who recorded it.</summary>
    public class EquipmentHistoryEntry
    {
        public EquipmentHistoryEntry(EquipmentEventType eventType, string oldValue, string newValue,
            string reason, DateTime eventDate, int recordedByUserId, string recordedByName)
        {
            EventType = eventType;
            OldValue = oldValue;
            NewValue = newValue;
            Reason = reason;
            EventDate = eventDate;
            RecordedByUserId = recordedByUserId;
            RecordedByName = recordedByName;
        }

        public EquipmentEventType EventType { get; private set; }

        /// <summary>Null for an acquisition, because there was nothing before it.</summary>
        public string OldValue { get; private set; }

        public string NewValue { get; private set; }
        public string Reason { get; private set; }
        public DateTime EventDate { get; private set; }
        public int RecordedByUserId { get; private set; }
        public string RecordedByName { get; private set; }
    }
}
