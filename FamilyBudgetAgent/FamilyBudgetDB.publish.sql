-- Drop target tables if they already exist
PRINT N'Dropping all target tables (if they exists) ...';
GO
DROP TABLE IF EXISTS fb.[BudgetParticipant];
DROP TABLE IF EXISTS fb.[ExpenseEntry];
DROP TABLE IF EXISTS fb.[IncomeEntry];
DROP TABLE IF EXISTS fb.[IncomeSource];
DROP TABLE IF EXISTS fb.[BudgetAccount];
GO
--drop the schema fb if it exists
PRINT N'Dropping schema fb (if it exists) ...';
GO
DROP SCHEMA IF EXISTS fb;
Go

-- Recreate the schema
PRINT N'Creating schema fb...';
GO
CREATE SCHEMA fb;
GO

-- Create the tables

--The account that the budget is related to (this can be used to group users)
PRINT N'Creating Table [fb].[BudgetAccount]...';
GO
CREATE TABLE [fb].[BudgetAccount]
(
	[AccountID]   UNIQUEIDENTIFIER NOT NULL PRIMARY KEY, 
    [AccountName] NVARCHAR(50) NOT NULL, 
    [Description] NVARCHAR(1024) NOT NULL, 
    [CreateDate]  DATETIMEOFFSET NOT NULL
)

-- Store the users of the system
PRINT N'Creating Table [fb].[BudgetParticipant]...';
GO
CREATE TABLE [fb].[BudgetParticipant] (
    [ParticipantID] UNIQUEIDENTIFIER   NOT NULL,
    [AccountID]     UNIQUEIDENTIFIER   NOT NULL,
    [FirstName]      NVARCHAR (50)      NOT NULL,
    [LastName]      NVARCHAR (50)      NOT NULL,
    [Email]         NVARCHAR (50)      NOT NULL,
    [Passcode]      NVARCHAR (50)      NOT NULL,
    [YearlyBudget]  FLOAT (53)         NOT NULL,
    [CreateDate]    DATETIMEOFFSET (7) NOT NULL,
    PRIMARY KEY CLUSTERED ([ParticipantID] ASC)
);
GO

-- Stores any expenses that have been made  
PRINT N'Creating Table [fb].[ExpenseEntry]...';
GO
CREATE TABLE [fb].[ExpenseEntry]
(
	[EntryID] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY, 
    [Reason] NVARCHAR(128) NOT NULL, 
    [Category] NVARCHAR(50) NOT NULL, 
    [Amount] FLOAT NOT NULL, 
    [AccountID] UNIQUEIDENTIFIER NOT NULL, 
    [ParticipantID] UNIQUEIDENTIFIER NOT NULL, 
    [CreateDate] DATETIMEOFFSET NOT NULL, 
    [Exclude] BIT NOT NULL DEFAULT 0, 
    [Notes] NVARCHAR(MAX) NULL
);
GO

-- Store income that has been received
PRINT N'Creating Table [fb].[IncomeEntry]...';
GO
CREATE TABLE [fb].[IncomeEntry] (
    [IncomeID]       UNIQUEIDENTIFIER   NOT NULL,
    [IncomeSourceID] UNIQUEIDENTIFIER   NOT NULL,
    [AccountID]      UNIQUEIDENTIFIER   NOT NULL,
    [ParticipantID]  UNIQUEIDENTIFIER   NOT NULL,
    [Amount]         FLOAT (53)         NOT NULL,
    [Note]           NVARCHAR (128)     NOT NULL,
    [Category]       NVARCHAR (50)      NOT NULL,
    [CreateDate]     DATETIMEOFFSET (7) NOT NULL,
    PRIMARY KEY CLUSTERED ([IncomeID] ASC)
);
GO


-- Store the source of revenue received
PRINT N'Creating Table [fb].[IncomeSource]...';
GO
CREATE TABLE [fb].[IncomeSource] (
    [IncomeSourceID] UNIQUEIDENTIFIER   NOT NULL,
    [Name]           NVARCHAR (50)      NOT NULL,
    [Description]    NVARCHAR (512)     NOT NULL,
    [AccountID]      UNIQUEIDENTIFIER   NOT NULL,
    [ParticipantID]  UNIQUEIDENTIFIER   NOT NULL,
    [CreateDate]     DATETIMEOFFSET (7) NOT NULL,
    PRIMARY KEY CLUSTERED ([IncomeSourceID] ASC)
);
GO