using System;
using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: SOLID - S: rules sa equipment ra (add, edit, stock, retire). Ang Admin ra ang maka-usab.
    /// <summary>
    /// Business rules for the equipment catalog and inventory. Every method receives the
    /// logged-in user (actor) and checks their permission here, so hiding a button is
    /// never the only protection.
    /// </summary>
    public class EquipmentManager
    {
        public const int MaxReasonLength = 300;

        private const int MaxAccessories = 15;

        private readonly EquipmentRepository equipmentRepository;
        private readonly CategoryRepository categoryRepository;
        private readonly LocationRepository locationRepository;
        private readonly BookingRepository bookingRepository;

        public EquipmentManager(EquipmentRepository equipmentRepository,
            CategoryRepository categoryRepository, LocationRepository locationRepository,
            BookingRepository bookingRepository)
        {
            this.equipmentRepository = equipmentRepository;
            this.categoryRepository = categoryRepository;
            this.locationRepository = locationRepository;
            this.bookingRepository = bookingRepository;
        }

        /// <summary>Everyone: finds equipment. A null filter means "all".</summary>
        public List<Equipment> Search(User actor, string searchText, int? categoryId, int? locationId,
            EquipmentStatus? status, EquipmentCondition? condition = null)
        {
            RequireCatalogAccess(actor);
            return equipmentRepository.Search(Trim(searchText), categoryId, locationId, status, condition);
        }

        /// <summary>Everyone: the category list, sorted by name.</summary>
        public List<EquipmentCategory> GetCategories(User actor)
        {
            RequireCatalogAccess(actor);
            return categoryRepository.GetAll();
        }

        /// <summary>Everyone: the storage location list, sorted by name.</summary>
        public List<Location> GetLocations(User actor)
        {
            RequireCatalogAccess(actor);
            return locationRepository.GetAll();
        }

        /// <summary>Admin and Staff: everything that happened to an item.</summary>
        public List<EquipmentHistoryEntry> GetHistory(User actor, int equipmentId)
        {
            RequirePermission(actor != null && actor.CanViewEquipmentHistory);
            return equipmentRepository.GetHistory(equipmentId);
        }

        /// <summary>Admin: the accessories that are checked when the item is returned.</summary>
        public List<string> GetAccessories(User actor, int equipmentId)
        {
            RequireManage(actor);
            return equipmentRepository.GetAccessories(equipmentId);
        }

        /// <summary>Admin: saves the accessory list. Empty lines and repeated names are skipped.</summary>
        public void SetAccessories(User actor, int equipmentId, IEnumerable<string> names)
        {
            RequireManage(actor);
            GetExisting(equipmentId);

            List<string> checkedNames = new List<string>();
            foreach (string name in names)
            {
                string trimmed = Trim(name);
                if (trimmed.Length == 0
                    || checkedNames.Exists(other => string.Equals(other, trimmed, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                UserManager.RequireText(trimmed, "Accessory name", 60);
                checkedNames.Add(trimmed);
            }

            if (checkedNames.Count > MaxAccessories)
            {
                throw new BusinessRuleException("An item can have up to " + MaxAccessories + " accessories.");
            }

            equipmentRepository.SetAccessories(equipmentId, checkedNames);
        }

        /// <summary>Admin: the tag after the highest one in use, for example EQ-0011.</summary>
        public string GetNextAssetTag(User actor)
        {
            RequireManage(actor);
            return "EQ-" + (equipmentRepository.GetHighestTagNumber() + 1).ToString("D4");
        }

        /// <summary>
        /// Admin: adds an item with the next asset tag and returns that tag. A category or location
        /// that does not exist yet is added too. The reason says how the item was acquired.
        /// </summary>
        public string Add(User actor, EquipmentDetails details, string categoryName, string locationName,
            int quantity, EquipmentCondition condition, string reason)
        {
            RequireManage(actor);
            try
            {
                return AddWithNextTag(actor, details, categoryName, locationName, quantity, condition, reason);
            }
            catch (DuplicateAssetTagException)
            {
                // Someone else took the number a moment ago, so try once more with the next one.
                return AddWithNextTag(actor, details, categoryName, locationName, quantity, condition, reason);
            }
        }

        private string AddWithNextTag(User actor, EquipmentDetails details, string categoryName,
            string locationName, int quantity, EquipmentCondition condition, string reason)
        {
            details.Category = FindOrNewCategory(categoryName);
            CheckDetails(details);

            Equipment equipment = Equipment.Acquire(GetNextAssetTag(actor), details,
                FindOrNewLocation(locationName), quantity, condition, CheckReason(reason), actor);
            equipmentRepository.Add(equipment);
            return equipment.AssetTag;
        }

        /// <summary>
        /// Admin: changes an item's details, location and condition.
        /// A reason is required only when the location or condition changes. The asset tag never changes.
        /// </summary>
        public void Update(User actor, int equipmentId, EquipmentDetails details, string categoryName,
            string locationName, EquipmentCondition condition, string reason)
        {
            RequireManage(actor);
            details.Category = FindOrNewCategory(categoryName);
            CheckDetails(details);
            Location location = FindOrNewLocation(locationName);

            Equipment equipment = GetExisting(equipmentId);
            equipment.UpdateDetails(details);

            if (location.Id != equipment.Location.Id || condition != equipment.Condition)
            {
                string checkedReason = CheckReason(reason);
                equipment.Transfer(location, checkedReason, actor);
                equipment.ChangeCondition(condition, checkedReason, actor);
            }

            equipmentRepository.Update(equipment);
        }

        /// <summary>Admin: adds, removes, corrects or writes off units of an item.</summary>
        public void AdjustStock(User actor, int equipmentId, StockAdjustmentType type, int quantity,
            DateTime date, string reason)
        {
            RequireManage(actor);
            string checkedReason = CheckReason(reason);

            if (date.Date > AppClock.Today)
            {
                throw new BusinessRuleException("The adjustment date cannot be in the future.");
            }

            Equipment equipment = GetExisting(equipmentId);
            equipment.AdjustStock(type, quantity, date.Date, checkedReason, actor,
                bookingRepository.GetBookedNow(equipmentId));
            equipmentRepository.Update(equipment);
        }

        /// <summary>Admin: takes an item out of use. It stays in the list as Retired.</summary>
        public void Retire(User actor, int equipmentId, string reason)
        {
            RequireManage(actor);
            string checkedReason = CheckReason(reason);

            Equipment equipment = GetExisting(equipmentId);
            equipment.Retire(checkedReason, actor, bookingRepository.GetBookedNow(equipmentId));
            equipmentRepository.Update(equipment);
        }

        /// <summary>Admin: adds a category.</summary>
        public void AddCategory(User actor, string name)
        {
            RequireManage(actor);
            categoryRepository.Add(CheckListName(name, "Name"));
        }

        /// <summary>Admin: renames a category. Its items keep it.</summary>
        public void RenameCategory(User actor, int categoryId, string name)
        {
            RequireManage(actor);
            categoryRepository.Rename(categoryId, CheckListName(name, "Name"));
        }

        /// <summary>Admin: adds a storage location.</summary>
        public void AddLocation(User actor, string name)
        {
            RequireManage(actor);
            locationRepository.Add(CheckListName(name, "Name"));
        }

        /// <summary>Admin: renames a storage location. Its items stay there.</summary>
        public void RenameLocation(User actor, int locationId, string name)
        {
            RequireManage(actor);
            locationRepository.Rename(locationId, CheckListName(name, "Name"));
        }

        /// <summary>The category with this name, or a new one that is saved together with the item.</summary>
        private EquipmentCategory FindOrNewCategory(string name)
        {
            string checkedName = CheckListName(name, "Category");
            return categoryRepository.GetAll().Find(category => category.HasName(checkedName))
                ?? new EquipmentCategory(0, checkedName);
        }

        private Location FindOrNewLocation(string name)
        {
            string checkedName = CheckListName(name, "Storage location");
            return locationRepository.GetAll().Find(location => location.HasName(checkedName))
                ?? new Location(0, checkedName);
        }

        private Equipment GetExisting(int equipmentId)
        {
            Equipment equipment = equipmentRepository.GetById(equipmentId);
            if (equipment == null)
            {
                throw new BusinessRuleException("That item was not found.");
            }

            return equipment;
        }

        /// <summary>Checks the descriptive fields and turns empty optional text into null.</summary>
        private static void CheckDetails(EquipmentDetails details)
        {
            details.Name = Trim(details.Name);
            UserManager.RequireText(details.Name, "Name", 100);

            details.Description = CheckOptional(details.Description, "Description", 1000);
            details.Brand = CheckOptional(details.Brand, "Brand", 50);
            details.Model = CheckOptional(details.Model, "Model", 50);
            details.SerialNumber = CheckOptional(details.SerialNumber, "Serial number", 50);

            if (details.Cost < 0)
            {
                throw new BusinessRuleException("The cost cannot be negative.");
            }

            if (details.PurchaseDate.HasValue && details.PurchaseDate.Value.Date > AppClock.Today)
            {
                throw new BusinessRuleException("The purchase date cannot be in the future.");
            }

            if (details.PurchaseDate.HasValue && details.WarrantyExpiry.HasValue
                && details.WarrantyExpiry.Value.Date < details.PurchaseDate.Value.Date)
            {
                throw new BusinessRuleException("The warranty cannot end before the purchase date.");
            }
        }

        private static string CheckOptional(string value, string fieldName, int maxLength)
        {
            string trimmed = Trim(value);
            if (trimmed.Length == 0)
            {
                return null;
            }

            UserManager.RequireText(trimmed, fieldName, maxLength);
            return trimmed;
        }

        private static string CheckReason(string reason)
        {
            string trimmed = Trim(reason);
            UserManager.RequireText(trimmed, "Reason", MaxReasonLength);
            return trimmed;
        }

        private static string CheckListName(string name, string fieldName)
        {
            string cleanName = NamedItem.CleanName(name);
            UserManager.RequireText(cleanName, fieldName, 100);
            return cleanName;
        }

        private static void RequireCatalogAccess(User actor)
        {
            RequirePermission(actor != null && actor.CanAccess(AppModule.Catalog));
        }

        private static void RequireManage(User actor)
        {
            RequirePermission(actor != null && actor.CanManageEquipment);
        }

        private static void RequirePermission(bool allowed)
        {
            if (!allowed)
            {
                throw new BusinessRuleException("Your account is not allowed to do this.");
            }
        }

        private static string Trim(string value)
        {
            return (value ?? string.Empty).Trim();
        }
    }
}
