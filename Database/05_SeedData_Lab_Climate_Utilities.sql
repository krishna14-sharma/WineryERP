/* =====================================================================
   Vineyard & Winery ERP  -  sample data for Lab & Samples,
   Temperature & Climate and Utilities.
   Run AFTER 02_SeedData.sql and 04_Lab_Climate_Utilities.sql.
   Dates are relative to today, so the dashboard always shows live data.
   ===================================================================== */
USE WineryERP;
SET NOCOUNT ON;

IF EXISTS (SELECT 1 FROM dbo.TankTempLogs) OR EXISTS (SELECT 1 FROM dbo.MeterReadings)
BEGIN
    RAISERROR('Lab / climate / utilities sample data is already loaded - script stopped.', 16, 1);
    SET NOEXEC ON;
END

BEGIN TRAN;

DECLARE @today DATE = CAST(GETDATE() AS DATE);
DECLARE @yr NVARCHAR(4) = CAST(YEAR(@today) AS NVARCHAR(4));

/* ---------- Maintenance engineer ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmpCode = 'EMP013')
INSERT INTO dbo.Employees (EmpCode, FullName, Department, Designation, Phone, JoinDate, IsActive, CreatedBy)
VALUES ('EMP013', 'Nitin Bhosale', 'Maintenance', 'Maintenance Engineer', '9822000013', '2019-02-11', 1, 'seed');
DECLARE @maint INT = (SELECT EmployeeId FROM dbo.Employees WHERE EmpCode = 'EMP013');
DECLARE @cellar INT = (SELECT EmployeeId FROM dbo.Employees WHERE EmpCode = 'EMP005');
DECLARE @lab INT = (SELECT EmployeeId FROM dbo.Employees WHERE EmpCode = 'EMP006');
DECLARE @vine INT = (SELECT EmployeeId FROM dbo.Employees WHERE EmpCode = 'EMP001');

UPDATE dbo.Generators SET Rating = '125 kVA' WHERE Code = 'DG-1' AND Rating IS NULL;
UPDATE dbo.Generators SET Rating = '50 kWp'  WHERE Code = 'SOL-1' AND Rating IS NULL;

/* =====================================================================
   SAMPLES + LAB TESTS (each test linked to its sample)
   ===================================================================== */
DECLARE @v1 INT = (SELECT VesselId FROM dbo.Vessels WHERE VesselCode = 'V1'),
        @v3 INT = (SELECT VesselId FROM dbo.Vessels WHERE VesselCode = 'V3'),
        @v4 INT = (SELECT VesselId FROM dbo.Vessels WHERE VesselCode = 'V4'),
        @f7 INT = (SELECT VesselId FROM dbo.Vessels WHERE VesselCode = 'F7'),
        @b1 INT = (SELECT VesselId FROM dbo.Vessels WHERE VesselCode = 'B1');
DECLARE @shz INT = (SELECT BatchId FROM dbo.Batches WHERE BatchCode = 'B26-SHZ-01'),
        @chb INT = (SELECT BatchId FROM dbo.Batches WHERE BatchCode = 'B26-CHB-01'),
        @cab INT = (SELECT BatchId FROM dbo.Batches WHERE BatchCode = 'B26-CAB-01'),
        @zin INT = (SELECT BatchId FROM dbo.Batches WHERE BatchCode = 'B26-ZIN-01');
DECLARE @run2 INT = (SELECT RunId FROM dbo.BottlingRuns WHERE RunCode = 'R26-001');
DECLARE @s1 INT = (SELECT SectionId FROM dbo.VineyardSections WHERE SectionCode = 'S1');
DECLARE @r11 INT = (SELECT RowId FROM dbo.VineyardRows WHERE SectionId = @s1 AND RowCode = 'R1');

