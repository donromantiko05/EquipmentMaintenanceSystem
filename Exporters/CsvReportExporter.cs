using System;
using System.IO;
using System.Linq;
using System.Text;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System.Exporters
{
    // BISAYA: Ni-implement sa IReportExporter. SOLID - S: ang pag-save isip CSV (text nga gibulag og comma) ra
    //   iyang trabaho.
    /// <summary>Saves a report as text with commas between the values.</summary>
    public class CsvReportExporter : IReportExporter
    {
        public string FileFilter
        {
            get { return "CSV file (*.csv)|*.csv"; }
        }

        public void Export(ReportResult report, string path)
        {
            StringBuilder text = new StringBuilder();
            text.AppendLine(string.Join(",", report.Columns.Select(column => Quote(column.Header))));
            foreach (object[] row in report.Rows)
            {
                text.AppendLine(string.Join(",", row.Select(ToCsv)));
            }

            // Excel needs the UTF-8 mark at the start of the file to read letters like "ñ" correctly.
            File.WriteAllText(path, text.ToString(), new UTF8Encoding(true));
        }

        private static string ToCsv(object value)
        {
            if (value == null) return string.Empty;

            // Plain formats that a spreadsheet reads as a number or a date on any computer.
            IFormattable number = value as IFormattable;
            if (number != null)
            {
                return number.ToString(value is DateTime ? "yyyy-MM-dd" : null,
                    System.Globalization.CultureInfo.InvariantCulture);
            }

            return Quote((string)value);
        }

        private static string Quote(string text)
        {
            // Excel runs text that starts with these signs as a formula, so a quote keeps it as text.
            if (text.Length > 0 && "=+-@".IndexOf(text[0]) >= 0)
            {
                text = "'" + text;
            }

            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
    }
}
