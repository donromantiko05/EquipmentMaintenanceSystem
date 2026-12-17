using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Data
{
    // BISAYA: Parehong SQL para sa CategoryRepository ug LocationRepository.
    //   Ang <T> (generic) mao ang klase sa item. Ang anak ra ang mosulti kung unsa nga table ang gamiton.
    /// <summary>
    /// Shared SQL for lists with only an ID and a name. The subclasses say which table to use and
    /// how to build the object (Template Method pattern). The table and column names are
    /// constants in those classes, never user input, so joining them into the SQL is safe.
    /// </summary>
    public abstract class NamedItemRepository<T> where T : NamedItem
    {
        private readonly DbConnectionFactory connectionFactory;

        protected NamedItemRepository(DbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }

        protected abstract string TableName { get; }
        protected abstract string IdColumn { get; }
        protected abstract T CreateItem(int id, string name);

        public List<T> GetAll()
        {
            List<T> items = new List<T>();

            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT " + IdColumn + ", Name FROM " + TableName + " ORDER BY Name", connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(CreateItem(reader.GetInt32(0), reader.GetString(1)));
                    }
                }
            }

            return items;
        }

        public void Add(string name)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO " + TableName + " (Name) VALUES (@Name)", connection))
            {
                Save(connection, command, name);
            }
        }

        public void Rename(int id, string name)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "UPDATE " + TableName + " SET Name = @Name WHERE " + IdColumn + " = @Id", connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                Save(connection, command, name);
            }
        }

        private static void Save(SqlConnection connection, SqlCommand command, string name)
        {
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
            connection.Open();

            try
            {
                command.ExecuteNonQuery();
            }
            catch (SqlException ex) when (UserRepository.IsDuplicateKey(ex))
            {
                throw new BusinessRuleException("\"" + name + "\" is already in the list.");
            }
        }
    }
}
