using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System.Utilities
{
    // BISAYA: Diri tipigan kung kinsa ang naka-login karon. Gamiton ni sa mga screen kung motawag sila og manager.
    /// <summary>Remembers who is logged in, for example to record the issuing staff on a checkout.</summary>
    public static class Session
    {
        /// <summary>The logged-in user, or null when nobody is logged in.</summary>
        public static User CurrentUser { get; private set; }

        public static void Start(User user)
        {
            CurrentUser = user;
        }

        public static void End()
        {
            CurrentUser = null;
        }
    }
}
