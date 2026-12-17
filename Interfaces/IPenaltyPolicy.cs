namespace EquipCheckoutMaintenance_System.Interfaces
{
    // BISAYA: SOLID - O ug D: ang ReturnManager nahibalo ra nga naay Calculate(). Wala siya magtagad kung unsaon
    //   pagkwenta. Kung lain na ang rule sa penalty, bag-ong class ang buhaton. Karon, DailyPenaltyPolicy ang
    //   gigamit.
    /// <summary>
    /// How a late penalty is worked out. Another rule (for example a fixed fee) would be a new
    /// class, without changing ReturnManager (Strategy pattern).
    /// </summary>
    public interface IPenaltyPolicy
    {
        decimal Calculate(int overdueDays);

        /// <summary>The rule in words, for the screen.</summary>
        string Description { get; }
    }
}
