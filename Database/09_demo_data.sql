/* =====================================================================
   09_demo_data.sql - demo baseline for the Equipment Checkout and
   Maintenance System.

   Adds realistic activity around the 10 sample items from 02_seed.sql, so
   every screen and report has something to show:
     - 1 staff account and 7 borrowers (Active, Pending, Suspended)
     - past, active, overdue, upcoming, pending and declined bookings
     - returns (on time, late with penalty, damaged, one unit lost)
     - a completed repair and a repair in progress
     - borrower requests, a reminder and a stock adjustment

   Run order on a NEW database:
     1. 01_schema.sql
     2. Start the app once (it creates the Admin account), then close it
     3. 02_seed.sql
     4. 03_procedures.sql
     5. 09_demo_data.sql   (this file)

   It only runs while Reservations, Checkouts and MaintenanceRequests are
   empty, so it never mixes with your own test data. All dates are relative
   to the day you run it. To load it again with new dates, run
   10_reset_demo.sql, 02_seed.sql and then this file.

   Demo logins (demo data only - every borrower shares one password):
     staff                        / Staff@12345
     borrower1 to borrower7       / Borrower@123
     (borrower6 is Pending and borrower7 is Suspended, so they cannot log in)
   Password hashes are PBKDF2-SHA256, 100,000 iterations, same as
   Utilities/PasswordHasher.cs.
   ===================================================================== */

SET QUOTED_IDENTIFIER ON;
GO

USE EquipmentDb;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

/* ---------- Checks ---------- */
DECLARE @AdminId INT = (SELECT MIN(UserId) FROM dbo.Users WHERE Role = N'Admin');

IF @AdminId IS NULL
BEGIN
    PRINT N'No Admin account yet: start the app once, then run this script again.';
    RETURN;
END;

IF (SELECT COUNT(*) FROM dbo.Equipment WHERE AssetTag IN
       (N'EQ-0001', N'EQ-0002', N'EQ-0003', N'EQ-0004', N'EQ-0005',
        N'EQ-0006', N'EQ-0007', N'EQ-0008', N'EQ-0009', N'EQ-0010')) < 10
BEGIN
    PRINT N'The 10 sample items are missing: run 02_seed.sql first.';
    RETURN;
END;

IF EXISTS (SELECT 1 FROM dbo.Borrowers WHERE BorrowerCode = N'2023-01542')
BEGIN
    PRINT N'Demo data is already in this database. Nothing was added.';
    RETURN;
END;

IF EXISTS (SELECT 1 FROM dbo.Reservations)
   OR EXISTS (SELECT 1 FROM dbo.Checkouts)
   OR EXISTS (SELECT 1 FROM dbo.MaintenanceRequests)
BEGIN
    PRINT N'This database already has bookings, checkouts or work orders.';
    PRINT N'Run the demo data on a fresh database (see the run order at the top).';
    RETURN;
END;

BEGIN TRANSACTION;

/* ---------- Dates (relative to today) ---------- */
DECLARE @Today DATETIME2(0) = CAST(CAST(SYSDATETIME() AS DATE) AS DATETIME2(0));
DECLARE @TodayDate DATE = CAST(@Today AS DATE);

/* ---------- Items from 02_seed.sql ---------- */
DECLARE @Canon  INT = (SELECT EquipmentId FROM dbo.Equipment WHERE AssetTag = N'EQ-0001');
DECLARE @Laptop INT = (SELECT EquipmentId FROM dbo.Equipment WHERE AssetTag = N'EQ-0002');
DECLARE @Proj   INT = (SELECT EquipmentId FROM dbo.Equipment WHERE AssetTag = N'EQ-0003');
DECLARE @Mic    INT = (SELECT EquipmentId FROM dbo.Equipment WHERE AssetTag = N'EQ-0004');
DECLARE @Multi  INT = (SELECT EquipmentId FROM dbo.Equipment WHERE AssetTag = N'EQ-0005');
DECLARE @Drill  INT = (SELECT EquipmentId FROM dbo.Equipment WHERE AssetTag = N'EQ-0006');
DECLARE @Sony   INT = (SELECT EquipmentId FROM dbo.Equipment WHERE AssetTag = N'EQ-0007');
DECLARE @Switch INT = (SELECT EquipmentId FROM dbo.Equipment WHERE AssetTag = N'EQ-0008');
DECLARE @Hdmi   INT = (SELECT EquipmentId FROM dbo.Equipment WHERE AssetTag = N'EQ-0009');
DECLARE @AA     INT = (SELECT EquipmentId FROM dbo.Equipment WHERE AssetTag = N'EQ-0010');

