/* =====================================================================
   Stored procedures for the Equipment Checkout and Maintenance System
   Run this after 01_schema.sql (or after the migrations).

   All three only READ data. They use the same rules as the Reports
   screen, so the numbers match.
   It is safe to run more than once. Needs SQL Server 2016 SP1 or later.
   ===================================================================== */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE EquipmentDb;
GO

/* ---------------------------------------------------------------------
   1. Checkouts that are still out after their due date, the latest first.
      An item that is due today is not overdue yet.
      @Today can be another date, to check what will be overdue then.

      EXEC dbo.GetOverdueCheckouts;
      EXEC dbo.GetOverdueCheckouts @Today = '2026-12-31';
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.GetOverdueCheckouts
    @Today DATE = NULL   -- NULL means the real date
AS
BEGIN
    SET NOCOUNT ON;

    SET @Today = ISNULL(@Today, SYSDATETIME());

    SELECT c.CheckoutId,
           b.BorrowerCode,
           u.FullName AS BorrowerName,
           b.ContactNo,
           e.AssetTag,
           e.Name AS EquipmentName,
           i.Quantity,
           c.DueDate,
           DATEDIFF(DAY, c.DueDate, @Today) AS DaysLate
    FROM dbo.Checkouts c
    INNER JOIN dbo.CheckoutItems i ON i.CheckoutId = c.CheckoutId
    INNER JOIN dbo.Equipment e ON e.EquipmentId = i.EquipmentId
    INNER JOIN dbo.Borrowers b ON b.BorrowerId = c.BorrowerId
    INNER JOIN dbo.Users u ON u.UserId = b.UserId
    WHERE c.Status = N'Active' AND c.DueDate < @Today
    ORDER BY DaysLate DESC, c.CheckoutId;
END;
GO

/* ---------------------------------------------------------------------
   2. The items that were borrowed most often between two dates.
      A checkout counts when the item was out on at least one of the days.

      EXEC dbo.GetMostBorrowedEquipment @FromDate = '2026-12-01', @ToDate = '2026-12-31';
      EXEC dbo.GetMostBorrowedEquipment @FromDate = '2026-12-01', @ToDate = '2026-12-31', @Top = 3;
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.GetMostBorrowedEquipment
    @FromDate DATE,
    @ToDate   DATE,
    @Top      INT = 10,
    @Today    DATE = NULL   -- NULL means the real date
AS
BEGIN
    SET NOCOUNT ON;

    SET @Today = ISNULL(@Today, SYSDATETIME());

    IF @FromDate > @ToDate
        THROW 50001, 'The From date cannot be after the To date.', 1;

    SELECT TOP (@Top)
           e.AssetTag,
           e.Name AS EquipmentName,
           g.Name AS Category,
           COUNT(*) AS TimesBorrowed,
           SUM(i.Quantity) AS UnitsBorrowed
    FROM dbo.Checkouts c
    INNER JOIN dbo.CheckoutItems i ON i.CheckoutId = c.CheckoutId
    INNER JOIN dbo.Equipment e ON e.EquipmentId = i.EquipmentId
    INNER JOIN dbo.EquipmentCategories g ON g.CategoryId = e.CategoryId
    LEFT JOIN dbo.ReturnRecords r ON r.CheckoutId = c.CheckoutId
    WHERE CAST(c.CheckoutDate AS DATE) <= @ToDate
      -- No return yet means that the item is still out today.
      AND ISNULL(CAST(r.ReturnDate AS DATE), @Today) >= @FromDate
    GROUP BY e.EquipmentId, e.AssetTag, e.Name, g.Name
    ORDER BY TimesBorrowed DESC, e.AssetTag;
END;
GO

/* ---------------------------------------------------------------------
   3. What the completed repairs of each item cost, the highest first.

      EXEC dbo.GetMaintenanceCostPerItem;
      EXEC dbo.GetMaintenanceCostPerItem @FromDate = '2026-12-01', @ToDate = '2026-12-31';
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.GetMaintenanceCostPerItem
    @FromDate DATE = NULL,   -- NULL means no limit
    @ToDate   DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate > @ToDate
        THROW 50001, 'The From date cannot be after the To date.', 1;

    SELECT e.AssetTag,
           e.Name AS EquipmentName,
           COUNT(*) AS Repairs,
           SUM(m.Cost) AS TotalCost,
           MAX(m.CompletedOn) AS LastCompletedOn
    FROM dbo.MaintenanceRecords m
    INNER JOIN dbo.MaintenanceRequests q ON q.RequestId = m.RequestId
    INNER JOIN dbo.Equipment e ON e.EquipmentId = q.EquipmentId
    WHERE (@FromDate IS NULL OR m.CompletedOn >= @FromDate)
      AND (@ToDate IS NULL OR m.CompletedOn <= @ToDate)
    GROUP BY e.EquipmentId, e.AssetTag, e.Name
    ORDER BY TotalCost DESC, e.AssetTag;
END;
GO
