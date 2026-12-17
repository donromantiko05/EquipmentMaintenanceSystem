using System.Text.RegularExpressions;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: SOLID - S: mga rules sa account ra ang naa diri (login, sign-up, unang Admin).
    /// <summary>
    /// Business rules for accounts: logging in, borrower sign-up and the first Admin account.
    /// Forms call this class; it calls <see cref="UserRepository"/> for the data.
    /// </summary>
    public class UserManager
    {
        public const int MinPasswordLength = 8;

        /// <summary>Created on first start when the Users table is empty. Also listed in README.md.</summary>
        public const string DefaultAdminUsername = "admin";
        public const string DefaultAdminPassword = "Admin@12345";

        // Same message for an unknown username and a wrong password,
        // so nobody can find out which usernames exist.
        private const string InvalidLoginMessage = "Invalid username or password.";

        public const string InvalidContactMessage =
            "Enter a valid contact number, for example 0917 555 0142.";

        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        // Digits, spaces, dashes and brackets, with one optional + at the start.
        private static readonly Regex ContactPattern = new Regex(@"^\+?[0-9\s()-]+$");

        private readonly UserRepository userRepository;

        public UserManager(UserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        /// <summary>
        /// Checks the username and password against the database and returns the account.
        /// The role comes from the Users table, never from the login screen.
        /// </summary>
        /// <exception cref="BusinessRuleException">Wrong details, or the account may not log in.</exception>
        public User Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                throw new BusinessRuleException(InvalidLoginMessage);
            }

            // BISAYA: Mangayo sa repository sa account. Ang repository ang modagan sa SQL, dili ang manager.
            User user = userRepository.GetByUsername(username.Trim());

            // BISAYA: I-hash ang gi-type nga password unya itandi sa hash nga naa sa database.
            //   Pareho ra ang mensahe kung sayop ang username o password, para dili matag-an sa uban.
            // Check the password before saying anything about the account's status.
            if (user == null || !user.HasPassword
                || !PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
            {
                throw new BusinessRuleException(InvalidLoginMessage);
            }

            if (!user.IsActive)
            {
                throw new BusinessRuleException("This account has been deactivated. Please contact an administrator.");
            }

            Borrower borrower = user as Borrower;
            if (borrower != null)
            {
                switch (borrower.Status)
                {
                    case BorrowerStatus.Pending:
                        throw new BusinessRuleException("Your account is waiting for admin approval.");
                    case BorrowerStatus.Suspended:
                        throw new BusinessRuleException("Your borrowing privileges are suspended. Please contact staff.");
                    case BorrowerStatus.Inactive:
                        throw new BusinessRuleException("This account is inactive. Please contact staff.");
                }
            }

            return user;
        }

        /// <summary>
        /// Creates a borrower account from the sign-up form. The new account is always
        /// a Borrower with status Pending, so the Admin must approve it before it can log in.
        /// </summary>
        /// <exception cref="BusinessRuleException">A field is missing or invalid, or the username or Borrower ID is taken.</exception>
        public void RegisterBorrower(Borrower borrower, string password, string confirmPassword)
        {
            CheckBorrowerDetails(borrower.FullName, borrower.BorrowerCode, borrower.Department,
                borrower.ContactNo, borrower.Email);
            RequireText(borrower.Username, "Username", 50);

            string passwordProblem = GetPasswordProblem(password);
            if (passwordProblem != null)
            {
                throw new BusinessRuleException(passwordProblem);
            }

            if (password != confirmPassword)
            {
                throw new BusinessRuleException("The passwords do not match.");
            }

            if (borrower.Status != BorrowerStatus.Pending)
            {
                throw new BusinessRuleException("A new sign-up must start as Pending.");
            }

            if (IsUsernameTaken(borrower.Username))
            {
                throw new BusinessRuleException("That username is already taken.");
            }

            if (IsBorrowerCodeTaken(borrower.BorrowerCode))
            {
                throw new BusinessRuleException("That Borrower ID is already registered.");
            }

            byte[] salt;
            byte[] hash = PasswordHasher.HashPassword(password, out salt);
            borrower.SetPasswordHash(hash, salt);

            userRepository.AddBorrowerAccount(borrower);
        }

        public bool IsUsernameTaken(string username)
        {
            return userRepository.UsernameExists(username.Trim());
        }

        public bool IsBorrowerCodeTaken(string borrowerCode)
        {
            return userRepository.BorrowerCodeExists(borrowerCode.Trim());
        }

        /// <summary>
        /// Password rule: at least 8 characters, at least 1 number and at least 1 special
        /// character (anything that is not a letter, a number or a space, such as ! @ # $).
        /// Returns what is wrong with the password, or null when it is strong enough.
        /// </summary>
        public static string GetPasswordProblem(string password)
        {
            if (password == null || password.Length < MinPasswordLength)
            {
                return "Password must be at least " + MinPasswordLength + " characters.";
            }

            bool hasNumber = false;
            bool hasSpecial = false;
            foreach (char character in password)
            {
                if (char.IsDigit(character))
                {
                    hasNumber = true;
                }
                else if (!char.IsLetter(character) && !char.IsWhiteSpace(character))
                {
                    hasSpecial = true;
                }
            }

            if (!hasNumber)
            {
                return "Password must contain at least 1 number.";
            }

            if (!hasSpecial)
            {
                return "Password must contain at least 1 special character, such as ! @ # $.";
            }

            return null;
        }

        /// <summary>Simple format check: something@something.something with no spaces.</summary>
        public static bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && EmailPattern.IsMatch(email.Trim());
        }

        /// <summary>True for 7 to 15 digits, with optional spaces, dashes, brackets and a leading +.</summary>
        public static bool IsValidContactNo(string contactNo)
        {
            if (string.IsNullOrWhiteSpace(contactNo) || !ContactPattern.IsMatch(contactNo.Trim()))
            {
                return false;
            }

            int digits = 0;
            foreach (char character in contactNo)
            {
                if (char.IsDigit(character))
                {
                    digits++;
                }
            }

            return digits >= 7 && digits <= 15;
        }

        /// <summary>Rules for a borrower's details, shared by sign-up and BorrowerManager.</summary>
        internal static void CheckBorrowerDetails(string fullName, string borrowerCode, string department,
            string contactNo, string email)
        {
            RequireText(fullName, "Full name", 100);
            RequireText(borrowerCode, "Borrower ID", 30);
            RequireText(department, "Department/Class", 100);
            CheckContactDetails(contactNo, email);
        }

        /// <summary>Rules for the two details a borrower may change themselves.</summary>
        internal static void CheckContactDetails(string contactNo, string email)
        {
            RequireText(contactNo, "Contact number", 30);
            RequireText(email, "Email", 100);

            if (!IsValidContactNo(contactNo))
            {
                throw new BusinessRuleException(InvalidContactMessage);
            }

            if (!IsValidEmail(email))
            {
                throw new BusinessRuleException("Enter a valid email address.");
            }
        }

        /// <summary>
        /// Creates the default Admin account if there are no users at all,
        /// so a fresh database can still be logged into. Returns true if it was created.
        /// </summary>
        public bool EnsureDefaultAdmin()
        {
            if (userRepository.CountUsers() > 0)
            {
                return false;
            }

            Admin admin = new Admin(0, DefaultAdminUsername, "System Administrator", true);
            byte[] salt;
            byte[] hash = PasswordHasher.HashPassword(DefaultAdminPassword, out salt);
            admin.SetPasswordHash(hash, salt);

            userRepository.AddUser(admin);
            return true;
        }

        internal static void RequireText(string value, string fieldName, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new BusinessRuleException(fieldName + " is required.");
            }

            if (value.Length > maxLength)
            {
                throw new BusinessRuleException(fieldName + " can be at most " + maxLength + " characters.");
            }
        }
    }
}
