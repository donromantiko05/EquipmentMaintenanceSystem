using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System.Interfaces
{
    // BISAYA: Tulo ka class ang ni-implement niini: CsvReportExporter, ExcelReportExporter ug PdfReportExporter.
    //   SOLID - D: ang ReportsView nagsalig sa interface, dili sa usa ka piho nga file type.
    /// <summary>Saves a report as a file. Each file type is its own class (Strategy pattern).</summary>
    public interface IReportExporter
    {
        /// <summary>For the save dialog, for example "CSV file (*.csv)|*.csv".</summary>
        string FileFilter { get; }

        void Export(ReportResult report, string path);
    }
}
