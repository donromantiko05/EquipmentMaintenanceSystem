using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>
    /// Shared visual styling for the UI layer (colors, grid look, status badges).
    /// Purely presentational - contains no business or data logic.
    /// </summary>
    internal static class UiTheme
    {
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color Sidebar = Color.FromArgb(30, 41, 59);
        public static readonly Color SidebarActive = Color.FromArgb(51, 65, 85);
        public static readonly Color SidebarText = Color.FromArgb(203, 213, 225);
        public static readonly Color Background = Color.FromArgb(241, 245, 249);
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Info = Color.FromArgb(8, 145, 178);
        public static readonly Color Purple = Color.FromArgb(124, 58, 237);
        public static readonly Color Neutral = Color.FromArgb(107, 114, 128);

        private static readonly Font BadgeFont = new Font("Segoe UI Semibold", 8.25F);
        private static readonly Font HeaderFont = new Font("Segoe UI Semibold", 9F);

        /// <summary>The EquipTrack icon shown on every window. Loaded once from the embedded resources.</summary>
        public static Icon AppIcon { get; } = Properties.Resources.EquipTrack;

        /// <summary>Applies the shared flat look to a DataGridView (runtime only).</summary>
        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);
            grid.RowTemplate.Height = 34;
        }

        /// <summary>Maps a display status/condition word to a badge color.</summary>
        public static Color GetStatusColor(string status)
        {
            switch ((status ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "available":
                case "active":
                case "eligible":
                case "completed":
                case "returned":
                case "fulfilled":
                case "back in service":
                case "approved":
                case "excellent":
                case "good":
                    return Success;
                case "reserved":
                case "scheduled":
                case "pending":
                    return Info;
                case "checked out":
                case "in progress":
                case "in repair":
                    return Primary;
                case "under maintenance":
                case "reported":
                case "fair":
                    return Warning;
                case "overdue":
                case "lost":
                case "suspended":
                case "poor":
                case "damaged":
                case "declined":
                case "open":
                    return Danger;
                case "retired":
                case "written off":
                case "cancelled":
                case "inactive":
                    return Neutral;
                default:
                    return TextPrimary;
            }
        }

        /// <summary>Draws the given grid columns' text as rounded, color-coded badges.</summary>
        public static void EnableStatusBadges(DataGridView grid, params string[] columnNames)
        {
            grid.CellPainting += delegate(object sender, DataGridViewCellPaintingEventArgs e)
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                if (Array.IndexOf(columnNames, grid.Columns[e.ColumnIndex].Name) < 0) return;

                string text = Convert.ToString(e.FormattedValue);
                if (text.Length == 0) return;

                e.PaintBackground(e.CellBounds, true);

                Color color = GetStatusColor(text);
                Size textSize = TextRenderer.MeasureText(text, BadgeFont);
                int width = Math.Min(textSize.Width + 14, e.CellBounds.Width - 12);
                Rectangle pill = new Rectangle(
                    e.CellBounds.X + 8,
                    e.CellBounds.Y + (e.CellBounds.Height - 22) / 2,
                    Math.Max(width, 0),
                    22);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = CreateRoundedRectangle(pill, 11))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(36, color)))
                {
                    e.Graphics.FillPath(brush, path);
                }

                TextRenderer.DrawText(e.Graphics, text, BadgeFont, pill, color,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                e.Handled = true;
            };
        }

        /// <summary>Selects the first item of each combo box (default display state).</summary>
        public static void SelectFirstItem(params ComboBox[] comboBoxes)
        {
            foreach (ComboBox comboBox in comboBoxes)
            {
                if (comboBox.Items.Count > 0)
                {
                    comboBox.SelectedIndex = 0;
                }
            }
        }

        /// <summary>Makes colored buttons gray while they are disabled, so they do not look clickable.</summary>
        public static void GrayWhenDisabled(params Button[] buttons)
        {
            foreach (Button button in buttons)
            {
                Color enabledColor = button.BackColor;
                button.EnabledChanged += delegate(object sender, EventArgs e)
                {
                    Button changed = (Button)sender;
                    changed.BackColor = changed.Enabled ? enabledColor : Border;
                };
            }
        }

        private static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            GraphicsPath path = new GraphicsPath();
            if (diameter <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
