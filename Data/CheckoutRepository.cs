using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Data
{
    // BISAYA: SOLID - S: SQL ra para sa Checkouts ug CheckoutItems. Walay business rules diri.
    /// <summary>Reads and writes Checkouts and CheckoutItems.</summary>
    public class CheckoutRepository
    {
        private const string SelectSql =
            "SELECT c.CheckoutId, c.BorrowerId, b.BorrowerCode, bu.FullName AS BorrowerName, c.ReservationId, " +
            "       c.CheckoutDate, c.DueDate, c.IssuedByUserId, iu.FullName AS IssuedByName, c.Status, " +
            "       i.EquipmentId, e.AssetTag, e.Name AS EquipmentName, i.Quantity, i.CheckoutCondition, " +
            "       r.ReturnDate, r.PenaltyAmount " +
            "FROM dbo.Checkouts c " +
            "INNER JOIN dbo.CheckoutItems i ON i.CheckoutId = c.CheckoutId " +
            "INNER JOIN dbo.Equipment e ON e.EquipmentId = i.EquipmentId " +
            "INNER JOIN dbo.Borrowers b ON b.BorrowerId = c.BorrowerId " +
            "INNER JOIN dbo.Users bu ON bu.UserId = b.UserId " +
            "INNER JOIN dbo.Users iu ON iu.UserId = c.IssuedByUserId " +
            "LEFT JOIN dbo.ReturnRecords r ON r.CheckoutId = c.CheckoutId ";

        private readonly DbConnectionFactory connectionFactory;

        public CheckoutRepository(DbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }

        // BISAYA: FLOW 6 (padayon) - Upat ka butang ang i-save sa usa ka transaction:
        //   ang reservation (kung naa), ang equipment ug iyang history, ang checkout, ug ang item.
        /// <summary>
        /// Saves a checkout in one transaction: the checkout, its item, the equipment with its history,
        /// and the reservation it came from. Returns the new CheckoutId.
        /// </summary>
        /// <param name="reservation">The fulfilled reservation, or null for a walk-in.</param>
        public int Add(Checkout checkout, Equipment equipment, Reservation reservation)
        {
            int checkoutId = 0;

            connectionFactory.RunInTransaction((connection, transaction) =>
            {
                if (reservation != null)
                {
                    ReservationRepository.SaveStatus(connection, transaction, reservation);
                }

                EquipmentRepository.SaveChanges(connection, transaction, equipment);

                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO dbo.Checkouts (BorrowerId, ReservationId, CheckoutDate, DueDate, IssuedByUserId, Status) " +
                    "OUTPUT INSERTED.CheckoutId " +
                    "VALUES (@BorrowerId, @ReservationId, @CheckoutDate, @DueDate, @IssuedByUserId, @Status)",
                    connection, transaction))
                {
                    command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = checkout.BorrowerId;
                    command.Parameters.Add("@ReservationId", SqlDbType.Int).Value =
                        (object)checkout.ReservationId ?? DBNull.Value;
                    command.Parameters.Add("@CheckoutDate", SqlDbType.DateTime2).Value = checkout.CheckoutDate;
                    command.Parameters.Add("@DueDate", SqlDbType.DateTime2).Value = checkout.DueDate;
                    command.Parameters.Add("@IssuedByUserId", SqlDbType.Int).Value = checkout.IssuedByUserId;
                    command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = checkout.Status.ToString();
                    // BISAYA: Ibalik sa SQL Server ang bag-ong CheckoutId (OUTPUT INSERTED), para magamit sa
                    //   CheckoutItems sa ubos.
                    checkoutId = (int)command.ExecuteScalar();
                }

                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO dbo.CheckoutItems (CheckoutId, EquipmentId, Quantity, CheckoutCondition) " +
                    "VALUES (@CheckoutId, @EquipmentId, @Quantity, @Condition)", connection, transaction))
                {
                    command.Parameters.Add("@CheckoutId", SqlDbType.Int).Value = checkoutId;
                    command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = checkout.Item.EquipmentId;
                    command.Parameters.Add("@Quantity", SqlDbType.Int).Value = checkout.Item.Quantity;
                    command.Parameters.Add("@Condition", SqlDbType.NVarChar, 20).Value =
                        checkout.Item.Condition.ToString();
                    command.ExecuteNonQuery();
                }
            });

            return checkoutId;
        }

        /// <summary>Finds one checkout, or returns null if there is none.</summary>
        public Checkout GetById(int checkoutId)
        {
            List<Checkout> checkouts = Read("WHERE c.CheckoutId = @Id", checkoutId);
            return checkouts.Count == 0 ? null : checkouts[0];
        }

        /// <summary>Lists checkouts: the ones still out first, earliest due date on top. Null means everyone.</summary>
        public List<Checkout> GetAll(int? borrowerId)
        {
            return Read("WHERE (@Id IS NULL OR c.BorrowerId = @Id) " +
                "ORDER BY CASE c.Status WHEN N'Active' THEN 0 ELSE 1 END, c.DueDate, c.CheckoutId", borrowerId);
        }

        /// <summary>
        /// Units out, overdue checkouts, open reservations and unresolved issues per BorrowerId.
        /// A null ID reads every borrower.
        /// </summary>
        public Dictionary<int, BorrowerStanding> GetStandings(int? borrowerId)
        {
            Dictionary<int, BorrowerStanding> standings = new Dictionary<int, BorrowerStanding>();

            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT b.BorrowerId, " +
                "    (SELECT ISNULL(SUM(i.Quantity), 0) FROM dbo.Checkouts c " +
                "     INNER JOIN dbo.CheckoutItems i ON i.CheckoutId = c.CheckoutId " +
                "     WHERE c.BorrowerId = b.BorrowerId AND c.Status = N'Active'), " +
                "    (SELECT COUNT(*) FROM dbo.Checkouts c " +
                "     WHERE c.BorrowerId = b.BorrowerId AND c.Status = N'Active' AND c.DueDate < @Today), " +
                "    (SELECT COUNT(*) FROM dbo.Reservations r " +
                "     WHERE r.BorrowerId = b.BorrowerId AND r.Status IN (N'Pending', N'Approved')), " +
                "    (SELECT COUNT(*) FROM dbo.DamageReports d " +
                "     INNER JOIN dbo.ReturnRecords r ON r.ReturnId = d.ReturnId " +
                "     INNER JOIN dbo.Checkouts c ON c.CheckoutId = r.CheckoutId " +
                "     WHERE c.BorrowerId = b.BorrowerId AND d.Status = N'Open') " +
                "FROM dbo.Borrowers b " +
                "WHERE @BorrowerId IS NULL OR b.BorrowerId = @BorrowerId", connection))
            {
                command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = (object)borrowerId ?? DBNull.Value;
                command.Parameters.Add("@Today", SqlDbType.DateTime2).Value = AppClock.Today;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        standings.Add(reader.GetInt32(0),
                            new BorrowerStanding(reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3),
                                reader.GetInt32(4)));
                    }
                }
            }

            return standings;
        }

        private List<Checkout> Read(string whereSql, int? id)
        {
            List<Checkout> checkouts = new List<Checkout>();

            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(SelectSql + whereSql, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = (object)id ?? DBNull.Value;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        checkouts.Add(Map(reader));
                    }
                }
            }

            return checkouts;
        }

        private static Checkout Map(SqlDataReader reader)
        {
            CheckoutItem item = new CheckoutItem(
                (int)reader["EquipmentId"],
                (string)reader["AssetTag"],
                (string)reader["EquipmentName"],
                (int)reader["Quantity"],
                (EquipmentCondition)Enum.Parse(typeof(EquipmentCondition), (string)reader["CheckoutCondition"]));

            return new Checkout(
                (int)reader["CheckoutId"],
                (int)reader["BorrowerId"],
                (string)reader["BorrowerCode"],
                (string)reader["BorrowerName"],
                reader["ReservationId"] as int?,
                (DateTime)reader["CheckoutDate"],
                (DateTime)reader["DueDate"],
                (int)reader["IssuedByUserId"],
                (string)reader["IssuedByName"],
                (CheckoutStatus)Enum.Parse(typeof(CheckoutStatus), (string)reader["Status"]),
                item,
                reader["ReturnDate"] as DateTime?,
                reader["PenaltyAmount"] as decimal? ?? 0);
        }
    }
}
