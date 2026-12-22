/* =====================================================================
   Excel import
   Adds the source (Photo or Excel) and the uploaded file name to the
   photo entry log, so both kinds of upload are listed in one place.
   Run once on an existing WineryERP database (after 06_PhotoEntry.sql).
   Safe to run again.
   ===================================================================== */
USE WineryERP;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF COL_LENGTH('dbo.ScanLogs', 'Source') IS NULL
    ALTER TABLE dbo.ScanLogs ADD Source NVARCHAR(10) NOT NULL
        CONSTRAINT DF_ScanLogs_Source DEFAULT ('Photo') WITH VALUES;
GO
IF COL_LENGTH('dbo.ScanLogs', 'FileName') IS NULL
    ALTER TABLE dbo.ScanLogs ADD FileName NVARCHAR(200) NULL;      -- the uploaded Excel / CSV file's name
GO
IF OBJECT_ID('dbo.CK_ScanLogs_Source', 'C') IS NULL
    ALTER TABLE dbo.ScanLogs ADD CONSTRAINT CK_ScanLogs_Source CHECK (Source IN ('Photo', 'Excel'));
GO

IF OBJECT_ID('dbo.vw_ScanLogs', 'V') IS NOT NULL DROP VIEW dbo.vw_ScanLogs;
GO
CREATE VIEW dbo.vw_ScanLogs AS
SELECT ScanId, ScannedAt, EntityTitle, Source, ScannedBy,
       CASE WHEN PhotoFiles IS NULL OR PhotoFiles = '' THEN 0
            WHEN Source = 'Excel' THEN 1 ELSE PageCount END AS Photos,
       FileName, PageCount, Status, EntriesFound, EntriesSaved, SavedIds,
       CAST(DurationMs / 1000.0 AS DECIMAL(8,1)) AS Seconds,
       InputTokens, OutputTokens, Model, Notes, ErrorMessage
FROM dbo.ScanLogs;
GO

PRINT 'Excel import log columns installed.';
