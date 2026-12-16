using System;
using System.Collections.Generic;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>A finished report. The screen, the printer and every export use this same object.</summary>
    public class ReportResult
    {
        public ReportResult(string title, string subtitle, List<ReportColumn> columns, List<object[]> rows,
            string summary)
        {
            Title = title;
            Subtitle = subtitle;
            Columns = columns;
            Rows = rows;
            Summary = summary;
        }

        public string Title { get; private set; }

        /// <summary>The dates and the chosen filters.</summary>
        public string Subtitle { get; private set; }

        public List<ReportColumn> Columns { get; private set; }

        /// <summary>One array per row, with one value per column: text, number, date or null.</summary>
        public List<object[]> Rows { get; private set; }

        public string Summary { get; private set; }

        /// <summary>Turns a value into text in the same way everywhere.</summary>
        public static string Format(object value)
        {
            if (value == null) return "-";
            if (value is decimal) return ((decimal)value).ToString("N2");
            if (value is DateTime) return ((DateTime)value).ToString("MMM dd, yyyy");
            return value.ToString();
        }
    }
}
