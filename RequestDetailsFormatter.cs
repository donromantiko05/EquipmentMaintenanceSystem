using System.Text;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>
    /// Turns a request into readable text. Shared by the borrower's list and the Admin's inbox,
    /// so both show the same details.
    /// </summary>
    internal static class RequestDetailsFormatter
    {
        private const string DateFormat = "MMM dd, yyyy h:mm tt";

        public static string Format(BorrowerRequest request)
        {
            if (request == null)
            {
                return "Select a request to see its details.";
            }

            StringBuilder text = new StringBuilder();
            text.AppendLine("Subject: " + request.Subject);
            text.AppendLine("From: " + request.BorrowerName + " (" + request.BorrowerCode + ")");
            text.AppendLine("Equipment: " + (request.EquipmentName ?? "None (general question)"));
            text.AppendLine("Sent: " + request.CreatedAt.ToString(DateFormat));
            text.AppendLine("Status: " + request.Status);
            text.AppendLine();
            text.AppendLine(request.Message);

            if (request.RespondedAt.HasValue)
            {
                text.AppendLine();
                text.AppendLine("--- " + request.Status + " by " + request.RespondedByName +
                    " on " + request.RespondedAt.Value.ToString(DateFormat) + " ---");
                text.AppendLine(request.ResponseMessage ?? "(no message)");
            }
            else if (request.CancelledAt.HasValue)
            {
                text.AppendLine();
                text.AppendLine("--- Cancelled on " + request.CancelledAt.Value.ToString(DateFormat) + " ---");
            }

            return text.ToString();
        }
    }
}
