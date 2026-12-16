namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>One column of a report.</summary>
    public class ReportColumn
    {
        /// <param name="weight">The smallest width on the screen. Extra space is shared in the same proportion.</param>
        public ReportColumn(string header, int weight, bool isNumber = false)
        {
            Header = header;
            Weight = weight;
            IsNumber = isNumber;
        }

        public string Header { get; private set; }
        public int Weight { get; private set; }

        /// <summary>Numbers are aligned to the right.</summary>
        public bool IsNumber { get; private set; }
    }
}
