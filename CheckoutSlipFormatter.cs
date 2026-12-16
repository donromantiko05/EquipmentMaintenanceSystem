using System;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>Turns a checkout or a reservation into the text shown in the preview and on paper.</summary>
    internal static class CheckoutSlipFormatter
    {
        private const string Line = "--------------------------------------------------";
        private const string DateFormat = "MMM dd, yyyy  hh:mm tt";

        public static string Format(Checkout checkout)
        {
            return string.Join(Environment.NewLine,
                "EQUIPMENT CHECKOUT SLIP           No. " + checkout.SlipNumber,
                Line,
                "Borrower : " + checkout.BorrowerName + " (" + checkout.BorrowerCode + ")",
                "Item     : " + checkout.Item.AssetTag + "  " + checkout.Item.EquipmentName,
                "Quantity : " + checkout.Item.Quantity,
                "Pickup   : " + checkout.CheckoutDate.ToString(DateFormat),
                "Due      : " + checkout.DueDate.ToString(DateFormat),
                "Condition: " + checkout.Item.Condition,
                "Status   : " + checkout.DisplayStatus +
                    (checkout.IsOverdue ? " by " + checkout.OverdueDays + " day(s)" : string.Empty),
                "Issued by: " + checkout.IssuedByName +
                    (checkout.ReturnedDate.HasValue
                        ? Environment.NewLine + "Returned : " + checkout.ReturnedDate.Value.ToString(DateFormat) +
                          Environment.NewLine + "Penalty  : " + checkout.Penalty.ToString("N2")
                        : string.Empty),
                string.Empty,
                "Borrower Signature: ______________________");
        }

        public static string Format(Reservation reservation)
        {
            return string.Join(Environment.NewLine,
                "RESERVATION No. " + reservation.ReservationId,
                Line,
                "Borrower : " + reservation.BorrowerName + " (" + reservation.BorrowerCode + ")",
                "Item     : " + reservation.AssetTag + "  " + reservation.EquipmentName,
                "Quantity : " + reservation.Quantity,
                "Pickup   : " + reservation.PickupDate.ToString(DateFormat),
                "Return   : " + reservation.ReturnDate.ToString(DateFormat),
                "Status   : " + reservation.Status,
                "Note     : " + (reservation.LastNote ?? "Waiting for staff to approve"));
        }
    }
}
