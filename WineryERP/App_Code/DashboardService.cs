using System;
using System.Collections.Generic;
using System.Data.SqlClient;

/// <summary>Aggregated read models for the dashboard and the batch traceability report.</summary>
public static class DashboardService
{
    public static object Build()
    {
        int season = Convert.ToInt32(Db.Scalar("SELECT ISNULL(MAX(SeasonYear), YEAR(GETDATE())) FROM dbo.Harvests"));
        Func<SqlParameter> S = () => Db.P("@s", season);

        var kpi = Db.Rows(Db.Query(@"SELECT
            (SELECT ISNULL(SUM(QuantityKg),0) FROM dbo.Harvests WHERE SeasonYear = @s) AS HarvestKg,
            (SELECT ISNULL(SUM(c.JuiceLitres),0) FROM dbo.CrushPress c JOIN dbo.Batches b ON b.BatchId = c.BatchId WHERE b.SeasonYear = @s) AS JuiceLitres,
            (SELECT ISNULL(SUM(CurrentLitres),0) FROM dbo.vw_VesselStatus WHERE CurrentLitres > 0) AS WineInVessels,
            (SELECT ISNULL(SUM(Available),0) FROM dbo.vw_FinishedStock) AS BottlesAvailable,
            (SELECT COUNT(*) FROM dbo.Dispatches WHERE ApprovalStatus = 'Pending') AS PendingApprovals,
            (SELECT COUNT(*) FROM dbo.vw_StockSummary WHERE StockStatus IN ('Low Stock','Out of Stock')) AS LowStock,
            (SELECT COUNT(*) FROM dbo.Attendance WHERE AttDate = CAST(GETDATE() AS DATE) AND Status IN ('Present','Half Day')) AS PresentToday,
            (SELECT COUNT(*) FROM dbo.Employees WHERE IsActive = 1) AS ActiveStaff,
            (SELECT COUNT(*) FROM dbo.vw_VesselStatus WHERE Status = 'Empty') AS EmptyVessels,
            (SELECT COUNT(*) FROM dbo.Vessels) AS TotalVessels", S()))[0];

        var byVariety = Db.Rows(Db.Query(@"SELECT g.Name AS Label, g.Color, SUM(h.QuantityKg) AS Kg
            FROM dbo.Harvests h JOIN dbo.GrapeVarieties g ON g.VarietyId = h.VarietyId
            WHERE h.SeasonYear = @s GROUP BY g.Name, g.Color ORDER BY Kg DESC", S()));

        var bySection = Db.Rows(Db.Query(@"SELECT s.SectionCode + ISNULL(' / ' + r.RowCode, '') AS Label, SUM(h.QuantityKg) AS Kg
            FROM dbo.Harvests h JOIN dbo.VineyardSections s ON s.SectionId = h.SectionId
            LEFT JOIN dbo.VineyardRows r ON r.RowId = h.RowId
            WHERE h.SeasonYear = @s GROUP BY s.SectionCode, r.RowCode ORDER BY s.SectionCode, r.RowCode", S()));

        var byWeek = Db.Rows(Db.Query(@"SELECT ISNULL(HarvestWeek, 'Other') AS Label, SUM(QuantityKg) AS Kg
            FROM dbo.Harvests WHERE SeasonYear = @s GROUP BY HarvestWeek ORDER BY MIN(HarvestDate)", S()));

        var vessels = Db.Rows(Db.Query(@"SELECT VesselId, VesselCode, VesselType, Material, CapacityLitres, CurrentLitres, FillPct, CurrentBatch, CurrentWineType, Status
            FROM dbo.vw_VesselStatus
            ORDER BY CASE VesselType WHEN 'Fermentation Tank' THEN 1 WHEN 'Storage Tank' THEN 2 WHEN 'Concrete Vat' THEN 2 ELSE 3 END, VesselCode"));

        var brix = Db.Rows(Db.Query(@"SELECT ReadingDate, SectionCode, RowCode, Variety, BrixValue, HarvestStatus FROM (
                SELECT b.ReadingDate, s.SectionCode, r.RowCode, g.Name AS Variety, b.BrixValue, b.HarvestStatus,
                       ROW_NUMBER() OVER (PARTITION BY b.SectionId, ISNULL(b.RowId, 0) ORDER BY b.ReadingDate DESC, b.ReadingId DESC) AS rn
                FROM dbo.BrixReadings b
                JOIN dbo.VineyardSections s ON s.SectionId = b.SectionId
                LEFT JOIN dbo.VineyardRows r ON r.RowId = b.RowId
                JOIN dbo.GrapeVarieties g ON g.VarietyId = b.VarietyId
                WHERE b.SeasonYear = @s) x
            WHERE rn = 1 ORDER BY SectionCode, RowCode", S()));

        var pending = Db.Rows(Db.Query(@"SELECT TOP 10 d.DispatchId, d.DispatchNo, d.DispatchDate, d.RecipientName, d.BottlesQty, r.RunCode, b.BatchCode
            FROM dbo.Dispatches d JOIN dbo.BottlingRuns r ON r.RunId = d.RunId JOIN dbo.Batches b ON b.BatchId = r.BatchId
            WHERE d.ApprovalStatus = 'Pending' ORDER BY d.DispatchDate, d.DispatchId"));

        var cellar = Db.Rows(Db.Query(@"SELECT TOP 8 c.LogDateTime, c.Activity, b.BatchCode, v.VesselCode, c.Details, c.Status, e.FullName
            FROM dbo.CellarLogs c
            LEFT JOIN dbo.Batches b ON b.BatchId = c.BatchId
            LEFT JOIN dbo.Vessels v ON v.VesselId = c.VesselId
            LEFT JOIN dbo.Employees e ON e.EmployeeId = c.DoneById
            ORDER BY c.LogDateTime DESC"));

        var lowStock = Db.Rows(Db.Query(@"SELECT TOP 8 ItemName, Category, Balance, Unit, ReorderLevel, StockStatus
            FROM dbo.vw_StockSummary WHERE StockStatus IN ('Low Stock','Out of Stock') ORDER BY Balance"));

        var finished = Db.Rows(Db.Query(@"SELECT TOP 8 RunCode, BatchCode, Variety, Vintage, Available, AgingYears, StorageLocation
            FROM dbo.vw_FinishedStock WHERE Available > 0 ORDER BY RunDate"));

        var runRows = Db.Rows(Db.Query(@"SELECT TOP 1 r.RunId, r.RunCode, r.RunDate, b.BatchCode, r.BottlesFilled, r.Status
            FROM dbo.BottlingRuns r JOIN dbo.Batches b ON b.BatchId = r.BatchId ORDER BY r.RunDate DESC, r.RunId DESC"));
        object bottling = null;
        if (runRows.Count > 0)
        {
            var run = runRows[0];
            var stages = Db.Rows(Db.Query(@"SELECT s.Stage, e.FullName, s.StartTime, s.EndTime, s.BottlesProcessed
                FROM dbo.BottlingStages s JOIN dbo.Employees e ON e.EmployeeId = s.EmployeeId
                WHERE s.RunId = @r ORDER BY s.Stage, s.StartTime", Db.P("@r", run["RunId"])));
            bottling = new Dictionary<string, object> { { "run", run }, { "stages", stages } };
        }

        object monitoring = null, energy = null;
        if (Db.Scalar("SELECT OBJECT_ID('dbo.vw_TankTempToday')") != null)
        {
            var mon = Db.Rows(Db.Query(@"SELECT
                (SELECT COUNT(*) FROM dbo.vw_TankTempToday) AS Vessels,
                (SELECT COUNT(*) FROM dbo.vw_TankTempToday WHERE TodayStatus <> 'Not logged') AS VesselsLogged,
                (SELECT COUNT(*) FROM dbo.vw_TankTempToday WHERE TodayStatus IN ('Alarm','Equipment Fault')) AS VesselAlarms,
                (SELECT COUNT(*) FROM dbo.vw_TankTempToday WHERE TodayStatus = 'Watch') AS VesselWatch,
                (SELECT COUNT(*) FROM dbo.vw_ClimateToday) AS Areas,
                (SELECT COUNT(*) FROM dbo.vw_ClimateToday WHERE TodayStatus <> 'Not logged') AS AreasLogged,
                (SELECT COUNT(*) FROM dbo.vw_ReagentStock WHERE ExpiryStatus = 'Expired') AS ReagentsExpired,
                (SELECT COUNT(*) FROM dbo.vw_ReagentStock WHERE ExpiryStatus = 'Expiring Soon') AS ReagentsExpiring,
                (SELECT COUNT(*) FROM dbo.Samples s WHERE NOT EXISTS (SELECT 1 FROM dbo.LabTests t WHERE t.SampleId = s.SampleId)
                                                   AND s.SourceType <> 'Vine Row' AND s.SampledAt >= DATEADD(DAY, -14, GETDATE())) AS SamplesAwaiting"))[0];
            var tempIssues = Db.Rows(Db.Query(@"SELECT TOP 8 VesselCode, TodayStatus, SetpointC, ActualC, DeviationC, ChillerStatus, JacketStatus
                FROM dbo.vw_TankTempToday WHERE TodayStatus <> 'OK'
                ORDER BY CASE TodayStatus WHEN 'Equipment Fault' THEN 1 WHEN 'Alarm' THEN 2 WHEN 'Watch' THEN 3 ELSE 4 END, VesselCode"));
            var climate = Db.Rows(Db.Query(@"SELECT AreaName, TodayStatus, TemperatureC, HumidityPct, TempTarget, RHTarget, LastReadingAt
                FROM dbo.vw_ClimateToday ORDER BY AreaName"));
            var reagents = Db.Rows(Db.Query(@"SELECT TOP 6 ReagentName, LotNo, EffectiveExpiry, DaysToExpiry, ExpiryStatus, Balance, Unit
                FROM dbo.vw_ReagentStock WHERE ExpiryStatus IN ('Expired','Expiring Soon') ORDER BY EffectiveExpiry"));
            monitoring = new Dictionary<string, object> { { "summary", mon }, { "tempIssues", tempIssues }, { "climate", climate }, { "reagents", reagents } };

            var month = Db.Rows(Db.Query(@"SELECT Source, SourceType, UnitsKwh, RunHours, DieselL
                FROM dbo.vw_EnergyMonthly WHERE MonthStart = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
                ORDER BY RowId"));
            var lastMonth = Db.Rows(Db.Query(@"SELECT SourceType, SUM(UnitsKwh) AS UnitsKwh FROM dbo.vw_EnergyMonthly
                WHERE MonthStart = DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                GROUP BY SourceType"));
            energy = new Dictionary<string, object> { { "month", month }, { "lastMonth", lastMonth } };
        }

        return new Dictionary<string, object>
        {
            { "monitoring", monitoring }, { "energy", energy },
            { "season", season }, { "kpi", kpi }, { "byVariety", byVariety }, { "bySection", bySection },
            { "byWeek", byWeek }, { "vessels", vessels }, { "brix", brix }, { "pending", pending },
            { "cellar", cellar }, { "lowStock", lowStock }, { "finished", finished }, { "bottling", bottling },
            { "canApprove", Auth.CanApprove() }
        };
    }

    /// <summary>Full lineage of one batch: vineyard to dispatch.</summary>
    public static object Trace(int batchId)
    {
        Func<SqlParameter> B = () => Db.P("@b", batchId);

        var head = Db.Rows(Db.Query(@"SELECT b.BatchCode, b.SeasonYear, g.Name AS Variety, b.WineType, b.StartDate, b.Status, b.Notes
            FROM dbo.Batches b JOIN dbo.GrapeVarieties g ON g.VarietyId = b.VarietyId WHERE b.BatchId = @b", B()));
        if (head.Count == 0) throw new ApiException(404, "Batch not found.");

        var sections = new List<object>();
        Action<string, string, string, string> add = (key, title, icon, sql) =>
            sections.Add(new Dictionary<string, object>
            {
                { "key", key }, { "title", title }, { "icon", icon }, { "rows", Db.Rows(Db.Query(sql, B())) }
            });

        add("harvest", "Harvest lots (same season & variety)", "bi-basket",
            @"SELECT h.HarvestDate, h.HarvestWeek, s.SectionCode AS Section, r.RowCode AS [Row], h.Method, h.QuantityKg, h.BrixAtHarvest
              FROM dbo.Harvests h JOIN dbo.Batches b ON b.SeasonYear = h.SeasonYear AND b.VarietyId = h.VarietyId
              JOIN dbo.VineyardSections s ON s.SectionId = h.SectionId LEFT JOIN dbo.VineyardRows r ON r.RowId = h.RowId
              WHERE b.BatchId = @b ORDER BY h.HarvestDate");
        add("crush", "Crushing & pressing", "bi-funnel",
            @"SELECT c.CrushDate, c.MustType, c.GrapesKg, c.JuiceLitres, c.YieldLPerTon, m.Name AS Machine, e.FullName AS [Operator]
              FROM dbo.CrushPress c LEFT JOIN dbo.Machinery m ON m.MachineId = c.MachineId LEFT JOIN dbo.Employees e ON e.EmployeeId = c.OperatorId
              WHERE c.BatchId = @b ORDER BY c.CrushDate");
        add("fill", "Fermenter filling", "bi-box-arrow-in-down",
            @"SELECT f.FillDateTime, v.VesselCode AS Tank, f.Source, f.VolumeLitres, e.FullName AS FilledBy
              FROM dbo.TankFillings f JOIN dbo.Vessels v ON v.VesselId = f.VesselId LEFT JOIN dbo.Employees e ON e.EmployeeId = f.FilledById
              WHERE f.BatchId = @b ORDER BY f.FillDateTime");
        add("additives", "Additives", "bi-eyedropper",
            @"SELECT a.AddDateTime, v.VesselCode AS Vessel, a.AdditiveName, a.Quantity, a.Unit, a.Purpose, e.FullName AS AddedBy
              FROM dbo.Additives a LEFT JOIN dbo.Vessels v ON v.VesselId = a.VesselId LEFT JOIN dbo.Employees e ON e.EmployeeId = a.AddedById
              WHERE a.BatchId = @b ORDER BY a.AddDateTime");
        add("ferment", "Fermentation monitoring", "bi-thermometer-half",
            @"SELECT l.LogDateTime, v.VesselCode AS Tank, l.TemperatureC, l.BrixValue, l.pHValue, l.TempStatus
              FROM dbo.FermentationLogs l LEFT JOIN dbo.Vessels v ON v.VesselId = l.VesselId
              WHERE l.BatchId = @b ORDER BY l.LogDateTime");
        add("transfers", "Pressing, racking, fining & filtering", "bi-arrow-left-right",
            @"SELECT t.TransferDate, t.Operation, vf.VesselCode AS [From], vt.VesselCode AS [To], t.VolumeLitres, t.LossLitres, t.FiningAgent
              FROM dbo.Transfers t JOIN dbo.Vessels vf ON vf.VesselId = t.FromVesselId JOIN dbo.Vessels vt ON vt.VesselId = t.ToVesselId
              WHERE t.BatchId = @b ORDER BY t.TransferDate");
        add("aging", "Aging", "bi-hourglass-split",
            @"SELECT v.VesselCode AS Vessel, v.VesselType, a.StartDate, a.EndDate, a.AgingDays, a.OakType, a.ToastLevel, a.FlavourNotes
              FROM dbo.AgingRecords a JOIN dbo.Vessels v ON v.VesselId = a.VesselId WHERE a.BatchId = @b ORDER BY a.StartDate");
        bool samples = Db.Scalar("SELECT OBJECT_ID('dbo.Samples')") != null;
        if (samples)
        {
            add("samples", "Samples", "bi-eyedropper",
                @"SELECT s.SampleCode, s.SampledAt, s.SourceType, s.SourceRef AS TakenFrom, e.FullName AS SampledBy, s.Purpose,
                         (SELECT COUNT(*) FROM dbo.LabTests t WHERE t.SampleId = s.SampleId) AS Tests
                  FROM dbo.Samples s LEFT JOIN dbo.Employees e ON e.EmployeeId = s.SampledById
                  WHERE s.BatchId = @b ORDER BY s.SampledAt");
            add("lab", "Lab tests", "bi-clipboard2-pulse",
                @"SELECT t.TestDate, s.SampleCode AS Sample, t.AlcoholPct, t.pHValue, t.TA_gL, t.VA_gL, t.FreeSO2, t.TotalSO2, t.Result, t.Instructions
                  FROM dbo.LabTests t JOIN dbo.Samples s ON s.SampleId = t.SampleId WHERE t.BatchId = @b ORDER BY t.TestDate");
        }
        else
        {
            add("lab", "Lab tests", "bi-clipboard2-pulse",
                @"SELECT t.TestDate, t.AlcoholPct, t.pHValue, t.TA_gL, t.VA_gL, t.FreeSO2, t.TotalSO2, t.Result, t.Instructions
                  FROM dbo.LabTests t WHERE t.BatchId = @b ORDER BY t.TestDate");
        }
        add("bottling", "Bottling runs", "bi-cup-straw",
            @"SELECT r.RunCode, r.RunDate, v.VesselCode AS FromTank, r.VolumeUsedLitres, r.BottleSizeMl, r.BottlesFilled, r.BottlesRejected,
                     r.ClosureType, r.SO2DoseMgL, r.StorageLocation
              FROM dbo.BottlingRuns r JOIN dbo.Vessels v ON v.VesselId = r.VesselId WHERE r.BatchId = @b ORDER BY r.RunDate");
        add("excise", "Excise labels applied", "bi-upc",
            @"SELECT r.RunCode, u.UseDate, u.SeriesFrom, u.SeriesTo, u.QtyUsed, u.QtyDamaged
              FROM dbo.ExciseLabelUsage u JOIN dbo.BottlingRuns r ON r.RunId = u.RunId WHERE r.BatchId = @b ORDER BY u.UseDate");
        add("dispatch", "Dispatches", "bi-send-check",
            @"SELECT d.DispatchNo, d.DispatchDate, r.RunCode, d.BottlesQty, d.RecipientName, d.ApprovalStatus, d.ApprovedBy
              FROM dbo.Dispatches d JOIN dbo.BottlingRuns r ON r.RunId = d.RunId WHERE r.BatchId = @b ORDER BY d.DispatchDate");

        var stock = Db.Rows(Db.Query(@"SELECT v.VesselCode, v.VesselType, v.CurrentLitres FROM dbo.vw_VesselStatus v
            WHERE v.CurrentLitres > 0 AND v.CurrentBatch = (SELECT BatchCode FROM dbo.Batches WHERE BatchId = @b) ORDER BY v.VesselCode", B()));

        return new Dictionary<string, object> { { "batch", head[0] }, { "sections", sections }, { "inVessels", stock } };
    }

    /// <summary>All vessels with live volume for the Tank Capacity page.</summary>
    public static object Tanks()
    {
        bool temps = Db.Scalar("SELECT OBJECT_ID('dbo.vw_TankTempToday')") != null;
        var vessels = Db.Rows(Db.Query(@"SELECT s.VesselId, s.VesselCode, s.VesselType, s.Material, s.CapacityLitres, s.CurrentLitres, s.FreeLitres, s.FillPct,
                   s.CurrentBatch, s.CurrentVariety, s.CurrentWineType, s.Status, s.Location, s.YearInstalled" +
                   (temps ? ", t.ActualC, t.SetpointC, t.TodayStatus AS TempStatus, t.LastReadingAt AS TempAt" : "") + @"
            FROM dbo.vw_VesselStatus s" +
                   (temps ? " LEFT JOIN dbo.vw_TankTempToday t ON t.VesselId = s.VesselId" : "") + @"
            ORDER BY CASE s.VesselType WHEN 'Fermentation Tank' THEN 1 WHEN 'Storage Tank' THEN 2 WHEN 'Concrete Vat' THEN 3 ELSE 4 END, s.VesselCode"));
        return new Dictionary<string, object> { { "vessels", vessels } };
    }

    /// <summary>Every movement in or out of one vessel, newest first, with a running balance.</summary>
    public static object VesselHistory(int vesselId)
    {
        var head = Db.Rows(Db.Query(@"SELECT VesselId, VesselCode, VesselType, Material, CapacityLitres, CurrentLitres, FreeLitres, FillPct,
                   CurrentBatch, CurrentVariety, CurrentWineType, Status, Location, YearInstalled
            FROM dbo.vw_VesselStatus WHERE VesselId = @v", Db.P("@v", vesselId)));
        if (head.Count == 0) throw new ApiException(404, "Vessel not found.");

        var moves = Db.Rows(Db.Query(@"SELECT TOP 100 m.Dt AS [Date], m.Movement, b.BatchCode AS Batch, m.Detail, m.Litres,
                   SUM(m.Litres) OVER (ORDER BY m.Dt, m.Seq ROWS UNBOUNDED PRECEDING) AS Balance
            FROM (
                SELECT f.FillDateTime AS Dt, 1 AS Seq, 'Filled' AS Movement, f.BatchId, f.Source AS Detail, f.VolumeLitres AS Litres
                FROM dbo.TankFillings f WHERE f.VesselId = @v
                UNION ALL
                SELECT t.TransferDate, 2, t.Operation + ' in', t.BatchId, 'from ' + vf.VesselCode, t.VolumeLitres - ISNULL(t.LossLitres, 0)
                FROM dbo.Transfers t JOIN dbo.Vessels vf ON vf.VesselId = t.FromVesselId WHERE t.ToVesselId = @v AND t.FromVesselId <> @v
                UNION ALL
                SELECT t.TransferDate, 3, t.Operation + ' out', t.BatchId, 'to ' + vt.VesselCode, -t.VolumeLitres
                FROM dbo.Transfers t JOIN dbo.Vessels vt ON vt.VesselId = t.ToVesselId WHERE t.FromVesselId = @v AND t.ToVesselId <> @v
                UNION ALL
                SELECT t.TransferDate, 4, t.Operation, t.BatchId, ISNULL(t.FiningAgent, 'in place') + ' - loss', -ISNULL(t.LossLitres, 0)
                FROM dbo.Transfers t WHERE t.FromVesselId = @v AND t.ToVesselId = @v
                UNION ALL
                SELECT CAST(r.RunDate AS DATETIME2(0)), 5, 'Bottled', r.BatchId, r.RunCode + ' - ' + CAST(r.BottlesFilled AS NVARCHAR(10)) + ' btl', -r.VolumeUsedLitres
                FROM dbo.BottlingRuns r WHERE r.VesselId = @v
            ) m
            LEFT JOIN dbo.Batches b ON b.BatchId = m.BatchId
            ORDER BY m.Dt DESC, m.Seq DESC", Db.P("@v", vesselId)));

        object temps = null;
        if (Db.Scalar("SELECT OBJECT_ID('dbo.TankTempLogs')") != null)
            temps = Db.Rows(Db.Query(@"SELECT TOP 14 LogDateTime, SetpointC, ActualC, DeviationC, ChillerStatus, JacketStatus, TempStatus
                FROM dbo.TankTempLogs WHERE VesselId = @v ORDER BY LogDateTime DESC", Db.P("@v", vesselId)));
        return new Dictionary<string, object> { { "vessel", head[0] }, { "moves", moves }, { "temps", temps } };
    }
}