INSERT INTO dbo.Samples (SampleCode, SampledAt, SourceType, SectionId, RowId, VesselId, RunId, BatchId, SampledById, Purpose, QuantityMl, CreatedBy) VALUES
('SMP-' + @yr + '-0001', DATEADD(HOUR, 9,  CAST(DATEADD(DAY, -6, @today) AS DATETIME2(0))), 'Tank',     NULL, NULL, @v1,  NULL,  @shz, @cellar, 'Monthly analysis',            250, 'seed'),
('SMP-' + @yr + '-0002', DATEADD(HOUR, 10, CAST(DATEADD(DAY, -6, @today) AS DATETIME2(0))), 'Barrel',   NULL, NULL, @b1,  NULL,  @shz, @cellar, 'Oak aging check',             200, 'seed'),
('SMP-' + @yr + '-0003', DATEADD(HOUR, 9,  CAST(DATEADD(DAY, -4, @today) AS DATETIME2(0))), 'Tank',     NULL, NULL, @v4,  NULL,  @cab, @cellar, 'VA follow-up',                250, 'seed'),
('SMP-' + @yr + '-0004', DATEADD(HOUR, 11, CAST(DATEADD(DAY, -3, @today) AS DATETIME2(0))), 'Tank',     NULL, NULL, @f7,  NULL,  @zin, @cellar, 'Pre-racking analysis',        250, 'seed'),
('SMP-' + @yr + '-0005', DATEADD(HOUR, 10, CAST(DATEADD(DAY, -2, @today) AS DATETIME2(0))), 'Bottle',   NULL, NULL, NULL, @run2, @chb, @lab,    'Bottle stability check',      750, 'seed'),
('SMP-' + @yr + '-0006', DATEADD(HOUR, 8,  CAST(DATEADD(DAY, -1, @today) AS DATETIME2(0))), 'Vine Row', @s1,  @r11, NULL, NULL,  NULL, @vine,   'Petiole nutrient analysis',   NULL, 'seed'),
('SMP-' + @yr + '-0007', DATEADD(HOUR, 9,  CAST(@today AS DATETIME2(0))),                   'Tank',     NULL, NULL, @v3,  NULL,  @chb, @cellar, 'Pre-bottling, second lot',    250, 'seed');

INSERT INTO dbo.LabTests (TestDate, SampleId, BatchId, VesselId, AlcoholPct, pHValue, TA_gL, VA_gL, FreeSO2, TotalSO2, ResidualSugar, Result, Instructions, TestedById, CreatedBy)
SELECT CAST(s.SampledAt AS DATE), s.SampleId, s.BatchId, s.VesselId, x.Alc, x.pH, x.TA, x.VA, x.FSO2, x.TSO2, x.RS, x.Result, x.Instr, @lab, 'seed'
FROM dbo.Samples s
JOIN (VALUES
    ('0001', 14.1, 3.61, 5.6, 0.50, 25, 80, 1.5, 'Pass', 'Stable. Continue aging; top up B1-B3 monthly.'),
    ('0002', 14.2, 3.62, 5.5, 0.55, 22, 76, 1.5, 'Pass', 'Good oak integration. Re-test in 30 days.'),
    ('0003', 13.9, 3.63, 5.8, 0.64, 18, 72, 1.4, 'Hold', 'VA still rising. Raise free SO2 to 30 mg/L and keep the tank full.'),
    ('0004', 14.6, 3.68, 5.4, 0.46, 24, 77, 4.2, 'Pass', 'Dry enough to rack. Rack F7 to V7.'),
    ('0005', 12.5, 3.33, 6.5, 0.33, 29, 96, 2.8, 'Pass', 'Heat stability test passed. Release run R26-001.')
) x(Code, Alc, pH, TA, VA, FSO2, TSO2, RS, Result, Instr) ON s.SampleCode = 'SMP-' + @yr + '-' + x.Code;

/* =====================================================================
   REAGENT LOTS + USAGE (expiry tracking)
   ===================================================================== */
DECLARE @vt INT = (SELECT TOP 1 VendorId FROM dbo.Vendors WHERE VendorName LIKE 'Vinotech%');

