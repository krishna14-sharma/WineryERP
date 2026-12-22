/* =====================================================================
   Upgrade for databases created with the first version of 01_Schema.sql:
   adds wine type, variety and year to vw_VesselStatus (used by the tank
   illustrations). Safe to run more than once. New installs do not need it.
   ===================================================================== */
USE WineryERP;
GO
IF OBJECT_ID('dbo.vw_VesselStatus', 'V') IS NOT NULL DROP VIEW dbo.vw_VesselStatus;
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
PRINT 'vw_VesselStatus upgraded.';
