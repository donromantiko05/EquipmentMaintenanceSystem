using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Data
{
    /// <summary>
    /// Finds and updates borrowers, and writes the BorrowerStatusLog table.
    /// New accounts are added by <see cref="UserRepository.AddBorrowerAccount"/>.
    /// </summary>
    public class BorrowerRepository
    {
        private readonly DbConnectionFactory connectionFactory;

        public BorrowerRepository(DbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Finds borrowers whose ID, name, department or email contains the text.
        /// Pending accounts come first. Empty text or a null status means "no filter".
        /// </summary>
        public List<Borrower> Search(string searchText, BorrowerStatus? status)
        {
            List<Borrower> borrowers = new List<Borrower>();

            // CHARINDEX looks for the exact text, so % and _ are not treated as wildcards.
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                UserRepository.SelectUserSql +
                "WHERE b.BorrowerId IS NOT NULL " +
                "  AND (@Status IS NULL OR b.Status = @Status) " +
                "  AND (@Search = N'' " +
                "       OR CHARINDEX(@Search, b.BorrowerCode) > 0 " +
                "       OR CHARINDEX(@Search, u.FullName) > 0 " +
                "       OR CHARINDEX(@Search, b.Department) > 0 " +
                "       OR CHARINDEX(@Search, b.Email) > 0) " +
                "ORDER BY CASE WHEN b.Status = N'Pending' THEN 0 ELSE 1 END, u.FullName", connection))
            {
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = searchText;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value =
                    status.HasValue ? (object)status.Value.ToString() : DBNull.Value;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        borrowers.Add((Borrower)UserRepository.Map(reader));
                    }
                }
            }

            return borrowers;
        }

        /// <summary>Finds one borrower, or returns null if there is none.</summary>
        public Borrower GetById(int borrowerId)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                UserRepository.SelectUserSql + "WHERE b.BorrowerId = @BorrowerId", connection))
            {
                command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = borrowerId;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? (Borrower)UserRepository.Map(reader) : null;
                }
            }
        }

        /// <summary>
        /// Saves a borrower's details (not the status). The name is in Users and the rest is
        /// in Borrowers, so both updates run in one transaction.
        /// </summary>
        public void UpdateDetails(Borrower borrower)
        {
            using (SqlConnection connection = connectionFactory.Create())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand command = new SqlCommand(
                            "UPDATE dbo.Users SET FullName = @FullName WHERE UserId = @UserId",
                            connection, transaction))
                        {
                            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = borrower.FullName;
                            command.Parameters.Add("@UserId", SqlDbType.Int).Value = borrower.UserId;
                            command.ExecuteNonQuery();
                        }

                        using (SqlCommand command = new SqlCommand(
                            "UPDATE dbo.Borrowers SET BorrowerCode = @BorrowerCode, Department = @Department, " +
                            "ContactNo = @ContactNo, Email = @Email, MaxItems = @MaxItems " +
                            "WHERE BorrowerId = @BorrowerId", connection, transaction))
                        {
                            command.Parameters.Add("@BorrowerCode", SqlDbType.NVarChar, 30).Value = borrower.BorrowerCode;
                            command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = borrower.Department;
                            command.Parameters.Add("@ContactNo", SqlDbType.NVarChar, 30).Value = borrower.ContactNo;
                            command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = borrower.Email;
                            command.Parameters.Add("@MaxItems", SqlDbType.Int).Value = borrower.MaxItems;
                            command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = borrower.BorrowerId;
                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (SqlException ex) when (UserRepository.IsDuplicateKey(ex))
                    {
                        transaction.Rollback();
                        throw new BusinessRuleException("That Borrower ID is already registered.");
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>Saves only the contact number and email (a borrower editing their own profile).</summary>
        public void UpdateContact(Borrower borrower)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "UPDATE dbo.Borrowers SET ContactNo = @ContactNo, Email = @Email WHERE BorrowerId = @BorrowerId",
                connection))
            {
                command.Parameters.Add("@ContactNo", SqlDbType.NVarChar, 30).Value = borrower.ContactNo;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = borrower.Email;
                command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = borrower.BorrowerId;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Saves a new status and its log row in one transaction. The UPDATE only works if the
        /// status is still <paramref name="oldStatus"/>, so two people cannot both change it.
        /// </summary>
        public void ChangeStatus(Borrower borrower, BorrowerStatus oldStatus, string reason, int changedByUserId)
        {
            using (SqlConnection connection = connectionFactory.Create())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand command = new SqlCommand(
                            "UPDATE dbo.Borrowers SET Status = @NewStatus " +
                            "WHERE BorrowerId = @BorrowerId AND Status = @OldStatus", connection, transaction))
                        {
                            command.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 20).Value = borrower.Status.ToString();
                            command.Parameters.Add("@OldStatus", SqlDbType.NVarChar, 20).Value = oldStatus.ToString();
                            command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = borrower.BorrowerId;

                            if (command.ExecuteNonQuery() == 0)
                            {
                                throw new BusinessRuleException(
                                    "Someone else just changed this borrower. Refresh the list and try again.");
                            }
                        }

                        using (SqlCommand command = new SqlCommand(
                            "INSERT INTO dbo.BorrowerStatusLog (BorrowerId, OldStatus, NewStatus, Reason, ChangedByUserId) " +
                            "VALUES (@BorrowerId, @OldStatus, @NewStatus, @Reason, @ChangedByUserId)",
                            connection, transaction))
                        {
                            command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = borrower.BorrowerId;
                            command.Parameters.Add("@OldStatus", SqlDbType.NVarChar, 20).Value = oldStatus.ToString();
                            command.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 20).Value = borrower.Status.ToString();
                            command.Parameters.Add("@Reason", SqlDbType.NVarChar, 300).Value = reason;
                            command.Parameters.Add("@ChangedByUserId", SqlDbType.Int).Value = changedByUserId;
                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>All status changes of one borrower, newest first.</summary>
        public List<BorrowerStatusLogEntry> GetStatusLog(int borrowerId)
        {
            List<BorrowerStatusLogEntry> entries = new List<BorrowerStatusLogEntry>();

            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT l.OldStatus, l.NewStatus, l.Reason, u.FullName, l.ChangedAt " +
                "FROM dbo.BorrowerStatusLog l " +
                "INNER JOIN dbo.Users u ON u.UserId = l.ChangedByUserId " +
                "WHERE l.BorrowerId = @BorrowerId " +
                "ORDER BY l.LogId DESC", connection))
            {
                command.Parameters.Add("@BorrowerId", SqlDbType.Int).Value = borrowerId;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        entries.Add(new BorrowerStatusLogEntry(
                            (BorrowerStatus)Enum.Parse(typeof(BorrowerStatus), reader.GetString(0)),
                            (BorrowerStatus)Enum.Parse(typeof(BorrowerStatus), reader.GetString(1)),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetDateTime(4)));
                    }
                }
            }

            return entries;
        }
    }
}
