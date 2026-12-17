namespace EquipCheckoutMaintenance_System.Interfaces
{
    // BISAYA: Interface = usa ka saad (kontrata). Ang screen nga naay IRefreshable kinahanglan naay RefreshData().
    //   Gigamit ni sa tanang 10 ka screen. Ang MainForm ang motawag.
    /// <summary>
    /// Implemented by screens that load data from the database.
    /// MainForm calls RefreshData every time the screen is shown, so it is never out of date.
    /// </summary>
    public interface IRefreshable
    {
        void RefreshData();
    }
}
