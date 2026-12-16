/* =====================================================================
   Migration: borrower status log + borrower requests
   Run this on an EXISTING EquipmentDb. It only adds two new tables,
   so no current data is changed or lost. It is safe to run more than once.

   A brand-new database does not need this file: 01_schema.sql already
   contains the same tables. Keep the two files the same.
   ===================================================================== */

USE EquipmentDb;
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
