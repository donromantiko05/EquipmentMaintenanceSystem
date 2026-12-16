namespace EquipCheckoutMaintenance_System.Interfaces
{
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
