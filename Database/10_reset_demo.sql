/* =====================================================================
   10_reset_demo.sql - clears the database so the demo can be loaded again.

   WARNING: this permanently deletes all equipment, categories, locations,
   borrowers, staff accounts, bookings, returns and maintenance records.
   Use it only on a demo database. The app itself never deletes history.

   It keeps the Admin accounts (with their passwords) and the penalty rule.

   To load a fresh demo (the dates are based on the day you run it):
     1. Close the app
     2. 10_reset_demo.sql   (this file)
     3. 02_seed.sql
     4. 09_demo_data.sql
   ===================================================================== */

SET QUOTED_IDENTIFIER ON;
GO

USE EquipmentDb;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;   -- any error undoes everything

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Role = N'Admin')
BEGIN
    PRINT N'No Admin account found. Nothing was deleted.';
    RETURN;
END;

BEGIN TRANSACTION;

/* Child tables first, because of the foreign keys. */
DELETE FROM dbo.MaintenanceStatusLog;
DELETE FROM dbo.MaintenanceRecords;
DELETE FROM dbo.MaintenanceRequests;
DELETE FROM dbo.DamageReports;
DELETE FROM dbo.CheckoutReminders;
DELETE FROM dbo.ReturnRecords;
DELETE FROM dbo.CheckoutItems;
DELETE FROM dbo.Checkouts;
DELETE FROM dbo.ReservationStatusLog;
DELETE FROM dbo.Reservations;
DELETE FROM dbo.BorrowerRequests;
DELETE FROM dbo.BorrowerStatusLog;
DELETE FROM dbo.Borrowers;
DELETE FROM dbo.EquipmentAccessories;
DELETE FROM dbo.EquipmentHistory;
DELETE FROM dbo.Equipment;
DELETE FROM dbo.EquipmentCategories;
DELETE FROM dbo.Locations;
DELETE FROM dbo.Users WHERE Role <> N'Admin';

/* Start the numbering at 1 again (Users continues after the last Admin).
   Tables that were never used are skipped: they already start at 1. */
DECLARE @LastAdminId INT = (SELECT MAX(UserId) FROM dbo.Users);
DECLARE @Sql NVARCHAR(MAX) = N'';

SELECT @Sql = @Sql + N'DBCC CHECKIDENT (N''dbo.' + t.name + N''', RESEED, '
            + CASE WHEN t.name = N'Users' THEN CAST(@LastAdminId AS NVARCHAR(10)) ELSE N'0' END
            + N') WITH NO_INFOMSGS; '
FROM sys.tables t
INNER JOIN sys.identity_columns i ON i.object_id = t.object_id
WHERE i.last_value IS NOT NULL
  AND t.name <> N'PenaltyRules';

EXEC (@Sql);

COMMIT TRANSACTION;

PRINT N'Database cleared. Now run 02_seed.sql, then 09_demo_data.sql.';
GO
