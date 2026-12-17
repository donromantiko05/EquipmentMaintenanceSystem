/* =====================================================================
   Migration: the Admin's reply to a borrower request is optional
   Run this on an EXISTING EquipmentDb, after 08_migration_maintenance.sql.
   It only removes the rule that a declined request needs a reason.
   No data is changed. It is safe to run more than once.

   Subject stays NOT NULL: the borrower may leave it empty, but then the
   app stores a short subject, for example "Request: Projector".

   A brand-new database does not need this file: 01_schema.sql already
   matches it. Keep the two files the same.
   ===================================================================== */

USE EquipmentDb;
GO

IF OBJECT_ID(N'dbo.CK_BorrowerRequests_DeclineReason', N'C') IS NOT NULL
BEGIN
    ALTER TABLE dbo.BorrowerRequests DROP CONSTRAINT CK_BorrowerRequests_DeclineReason;
END;
GO
