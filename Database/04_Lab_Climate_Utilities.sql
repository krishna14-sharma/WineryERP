/* =====================================================================
   Vineyard & Winery ERP  -  Lab & Samples, Temperature & Climate, Utilities
   ---------------------------------------------------------------------
   NEW INSTALL : run 01_Schema.sql, 02_SeedData.sql, then THIS script,
                 then (optional) 05_SeedData_Lab_Climate_Utilities.sql
   UPGRADE     : from v2 run THIS script only (from v1 run 03 first).
   The script is safe to run more than once.

   Adds
     - Sample Register (all lab tests now link to a sample ID)
     - Reagent / chemical lots with expiry dates, and reagent usage
     - Tank temperature log (setpoint vs actual, chiller / jacket status)
     - Area climate log with temperature / humidity targets per area
       (barrel room 70-80 % RH)
     - Electricity main and sub-meter readings with automatic units
     - DG set run hours and diesel, solar generation
   ===================================================================== */
USE WineryERP;
GO
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* =====================================================================
   1. MASTERS
   ===================================================================== */
IF OBJECT_ID('dbo.ClimateAreas', 'U') IS NULL
CREATE TABLE dbo.ClimateAreas (
    AreaId      INT IDENTITY(1,1) PRIMARY KEY,
    AreaName    NVARCHAR(60) NOT NULL UNIQUE,
    TempMinC    DECIMAL(5,2) NULL,
    TempMaxC    DECIMAL(5,2) NULL,
    RHMinPct    DECIMAL(5,2) NULL,
    RHMaxPct    DECIMAL(5,2) NULL,
    Notes       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

IF OBJECT_ID('dbo.ElectricMeters', 'U') IS NULL
CREATE TABLE dbo.ElectricMeters (
    MeterId     INT IDENTITY(1,1) PRIMARY KEY,
    MeterCode   NVARCHAR(20) NOT NULL UNIQUE,
    MeterName   NVARCHAR(80) NOT NULL,
    MeterType   NVARCHAR(15) NOT NULL CHECK (MeterType IN ('Main','Sub-meter')),
    Feeds       NVARCHAR(60) NULL,
    Multiplier  DECIMAL(10,3) NOT NULL DEFAULT 1 CHECK (Multiplier > 0),
    SerialNo    NVARCHAR(40) NULL,
    IsActive    BIT NOT NULL DEFAULT 1,
    Notes       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

IF OBJECT_ID('dbo.Generators', 'U') IS NULL
CREATE TABLE dbo.Generators (
    GeneratorId INT IDENTITY(1,1) PRIMARY KEY,
    Code        NVARCHAR(20) NOT NULL UNIQUE,
    Name        NVARCHAR(80) NOT NULL,
    SourceType  NVARCHAR(15) NOT NULL CHECK (SourceType IN ('DG Set','Solar Plant')),
    Rating      NVARCHAR(30) NULL,
    IsActive    BIT NOT NULL DEFAULT 1,
    Notes       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
GO

/* =====================================================================
   2. TRANSACTION TABLES  (computed columns that call functions are
      added in section 4, after the functions exist)
   ===================================================================== */
IF OBJECT_ID('dbo.Samples', 'U') IS NULL
CREATE TABLE dbo.Samples (
    SampleId     INT IDENTITY(1,1) PRIMARY KEY,
    SampleCode   NVARCHAR(30) NOT NULL UNIQUE,
    SampledAt    DATETIME2(0) NOT NULL,
    SourceType   NVARCHAR(15) NOT NULL CHECK (SourceType IN ('Vine Row','Tank','Barrel','Bottle')),
    SectionId    INT NULL REFERENCES dbo.VineyardSections(SectionId),
    RowId        INT NULL REFERENCES dbo.VineyardRows(RowId),
    VesselId     INT NULL REFERENCES dbo.Vessels(VesselId),
    RunId        INT NULL REFERENCES dbo.BottlingRuns(RunId),
    BatchId      INT NULL REFERENCES dbo.Batches(BatchId),
    SampledById  INT NULL REFERENCES dbo.Employees(EmployeeId),
    Purpose      NVARCHAR(100) NULL,
    QuantityMl   DECIMAL(8,1) NULL,
    Remarks      NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

IF OBJECT_ID('dbo.ReagentLots', 'U') IS NULL
CREATE TABLE dbo.ReagentLots (
    LotId          INT IDENTITY(1,1) PRIMARY KEY,
    ReagentName    NVARCHAR(100) NOT NULL,
    Grade          NVARCHAR(40) NULL,
    LotNo          NVARCHAR(40) NOT NULL,
    VendorId       INT NULL REFERENCES dbo.Vendors(VendorId),
    ReceivedDate   DATE NOT NULL,
    ExpiryDate     DATE NOT NULL,
    OpenedDate     DATE NULL,
    ShelfLifeAfterOpeningDays INT NULL CHECK (ShelfLifeAfterOpeningDays > 0),
    QtyReceived    DECIMAL(12,3) NOT NULL CHECK (QtyReceived > 0),
    Unit           NVARCHAR(10) NOT NULL,
    StorageLocation NVARCHAR(60) NULL,
    Remarks        NVARCHAR(400) NULL,
    /* Expiry used for every check: the printed date, or the opened date + in-use shelf life if that comes first */
    EffectiveExpiry AS (CASE WHEN OpenedDate IS NOT NULL AND ShelfLifeAfterOpeningDays IS NOT NULL
                                  AND DATEADD(DAY, ShelfLifeAfterOpeningDays, OpenedDate) < ExpiryDate
                             THEN DATEADD(DAY, ShelfLifeAfterOpeningDays, OpenedDate) ELSE ExpiryDate END),
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL,
    CONSTRAINT UQ_ReagentLots UNIQUE (ReagentName, LotNo)
);

IF OBJECT_ID('dbo.TankTempLogs', 'U') IS NULL
CREATE TABLE dbo.TankTempLogs (
    TempLogId     INT IDENTITY(1,1) PRIMARY KEY,
    LogDateTime   DATETIME2(0) NOT NULL,
    VesselId      INT NOT NULL REFERENCES dbo.Vessels(VesselId),
    SetpointC     DECIMAL(5,2) NOT NULL,
    ActualC       DECIMAL(5,2) NOT NULL,
    DeviationC    AS (CAST(ActualC - SetpointC AS DECIMAL(5,2))),
    ChillerStatus NVARCHAR(15) NOT NULL,
    JacketStatus  NVARCHAR(15) NOT NULL,
    /* OK within 1.0 C of setpoint, Watch within 2.0 C, Alarm beyond; any Fault overrides */
    TempStatus    AS (CASE WHEN ChillerStatus = 'Fault' OR JacketStatus = 'Fault' THEN 'Equipment Fault'
                           WHEN ABS(ActualC - SetpointC) <= 1.0 THEN 'OK'
                           WHEN ABS(ActualC - SetpointC) <= 2.0 THEN 'Watch'
                           ELSE 'Alarm' END),
    RecordedById  INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TankTempLogs_Vessel')
    CREATE INDEX IX_TankTempLogs_Vessel ON dbo.TankTempLogs(VesselId, LogDateTime);

IF OBJECT_ID('dbo.ClimateLogs', 'U') IS NULL
CREATE TABLE dbo.ClimateLogs (
    ClimateLogId  INT IDENTITY(1,1) PRIMARY KEY,
    LogDateTime   DATETIME2(0) NOT NULL,
    AreaId        INT NOT NULL REFERENCES dbo.ClimateAreas(AreaId),
    TemperatureC  DECIMAL(5,2) NOT NULL,
    HumidityPct   DECIMAL(5,2) NOT NULL CHECK (HumidityPct BETWEEN 0 AND 100),
    Instrument    NVARCHAR(40) NULL,
    RecordedById  INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ClimateLogs_Area')
    CREATE INDEX IX_ClimateLogs_Area ON dbo.ClimateLogs(AreaId, LogDateTime);

IF OBJECT_ID('dbo.MeterReadings', 'U') IS NULL
CREATE TABLE dbo.MeterReadings (
    ReadingId     INT IDENTITY(1,1) PRIMARY KEY,
    ReadingDate   DATE NOT NULL,
    MeterId       INT NOT NULL REFERENCES dbo.ElectricMeters(MeterId),
    ReadingKwh    DECIMAL(14,2) NOT NULL CHECK (ReadingKwh >= 0),
    MeterReset    BIT NOT NULL DEFAULT 0,
    ReadById      INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL,
    CONSTRAINT UQ_MeterReadings UNIQUE (MeterId, ReadingDate)
);

IF OBJECT_ID('dbo.DGLogs', 'U') IS NULL
CREATE TABLE dbo.DGLogs (
    DGLogId          INT IDENTITY(1,1) PRIMARY KEY,
    LogDate          DATE NOT NULL,
    GeneratorId      INT NOT NULL REFERENCES dbo.Generators(GeneratorId),
    Reason           NVARCHAR(20) NOT NULL,
    StartTime        TIME(0) NULL,
    EndTime          TIME(0) NULL,
    HourMeterStart   DECIMAL(10,1) NOT NULL CHECK (HourMeterStart >= 0),
    HourMeterEnd     DECIMAL(10,1) NOT NULL,
    RunHours         AS (CAST(HourMeterEnd - HourMeterStart AS DECIMAL(10,1))),
    DieselConsumedL  DECIMAL(10,2) NOT NULL CHECK (DieselConsumedL >= 0),
    DieselFilledL    DECIMAL(10,2) NULL,
    LitresPerHour    AS (CAST(DieselConsumedL / NULLIF(HourMeterEnd - HourMeterStart, 0) AS DECIMAL(8,2))),
    EnergyKwh        DECIMAL(10,1) NULL,
    OperatorId       INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks          NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL,
    CONSTRAINT CK_DGLogs_Hours CHECK (HourMeterEnd >= HourMeterStart)
);

IF OBJECT_ID('dbo.SolarLogs', 'U') IS NULL
CREATE TABLE dbo.SolarLogs (
    SolarLogId         INT IDENTITY(1,1) PRIMARY KEY,
    LogDate            DATE NOT NULL,
    GeneratorId        INT NOT NULL REFERENCES dbo.Generators(GeneratorId),
    GenerationKwh      DECIMAL(10,2) NOT NULL CHECK (GenerationKwh >= 0),
    InverterReadingKwh DECIMAL(14,1) NULL,
    PeakKw             DECIMAL(8,2) NULL,
    ExportKwh          DECIMAL(10,2) NULL,
    Weather            NVARCHAR(20) NULL,
    RecordedById       INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks            NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL,
    CONSTRAINT UQ_SolarLogs UNIQUE (GeneratorId, LogDate)
);
GO

IF OBJECT_ID('dbo.ReagentUsage', 'U') IS NULL
CREATE TABLE dbo.ReagentUsage (
    UsageId     INT IDENTITY(1,1) PRIMARY KEY,
    UseDate     DATE NOT NULL,
    LotId       INT NOT NULL REFERENCES dbo.ReagentLots(LotId),
    Quantity    DECIMAL(12,3) NOT NULL CHECK (Quantity > 0),
    TestId      INT NULL REFERENCES dbo.LabTests(TestId),
    Purpose     NVARCHAR(200) NULL,
    UsedById    INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks     NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ReagentUsage_Lot')
    CREATE INDEX IX_ReagentUsage_Lot ON dbo.ReagentUsage(LotId);
GO

/* =====================================================================
   3. FUNCTIONS  (created only while no computed column depends on them,
      so the script can be re-run safely)
   ===================================================================== */
/* Readable description of where a sample came from: "S1 / R2", "F5", "B1", "R26-001" */
/* Created only while no computed column uses it yet: SQL Server refuses to ALTER a function
   that a computed column depends on, so a re-run leaves the installed version in place. */
IF COL_LENGTH('dbo.Samples', 'SourceRef') IS NULL
BEGIN
    IF OBJECT_ID('dbo.fn_SampleSource') IS NOT NULL DROP FUNCTION dbo.fn_SampleSource;
    EXEC(N'CREATE FUNCTION dbo.fn_SampleSource (@SourceType NVARCHAR(15), @RowId INT, @VesselId INT, @RunId INT)
RETURNS NVARCHAR(60)
AS
BEGIN
    IF @SourceType = ''Vine Row''
        RETURN (SELECT s.SectionCode + N'' / '' + r.RowCode FROM dbo.VineyardRows r JOIN dbo.VineyardSections s ON s.SectionId = r.SectionId WHERE r.RowId = @RowId);
    IF @SourceType IN (''Tank'',''Barrel'')
        RETURN (SELECT VesselCode FROM dbo.Vessels WHERE VesselId = @VesselId);
    IF @SourceType = ''Bottle''
        RETURN (SELECT RunCode FROM dbo.BottlingRuns WHERE RunId = @RunId);
    RETURN NULL;
END');
END
GO

/* Compares a reading with the area's targets: OK, RH Low, RH High, Temp Low, Temp High (combined), or No target */
/* Created only while no computed column uses it yet: SQL Server refuses to ALTER a function
   that a computed column depends on, so a re-run leaves the installed version in place. */
IF COL_LENGTH('dbo.ClimateLogs', 'ClimateStatus') IS NULL
BEGIN
    IF OBJECT_ID('dbo.fn_ClimateStatus') IS NOT NULL DROP FUNCTION dbo.fn_ClimateStatus;
    EXEC(N'CREATE FUNCTION dbo.fn_ClimateStatus (@AreaId INT, @Temp DECIMAL(5,2), @RH DECIMAL(5,2))
RETURNS NVARCHAR(40)
AS
BEGIN
    DECLARE @tmin DECIMAL(5,2), @tmax DECIMAL(5,2), @hmin DECIMAL(5,2), @hmax DECIMAL(5,2);
    SELECT @tmin = TempMinC, @tmax = TempMaxC, @hmin = RHMinPct, @hmax = RHMaxPct FROM dbo.ClimateAreas WHERE AreaId = @AreaId;
    IF @tmin IS NULL AND @tmax IS NULL AND @hmin IS NULL AND @hmax IS NULL RETURN N''No target'';
    DECLARE @s NVARCHAR(40) = N'''';
    IF @RH < @hmin SET @s = @s + N'', RH Low'';
    IF @RH > @hmax SET @s = @s + N'', RH High'';
    IF @Temp < @tmin SET @s = @s + N'', Temp Low'';
    IF @Temp > @tmax SET @s = @s + N'', Temp High'';
    RETURN CASE WHEN @s = N'''' THEN N''OK'' ELSE STUFF(@s, 1, 2, N'''') END;
END');
END
GO

/* The meter's last reading before the given date */
/* Created only while no computed column uses it yet: SQL Server refuses to ALTER a function
   that a computed column depends on, so a re-run leaves the installed version in place. */
IF COL_LENGTH('dbo.MeterReadings', 'PreviousKwh') IS NULL
BEGIN
    IF OBJECT_ID('dbo.fn_PrevMeterReading') IS NOT NULL DROP FUNCTION dbo.fn_PrevMeterReading;
    EXEC(N'CREATE FUNCTION dbo.fn_PrevMeterReading (@MeterId INT, @Date DATE)
RETURNS DECIMAL(14,2)
AS
BEGIN
    RETURN (SELECT TOP 1 ReadingKwh FROM dbo.MeterReadings WHERE MeterId = @MeterId AND ReadingDate < @Date ORDER BY ReadingDate DESC);
END');
END
GO

/* Units consumed since the previous reading x meter multiplier (CT ratio).
   Meter reset / replaced: the counter restarted at 0, so the reading itself is the consumption.
   First reading of a meter: NULL (it is the opening reading). */
/* Created only while no computed column uses it yet: SQL Server refuses to ALTER a function
   that a computed column depends on, so a re-run leaves the installed version in place. */
IF COL_LENGTH('dbo.MeterReadings', 'UnitsKwh') IS NULL
BEGIN
    IF OBJECT_ID('dbo.fn_MeterUnits') IS NOT NULL DROP FUNCTION dbo.fn_MeterUnits;
    EXEC(N'CREATE FUNCTION dbo.fn_MeterUnits (@MeterId INT, @Date DATE, @Reading DECIMAL(14,2), @Reset BIT)
RETURNS DECIMAL(14,2)
AS
BEGIN
    DECLARE @mult DECIMAL(10,3) = (SELECT Multiplier FROM dbo.ElectricMeters WHERE MeterId = @MeterId);
    IF @Reset = 1 RETURN CAST(@Reading * ISNULL(@mult, 1) AS DECIMAL(14,2));
    DECLARE @prev DECIMAL(14,2) = dbo.fn_PrevMeterReading(@MeterId, @Date);
    IF @prev IS NULL RETURN NULL;
    RETURN CAST((@Reading - @prev) * ISNULL(@mult, 1) AS DECIMAL(14,2));
END');
END
GO

/* =====================================================================
   4. COMPUTED COLUMNS THAT USE FUNCTIONS
   ===================================================================== */
IF COL_LENGTH('dbo.Samples', 'SourceRef') IS NULL
    ALTER TABLE dbo.Samples ADD SourceRef AS (dbo.fn_SampleSource(SourceType, RowId, VesselId, RunId));
IF COL_LENGTH('dbo.ClimateLogs', 'ClimateStatus') IS NULL
    ALTER TABLE dbo.ClimateLogs ADD ClimateStatus AS (dbo.fn_ClimateStatus(AreaId, TemperatureC, HumidityPct));
IF COL_LENGTH('dbo.MeterReadings', 'PreviousKwh') IS NULL
    ALTER TABLE dbo.MeterReadings ADD PreviousKwh AS (dbo.fn_PrevMeterReading(MeterId, ReadingDate));
IF COL_LENGTH('dbo.MeterReadings', 'UnitsKwh') IS NULL
    ALTER TABLE dbo.MeterReadings ADD UnitsKwh AS (dbo.fn_MeterUnits(MeterId, ReadingDate, ReadingKwh, MeterReset));
GO

/* =====================================================================
   5. LINK TESTS TO SAMPLES
      - LabTests.SampleId becomes required; existing tests get a sample
        created for them automatically.
      - LabTests.BatchId becomes optional (a vine-row sample has no batch).
      - BrixReadings may optionally carry a SampleId.
   ===================================================================== */
IF COL_LENGTH('dbo.LabTests', 'SampleId') IS NULL
    ALTER TABLE dbo.LabTests ADD SampleId INT NULL;
IF COL_LENGTH('dbo.BrixReadings', 'SampleId') IS NULL
    ALTER TABLE dbo.BrixReadings ADD SampleId INT NULL;
GO

/* BatchId NOT NULL -> NULL: the foreign key must be dropped and re-added around the change */
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.LabTests') AND name = 'BatchId' AND is_nullable = 0)
BEGIN
    DECLARE @fk SYSNAME, @sql NVARCHAR(400);
    SELECT @fk = fk.name
    FROM sys.foreign_keys fk
    JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
    JOIN sys.columns c ON c.object_id = fkc.parent_object_id AND c.column_id = fkc.parent_column_id
    WHERE fk.parent_object_id = OBJECT_ID('dbo.LabTests') AND c.name = 'BatchId';
    IF @fk IS NOT NULL
    BEGIN
        SET @sql = N'ALTER TABLE dbo.LabTests DROP CONSTRAINT ' + QUOTENAME(@fk);
        EXEC (@sql);
    END
    ALTER TABLE dbo.LabTests ALTER COLUMN BatchId INT NULL;
    ALTER TABLE dbo.LabTests ADD CONSTRAINT FK_LabTests_Batch FOREIGN KEY (BatchId) REFERENCES dbo.Batches(BatchId);
END
GO

/* One sample for every existing test that has none */
IF EXISTS (SELECT 1 FROM dbo.LabTests WHERE SampleId IS NULL)
BEGIN
    INSERT INTO dbo.Samples (SampleCode, SampledAt, SourceType, VesselId, BatchId, SampledById, Purpose, Remarks, CreatedBy)
    SELECT N'SMP-LT' + RIGHT(N'00000' + CAST(t.TestId AS NVARCHAR(10)), 5),
           DATEADD(HOUR, 9, CAST(t.TestDate AS DATETIME2(0))),
           CASE WHEN v.VesselType = 'Oak Barrel' THEN 'Barrel' ELSE 'Tank' END,
           t.VesselId, t.BatchId, t.TestedById, N'Lab analysis',
           N'Created automatically for an existing lab test', N'upgrade'
    FROM dbo.LabTests t
    LEFT JOIN dbo.Vessels v ON v.VesselId = t.VesselId
    WHERE t.SampleId IS NULL;

    UPDATE t SET t.SampleId = s.SampleId
    FROM dbo.LabTests t
    JOIN dbo.Samples s ON s.SampleCode = N'SMP-LT' + RIGHT(N'00000' + CAST(t.TestId AS NVARCHAR(10)), 5)
    WHERE t.SampleId IS NULL;
END
GO

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.LabTests') AND name = 'SampleId' AND is_nullable = 1)
    ALTER TABLE dbo.LabTests ALTER COLUMN SampleId INT NOT NULL;
IF OBJECT_ID('dbo.FK_LabTests_Sample', 'F') IS NULL
    ALTER TABLE dbo.LabTests ADD CONSTRAINT FK_LabTests_Sample FOREIGN KEY (SampleId) REFERENCES dbo.Samples(SampleId);
IF OBJECT_ID('dbo.FK_BrixReadings_Sample', 'F') IS NULL
    ALTER TABLE dbo.BrixReadings ADD CONSTRAINT FK_BrixReadings_Sample FOREIGN KEY (SampleId) REFERENCES dbo.Samples(SampleId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_LabTests_Sample')
    CREATE INDEX IX_LabTests_Sample ON dbo.LabTests(SampleId);
GO

/* =====================================================================
   6. REPORTING VIEWS
   ===================================================================== */
IF OBJECT_ID('dbo.vw_ReagentStock', 'V') IS NOT NULL DROP VIEW dbo.vw_ReagentStock;
GO
CREATE VIEW dbo.vw_ReagentStock AS
SELECT l.LotId, l.ReagentName, l.Grade, l.LotNo, l.Unit, l.QtyReceived,
       CAST(ISNULL(u.Used, 0) AS DECIMAL(12,3)) AS Used,
       CAST(l.QtyReceived - ISNULL(u.Used, 0) AS DECIMAL(12,3)) AS Balance,
       l.ReceivedDate, l.OpenedDate, l.EffectiveExpiry,
       DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.EffectiveExpiry) AS DaysToExpiry,
       CASE WHEN l.QtyReceived - ISNULL(u.Used, 0) <= 0 THEN 'Used Up'
            WHEN l.EffectiveExpiry < CAST(GETDATE() AS DATE) THEN 'Expired'
            WHEN DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.EffectiveExpiry) <= 30 THEN 'Expiring Soon'
            ELSE 'OK' END AS ExpiryStatus,
       l.StorageLocation, vd.VendorName AS Vendor
FROM dbo.ReagentLots l
LEFT JOIN dbo.Vendors vd ON vd.VendorId = l.VendorId
OUTER APPLY (SELECT SUM(Quantity) AS Used FROM dbo.ReagentUsage WHERE LotId = l.LotId) u;
GO

IF OBJECT_ID('dbo.vw_TankTempToday', 'V') IS NOT NULL DROP VIEW dbo.vw_TankTempToday;
GO
CREATE VIEW dbo.vw_TankTempToday AS
SELECT v.VesselId, v.VesselCode, v.VesselType, v.Location,
       t.LogDateTime AS LastReadingAt, t.SetpointC, t.ActualC, t.DeviationC, t.ChillerStatus, t.JacketStatus,
       ISNULL(t.TempStatus, 'Not logged') AS TodayStatus,
       ISNULL(c.Readings, 0) AS ReadingsToday
FROM dbo.Vessels v
OUTER APPLY (SELECT TOP 1 x.LogDateTime, x.SetpointC, x.ActualC, x.DeviationC, x.ChillerStatus, x.JacketStatus, x.TempStatus
             FROM dbo.TankTempLogs x
             WHERE x.VesselId = v.VesselId AND x.LogDateTime >= CAST(CAST(GETDATE() AS DATE) AS DATETIME2(0))
             ORDER BY x.LogDateTime DESC) t
OUTER APPLY (SELECT COUNT(*) AS Readings FROM dbo.TankTempLogs x
             WHERE x.VesselId = v.VesselId AND x.LogDateTime >= CAST(CAST(GETDATE() AS DATE) AS DATETIME2(0))) c;
GO

IF OBJECT_ID('dbo.vw_ClimateToday', 'V') IS NOT NULL DROP VIEW dbo.vw_ClimateToday;
GO
CREATE VIEW dbo.vw_ClimateToday AS
SELECT a.AreaId, a.AreaName,
       CASE WHEN a.TempMinC IS NULL AND a.TempMaxC IS NULL THEN NULL
            ELSE ISNULL(CONVERT(NVARCHAR(10), a.TempMinC), N'-') + N' to ' + ISNULL(CONVERT(NVARCHAR(10), a.TempMaxC), N'-') + N' C' END AS TempTarget,
       CASE WHEN a.RHMinPct IS NULL AND a.RHMaxPct IS NULL THEN NULL
            ELSE ISNULL(CONVERT(NVARCHAR(10), a.RHMinPct), N'-') + N' to ' + ISNULL(CONVERT(NVARCHAR(10), a.RHMaxPct), N'-') + N' %' END AS RHTarget,
       l.LogDateTime AS LastReadingAt, l.TemperatureC, l.HumidityPct,
       ISNULL(l.ClimateStatus, 'Not logged') AS TodayStatus,
       ISNULL(c.Readings, 0) AS ReadingsToday
FROM dbo.ClimateAreas a
OUTER APPLY (SELECT TOP 1 x.LogDateTime, x.TemperatureC, x.HumidityPct, x.ClimateStatus
             FROM dbo.ClimateLogs x
             WHERE x.AreaId = a.AreaId AND x.LogDateTime >= CAST(CAST(GETDATE() AS DATE) AS DATETIME2(0))
             ORDER BY x.LogDateTime DESC) l
OUTER APPLY (SELECT COUNT(*) AS Readings FROM dbo.ClimateLogs x
             WHERE x.AreaId = a.AreaId AND x.LogDateTime >= CAST(CAST(GETDATE() AS DATE) AS DATETIME2(0))) c;
GO

IF OBJECT_ID('dbo.vw_EnergyMonthly', 'V') IS NOT NULL DROP VIEW dbo.vw_EnergyMonthly;
GO
/* One row per month per energy source. "Unmetered / common loads" = main meter minus all sub-meters.
   A meter reading closes the period up to the day before it, so a reading taken on 1 Nov counts
   as October's consumption (daily readings: the reading on the 15th covers the 14th). */
CREATE VIEW dbo.vw_EnergyMonthly AS
WITH grid AS (
    SELECT DATEFROMPARTS(YEAR(c.D), MONTH(c.D), 1) AS MonthStart,
           m.MeterId, m.MeterCode, m.MeterName, m.MeterType,
           SUM(r.UnitsKwh) AS Units, COUNT(r.UnitsKwh) AS Entries
    FROM dbo.MeterReadings r JOIN dbo.ElectricMeters m ON m.MeterId = r.MeterId
    CROSS APPLY (SELECT DATEADD(DAY, -1, r.ReadingDate) AS D) c      -- a reading closes the day before it
    WHERE r.UnitsKwh IS NOT NULL                                     -- skip opening readings
    GROUP BY DATEFROMPARTS(YEAR(c.D), MONTH(c.D), 1), m.MeterId, m.MeterCode, m.MeterName, m.MeterType
), allrows AS (
    SELECT MonthStart, MeterCode + N' - ' + MeterName AS Source,
           CASE MeterType WHEN 'Main' THEN N'Grid - main meter' ELSE N'Grid - sub-meter' END AS SourceType,
           CAST(Units AS DECIMAL(14,2)) AS UnitsKwh, CAST(NULL AS DECIMAL(12,1)) AS RunHours, CAST(NULL AS DECIMAL(12,2)) AS DieselL,
           Entries, CASE MeterType WHEN 'Main' THEN 1 ELSE 2 END AS SortKey
    FROM grid
    UNION ALL
    SELECT g.MonthStart, N'Unmetered / common loads', N'Calculated (main - sub-meters)',
           CAST(SUM(CASE WHEN g.MeterType = 'Main' THEN g.Units ELSE -g.Units END) AS DECIMAL(14,2)), NULL, NULL, NULL, 3
    FROM grid g
    GROUP BY g.MonthStart
    HAVING SUM(CASE WHEN g.MeterType = 'Main' THEN 1 ELSE 0 END) > 0
    UNION ALL
    SELECT DATEFROMPARTS(YEAR(d.LogDate), MONTH(d.LogDate), 1), gn.Code + N' - ' + gn.Name, N'DG set',
           CAST(SUM(d.EnergyKwh) AS DECIMAL(14,2)), CAST(SUM(d.RunHours) AS DECIMAL(12,1)), CAST(SUM(d.DieselConsumedL) AS DECIMAL(12,2)), COUNT(*), 4
    FROM dbo.DGLogs d JOIN dbo.Generators gn ON gn.GeneratorId = d.GeneratorId
    GROUP BY DATEFROMPARTS(YEAR(d.LogDate), MONTH(d.LogDate), 1), gn.Code, gn.Name
    UNION ALL
    SELECT DATEFROMPARTS(YEAR(s.LogDate), MONTH(s.LogDate), 1), gn.Code + N' - ' + gn.Name, N'Solar',
           CAST(SUM(s.GenerationKwh) AS DECIMAL(14,2)), NULL, NULL, COUNT(*), 5
    FROM dbo.SolarLogs s JOIN dbo.Generators gn ON gn.GeneratorId = s.GeneratorId
    GROUP BY DATEFROMPARTS(YEAR(s.LogDate), MONTH(s.LogDate), 1), gn.Code, gn.Name
)
SELECT CAST(ROW_NUMBER() OVER (ORDER BY MonthStart DESC, SortKey, Source) AS INT) AS RowId,
       MonthStart, Source, SourceType, UnitsKwh, RunHours, DieselL, Entries
FROM allrows;
GO

/* =====================================================================
   7. LOOKUP VIEWS (Id, Text, ParentId) for the new dropdowns
   ===================================================================== */
IF OBJECT_ID('dbo.lk_Samples', 'V') IS NOT NULL DROP VIEW dbo.lk_Samples;
GO
CREATE VIEW dbo.lk_Samples AS
SELECT SampleId AS Id,
       SampleCode + N' - ' + SourceType + ISNULL(N' ' + SourceRef, N'') + N' (' + CONVERT(NVARCHAR(11), CAST(SampledAt AS DATE), 106) + N')' AS [Text],
       CAST(NULL AS INT) AS ParentId
FROM dbo.Samples;
GO
IF OBJECT_ID('dbo.lk_SampleVessels', 'V') IS NOT NULL DROP VIEW dbo.lk_SampleVessels;
GO
/* Vessels grouped by sample source: barrels under "Barrel", everything else under "Tank" */
CREATE VIEW dbo.lk_SampleVessels AS
SELECT VesselId AS Id, VesselCode + N' - ' + VesselType AS [Text],
       CAST(CASE WHEN VesselType = 'Oak Barrel' THEN N'Barrel' ELSE N'Tank' END AS NVARCHAR(10)) AS ParentId
FROM dbo.Vessels;
GO
IF OBJECT_ID('dbo.lk_LabTests', 'V') IS NOT NULL DROP VIEW dbo.lk_LabTests;
GO
CREATE VIEW dbo.lk_LabTests AS
SELECT t.TestId AS Id,
       CONVERT(NVARCHAR(11), t.TestDate, 106) + N' - ' + s.SampleCode + ISNULL(N' - ' + b.BatchCode, N'') AS [Text],
       CAST(NULL AS INT) AS ParentId
FROM dbo.LabTests t
JOIN dbo.Samples s ON s.SampleId = t.SampleId
LEFT JOIN dbo.Batches b ON b.BatchId = t.BatchId;
GO
IF OBJECT_ID('dbo.lk_ReagentLots', 'V') IS NOT NULL DROP VIEW dbo.lk_ReagentLots;
GO
CREATE VIEW dbo.lk_ReagentLots AS
SELECT LotId AS Id, ReagentName + N' - lot ' + LotNo + N' (exp ' + CONVERT(NVARCHAR(11), EffectiveExpiry, 106) + N')' AS [Text],
       CAST(NULL AS INT) AS ParentId
FROM dbo.ReagentLots;
GO
IF OBJECT_ID('dbo.lk_ClimateAreas', 'V') IS NOT NULL DROP VIEW dbo.lk_ClimateAreas;
GO
CREATE VIEW dbo.lk_ClimateAreas AS
SELECT AreaId AS Id, AreaName AS [Text], CAST(NULL AS INT) AS ParentId FROM dbo.ClimateAreas;
GO
IF OBJECT_ID('dbo.lk_Meters', 'V') IS NOT NULL DROP VIEW dbo.lk_Meters;
GO
CREATE VIEW dbo.lk_Meters AS
SELECT MeterId AS Id, MeterCode + N' - ' + MeterName + CASE WHEN IsActive = 0 THEN N' (inactive)' ELSE N'' END AS [Text], CAST(NULL AS INT) AS ParentId
FROM dbo.ElectricMeters;
GO
IF OBJECT_ID('dbo.lk_DGSets', 'V') IS NOT NULL DROP VIEW dbo.lk_DGSets;
GO
CREATE VIEW dbo.lk_DGSets AS
SELECT GeneratorId AS Id, Code + N' - ' + Name + ISNULL(N' (' + Rating + N')', N'') AS [Text], CAST(NULL AS INT) AS ParentId
FROM dbo.Generators WHERE SourceType = 'DG Set';
GO
IF OBJECT_ID('dbo.lk_SolarPlants', 'V') IS NOT NULL DROP VIEW dbo.lk_SolarPlants;
GO
CREATE VIEW dbo.lk_SolarPlants AS
SELECT GeneratorId AS Id, Code + N' - ' + Name + ISNULL(N' (' + Rating + N')', N'') AS [Text], CAST(NULL AS INT) AS ParentId
FROM dbo.Generators WHERE SourceType = 'Solar Plant';
GO

/* =====================================================================
   8. BASE SETUP (only when the masters are empty)
   ===================================================================== */
IF NOT EXISTS (SELECT 1 FROM dbo.ClimateAreas)
INSERT INTO dbo.ClimateAreas (AreaName, TempMinC, TempMaxC, RHMinPct, RHMaxPct, Notes, CreatedBy) VALUES
(N'Winery Interior', NULL, NULL, NULL, NULL, N'Set targets in Climate Areas if required', N'setup'),
(N'Outside Ambient', NULL, NULL, NULL, NULL, N'Reference only - no target', N'setup'),
(N'Cellar',          NULL, NULL, NULL, NULL, N'Set targets in Climate Areas if required', N'setup'),
(N'Barrel Room',     NULL, NULL, 70,   80,   N'Keep 70-80 % RH to control evaporation (angel''s share) and mould', N'setup'),
(N'Bottle Cellar',   NULL, NULL, NULL, NULL, N'Set targets in Climate Areas if required', N'setup');

IF NOT EXISTS (SELECT 1 FROM dbo.ElectricMeters)
INSERT INTO dbo.ElectricMeters (MeterCode, MeterName, MeterType, Feeds, Multiplier, CreatedBy) VALUES
(N'EM-MAIN', N'Main incomer (utility meter)', 'Main',      N'Whole estate',            1, N'setup'),
(N'EM-CHL',  N'Chiller / glycol plant',       'Sub-meter', N'Chiller / Glycol Plant',  1, N'setup'),
(N'EM-BTL',  N'Bottling line',                'Sub-meter', N'Bottling Line',           1, N'setup'),
(N'EM-CAC',  N'Cellar air conditioning',      'Sub-meter', N'Cellar AC',               1, N'setup'),
(N'EM-LAB',  N'Laboratory',                   'Sub-meter', N'Lab',                     1, N'setup');

IF NOT EXISTS (SELECT 1 FROM dbo.Generators)
INSERT INTO dbo.Generators (Code, Name, SourceType, Rating, CreatedBy) VALUES
(N'DG-1',  N'DG set',              'DG Set',      NULL, N'setup'),
(N'SOL-1', N'Rooftop solar plant', 'Solar Plant', NULL, N'setup');
GO

PRINT 'Lab & Samples, Temperature & Climate and Utilities installed.';