/* ---------- Staff account ---------- */
DECLARE @StaffId INT = (SELECT UserId FROM dbo.Users WHERE Username = N'staff');
IF @StaffId IS NULL
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Role)
    VALUES (N'staff',
            0xA5B846381759E864F7592A1F395830F4AE381D2A719E4E3FD7C61C50CF501D72,
            0x92322F43BF9CDE80ACFBA03FE5DA822A,
            N'Rhea Domingo', N'Staff');
    SET @StaffId = SCOPE_IDENTITY();
END;

/* ---------- Borrowers (password Borrower@123) ---------- */
DECLARE @PwHash VARBINARY(32) = 0x3A61D659122961701E561DC862824D0082ED262874E7BAF7A246C9DA8C1F2356;
DECLARE @PwSalt VARBINARY(16) = 0xF2B44B7C3EB6A2B5A1CEF223D6201D31;
DECLARE @U1 INT, @U2 INT, @U3 INT, @U4 INT, @U5 INT, @U6 INT, @U7 INT;
DECLARE @B1 INT, @B2 INT, @B3 INT, @B4 INT, @B5 INT, @B6 INT, @B7 INT;

INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Role)
VALUES (N'borrower1', @PwHash, @PwSalt, N'Maria Santos', N'Borrower');
SET @U1 = SCOPE_IDENTITY();
INSERT INTO dbo.Borrowers (BorrowerCode, Department, ContactNo, Email, Status, MaxItems, UserId)
VALUES (N'2023-01542', N'BSIT 3-A', N'0917 000 1542', N'maria.santos@example.edu', N'Active', 5, @U1);
SET @B1 = SCOPE_IDENTITY();

INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Role)
VALUES (N'borrower2', @PwHash, @PwSalt, N'John Reyes', N'Borrower');
SET @U2 = SCOPE_IDENTITY();
INSERT INTO dbo.Borrowers (BorrowerCode, Department, ContactNo, Email, Status, MaxItems, UserId)
VALUES (N'2022-00871', N'BS Multimedia Arts 4-B', N'0917 000 0871', N'john.reyes@example.edu', N'Active', 3, @U2);
SET @B2 = SCOPE_IDENTITY();

INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Role)
VALUES (N'borrower3', @PwHash, @PwSalt, N'Angela Cruz', N'Borrower');
SET @U3 = SCOPE_IDENTITY();
INSERT INTO dbo.Borrowers (BorrowerCode, Department, ContactNo, Email, Status, MaxItems, UserId)
VALUES (N'2024-02210', N'BSEd Science 2-A', N'0917 000 2210', N'angela.cruz@example.edu', N'Active', 3, @U3);
SET @B3 = SCOPE_IDENTITY();

INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Role)
VALUES (N'borrower4', @PwHash, @PwSalt, N'Kevin Lim', N'Borrower');
SET @U4 = SCOPE_IDENTITY();
INSERT INTO dbo.Borrowers (BorrowerCode, Department, ContactNo, Email, Status, MaxItems, UserId)
VALUES (N'2021-03317', N'BS Civil Engineering 4-A', N'0917 000 3317', N'kevin.lim@example.edu', N'Active', 3, @U4);
SET @B4 = SCOPE_IDENTITY();

INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Role)
VALUES (N'borrower5', @PwHash, @PwSalt, N'Engr. Paolo Garcia', N'Borrower');
SET @U5 = SCOPE_IDENTITY();
INSERT INTO dbo.Borrowers (BorrowerCode, Department, ContactNo, Email, Status, MaxItems, UserId)
VALUES (N'EMP-1045', N'College of Engineering (Faculty)', N'0917 000 1045', N'paolo.garcia@example.edu', N'Active', 8, @U5);
SET @B5 = SCOPE_IDENTITY();

INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Role)
VALUES (N'borrower6', @PwHash, @PwSalt, N'Liza Mendoza', N'Borrower');
SET @U6 = SCOPE_IDENTITY();
INSERT INTO dbo.Borrowers (BorrowerCode, Department, ContactNo, Email, Status, MaxItems, UserId)
VALUES (N'2025-00419', N'BSIT 1-C', N'0917 000 0419', N'liza.mendoza@example.edu', N'Pending', 5, @U6);
SET @B6 = SCOPE_IDENTITY();

INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Role)
VALUES (N'borrower7', @PwHash, @PwSalt, N'Mark Villanueva', N'Borrower');
SET @U7 = SCOPE_IDENTITY();
INSERT INTO dbo.Borrowers (BorrowerCode, Department, ContactNo, Email, Status, MaxItems, UserId)
VALUES (N'2022-01988', N'BSBA 3-B', N'0917 000 1988', N'mark.villanueva@example.edu', N'Active', 3, @U7);
SET @B7 = SCOPE_IDENTITY();

/* Approvals of the signed-up borrowers (Liza is still Pending). */
INSERT INTO dbo.BorrowerStatusLog (BorrowerId, OldStatus, NewStatus, Reason, ChangedByUserId, ChangedAt)
VALUES
    (@B1, N'Pending', N'Active', N'Student ID verified at the counter', @AdminId, DATEADD(DAY, -60, @Today)),
    (@B2, N'Pending', N'Active', N'Student ID verified at the counter', @AdminId, DATEADD(DAY, -58, @Today)),
    (@B3, N'Pending', N'Active', N'Student ID verified at the counter', @AdminId, DATEADD(DAY, -45, @Today)),
    (@B4, N'Pending', N'Active', N'Student ID verified at the counter', @AdminId, DATEADD(DAY, -40, @Today)),
    (@B5, N'Pending', N'Active', N'Faculty ID verified', @AdminId, DATEADD(DAY, -90, @Today)),
    (@B7, N'Pending', N'Active', N'Student ID verified at the counter', @AdminId, DATEADD(DAY, -30, @Today));

/* ---------- Stock adjustment: AA batteries used up ---------- */
UPDATE dbo.Equipment SET QuantityOnHand = 32 WHERE EquipmentId = @AA;
INSERT INTO dbo.EquipmentHistory (EquipmentId, EventType, OldValue, NewValue, Reason, EventDate, RecordedByUserId)
VALUES (@AA, N'StockAdjustment', N'Quantity 40', N'Quantity 32',
        N'Used in the wireless microphones for Foundation Day', DATEADD(DAY, -15, @TodayDate), @StaffId);

/* =====================================================================
   A. Paolo borrowed the Sony camera and returned it on time.
   ===================================================================== */
DECLARE @R1 INT, @C1 INT;
INSERT INTO dbo.Reservations (BorrowerId, EquipmentId, Quantity, PickupDate, ReturnDate, Status, CreatedByUserId, CreatedAt)
VALUES (@B5, @Sony, 1, DATEADD(HOUR, 9, DATEADD(DAY, -20, @Today)), DATEADD(HOUR, 17, DATEADD(DAY, -17, @Today)),
        N'Fulfilled', @U5, DATEADD(HOUR, 14, DATEADD(DAY, -23, @Today)));
SET @R1 = SCOPE_IDENTITY();
INSERT INTO dbo.ReservationStatusLog (ReservationId, OldStatus, NewStatus, Reason, ChangedByUserId, ChangedAt)
VALUES (@R1, N'Pending', N'Approved', N'Approved for the engineering site-visit documentation', @StaffId, DATEADD(HOUR, 10, DATEADD(DAY, -22, @Today))),
       (@R1, N'Approved', N'Fulfilled', N'Checked out', @StaffId, DATEADD(MINUTE, 15, DATEADD(HOUR, 9, DATEADD(DAY, -20, @Today))));

INSERT INTO dbo.Checkouts (BorrowerId, ReservationId, CheckoutDate, DueDate, IssuedByUserId, Status)
VALUES (@B5, @R1, DATEADD(MINUTE, 15, DATEADD(HOUR, 9, DATEADD(DAY, -20, @Today))),
        DATEADD(HOUR, 17, DATEADD(DAY, -17, @Today)), @StaffId, N'Returned');
SET @C1 = SCOPE_IDENTITY();
INSERT INTO dbo.CheckoutItems (CheckoutId, EquipmentId, Quantity, CheckoutCondition) VALUES (@C1, @Sony, 1, N'Good');
INSERT INTO dbo.ReturnRecords (CheckoutId, ReturnDate, ReturnCondition, MissingAccessories, PenaltyAmount, ReceivedByUserId, RecordedAt)
VALUES (@C1, DATEADD(MINUTE, 30, DATEADD(HOUR, 15, DATEADD(DAY, -17, @Today))), N'Good', NULL, 0, @StaffId,
        DATEADD(MINUTE, 30, DATEADD(HOUR, 15, DATEADD(DAY, -17, @Today))));

