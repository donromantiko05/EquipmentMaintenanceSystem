namespace EquipCheckoutMaintenance_System.Interfaces
{
    /// <summary>
    /// Implemented by screens that load data from the database.
    /// MainForm calls RefreshData every time the screen is shown, so it is never out of date.
    /// </summary>
    public interface IRefreshable
    {
        void RefreshData();
    }
}
