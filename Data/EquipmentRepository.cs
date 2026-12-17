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
    /// Finds and saves equipment. An item and its new history rows are always saved
    /// in one transaction, so either both are stored or neither is.
    /// </summary>
    public class EquipmentRepository
    {
        private const string SelectEquipmentSql =
            "SELECT e.EquipmentId, e.AssetTag, e.Name, e.Description, e.CategoryId, c.Name AS CategoryName, " +
            "       e.LocationId, l.Name AS LocationName, e.Brand, e.Model, e.SerialNumber, e.PurchaseDate, " +
            "       e.Cost, e.WarrantyExpiry, e.PhotoPath, e.QuantityOnHand, e.Condition, e.Status, e.RowVersion " +
            "FROM dbo.Equipment e " +
            "INNER JOIN dbo.EquipmentCategories c ON c.CategoryId = e.CategoryId " +
            "INNER JOIN dbo.Locations l ON l.LocationId = e.LocationId ";

        private readonly DbConnectionFactory connectionFactory;

        public EquipmentRepository(DbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Finds items whose tag, name, brand, model or serial number contains the text.
        /// Empty text or a null filter means "no filter".
        /// </summary>
        public List<Equipment> Search(string searchText, int? categoryId, int? locationId, EquipmentStatus? status,
            EquipmentCondition? condition = null)
        {
            List<Equipment> items = new List<Equipment>();

            // CHARINDEX looks for the exact text, so % and _ are not treated as wildcards.
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                SelectEquipmentSql +
                "WHERE (@CategoryId IS NULL OR e.CategoryId = @CategoryId) " +
                "  AND (@LocationId IS NULL OR e.LocationId = @LocationId) " +
                "  AND (@Status IS NULL OR e.Status = @Status) " +
                "  AND (@Condition IS NULL OR e.Condition = @Condition) " +
                "  AND (@Search = N'' " +
                "       OR CHARINDEX(@Search, e.AssetTag) > 0 " +
                "       OR CHARINDEX(@Search, e.Name) > 0 " +
                "       OR CHARINDEX(@Search, e.Brand) > 0 " +
                "       OR CHARINDEX(@Search, e.Model) > 0 " +
                "       OR CHARINDEX(@Search, e.SerialNumber) > 0) " +
                "ORDER BY e.AssetTag", connection))
            {
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = searchText;
                command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = ToDb(categoryId);
                command.Parameters.Add("@LocationId", SqlDbType.Int).Value = ToDb(locationId);
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value =
                    status.HasValue ? (object)status.Value.ToString() : DBNull.Value;
                command.Parameters.Add("@Condition", SqlDbType.NVarChar, 20).Value =
                    condition.HasValue ? (object)condition.Value.ToString() : DBNull.Value;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(Map(reader));
                    }
                }
            }

            return items;
        }

        /// <summary>Finds one item, or returns null if there is none.</summary>
        public Equipment GetById(int equipmentId)
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                SelectEquipmentSql + "WHERE e.EquipmentId = @EquipmentId", connection))
            {
                command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = equipmentId;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        /// <summary>The highest number used in tags like EQ-0012, or 0 if there are none.</summary>
        public int GetHighestTagNumber()
        {
            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(AssetTag, 4, 6) AS INT)), 0) " +
                "FROM dbo.Equipment WHERE AssetTag LIKE N'EQ-[0-9]%'", connection))
            {
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        /// <summary>Saves a new item and its Acquisition entry. Returns the new EquipmentId.</summary>
        public int Add(Equipment equipment)
        {
            int equipmentId = 0;

            SaveInTransaction((connection, transaction) =>
            {
                AddNewLists(connection, transaction, equipment);
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO dbo.Equipment (AssetTag, Name, Description, CategoryId, LocationId, Brand, Model, " +
                    "SerialNumber, PurchaseDate, Cost, WarrantyExpiry, PhotoPath, QuantityOnHand, Condition, Status) " +
                    "OUTPUT INSERTED.EquipmentId " +
                    "VALUES (@AssetTag, @Name, @Description, @CategoryId, @LocationId, @Brand, @Model, " +
                    "@SerialNumber, @PurchaseDate, @Cost, @WarrantyExpiry, @PhotoPath, @Quantity, @Condition, @Status)",
                    connection, transaction))
                {
                    command.Parameters.Add("@AssetTag", SqlDbType.NVarChar, 30).Value = equipment.AssetTag;
                    AddValueParameters(command, equipment);
                    equipmentId = (int)command.ExecuteScalar();
                }

                InsertHistory(connection, transaction, equipmentId, equipment.NewHistory);
            });

            return equipmentId;
        }

        /// <summary>
        /// Saves a changed item and its new history rows. The UPDATE only works if the
        /// RowVersion is still the same, so two people cannot overwrite each other.
        /// </summary>
        public void Update(Equipment equipment)
        {
            SaveInTransaction((connection, transaction) =>
            {
                AddNewLists(connection, transaction, equipment);
                SaveChanges(connection, transaction, equipment);
            });
        }

        /// <summary>
        /// Adds the item's category and location when they are new. This is in the same transaction,
        /// so nothing is added when the item itself cannot be saved.
        /// </summary>
        private static void AddNewLists(SqlConnection connection, SqlTransaction transaction, Equipment equipment)
        {
            if (equipment.Category.Id == 0)
            {
                equipment.Category.SetNewId(InsertName(connection, transaction,
                    "INSERT INTO dbo.EquipmentCategories (Name) OUTPUT INSERTED.CategoryId VALUES (@Name)",
                    equipment.Category.Name));
            }

            if (equipment.Location.Id == 0)
            {
                equipment.Location.SetNewId(InsertName(connection, transaction,
                    "INSERT INTO dbo.Locations (Name) OUTPUT INSERTED.LocationId VALUES (@Name)",
                    equipment.Location.Name));
            }
        }

        private static int InsertName(SqlConnection connection, SqlTransaction transaction, string sql, string name)
        {
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
                return (int)command.ExecuteScalar();
            }
        }

        // BISAYA: Ang RowVersion mausab kada save. Kung naay laing tawo nga naka-una og usab sa item,
        //   dili na magkapareho ang RowVersion, 0 ka row ang ma-update, ug dili ma-save ang ato.
        /// <summary>
        /// The same save, inside a transaction that was already started. Reservations and checkouts
        /// use it, so a booking and its equipment are saved together.
        /// </summary>
        internal static void SaveChanges(SqlConnection connection, SqlTransaction transaction, Equipment equipment)
        {
            using (SqlCommand command = new SqlCommand(
                "UPDATE dbo.Equipment SET Name = @Name, Description = @Description, CategoryId = @CategoryId, " +
                "LocationId = @LocationId, Brand = @Brand, Model = @Model, SerialNumber = @SerialNumber, " +
                "PurchaseDate = @PurchaseDate, Cost = @Cost, WarrantyExpiry = @WarrantyExpiry, " +
                "PhotoPath = @PhotoPath, QuantityOnHand = @Quantity, Condition = @Condition, Status = @Status " +
                "WHERE EquipmentId = @EquipmentId AND RowVersion = @RowVersion", connection, transaction))
            {
                command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = equipment.EquipmentId;
                command.Parameters.Add("@RowVersion", SqlDbType.Timestamp).Value = equipment.RowVersion;
                AddValueParameters(command, equipment);

                if (command.ExecuteNonQuery() == 0)
                {
                    throw new BusinessRuleException(
                        "Someone else just changed this item. Refresh the list and try again.");
                }
            }

            InsertHistory(connection, transaction, equipment.EquipmentId, equipment.NewHistory);
        }

        /// <summary>The names of the things that belong with an item, in the order they were added.</summary>
        public List<string> GetAccessories(int equipmentId)
        {
            List<string> names = new List<string>();

            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT Name FROM dbo.EquipmentAccessories WHERE EquipmentId = @EquipmentId ORDER BY AccessoryId",
                connection))
            {
                command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = equipmentId;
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

        /// <summary>
        /// Replaces the accessory list of an item. This is only a checklist: what was missing at a
        /// return is stored with that return, so no history is lost.
        /// </summary>
        public void SetAccessories(int equipmentId, List<string> names)
        {
            connectionFactory.RunInTransaction((connection, transaction) =>
            {
                using (SqlCommand command = new SqlCommand(
                    "DELETE FROM dbo.EquipmentAccessories WHERE EquipmentId = @EquipmentId", connection, transaction))
                {
                    command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = equipmentId;
                    command.ExecuteNonQuery();
                }

                foreach (string name in names)
                {
                    using (SqlCommand command = new SqlCommand(
                        "INSERT INTO dbo.EquipmentAccessories (EquipmentId, Name) VALUES (@EquipmentId, @Name)",
                        connection, transaction))
                    {
                        command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = equipmentId;
                        command.Parameters.Add("@Name", SqlDbType.NVarChar, 60).Value = name;
                        command.ExecuteNonQuery();
                    }
                }
            });
        }

        /// <summary>Everything that happened to one item, newest first.</summary>
        public List<EquipmentHistoryEntry> GetHistory(int equipmentId)
        {
            List<EquipmentHistoryEntry> entries = new List<EquipmentHistoryEntry>();

            using (SqlConnection connection = connectionFactory.Create())
            using (SqlCommand command = new SqlCommand(
                "SELECT h.EventType, h.OldValue, h.NewValue, h.Reason, h.EventDate, h.RecordedByUserId, u.FullName " +
                "FROM dbo.EquipmentHistory h " +
                "INNER JOIN dbo.Users u ON u.UserId = h.RecordedByUserId " +
                "WHERE h.EquipmentId = @EquipmentId " +
                "ORDER BY h.HistoryId DESC", connection))
            {
                command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = equipmentId;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        entries.Add(new EquipmentHistoryEntry(
                            (EquipmentEventType)Enum.Parse(typeof(EquipmentEventType), reader.GetString(0)),
                            reader.IsDBNull(1) ? null : reader.GetString(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetDateTime(4),
                            reader.GetInt32(5),
                            reader.GetString(6)));
                    }
                }
            }

            return entries;
        }

        /// <summary>Runs a save and explains duplicate tags and serial numbers in plain words.</summary>
        private void SaveInTransaction(Action<SqlConnection, SqlTransaction> work)
        {
            try
            {
                connectionFactory.RunInTransaction(work);
            }
            catch (SqlException ex) when (UserRepository.IsDuplicateKey(ex))
            {
                if (ex.Message.Contains("UQ_Equipment_AssetTag"))
                {
                    throw new DuplicateAssetTagException();
                }

                throw new BusinessRuleException(ex.Message.Contains("UX_Equipment_SerialNumber")
                    ? "Another item already has that serial number."
                    : "Someone else just added that category or location. Please save again.");
            }
        }

        private static void InsertHistory(SqlConnection connection, SqlTransaction transaction,
            int equipmentId, IEnumerable<EquipmentHistoryEntry> entries)
        {
            foreach (EquipmentHistoryEntry entry in entries)
            {
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO dbo.EquipmentHistory " +
                    "(EquipmentId, EventType, OldValue, NewValue, Reason, EventDate, RecordedByUserId) " +
                    "VALUES (@EquipmentId, @EventType, @OldValue, @NewValue, @Reason, @EventDate, @RecordedByUserId)",
                    connection, transaction))
                {
                    command.Parameters.Add("@EquipmentId", SqlDbType.Int).Value = equipmentId;
                    command.Parameters.Add("@EventType", SqlDbType.NVarChar, 20).Value = entry.EventType.ToString();
                    command.Parameters.Add("@OldValue", SqlDbType.NVarChar, 100).Value = ToDb(entry.OldValue);
                    command.Parameters.Add("@NewValue", SqlDbType.NVarChar, 100).Value = entry.NewValue;
                    command.Parameters.Add("@Reason", SqlDbType.NVarChar, 300).Value = entry.Reason;
                    command.Parameters.Add("@EventDate", SqlDbType.Date).Value = entry.EventDate;
                    command.Parameters.Add("@RecordedByUserId", SqlDbType.Int).Value = entry.RecordedByUserId;
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>The parameters that INSERT and UPDATE have in common.</summary>
        private static void AddValueParameters(SqlCommand command, Equipment equipment)
        {
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = equipment.Name;
            command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = ToDb(equipment.Description);
            command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = equipment.Category.Id;
            command.Parameters.Add("@LocationId", SqlDbType.Int).Value = equipment.Location.Id;
            command.Parameters.Add("@Brand", SqlDbType.NVarChar, 50).Value = ToDb(equipment.Brand);
            command.Parameters.Add("@Model", SqlDbType.NVarChar, 50).Value = ToDb(equipment.Model);
            command.Parameters.Add("@SerialNumber", SqlDbType.NVarChar, 50).Value = ToDb(equipment.SerialNumber);
            command.Parameters.Add("@PurchaseDate", SqlDbType.Date).Value = ToDb(equipment.PurchaseDate);
            command.Parameters.Add("@Cost", SqlDbType.Decimal).Value = equipment.Cost;
            command.Parameters["@Cost"].Precision = 12;
            command.Parameters["@Cost"].Scale = 2;
            command.Parameters.Add("@WarrantyExpiry", SqlDbType.Date).Value = ToDb(equipment.WarrantyExpiry);
            command.Parameters.Add("@PhotoPath", SqlDbType.NVarChar, 260).Value = ToDb(equipment.PhotoPath);
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = equipment.QuantityOnHand;
            command.Parameters.Add("@Condition", SqlDbType.NVarChar, 20).Value = equipment.Condition.ToString();
            command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = equipment.Status.ToString();
        }

        private static object ToDb(object value)
        {
            return value ?? DBNull.Value;
        }

        /// <summary>Builds an Equipment object from the current row. "as" turns a database NULL into null.</summary>
        private static Equipment Map(SqlDataReader reader)
        {
            EquipmentDetails details = new EquipmentDetails
            {
                Name = (string)reader["Name"],
                Description = reader["Description"] as string,
                Category = new EquipmentCategory((int)reader["CategoryId"], (string)reader["CategoryName"]),
                Brand = reader["Brand"] as string,
                Model = reader["Model"] as string,
                SerialNumber = reader["SerialNumber"] as string,
                PurchaseDate = reader["PurchaseDate"] as DateTime?,
                Cost = (decimal)reader["Cost"],
                WarrantyExpiry = reader["WarrantyExpiry"] as DateTime?,
                PhotoPath = reader["PhotoPath"] as string
            };

            return new Equipment(
                (int)reader["EquipmentId"],
                (string)reader["AssetTag"],
                details,
                new Location((int)reader["LocationId"], (string)reader["LocationName"]),
                (int)reader["QuantityOnHand"],
                (EquipmentCondition)Enum.Parse(typeof(EquipmentCondition), (string)reader["Condition"]),
                (EquipmentStatus)Enum.Parse(typeof(EquipmentStatus), (string)reader["Status"]),
                (byte[])reader["RowVersion"]);
        }
    }
}
