using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System.Utilities
{
    /// <summary>
    /// Last line of defence: shows a friendly message for errors nobody caught,
    /// so the app does not crash. Hooked up in Program.Main.
    /// </summary>
    public static class ErrorReporter
    {
        public static void Show(Exception exception)
        {
            if (exception is BusinessRuleException)
            {
                MessageBox.Show(exception.Message, "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (exception is SqlException)
            {
                MessageBox.Show(
                    "Cannot reach the database. Check that SQL Server is running and that the " +
                    "connection string in App.config is correct.\n\nDetails: " + exception.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string details = exception == null ? "Unknown error." : exception.Message;
            MessageBox.Show("Something went wrong, but the app is still running.\n\nDetails: " + details,
                "Unexpected error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