INSERT INTO dbo.EquipmentHistory (EquipmentId, EventType, OldValue, NewValue, Reason, EventDate, RecordedByUserId)
VALUES (@Sony, N'Checkout', N'In storage', N'1 unit to EMP-1045',
        N'Due ' + FORMAT(DATEADD(HOUR, 17, DATEADD(DAY, -17, @Today)), 'MMM dd, yyyy h:mm tt'), DATEADD(DAY, -20, @TodayDate), @StaffId),
       (@Sony, N'Return', N'With EMP-1045', N'1 unit returned, Good', N'Returned on time', DATEADD(DAY, -17, @TodayDate), @StaffId);

/* =====================================================================
   B. Kevin returned the drill 3 days late and damaged. The repair is done.
      Late fee: (3 late days - 1 free day) x 50 = 100. Repair charge: 500.
   ===================================================================== */
DECLARE @C2 INT, @RR2 INT, @DR1 INT, @M1 INT;
DECLARE @DrillFix NVARCHAR(300) = N'Replaced the keyless chuck and tested the drill at full torque.';

INSERT INTO dbo.Checkouts (BorrowerId, ReservationId, CheckoutDate, DueDate, IssuedByUserId, Status)
VALUES (@B4, NULL, DATEADD(HOUR, 10, DATEADD(DAY, -14, @Today)), DATEADD(HOUR, 17, DATEADD(DAY, -12, @Today)), @StaffId, N'Returned');
SET @C2 = SCOPE_IDENTITY();
INSERT INTO dbo.CheckoutItems (CheckoutId, EquipmentId, Quantity, CheckoutCondition) VALUES (@C2, @Drill, 1, N'Fair');
INSERT INTO dbo.ReturnRecords (CheckoutId, ReturnDate, ReturnCondition, MissingAccessories, PenaltyAmount, ReceivedByUserId, RecordedAt)
VALUES (@C2, DATEADD(HOUR, 14, DATEADD(DAY, -9, @Today)), N'Damaged', NULL, 100.00, @StaffId, DATEADD(HOUR, 14, DATEADD(DAY, -9, @Today)));
SET @RR2 = SCOPE_IDENTITY();

INSERT INTO dbo.DamageReports (ReturnId, IssueType, Quantity, Notes, PhotoPath, Status, Outcome, ChargeAmount,
                               ResolutionNotes, ResolvedByUserId, ResolvedAt)
VALUES (@RR2, N'Damaged', 1, N'Chuck no longer grips the bits. Borrower says the drill was dropped at the site.', NULL,
        N'Resolved', N'BackInService', 500.00, @DrillFix, @AdminId, DATEADD(HOUR, 16, DATEADD(DAY, -4, @Today)));
SET @DR1 = SCOPE_IDENTITY();

INSERT INTO dbo.MaintenanceRequests (EquipmentId, DamageReportId, Quantity, IssueDescription, Status, AssignedTo,
                                     ScheduledDate, StartedOn, ReportedByUserId, ReportedAt)
VALUES (@Drill, @DR1, 1, N'Damaged chuck found when the drill was returned.', N'Completed', N'Ramon Tan (Engineering Workshop)',
        DATEADD(DAY, -7, @TodayDate), DATEADD(DAY, -6, @TodayDate), @StaffId, DATEADD(MINUTE, 10, DATEADD(HOUR, 14, DATEADD(DAY, -9, @Today))));
SET @M1 = SCOPE_IDENTITY();
INSERT INTO dbo.MaintenanceRecords (RequestId, CompletedOn, WorkPerformed, Cost, Outcome, ConditionAfter, CompletedByUserId, RecordedAt)
VALUES (@M1, DATEADD(DAY, -4, @TodayDate), @DrillFix, 850.00, N'BackInService', N'Good', @AdminId, DATEADD(HOUR, 16, DATEADD(DAY, -4, @Today)));
INSERT INTO dbo.MaintenanceStatusLog (RequestId, NewStatus, Reason, ChangedByUserId, ChangedAt)
VALUES (@M1, N'Reported',   N'Damaged chuck found at return', @StaffId, DATEADD(MINUTE, 10, DATEADD(HOUR, 14, DATEADD(DAY, -9, @Today)))),
       (@M1, N'Scheduled',  N'Assigned to the Engineering Workshop', @AdminId, DATEADD(HOUR, 9, DATEADD(DAY, -8, @Today))),
       (@M1, N'InProgress', N'Replacement chuck arrived', @AdminId, DATEADD(HOUR, 9, DATEADD(DAY, -6, @Today))),
       (@M1, N'Completed',  @DrillFix, @AdminId, DATEADD(HOUR, 16, DATEADD(DAY, -4, @Today)));

