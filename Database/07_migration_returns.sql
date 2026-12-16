/* =====================================================================
   Migration: returns, damage reports, accessories, reminders, penalty rule
   Run this on an EXISTING EquipmentDb, after
   06_migration_reservations_checkouts.sql. It only adds tables and lets
   EquipmentHistory record returns. No current data is changed or lost.
   It is safe to run more than once.

   A brand-new database does not need this file: 01_schema.sql already
   contains the same tables. Keep the two files the same.
   ===================================================================== */

SET QUOTED_IDENTIFIER ON;
GO

USE EquipmentDb;
GO

/* Add 'Return' to the allowed history events. */
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
               WHERE name = N'CK_EquipmentHistory_EventType' AND definition LIKE N'%''Return''%')
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    ALTER TABLE dbo.EquipmentHistory DROP CONSTRAINT CK_EquipmentHistory_EventType;
    ALTER TABLE dbo.EquipmentHistory WITH CHECK ADD CONSTRAINT CK_EquipmentHistory_EventType CHECK (EventType IN
        (N'Acquisition', N'Transfer', N'StockAdjustment', N'WriteOff', N'ConditionChange', N'StatusChange', N'Checkout', N'Return'));
    COMMIT TRANSACTION;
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