INSERT INTO dbo.ReagentLots (ReagentName, Grade, LotNo, VendorId, ReceivedDate, ExpiryDate, OpenedDate, ShelfLifeAfterOpeningDays, QtyReceived, Unit, StorageLocation, CreatedBy) VALUES
('Sodium hydroxide 0.1 N',          'Standardised', 'NAOH-2611', @vt, DATEADD(DAY, -150, @today), DATEADD(DAY, 20,  @today), DATEADD(DAY, -60, @today), NULL, 2000, 'ml', 'Lab shelf A', 'seed'),
('Phenolphthalein indicator 1 %',   'AR',           'PHE-0412',  @vt, DATEADD(DAY, -200, @today), DATEADD(DAY, 300, @today), DATEADD(DAY, -90, @today), NULL, 100,  'ml', 'Lab shelf A', 'seed'),
('Iodine 0.02 N',                   'Standardised', 'IOD-1188',  @vt, DATEADD(DAY, -190, @today), DATEADD(DAY, -5,  @today), DATEADD(DAY, -120, @today), NULL, 1000, 'ml', 'Lab shelf B (dark)', 'seed'),
('Iodine 0.02 N',                   'Standardised', 'IOD-1302',  @vt, DATEADD(DAY, -4,   @today), DATEADD(DAY, 175, @today), NULL, NULL, 1000, 'ml', 'Lab shelf B (dark)', 'seed'),
('Starch indicator 1 %',            'AR',           'STA-0219',  @vt, DATEADD(DAY, -40,  @today), DATEADD(DAY, 140, @today), DATEADD(DAY, -30, @today), 60,   250,  'ml', 'Lab fridge', 'seed'),
('pH buffer 4.01',                  'Certified',    'BUF4-7781', @vt, DATEADD(DAY, -120, @today), DATEADD(DAY, 400, @today), DATEADD(DAY, -80, @today), 90,   500,  'ml', 'Lab shelf C', 'seed'),
('pH buffer 7.00',                  'Certified',    'BUF7-7790', @vt, DATEADD(DAY, -120, @today), DATEADD(DAY, 400, @today), DATEADD(DAY, -80, @today), 90,   500,  'ml', 'Lab shelf C', 'seed'),
('Hydrogen peroxide 0.3 %',         'AR',           'H2O2-5510', @vt, DATEADD(DAY, -25,  @today), DATEADD(DAY, 65,  @today), DATEADD(DAY, -20, @today), NULL, 500,  'ml', 'Lab fridge', 'seed'),
('Ethanol standard 12 % v/v',       'Certified',    'ETH-3320',  @vt, DATEADD(DAY, -60,  @today), DATEADD(DAY, 250, @today), DATEADD(DAY, -50, @today), NULL, 100,  'ml', 'Lab shelf C', 'seed'),
('Glucose / fructose enzymatic kit','Kit',          'GF-99012',  @vt, DATEADD(DAY, -90,  @today), DATEADD(DAY, 200, @today), DATEADD(DAY, -85, @today), NULL, 50,   'tests', 'Lab fridge', 'seed');

INSERT INTO dbo.ReagentUsage (UseDate, LotId, Quantity, TestId, Purpose, UsedById, CreatedBy)
SELECT CAST(s.SampledAt AS DATE), l.LotId, x.Qty, t.TestId, x.Purpose, @lab, 'seed'
FROM (VALUES
    ('0001', 'NAOH-2611', 25.0, 'Titratable acidity'),
    ('0001', 'H2O2-5510', 10.0, 'SO2 by aspiration'),
    ('0003', 'NAOH-2611', 25.0, 'Volatile acidity'),
    ('0004', 'GF-99012',   1.0, 'Residual sugar'),
    ('0005', 'IOD-1302',  20.0, 'Free / total SO2 (Ripper)'),
    ('0005', 'STA-0219',   2.0, 'Ripper end point')
) x(Code, LotNo, Qty, Purpose)
JOIN dbo.Samples s ON s.SampleCode = 'SMP-' + @yr + '-' + x.Code
JOIN dbo.LabTests t ON t.SampleId = s.SampleId
JOIN dbo.ReagentLots l ON l.LotNo = x.LotNo;

