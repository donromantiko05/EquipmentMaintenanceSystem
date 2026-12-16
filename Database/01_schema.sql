/* =====================================================================
   Equipment Checkout and Maintenance System - database schema
   Run this script against (localdb)\MSSQLLocalDB (or .\SQLEXPRESS).
   It is safe to run more than once: it only creates what is missing.

   Tables so far: Users, Borrowers, BorrowerStatusLog, BorrowerRequests,
   EquipmentCategories, Locations, Equipment, EquipmentHistory, Reservations,
   ReservationStatusLog, Checkouts, CheckoutItems, EquipmentAccessories,
   PenaltyRules, ReturnRecords, DamageReports, CheckoutReminders,
   MaintenanceRequests, MaintenanceRecords, MaintenanceStatusLog.
   The other tables from the roadmap are added in later phases.
   ===================================================================== */

SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'EquipmentDb') IS NULL
    CREATE DATABASE EquipmentDb;
GO

USE EquipmentDb;
GO

/* ---------------------------------------------------------------------
   Users: every account that can log in.
   The role is stored here, so the login screen never asks for it.
   PasswordHash/PasswordSalt are PBKDF2 (SHA-256) values made by the app.
   They are NULL for a borrower that staff registered without a login.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId        INT IDENTITY(1,1) NOT NULL,
        Username      NVARCHAR(50)      NOT NULL,
        PasswordHash  VARBINARY(32)     NULL,
        PasswordSalt  VARBINARY(16)     NULL,
        FullName      NVARCHAR(100)     NOT NULL,
        Role          NVARCHAR(20)      NOT NULL,
        IsActive      BIT               NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),

        CONSTRAINT PK_Users PRIMARY KEY (UserId),
        CONSTRAINT UQ_Users_Username UNIQUE (Username),
        CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Staff', N'Borrower')),
        -- A hash without a salt (or the other way round) can never be checked.
        CONSTRAINT CK_Users_Password CHECK
            ((PasswordHash IS NULL AND PasswordSalt IS NULL)
          OR (PasswordHash IS NOT NULL AND PasswordSalt IS NOT NULL))
    );
END;
GO

/* ---------------------------------------------------------------------
   Borrowers: extra details for users whose role is Borrower.
   One-to-one with Users (UserId is unique), so the C# Borrower class
   can inherit from User. FullName lives only in Users (3NF).
   Status: Pending (signed up, waiting for the Admin), Active, Suspended, Inactive.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Borrowers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Borrowers
    (
        BorrowerId    INT IDENTITY(1,1) NOT NULL,
        BorrowerCode  NVARCHAR(30)      NOT NULL,   -- student or employee number
        Department    NVARCHAR(100)     NOT NULL,   -- department or class
        ContactNo     NVARCHAR(30)      NOT NULL,
        Email         NVARCHAR(100)     NOT NULL,
        Status        NVARCHAR(20)      NOT NULL CONSTRAINT DF_Borrowers_Status DEFAULT (N'Pending'),
        MaxItems      INT               NOT NULL CONSTRAINT DF_Borrowers_MaxItems DEFAULT (5),
        UserId        INT               NOT NULL,

        CONSTRAINT PK_Borrowers PRIMARY KEY (BorrowerId),
        CONSTRAINT UQ_Borrowers_BorrowerCode UNIQUE (BorrowerCode),
        CONSTRAINT UQ_Borrowers_UserId UNIQUE (UserId),
        CONSTRAINT FK_Borrowers_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_Borrowers_Status CHECK (Status IN (N'Pending', N'Active', N'Suspended', N'Inactive')),
        CONSTRAINT CK_Borrowers_MaxItems CHECK (MaxItems > 0)
    );
END;
GO

/* ---------------------------------------------------------------------
   BorrowerStatusLog: one row for every status change (approve, suspend,
   reinstate): who did it, when and why. Insert-only, never deleted.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.BorrowerStatusLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BorrowerStatusLog
    (
        LogId            INT IDENTITY(1,1) NOT NULL,
        BorrowerId       INT               NOT NULL,
        OldStatus        NVARCHAR(20)      NOT NULL,
        NewStatus        NVARCHAR(20)      NOT NULL,
        Reason           NVARCHAR(300)     NOT NULL,
        ChangedByUserId  INT               NOT NULL,
        ChangedAt        DATETIME2(0)      NOT NULL CONSTRAINT DF_BorrowerStatusLog_ChangedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_BorrowerStatusLog PRIMARY KEY (LogId),
        CONSTRAINT FK_BorrowerStatusLog_Borrowers FOREIGN KEY (BorrowerId) REFERENCES dbo.Borrowers (BorrowerId),
        CONSTRAINT FK_BorrowerStatusLog_Users FOREIGN KEY (ChangedByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_BorrowerStatusLog_OldStatus CHECK (OldStatus IN (N'Pending', N'Active', N'Suspended', N'Inactive')),
        CONSTRAINT CK_BorrowerStatusLog_NewStatus CHECK (NewStatus IN (N'Pending', N'Active', N'Suspended', N'Inactive')),
        CONSTRAINT CK_BorrowerStatusLog_Reason CHECK (LEN(LTRIM(RTRIM(Reason))) > 0)
    );

    CREATE INDEX IX_BorrowerStatusLog_BorrowerId ON dbo.BorrowerStatusLog (BorrowerId, ChangedAt);
END;
GO

/* ---------------------------------------------------------------------
   BorrowerRequests: a borrower asks the Admin for equipment or asks a question.
   EquipmentName is text: the borrower picks an item from the catalog or types
   something else. It is only a message; real bookings use Reservations (Phase 7).
   Status: Pending -> Approved, Declined or Cancelled. Never deleted.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.BorrowerRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BorrowerRequests
    (
        RequestId          INT IDENTITY(1,1) NOT NULL,
        BorrowerId         INT               NOT NULL,
        EquipmentName      NVARCHAR(150)     NULL,
        Subject            NVARCHAR(100)     NOT NULL,
        Message            NVARCHAR(1000)    NOT NULL,
        Status             NVARCHAR(20)      NOT NULL CONSTRAINT DF_BorrowerRequests_Status DEFAULT (N'Pending'),
        CreatedAt          DATETIME2(0)      NOT NULL CONSTRAINT DF_BorrowerRequests_CreatedAt DEFAULT (SYSDATETIME()),
        ResponseMessage    NVARCHAR(500)     NULL,   -- reply, or the reason for declining
        RespondedByUserId  INT               NULL,
        RespondedAt        DATETIME2(0)      NULL,
        CancelledAt        DATETIME2(0)      NULL,

        CONSTRAINT PK_BorrowerRequests PRIMARY KEY (RequestId),
        CONSTRAINT FK_BorrowerRequests_Borrowers FOREIGN KEY (BorrowerId) REFERENCES dbo.Borrowers (BorrowerId),
        CONSTRAINT FK_BorrowerRequests_Users FOREIGN KEY (RespondedByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_BorrowerRequests_Status CHECK (Status IN (N'Pending', N'Approved', N'Declined', N'Cancelled')),
        -- ISNULL matters: without it a NULL reason would pass the check.
        CONSTRAINT CK_BorrowerRequests_DeclineReason CHECK
            (Status <> N'Declined' OR LEN(LTRIM(RTRIM(ISNULL(ResponseMessage, N'')))) > 0),
        -- An answered request always says who answered and when; others never do.
        CONSTRAINT CK_BorrowerRequests_Responder CHECK
            ((Status IN (N'Approved', N'Declined') AND RespondedByUserId IS NOT NULL AND RespondedAt IS NOT NULL)
          OR (Status IN (N'Pending', N'Cancelled') AND RespondedByUserId IS NULL AND RespondedAt IS NULL))
    );

    CREATE INDEX IX_BorrowerRequests_BorrowerId ON dbo.BorrowerRequests (BorrowerId, CreatedAt);
    CREATE INDEX IX_BorrowerRequests_Status ON dbo.BorrowerRequests (Status, CreatedAt);
END;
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
            (N'Acquisition', N'Transfer', N'StockAdjustment', N'WriteOff', N'ConditionChange', N'StatusChange', N'Checkout', N'Return', N'Maintenance')),
        CONSTRAINT CK_EquipmentHistory_Reason CHECK (LEN(LTRIM(RTRIM(Reason))) > 0)
    );

    CREATE INDEX IX_EquipmentHistory_EquipmentId ON dbo.EquipmentHistory (EquipmentId, HistoryId);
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

/* ---------------------------------------------------------------------
   EquipmentAccessories: what belongs with an item (charger, lens cap...).
   It becomes the checklist when the item is returned.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.EquipmentAccessories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EquipmentAccessories
    (
        AccessoryId  INT IDENTITY(1,1) NOT NULL,
        EquipmentId  INT               NOT NULL,
        Name         NVARCHAR(60)      NOT NULL,

        CONSTRAINT PK_EquipmentAccessories PRIMARY KEY (AccessoryId),
        CONSTRAINT UQ_EquipmentAccessories_Name UNIQUE (EquipmentId, Name),
        CONSTRAINT FK_EquipmentAccessories_Equipment FOREIGN KEY (EquipmentId) REFERENCES dbo.Equipment (EquipmentId)
    );
END;
GO

/* ---------------------------------------------------------------------
   PenaltyRules: the late-return rule. The newest row is the current rule,
   so old rules stay as history. SetByUserId is empty for the first rule.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.PenaltyRules', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PenaltyRules
    (
        PenaltyRuleId  INT IDENTITY(1,1) NOT NULL,
        RatePerDay     DECIMAL(10,2)     NOT NULL,
        GraceDays      INT               NOT NULL,
        SetByUserId    INT               NULL,
        SetAt          DATETIME2(0)      NOT NULL CONSTRAINT DF_PenaltyRules_SetAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_PenaltyRules PRIMARY KEY (PenaltyRuleId),
        CONSTRAINT FK_PenaltyRules_Users FOREIGN KEY (SetByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_PenaltyRules_Values CHECK (RatePerDay >= 0 AND GraceDays >= 0)
    );

    INSERT INTO dbo.PenaltyRules (RatePerDay, GraceDays) VALUES (50, 1);
END;
GO

/* ---------------------------------------------------------------------
   ReturnRecords: one row per returned checkout. PenaltyAmount is stored
   because the rule may change later. ReturnCondition is empty when
   everything was lost. Late days are worked out from DueDate.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.ReturnRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReturnRecords
    (
        ReturnId            INT IDENTITY(1,1) NOT NULL,
        CheckoutId          INT               NOT NULL,
        ReturnDate          DATETIME2(0)      NOT NULL,
        ReturnCondition     NVARCHAR(20)      NULL,
        MissingAccessories  NVARCHAR(1000)    NULL,
        PenaltyAmount       DECIMAL(10,2)     NOT NULL,
        ReceivedByUserId    INT               NOT NULL,
        RecordedAt          DATETIME2(0)      NOT NULL CONSTRAINT DF_ReturnRecords_RecordedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_ReturnRecords PRIMARY KEY (ReturnId),
        CONSTRAINT UQ_ReturnRecords_Checkout UNIQUE (CheckoutId),
        CONSTRAINT FK_ReturnRecords_Checkouts FOREIGN KEY (CheckoutId) REFERENCES dbo.Checkouts (CheckoutId),
        CONSTRAINT FK_ReturnRecords_Users FOREIGN KEY (ReceivedByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_ReturnRecords_Penalty CHECK (PenaltyAmount >= 0),
        CONSTRAINT CK_ReturnRecords_Condition CHECK
            (ReturnCondition IN (N'Excellent', N'Good', N'Fair', N'Poor', N'Damaged'))
    );
END;
GO

/* ---------------------------------------------------------------------
   DamageReports: a problem found at a return. While it is Open, its units
   cannot be booked and the borrower cannot check out. The Admin resolves it.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.DamageReports', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DamageReports
    (
        DamageReportId    INT IDENTITY(1,1) NOT NULL,
        ReturnId          INT               NOT NULL,
        IssueType         NVARCHAR(20)      NOT NULL,
        Quantity          INT               NOT NULL,
        Notes             NVARCHAR(500)     NOT NULL,
        PhotoPath         NVARCHAR(260)     NULL,
        Status            NVARCHAR(20)      NOT NULL CONSTRAINT DF_DamageReports_Status DEFAULT (N'Open'),
        Outcome           NVARCHAR(20)      NULL,
        ChargeAmount      DECIMAL(10,2)     NULL,
        ResolutionNotes   NVARCHAR(300)     NULL,
        ResolvedByUserId  INT               NULL,
        ResolvedAt        DATETIME2(0)      NULL,

        CONSTRAINT PK_DamageReports PRIMARY KEY (DamageReportId),
        CONSTRAINT UQ_DamageReports_Return UNIQUE (ReturnId),
        CONSTRAINT FK_DamageReports_Returns FOREIGN KEY (ReturnId) REFERENCES dbo.ReturnRecords (ReturnId),
        CONSTRAINT FK_DamageReports_Users FOREIGN KEY (ResolvedByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_DamageReports_IssueType CHECK (IssueType IN (N'Damaged', N'MissingAccessory', N'Lost')),
        CONSTRAINT CK_DamageReports_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_DamageReports_Outcome CHECK (Outcome IN (N'BackInService', N'WrittenOff')),
        CONSTRAINT CK_DamageReports_Charge CHECK (ChargeAmount >= 0),
        CONSTRAINT CK_DamageReports_Status CHECK
            ((Status = N'Open' AND Outcome IS NULL AND ResolvedAt IS NULL)
             OR (Status = N'Resolved' AND Outcome IS NOT NULL AND ResolvedAt IS NOT NULL
                 AND ResolvedByUserId IS NOT NULL AND ResolutionNotes IS NOT NULL AND ChargeAmount IS NOT NULL))
    );

    CREATE INDEX IX_DamageReports_Status ON dbo.DamageReports (Status);
END;
GO

/* ---------------------------------------------------------------------
   CheckoutReminders: when a borrower was reminded about a late item.
   Insert-only.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.CheckoutReminders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CheckoutReminders
    (
        ReminderId        INT IDENTITY(1,1) NOT NULL,
        CheckoutId        INT               NOT NULL,
        Notes             NVARCHAR(300)     NOT NULL,
        RemindedByUserId  INT               NOT NULL,
        RemindedAt        DATETIME2(0)      NOT NULL CONSTRAINT DF_CheckoutReminders_RemindedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_CheckoutReminders PRIMARY KEY (ReminderId),
        CONSTRAINT FK_CheckoutReminders_Checkouts FOREIGN KEY (CheckoutId) REFERENCES dbo.Checkouts (CheckoutId),
        CONSTRAINT FK_CheckoutReminders_Users FOREIGN KEY (RemindedByUserId) REFERENCES dbo.Users (UserId)
    );

    CREATE INDEX IX_CheckoutReminders_CheckoutId ON dbo.CheckoutReminders (CheckoutId);
END;
GO

/* ---------------------------------------------------------------------
   MaintenanceRequests: one work order per problem. While it is Reported,
   Scheduled or InProgress, its units cannot be booked. DamageReportId is
   filled when the problem was found at a return.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.MaintenanceRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MaintenanceRequests
    (
        RequestId         INT IDENTITY(1,1) NOT NULL,
        EquipmentId       INT               NOT NULL,
        DamageReportId    INT               NULL,
        Quantity          INT               NOT NULL,
        IssueDescription  NVARCHAR(500)     NOT NULL,
        Status            NVARCHAR(20)      NOT NULL CONSTRAINT DF_MaintenanceRequests_Status DEFAULT (N'Reported'),
        AssignedTo        NVARCHAR(100)     NULL,
        ScheduledDate     DATE              NULL,
        StartedOn         DATE              NULL,
        ReportedByUserId  INT               NOT NULL,
        ReportedAt        DATETIME2(0)      NOT NULL CONSTRAINT DF_MaintenanceRequests_ReportedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_MaintenanceRequests PRIMARY KEY (RequestId),
        CONSTRAINT FK_MaintenanceRequests_Equipment FOREIGN KEY (EquipmentId) REFERENCES dbo.Equipment (EquipmentId),
        CONSTRAINT FK_MaintenanceRequests_DamageReports FOREIGN KEY (DamageReportId) REFERENCES dbo.DamageReports (DamageReportId),
        CONSTRAINT FK_MaintenanceRequests_Users FOREIGN KEY (ReportedByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_MaintenanceRequests_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_MaintenanceRequests_Status CHECK
            (Status IN (N'Reported', N'Scheduled', N'InProgress', N'Completed', N'Cancelled')),
        CONSTRAINT CK_MaintenanceRequests_Scheduled CHECK
            (Status IN (N'Reported', N'Cancelled') OR (AssignedTo IS NOT NULL AND ScheduledDate IS NOT NULL)),
        CONSTRAINT CK_MaintenanceRequests_Started CHECK
            (Status NOT IN (N'InProgress', N'Completed') OR StartedOn IS NOT NULL)
    );

    CREATE INDEX IX_MaintenanceRequests_Equipment ON dbo.MaintenanceRequests (EquipmentId, Status);

    /* A damage report has at most one work order. */
    CREATE UNIQUE INDEX UX_MaintenanceRequests_DamageReport
        ON dbo.MaintenanceRequests (DamageReportId) WHERE DamageReportId IS NOT NULL;
