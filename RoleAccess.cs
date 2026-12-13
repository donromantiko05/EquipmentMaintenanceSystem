using System;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>The roles a user can log in as.</summary>
    public enum UserRole
    {
        Admin,
        Staff,
        Borrower
    }

    /// <summary>
    /// Central place for "who can see / do what". Screens and the main shell
    /// ask this class instead of comparing role strings themselves.
    /// </summary>
    internal static class RoleAccess
    {
        /// <summary>Converts the role text chosen on the login screen into a <see cref="UserRole"/>.</summary>
        public static UserRole Parse(string roleText)
        {
            string text = (roleText ?? string.Empty).Trim();

            if (text.StartsWith("Admin", StringComparison.OrdinalIgnoreCase))
            {
                return UserRole.Admin;
            }

            if (text.Equals("Staff", StringComparison.OrdinalIgnoreCase))
            {
                return UserRole.Staff;
            }

            // Unknown or empty role falls back to the most restricted one.
            return UserRole.Borrower;
        }

        /// <summary>True if the role may open the screen with the given navigation key.</summary>
        public static bool CanOpenScreen(UserRole role, string screenKey)
        {
            switch (screenKey)
            {
                case "Dashboard":
                case "Catalog":
                case "Checkout":
                    return true;

                case "Borrowers":
                case "Return":
                case "Maintenance":
                    return role == UserRole.Admin || role == UserRole.Staff;

                case "Reports":
                    return role == UserRole.Admin;

                default:
                    return false;
            }
        }

        /// <summary>Add / edit / adjust stock / retire equipment.</summary>
        public static bool CanManageEquipment(UserRole role)
        {
            return role == UserRole.Admin;
        }

        /// <summary>Suspend or reinstate borrowers.</summary>
        public static bool CanChangeBorrowerStanding(UserRole role)
        {
            return role == UserRole.Admin;
        }

        /// <summary>Approve / decline reservations and process checkouts.</summary>
        public static bool CanProcessCheckouts(UserRole role)
        {
            return role == UserRole.Admin || role == UserRole.Staff;
        }
    }

    /// <summary>Implemented by screens that adjust their controls to the logged-in role.</summary>
    internal interface IRoleAware
    {
        void ApplyRole(UserRole role);
    }
}
