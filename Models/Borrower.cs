using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: Anak sa User, pero naay dugang nga datos: borrower code, department, status ug limit sa hulamon.
    //   Sa database, duha ka table ni: Users ug Borrowers (one-to-one).
    /// <summary>
    /// A person who borrows equipment. Stored in Users + Borrowers (one-to-one).
    /// May only see the dashboard, the catalog, reservations, their own requests and their own profile.
    /// The status only changes through Approve, Suspend and Reinstate.
    /// </summary>
    public class Borrower : User
    {
        /// <summary>Borrowing limit given to new accounts.</summary>
        public const int DefaultMaxItems = 5;

        public Borrower(
            int userId,
            string username,
            string fullName,
            bool isActive,
            int borrowerId,
            string borrowerCode,
            string department,
            string contactNo,
            string email,
            BorrowerStatus status,
            int maxItems)
            : base(userId, username, fullName, isActive)
        {
            BorrowerId = borrowerId;
            BorrowerCode = borrowerCode;
            Department = department;
            ContactNo = contactNo;
            Email = email;
            Status = status;
            MaxItems = maxItems;
        }

        public int BorrowerId { get; private set; }

        /// <summary>Student or employee number, shown as "Borrower ID" on screen.</summary>
        public string BorrowerCode { get; private set; }

        /// <summary>Department or class.</summary>
        public string Department { get; private set; }
        public string ContactNo { get; private set; }
        public string Email { get; private set; }
        public BorrowerStatus Status { get; private set; }

        /// <summary>Text for lists, for example "STU-001 - Ana Reyes".</summary>
        public string DisplayName
        {
            get { return BorrowerCode + " - " + FullName; }
        }
        public int MaxItems { get; private set; }

        /// <summary>
        /// Builds a new account from the sign-up form.
        /// Sign-up always makes a Pending borrower; the Admin approves it later.
        /// </summary>
        public static Borrower CreateSignUp(
            string username,
            string fullName,
            string borrowerCode,
            string department,
            string contactNo,
            string email)
        {
            return new Borrower(0, username, fullName, true, 0, borrowerCode, department,
                contactNo, email, BorrowerStatus.Pending, DefaultMaxItems);
        }

        /// <summary>Pending -> Active, so the borrower can log in.</summary>
        public void Approve()
        {
            ChangeStatus(BorrowerStatus.Pending, BorrowerStatus.Active, "approved");
        }

        /// <summary>Active -> Suspended.</summary>
        public void Suspend()
        {
            ChangeStatus(BorrowerStatus.Active, BorrowerStatus.Suspended, "suspended");
        }

        /// <summary>Suspended -> Active.</summary>
        public void Reinstate()
        {
            ChangeStatus(BorrowerStatus.Suspended, BorrowerStatus.Active, "reinstated");
        }

        /// <summary>Changes the details that staff may edit.</summary>
        public void UpdateDetails(string fullName, string borrowerCode, string department,
            string contactNo, string email, int maxItems)
        {
            ChangeFullName(fullName);
            BorrowerCode = borrowerCode;
            Department = department;
            MaxItems = maxItems;
            UpdateContact(contactNo, email);
        }

        /// <summary>Changes the details that borrowers may edit themselves.</summary>
        public void UpdateContact(string contactNo, string email)
        {
            ContactNo = contactNo;
            Email = email;
        }

        private void ChangeStatus(BorrowerStatus requiredStatus, BorrowerStatus newStatus, string actionName)
        {
            if (Status != requiredStatus)
            {
                throw new BusinessRuleException("Only " + requiredStatus + " borrowers can be " + actionName +
                    ". " + FullName + " is " + Status + ".");
            }

            Status = newStatus;
        }

        public override UserRole Role
        {
            get { return UserRole.Borrower; }
        }

        public override List<QuickAction> GetQuickActions()
        {
            return new List<QuickAction> { QuickAction.RequestReservation };
        }

        public override bool CanAccess(AppModule module)
        {
            return module == AppModule.Dashboard
                || module == AppModule.Catalog
                || module == AppModule.Checkout
                || module == AppModule.Requests
                || module == AppModule.Profile;
        }
    }
}