END;
GO

/* ---------------------------------------------------------------------
   MaintenanceRecords: the service history. One row per completed request.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.MaintenanceRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MaintenanceRecords
    (
        RecordId           INT IDENTITY(1,1) NOT NULL,
        RequestId          INT               NOT NULL,
        CompletedOn        DATE              NOT NULL,
        WorkPerformed      NVARCHAR(300)     NOT NULL,
        Cost               DECIMAL(10,2)     NOT NULL,
        Outcome            NVARCHAR(20)      NOT NULL,
        ConditionAfter     NVARCHAR(20)      NULL,
        CompletedByUserId  INT               NOT NULL,
        RecordedAt         DATETIME2(0)      NOT NULL CONSTRAINT DF_MaintenanceRecords_RecordedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_MaintenanceRecords PRIMARY KEY (RecordId),
        CONSTRAINT UQ_MaintenanceRecords_Request UNIQUE (RequestId),
        CONSTRAINT FK_MaintenanceRecords_Requests FOREIGN KEY (RequestId) REFERENCES dbo.MaintenanceRequests (RequestId),
        CONSTRAINT FK_MaintenanceRecords_Users FOREIGN KEY (CompletedByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_MaintenanceRecords_Cost CHECK (Cost >= 0),
        CONSTRAINT CK_MaintenanceRecords_Outcome CHECK
            ((Outcome = N'BackInService' AND ConditionAfter IS NOT NULL
              AND ConditionAfter IN (N'Excellent', N'Good', N'Fair', N'Poor'))
             OR (Outcome = N'WrittenOff' AND ConditionAfter IS NULL))
    );
END;
GO

/* ---------------------------------------------------------------------
   MaintenanceStatusLog: every status change of a request. Insert-only.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.MaintenanceStatusLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MaintenanceStatusLog
    (
        LogId            INT IDENTITY(1,1) NOT NULL,
        RequestId        INT               NOT NULL,
        NewStatus        NVARCHAR(20)      NOT NULL,
        Reason           NVARCHAR(300)     NOT NULL,
        ChangedByUserId  INT               NOT NULL,
        ChangedAt        DATETIME2(0)      NOT NULL CONSTRAINT DF_MaintenanceStatusLog_ChangedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_MaintenanceStatusLog PRIMARY KEY (LogId),
        CONSTRAINT FK_MaintenanceStatusLog_Requests FOREIGN KEY (RequestId) REFERENCES dbo.MaintenanceRequests (RequestId),
        CONSTRAINT FK_MaintenanceStatusLog_Users FOREIGN KEY (ChangedByUserId) REFERENCES dbo.Users (UserId),
        CONSTRAINT CK_MaintenanceStatusLog_Status CHECK
            (NewStatus IN (N'Reported', N'Scheduled', N'InProgress', N'Completed', N'Cancelled'))
    );

    CREATE INDEX IX_MaintenanceStatusLog_Request ON dbo.MaintenanceStatusLog (RequestId);
END;
GO