/* GF kit: almost used up */
INSERT INTO dbo.ReagentUsage (UseDate, LotId, Quantity, Purpose, UsedById, CreatedBy)
SELECT DATEADD(DAY, -30, @today), LotId, 46, 'Batch residual sugar checks', @lab, 'seed' FROM dbo.ReagentLots WHERE LotNo = 'GF-99012';

/* =====================================================================
   TANK TEMPERATURE LOG: every vessel, every day for 14 days, 08:00
   (V8 and B6 deliberately not logged today)
   ===================================================================== */
;WITH d AS (SELECT TOP (14) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS n FROM sys.all_objects),
v AS (
    SELECT s.VesselId, s.VesselCode, s.VesselType, s.CurrentLitres, s.CurrentWineType,
           CASE WHEN s.VesselType = 'Oak Barrel' THEN 15.0
                WHEN s.CurrentLitres <= 0 THEN 20.0
                WHEN s.CurrentWineType IN ('White','Rose','Sparkling') THEN 12.0
                ELSE 16.0 END AS Setpoint
    FROM dbo.vw_VesselStatus s
)
INSERT INTO dbo.TankTempLogs (LogDateTime, VesselId, SetpointC, ActualC, ChillerStatus, JacketStatus, RecordedById, Remarks, CreatedBy)
SELECT DATEADD(HOUR, 8, CAST(DATEADD(DAY, -d.n, @today) AS DATETIME2(0))),
       v.VesselId, v.Setpoint,
       CAST(v.Setpoint
            + CASE WHEN v.VesselCode = 'V4' AND d.n = 3 THEN 2.6
                   WHEN v.CurrentLitres <= 0 AND v.VesselType <> 'Oak Barrel' THEN 1.0 + ((v.VesselId * 7 + d.n * 3) % 9 - 4) * 0.25
                   ELSE ((v.VesselId * 7 + d.n * 3) % 9 - 4) * 0.3 END AS DECIMAL(5,2)),
       CASE WHEN v.VesselType = 'Oak Barrel' THEN 'Not Fitted'
            WHEN v.VesselCode = 'F8' AND d.n = 1 THEN 'Running'
            WHEN v.CurrentLitres <= 0 THEN 'Off' ELSE 'Running' END,
       CASE WHEN v.VesselType = 'Oak Barrel' THEN 'Not Fitted'
            WHEN v.VesselCode = 'F8' AND d.n = 1 THEN 'Fault'
            WHEN v.CurrentLitres <= 0 THEN 'Off' ELSE 'Cooling' END,
       @cellar,
       CASE WHEN v.VesselCode = 'V4' AND d.n = 3 THEN 'Glycol valve stuck - freed and checked at 10:00'
            WHEN v.VesselCode = 'F8' AND d.n = 1 THEN 'Jacket solenoid fault - maintenance informed' END,
       'seed'
FROM v CROSS JOIN d
WHERE NOT (d.n = 0 AND v.VesselCode IN ('V8', 'B6'));

/* =====================================================================
   AREA CLIMATE LOG: 5 areas, 14 days, 08:00 and 16:00
   ===================================================================== */
