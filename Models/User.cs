using System;
using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>
    /// Base class for every account (Admin, Staff, Borrower).
    /// Each subclass decides for itself which screens and actions it may use
    /// (polymorphism), so no form ever compares role names.
    /// </summary>
    public abstract class User
    {
        protected User(int userId, string username, string fullName, bool isActive)
        {
            UserId = userId;
            Username = username;
            FullName = fullName;
            IsActive = isActive;
        }

        public int UserId { get; private set; }
        public string Username { get; private set; }
        public string FullName { get; private set; }
        public bool IsActive { get; private set; }

        /// <summary>PBKDF2 hash of the password, or null when the account has no login.</summary>
        public byte[] PasswordHash { get; private set; }

        /// <summary>Random salt used to make <see cref="PasswordHash"/>.</summary>
        public byte[] PasswordSalt { get; private set; }

        public bool HasPassword
        {
            get { return PasswordHash != null && PasswordSalt != null; }
        }

        /// <summary>The role of this account. Each subclass returns its own.</summary>
        public abstract UserRole Role { get; }

        /// <summary>True if this user may open the given screen.</summary>
        public abstract bool CanAccess(AppModule module);

        /// <summary>
        /// Same as <see cref="CanAccess(AppModule)"/>, but takes a button Tag such as "Catalog".
        /// Unknown keys are never allowed.
        /// </summary>
        public bool CanAccess(string moduleKey)
        {
            AppModule module;
            return Enum.TryParse(moduleKey, out module) && CanAccess(module);
        }

        /// <summary>Add, edit, retire and adjust stock of equipment.</summary>
        public virtual bool CanManageEquipment
        {
            get { return false; }
        }

        /// <summary>See what happened to an item: transfers, stock changes and so on.</summary>
        public virtual bool CanViewEquipmentHistory
        {
            get { return false; }
        }

        /// <summary>Approve or decline reservations and process checkouts.</summary>
        public virtual bool CanProcessCheckouts
        {
            get { return false; }
        }

        /// <summary>Schedule, start, complete and cancel work orders.</summary>
        public virtual bool CanManageMaintenance
        {
            get { return false; }
        }

        /// <summary>Resolve damage reports and change the late penalty rule.</summary>
        public virtual bool CanReviewIssues
        {
            get { return false; }
        }

        /// <summary>Suspend or reinstate borrowers.</summary>
        public virtual bool CanChangeBorrowerStanding
        {
            get { return false; }
        }

        /// <summary>Approve new borrower accounts so they can log in.</summary>
        public virtual bool CanApproveBorrowers
        {
            get { return false; }
        }

        /// <summary>See every borrower request and approve or decline it.</summary>
        public virtual bool CanRespondToRequests
        {
            get { return false; }
        }

        /// <summary>Lets a subclass change the name after its details were edited.</summary>
        protected void ChangeFullName(string fullName)
        {
            FullName = fullName;
        }

        /// <summary>Stores a new password hash and salt (made by PasswordHasher).</summary>
        public void SetPasswordHash(byte[] hash, byte[] salt)
        {
            if (hash == null || salt == null)
            {
                throw new ArgumentNullException(hash == null ? "hash" : "salt");
            }

            PasswordHash = hash;
            PasswordSalt = salt;
        }
    }
}
