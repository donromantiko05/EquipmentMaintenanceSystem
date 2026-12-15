using System.Text.RegularExpressions;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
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

        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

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

            User user = userRepository.GetByUsername(username.Trim());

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
                        throw new BusinessRuleException("Your account is waiting for staff approval.");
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
        /// a Borrower with status Pending, so staff must activate it before it can log in.
        /// </summary>
        /// <exception cref="BusinessRuleException">A field is missing or invalid, or the username or Borrower ID is taken.</exception>
        public void RegisterBorrower(Borrower borrower, string password, string confirmPassword)
        {
            RequireText(borrower.FullName, "Full name", 100);
            RequireText(borrower.BorrowerCode, "Borrower ID", 30);
            RequireText(borrower.Department, "Department/Class", 100);
            RequireText(borrower.ContactNo, "Contact number", 30);
            RequireText(borrower.Email, "Email", 100);
            RequireText(borrower.Username, "Username", 50);

            if (!IsValidEmail(borrower.Email))
            {
                throw new BusinessRuleException("Enter a valid email address.");
            }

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

        private static void RequireText(string value, string fieldName, int maxLength)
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