;WITH d AS (SELECT TOP (14) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS n FROM sys.all_objects),
t AS (SELECT 8 AS h UNION ALL SELECT 16),
a AS (SELECT AreaId, AreaName FROM dbo.ClimateAreas)
INSERT INTO dbo.ClimateLogs (LogDateTime, AreaId, TemperatureC, HumidityPct, Instrument, RecordedById, CreatedBy)
SELECT DATEADD(HOUR, t.h, CAST(DATEADD(DAY, -d.n, @today) AS DATETIME2(0))), a.AreaId,
       CAST(CASE a.AreaName
            WHEN 'Outside Ambient' THEN CASE WHEN t.h = 8 THEN 21 ELSE 31 END + ((d.n * 5) % 7 - 3) * 0.6
            WHEN 'Winery Interior' THEN CASE WHEN t.h = 8 THEN 22 ELSE 25 END + ((d.n * 3) % 5 - 2) * 0.4
            WHEN 'Cellar'          THEN 17 + ((d.n * 3 + t.h) % 5 - 2) * 0.3
            WHEN 'Barrel Room'     THEN 15 + ((d.n * 5 + t.h) % 5 - 2) * 0.25
            ELSE 15.5 + ((d.n * 7 + t.h) % 5 - 2) * 0.2 END AS DECIMAL(5,2)),
       CAST(CASE a.AreaName
            WHEN 'Outside Ambient' THEN CASE WHEN t.h = 8 THEN 68 ELSE 44 END + ((d.n * 7) % 9 - 4) * 1.5
            WHEN 'Winery Interior' THEN 58 + ((d.n * 3) % 7 - 3) * 1.2
            WHEN 'Cellar'          THEN 70 + ((d.n * 5 + t.h) % 7 - 3) * 1.0
            WHEN 'Barrel Room'     THEN CASE WHEN d.n = 0 AND t.h = 16 THEN 68.5
                                             WHEN d.n = 5 AND t.h = 8 THEN 82.0
                                             ELSE 75 + ((d.n * 5 + t.h) % 7 - 3) * 1.1 END
            ELSE 65 + ((d.n * 3 + t.h) % 5 - 2) * 1.5 END AS DECIMAL(5,2)),
       'Digital hygrometer', @cellar, 'seed'
FROM a CROSS JOIN d CROSS JOIN t;

/* =====================================================================
   ELECTRICITY: daily readings for 45 days (cumulative kWh)
   ===================================================================== */
;WITH d AS (SELECT TOP (45) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS n FROM sys.all_objects),
dd AS (SELECT n, DATEADD(DAY, -(44 - n), @today) AS dt, DATEPART(WEEKDAY, DATEADD(DAY, -(44 - n), @today)) AS wd FROM d),
use_ AS (
    SELECT dd.n, dd.dt,
           CAST(230 + (dd.n * 7) % 31 AS DECIMAL(14,2)) AS chl,
           CAST(CASE WHEN dd.n % 7 IN (1,2,3) THEN 85 + (dd.n * 11) % 35 ELSE 4 END AS DECIMAL(14,2)) AS btl,
           CAST(92 + (dd.n * 5) % 17 AS DECIMAL(14,2)) AS cac,
           CAST(16 + (dd.n * 3) % 9 AS DECIMAL(14,2)) AS lab,
           CAST(140 + (dd.n * 13) % 45 AS DECIMAL(14,2)) AS common
    FROM dd
),
cum AS (
    SELECT dt, n,
           SUM(chl + btl + cac + lab + common) OVER (ORDER BY n ROWS UNBOUNDED PRECEDING) - (chl + btl + cac + lab + common) AS c_main,
           SUM(chl) OVER (ORDER BY n ROWS UNBOUNDED PRECEDING) - chl AS c_chl,
           SUM(btl) OVER (ORDER BY n ROWS UNBOUNDED PRECEDING) - btl AS c_btl,
           SUM(cac) OVER (ORDER BY n ROWS UNBOUNDED PRECEDING) - cac AS c_cac,
           SUM(lab) OVER (ORDER BY n ROWS UNBOUNDED PRECEDING) - lab AS c_lab
    FROM use_
)
INSERT INTO dbo.MeterReadings (ReadingDate, MeterId, ReadingKwh, MeterReset, ReadById, CreatedBy)
SELECT c.dt, m.MeterId,
       CASE m.MeterCode WHEN 'EM-MAIN' THEN 152340 + c.c_main
                        WHEN 'EM-CHL'  THEN 48210 + c.c_chl
                        WHEN 'EM-BTL'  THEN 9120 + c.c_btl
                        WHEN 'EM-CAC'  THEN 22340 + c.c_cac
                        ELSE 3410 + c.c_lab END,
       0, @maint, 'seed'
