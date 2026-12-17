using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Data
{
    /// <summary>Reads and writes returns, damage reports, reminders and the penalty rule.</summary>
    public class ReturnRepository
    {
        private readonly DbConnectionFactory connectionFactory;

        public ReturnRepository(DbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Saves the return, its damage report and work order, the closed checkout and the equipment
        /// in one transaction.
        /// </summary>
        /// <param name="maintenanceRequest">The repair of a damaged item, or null.</param>
        public void Add(ReturnRecord record, Equipment equipment, MaintenanceRequest maintenanceRequest)
        {
            connectionFactory.RunInTransaction((connection, transaction) =>
            {
                // Only works while the checkout is still active, so it cannot be returned twice.
                using (SqlCommand command = new SqlCommand(
                    "UPDATE dbo.Checkouts SET Status = N'Returned' WHERE CheckoutId = @CheckoutId AND Status = N'Active'",
                    connection, transaction))
                {
                    command.Parameters.Add("@CheckoutId", SqlDbType.Int).Value = record.Checkout.CheckoutId;
                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new BusinessRuleException("This checkout was already returned.");
                    }
                }

                EquipmentRepository.SaveChanges(connection, transaction, equipment);
                int returnId = InsertReturn(connection, transaction, record);
                if (record.DamageReport != null)
                {
                    int damageReportId = InsertDamageReport(connection, transaction, returnId, record.DamageReport);
                    if (maintenanceRequest != null)
                    {
                        MaintenanceRepository.Insert(connection, transaction, maintenanceRequest, damageReportId,
                            record.ReceivedByUserId);
                    }
                }
            });
        }

        /// <summary>Lists damage reports: open ones first, newest on top.</summary>
        public List<DamageReport> GetDamageReports(bool includeResolved)
        {
            return ReadDamageReports("WHERE @IncludeResolved = 1 OR d.Status = N'Open' " +
                "ORDER BY CASE d.Status WHEN N'Open' THEN 0 ELSE 1 END, d.DamageReportId DESC",
                "@IncludeResolved", SqlDbType.Bit, includeResolved);
        }

        /// <summary>Finds one damage report, or returns null if there is none.</summary>
        public DamageReport GetDamageReport(int damageReportId)
        {
            List<DamageReport> reports = ReadDamageReports("WHERE d.DamageReportId = @Id",
                "@Id", SqlDbType.Int, damageReportId);
            return reports.Count == 0 ? null : reports[0];
        }

        /// <summary>Saves how a damage report was resolved, together with the equipment.</summary>
        public void SaveResolution(DamageReport report, Equipment equipment, int resolvedByUserId)
        {
            connectionFactory.RunInTransaction((connection, transaction) =>
            {
                UpdateResolution(connection, transaction, report, resolvedByUserId);
                EquipmentRepository.SaveChanges(connection, transaction, equipment);
            });
        }

        /// <summary>Also used by MaintenanceRepository, when a repair resolves the report.</summary>
        internal static void UpdateResolution(SqlConnection connection, SqlTransaction transaction,
            DamageReport report, int resolvedByUserId)
        {
            using (SqlCommand command = new SqlCommand(
                "UPDATE dbo.DamageReports SET Status = N'Resolved', Outcome = @Outcome, ChargeAmount = @Charge, " +
                "ResolutionNotes = @Notes, ResolvedByUserId = @UserId, ResolvedAt = @ResolvedAt " +
                "WHERE DamageReportId = @Id AND Status = N'Open'", connection, transaction))
            {
                command.Parameters.Add("@Outcome", SqlDbType.NVarChar, 20).Value = report.Outcome.Value.ToString();
                AddMoney(command, "@Charge", report.Charge);
                command.Parameters.Add("@Notes", SqlDbType.NVarChar, 300).Value = report.ResolutionNotes;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = resolvedByUserId;
                command.Parameters.Add("@ResolvedAt", SqlDbType.DateTime2).Value = AppClock.Now;
                command.Parameters.Add("@Id", SqlDbType.Int).Value = report.DamageReportId;
                if (command.ExecuteNonQuery() == 0)
                {
                    throw new BusinessRuleException("Someone else just resolved this report.");
                }
            }
        }

        /// <summary>The current penalty rule: the newest row.</summary>
        public DailyPenaltyPolicy GetPenaltyRule()
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT TOP 1 RatePerDay, GraceDays FROM dbo.PenaltyRules ORDER BY PenaltyRuleId DESC", connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read()
                        ? new DailyPenaltyPolicy(reader.GetDecimal(0), reader.GetInt32(1))
                        : new DailyPenaltyPolicy(0, 0);
                }
            }
        }

        /// <summary>Adds a new rule. The old ones stay as history.</summary>
        public void AddPenaltyRule(DailyPenaltyPolicy rule, int setByUserId)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.PenaltyRules (RatePerDay, GraceDays, SetByUserId) VALUES (@Rate, @Grace, @UserId)",
                connection))
            {
                AddMoney(command, "@Rate", rule.RatePerDay);
                command.Parameters.Add("@Grace", SqlDbType.Int).Value = rule.GraceDays;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = setByUserId;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void AddReminder(int checkoutId, string notes, int remindedByUserId)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.CheckoutReminders (CheckoutId, Notes, RemindedByUserId, RemindedAt) " +
                "VALUES (@CheckoutId, @Notes, @UserId, @RemindedAt)", connection))
            {
                command.Parameters.Add("@CheckoutId", SqlDbType.Int).Value = checkoutId;
                command.Parameters.Add("@Notes", SqlDbType.NVarChar, 300).Value = notes;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = remindedByUserId;
                command.Parameters.Add("@RemindedAt", SqlDbType.DateTime2).Value = AppClock.Now;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        /// <summary>When the borrower was reminded about this checkout, newest first.</summary>
        public List<DateTime> GetReminderDates(int checkoutId)
        {
            List<DateTime> dates = new List<DateTime>();
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT RemindedAt FROM dbo.CheckoutReminders WHERE CheckoutId = @CheckoutId ORDER BY ReminderId DESC",
                connection))
            {
                command.Parameters.Add("@CheckoutId", SqlDbType.Int).Value = checkoutId;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dates.Add(reader.GetDateTime(0));
                    }
                }
            }

            return dates;
        }

        private static int InsertReturn(SqlConnection connection, SqlTransaction transaction, ReturnRecord record)
        {
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.ReturnRecords " +
                "(CheckoutId, ReturnDate, ReturnCondition, MissingAccessories, PenaltyAmount, ReceivedByUserId) " +
                "OUTPUT INSERTED.ReturnId " +
                "VALUES (@CheckoutId, @ReturnDate, @Condition, @Missing, @Penalty, @UserId)", connection, transaction))
            {
                EquipmentCondition? condition = record.ConditionReport.ReturnCondition;
                command.Parameters.Add("@CheckoutId", SqlDbType.Int).Value = record.Checkout.CheckoutId;
                command.Parameters.Add("@ReturnDate", SqlDbType.DateTime2).Value = record.ReturnDate;
                command.Parameters.Add("@Condition", SqlDbType.NVarChar, 20).Value =
                    condition.HasValue ? (object)condition.Value.ToString() : DBNull.Value;
                command.Parameters.Add("@Missing", SqlDbType.NVarChar, 1000).Value =
                    (object)record.ConditionReport.MissingAccessories ?? DBNull.Value;
                AddMoney(command, "@Penalty", record.Penalty);
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = record.ReceivedByUserId;
                return (int)command.ExecuteScalar();
            }
        }

        private static int InsertDamageReport(SqlConnection connection, SqlTransaction transaction,
            int returnId, DamageReport report)
        {
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.DamageReports (ReturnId, IssueType, Quantity, Notes, PhotoPath) " +
                "OUTPUT INSERTED.DamageReportId " +
                "VALUES (@ReturnId, @IssueType, @Quantity, @Notes, @PhotoPath)", connection, transaction))
            {
                command.Parameters.Add("@ReturnId", SqlDbType.Int).Value = returnId;
                command.Parameters.Add("@IssueType", SqlDbType.NVarChar, 20).Value = report.IssueType.ToString();
                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = report.Quantity;
                command.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = report.Notes;
                command.Parameters.Add("@PhotoPath", SqlDbType.NVarChar, 260).Value =
                    (object)report.PhotoPath ?? DBNull.Value;
                return (int)command.ExecuteScalar();
            }
        }

        private List<DamageReport> ReadDamageReports(string whereSql, string parameterName, SqlDbType type, object value)
        {
            List<DamageReport> reports = new List<DamageReport>();
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT d.DamageReportId, i.EquipmentId, e.AssetTag, e.Name AS EquipmentName, u.FullName AS BorrowerName, " +
                "       r.ReturnDate, d.IssueType, d.Quantity, d.Notes, d.PhotoPath, d.Outcome, d.ChargeAmount, " +
                "       d.ResolutionNotes, m.RequestId AS OpenWorkOrderId " +
                "FROM dbo.DamageReports d " +
                "INNER JOIN dbo.ReturnRecords r ON r.ReturnId = d.ReturnId " +
                "INNER JOIN dbo.Checkouts c ON c.CheckoutId = r.CheckoutId " +
                "INNER JOIN dbo.CheckoutItems i ON i.CheckoutId = c.CheckoutId " +
                "INNER JOIN dbo.Equipment e ON e.EquipmentId = i.EquipmentId " +
                "INNER JOIN dbo.Borrowers b ON b.BorrowerId = c.BorrowerId " +
                "INNER JOIN dbo.Users u ON u.UserId = b.UserId " +
                "LEFT JOIN dbo.MaintenanceRequests m ON m.DamageReportId = d.DamageReportId " +
                "    AND m.Status IN (N'Reported', N'Scheduled', N'InProgress') " + whereSql, connection))
            {
                command.Parameters.Add(parameterName, type).Value = value;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reports.Add(MapDamageReport(reader));
                    }
                }
            }

            return reports;
        }

        private static DamageReport MapDamageReport(SqlDataReader reader)
        {
            string outcome = reader["Outcome"] as string;
            return new DamageReport(
                (int)reader["DamageReportId"],
                (int)reader["EquipmentId"],
                (string)reader["AssetTag"],
                (string)reader["EquipmentName"],
                (string)reader["BorrowerName"],
                (DateTime)reader["ReturnDate"],
                (IssueType)Enum.Parse(typeof(IssueType), (string)reader["IssueType"]),
                (int)reader["Quantity"],
                (string)reader["Notes"],
                reader["PhotoPath"] as string,
                outcome == null ? (IssueOutcome?)null : (IssueOutcome)Enum.Parse(typeof(IssueOutcome), outcome),
                reader["ChargeAmount"] as decimal? ?? 0,
                reader["ResolutionNotes"] as string,
                reader["OpenWorkOrderId"] as int?);
        }

        private static void AddMoney(SqlCommand command, string name, decimal value)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = 10;
            parameter.Scale = 2;
            parameter.Value = value;
        }
    }
}
