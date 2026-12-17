using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System.Exporters
{
    /// <summary>Draws a report on paper: a title, a table that continues on the next pages, and a summary.</summary>
    public sealed class ReportPrinter : IDisposable
    {
        private const int RowHeight = 22;
        private const int CellPadding = 4;

        private readonly ReportResult report;
        private readonly Font titleFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        private readonly Font headerFont = new Font("Segoe UI", 8F, FontStyle.Bold);
        private readonly Font textFont = new Font("Segoe UI", 8F);
        private int nextRow;
        private int pageNumber;

        public ReportPrinter(ReportResult report)
        {
            this.report = report;
            Document = new PrintDocument { DocumentName = report.Title };
            Document.DefaultPageSettings.Landscape = true;
            Document.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
            Document.BeginPrint += Document_BeginPrint;
            Document.PrintPage += Document_PrintPage;
        }

        public PrintDocument Document { get; private set; }

        public void ShowPreview(IWin32Window owner)
        {
            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = Document;
                preview.Icon = UiTheme.AppIcon;
                preview.Width = 1000;
                preview.Height = 700;
                preview.ShowDialog(owner);
            }
        }

        public void Dispose()
        {
            Document.Dispose();
            titleFont.Dispose();
            headerFont.Dispose();
            textFont.Dispose();
        }

        /// <summary>The preview and the real print both start from the first row.</summary>
        private void Document_BeginPrint(object sender, PrintEventArgs e)
        {
            nextRow = 0;
            pageNumber = 0;
        }

        /// <summary>Draws one page. Windows calls this again while HasMorePages is true.</summary>
        private void Document_PrintPage(object sender, PrintPageEventArgs e)
        {
            pageNumber++;
            Rectangle area = e.MarginBounds;
            int y = area.Top;

            if (pageNumber == 1)
            {
                e.Graphics.DrawString(report.Title, titleFont, Brushes.Black, area.Left, y);
                y += 30;
                e.Graphics.DrawString(report.Subtitle, textFont, Brushes.DimGray, area.Left + 2, y);
                y += 26;
            }

            e.Graphics.FillRectangle(Brushes.Gainsboro, area.Left, y, area.Width, RowHeight);
            DrawRow(e.Graphics, report.Columns.Select(column => column.Header).ToArray(), headerFont, area, y);
            y += RowHeight;

            // Keep room for the summary and the page number.
            int lastY = area.Bottom - 2 * RowHeight;
            while (nextRow < report.Rows.Count && y + RowHeight <= lastY)
            {
                DrawRow(e.Graphics, report.Rows[nextRow].Select(ReportResult.Format).ToArray(), textFont, area, y);
                y += RowHeight;
                e.Graphics.DrawLine(Pens.Gainsboro, area.Left, y, area.Right, y);
                nextRow++;
            }

            e.HasMorePages = nextRow < report.Rows.Count;
            if (!e.HasMorePages)
            {
                e.Graphics.DrawString(report.Summary, headerFont, Brushes.Black, area.Left, y + 6);
            }

            e.Graphics.DrawString("Page " + pageNumber, textFont, Brushes.DimGray, area.Left,
                area.Bottom - RowHeight + 6);
        }

        private void DrawRow(Graphics graphics, string[] texts, Font font, Rectangle area, int y)
        {
            float totalWeight = report.Columns.Sum(column => column.Weight);
            float x = area.Left;

            using (StringFormat format = new StringFormat(StringFormatFlags.NoWrap))
            {
                format.Trimming = StringTrimming.EllipsisCharacter;
                format.LineAlignment = StringAlignment.Center;

                for (int i = 0; i < texts.Length; i++)
                {
                    float width = area.Width * report.Columns[i].Weight / totalWeight;
                    format.Alignment = report.Columns[i].IsNumber ? StringAlignment.Far : StringAlignment.Near;

                    // A line break in a note would not fit in one row.
                    string text = texts[i].Replace("\r", string.Empty).Replace('\n', ' ');
                    graphics.DrawString(text, font, Brushes.Black,
                        new RectangleF(x + CellPadding, y, width - 2 * CellPadding, RowHeight), format);
                    x += width;
                }
            }
        }
    }
}
