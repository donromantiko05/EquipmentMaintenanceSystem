using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Data
{
    /// <summary>Reads and writes work orders and the service history.</summary>
    public class MaintenanceRepository
    {
        private readonly DbConnectionFactory connectionFactory;

        public MaintenanceRepository(DbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }

        /// <summary>Every work order: open ones first, newest on top.</summary>
        public List<MaintenanceRequest> GetAll()
        {
            return Read("ORDER BY CASE WHEN m.Status IN (N'Completed', N'Cancelled') THEN 1 ELSE 0 END, " +
                "m.RequestId DESC", 0);
        }

        /// <summary>Finds one work order, or returns null if there is none.</summary>
        public MaintenanceRequest GetById(int requestId)
        {
            List<MaintenanceRequest> requests = Read("WHERE m.RequestId = @Id", requestId);
            return requests.Count == 0 ? null : requests[0];
        }

        /// <summary>The completed work orders of one item, newest first.</summary>
        public List<MaintenanceRequest> GetServiceHistory(int equipmentId)
        {
            return Read("WHERE m.EquipmentId = @Id AND m.Status = N'Completed' " +
                "ORDER BY d.CompletedOn DESC, m.RequestId DESC", equipmentId);
        }

        /// <summary>Technicians and vendors that were used before, to suggest them again.</summary>
        public List<string> GetAssignees()
        {
            List<string> names = new List<string>();
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT DISTINCT AssignedTo FROM dbo.MaintenanceRequests WHERE AssignedTo IS NOT NULL " +
                "ORDER BY AssignedTo", connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        names.Add(reader.GetString(0));
                    }
                }
            }

            return names;
        }

        /// <summary>Saves a new request and the equipment in one transaction. Returns the new RequestId.</summary>
        public int Add(MaintenanceRequest request, Equipment equipment, int reportedByUserId)
        {
            int requestId = 0;
            connectionFactory.RunInTransaction((connection, transaction) =>
            {
                EquipmentRepository.SaveChanges(connection, transaction, equipment);
                requestId = Insert(connection, transaction, request, null, reportedByUserId);
            });

            return requestId;
        }

        /// <summary>
        /// Saves a status change and everything that changes with it in one transaction.
        /// </summary>
        /// <param name="oldStatus">The status that was read. If someone changed it since, nothing is saved.</param>
        /// <param name="equipment">Null when the equipment does not change.</param>
        /// <param name="damageReport">The damage report this repair resolves, or null.</param>
        public void SaveStatus(MaintenanceRequest request, MaintenanceStatus oldStatus, string reason,
            Equipment equipment, DamageReport damageReport, int changedByUserId)
        {
            connectionFactory.RunInTransaction((connection, transaction) =>
            {
                using (SqlCommand command = new SqlCommand(
                    "UPDATE dbo.MaintenanceRequests SET Status = @Status, AssignedTo = @AssignedTo, " +
                    "ScheduledDate = @ScheduledDate, StartedOn = @StartedOn " +
                    "WHERE RequestId = @Id AND Status = @OldStatus", connection, transaction))
                {
                    command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = request.Status.ToString();
                    command.Parameters.Add("@AssignedTo", SqlDbType.NVarChar, 100).Value =
                        (object)request.AssignedTo ?? DBNull.Value;
                    command.Parameters.Add("@ScheduledDate", SqlDbType.Date).Value =
                        (object)request.ScheduledDate ?? DBNull.Value;
                    command.Parameters.Add("@StartedOn", SqlDbType.Date).Value =
                        (object)request.StartedOn ?? DBNull.Value;
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = request.RequestId;
                    command.Parameters.Add("@OldStatus", SqlDbType.NVarChar, 20).Value = oldStatus.ToString();
                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new BusinessRuleException("Someone else just changed this work order. Open it again.");
                    }
                }

                InsertLog(connection, transaction, request.RequestId, request.Status, reason, changedByUserId);

                if (request.Status == MaintenanceStatus.Completed)
                {
                    InsertRecord(connection, transaction, request, changedByUserId);
                }

                if (damageReport != null)
                {
                    ReturnRepository.UpdateResolution(connection, transaction, damageReport, changedByUserId);
                }

                if (equipment != null)
                {
                    EquipmentRepository.SaveChanges(connection, transaction, equipment);
                }
            });
        }

        /// <summary>Also used by ReturnRepository, so a damaged return and its work order are saved together.</summary>
        internal static int Insert(SqlConnection connection, SqlTransaction transaction, MaintenanceRequest request,
            int? damageReportId, int reportedByUserId)
        {
            int requestId;
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.MaintenanceRequests " +
                "(EquipmentId, DamageReportId, Quantity, IssueDescription, ReportedByUserId, ReportedAt) " +
                "OUTPUT INSERTED.RequestId " +
                "VALUES (@EquipmentId, @DamageReportId, @Quantity, @Issue, @UserId, @ReportedAt)",
                connection, transaction))
            {
                command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = request.EquipmentId;
                command.Parameters.Add("@DamageReportId", SqlDbType.Int).Value =
                    (object)damageReportId ?? DBNull.Value;
                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = request.Quantity;
                command.Parameters.Add("@Issue", SqlDbType.NVarChar, 500).Value = request.IssueDescription;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = reportedByUserId;
                command.Parameters.Add("@ReportedAt", SqlDbType.DateTime2).Value = request.ReportedAt;
                requestId = (int)command.ExecuteScalar();
            }

            InsertLog(connection, transaction, requestId, MaintenanceStatus.Reported,
                damageReportId.HasValue ? "Damaged at return" : "Reported", reportedByUserId);
            return requestId;
        }

        private static void InsertLog(SqlConnection connection, SqlTransaction transaction, int requestId,
            MaintenanceStatus newStatus, string reason, int changedByUserId)
        {
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.MaintenanceStatusLog (RequestId, NewStatus, Reason, ChangedByUserId) " +
                "VALUES (@Id, @Status, @Reason, @UserId)", connection, transaction))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = requestId;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = newStatus.ToString();
                command.Parameters.Add("@Reason", SqlDbType.NVarChar, 300).Value = reason;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = changedByUserId;
                command.ExecuteNonQuery();
            }
        }

        private static void InsertRecord(SqlConnection connection, SqlTransaction transaction,
            MaintenanceRequest request, int completedByUserId)
        {
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.MaintenanceRecords " +
                "(RequestId, CompletedOn, WorkPerformed, Cost, Outcome, ConditionAfter, CompletedByUserId) " +
                "VALUES (@Id, @CompletedOn, @Work, @Cost, @Outcome, @Condition, @UserId)", connection, transaction))
            {
                MaintenanceRecord record = request.Record;
                command.Parameters.Add("@Id", SqlDbType.Int).Value = request.RequestId;
                command.Parameters.Add("@CompletedOn", SqlDbType.Date).Value = record.CompletedOn;
                command.Parameters.Add("@Work", SqlDbType.NVarChar, 300).Value = record.WorkPerformed;
                SqlParameter cost = command.Parameters.Add("@Cost", SqlDbType.Decimal);
                cost.Precision = 10;
                cost.Scale = 2;
                cost.Value = record.Cost;
                command.Parameters.Add("@Outcome", SqlDbType.NVarChar, 20).Value = record.Outcome.ToString();
                command.Parameters.Add("@Condition", SqlDbType.NVarChar, 20).Value =
                    record.ConditionAfter.HasValue ? (object)record.ConditionAfter.Value.ToString() : DBNull.Value;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = completedByUserId;
                command.ExecuteNonQuery();
            }
        }

        private List<MaintenanceRequest> Read(string endingSql, int id)
        {
            List<MaintenanceRequest> requests = new List<MaintenanceRequest>();
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT m.RequestId, m.EquipmentId, e.AssetTag, e.Name AS EquipmentName, m.DamageReportId, m.Quantity, " +
                "       m.IssueDescription, m.Status, m.AssignedTo, m.ScheduledDate, m.StartedOn, " +
                "       u.FullName AS ReportedByName, m.ReportedAt, " +
                "       d.CompletedOn, d.WorkPerformed, d.Cost, d.Outcome, d.ConditionAfter, l.Reason AS CancelReason " +
                "FROM dbo.MaintenanceRequests m " +
                "INNER JOIN dbo.Equipment e ON e.EquipmentId = m.EquipmentId " +
                "INNER JOIN dbo.Users u ON u.UserId = m.ReportedByUserId " +
                "LEFT JOIN dbo.MaintenanceRecords d ON d.RequestId = m.RequestId " +
                "LEFT JOIN dbo.MaintenanceStatusLog l ON l.RequestId = m.RequestId AND l.NewStatus = N'Cancelled' " +
                endingSql, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        requests.Add(Map(reader));
                    }
                }
            }

            return requests;
        }

        private static MaintenanceRequest Map(SqlDataReader reader)
        {
            MaintenanceRecord record = null;
            if (reader["CompletedOn"] != DBNull.Value)
            {
                string condition = reader["ConditionAfter"] as string;
                record = new MaintenanceRecord(
                    (DateTime)reader["CompletedOn"],
                    (string)reader["WorkPerformed"],
                    (decimal)reader["Cost"],
                    (IssueOutcome)Enum.Parse(typeof(IssueOutcome), (string)reader["Outcome"]),
                    condition == null
                        ? (EquipmentCondition?)null
                        : (EquipmentCondition)Enum.Parse(typeof(EquipmentCondition), condition));
            }

            return new MaintenanceRequest(
                (int)reader["RequestId"],
                (int)reader["EquipmentId"],
                (string)reader["AssetTag"],
                (string)reader["EquipmentName"],
                reader["DamageReportId"] as int?,
                (int)reader["Quantity"],
                (string)reader["IssueDescription"],
                (MaintenanceStatus)Enum.Parse(typeof(MaintenanceStatus), (string)reader["Status"]),
                reader["AssignedTo"] as string,
                reader["ScheduledDate"] as DateTime?,
                reader["StartedOn"] as DateTime?,
                (string)reader["ReportedByName"],
                (DateTime)reader["ReportedAt"],
                record,
                reader["CancelReason"] as string);
        }
    }
}
