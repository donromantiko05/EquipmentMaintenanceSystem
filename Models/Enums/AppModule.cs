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
        UsersSettings
    }
}
