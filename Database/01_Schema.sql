/* =====================================================================
   Vineyard & Winery ERP  -  Database schema
   Target : Microsoft SQL Server 2012 or later (Express is fine)
   Run    : once, on a new server/database (creates database WineryERP)
   ===================================================================== */
SET NOCOUNT ON;
GO
IF DB_ID(N'WineryERP') IS NULL CREATE DATABASE WineryERP;
GO
USE WineryERP;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* =====================================================================
   1. SECURITY & MASTERS
   ===================================================================== */
CREATE TABLE dbo.Users (
    UserId        INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL UNIQUE,
    FullName      NVARCHAR(100) NOT NULL,
    Role          NVARCHAR(30)  NOT NULL,
    PasswordHash  NVARCHAR(200) NOT NULL,
    Salt          NVARCHAR(100) NOT NULL,
    IsActive      BIT NOT NULL DEFAULT 1,
    LastLoginAt   DATETIME2(0) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.Employees (
    EmployeeId    INT IDENTITY(1,1) PRIMARY KEY,
    EmpCode       NVARCHAR(20)  NOT NULL UNIQUE,
    FullName      NVARCHAR(100) NOT NULL,
    Department    NVARCHAR(30)  NOT NULL,
    Designation   NVARCHAR(60)  NULL,
    Phone         NVARCHAR(20)  NULL,
    JoinDate      DATE NULL,
    IsActive      BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.GrapeVarieties (
    VarietyId     INT IDENTITY(1,1) PRIMARY KEY,
    Name          NVARCHAR(60) NOT NULL UNIQUE,
    Color         NVARCHAR(10) NOT NULL CHECK (Color IN ('Red','White')),
    Notes         NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.VineyardSections (
    SectionId     INT IDENTITY(1,1) PRIMARY KEY,
    SectionCode   NVARCHAR(10) NOT NULL UNIQUE,
    SectionName   NVARCHAR(60) NULL,
    VarietyId     INT NULL REFERENCES dbo.GrapeVarieties(VarietyId),
    AreaAcres     DECIMAL(10,2) NULL,
    Notes         NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.VineyardRows (
    RowId         INT IDENTITY(1,1) PRIMARY KEY,
    SectionId     INT NOT NULL REFERENCES dbo.VineyardSections(SectionId),
    RowCode       NVARCHAR(10) NOT NULL,
    VarietyId     INT NULL REFERENCES dbo.GrapeVarieties(VarietyId),
    VineCount     INT NULL,
    Notes         NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL,
    CONSTRAINT UQ_VineyardRows UNIQUE (SectionId, RowCode)
);

CREATE TABLE dbo.Vessels (
    VesselId       INT IDENTITY(1,1) PRIMARY KEY,
    VesselCode     NVARCHAR(10) NOT NULL UNIQUE,
    VesselType     NVARCHAR(30) NOT NULL,   -- Fermentation Tank / Storage Tank / Oak Barrel / Concrete Vat
    Material       NVARCHAR(30) NULL,
    CapacityLitres DECIMAL(12,2) NOT NULL CHECK (CapacityLitres > 0),
    YearInstalled  INT NULL,
    Location       NVARCHAR(60) NULL,
    Status         NVARCHAR(30) NOT NULL DEFAULT 'Available',
    Notes          NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.Machinery (
    MachineId     INT IDENTITY(1,1) PRIMARY KEY,
    MachineCode   NVARCHAR(20) NOT NULL UNIQUE,
    Name          NVARCHAR(80) NOT NULL,
    MachineType   NVARCHAR(40) NULL,
    Status        NVARCHAR(20) NOT NULL DEFAULT 'Available',
    Notes         NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.Vehicles (
    VehicleId     INT IDENTITY(1,1) PRIMARY KEY,
    RegNo         NVARCHAR(20) NOT NULL UNIQUE,
    VehicleType   NVARCHAR(30) NULL,
    CapacityKg    DECIMAL(10,2) NULL,
    Status        NVARCHAR(20) NOT NULL DEFAULT 'Available',
    Notes         NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.Vendors (
    VendorId      INT IDENTITY(1,1) PRIMARY KEY,
    VendorName    NVARCHAR(120) NOT NULL,
    ContactPerson NVARCHAR(80) NULL,
    Phone         NVARCHAR(20) NULL,
    Email         NVARCHAR(120) NULL,
    GSTNo         NVARCHAR(20) NULL,
    Address       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.Items (
    ItemId        INT IDENTITY(1,1) PRIMARY KEY,
    ItemCode      NVARCHAR(20) NOT NULL UNIQUE,
    ItemName      NVARCHAR(120) NOT NULL,
    Category      NVARCHAR(40) NOT NULL,   -- Winery Supplies / Lighting & Electrical / Construction Materials / Packaging & Labeling / Agrochemicals & Medicine
    Unit          NVARCHAR(15) NOT NULL,
    ReorderLevel  DECIMAL(12,2) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
GO

/* =====================================================================
   2. VINEYARD MANAGEMENT
   ===================================================================== */
CREATE TABLE dbo.BrixReadings (
    ReadingId     INT IDENTITY(1,1) PRIMARY KEY,
    ReadingDate   DATE NOT NULL,
    SeasonYear    INT  NOT NULL,
    SectionId     INT  NOT NULL REFERENCES dbo.VineyardSections(SectionId),
    RowId         INT  NULL REFERENCES dbo.VineyardRows(RowId),
    VarietyId     INT  NOT NULL REFERENCES dbo.GrapeVarieties(VarietyId),
    BrixValue     DECIMAL(5,2) NOT NULL,
    pHValue       DECIMAL(4,2) NULL,
    TA_gL         DECIMAL(6,2) NULL,
    RecordedById  INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks       NVARCHAR(400) NULL,
    HarvestStatus AS (CASE WHEN BrixValue BETWEEN 22 AND 25 THEN 'Ready (22-25)'
                           WHEN BrixValue < 22 THEN 'Below Range' ELSE 'Above Range' END),
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.Harvests (
    HarvestId     INT IDENTITY(1,1) PRIMARY KEY,
    HarvestDate   DATE NOT NULL,
    SeasonYear    INT  NOT NULL,
    HarvestWeek   NVARCHAR(20) NULL,
    SectionId     INT  NOT NULL REFERENCES dbo.VineyardSections(SectionId),
    RowId         INT  NULL REFERENCES dbo.VineyardRows(RowId),
    VarietyId     INT  NOT NULL REFERENCES dbo.GrapeVarieties(VarietyId),
    Method        NVARCHAR(10) NOT NULL DEFAULT 'Hand',
    StartTime     TIME(0) NULL,
    EndTime       TIME(0) NULL,
    QuantityKg    DECIMAL(12,2) NOT NULL CHECK (QuantityKg > 0),
    QuantityTon   AS (CAST(QuantityKg / 1000.0 AS DECIMAL(12,3))),
    BrixAtHarvest DECIMAL(5,2) NULL,
    SupervisorId  INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
CREATE INDEX IX_Harvests_Season ON dbo.Harvests(SeasonYear, VarietyId);

CREATE TABLE dbo.FieldOperations (
    OpId          INT IDENTITY(1,1) PRIMARY KEY,
    OpDate        DATE NOT NULL,
    OperationType NVARCHAR(40) NOT NULL,   -- Drip Irrigation / Sprinkler Irrigation / Mulching / ...
    SectionId     INT NOT NULL REFERENCES dbo.VineyardSections(SectionId),
    RowId         INT NULL REFERENCES dbo.VineyardRows(RowId),
    EmployeeId    INT NOT NULL REFERENCES dbo.Employees(EmployeeId),
    StartTime     TIME(0) NULL,
    EndTime       TIME(0) NULL,
    DurationMin   AS (DATEDIFF(MINUTE, StartTime, EndTime)),
    ItemId        INT NULL REFERENCES dbo.Items(ItemId),
    QuantityUsed  DECIMAL(12,2) NULL,
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.DailyActivities (
    ActivityId    INT IDENTITY(1,1) PRIMARY KEY,
    ActivityDate  DATE NOT NULL,
    EmployeeId    INT NOT NULL REFERENCES dbo.Employees(EmployeeId),
    SectionId     INT NULL REFERENCES dbo.VineyardSections(SectionId),
    WorkDone      NVARCHAR(500) NOT NULL,
    HoursWorked   DECIMAL(5,2) NULL,
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.Attendance (
    AttendanceId  INT IDENTITY(1,1) PRIMARY KEY,
    AttDate       DATE NOT NULL,
    EmployeeId    INT NOT NULL REFERENCES dbo.Employees(EmployeeId),
    Status        NVARCHAR(15) NOT NULL,
    InTime        TIME(0) NULL,
    OutTime       TIME(0) NULL,
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL,
    CONSTRAINT UQ_Attendance UNIQUE (AttDate, EmployeeId)
);

CREATE TABLE dbo.MachineryAllotments (
    AllotmentId   INT IDENTITY(1,1) PRIMARY KEY,
    AllotDate     DATE NOT NULL,
    MachineId     INT NOT NULL REFERENCES dbo.Machinery(MachineId),
    EmployeeId    INT NOT NULL REFERENCES dbo.Employees(EmployeeId),
    Purpose       NVARCHAR(200) NULL,
    IssueTime     TIME(0) NULL,
    ReturnTime    TIME(0) NULL,
    Status        NVARCHAR(20) NOT NULL,
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
GO

/* =====================================================================
   3. WINERY & CELLAR
   ===================================================================== */
CREATE TABLE dbo.Batches (
    BatchId       INT IDENTITY(1,1) PRIMARY KEY,
    BatchCode     NVARCHAR(30) NOT NULL UNIQUE,
    SeasonYear    INT NOT NULL,
    VarietyId     INT NOT NULL REFERENCES dbo.GrapeVarieties(VarietyId),
    WineType      NVARCHAR(15) NOT NULL,   -- Red / White / Rose / Sparkling
    StartDate     DATE NOT NULL,
    Status        NVARCHAR(30) NOT NULL,
    Notes         NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
GO

/* Fermentation temperature rule: Red 22-30 C, White / Rose / Sparkling 12-18 C */
CREATE FUNCTION dbo.fn_TempStatus (@BatchId INT, @Temp DECIMAL(5,2))
RETURNS NVARCHAR(30)
AS
BEGIN
    DECLARE @t NVARCHAR(15) = (SELECT WineType FROM dbo.Batches WHERE BatchId = @BatchId);
    IF @t IN ('White','Rose','Sparkling')
        RETURN CASE WHEN @Temp BETWEEN 12 AND 18 THEN N'OK (12-18 C)' ELSE N'Out of Range' END;
    RETURN CASE WHEN @Temp BETWEEN 22 AND 30 THEN N'OK (22-30 C)' ELSE N'Out of Range' END;
END
GO

CREATE TABLE dbo.CrushPress (
    CrushId       INT IDENTITY(1,1) PRIMARY KEY,
    CrushDate     DATE NOT NULL,
    BatchId       INT NOT NULL REFERENCES dbo.Batches(BatchId),
    MustType      NVARCHAR(50) NOT NULL,
    GrapesKg      DECIMAL(12,2) NOT NULL CHECK (GrapesKg > 0),
    JuiceLitres   DECIMAL(12,2) NOT NULL CHECK (JuiceLitres >= 0),
    YieldLPerTon  AS (CAST(JuiceLitres * 1000.0 / NULLIF(GrapesKg,0) AS DECIMAL(10,1))),
    MachineId     INT NULL REFERENCES dbo.Machinery(MachineId),
    OperatorId    INT NULL REFERENCES dbo.Employees(EmployeeId),
    StartTime     TIME(0) NULL,
    EndTime       TIME(0) NULL,
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.TankFillings (
    FillId        INT IDENTITY(1,1) PRIMARY KEY,
    FillDateTime  DATETIME2(0) NOT NULL,
    SeasonYear    INT NOT NULL,
    BatchId       INT NOT NULL REFERENCES dbo.Batches(BatchId),
    VesselId      INT NOT NULL REFERENCES dbo.Vessels(VesselId),
    Source        NVARCHAR(30) NOT NULL,
    VolumeLitres  DECIMAL(12,2) NOT NULL CHECK (VolumeLitres > 0),
    FilledById    INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
CREATE INDEX IX_TankFillings_Vessel ON dbo.TankFillings(VesselId);

CREATE TABLE dbo.Additives (
    AdditiveId    INT IDENTITY(1,1) PRIMARY KEY,
    AddDateTime   DATETIME2(0) NOT NULL,
    BatchId       INT NOT NULL REFERENCES dbo.Batches(BatchId),
    VesselId      INT NULL REFERENCES dbo.Vessels(VesselId),
    AdditiveName  NVARCHAR(60) NOT NULL,
    Quantity      DECIMAL(12,3) NOT NULL,
    Unit          NVARCHAR(10) NOT NULL,
    Purpose       NVARCHAR(200) NULL,
    ItemId        INT NULL REFERENCES dbo.Items(ItemId),
    AddedById     INT NULL REFERENCES dbo.Employees(EmployeeId),
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.FermentationLogs (
    LogId           INT IDENTITY(1,1) PRIMARY KEY,
    LogDateTime     DATETIME2(0) NOT NULL,
    BatchId         INT NOT NULL REFERENCES dbo.Batches(BatchId),
    VesselId        INT NULL REFERENCES dbo.Vessels(VesselId),
    TemperatureC    DECIMAL(5,2) NOT NULL,
    BrixValue       DECIMAL(5,2) NULL,
    SpecificGravity DECIMAL(6,4) NULL,
    pHValue         DECIMAL(4,2) NULL,
    TempStatus      AS (dbo.fn_TempStatus(BatchId, TemperatureC)),
    RecordedById    INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks         NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

/* Pressing / Racking / Fining / Filtering / Transfers between vessels.
   From vessel loses VolumeLitres; To vessel gains VolumeLitres - LossLitres.
   Fining / Filtering in place: From = To, net change = -LossLitres. */
CREATE TABLE dbo.Transfers (
    TransferId    INT IDENTITY(1,1) PRIMARY KEY,
    TransferDate  DATETIME2(0) NOT NULL,
    BatchId       INT NOT NULL REFERENCES dbo.Batches(BatchId),
    Operation     NVARCHAR(20) NOT NULL,
    FromVesselId  INT NOT NULL REFERENCES dbo.Vessels(VesselId),
    ToVesselId    INT NOT NULL REFERENCES dbo.Vessels(VesselId),
    VolumeLitres  DECIMAL(12,2) NOT NULL CHECK (VolumeLitres > 0),
    LossLitres    DECIMAL(12,2) NULL,
    FiningAgent   NVARCHAR(60) NULL,
    DoneById      INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
CREATE INDEX IX_Transfers_From ON dbo.Transfers(FromVesselId);
CREATE INDEX IX_Transfers_To   ON dbo.Transfers(ToVesselId);

CREATE TABLE dbo.AgingRecords (
    AgingId       INT IDENTITY(1,1) PRIMARY KEY,
    BatchId       INT NOT NULL REFERENCES dbo.Batches(BatchId),
    VesselId      INT NOT NULL REFERENCES dbo.Vessels(VesselId),
    StartDate     DATE NOT NULL,
    EndDate       DATE NULL,
    OakType       NVARCHAR(30) NULL,
    ToastLevel    NVARCHAR(20) NULL,
    FlavourNotes  NVARCHAR(300) NULL,
    AgingDays     AS (DATEDIFF(DAY, StartDate, ISNULL(EndDate, CAST(GETDATE() AS DATE)))),
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.LabTests (
    TestId        INT IDENTITY(1,1) PRIMARY KEY,
    TestDate      DATE NOT NULL,
    BatchId       INT NOT NULL REFERENCES dbo.Batches(BatchId),
    VesselId      INT NULL REFERENCES dbo.Vessels(VesselId),
    AlcoholPct    DECIMAL(5,2) NULL,
    pHValue       DECIMAL(4,2) NULL,
    TA_gL         DECIMAL(6,2) NULL,
    VA_gL         DECIMAL(6,3) NULL,
    FreeSO2       DECIMAL(7,2) NULL,
    TotalSO2      DECIMAL(7,2) NULL,
    ResidualSugar DECIMAL(7,2) NULL,
    Result        NVARCHAR(10) NOT NULL,
    Instructions  NVARCHAR(1000) NULL,
    TestedById    INT NULL REFERENCES dbo.Employees(EmployeeId),
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.CellarLogs (
    CellarLogId   INT IDENTITY(1,1) PRIMARY KEY,
    LogDateTime   DATETIME2(0) NOT NULL,
    Activity      NVARCHAR(40) NOT NULL,
    BatchId       INT NULL REFERENCES dbo.Batches(BatchId),
    VesselId      INT NULL REFERENCES dbo.Vessels(VesselId),
    Details       NVARCHAR(1000) NOT NULL,
    DoneById      INT NULL REFERENCES dbo.Employees(EmployeeId),
    Status        NVARCHAR(20) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
GO

/* =====================================================================
   4. BOTTLING, EXCISE LABELS & CELLAR ROOM
   ===================================================================== */
CREATE TABLE dbo.BottlingRuns (
    RunId            INT IDENTITY(1,1) PRIMARY KEY,
    RunCode          NVARCHAR(20) NOT NULL UNIQUE,
    RunDate          DATE NOT NULL,
    BatchId          INT NOT NULL REFERENCES dbo.Batches(BatchId),
    VesselId         INT NOT NULL REFERENCES dbo.Vessels(VesselId),
    StartTime        TIME(0) NULL,
    EndTime          TIME(0) NULL,
    VolumeUsedLitres DECIMAL(12,2) NOT NULL CHECK (VolumeUsedLitres > 0),
    BottleSizeMl     INT NOT NULL,
    BottlesFilled    INT NOT NULL CHECK (BottlesFilled >= 0),
    BottlesRejected  INT NULL,
    ClosureType      NVARCHAR(20) NOT NULL,
    SO2DoseMgL       DECIMAL(6,2) NULL,
    NitrogenFlushed  BIT NOT NULL DEFAULT 1,
    StorageLocation  NVARCHAR(60) NULL,
    StoredDate       DATE NULL,
    SupervisorId     INT NULL REFERENCES dbo.Employees(EmployeeId),
    Status           NVARCHAR(15) NOT NULL,
    Remarks          NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
CREATE INDEX IX_BottlingRuns_Vessel ON dbo.BottlingRuns(VesselId);

CREATE TABLE dbo.BottlingStages (
    StageId          INT IDENTITY(1,1) PRIMARY KEY,
    RunId            INT NOT NULL REFERENCES dbo.BottlingRuns(RunId),
    Stage            NVARCHAR(50) NOT NULL,
    EmployeeId       INT NOT NULL REFERENCES dbo.Employees(EmployeeId),
    MachineId        INT NULL REFERENCES dbo.Machinery(MachineId),
    StageDate        DATE NOT NULL,
    StartTime        TIME(0) NULL,
    EndTime          TIME(0) NULL,
    BottlesProcessed INT NULL,
    Remarks          NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.ExciseLabelReceipts (
    ReceiptId     INT IDENTITY(1,1) PRIMARY KEY,
    ReceivedDate  DATE NOT NULL,
    PermitNo      NVARCHAR(40) NULL,
    SeriesFrom    NVARCHAR(30) NULL,
    SeriesTo      NVARCHAR(30) NULL,
    QtyReceived   INT NOT NULL CHECK (QtyReceived > 0),
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);

CREATE TABLE dbo.ExciseLabelUsage (
    UsageId       INT IDENTITY(1,1) PRIMARY KEY,
    UseDate       DATE NOT NULL,
    RunId         INT NOT NULL REFERENCES dbo.BottlingRuns(RunId),
    SeriesFrom    NVARCHAR(30) NULL,
    SeriesTo      NVARCHAR(30) NULL,
    QtyUsed       INT NOT NULL CHECK (QtyUsed >= 0),
    QtyDamaged    INT NULL,
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
GO

/* =====================================================================
   5. STORE & INVENTORY
   ===================================================================== */
CREATE TABLE dbo.Purchases (
    PurchaseId    INT IDENTITY(1,1) PRIMARY KEY,
    PurchaseDate  DATE NOT NULL,
    InvoiceNo     NVARCHAR(40) NULL,
    VendorId      INT NOT NULL REFERENCES dbo.Vendors(VendorId),
    ItemId        INT NOT NULL REFERENCES dbo.Items(ItemId),
    Quantity      DECIMAL(12,2) NOT NULL CHECK (Quantity > 0),
    UnitRate      DECIMAL(12,2) NULL,
    Amount        AS (CAST(Quantity * ISNULL(UnitRate,0) AS DECIMAL(14,2))),
    ReceivedById  INT NULL REFERENCES dbo.Employees(EmployeeId),
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
CREATE INDEX IX_Purchases_Item ON dbo.Purchases(ItemId);

CREATE TABLE dbo.StockIssues (
    IssueId       INT IDENTITY(1,1) PRIMARY KEY,
    IssueDate     DATE NOT NULL,
    ItemId        INT NOT NULL REFERENCES dbo.Items(ItemId),
    Quantity      DECIMAL(12,2) NOT NULL CHECK (Quantity > 0),
    Department    NVARCHAR(30) NULL,
    IssuedToId    INT NULL REFERENCES dbo.Employees(EmployeeId),
    Purpose       NVARCHAR(200) NULL,
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
CREATE INDEX IX_StockIssues_Item ON dbo.StockIssues(ItemId);
GO

/* =====================================================================
   6. DISPATCH & VEHICLES
   ===================================================================== */
CREATE TABLE dbo.Dispatches (
    DispatchId         INT IDENTITY(1,1) PRIMARY KEY,
    DispatchNo         NVARCHAR(20) NOT NULL UNIQUE,
    DispatchDate       DATE NOT NULL,
    RunId              INT NOT NULL REFERENCES dbo.BottlingRuns(RunId),
    BottlesQty         INT NOT NULL CHECK (BottlesQty > 0),
    CasesQty           INT NULL,
    RecipientName      NVARCHAR(120) NOT NULL,
    RecipientAddress   NVARCHAR(400) NULL,
    RecipientLicenseNo NVARCHAR(40) NULL,
    TransportPermitNo  NVARCHAR(40) NULL,
    VehicleId          INT NULL REFERENCES dbo.Vehicles(VehicleId),
    DriverName         NVARCHAR(80) NULL,
    HandledById        INT NULL REFERENCES dbo.Employees(EmployeeId),
    ApprovalStatus     NVARCHAR(10) NOT NULL DEFAULT 'Pending' CHECK (ApprovalStatus IN ('Pending','Approved','Rejected')),
    ApprovedBy         NVARCHAR(50) NULL,
    ApprovedAt         DATETIME2(0) NULL,
    ApprovalRemarks    NVARCHAR(300) NULL,
    Remarks            NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
CREATE INDEX IX_Dispatches_Run ON dbo.Dispatches(RunId, ApprovalStatus);

CREATE TABLE dbo.VehicleLogs (
    VehicleLogId  INT IDENTITY(1,1) PRIMARY KEY,
    LogDate       DATE NOT NULL,
    VehicleId     INT NOT NULL REFERENCES dbo.Vehicles(VehicleId),
    Purpose       NVARCHAR(30) NOT NULL,
    DriverId      INT NULL REFERENCES dbo.Employees(EmployeeId),
    OutTime       TIME(0) NULL,
    InTime        TIME(0) NULL,
    StartKm       DECIMAL(10,1) NULL,
    EndKm         DECIMAL(10,1) NULL,
    DistanceKm    AS (EndKm - StartKm),
    FuelLitres    DECIMAL(8,2) NULL,
    Remarks       NVARCHAR(400) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(), CreatedBy NVARCHAR(50) NULL,
    ModifiedAt DATETIME2(0) NULL, ModifiedBy NVARCHAR(50) NULL
);
GO

/* =====================================================================
   7. FUNCTIONS & REPORTING VIEWS
   ===================================================================== */

/* Live volume in a vessel = fillings + transfers in (net of loss) - transfers out - bottling.
   The @Ex* parameters exclude one record (used when validating an edit). Pass 0 for none. */
CREATE FUNCTION dbo.fn_VesselVolume (@VesselId INT, @ExFill INT, @ExTransfer INT, @ExRun INT)
RETURNS DECIMAL(14,2)
AS
BEGIN
    DECLARE @v DECIMAL(14,2) =
          ISNULL((SELECT SUM(VolumeLitres) FROM dbo.TankFillings WHERE VesselId = @VesselId AND FillId <> @ExFill), 0)
        + ISNULL((SELECT SUM(VolumeLitres - ISNULL(LossLitres,0)) FROM dbo.Transfers WHERE ToVesselId = @VesselId AND TransferId <> @ExTransfer), 0)
        - ISNULL((SELECT SUM(VolumeLitres) FROM dbo.Transfers WHERE FromVesselId = @VesselId AND TransferId <> @ExTransfer), 0)
        - ISNULL((SELECT SUM(VolumeUsedLitres) FROM dbo.BottlingRuns WHERE VesselId = @VesselId AND RunId <> @ExRun), 0);
    RETURN @v;
END
GO

CREATE VIEW dbo.vw_VesselStatus AS
SELECT v.VesselId, v.VesselCode, v.VesselType, v.Material, v.CapacityLitres,
       x.CurrentLitres,
       CAST(CASE WHEN v.CapacityLitres > 0 THEN x.CurrentLitres * 100.0 / v.CapacityLitres ELSE 0 END AS DECIMAL(6,1)) AS FillPct,
       CAST(v.CapacityLitres - x.CurrentLitres AS DECIMAL(14,2)) AS FreeLitres,
       CASE WHEN x.CurrentLitres > 0 THEN b.BatchCode END AS CurrentBatch,
       CASE WHEN x.CurrentLitres > 0 THEN b.WineType END AS CurrentWineType,
       CASE WHEN x.CurrentLitres > 0 THEN b.Variety END AS CurrentVariety,
       CASE WHEN x.CurrentLitres <= 0 THEN CASE WHEN v.Status IN ('Cleaning','Maintenance') THEN v.Status ELSE 'Empty' END
            WHEN v.Status = 'Available' THEN 'Filled'
            ELSE v.Status END AS Status,
       v.Location, v.YearInstalled
FROM dbo.Vessels v
CROSS APPLY (SELECT dbo.fn_VesselVolume(v.VesselId, 0, 0, 0) AS CurrentLitres) x
OUTER APPLY (SELECT TOP 1 bb.BatchCode, bb.WineType, g.Name AS Variety
             FROM (SELECT BatchId, FillDateTime AS Dt FROM dbo.TankFillings WHERE VesselId = v.VesselId
                   UNION ALL
                   SELECT BatchId, TransferDate FROM dbo.Transfers WHERE ToVesselId = v.VesselId) m
             JOIN dbo.Batches bb ON bb.BatchId = m.BatchId
             JOIN dbo.GrapeVarieties g ON g.VarietyId = bb.VarietyId
             ORDER BY m.Dt DESC) b;
GO

CREATE VIEW dbo.vw_StockSummary AS
SELECT i.ItemId, i.ItemCode, i.ItemName, i.Category, i.Unit,
       CAST(ISNULL(p.Qty,0) AS DECIMAL(14,2)) AS Purchased,
       CAST(ISNULL(s.Qty,0) AS DECIMAL(14,2)) AS Issued,
       CAST(ISNULL(p.Qty,0) - ISNULL(s.Qty,0) AS DECIMAL(14,2)) AS Balance,
       CAST(ISNULL(i.ReorderLevel,0) AS DECIMAL(12,2)) AS ReorderLevel,
       CASE WHEN ISNULL(p.Qty,0) - ISNULL(s.Qty,0) <= 0 THEN 'Out of Stock'
            WHEN ISNULL(p.Qty,0) - ISNULL(s.Qty,0) <= ISNULL(i.ReorderLevel,0) THEN 'Low Stock'
            ELSE 'OK' END AS StockStatus,
       p.LastPurchase
FROM dbo.Items i
OUTER APPLY (SELECT SUM(Quantity) AS Qty, MAX(PurchaseDate) AS LastPurchase FROM dbo.Purchases WHERE ItemId = i.ItemId) p
OUTER APPLY (SELECT SUM(Quantity) AS Qty FROM dbo.StockIssues WHERE ItemId = i.ItemId) s;
GO

CREATE VIEW dbo.vw_MedicineRoom AS
SELECT ItemId, ItemCode, ItemName, Category, Unit, Purchased, Issued, Balance, ReorderLevel, StockStatus, LastPurchase
FROM dbo.vw_StockSummary
WHERE Category = 'Agrochemicals & Medicine';
GO

CREATE VIEW dbo.vw_FinishedStock AS
SELECT r.RunId, r.RunCode, r.RunDate, b.BatchCode, g.Name AS Variety, b.WineType, b.SeasonYear AS Vintage,
       r.BottleSizeMl, r.BottlesFilled,
       ISNULL(d.Approved,0) AS Dispatched,
       ISNULL(d.Pending,0)  AS Reserved,
       r.BottlesFilled - ISNULL(d.Approved,0) - ISNULL(d.Pending,0) AS Available,
       r.StorageLocation, r.StoredDate,
       CAST(DATEDIFF(DAY, ISNULL(r.StoredDate, r.RunDate), CAST(GETDATE() AS DATE)) / 365.25 AS DECIMAL(6,2)) AS AgingYears
FROM dbo.BottlingRuns r
JOIN dbo.Batches b        ON b.BatchId = r.BatchId
JOIN dbo.GrapeVarieties g ON g.VarietyId = b.VarietyId
OUTER APPLY (SELECT SUM(CASE WHEN ApprovalStatus = 'Approved' THEN BottlesQty ELSE 0 END) AS Approved,
                    SUM(CASE WHEN ApprovalStatus = 'Pending'  THEN BottlesQty ELSE 0 END) AS Pending
             FROM dbo.Dispatches WHERE RunId = r.RunId) d;
GO

CREATE VIEW dbo.vw_ExciseStock AS
SELECT 1 AS StockId, x.Received, x.Used, x.Damaged, x.Received - x.Used - x.Damaged AS Balance
FROM (SELECT ISNULL((SELECT SUM(QtyReceived) FROM dbo.ExciseLabelReceipts),0) AS Received,
             ISNULL((SELECT SUM(QtyUsed) FROM dbo.ExciseLabelUsage),0) AS Used,
             ISNULL((SELECT SUM(ISNULL(QtyDamaged,0)) FROM dbo.ExciseLabelUsage),0) AS Damaged) x;
GO

/* =====================================================================
   8. LOOKUP VIEWS  (Id, Text, ParentId) - feed every dropdown in the UI
   ===================================================================== */
CREATE VIEW dbo.lk_Employees AS
SELECT EmployeeId AS Id, EmpCode + N' - ' + FullName + CASE WHEN IsActive = 0 THEN N' (inactive)' ELSE N'' END AS [Text], CAST(NULL AS INT) AS ParentId
FROM dbo.Employees;
GO
CREATE VIEW dbo.lk_GrapeVarieties AS
SELECT VarietyId AS Id, Name + N' (' + Color + N')' AS [Text], CAST(NULL AS INT) AS ParentId FROM dbo.GrapeVarieties;
GO
CREATE VIEW dbo.lk_VineyardSections AS
SELECT SectionId AS Id, SectionCode + ISNULL(N' - ' + SectionName, N'') AS [Text], CAST(NULL AS INT) AS ParentId FROM dbo.VineyardSections;
GO
CREATE VIEW dbo.lk_VineyardRows AS
SELECT r.RowId AS Id, s.SectionCode + N' / ' + r.RowCode + ISNULL(N' - ' + g.Name, N'') AS [Text], r.SectionId AS ParentId
FROM dbo.VineyardRows r
JOIN dbo.VineyardSections s ON s.SectionId = r.SectionId
LEFT JOIN dbo.GrapeVarieties g ON g.VarietyId = r.VarietyId;
GO
CREATE VIEW dbo.lk_Vessels AS
SELECT VesselId AS Id, VesselCode + N' - ' + VesselType + N' (' + CONVERT(NVARCHAR(20), CAST(CapacityLitres AS DECIMAL(12,0))) + N' L)' AS [Text], CAST(NULL AS INT) AS ParentId
FROM dbo.Vessels;
GO
CREATE VIEW dbo.lk_Machinery AS
SELECT MachineId AS Id, MachineCode + N' - ' + Name AS [Text], CAST(NULL AS INT) AS ParentId FROM dbo.Machinery;
GO
CREATE VIEW dbo.lk_Vehicles AS
SELECT VehicleId AS Id, RegNo + ISNULL(N' - ' + VehicleType, N'') AS [Text], CAST(NULL AS INT) AS ParentId FROM dbo.Vehicles;
GO
CREATE VIEW dbo.lk_Vendors AS
SELECT VendorId AS Id, VendorName AS [Text], CAST(NULL AS INT) AS ParentId FROM dbo.Vendors;
GO
CREATE VIEW dbo.lk_Items AS
SELECT ItemId AS Id, ItemCode + N' - ' + ItemName + N' (' + Unit + N')' AS [Text], CAST(NULL AS INT) AS ParentId FROM dbo.Items;
GO
CREATE VIEW dbo.lk_Batches AS
SELECT b.BatchId AS Id, b.BatchCode + N' - ' + g.Name + N' ' + CAST(b.SeasonYear AS NVARCHAR(4)) AS [Text], CAST(NULL AS INT) AS ParentId
FROM dbo.Batches b JOIN dbo.GrapeVarieties g ON g.VarietyId = b.VarietyId;
GO
CREATE VIEW dbo.lk_BottlingRuns AS
SELECT r.RunId AS Id, r.RunCode + N' - ' + b.BatchCode + N' (' + CAST(r.BottlesFilled AS NVARCHAR(10)) + N' btl)' AS [Text], CAST(NULL AS INT) AS ParentId
FROM dbo.BottlingRuns r JOIN dbo.Batches b ON b.BatchId = r.BatchId;
GO

PRINT 'WineryERP schema created.';
