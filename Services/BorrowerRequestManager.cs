using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: SOLID - S: mga request sa borrower ra. Ang borrower mopadala, ang Admin ang motubag.
    /// <summary>
    /// Business rules for borrower requests. Borrowers send, list and cancel their own requests;
    /// only users with CanRespondToRequests (the Admin) see the inbox and answer.
    /// </summary>
    public class BorrowerRequestManager
    {
        public const int MaxEquipmentLength = 150;
        public const int MaxMessageLength = 1000;
        public const int MaxResponseLength = 500;

        private const string NotAllowedMessage = "Your account is not allowed to do this.";

        private readonly BorrowerRequestRepository requestRepository;
        private readonly BorrowerRepository borrowerRepository;

        public BorrowerRequestManager(BorrowerRequestRepository requestRepository,
            BorrowerRepository borrowerRepository)
        {
            this.requestRepository = requestRepository;
            this.borrowerRepository = borrowerRepository;
        }

        /// <summary>
        /// Borrower: sends a request. Only the message is required. Returns the RequestId.
        /// </summary>
        public int Send(User actor, RequestType type, string equipmentName, string subject, string message)
        {
            Borrower current = RequireActiveBorrower(actor);

            string equipment = (equipmentName ?? string.Empty).Trim();
            string checkedSubject = (subject ?? string.Empty).Trim();
            string checkedMessage = (message ?? string.Empty).Trim();

            CheckLength(equipment, "Equipment", MaxEquipmentLength);
            CheckLength(checkedSubject, "Subject", BorrowerRequest.MaxSubjectLength);
            UserManager.RequireText(checkedMessage, "Message", MaxMessageLength);

            BorrowerRequest request = BorrowerRequest.CreateNew(
                current, type, equipment.Length == 0 ? null : equipment, checkedSubject, checkedMessage);
            return requestRepository.Add(request);
        }

        /// <summary>Borrower: lists only their own requests.</summary>
        public List<BorrowerRequest> GetOwn(User actor)
        {
            return requestRepository.GetByBorrower(RequireBorrower(actor).BorrowerId);
        }

        /// <summary>Borrower: cancels their own request while it is still Pending.</summary>
        public void Cancel(User actor, int requestId)
        {
            Borrower self = RequireActiveBorrower(actor);
            BorrowerRequest request = GetExisting(requestId);

            if (request.BorrowerId != self.BorrowerId)
            {
                throw new BusinessRuleException("You can only cancel your own requests.");
            }

            request.Cancel();
            requestRepository.SaveOutcome(request);
        }

        /// <summary>Admin: everyone's requests, Pending first (null status = all).</summary>
        public List<BorrowerRequest> GetInbox(User actor, RequestStatus? status)
        {
            RequireResponder(actor);
            return requestRepository.GetAll(status);
        }

        /// <summary>Admin: approves a Pending request. The message is optional.</summary>
        public void Approve(User actor, int requestId, string message)
        {
            RequireResponder(actor);
            CheckLength((message ?? string.Empty).Trim(), "Message", MaxResponseLength);

            BorrowerRequest request = GetExisting(requestId);
            request.Approve(actor, message);
            requestRepository.SaveOutcome(request);
        }

        /// <summary>Admin: declines a Pending request. The reason is optional.</summary>
        public void Decline(User actor, int requestId, string reason)
        {
            RequireResponder(actor);
            CheckLength((reason ?? string.Empty).Trim(), "Reason", MaxResponseLength);

            BorrowerRequest request = GetExisting(requestId);
            request.Decline(actor, reason);
            requestRepository.SaveOutcome(request);
        }

        private BorrowerRequest GetExisting(int requestId)
        {
            BorrowerRequest request = requestRepository.GetById(requestId);
            if (request == null)
            {
                throw new BusinessRuleException("That request was not found.");
            }

            return request;
        }

        /// <summary>Reads the status again: the borrower may have been suspended after logging in.</summary>
        private Borrower RequireActiveBorrower(User actor)
        {
            Borrower current = borrowerRepository.GetById(RequireBorrower(actor).BorrowerId);
            if (current == null || current.Status != BorrowerStatus.Active)
            {
                throw new BusinessRuleException("Only active borrowers can send or cancel requests.");
            }

            return current;
        }

        private static Borrower RequireBorrower(User actor)
        {
            Borrower borrower = actor as Borrower;
            if (borrower == null)
            {
                throw new BusinessRuleException(NotAllowedMessage);
            }

            return borrower;
        }

        private static void RequireResponder(User actor)
        {
            if (actor == null || !actor.CanRespondToRequests)
            {
                throw new BusinessRuleException(NotAllowedMessage);
            }
        }

        private static void CheckLength(string value, string fieldName, int maxLength)
        {
            if (value.Length > maxLength)
            {
                throw new BusinessRuleException(fieldName + " can be at most " + maxLength + " characters.");
            }
        }
    }
}
