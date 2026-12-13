/* =====================================================================
   Equipment Checkout and Maintenance System - database schema
   Run this script against (localdb)\MSSQLLocalDB (or .\SQLEXPRESS).
   It is safe to run more than once: it only creates what is missing.

   Tables so far: Users, Borrowers.
   The other tables from the roadmap are added in later phases.
   ===================================================================== */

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
   Status: Pending (signed up, waiting for staff), Active, Suspended, Inactive.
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
        MaxItems      INT               NOT NULL CONSTRAINT DF_Borrowers_MaxItems DEFAULT (3),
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
