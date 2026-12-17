using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: SOLID - S: rules sa borrower ra (approve, suspend, reinstate). Kinahanglan og rason ug naay log.
    /// <summary>
    /// Business rules for borrower records. Every method receives the logged-in user (actor)
    /// and checks their permission here, so hiding a button is never the only protection.
    /// </summary>
    public class BorrowerManager
    {
        public const int MaxReasonLength = 300;
        public const int MaxBorrowingLimit = 50;

        private const string NotAllowedMessage = "Your account is not allowed to do this.";

        private readonly BorrowerRepository borrowerRepository;

        public BorrowerManager(BorrowerRepository borrowerRepository)
        {
            this.borrowerRepository = borrowerRepository;
        }

        /// <summary>Admin and Staff: finds borrowers by text and status (null = all).</summary>
        public List<Borrower> Search(User actor, string searchText, BorrowerStatus? status)
        {
            RequirePermission(CanManage(actor));
            return borrowerRepository.Search((searchText ?? string.Empty).Trim(), status);
        }

        /// <summary>Admin and Staff: who changed this borrower's status, when and why.</summary>
        public List<BorrowerStatusLogEntry> GetStatusLog(User actor, int borrowerId)
        {
            RequirePermission(CanManage(actor));
            return borrowerRepository.GetStatusLog(borrowerId);
        }

        /// <summary>Admin and Staff: changes a borrower's details. The status is not changed here.</summary>
        public void UpdateDetails(User actor, int borrowerId, string fullName, string borrowerCode,
            string department, string contactNo, string email, int maxItems)
        {
            RequirePermission(CanManage(actor));

            fullName = Trim(fullName);
            borrowerCode = Trim(borrowerCode);
            department = Trim(department);
            contactNo = Trim(contactNo);
            email = Trim(email);
            UserManager.CheckBorrowerDetails(fullName, borrowerCode, department, contactNo, email);

            if (maxItems < 1 || maxItems > MaxBorrowingLimit)
            {
                throw new BusinessRuleException(
                    "The borrowing limit must be from 1 to " + MaxBorrowingLimit + " items.");
            }

            Borrower borrower = GetExisting(borrowerId);
            borrower.UpdateDetails(fullName, borrowerCode, department, contactNo, email, maxItems);
            borrowerRepository.UpdateDetails(borrower);
        }

        /// <summary>Borrower: loads their own profile, always fresh from the database.</summary>
        public Borrower GetOwnProfile(User actor)
        {
            Borrower self = actor as Borrower;
            RequirePermission(self != null);
            return GetExisting(self.BorrowerId);
        }

        /// <summary>
        /// Borrower: changes their own contact number and email. There is no borrower ID
        /// parameter, so a borrower can never change someone else's profile. The current password
        /// is asked again, so nobody can change it on a computer that was left logged in.
        /// </summary>
        public void UpdateOwnContact(User actor, string contactNo, string email, string currentPassword)
        {
            Borrower borrower = GetOwnProfile(actor);

            // The profile was just read again, so this also stops someone suspended after logging in.
            if (borrower.Status != BorrowerStatus.Active)
            {
                throw new BusinessRuleException("Only active borrowers can change their profile.");
            }

            contactNo = Trim(contactNo);
            email = Trim(email);
            UserManager.CheckContactDetails(contactNo, email);

            if (!borrower.HasPassword || string.IsNullOrEmpty(currentPassword)
                || !PasswordHasher.Verify(currentPassword, borrower.PasswordHash, borrower.PasswordSalt))
            {
                throw new BusinessRuleException("The password is not correct. Nothing was changed.");
            }

            borrower.UpdateContact(contactNo, email);
            borrowerRepository.UpdateContact(borrower);
        }

        /// <summary>Admin only: activates a Pending account so the borrower can log in.</summary>
        public void Approve(User actor, int borrowerId, string reason)
        {
            RequirePermission(actor != null && actor.CanApproveBorrowers);
            string checkedReason = CheckReason(reason);

            Borrower borrower = GetExisting(borrowerId);
            BorrowerStatus oldStatus = borrower.Status;
            borrower.Approve();
            borrowerRepository.ChangeStatus(borrower, oldStatus, checkedReason, actor.UserId);
        }

        /// <summary>Admin and Staff: blocks an Active borrower.</summary>
        public void Suspend(User actor, int borrowerId, string reason)
        {
            RequirePermission(actor != null && actor.CanChangeBorrowerStanding);
            string checkedReason = CheckReason(reason);

            Borrower borrower = GetExisting(borrowerId);
            BorrowerStatus oldStatus = borrower.Status;
            borrower.Suspend();
            borrowerRepository.ChangeStatus(borrower, oldStatus, checkedReason, actor.UserId);
        }

        /// <summary>Admin and Staff: lifts a suspension.</summary>
        public void Reinstate(User actor, int borrowerId, string reason)
        {
            RequirePermission(actor != null && actor.CanChangeBorrowerStanding);
            string checkedReason = CheckReason(reason);

            Borrower borrower = GetExisting(borrowerId);
            BorrowerStatus oldStatus = borrower.Status;
            borrower.Reinstate();
            borrowerRepository.ChangeStatus(borrower, oldStatus, checkedReason, actor.UserId);
        }

        private Borrower GetExisting(int borrowerId)
        {
            Borrower borrower = borrowerRepository.GetById(borrowerId);
            if (borrower == null)
            {
                throw new BusinessRuleException("That borrower was not found.");
            }

            return borrower;
        }

        private static bool CanManage(User actor)
        {
            return actor != null && actor.CanAccess(AppModule.Borrowers);
        }

        private static void RequirePermission(bool allowed)
        {
            if (!allowed)
            {
                throw new BusinessRuleException(NotAllowedMessage);
            }
        }

        private static string Trim(string value)
        {
            return (value ?? string.Empty).Trim();
        }

        private static string CheckReason(string reason)
        {
            string trimmed = Trim(reason);
            UserManager.RequireText(trimmed, "Reason", MaxReasonLength);
            return trimmed;
        }
    }
}
