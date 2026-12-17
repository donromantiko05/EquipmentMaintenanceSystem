using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>
    /// Shows a print preview of a slip. The user can print it on paper, or choose
    /// "Microsoft Print to PDF" as the printer to save it as a PDF.
    /// </summary>
    internal static class SlipPrinter
    {
        public static void ShowPreview(IWin32Window owner, string title, string text)
        {
            using (PrintDocument document = new PrintDocument())
            using (Font font = new Font("Consolas", 11F))
            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                document.DocumentName = title;
                document.PrintPage += (sender, e) =>
                    e.Graphics.DrawString(text, font, Brushes.Black, e.MarginBounds);

                preview.Document = document;
                preview.Icon = UiTheme.AppIcon;
                preview.Width = 800;
                preview.Height = 600;
                preview.ShowDialog(owner);
            }
        }
    }
}
