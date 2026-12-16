/* =====================================================================
   Seed data: categories, locations and 10 sample items.
   Run after 01_schema.sql (new database) or 05_migration_equipment.sql.
   It is safe to run more than once: it only adds what is missing.

   The sample items need an Admin account for their history rows. On a new
   database, start the app once first (it creates the Admin), then run this.
   ===================================================================== */

SET QUOTED_IDENTIFIER ON;
GO

USE EquipmentDb;
GO

INSERT INTO dbo.EquipmentCategories (Name)
SELECT v.Name
FROM (VALUES
    (N'Cameras & Photography'), (N'Laptops & Computers'), (N'Audio Equipment'),
    (N'Projectors & Displays'), (N'Lab Instruments'), (N'Power Tools'), (N'Networking')) v (Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.EquipmentCategories c WHERE c.Name = v.Name);

INSERT INTO dbo.Locations (Name)
SELECT v.Name
FROM (VALUES
    (N'Main Storage Room'), (N'AV Room 101'), (N'IT Office'),
    (N'Science Lab B'), (N'Engineering Workshop')) v (Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Locations l WHERE l.Name = v.Name);
GO

/* Sample items. They are only added while the Equipment table is empty. */
DECLARE @AdminId INT = (SELECT MIN(UserId) FROM dbo.Users WHERE Role = N'Admin');

IF @AdminId IS NULL
    PRINT N'No Admin account yet: start the app once, then run this script again for the sample items.';
ELSE IF NOT EXISTS (SELECT 1 FROM dbo.Equipment)
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    INSERT INTO dbo.Equipment
        (AssetTag, Name, CategoryId, LocationId, Brand, Model, SerialNumber,
         PurchaseDate, Cost, WarrantyExpiry, QuantityOnHand, Condition, Description)
    SELECT v.AssetTag, v.Name, c.CategoryId, l.LocationId, v.Brand, v.Model, v.SerialNumber,
           v.PurchaseDate, v.Cost, v.WarrantyExpiry, v.Quantity, v.Condition, v.Description
    FROM (VALUES
        (N'EQ-0001', N'Canon EOS 90D DSLR Camera', N'Cameras & Photography', N'Main Storage Room', N'Canon', N'EOS 90D', N'CN90D-48213', '20250610', 62000, '20270610', 1, N'Excellent', N'DSLR body with 18-135mm lens, battery and charger.'),
        (N'EQ-0002', N'Dell Latitude 5440 Laptop', N'Laptops & Computers', N'IT Office', N'Dell', N'Latitude 5440', N'DL5440-77120', '20250115', 58500, '20280115', 1, N'Good', N'14-inch laptop with charger.'),
        (N'EQ-0003', N'Epson EB-X51 Projector', N'Projectors & Displays', N'AV Room 101', N'Epson', N'EB-X51', N'EPX51-30981', '20240820', 27500, '20260820', 1, N'Good', N'XGA projector with remote and power cable.'),
        (N'EQ-0004', N'Shure SM58 Microphone', N'Audio Equipment', N'AV Room 101', N'Shure', N'SM58', NULL, '20240305', 6500, NULL, 6, N'Good', N'Wired vocal microphones.'),
        (N'EQ-0005', N'Fluke 117 Digital Multimeter', N'Lab Instruments', N'Science Lab B', N'Fluke', N'117', N'FL117-55620', '20230918', 14200, '20260918', 1, N'Good', N'Multimeter with test leads.'),
        (N'EQ-0006', N'Bosch GSB 18V Cordless Drill', N'Power Tools', N'Engineering Workshop', N'Bosch', N'GSB 18V-55', N'BS18-90234', '20230222', 9800, '20250222', 1, N'Fair', N'Cordless drill with two batteries.'),
        (N'EQ-0007', N'Sony ZV-E10 Mirrorless Camera', N'Cameras & Photography', N'Main Storage Room', N'Sony', N'ZV-E10', N'SNZV-66012', '20250610', 41000, '20270610', 1, N'Good', N'Mirrorless camera with 16-50mm lens.'),
        (N'EQ-0008', N'Cisco Catalyst 2960 Switch', N'Networking', N'IT Office', N'Cisco', N'WS-C2960', N'CS2960-21477', '20220711', 18500, NULL, 1, N'Good', N'24-port switch for networking classes.'),
        (N'EQ-0009', N'HDMI Cable 2 m', N'Projectors & Displays', N'AV Room 101', NULL, NULL, NULL, '20250801', 250, NULL, 12, N'Good', N'Identical cables tracked by quantity.'),
        (N'EQ-0010', N'AA Batteries', N'Audio Equipment', N'Main Storage Room', NULL, NULL, NULL, '20260901', 25, NULL, 40, N'Excellent', N'Consumable: use Stock Adjustment when batteries are used up.')
    ) v (AssetTag, Name, Category, Location, Brand, Model, SerialNumber,
         PurchaseDate, Cost, WarrantyExpiry, Quantity, Condition, Description)
    INNER JOIN dbo.EquipmentCategories c ON c.Name = v.Category
    INNER JOIN dbo.Locations l ON l.Name = v.Location;

    INSERT INTO dbo.EquipmentHistory (EquipmentId, EventType, NewValue, Reason, EventDate, RecordedByUserId)
    SELECT EquipmentId, N'Acquisition', CONCAT(N'Quantity ', QuantityOnHand), N'Sample data', PurchaseDate, @AdminId
    FROM dbo.Equipment;

    COMMIT TRANSACTION;
END;
GO

/* Accessories of the sample items. They are only added while the table is empty. */
IF NOT EXISTS (SELECT 1 FROM dbo.EquipmentAccessories)
    INSERT INTO dbo.EquipmentAccessories (EquipmentId, Name)
    SELECT e.EquipmentId, v.Accessory
    FROM (VALUES
        (N'EQ-0001', N'Canon EOS 90D DSLR Camera', N'18-135mm lens'),
        (N'EQ-0001', N'Canon EOS 90D DSLR Camera', N'Battery'),
        (N'EQ-0001', N'Canon EOS 90D DSLR Camera', N'Charger'),
        (N'EQ-0002', N'Dell Latitude 5440 Laptop', N'Charger'),
        (N'EQ-0003', N'Epson EB-X51 Projector', N'Remote'),
        (N'EQ-0003', N'Epson EB-X51 Projector', N'Power cable'),
        (N'EQ-0005', N'Fluke 117 Digital Multimeter', N'Test leads'),
        (N'EQ-0006', N'Bosch GSB 18V Cordless Drill', N'Battery 1'),
        (N'EQ-0006', N'Bosch GSB 18V Cordless Drill', N'Battery 2'),
        (N'EQ-0007', N'Sony ZV-E10 Mirrorless Camera', N'16-50mm lens')
    ) v (AssetTag, Name, Accessory)
    INNER JOIN dbo.Equipment e ON e.AssetTag = v.AssetTag AND e.Name = v.Name;
GO
