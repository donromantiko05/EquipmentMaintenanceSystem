using System;
using System.Configuration;
using System.Data.SqlClient;

namespace EquipCheckoutMaintenance_System.Data
{
    /// <summary>
    /// Creates connections to the database named "EquipmentDb" in App.config.
    /// Repositories ask this class for a connection instead of knowing the connection string.
    /// </summary>
    public sealed class DbConnectionFactory
    {
        private readonly string connectionString;

        public DbConnectionFactory()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["EquipmentDb"];
            if (settings == null)
            {
                throw new ConfigurationErrorsException(
                    "The connection string \"EquipmentDb\" is missing from App.config.");
            }

            connectionString = settings.ConnectionString;
        }

        /// <summary>Returns a new, closed connection. Use it in a using block.</summary>
        public SqlConnection Create()
        {
            return new SqlConnection(connectionString);
        }

        /// <summary>Runs the given work in one transaction: all of it is saved, or none of it.</summary>
        public void RunInTransaction(Action<SqlConnection, SqlTransaction> work)
        {
            using (SqlConnection connection = Create())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        work(connection, transaction);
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
    }
}