UPDATE dbo.Equipment SET Condition = N'Good' WHERE EquipmentId = @Drill;
INSERT INTO dbo.EquipmentHistory (EquipmentId, EventType, OldValue, NewValue, Reason, EventDate, RecordedByUserId)
VALUES (@Drill, N'Checkout', N'In storage', N'1 unit to 2021-03317',
        N'Due ' + FORMAT(DATEADD(HOUR, 17, DATEADD(DAY, -12, @Today)), 'MMM dd, yyyy h:mm tt'), DATEADD(DAY, -14, @TodayDate), @StaffId),
       (@Drill, N'Return', N'With 2021-03317', N'1 unit returned, Damaged', N'Returned 3 days late', DATEADD(DAY, -9, @TodayDate), @StaffId),
       (@Drill, N'ConditionChange', N'Fair', N'Damaged', N'Damaged chuck found at return', DATEADD(DAY, -9, @TodayDate), @StaffId),
       (@Drill, N'Maintenance', NULL, N'1 unit out of service', N'Damaged chuck found at return', DATEADD(DAY, -9, @TodayDate), @StaffId),
       (@Drill, N'StatusChange', N'Available', N'UnderMaintenance', N'Damaged chuck found at return', DATEADD(DAY, -9, @TodayDate), @StaffId),
       (@Drill, N'Maintenance', NULL, N'WO-' + RIGHT(N'000000' + CAST(@M1 AS NVARCHAR(10)), 6) + N' Completed', @DrillFix, DATEADD(DAY, -4, @TodayDate), @AdminId),
       (@Drill, N'ConditionChange', N'Damaged', N'Good', @DrillFix, DATEADD(DAY, -4, @TodayDate), @AdminId),
       (@Drill, N'StatusChange', N'UnderMaintenance', N'Available', @DrillFix, DATEADD(DAY, -4, @TodayDate), @AdminId);

/* =====================================================================
   C. Mark returned 1 of 2 HDMI cables a day late (no fee: 1 free day).
      The lost cable is still an open report, so Mark is suspended.
   ===================================================================== */
DECLARE @C5 INT, @RR3 INT;
INSERT INTO dbo.Checkouts (BorrowerId, ReservationId, CheckoutDate, DueDate, IssuedByUserId, Status)
VALUES (@B7, NULL, DATEADD(HOUR, 13, DATEADD(DAY, -10, @Today)), DATEADD(HOUR, 17, DATEADD(DAY, -8, @Today)), @StaffId, N'Returned');
SET @C5 = SCOPE_IDENTITY();
INSERT INTO dbo.CheckoutItems (CheckoutId, EquipmentId, Quantity, CheckoutCondition) VALUES (@C5, @Hdmi, 2, N'Good');
INSERT INTO dbo.ReturnRecords (CheckoutId, ReturnDate, ReturnCondition, MissingAccessories, PenaltyAmount, ReceivedByUserId, RecordedAt)
VALUES (@C5, DATEADD(HOUR, 11, DATEADD(DAY, -7, @Today)), N'Good', NULL, 0, @StaffId, DATEADD(HOUR, 11, DATEADD(DAY, -7, @Today)));
SET @RR3 = SCOPE_IDENTITY();
INSERT INTO dbo.DamageReports (ReturnId, IssueType, Quantity, Notes, PhotoPath, Status)
VALUES (@RR3, N'Lost', 1, N'Only 1 of 2 cables returned. Borrower thinks the other was left in Room 204.', NULL, N'Open');

INSERT INTO dbo.BorrowerStatusLog (BorrowerId, OldStatus, NewStatus, Reason, ChangedByUserId, ChangedAt)
VALUES (@B7, N'Active', N'Suspended', N'Lost HDMI cable (EQ-0009) not yet settled', @AdminId, DATEADD(HOUR, 9, DATEADD(DAY, -6, @Today)));
UPDATE dbo.Borrowers SET Status = N'Suspended' WHERE BorrowerId = @B7;

