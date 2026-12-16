using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Data
{
    /// <summary>Reads and writes the BorrowerRequests table.</summary>
    public class BorrowerRequestRepository
    {
        private const string SelectSql =
            "SELECT r.RequestId, r.BorrowerId, b.BorrowerCode, bu.FullName AS BorrowerName, " +
            "       r.EquipmentName, r.Subject, r.Message, r.Status, r.CreatedAt, r.ResponseMessage, " +
            "       r.RespondedByUserId, ru.FullName AS RespondedByName, r.RespondedAt, r.CancelledAt " +
            "FROM dbo.BorrowerRequests r " +
            "INNER JOIN dbo.Borrowers b ON b.BorrowerId = r.BorrowerId " +
            "INNER JOIN dbo.Users bu ON bu.UserId = b.UserId " +
            "LEFT JOIN dbo.Users ru ON ru.UserId = r.RespondedByUserId ";

        private const string PendingFirstSql =
            "ORDER BY CASE WHEN r.Status = N'Pending' THEN 0 ELSE 1 END, r.CreatedAt DESC, r.RequestId DESC";

        private readonly DbConnectionFactory connectionFactory;

        public BorrowerRequestRepository(DbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }

        /// <summary>Saves a new request. Returns its RequestId.</summary>
        public int Add(BorrowerRequest request)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.BorrowerRequests (BorrowerId, EquipmentName, Subject, Message, Status, CreatedAt) " +
                "OUTPUT INSERTED.RequestId " +
                "VALUES (@BorrowerId, @EquipmentName, @Subject, @Message, @Status, @CreatedAt)", connection))
            {
                command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = request.BorrowerId;
                command.Parameters.Add("@EquipmentName", SqlDbType.NVarChar, 150).Value =
                    (object)request.EquipmentName ?? DBNull.Value;
                command.Parameters.Add("@Subject", SqlDbType.NVarChar, 100).Value = request.Subject;
                command.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = request.Message;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = request.Status.ToString();
                command.Parameters.Add("@CreatedAt", SqlDbType.DateTime2).Value = request.CreatedAt;
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        /// <summary>Finds one request, or returns null if there is none.</summary>
        public BorrowerRequest GetById(int requestId)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(SelectSql + "WHERE r.RequestId = @RequestId", connection))
            {
                command.Parameters.Add("@RequestId", SqlDbType.Int).Value = requestId;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        /// <summary>The requests of one borrower, Pending first and then newest first.</summary>
        public List<BorrowerRequest> GetByBorrower(int borrowerId)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                SelectSql + "WHERE r.BorrowerId = @BorrowerId " + PendingFirstSql, connection))
            {
                command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = borrowerId;
                connection.Open();
                return ReadAll(command);
            }
        }

        /// <summary>Everyone's requests, Pending first. A null status means all of them.</summary>
        public List<BorrowerRequest> GetAll(RequestStatus? status)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                SelectSql + "WHERE (@Status IS NULL OR r.Status = @Status) " + PendingFirstSql, connection))
            {
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value =
                    status.HasValue ? (object)status.Value.ToString() : DBNull.Value;
                connection.Open();
                return ReadAll(command);
            }
        }

        /// <summary>
        /// Saves an answer or a cancellation. The UPDATE only works while the row is still Pending,
        /// so if two people act on the same request, only the first one is saved.
        /// </summary>
        public void SaveOutcome(BorrowerRequest request)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "UPDATE dbo.BorrowerRequests SET Status = @Status, ResponseMessage = @ResponseMessage, " +
                "RespondedByUserId = @RespondedByUserId, RespondedAt = @RespondedAt, CancelledAt = @CancelledAt " +
                "WHERE RequestId = @RequestId AND Status = N'Pending'", connection))
            {
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = request.Status.ToString();
                command.Parameters.Add("@ResponseMessage", SqlDbType.NVarChar, 500).Value =
                    (object)request.ResponseMessage ?? DBNull.Value;
                command.Parameters.Add("@RespondedByUserId", SqlDbType.Int).Value =
                    (object)request.RespondedByUserId ?? DBNull.Value;
                command.Parameters.Add("@RespondedAt", SqlDbType.DateTime2).Value =
                    (object)request.RespondedAt ?? DBNull.Value;
                command.Parameters.Add("@CancelledAt", SqlDbType.DateTime2).Value =
                    (object)request.CancelledAt ?? DBNull.Value;
                command.Parameters.Add("@RequestId", SqlDbType.Int).Value = request.RequestId;
                connection.Open();

                if (command.ExecuteNonQuery() == 0)
                {
                    throw new BusinessRuleException(
                        "This request was already answered or cancelled. Refresh the list to see the result.");
                }
            }
        }

        private static List<BorrowerRequest> ReadAll(SqlCommand command)
        {
            List<BorrowerRequest> requests = new List<BorrowerRequest>();
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    requests.Add(Map(reader));
                }
            }

            return requests;
        }

        private static BorrowerRequest Map(SqlDataReader reader)
        {
            int responderOrdinal = reader.GetOrdinal("RespondedByUserId");

            return new BorrowerRequest(
                reader.GetInt32(reader.GetOrdinal("RequestId")),
                reader.GetInt32(reader.GetOrdinal("BorrowerId")),
                reader.GetString(reader.GetOrdinal("BorrowerCode")),
                reader.GetString(reader.GetOrdinal("BorrowerName")),
                GetNullableString(reader, "EquipmentName"),
                reader.GetString(reader.GetOrdinal("Subject")),
                reader.GetString(reader.GetOrdinal("Message")),
                (RequestStatus)Enum.Parse(typeof(RequestStatus), reader.GetString(reader.GetOrdinal("Status"))),
                reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                GetNullableString(reader, "ResponseMessage"),
                reader.IsDBNull(responderOrdinal) ? (int?)null : reader.GetInt32(responderOrdinal),
                GetNullableString(reader, "RespondedByName"),
                GetNullableDate(reader, "RespondedAt"),
                GetNullableDate(reader, "CancelledAt"));
        }

        private static string GetNullableString(SqlDataReader reader, string column)
        {
            int ordinal = reader.GetOrdinal(column);
            return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
        }

        private static DateTime? GetNullableDate(SqlDataReader reader, string column)
        {
            int ordinal = reader.GetOrdinal(column);
            return reader.IsDBNull(ordinal) ? (DateTime?)null : reader.GetDateTime(ordinal);
        }
    }
}
