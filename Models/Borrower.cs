using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>
    /// A person who borrows equipment. Stored in Users + Borrowers (one-to-one).
    /// May only see the dashboard, browse the catalog and make reservation requests.
    /// </summary>
    public class Borrower : User
    {
        /// <summary>Borrowing limit given to new accounts.</summary>
        public const int DefaultMaxItems = 3;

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
        public int MaxItems { get; private set; }

        /// <summary>
        /// Builds a new account from the sign-up form.
        /// Sign-up always makes a Pending borrower; staff activate it later.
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

        public override UserRole Role
        {
            get { return UserRole.Borrower; }
        }

        public override bool CanAccess(AppModule module)
        {
            return module == AppModule.Dashboard
                || module == AppModule.Catalog
                || module == AppModule.Checkout;
        }
    }
}
