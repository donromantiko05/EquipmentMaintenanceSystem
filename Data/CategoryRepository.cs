using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System.Data
{
    /// <summary>Loads and saves equipment categories.</summary>
    public class CategoryRepository : NamedItemRepository<EquipmentCategory>
    {
        public CategoryRepository(DbConnectionFactory connectionFactory)
            : base(connectionFactory)
        {
        }

        protected override string TableName
        {
            get { return "dbo.EquipmentCategories"; }
        }

        protected override string IdColumn
        {
            get { return "CategoryId"; }
        }

        protected override EquipmentCategory CreateItem(int id, string name)
        {
            return new EquipmentCategory(id, name);
        }
    }
}
