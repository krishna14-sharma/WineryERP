/* =====================================================================
   Photo entry log
   One row per photo reading: which register, how many pages, what the AI
   service found, how many entries were saved and their record numbers.
   Run once on an existing WineryERP database (after 01-05). Safe to run again.
   ===================================================================== */
USE WineryERP;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.ScanLogs', 'U') IS NULL
CREATE TABLE dbo.ScanLogs (
    ScanId        INT IDENTITY(1,1) PRIMARY KEY,
    EntityName    NVARCHAR(50)  NOT NULL,          -- register key, e.g. Attendance
    EntityTitle   NVARCHAR(100) NOT NULL,          -- register title shown to users
    PageCount     INT NOT NULL,
    PhotoFiles    NVARCHAR(2000) NULL,             -- relative paths under PhotoEntry.PhotoFolder, ';'-separated
    Model         NVARCHAR(60)  NULL,
    Status        NVARCHAR(20)  NOT NULL,          -- Reading, Read, Partly Saved, Saved, Failed
    EntriesFound  INT NULL,
    EntriesSaved  INT NULL,
    SavedIds      NVARCHAR(MAX) NULL,              -- record numbers created from this photo
    Notes         NVARCHAR(2000) NULL,             -- the AI service's remarks on the sheet
    ErrorMessage  NVARCHAR(1000) NULL,
    InputTokens   INT NULL,
    OutputTokens  INT NULL,
    DurationMs    INT NULL,
    ScannedBy     NVARCHAR(50)  NOT NULL,
    ScannedAt     DATETIME2(0)  NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ScanLogs_Date' AND object_id = OBJECT_ID('dbo.ScanLogs'))
    CREATE INDEX IX_ScanLogs_Date ON dbo.ScanLogs(ScannedAt DESC);
GO

IF OBJECT_ID('dbo.vw_ScanLogs', 'V') IS NOT NULL DROP VIEW dbo.vw_ScanLogs;
GO
CREATE VIEW dbo.vw_ScanLogs AS
SELECT ScanId, ScannedAt, EntityTitle, ScannedBy,
       CASE WHEN PhotoFiles IS NULL OR PhotoFiles = '' THEN 0 ELSE PageCount END AS Photos,
       PageCount, Status, EntriesFound, EntriesSaved, SavedIds,
       CAST(DurationMs / 1000.0 AS DECIMAL(8,1)) AS Seconds,
       InputTokens, OutputTokens, Model, Notes, ErrorMessage
FROM dbo.ScanLogs;
GO

PRINT 'Photo entry log installed.';
