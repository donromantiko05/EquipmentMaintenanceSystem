using System;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>
    /// A message from a borrower to the Admin: asking for equipment or asking a question.
    /// The status can only change through Approve, Decline and Cancel (encapsulation),
    /// and only while the request is still Pending.
    /// </summary>
    public class BorrowerRequest
    {
        public const int MaxSubjectLength = 100;

        public BorrowerRequest(
            int requestId,
            int borrowerId,
            string borrowerCode,
            string borrowerName,
            string equipmentName,
            string subject,
            string message,
            RequestStatus status,
            DateTime createdAt,
            string responseMessage,
            int? respondedByUserId,
            string respondedByName,
            DateTime? respondedAt,
            DateTime? cancelledAt)
        {
            RequestId = requestId;
            BorrowerId = borrowerId;
            BorrowerCode = borrowerCode;
            BorrowerName = borrowerName;
            EquipmentName = equipmentName;
            Subject = subject;
            Message = message;
            Status = status;
            CreatedAt = createdAt;
            ResponseMessage = responseMessage;
            RespondedByUserId = respondedByUserId;
            RespondedByName = respondedByName;
            RespondedAt = respondedAt;
            CancelledAt = cancelledAt;
        }

        public int RequestId { get; private set; }
        public int BorrowerId { get; private set; }
        public string BorrowerCode { get; private set; }
        public string BorrowerName { get; private set; }

        /// <summary>The equipment the request is about, or null for a general question.</summary>
        public string EquipmentName { get; private set; }

        public string Subject { get; private set; }
        public string Message { get; private set; }
        public RequestStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }

        /// <summary>The reply, or the reason for declining. Null when there is none.</summary>
        public string ResponseMessage { get; private set; }

        public int? RespondedByUserId { get; private set; }
        public string RespondedByName { get; private set; }
        public DateTime? RespondedAt { get; private set; }
        public DateTime? CancelledAt { get; private set; }

        /// <summary>Builds a new Pending request. Without a subject, a short one is made from the rest.</summary>
        public static BorrowerRequest CreateNew(Borrower borrower, RequestType type, string equipmentName,
            string subject, string message)
        {
            return new BorrowerRequest(0, borrower.BorrowerId, borrower.BorrowerCode, borrower.FullName,
                equipmentName, string.IsNullOrEmpty(subject) ? BuildSubject(type, equipmentName) : subject,
                message, RequestStatus.Pending, AppClock.Now, null, null, null, null, null);
        }

        /// <summary>For example "Request: Projector".</summary>
        private static string BuildSubject(RequestType type, string equipmentName)
        {
            switch (type)
            {
                case RequestType.General:
                    return "General request";
                case RequestType.Question:
                    return "Question about equipment";
            }

            string subject = "Request: " + (equipmentName ?? "equipment not in the list");
            return subject.Length <= MaxSubjectLength ? subject : subject.Substring(0, MaxSubjectLength);
        }

        /// <summary>Approves the request. The message is optional.</summary>
        public void Approve(User responder, string message)
        {
            RequirePending();
            SetResponse(RequestStatus.Approved, responder, message);
        }

        /// <summary>Declines the request. The reason is optional.</summary>
        public void Decline(User responder, string reason)
        {
            RequirePending();
            SetResponse(RequestStatus.Declined, responder, reason);
        }

        /// <summary>Withdraws the request before it is answered.</summary>
        public void Cancel()
        {
            RequirePending();
            Status = RequestStatus.Cancelled;
            CancelledAt = AppClock.Now;
        }

        private void RequirePending()
        {
            if (Status != RequestStatus.Pending)
            {
                throw new BusinessRuleException(
                    "This request is already " + Status + ". Only Pending requests can be changed.");
            }
        }

        private void SetResponse(RequestStatus newStatus, User responder, string message)
        {
            Status = newStatus;
            ResponseMessage = string.IsNullOrWhiteSpace(message) ? null : message.Trim();
            RespondedByUserId = responder.UserId;
            RespondedByName = responder.FullName;
            RespondedAt = AppClock.Now;
        }
    }
}
