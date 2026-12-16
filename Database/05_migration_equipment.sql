/* =====================================================================
   Migration: equipment catalog and inventory
   Run this on an EXISTING EquipmentDb. It only adds four new tables,
   so no current data is changed or lost. It is safe to run more than once.
   Run 02_seed.sql after it to fill the category and location lists.

   A brand-new database does not need this file: 01_schema.sql already
   contains the same tables. Keep the two files the same.
   ===================================================================== */

SET QUOTED_IDENTIFIER ON;
GO

USE EquipmentDb;
GO

/* ---------------------------------------------------------------------
   EquipmentCategories and Locations: the lists used by the catalog.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.EquipmentCategories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EquipmentCategories
    (
        CategoryId  INT IDENTITY(1,1) NOT NULL,
        Name        NVARCHAR(100)     NOT NULL,

        CONSTRAINT PK_EquipmentCategories PRIMARY KEY (CategoryId),
        CONSTRAINT UQ_EquipmentCategories_Name UNIQUE (Name)
    );
END;
GO

IF OBJECT_ID(N'dbo.Locations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Locations
    (
        LocationId  INT IDENTITY(1,1) NOT NULL,
        Name        NVARCHAR(100)     NOT NULL,

        CONSTRAINT PK_Locations PRIMARY KEY (LocationId),
        CONSTRAINT UQ_Locations_Name UNIQUE (Name)
    );
END;
GO

/* ---------------------------------------------------------------------
   Equipment: one row per asset tag. Never deleted: old items are Retired.
   An item with a serial number is one physical unit, so its quantity is
   at most 1. Identical or consumable items have no serial number and can
   have any quantity.
   RowVersion changes by itself on every update. The app uses it to notice
   that someone else changed the item first.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Equipment', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Equipment
    (
        EquipmentId     INT IDENTITY(1,1) NOT NULL,
        AssetTag        NVARCHAR(30)      NOT NULL,
        Name            NVARCHAR(100)     NOT NULL,
        Description     NVARCHAR(1000)    NULL,
        CategoryId      INT               NOT NULL,
        LocationId      INT               NOT NULL,
        Brand           NVARCHAR(50)      NULL,
        Model           NVARCHAR(50)      NULL,
        SerialNumber    NVARCHAR(50)      NULL,
        PurchaseDate    DATE              NULL,
        Cost            DECIMAL(12,2)     NOT NULL CONSTRAINT DF_Equipment_Cost DEFAULT (0),
        WarrantyExpiry  DATE              NULL,
        PhotoPath       NVARCHAR(260)     NULL,   -- file name inside the app's Photos folder
        QuantityOnHand  INT               NOT NULL CONSTRAINT DF_Equipment_Quantity DEFAULT (1),
        Condition       NVARCHAR(20)      NOT NULL,
        Status          NVARCHAR(20)      NOT NULL CONSTRAINT DF_Equipment_Status DEFAULT (N'Available'),
        RowVersion      ROWVERSION        NOT NULL,

        CONSTRAINT PK_Equipment PRIMARY KEY (EquipmentId),
        CONSTRAINT UQ_Equipment_AssetTag UNIQUE (AssetTag),
        CONSTRAINT FK_Equipment_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.EquipmentCategories (CategoryId),
        CONSTRAINT FK_Equipment_Locations FOREIGN KEY (LocationId) REFERENCES dbo.Locations (LocationId),
        CONSTRAINT CK_Equipment_Condition CHECK
            (Condition IN (N'Excellent', N'Good', N'Fair', N'Poor', N'Damaged')),
        CONSTRAINT CK_Equipment_Status CHECK
            (Status IN (N'Available', N'Reserved', N'CheckedOut', N'UnderMaintenance', N'Lost', N'Retired')),
        CONSTRAINT CK_Equipment_Quantity CHECK
            (QuantityOnHand >= 0 AND (SerialNumber IS NULL OR QuantityOnHand <= 1)),
        CONSTRAINT CK_Equipment_Cost CHECK (Cost >= 0),
        CONSTRAINT CK_Equipment_Warranty CHECK (WarrantyExpiry >= PurchaseDate)
    );

    CREATE INDEX IX_Equipment_CategoryId ON dbo.Equipment (CategoryId);
    CREATE INDEX IX_Equipment_LocationId ON dbo.Equipment (LocationId);

    -- Serial numbers are unique, but many items may have none.
    CREATE UNIQUE INDEX UX_Equipment_SerialNumber ON dbo.Equipment (SerialNumber)
        WHERE SerialNumber IS NOT NULL;
END;
GO

/* ---------------------------------------------------------------------
   EquipmentHistory: one row for every acquisition, transfer, stock change,
   write-off, condition change and status change. Insert-only.
   EventDate is when it happened; RecordedAt is when it was typed in.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.EquipmentHistory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EquipmentHistory
    (
        HistoryId         INT IDENTITY(1,1) NOT NULL,
        EquipmentId       INT               NOT NULL,
        EventType         NVARCHAR(20)      NOT NULL,
        OldValue          NVARCHAR(100)     NULL,
        NewValue          NVARCHAR(100)     NOT NULL,
        Reason            NVARCHAR(300)     NOT NULL,
        EventDate         DATE              NOT NULL,
        RecordedByUserId  INT               NOT NULL,
        RecordedAt        DATETIME2(0)      NOT NULL CONSTRAINT DF_EquipmentHistory_RecordedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_EquipmentHistory PRIMARY KEY (HistoryId),
        CONSTRAINT FK_EquipmentHistory_Equipment FOREIGN KEY (EquipmentId) REFERENCES dbo.Equipment (EquipmentId),
        CONSTRAINT FK_EquipmentHistory_Users FOREIGN KEY (RecordedByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_EquipmentHistory_EventType CHECK (EventType IN
            (N'Acquisition', N'Transfer', N'StockAdjustment', N'WriteOff', N'ConditionChange', N'StatusChange', N'Checkout')),
        CONSTRAINT CK_EquipmentHistory_Reason CHECK (LEN(LTRIM(RTRIM(Reason))) > 0)
    );

    CREATE INDEX IX_EquipmentHistory_EquipmentId ON dbo.EquipmentHistory (EquipmentId, HistoryId);
END;
GO
