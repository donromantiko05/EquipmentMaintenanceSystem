using System.Drawing.Printing;
using System.IO;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Exporters
{
    // BISAYA: Ni-implement sa IReportExporter. SOLID - S: ang pag-save isip PDF ra iyang trabaho.
    /// <summary>
    /// Saves a report as a PDF with the "Microsoft Print to PDF" printer of Windows 10 and 11.
    /// It looks the same as the printed report.
    /// </summary>
    public class PdfReportExporter : IReportExporter
    {
        private const string PdfPrinterName = "Microsoft Print to PDF";

        public string FileFilter
        {
            get { return "PDF file (*.pdf)|*.pdf"; }
        }

        public void Export(ReportResult report, string path)
        {
            using (ReportPrinter printer = new ReportPrinter(report))
            {
                PrinterSettings settings = printer.Document.PrinterSettings;
                settings.PrinterName = PdfPrinterName;
                if (!settings.IsValid)
                {
                    throw new BusinessRuleException("The printer \"" + PdfPrinterName +
                        "\" was not found. Turn it on in Windows Features, or export to Excel or CSV.");
                }

                // Windows writes the PDF in the background and reports no error, so first check here
                // that the file can be written (it may be open in a PDF reader).
                File.Create(path).Dispose();

                settings.PrintToFile = true;
                settings.PrintFileName = path;

                // Print without the small "Printing page 1" window.
                printer.Document.PrintController = new StandardPrintController();
                printer.Document.Print();
            }
        }
    }
}
