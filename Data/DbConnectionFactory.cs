using System;
using System.Configuration;
using System.Data.SqlClient;

namespace EquipCheckoutMaintenance_System.Data
{
    // BISAYA: Kini ang tulay sa app ug sa SQL Server. SOLID - S: usa ra iyang trabaho, ang paghimo og connection.
    /// <summary>
    /// Creates connections to the database named "EquipmentDb" in App.config.
    /// Repositories ask this class for a connection instead of knowing the connection string.
    /// </summary>
    public sealed class DbConnectionFactory
    {
        private readonly string connectionString;

        public DbConnectionFactory()
        {
            // BISAYA: Basahon ang connection string nga ginganlan og "EquipmentDb" sa App.config.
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
            // BISAYA: Bag-ong connection kada tawag. Sirado pa ni, busa ang repository ang mo-Open().
            return new SqlConnection(connectionString);
        }

        // BISAYA: Transaction: ma-save tanan, o walay ma-save bisan usa.
        //   Ehemplo: dili mahitabo nga na-save ang checkout pero wala na-update ang equipment.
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
                        // BISAYA: Walay error sa tanang SQL, busa i-save na gyud.
                        transaction.Commit();
                    }
                    catch
                    {
                        // BISAYA: Naay usa nga napakyas, busa ibalik ang tanan sa una.
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