FROM cum c CROSS JOIN dbo.ElectricMeters m;

/* =====================================================================
   DG SET + SOLAR
   ===================================================================== */
DECLARE @dg INT = (SELECT GeneratorId FROM dbo.Generators WHERE Code = 'DG-1');
DECLARE @sol INT = (SELECT GeneratorId FROM dbo.Generators WHERE Code = 'SOL-1');

INSERT INTO dbo.DGLogs (LogDate, GeneratorId, Reason, StartTime, EndTime, HourMeterStart, HourMeterEnd, DieselConsumedL, DieselFilledL, EnergyKwh, OperatorId, Remarks, CreatedBy) VALUES
(DATEADD(DAY, -41, @today), @dg, 'Power Cut',  '14:10', '16:40', 1234.5, 1237.0, 36.0, NULL, 140.0, @maint, 'MSEDCL feeder trip', 'seed'),
(DATEADD(DAY, -35, @today), @dg, 'Test Run',   '10:00', '10:20', 1237.0, 1237.3,  3.5, NULL,   0.0, @maint, 'Weekly no-load test', 'seed'),
(DATEADD(DAY, -28, @today), @dg, 'Test Run',   '10:00', '10:20', 1237.3, 1237.6,  3.5, 200,    0.0, @maint, 'Weekly test; tank topped up', 'seed'),
(DATEADD(DAY, -23, @today), @dg, 'Power Cut',  '06:30', '09:45', 1237.6, 1240.9, 47.5, NULL, 182.0, @maint, 'Storm - line down', 'seed'),
(DATEADD(DAY, -21, @today), @dg, 'Test Run',   '10:00', '10:20', 1240.9, 1241.2,  3.5, NULL,   0.0, @maint, NULL, 'seed'),
(DATEADD(DAY, -14, @today), @dg, 'Test Run',   '10:00', '10:20', 1241.2, 1241.5,  3.5, NULL,   0.0, @maint, NULL, 'seed'),
(DATEADD(DAY, -9,  @today), @dg, 'Power Cut',  '18:05', '19:20', 1241.5, 1242.8, 19.0, NULL,  71.0, @maint, 'Bottling line on DG', 'seed'),
(DATEADD(DAY, -7,  @today), @dg, 'Test Run',   '10:00', '10:20', 1242.8, 1243.1,  3.5, 150,    0.0, @maint, NULL, 'seed'),
(DATEADD(DAY, -2,  @today), @dg, 'Power Cut',  '11:40', '12:55', 1243.1, 1244.4, 18.5, NULL,  68.0, @maint, 'Planned utility shutdown', 'seed');

;WITH d AS (SELECT TOP (45) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS n FROM sys.all_objects)
INSERT INTO dbo.SolarLogs (LogDate, GeneratorId, GenerationKwh, InverterReadingKwh, PeakKw, ExportKwh, Weather, RecordedById, CreatedBy)
SELECT DATEADD(DAY, -(44 - d.n), @today), @sol,
       CAST(CASE WHEN d.n % 9 = 4 THEN 118 + (d.n * 3) % 20 WHEN d.n % 5 = 2 THEN 176 + (d.n * 7) % 25 ELSE 214 + (d.n * 11) % 38 END AS DECIMAL(10,2)),
       NULL,
       CAST(CASE WHEN d.n % 9 = 4 THEN 24 ELSE 38 + (d.n * 7) % 6 END AS DECIMAL(8,2)),
       CAST(CASE WHEN d.n % 7 = 0 THEN 12 + (d.n % 5) ELSE 0 END AS DECIMAL(10,2)),
       CASE WHEN d.n % 9 = 4 THEN 'Rain' WHEN d.n % 5 = 2 THEN 'Partly Cloudy' ELSE 'Sunny' END,
       @maint, 'seed'
FROM d;

COMMIT TRAN;
PRINT 'Lab, climate and utilities sample data loaded.';
SET NOEXEC OFF;
