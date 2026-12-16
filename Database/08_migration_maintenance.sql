/* =====================================================================
   Migration: maintenance requests (work orders) and service records
   Run this on an EXISTING EquipmentDb, after 07_migration_returns.sql.
   It adds tables, lets EquipmentHistory record maintenance, and opens a
   work order for items already reported as damaged. Nothing is deleted.
   It is safe to run more than once.

   A brand-new database does not need this file: 01_schema.sql already
   contains the same tables. Keep the two files the same.
   ===================================================================== */

SET QUOTED_IDENTIFIER ON;
GO

USE EquipmentDb;
GO

/* Add 'Maintenance' to the allowed history events. */
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
               WHERE name = N'CK_EquipmentHistory_EventType' AND definition LIKE N'%''Maintenance''%')
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    ALTER TABLE dbo.EquipmentHistory DROP CONSTRAINT CK_EquipmentHistory_EventType;
    ALTER TABLE dbo.EquipmentHistory WITH CHECK ADD CONSTRAINT CK_EquipmentHistory_EventType CHECK (EventType IN
        (N'Acquisition', N'Transfer', N'StockAdjustment', N'WriteOff', N'ConditionChange', N'StatusChange', N'Checkout', N'Return', N'Maintenance'));
    COMMIT TRANSACTION;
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

/* Damage reported before this phase gets its work order now. */
INSERT INTO dbo.MaintenanceRequests (EquipmentId, DamageReportId, Quantity, IssueDescription, ReportedByUserId)
SELECT i.EquipmentId, d.DamageReportId, d.Quantity, d.Notes, r.ReceivedByUserId
FROM dbo.DamageReports d
INNER JOIN dbo.ReturnRecords r ON r.ReturnId = d.ReturnId
INNER JOIN dbo.CheckoutItems i ON i.CheckoutId = r.CheckoutId
WHERE d.Status = N'Open' AND d.IssueType = N'Damaged'
  AND NOT EXISTS (SELECT 1 FROM dbo.MaintenanceRequests m WHERE m.DamageReportId = d.DamageReportId);
GO

INSERT INTO dbo.MaintenanceStatusLog (RequestId, NewStatus, Reason, ChangedByUserId)
SELECT m.RequestId, N'Reported', N'Damaged at return', m.ReportedByUserId
FROM dbo.MaintenanceRequests m
WHERE NOT EXISTS (SELECT 1 FROM dbo.MaintenanceStatusLog l WHERE l.RequestId = m.RequestId);
GO
