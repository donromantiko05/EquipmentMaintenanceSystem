/* =====================================================================
   Migration: reservations and checkouts
   Run this on an EXISTING EquipmentDb, after 05_migration_equipment.sql.
   It adds four tables and lets EquipmentHistory record checkouts.
   No current data is changed or lost. It is safe to run more than once.

   A brand-new database does not need this file: 01_schema.sql already
   contains the same tables. Keep the two files the same.
   ===================================================================== */

SET QUOTED_IDENTIFIER ON;
GO

USE EquipmentDb;
GO

/* Add 'Checkout' to the allowed history events. */
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
               WHERE name = N'CK_EquipmentHistory_EventType' AND definition LIKE N'%''Checkout''%')
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    ALTER TABLE dbo.EquipmentHistory DROP CONSTRAINT CK_EquipmentHistory_EventType;
    ALTER TABLE dbo.EquipmentHistory WITH CHECK ADD CONSTRAINT CK_EquipmentHistory_EventType CHECK (EventType IN
        (N'Acquisition', N'Transfer', N'StockAdjustment', N'WriteOff', N'ConditionChange', N'StatusChange', N'Checkout'));
    COMMIT TRANSACTION;
END;
GO

/* ---------------------------------------------------------------------
   Reservations: a borrower wants a quantity of one item for a period.
   Status: Pending -> Approved or Declined; Approved -> Fulfilled when the
   item is handed over; Pending or Approved -> Cancelled. Never deleted.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Reservations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reservations
    (
        ReservationId    INT IDENTITY(1,1) NOT NULL,
        BorrowerId       INT               NOT NULL,
        EquipmentId      INT               NOT NULL,
        Quantity         INT               NOT NULL,
        PickupDate       DATETIME2(0)      NOT NULL,
        ReturnDate       DATETIME2(0)      NOT NULL,
        Status           NVARCHAR(20)      NOT NULL CONSTRAINT DF_Reservations_Status DEFAULT (N'Pending'),
        CreatedByUserId  INT               NOT NULL,
        CreatedAt        DATETIME2(0)      NOT NULL CONSTRAINT DF_Reservations_CreatedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Reservations PRIMARY KEY (ReservationId),
        CONSTRAINT FK_Reservations_Borrowers FOREIGN KEY (BorrowerId) REFERENCES dbo.Borrowers (BorrowerId),
        CONSTRAINT FK_Reservations_Equipment FOREIGN KEY (EquipmentId) REFERENCES dbo.Equipment (EquipmentId),
        CONSTRAINT FK_Reservations_Users FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_Reservations_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_Reservations_Dates CHECK (ReturnDate > PickupDate),
        CONSTRAINT CK_Reservations_Status CHECK
            (Status IN (N'Pending', N'Approved', N'Declined', N'Cancelled', N'Fulfilled'))
    );

    CREATE INDEX IX_Reservations_EquipmentId ON dbo.Reservations (EquipmentId, Status, PickupDate, ReturnDate);
    CREATE INDEX IX_Reservations_BorrowerId ON dbo.Reservations (BorrowerId, Status);
END;
GO

/* ---------------------------------------------------------------------
   ReservationStatusLog: who changed a reservation's status, when and why.
   Insert-only.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.ReservationStatusLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReservationStatusLog
    (
        LogId            INT IDENTITY(1,1) NOT NULL,
        ReservationId    INT               NOT NULL,
        OldStatus        NVARCHAR(20)      NOT NULL,
        NewStatus        NVARCHAR(20)      NOT NULL,
        Reason           NVARCHAR(300)     NOT NULL,
        ChangedByUserId  INT               NOT NULL,
        ChangedAt        DATETIME2(0)      NOT NULL CONSTRAINT DF_ReservationStatusLog_ChangedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_ReservationStatusLog PRIMARY KEY (LogId),
        CONSTRAINT FK_ReservationStatusLog_Reservations FOREIGN KEY (ReservationId) REFERENCES dbo.Reservations (ReservationId),
        CONSTRAINT FK_ReservationStatusLog_Users FOREIGN KEY (ChangedByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_ReservationStatusLog_Reason CHECK (LEN(LTRIM(RTRIM(Reason))) > 0)
    );

    CREATE INDEX IX_ReservationStatusLog_ReservationId ON dbo.ReservationStatusLog (ReservationId, LogId);
END;
GO

/* ---------------------------------------------------------------------
   Checkouts: equipment handed to a borrower by a staff member.
   ReservationId is empty for a walk-in. Overdue is not stored: it is
   worked out from Status and DueDate. Returning comes in Phase 8.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Checkouts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Checkouts
    (
        CheckoutId      INT IDENTITY(1,1) NOT NULL,
        BorrowerId      INT               NOT NULL,
        ReservationId   INT               NULL,
        CheckoutDate    DATETIME2(0)      NOT NULL,
        DueDate         DATETIME2(0)      NOT NULL,
        IssuedByUserId  INT               NOT NULL,
        Status          NVARCHAR(20)      NOT NULL CONSTRAINT DF_Checkouts_Status DEFAULT (N'Active'),

        CONSTRAINT PK_Checkouts PRIMARY KEY (CheckoutId),
        CONSTRAINT FK_Checkouts_Borrowers FOREIGN KEY (BorrowerId) REFERENCES dbo.Borrowers (BorrowerId),
        CONSTRAINT FK_Checkouts_Reservations FOREIGN KEY (ReservationId) REFERENCES dbo.Reservations (ReservationId),
        CONSTRAINT FK_Checkouts_Users FOREIGN KEY (IssuedByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_Checkouts_Dates CHECK (DueDate > CheckoutDate),
        CONSTRAINT CK_Checkouts_Status CHECK (Status IN (N'Active', N'Returned'))
    );

    CREATE INDEX IX_Checkouts_BorrowerId ON dbo.Checkouts (BorrowerId, Status);

    -- A reservation can only be checked out once.
    CREATE UNIQUE INDEX UX_Checkouts_ReservationId ON dbo.Checkouts (ReservationId)
        WHERE ReservationId IS NOT NULL;
END;
GO

/* ---------------------------------------------------------------------
   CheckoutItems: what was handed over, how many, and in what condition.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.CheckoutItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CheckoutItems
    (
        CheckoutItemId     INT IDENTITY(1,1) NOT NULL,
        CheckoutId         INT               NOT NULL,
        EquipmentId        INT               NOT NULL,
        Quantity           INT               NOT NULL,
        CheckoutCondition  NVARCHAR(20)      NOT NULL,

        CONSTRAINT PK_CheckoutItems PRIMARY KEY (CheckoutItemId),
        CONSTRAINT UQ_CheckoutItems_Item UNIQUE (CheckoutId, EquipmentId),
        CONSTRAINT FK_CheckoutItems_Checkouts FOREIGN KEY (CheckoutId) REFERENCES dbo.Checkouts (CheckoutId),
        CONSTRAINT FK_CheckoutItems_Equipment FOREIGN KEY (EquipmentId) REFERENCES dbo.Equipment (EquipmentId),
        CONSTRAINT CK_CheckoutItems_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_CheckoutItems_Condition CHECK
            (CheckoutCondition IN (N'Excellent', N'Good', N'Fair', N'Poor', N'Damaged'))
    );

    CREATE INDEX IX_CheckoutItems_EquipmentId ON dbo.CheckoutItems (EquipmentId);
END;
GO