INSERT INTO dbo.EquipmentHistory (EquipmentId, EventType, OldValue, NewValue, Reason, EventDate, RecordedByUserId)
VALUES (@Hdmi, N'Checkout', N'In storage', N'2 units to 2022-01988',
        N'Due ' + FORMAT(DATEADD(HOUR, 17, DATEADD(DAY, -8, @Today)), 'MMM dd, yyyy h:mm tt'), DATEADD(DAY, -10, @TodayDate), @StaffId),
       (@Hdmi, N'Return', N'With 2022-01988', N'1 of 2 units returned, 1 lost', N'Returned 1 day late', DATEADD(DAY, -7, @TodayDate), @StaffId);

/* Mark asked for the Sony camera while suspended: declined. */
DECLARE @R7 INT;
INSERT INTO dbo.Reservations (BorrowerId, EquipmentId, Quantity, PickupDate, ReturnDate, Status, CreatedByUserId, CreatedAt)
VALUES (@B7, @Sony, 1, DATEADD(HOUR, 9, DATEADD(DAY, 1, @Today)), DATEADD(HOUR, 17, DATEADD(DAY, 2, @Today)),
        N'Declined', @U7, DATEADD(HOUR, 8, DATEADD(DAY, -5, @Today)));
SET @R7 = SCOPE_IDENTITY();
INSERT INTO dbo.ReservationStatusLog (ReservationId, OldStatus, NewStatus, Reason, ChangedByUserId, ChangedAt)
VALUES (@R7, N'Pending', N'Declined', N'Borrower is suspended until the lost HDMI cable is settled', @StaffId, DATEADD(HOUR, 10, DATEADD(DAY, -5, @Today)));

/* =====================================================================
   D. John has the Canon camera and is 3 days overdue. A reminder was sent.
   ===================================================================== */
DECLARE @R3 INT, @C4 INT;
INSERT INTO dbo.Reservations (BorrowerId, EquipmentId, Quantity, PickupDate, ReturnDate, Status, CreatedByUserId, CreatedAt)
VALUES (@B2, @Canon, 1, DATEADD(HOUR, 9, DATEADD(DAY, -6, @Today)), DATEADD(HOUR, 17, DATEADD(DAY, -3, @Today)),
        N'Fulfilled', @U2, DATEADD(HOUR, 16, DATEADD(DAY, -9, @Today)));
SET @R3 = SCOPE_IDENTITY();
INSERT INTO dbo.ReservationStatusLog (ReservationId, OldStatus, NewStatus, Reason, ChangedByUserId, ChangedAt)
VALUES (@R3, N'Pending', N'Approved', N'Approved for the thesis photo shoot', @StaffId, DATEADD(HOUR, 9, DATEADD(DAY, -8, @Today))),
       (@R3, N'Approved', N'Fulfilled', N'Checked out', @StaffId, DATEADD(MINUTE, 10, DATEADD(HOUR, 9, DATEADD(DAY, -6, @Today))));

INSERT INTO dbo.Checkouts (BorrowerId, ReservationId, CheckoutDate, DueDate, IssuedByUserId, Status)
VALUES (@B2, @R3, DATEADD(MINUTE, 10, DATEADD(HOUR, 9, DATEADD(DAY, -6, @Today))), DATEADD(HOUR, 17, DATEADD(DAY, -3, @Today)), @StaffId, N'Active');
SET @C4 = SCOPE_IDENTITY();
INSERT INTO dbo.CheckoutItems (CheckoutId, EquipmentId, Quantity, CheckoutCondition) VALUES (@C4, @Canon, 1, N'Excellent');
INSERT INTO dbo.CheckoutReminders (CheckoutId, Notes, RemindedByUserId, RemindedAt)
VALUES (@C4, N'Texted the borrower about the overdue camera. He promised to return it tomorrow.', @StaffId, DATEADD(HOUR, 10, DATEADD(DAY, -1, @Today)));

UPDATE dbo.Equipment SET Status = N'CheckedOut' WHERE EquipmentId = @Canon;
INSERT INTO dbo.EquipmentHistory (EquipmentId, EventType, OldValue, NewValue, Reason, EventDate, RecordedByUserId)
VALUES (@Canon, N'Checkout', N'In storage', N'1 unit to 2022-00871',
        N'Due ' + FORMAT(DATEADD(HOUR, 17, DATEADD(DAY, -3, @Today)), 'MMM dd, yyyy h:mm tt'), DATEADD(DAY, -6, @TodayDate), @StaffId),
       (@Canon, N'StatusChange', N'Available', N'CheckedOut', N'Checked out', DATEADD(DAY, -6, @TodayDate), @StaffId);

