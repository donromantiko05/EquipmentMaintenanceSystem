using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System.Data
{
    /// <summary>Loads and saves storage locations.</summary>
    public class LocationRepository : NamedItemRepository<Location>
    {
        public LocationRepository(DbConnectionFactory connectionFactory)
            : base(connectionFactory)
        {
        }

        protected override string TableName
        {
            get { return "dbo.Locations"; }
        }

        protected override string IdColumn
        {
            get { return "LocationId"; }
        }

        protected override Location CreateItem(int id, string name)
        {
            return new Location(id, name);
        }
    }
}
