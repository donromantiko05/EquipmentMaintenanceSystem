using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Data
{
    /// <summary>Reads and writes Reservations and their ReservationStatusLog rows.</summary>
    public class ReservationRepository
    {
        private const string SelectSql =
            "SELECT r.ReservationId, r.BorrowerId, b.BorrowerCode, u.FullName AS BorrowerName, " +
            "       r.EquipmentId, e.AssetTag, e.Name AS EquipmentName, r.Quantity, r.PickupDate, r.ReturnDate, " +
            "       r.Status, r.CreatedByUserId, " +
            "       (SELECT TOP 1 l.Reason FROM dbo.ReservationStatusLog l " +
            "        WHERE l.ReservationId = r.ReservationId ORDER BY l.LogId DESC) AS LastNote " +
            "FROM dbo.Reservations r " +
            "INNER JOIN dbo.Borrowers b ON b.BorrowerId = r.BorrowerId " +
            "INNER JOIN dbo.Users u ON u.UserId = b.UserId " +
            "INNER JOIN dbo.Equipment e ON e.EquipmentId = r.EquipmentId ";

        private readonly DbConnectionFactory connectionFactory;

        public ReservationRepository(DbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }

        /// <summary>Saves new reservations in one transaction. Returns their ReservationIds in the same order.</summary>
        public List<int> AddAll(List<Reservation> reservations)
        {
            List<int> reservationIds = new List<int>();
            connectionFactory.RunInTransaction((connection, transaction) =>
            {
                foreach (Reservation reservation in reservations)
                {
                    reservationIds.Add(Insert(connection, transaction, reservation));
                }
            });

            return reservationIds;
        }

        private static int Insert(SqlConnection connection, SqlTransaction transaction, Reservation reservation)
        {
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.Reservations " +
                "(BorrowerId, EquipmentId, Quantity, PickupDate, ReturnDate, Status, CreatedByUserId) " +
                "OUTPUT INSERTED.ReservationId " +
                "VALUES (@BorrowerId, @EquipmentId, @Quantity, @PickupDate, @ReturnDate, @Status, @CreatedByUserId)",
                connection, transaction))
            {
                command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = reservation.BorrowerId;
                command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = reservation.EquipmentId;
                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = reservation.Quantity;
                command.Parameters.Add("@PickupDate", SqlDbType.DateTime2).Value = reservation.PickupDate;
                command.Parameters.Add("@ReturnDate", SqlDbType.DateTime2).Value = reservation.ReturnDate;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = reservation.Status.ToString();
                command.Parameters.Add("@CreatedByUserId", SqlDbType.Int).Value = reservation.CreatedByUserId;
                return (int)command.ExecuteScalar();
            }
        }

        /// <summary>Finds one reservation, or returns null if there is none.</summary>
        public Reservation GetById(int reservationId)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                SelectSql + "WHERE r.ReservationId = @ReservationId", connection))
            {
                command.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservationId;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        /// <summary>Lists reservations: Pending first, then by pickup date. A null borrower means everyone.</summary>
        public List<Reservation> GetAll(int? borrowerId, bool includeClosed)
        {
            List<Reservation> reservations = new List<Reservation>();

            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                SelectSql +
                "WHERE (@BorrowerId IS NULL OR r.BorrowerId = @BorrowerId) " +
                "  AND (@IncludeClosed = 1 OR r.Status IN (N'Pending', N'Approved')) " +
                "ORDER BY CASE r.Status WHEN N'Pending' THEN 0 WHEN N'Approved' THEN 1 ELSE 2 END, " +
                "         r.PickupDate, r.ReservationId", connection))
            {
                command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = (object)borrowerId ?? DBNull.Value;
                command.Parameters.Add("@IncludeClosed", SqlDbType.Bit).Value = includeClosed;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reservations.Add(Map(reader));
                    }
                }
            }

            return reservations;
        }

        /// <summary>True if the borrower already has an open reservation for this item in an overlapping period.</summary>
        public bool HasDuplicate(Reservation reservation)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Reservations " +
                "WHERE BorrowerId = @BorrowerId AND EquipmentId = @EquipmentId " +
                "  AND Status IN (N'Pending', N'Approved') " +
                "  AND PickupDate < @ReturnDate AND ReturnDate > @PickupDate", connection))
            {
                command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = reservation.BorrowerId;
                command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = reservation.EquipmentId;
                command.Parameters.Add("@PickupDate", SqlDbType.DateTime2).Value = reservation.PickupDate;
                command.Parameters.Add("@ReturnDate", SqlDbType.DateTime2).Value = reservation.ReturnDate;
                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        /// <summary>
        /// Saves a status change, its log row and (when given) the equipment's new status in one transaction.
        /// </summary>
        /// <param name="equipment">The changed item, or null when its status is not affected.</param>
        public void SaveStatus(Reservation reservation, Equipment equipment)
        {
            connectionFactory.RunInTransaction((connection, transaction) =>
            {
                SaveStatus(connection, transaction, reservation);
                if (equipment != null)
                {
                    EquipmentRepository.SaveChanges(connection, transaction, equipment);
                }
            });
        }

        /// <summary>The same save inside a transaction that was already started (used by a checkout).</summary>
        internal static void SaveStatus(SqlConnection connection, SqlTransaction transaction, Reservation reservation)
        {
            ReservationStatusChange change = reservation.NewChange;

            // Only works if the status is still the old one, so two people cannot both change it.
            using (SqlCommand command = new SqlCommand(
                "UPDATE dbo.Reservations SET Status = @NewStatus " +
                "WHERE ReservationId = @ReservationId AND Status = @OldStatus", connection, transaction))
            {
                command.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 20).Value = change.NewStatus.ToString();
                command.Parameters.Add("@OldStatus", SqlDbType.NVarChar, 20).Value = change.OldStatus.ToString();
                command.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservation.ReservationId;

                if (command.ExecuteNonQuery() == 0)
                {
                    throw new BusinessRuleException(
                        "Someone else just changed this reservation. Refresh the list and try again.");
                }
            }

            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.ReservationStatusLog (ReservationId, OldStatus, NewStatus, Reason, ChangedByUserId) " +
                "VALUES (@ReservationId, @OldStatus, @NewStatus, @Reason, @ChangedByUserId)", connection, transaction))
            {
                command.Parameters.Add("@ReservationId", SqlDbType.Int).Value = reservation.ReservationId;
                command.Parameters.Add("@OldStatus", SqlDbType.NVarChar, 20).Value = change.OldStatus.ToString();
                command.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 20).Value = change.NewStatus.ToString();
                command.Parameters.Add("@Reason", SqlDbType.NVarChar, 300).Value = change.Reason;
                command.Parameters.Add("@ChangedByUserId", SqlDbType.Int).Value = change.ChangedByUserId;
                command.ExecuteNonQuery();
            }
        }

        private static Reservation Map(SqlDataReader reader)
        {
            return new Reservation(
                (int)reader["ReservationId"],
                (int)reader["BorrowerId"],
                (string)reader["BorrowerCode"],
                (string)reader["BorrowerName"],
                (int)reader["EquipmentId"],
                (string)reader["AssetTag"],
                (string)reader["EquipmentName"],
                (int)reader["Quantity"],
                (DateTime)reader["PickupDate"],
                (DateTime)reader["ReturnDate"],
                (ReservationStatus)Enum.Parse(typeof(ReservationStatus), (string)reader["Status"]),
                (int)reader["CreatedByUserId"],
                reader["LastNote"] as string);
        }
    }
}