/* =====================================================================
   E. Maria has the laptop and 2 HDMI cables out, due in 2 days.
   ===================================================================== */
DECLARE @C3 INT;
INSERT INTO dbo.Checkouts (BorrowerId, ReservationId, CheckoutDate, DueDate, IssuedByUserId, Status)
VALUES (@B1, NULL, DATEADD(MINUTE, 30, DATEADD(HOUR, 8, DATEADD(DAY, -1, @Today))), DATEADD(HOUR, 17, DATEADD(DAY, 2, @Today)), @StaffId, N'Active');
SET @C3 = SCOPE_IDENTITY();
INSERT INTO dbo.CheckoutItems (CheckoutId, EquipmentId, Quantity, CheckoutCondition) VALUES (@C3, @Laptop, 1, N'Good');

-- Each item is its own checkout, the same as in the app, so each can be returned separately.
INSERT INTO dbo.Checkouts (BorrowerId, ReservationId, CheckoutDate, DueDate, IssuedByUserId, Status)
VALUES (@B1, NULL, DATEADD(MINUTE, 30, DATEADD(HOUR, 8, DATEADD(DAY, -1, @Today))), DATEADD(HOUR, 17, DATEADD(DAY, 2, @Today)), @StaffId, N'Active');
SET @C3 = SCOPE_IDENTITY();
INSERT INTO dbo.CheckoutItems (CheckoutId, EquipmentId, Quantity, CheckoutCondition) VALUES (@C3, @Hdmi, 2, N'Good');

UPDATE dbo.Equipment SET Status = N'CheckedOut' WHERE EquipmentId = @Laptop;
INSERT INTO dbo.EquipmentHistory (EquipmentId, EventType, OldValue, NewValue, Reason, EventDate, RecordedByUserId)
VALUES (@Laptop, N'Checkout', N'In storage', N'1 unit to 2023-01542',
        N'Due ' + FORMAT(DATEADD(HOUR, 17, DATEADD(DAY, 2, @Today)), 'MMM dd, yyyy h:mm tt'), DATEADD(DAY, -1, @TodayDate), @StaffId),
       (@Laptop, N'StatusChange', N'Available', N'CheckedOut', N'Checked out', DATEADD(DAY, -1, @TodayDate), @StaffId),
       (@Hdmi, N'Checkout', N'In storage', N'2 units to 2023-01542',
        N'Due ' + FORMAT(DATEADD(HOUR, 17, DATEADD(DAY, 2, @Today)), 'MMM dd, yyyy h:mm tt'), DATEADD(DAY, -1, @TodayDate), @StaffId);

/* =====================================================================
   F. Upcoming and waiting bookings.
   ===================================================================== */
DECLARE @R4 INT;
-- Angela: projector approved for 3 days from now (the item shows as Reserved).
INSERT INTO dbo.Reservations (BorrowerId, EquipmentId, Quantity, PickupDate, ReturnDate, Status, CreatedByUserId, CreatedAt)
VALUES (@B3, @Proj, 1, DATEADD(HOUR, 8, DATEADD(DAY, 3, @Today)), DATEADD(HOUR, 17, DATEADD(DAY, 3, @Today)),
        N'Approved', @U3, DATEADD(HOUR, 13, DATEADD(DAY, -2, @Today)));
SET @R4 = SCOPE_IDENTITY();
INSERT INTO dbo.ReservationStatusLog (ReservationId, OldStatus, NewStatus, Reason, ChangedByUserId, ChangedAt)
VALUES (@R4, N'Pending', N'Approved', N'Approved for the practice-teaching demo', @StaffId, DATEADD(HOUR, 9, DATEADD(DAY, -1, @Today)));
UPDATE dbo.Equipment SET Status = N'Reserved' WHERE EquipmentId = @Proj;
INSERT INTO dbo.EquipmentHistory (EquipmentId, EventType, OldValue, NewValue, Reason, EventDate, RecordedByUserId)
VALUES (@Proj, N'StatusChange', N'Available', N'Reserved', N'Reservation approved', DATEADD(DAY, -1, @TodayDate), @StaffId);

