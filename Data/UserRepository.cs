using System;
using System.Data;
using System.Data.SqlClient;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Data
{
    // BISAYA: Repository: diri ra makita ang SQL para sa Users ug Borrowers nga table.
    /// <summary>
    /// Reads and writes the Users and Borrowers tables.
    /// All SQL for accounts is here, and every value is passed as a parameter.
    /// </summary>
    public class UserRepository
    {
        // SQL Server error numbers for "duplicate key" (UNIQUE constraint or unique index).
        private const int UniqueConstraintError = 2627;
        private const int UniqueIndexError = 2601;

        // SelectUserSql, Map and IsDuplicateKey are also used by BorrowerRepository.
        internal const string SelectUserSql =
            "SELECT u.UserId, u.Username, u.PasswordHash, u.PasswordSalt, u.FullName, u.Role, u.IsActive, " +
            "       b.BorrowerId, b.BorrowerCode, b.Department, b.ContactNo, b.Email, b.Status, b.MaxItems " +
            "FROM dbo.Users u " +
            "LEFT JOIN dbo.Borrowers b ON b.UserId = u.UserId ";

        private readonly DbConnectionFactory connectionFactory;

        public UserRepository(DbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }

        /// <summary>Finds an account by username, or returns null if there is none.</summary>
        public User GetByUsername(string username)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(SelectUserSql + "WHERE u.Username = @Username", connection))
            {
                // BISAYA: Parameter ang gamit, dili isumpay ang text sa SQL. Proteksyon ni sa SQL injection.
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public bool UsernameExists(string username)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Users WHERE Username = @Username", connection))
            {
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        public bool BorrowerCodeExists(string borrowerCode)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Borrowers WHERE BorrowerCode = @BorrowerCode", connection))
            {
                command.Parameters.Add("@BorrowerCode", SqlDbType.NVarChar, 30).Value = borrowerCode;
                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        public int CountUsers()
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM dbo.Users", connection))
            {
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        /// <summary>Adds an Admin or Staff account (a Users row only). Returns the new UserId.</summary>
        public int AddUser(User user)
        {
            using (SqlConnection connection = connectionFactory.Create())
            {
                connection.Open();
                try
                {
                    return InsertUser(connection, null, user);
                }
                catch (SqlException ex) when (IsDuplicateKey(ex))
                {
                    throw new BusinessRuleException("That username is already taken.");
                }
            }
        }

        /// <summary>
        /// Adds a borrower account: one Users row and its linked Borrowers row.
        /// Both inserts run in one transaction, so either both are saved or neither is.
        /// Returns the new UserId.
        /// </summary>
        public int AddBorrowerAccount(Borrower borrower)
        {
            using (SqlConnection connection = connectionFactory.Create())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int userId = InsertUser(connection, transaction, borrower);
                        InsertBorrower(connection, transaction, borrower, userId);
                        transaction.Commit();
                        return userId;
                    }
                    catch (SqlException ex) when (IsDuplicateKey(ex))
                    {
                        transaction.Rollback();
                        throw new BusinessRuleException("That username or Borrower ID is already taken.");
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static int InsertUser(SqlConnection connection, SqlTransaction transaction, User user)
        {
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Role, IsActive) " +
                "OUTPUT INSERTED.UserId " +
                "VALUES (@Username, @PasswordHash, @PasswordSalt, @FullName, @Role, @IsActive)",
                connection, transaction))
            {
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = user.Username;
                command.Parameters.Add("@PasswordHash", SqlDbType.VarBinary, 32).Value =
                    (object)user.PasswordHash ?? DBNull.Value;
                command.Parameters.Add("@PasswordSalt", SqlDbType.VarBinary, 16).Value =
                    (object)user.PasswordSalt ?? DBNull.Value;
                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = user.FullName;
                command.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = user.Role.ToString();
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = user.IsActive;

                return (int)command.ExecuteScalar();
            }
        }

        private static void InsertBorrower(SqlConnection connection, SqlTransaction transaction,
            Borrower borrower, int userId)
        {
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.Borrowers (BorrowerCode, Department, ContactNo, Email, Status, MaxItems, UserId) " +
                "VALUES (@BorrowerCode, @Department, @ContactNo, @Email, @Status, @MaxItems, @UserId)",
                connection, transaction))
            {
                command.Parameters.Add("@BorrowerCode", SqlDbType.NVarChar, 30).Value = borrower.BorrowerCode;
                command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = borrower.Department;
                command.Parameters.Add("@ContactNo", SqlDbType.NVarChar, 30).Value = borrower.ContactNo;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = borrower.Email;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = borrower.Status.ToString();
                command.Parameters.Add("@MaxItems", SqlDbType.Int).Value = borrower.MaxItems;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                command.ExecuteNonQuery();
            }
        }

        /// <summary>Turns one row of <see cref="SelectUserSql"/> into the right User subclass.</summary>
        internal static User Map(SqlDataReader reader)
        {
            int userId = reader.GetInt32(reader.GetOrdinal("UserId"));
            string username = reader.GetString(reader.GetOrdinal("Username"));
            string fullName = reader.GetString(reader.GetOrdinal("FullName"));
            bool isActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
            UserRole role = (UserRole)Enum.Parse(typeof(UserRole), reader.GetString(reader.GetOrdinal("Role")));

            User user;
            switch (role)
            {
                case UserRole.Admin:
                    // BISAYA: Depende sa Role sa database, lain-lain nga class ang himoon: Admin, Staff o Borrower.
                    //   Human ani, "User" na lang ang ila tanan sa ubang bahin sa system.
                    user = new Admin(userId, username, fullName, isActive);
                    break;

                case UserRole.Staff:
                    user = new Staff(userId, username, fullName, isActive);
                    break;

                default:
                    int borrowerIdOrdinal = reader.GetOrdinal("BorrowerId");
                    if (reader.IsDBNull(borrowerIdOrdinal))
                    {
                        throw new DataException("Borrower account \"" + username + "\" has no Borrowers row.");
                    }

                    user = new Borrower(
                        userId,
                        username,
                        fullName,
                        isActive,
                        reader.GetInt32(borrowerIdOrdinal),
                        reader.GetString(reader.GetOrdinal("BorrowerCode")),
                        reader.GetString(reader.GetOrdinal("Department")),
                        reader.GetString(reader.GetOrdinal("ContactNo")),
                        reader.GetString(reader.GetOrdinal("Email")),
                        (BorrowerStatus)Enum.Parse(typeof(BorrowerStatus), reader.GetString(reader.GetOrdinal("Status"))),
                        reader.GetInt32(reader.GetOrdinal("MaxItems")));
                    break;
            }

            int hashOrdinal = reader.GetOrdinal("PasswordHash");
            int saltOrdinal = reader.GetOrdinal("PasswordSalt");
            if (!reader.IsDBNull(hashOrdinal) && !reader.IsDBNull(saltOrdinal))
            {
                user.SetPasswordHash((byte[])reader[hashOrdinal], (byte[])reader[saltOrdinal]);
            }

            return user;
        }

        internal static bool IsDuplicateKey(SqlException ex)
        {
            return ex.Number == UniqueConstraintError || ex.Number == UniqueIndexError;
        }
    }
}
