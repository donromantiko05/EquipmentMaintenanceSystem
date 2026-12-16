namespace EquipCheckoutMaintenance_System.Models.Enums
{
    /// <summary>
    /// The screens of the app. The names match the Tag of each sidebar
    /// and dashboard button, so a Tag can be turned into an AppModule.
    /// </summary>
    public enum AppModule
    {
        Dashboard,
        Catalog,
        Borrowers,
        Checkout,
        Return,
        Maintenance,
        Reports,

        /// <summary>Borrowers see their own requests here; the Admin sees the inbox.</summary>
        Requests,

        /// <summary>A borrower's own profile.</summary>
        Profile,

        UsersSettings
    }
}