-- Kevin: 2 microphones, waiting for approval.
INSERT INTO dbo.Reservations (BorrowerId, EquipmentId, Quantity, PickupDate, ReturnDate, Status, CreatedByUserId, CreatedAt)
VALUES (@B4, @Mic, 2, DATEADD(HOUR, 13, DATEADD(DAY, 5, @Today)), DATEADD(HOUR, 18, DATEADD(DAY, 5, @Today)),
        N'Pending', @U4, DATEADD(HOUR, 15, DATEADD(DAY, -1, @Today)));

-- Paolo: multimeter for a lab class, waiting for approval.
INSERT INTO dbo.Reservations (BorrowerId, EquipmentId, Quantity, PickupDate, ReturnDate, Status, CreatedByUserId, CreatedAt)
VALUES (@B5, @Multi, 1, DATEADD(HOUR, 9, DATEADD(DAY, 2, @Today)), DATEADD(HOUR, 17, DATEADD(DAY, 4, @Today)),
        N'Pending', @U5, DATEADD(HOUR, 16, DATEADD(DAY, -1, @Today)));

/* =====================================================================
   G. The network switch is being repaired (no damage report).
   ===================================================================== */
DECLARE @M2 INT;
INSERT INTO dbo.MaintenanceRequests (EquipmentId, DamageReportId, Quantity, IssueDescription, Status, AssignedTo,
                                     ScheduledDate, StartedOn, ReportedByUserId, ReportedAt)
VALUES (@Switch, NULL, 1, N'Ports 13-24 do not link. Suspected faulty power supply.', N'InProgress', N'Carla Dizon (IT Office)',
        DATEADD(DAY, -2, @TodayDate), DATEADD(DAY, -1, @TodayDate), @StaffId, DATEADD(HOUR, 10, DATEADD(DAY, -3, @Today)));
SET @M2 = SCOPE_IDENTITY();
INSERT INTO dbo.MaintenanceStatusLog (RequestId, NewStatus, Reason, ChangedByUserId, ChangedAt)
VALUES (@M2, N'Reported',   N'Ports 13-24 do not link', @StaffId, DATEADD(HOUR, 10, DATEADD(DAY, -3, @Today))),
       (@M2, N'Scheduled',  N'Assigned to the IT Office', @AdminId, DATEADD(HOUR, 14, DATEADD(DAY, -2, @Today))),
       (@M2, N'InProgress', N'Testing the power supply', @AdminId, DATEADD(HOUR, 9, DATEADD(DAY, -1, @Today)));

UPDATE dbo.Equipment SET Status = N'UnderMaintenance', Condition = N'Fair' WHERE EquipmentId = @Switch;
INSERT INTO dbo.EquipmentHistory (EquipmentId, EventType, OldValue, NewValue, Reason, EventDate, RecordedByUserId)
VALUES (@Switch, N'Maintenance', NULL, N'1 unit out of service', N'Ports 13-24 do not link', DATEADD(DAY, -3, @TodayDate), @StaffId),
       (@Switch, N'StatusChange', N'Available', N'UnderMaintenance', N'Ports 13-24 do not link', DATEADD(DAY, -3, @TodayDate), @StaffId),
       (@Switch, N'ConditionChange', N'Good', N'Fair', N'Half of the ports are not working', DATEADD(DAY, -3, @TodayDate), @StaffId);

/* =====================================================================
   H. Borrower requests (messages to the Admin).
   ===================================================================== */
INSERT INTO dbo.BorrowerRequests (BorrowerId, EquipmentName, Subject, Message, Status, CreatedAt,
                                  ResponseMessage, RespondedByUserId, RespondedAt, CancelledAt)
VALUES
    (@B3, N'Extension cord (10 m)', N'Extension cord for practice teaching',
     N'Can I also borrow a 10 m extension cord together with the projector?', N'Pending',
     DATEADD(HOUR, 16, DATEADD(DAY, -1, @Today)), NULL, NULL, NULL, NULL),
    (@B1, N'Dell Latitude 5440 Laptop', N'Laptop for capstone defense',
     N'Our group needs a laptop for our capstone defense rehearsal this week.', N'Approved',
     DATEADD(HOUR, 11, DATEADD(DAY, -3, @Today)), N'Approved. Pick it up at the IT Office.', @StaffId,
     DATEADD(HOUR, 9, DATEADD(DAY, -2, @Today)), NULL);

COMMIT TRANSACTION;

/* ---------- Summary ---------- */
PRINT N'Demo data added.';
SELECT e.AssetTag, e.Name, e.QuantityOnHand, e.Condition, e.Status
FROM dbo.Equipment e
ORDER BY e.AssetTag;
GO
