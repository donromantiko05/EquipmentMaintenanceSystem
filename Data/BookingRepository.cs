using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Data
{
    /// <summary>
    /// Counts how many units are taken. Reservations and checkouts are both bookings,
    /// so the counting is kept in one place.
    /// </summary>
    public class BookingRepository
    {
        private readonly DbConnectionFactory connectionFactory;

        public BookingRepository(DbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }

        // BISAYA: Nagsapaw (overlap) ang duha ka booking kung:
        //   ang daan nagsugod sa dili pa matapos ang bag-o, UG ang daan natapos human magsugod ang bag-o.
        //   Iapil sab og ihap ang overdue, ang damage nga wala pa masulbad, ug ang bukas nga work order.
        /// <summary>
        /// Units taken per EquipmentId in a period. Two periods overlap when
        /// existing start is before the new end AND existing end is after the new start.
        /// An item that is late is still away, so it counts as taken whatever the period.
        /// Units with an unresolved damage report or an open work order cannot be booked either.
        /// A work order that came from a damage report is not counted twice.
        /// </summary>
        /// <param name="ignoredReservationId">A reservation that must not block itself, or null.</param>
        public Dictionary<int, int> GetBookedUnits(DateTime start, DateTime end, int? ignoredReservationId)
        {
            Dictionary<int, int> bookedUnits = new Dictionary<int, int>();

            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT b.EquipmentId, SUM(b.Quantity) " +
                "FROM ( " +
                "    SELECT r.EquipmentId, r.Quantity " +
                "    FROM dbo.Reservations r " +
                "    WHERE r.Status = N'Approved' AND r.PickupDate < @End AND r.ReturnDate > @Start " +
                "      AND (@IgnoredId IS NULL OR r.ReservationId <> @IgnoredId) " +
                "    UNION ALL " +
                "    SELECT i.EquipmentId, i.Quantity " +
                "    FROM dbo.CheckoutItems i " +
                "    INNER JOIN dbo.Checkouts c ON c.CheckoutId = i.CheckoutId " +
                "    WHERE c.Status = N'Active' AND c.CheckoutDate < @End " +
                "      AND (c.DueDate > @Start OR c.DueDate < @Now) " +
                "    UNION ALL " +
                "    SELECT i.EquipmentId, d.Quantity " +
                "    FROM dbo.DamageReports d " +
                "    INNER JOIN dbo.ReturnRecords r ON r.ReturnId = d.ReturnId " +
                "    INNER JOIN dbo.CheckoutItems i ON i.CheckoutId = r.CheckoutId " +
                "    WHERE d.Status = N'Open' " +
                "    UNION ALL " +
                "    SELECT m.EquipmentId, m.Quantity FROM dbo.MaintenanceRequests m " +
                "    WHERE m.DamageReportId IS NULL AND m.Status IN (N'Reported', N'Scheduled', N'InProgress') " +
                ") b " +
                "GROUP BY b.EquipmentId", connection))
            {
                command.Parameters.Add("@Start", SqlDbType.DateTime2).Value = start;
                command.Parameters.Add("@End", SqlDbType.DateTime2).Value = end;
                command.Parameters.Add("@Now", SqlDbType.DateTime2).Value = AppClock.Now;
                command.Parameters.Add("@IgnoredId", SqlDbType.Int).Value =
                    (object)ignoredReservationId ?? DBNull.Value;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bookedUnits.Add(reader.GetInt32(0), reader.GetInt32(1));
                    }
                }
            }

            return bookedUnits;
        }

        /// <summary>
        /// Units one borrower has out, plus the units in their Pending and Approved reservations.
        /// A reservation that was never picked up stops counting after its return date.
        /// </summary>
        public int GetUnitsHeldBy(int borrowerId)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT " +
                "    (SELECT ISNULL(SUM(i.Quantity), 0) FROM dbo.CheckoutItems i " +
                "     INNER JOIN dbo.Checkouts c ON c.CheckoutId = i.CheckoutId " +
                "     WHERE c.BorrowerId = @BorrowerId AND c.Status = N'Active') + " +
                "    (SELECT ISNULL(SUM(r.Quantity), 0) FROM dbo.Reservations r " +
                "     WHERE r.BorrowerId = @BorrowerId AND r.Status IN (N'Pending', N'Approved') " +
                "       AND r.ReturnDate > @Now)",
                connection))
            {
                command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = borrowerId;
                command.Parameters.Add("@Now", SqlDbType.DateTime2).Value = AppClock.Now;
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        /// <summary>Units of one item that are checked out, reserved or out of service now.</summary>
        public BookedUnits GetBookedNow(int equipmentId)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT " +
                "    (SELECT ISNULL(SUM(i.Quantity), 0) FROM dbo.CheckoutItems i " +
                "     INNER JOIN dbo.Checkouts c ON c.CheckoutId = i.CheckoutId " +
                "     WHERE i.EquipmentId = @EquipmentId AND c.Status = N'Active'), " +
                "    (SELECT ISNULL(SUM(r.Quantity), 0) FROM dbo.Reservations r " +
                "     WHERE r.EquipmentId = @EquipmentId AND r.Status = N'Approved' AND r.ReturnDate > @Now), " +
                "    (SELECT ISNULL(SUM(d.Quantity), 0) FROM dbo.DamageReports d " +
                "     INNER JOIN dbo.ReturnRecords r ON r.ReturnId = d.ReturnId " +
                "     INNER JOIN dbo.CheckoutItems i ON i.CheckoutId = r.CheckoutId " +
                "     WHERE i.EquipmentId = @EquipmentId AND d.Status = N'Open') + " +
                "    (SELECT ISNULL(SUM(m.Quantity), 0) FROM dbo.MaintenanceRequests m " +
                "     WHERE m.EquipmentId = @EquipmentId AND m.DamageReportId IS NULL " +
                "       AND m.Status IN (N'Reported', N'Scheduled', N'InProgress'))",
                connection))
            {
                command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = equipmentId;
                command.Parameters.Add("@Now", SqlDbType.DateTime2).Value = AppClock.Now;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    reader.Read();
                    return new BookedUnits(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2));
                }
            }
        }
    }
}
