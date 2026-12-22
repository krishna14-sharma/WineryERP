/* =====================================================================
   Vineyard & Winery ERP  -  Sample / master data
   Run AFTER 01_Schema.sql, on the empty database (IDs assume a fresh DB).
   Login users are NOT created here: the web app creates them on first run
   (passwords are hashed with PBKDF2 by the application).
   ===================================================================== */
USE WineryERP;
SET NOCOUNT ON;

IF EXISTS (SELECT 1 FROM dbo.Employees)
BEGIN
    RAISERROR('Seed data is already loaded - script stopped.', 16, 1);
    SET NOEXEC ON;
END

BEGIN TRAN;

/* ---------- Employees (IDs 1-12) ---------- */
INSERT INTO dbo.Employees (EmpCode, FullName, Department, Designation, Phone, JoinDate, IsActive, CreatedBy) VALUES
('EMP001','Ramesh Yadav','Vineyard','Vineyard Supervisor','9822000001','2018-06-01',1,'seed'),
('EMP002','Suresh Patil','Vineyard','Field Worker','9822000002','2019-07-15',1,'seed'),
('EMP003','Anita Pawar','Vineyard','Field Worker','9822000003','2020-01-10',1,'seed'),
('EMP004','Mahesh Jadhav','Vineyard','Tractor Operator','9822000004','2019-03-01',1,'seed'),
('EMP005','Vikram Deshmukh','Cellar','Cellar Master','9822000005','2016-02-01',1,'seed'),
('EMP006','Priya Kulkarni','Lab','Lab Chemist','9822000006','2021-05-20',1,'seed'),
('EMP007','Sanjay Shinde','Winery','Winery Operator','9822000007','2017-08-12',1,'seed'),
('EMP008','Kavita More','Bottling','Bottling Supervisor','9822000008','2018-11-05',1,'seed'),
('EMP009','Rahul Gaikwad','Bottling','Line Operator','9822000009','2022-01-03',1,'seed'),
('EMP010','Pooja Salunkhe','Bottling','Line Operator','9822000010','2022-04-18',1,'seed'),
('EMP011','Amit Chavan','Store','Storekeeper','9822000011','2019-09-09',1,'seed'),
('EMP012','Deepak Thorat','Dispatch','Driver / Dispatch Handler','9822000012','2020-12-01',1,'seed');

/* ---------- Grape varieties (IDs 1-5) ---------- */
INSERT INTO dbo.GrapeVarieties (Name, Color, Notes, CreatedBy) VALUES
('Tempranillo','Red','Early ripening, medium body',  'seed'),
('Shiraz','Red','Spicy, full bodied',                'seed'),
('Zinfandel','Red','High sugar accumulation',        'seed'),
('Chenin Blanc','White','Crisp acidity, fruit aromas','seed'),
('Cabernet Sauvignon','Red','Late ripening, structured tannins','seed');

/* ---------- Sections S1-S3 and rows R1-R3 ---------- */
INSERT INTO dbo.VineyardSections (SectionCode, SectionName, VarietyId, AreaAcres, Notes, CreatedBy) VALUES
('S1','North Block',NULL,6.50,'Mixed reds','seed'),
('S2','East Block', NULL,5.75,'Chenin Blanc and Zinfandel','seed'),
('S3','South Block',NULL,6.00,'Mixed reds','seed');

INSERT INTO dbo.VineyardRows (SectionId, RowCode, VarietyId, VineCount, CreatedBy) VALUES
(1,'R1',2,1450,'seed'),(1,'R2',5,1400,'seed'),(1,'R3',1,1380,'seed'),   -- Row IDs 1-3
(2,'R1',4,1500,'seed'),(2,'R2',4,1480,'seed'),(2,'R3',3,1350,'seed'),   -- Row IDs 4-6
(3,'R1',2,1420,'seed'),(3,'R2',5,1400,'seed'),(3,'R3',3,1360,'seed');   -- Row IDs 7-9

/* ---------- Vessels: 8 fermenters F1-F8 (1-8), storage V0-V8 (9-17), barrels B1-B6 (18-23) ---------- */
INSERT INTO dbo.Vessels (VesselCode, VesselType, Material, CapacityLitres, YearInstalled, Location, Status, CreatedBy) VALUES
('F1','Fermentation Tank','Stainless Steel', 2000,2016,'Fermentation Hall','Available','seed'),
('F2','Fermentation Tank','Stainless Steel', 3000,2016,'Fermentation Hall','Available','seed'),
('F3','Fermentation Tank','Stainless Steel', 4000,2017,'Fermentation Hall','Available','seed'),
('F4','Fermentation Tank','Stainless Steel', 5000,2017,'Fermentation Hall','Available','seed'),
('F5','Fermentation Tank','Stainless Steel', 6000,2018,'Fermentation Hall','Available','seed'),
('F6','Fermentation Tank','Stainless Steel', 8000,2019,'Fermentation Hall','Available','seed'),
('F7','Fermentation Tank','Stainless Steel',10000,2021,'Fermentation Hall','Aging','seed'),
('F8','Fermentation Tank','Stainless Steel',12000,2023,'Fermentation Hall','Cleaning','seed'),
('V0','Storage Tank','Stainless Steel',1000,2016,'Storage Bay','Available','seed'),
('V1','Storage Tank','Stainless Steel',5000,2016,'Storage Bay','Aging','seed'),
('V2','Storage Tank','Stainless Steel',2000,2017,'Storage Bay','Available','seed'),
('V3','Storage Tank','Stainless Steel',4000,2017,'Storage Bay','Clarifying','seed'),
('V4','Storage Tank','Stainless Steel',4000,2018,'Storage Bay','Aging','seed'),
('V5','Concrete Vat','Concrete',2500,2018,'Storage Bay','Aging','seed'),
('V6','Storage Tank','Stainless Steel',3500,2019,'Storage Bay','Available','seed'),
('V7','Storage Tank','Stainless Steel',6000,2020,'Storage Bay','Available','seed'),
('V8','Storage Tank','Stainless Steel',8000,2022,'Storage Bay','Available','seed'),
('B1','Oak Barrel','French Oak',225,2024,'Barrel Room','Aging','seed'),
('B2','Oak Barrel','French Oak',225,2024,'Barrel Room','Aging','seed'),
('B3','Oak Barrel','French Oak',225,2024,'Barrel Room','Aging','seed'),
('B4','Oak Barrel','American Oak',225,2025,'Barrel Room','Aging','seed'),
('B5','Oak Barrel','American Oak',225,2025,'Barrel Room','Aging','seed'),
('B6','Oak Barrel','American Oak',225,2025,'Barrel Room','Available','seed');

/* ---------- Machinery (1-12), vehicles (1-3), vendors (1-6) ---------- */
INSERT INTO dbo.Machinery (MachineCode, Name, MachineType, Status, CreatedBy) VALUES
('MC-01','Mahindra 575 Tractor','Tractor','Available','seed'),
('MC-02','Air-blast Sprayer 600 L','Sprayer','Available','seed'),
('MC-03','Crusher-Destemmer 5 T/h','Crusher-Destemmer','Available','seed'),
('MC-04','Pneumatic Press 2000 L','Press','Available','seed'),
('MC-05','Must Pump','Pump','Available','seed'),
('MC-06','Plate & Frame Filter','Filter','Available','seed'),
('MC-07','Bottle Rinser 12 head','Bottling Equipment','Available','seed'),
('MC-08','Vacuum Filler 12 valve','Bottling Equipment','Available','seed'),
('MC-09','Corker','Bottling Equipment','Available','seed'),
('MC-10','Self-adhesive Labeller','Bottling Equipment','Available','seed'),
('MC-11','Capsule Spinner','Bottling Equipment','Available','seed'),
('MC-12','Brush Cutter','Other','Under Repair','seed');

INSERT INTO dbo.Vehicles (RegNo, VehicleType, CapacityKg, Status, CreatedBy) VALUES
('MH15-AB-1234','Truck',7000,'Available','seed'),
('MH15-CD-5678','Pickup',1200,'Available','seed'),
('MH15-EF-9012','Tractor',3000,'Available','seed');

INSERT INTO dbo.Vendors (VendorName, ContactPerson, Phone, Email, GSTNo, Address, CreatedBy) VALUES
('Nashik Agro Chemicals','Sunil Pagar','9890011122','sales@nashikagro.example','27AAACN1111A1Z1','MIDC Satpur, Nashik','seed'),
('Vinotech Supplies Pvt Ltd','Neha Joshi','9890022233','orders@vinotech.example','27AAACV2222B1Z2','Bhosari, Pune','seed'),
('Shree Glass Works','Rakesh Shah','9890033344','info@shreeglass.example','24AAACS3333C1Z3','Vapi, Gujarat','seed'),
('Deccan Electricals','Imran Sheikh','9890044455','deccanelec@example.com','27AAACD4444D1Z4','Old Agra Road, Nashik','seed'),
('Patil Construction Materials','Ganesh Patil','9890055566','patilcm@example.com','27AAACP5555E1Z5','Dindori, Nashik','seed'),
('PrintPack Labels','Meera Iyer','9890066677','print@printpack.example','27AAACP6666F1Z6','Andheri East, Mumbai','seed');

/* ---------- Items (1-17) ---------- */
INSERT INTO dbo.Items (ItemCode, ItemName, Category, Unit, ReorderLevel, CreatedBy) VALUES
('WS-001','Cultured Wine Yeast (EC-1118)','Winery Supplies','Kg',5,'seed'),
('WS-002','Potassium Metabisulphite (KMS)','Winery Supplies','Kg',10,'seed'),
('WS-003','Bentonite','Winery Supplies','Kg',20,'seed'),
('WS-004','Tartaric Acid','Winery Supplies','Kg',10,'seed'),
('WS-005','Yeast Nutrient (DAP)','Winery Supplies','Kg',5,'seed'),
('PK-001','Glass Bottle 750 ml','Packaging & Labeling','Nos',2000,'seed'),
('PK-002','Natural Cork 44 mm','Packaging & Labeling','Nos',2000,'seed'),
('PK-003','Capsule / Foil','Packaging & Labeling','Nos',2000,'seed'),
('PK-004','Front & Back Label Set','Packaging & Labeling','Set',2000,'seed'),
('PK-005','Corrugated Case (12 btl)','Packaging & Labeling','Nos',200,'seed'),
('AG-001','Mancozeb 75% WP','Agrochemicals & Medicine','Kg',10,'seed'),
('AG-002','Sulphur 80% WDG','Agrochemicals & Medicine','Kg',10,'seed'),
('AG-003','Water Soluble Fertilizer 19:19:19','Agrochemicals & Medicine','Kg',25,'seed'),
('EL-001','LED Flood Light 50W','Lighting & Electrical','Nos',5,'seed'),
('EL-002','Copper Cable 2.5 sqmm','Lighting & Electrical','Metre',100,'seed'),
('CN-001','Cement OPC 53','Construction Materials','Bag',10,'seed'),
('CN-002','Vineyard Trellis Wire','Construction Materials','Kg',50,'seed');

/* ---------- Brix readings, season 2026 (target 22-25) ---------- */
INSERT INTO dbo.BrixReadings (ReadingDate, SeasonYear, SectionId, RowId, VarietyId, BrixValue, pHValue, TA_gL, RecordedById, CreatedBy) VALUES
('2026-02-12',2026,1,1,2,20.8,3.32,7.6,1,'seed'),
('2026-02-16',2026,1,1,2,22.4,3.41,7.0,1,'seed'),
('2026-02-18',2026,1,1,2,23.6,3.48,6.6,1,'seed'),
('2026-02-14',2026,1,3,1,21.9,3.38,6.9,1,'seed'),
('2026-02-17',2026,1,3,1,23.1,3.45,6.4,1,'seed'),
('2026-02-12',2026,2,4,4,21.2,3.20,8.1,1,'seed'),
('2026-02-15',2026,2,4,4,22.3,3.25,7.7,1,'seed'),
('2026-02-15',2026,2,5,4,22.6,3.27,7.5,1,'seed'),
('2026-02-19',2026,3,7,2,23.4,3.46,6.7,1,'seed'),
('2026-02-20',2026,1,2,5,21.5,3.35,7.4,1,'seed'),
('2026-02-26',2026,1,2,5,23.9,3.50,6.5,1,'seed'),
('2026-03-02',2026,1,2,5,24.4,3.55,6.2,1,'seed'),
('2026-03-01',2026,3,8,5,24.0,3.52,6.3,1,'seed'),
('2026-03-03',2026,2,6,3,24.1,3.58,6.0,1,'seed'),
('2026-03-06',2026,2,6,3,24.9,3.62,5.8,1,'seed'),
('2026-03-05',2026,3,9,3,23.8,3.57,6.1,1,'seed'),
('2026-03-07',2026,3,9,3,25.8,3.66,5.6,1,'seed');

/* ---------- Harvests (2025 for the bottled vintage, 2026 current season) ---------- */
INSERT INTO dbo.Harvests (HarvestDate, SeasonYear, HarvestWeek, SectionId, RowId, VarietyId, Method, StartTime, EndTime, QuantityKg, BrixAtHarvest, SupervisorId, Remarks, CreatedBy) VALUES
('2025-02-20',2025,'Feb - Week 3',1,1,2,'Hand','06:00','10:00',2500,23.2,1,NULL,'seed'),
('2025-02-21',2025,'Feb - Week 3',3,7,2,'Hand','06:00','09:30',2100,23.0,1,NULL,'seed'),
('2026-02-16',2026,'Feb - Week 3',2,4,4,'Hand','05:45','09:30',2700,22.3,1,'Early morning pick, fruit cool','seed'),
('2026-02-17',2026,'Feb - Week 3',2,5,4,'Hand','06:00','09:15',2300,22.6,1,NULL,'seed'),
('2026-02-18',2026,'Feb - Week 3',1,3,1,'Hand','06:00','09:00',3000,23.1,1,NULL,'seed'),
('2026-02-19',2026,'Feb - Week 3',1,1,2,'Hand','06:00','10:30',3400,23.6,1,NULL,'seed'),
('2026-02-20',2026,'Feb - Week 3',3,7,2,'Hand','06:00','10:00',2800,23.4,1,NULL,'seed'),
('2026-03-02',2026,'Mar - Week 1',3,8,5,'Hand','06:00','10:00',2600,24.0,1,NULL,'seed'),
('2026-03-03',2026,'Mar - Week 1',1,2,5,'Machine','06:30','09:00',2900,24.4,4,'Machine harvest trial','seed'),
('2026-03-08',2026,'Mar - Week 2',2,6,3,'Hand','06:00','10:15',2200,24.9,1,NULL,'seed'),
('2026-03-09',2026,'Mar - Week 2',3,9,3,'Hand','06:00','09:45',2000,23.8,1,NULL,'seed');

/* ---------- Field operations: drip / sprinkler / mulching / spraying ---------- */
INSERT INTO dbo.FieldOperations (OpDate, OperationType, SectionId, RowId, EmployeeId, StartTime, EndTime, ItemId, QuantityUsed, Remarks, CreatedBy) VALUES
('2026-10-14','Pruning',1,NULL,2,'07:00','13:00',NULL,NULL,'October fore-pruning S1','seed'),
('2026-10-15','Pruning',3,NULL,3,'07:00','13:30',NULL,NULL,'October fore-pruning S3','seed'),
('2026-10-18','Drip Irrigation',1,1,2,'06:00','08:00',NULL,NULL,'2 hrs drip','seed'),
('2026-10-18','Drip Irrigation',2,NULL,3,'06:00','08:30',NULL,NULL,'Full section','seed'),
('2026-10-19','Fertigation',3,NULL,2,'06:30','08:00',13,20,'19:19:19 via drip','seed'),
('2026-10-20','Sprinkler Irrigation',2,6,3,'17:00','18:00',NULL,NULL,'Cooling, dust removal','seed'),
('2026-10-21','Mulching',1,2,4,'07:30','12:00',NULL,NULL,'Straw mulch under vines','seed'),
('2026-10-22','Spraying',1,NULL,4,'06:00','09:00',11,6,'Downy mildew preventive spray','seed'),
('2026-10-23','Spraying',2,NULL,4,'06:00','08:45',12,5,'Powdery mildew control','seed');

/* ---------- Daily activity register ---------- */
INSERT INTO dbo.DailyActivities (ActivityDate, EmployeeId, SectionId, WorkDone, HoursWorked, CreatedBy) VALUES
('2026-10-22',1,NULL,'Inspected S1-S3 for disease after spray; planned irrigation schedule',8,'seed'),
('2026-10-22',2,1,'Tied canes on S1 R1-R2 after pruning',8,'seed'),
('2026-10-22',3,2,'Weeding along drip lines S2',7.5,'seed'),
('2026-10-22',4,1,'Spraying S1 with tractor-mounted sprayer',6,'seed'),
('2026-10-23',2,3,'Cane tying S3 R1',8,'seed'),
('2026-10-23',4,2,'Spraying S2, sprayer cleaned and returned',5,'seed');

/* ---------- Machinery allotment ---------- */
INSERT INTO dbo.MachineryAllotments (AllotDate, MachineId, EmployeeId, Purpose, IssueTime, ReturnTime, Status, CreatedBy) VALUES
('2026-10-22',1,4,'Spraying S1','05:45','09:15','Returned','seed'),
('2026-10-22',2,4,'Spraying S1','05:45','09:15','Returned','seed'),
('2026-10-23',2,4,'Spraying S2','05:45','09:00','Returned','seed'),
('2026-10-24',1,4,'Trolley work - mulch transport','07:00',NULL,'Allotted','seed'),
('2026-10-10',12,3,'Grass cutting','08:00','09:00','Under Repair','seed');

/* ---------- Attendance (last 3 days, relative to today) ---------- */
INSERT INTO dbo.Attendance (AttDate, EmployeeId, Status, InTime, OutTime, CreatedBy)
SELECT DATEADD(DAY, -d.n, CAST(GETDATE() AS DATE)), e.EmployeeId,
       CASE WHEN (e.EmployeeId + d.n) % 9 = 0 THEN 'Absent' WHEN (e.EmployeeId + d.n) % 11 = 0 THEN 'Half Day' ELSE 'Present' END,
       CASE WHEN (e.EmployeeId + d.n) % 9 = 0 THEN NULL ELSE CAST('08:00' AS TIME) END,
       CASE WHEN (e.EmployeeId + d.n) % 9 = 0 THEN NULL WHEN (e.EmployeeId + d.n) % 11 = 0 THEN CAST('12:30' AS TIME) ELSE CAST('17:00' AS TIME) END,
       'seed'
FROM dbo.Employees e
CROSS JOIN (VALUES (0),(1),(2)) d(n);

/* ---------- Batches (1-6) ---------- */
INSERT INTO dbo.Batches (BatchCode, SeasonYear, VarietyId, WineType, StartDate, Status, Notes, CreatedBy) VALUES
('B25-SHZ-01',2025,2,'Red','2025-02-21','Bottled','Vintage 2025 Shiraz','seed'),
('B26-SHZ-01',2026,2,'Red','2026-02-20','Aging','Part in French oak','seed'),
('B26-CHB-01',2026,4,'White','2026-02-17','Ready for Bottling','First lot bottled Sep 2026','seed'),
('B26-TEM-01',2026,1,'Red','2026-02-18','Aging','Concrete vat aging','seed'),
('B26-CAB-01',2026,5,'Red','2026-03-03','Aging','MLF done, part in American oak','seed'),
('B26-ZIN-01',2026,3,'Red','2026-03-09','Clarifying','Resting in F7','seed');

/* ---------- Crushing & pressing ---------- */
INSERT INTO dbo.CrushPress (CrushDate, BatchId, MustType, GrapesKg, JuiceLitres, MachineId, OperatorId, StartTime, EndTime, CreatedBy) VALUES
('2025-02-21',1,'Red - Must with skins & seeds',4600,3200,3,7,'11:00','14:00','seed'),
('2026-02-20',2,'Red - Must with skins & seeds',6200,4300,3,7,'11:00','15:30','seed'),
('2026-02-17',3,'White - Pressed clear juice',5000,3400,4,7,'10:00','14:00','seed'),
('2026-02-18',4,'Red - Must with skins & seeds',3000,2100,3,7,'10:00','12:30','seed'),
('2026-03-03',5,'Red - Must with skins & seeds',5500,3800,3,7,'10:30','14:00','seed'),
('2026-03-09',6,'Red - Must with skins & seeds',4200,2900,3,7,'10:30','13:30','seed');

/* ---------- Juice / must into fermenters ---------- */
INSERT INTO dbo.TankFillings (FillDateTime, SeasonYear, BatchId, VesselId, Source, VolumeLitres, FilledById, CreatedBy) VALUES
('2025-02-21 14:30',2025,1,8,'Juice / Must',3200,7,'seed'),
('2026-02-20 16:00',2026,2,5,'Juice / Must',4300,7,'seed'),
('2026-02-17 14:30',2026,3,4,'Juice / Must',3400,7,'seed'),
('2026-02-18 13:00',2026,4,3,'Juice / Must',2100,7,'seed'),
('2026-03-03 14:30',2026,5,6,'Juice / Must',3800,7,'seed'),
('2026-03-09 14:00',2026,6,7,'Juice / Must',2900,7,'seed');

/* ---------- Additives ---------- */
INSERT INTO dbo.Additives (AddDateTime, BatchId, VesselId, AdditiveName, Quantity, Unit, Purpose, ItemId, AddedById, CreatedBy) VALUES
('2025-02-21 15:00',1,8,'SO2 / KMS',150,'g','Antimicrobial at crush',2,5,'seed'),
('2025-02-22 09:00',1,8,'Cultured Yeast',640,'g','Inoculation 20 g/hL',1,7,'seed'),
('2026-02-20 17:00',2,5,'SO2 / KMS',200,'g','Antimicrobial at crush',2,5,'seed'),
('2026-02-21 09:00',2,5,'Cultured Yeast',860,'g','Inoculation 20 g/hL',1,7,'seed'),
('2026-02-21 09:30',2,5,'Yeast Nutrient',1300,'g','DAP nutrient',5,7,'seed'),
('2026-02-17 15:00',3,4,'SO2 / KMS',170,'g','Protect juice',2,5,'seed'),
('2026-02-17 16:00',3,4,'Pectic Enzyme',68,'g','Juice settling',NULL,5,'seed'),
('2026-02-18 09:00',3,4,'Cultured Yeast',680,'g','Inoculation',1,7,'seed'),
('2026-03-02 10:00',3,4,'Tartaric Acid',5,'Kg','Acid adjustment',4,5,'seed'),
('2026-02-19 09:00',4,3,'Cultured Yeast',420,'g','Inoculation',1,7,'seed'),
('2026-03-04 09:00',5,6,'Cultured Yeast',760,'g','Inoculation',1,7,'seed'),
('2026-03-10 09:00',6,7,'Cultured Yeast',580,'g','Inoculation',1,7,'seed'),
('2026-04-08 11:00',3,12,'Bentonite',15,'Kg','Protein fining',3,5,'seed'),
('2026-04-20 10:00',5,13,'Malolactic Bacteria',50,'g','MLF inoculation',NULL,5,'seed');

/* ---------- Fermentation logs (temperature control) ---------- */
INSERT INTO dbo.FermentationLogs (LogDateTime, BatchId, VesselId, TemperatureC, BrixValue, pHValue, RecordedById, Remarks, CreatedBy) VALUES
('2025-02-25 08:00',1,8,26.0,12.0,3.50,5,NULL,'seed'),
('2025-03-05 08:00',1,8,27.1,-0.8,3.55,5,'Dry','seed'),
('2026-02-22 08:00',2,5,24.5,18.2,3.48,5,NULL,'seed'),
('2026-02-25 08:00',2,5,26.8,10.1,3.50,5,NULL,'seed'),
('2026-03-01 08:00',2,5,27.5,2.0,3.52,5,NULL,'seed'),
('2026-03-04 08:00',2,5,29.2,-1.2,3.55,5,'Fermentation complete','seed'),
('2026-02-19 08:00',3,4,15.5,20.1,3.25,5,NULL,'seed'),
('2026-02-24 08:00',3,4,16.2,12.4,3.26,5,NULL,'seed'),
('2026-03-01 08:00',3,4,19.4,6.0,3.28,5,'Chiller adjusted','seed'),
('2026-03-06 08:00',3,4,14.8,-0.8,3.30,5,'Dry','seed'),
('2026-02-21 08:00',4,3,25.1,19.0,3.45,5,NULL,'seed'),
('2026-02-27 08:00',4,3,28.4,4.2,3.50,5,NULL,'seed'),
('2026-03-06 08:00',5,6,23.8,20.5,3.52,5,NULL,'seed'),
('2026-03-12 08:00',5,6,31.2,7.8,3.55,5,'Over temperature - cooled','seed'),
('2026-03-16 08:00',5,6,27.0,-0.5,3.58,5,'Dry','seed'),
('2026-03-12 08:30',6,7,24.0,21.0,3.58,5,NULL,'seed'),
('2026-03-20 08:30',6,7,26.5,0.2,3.62,5,NULL,'seed');

/* ---------- Pressing / racking / fining / filtering / barrel transfers ---------- */
INSERT INTO dbo.Transfers (TransferDate, BatchId, Operation, FromVesselId, ToVesselId, VolumeLitres, LossLitres, FiningAgent, DoneById, Remarks, CreatedBy) VALUES
('2025-03-10 10:00',1,'Pressing',8,15,3200,200,NULL,7,'Pressed off skins','seed'),
('2026-03-06 10:00',2,'Pressing',5,10,4300,250,NULL,7,'Pressed off skins','seed'),
('2026-03-08 10:00',3,'Racking',4,12,3400,120,NULL,7,'Off gross lees','seed'),
('2026-03-02 10:00',4,'Pressing',3,14,2100,150,NULL,7,'Into concrete vat','seed'),
('2026-03-18 10:00',5,'Pressing',6,13,3800,280,NULL,7,'Pressed off skins','seed'),
('2026-04-08 15:00',3,'Fining',12,12,3280,0,'Bentonite',5,'Protein fining in place','seed'),
('2026-04-25 10:00',3,'Filtering',12,12,3280,30,NULL,7,'Plate filtration','seed'),
('2026-05-02 09:00',2,'Transfer',10,18,225,0,NULL,7,'To barrel','seed'),
('2026-05-02 09:30',2,'Transfer',10,19,225,0,NULL,7,'To barrel','seed'),
('2026-05-02 10:00',2,'Transfer',10,20,225,0,NULL,7,'To barrel','seed'),
('2026-05-04 09:00',5,'Transfer',13,21,225,0,NULL,7,'To barrel','seed'),
('2026-05-04 09:30',5,'Transfer',13,22,225,0,NULL,7,'To barrel','seed');

/* ---------- Aging ---------- */
INSERT INTO dbo.AgingRecords (BatchId, VesselId, StartDate, EndDate, OakType, ToastLevel, FlavourNotes, Remarks, CreatedBy) VALUES
(1,15,'2025-03-10','2025-11-09','None','None','Fresh dark fruit','Stainless aging before bottling','seed'),
(2,10,'2026-03-06',NULL,'None','None','Black pepper, plum',NULL,'seed'),
(2,18,'2026-05-02',NULL,'French Oak','Medium Plus','Vanilla, clove, toast',NULL,'seed'),
(2,19,'2026-05-02',NULL,'French Oak','Medium Plus','Vanilla, clove, toast',NULL,'seed'),
(2,20,'2026-05-02',NULL,'French Oak','Medium Plus','Vanilla, clove, toast',NULL,'seed'),
(4,14,'2026-03-02',NULL,'None','None','Cherry, earthy',NULL,'seed'),
(5,13,'2026-03-18',NULL,'None','None','Cassis, firm tannin',NULL,'seed'),
(5,21,'2026-05-04',NULL,'American Oak','Medium','Coconut, sweet spice',NULL,'seed'),
(5,22,'2026-05-04',NULL,'American Oak','Medium','Coconut, sweet spice',NULL,'seed');

/* ---------- Lab tests ---------- */
INSERT INTO dbo.LabTests (TestDate, BatchId, VesselId, AlcoholPct, pHValue, TA_gL, VA_gL, FreeSO2, TotalSO2, ResidualSugar, Result, Instructions, TestedById, CreatedBy) VALUES
('2025-11-05',1,15,13.8,3.58,5.9,0.42,28,85,2.1,'Pass','Cleared for bottling. Adjust free SO2 to 30 mg/L at bottling.',6,'seed'),
('2026-03-07',3,4,12.4,3.30,6.8,0.30,18,60,3.0,'Hold','Rack off lees, add bentonite trial 1 g/L.',6,'seed'),
('2026-09-10',3,12,12.5,3.32,6.6,0.32,32,95,2.8,'Pass','Protein stable. Approved for bottling.',6,'seed'),
('2026-06-15',2,10,14.1,3.60,5.7,0.48,24,78,1.6,'Pass','Continue aging; top up monthly.',6,'seed'),
('2026-07-20',5,13,13.9,3.62,5.8,0.62,20,70,1.4,'Hold','VA rising - check topping and raise free SO2 to 28.',6,'seed'),
('2026-10-01',6,7,14.6,3.68,5.4,0.45,22,75,4.5,'Pass','Rack into V7 next week.',6,'seed');

/* ---------- Cellar master log ---------- */
INSERT INTO dbo.CellarLogs (LogDateTime, Activity, BatchId, VesselId, Details, DoneById, Status, CreatedBy) VALUES
('2026-10-20 09:00','Topping',2,18,'Topped B1-B3 with V1 wine, 1.5 L each',5,'Done','seed'),
('2026-10-21 10:00','Sampling',5,13,'Sample to lab for VA check',5,'Done','seed'),
('2026-10-22 11:00','Temperature Check',NULL,NULL,'Barrel room 16 C, humidity 72%',5,'Done','seed'),
('2026-10-23 09:30','Instruction',6,7,'Rack Zinfandel F7 to V7 on 28 Oct; clean F7 after',5,'Planned','seed'),
('2026-10-24 08:30','Cleaning',NULL,8,'CIP of F8 with caustic + citric rinse',7,'In Progress','seed');

/* ---------- Bottling runs (1-2) ---------- */
INSERT INTO dbo.BottlingRuns (RunCode, RunDate, BatchId, VesselId, StartTime, EndTime, VolumeUsedLitres, BottleSizeMl, BottlesFilled, BottlesRejected, ClosureType, SO2DoseMgL, NitrogenFlushed, StorageLocation, StoredDate, SupervisorId, Status, Remarks, CreatedBy) VALUES
('R25-001','2025-11-10',1,15,'08:00','17:30',3000,750,3985,15,'Natural Cork',25,1,'Cellar Room - Bay A','2025-11-11',8,'Completed','Vintage 2025 Shiraz','seed'),
('R26-001','2026-09-18',3,12,'08:30','16:00',1500,750,1990,10,'Natural Cork',30,1,'Cellar Room - Bay C','2026-09-19',8,'Completed','First Chenin Blanc lot','seed');

/* ---------- Bottling line - who did what, with timings (run R26-001) ---------- */
INSERT INTO dbo.BottlingStages (RunId, Stage, EmployeeId, MachineId, StageDate, StartTime, EndTime, BottlesProcessed, CreatedBy) VALUES
(2,'1. Depalletizing & Uncasing',9,NULL,'2026-09-18','08:30','15:30',2000,'seed'),
(2,'2. Bottle Rinsing / Cleaning',10,7,'2026-09-18','08:40','15:40',2000,'seed'),
(2,'3. Drying / Sparging',10,8,'2026-09-18','08:45','15:45',2000,'seed'),
(2,'4. Filling',9,8,'2026-09-18','08:50','15:50',2000,'seed'),
(2,'5. Sealing / Capping / Corking',9,9,'2026-09-18','08:55','15:55',1990,'seed'),
(2,'6. Capsule Application',10,11,'2026-09-18','09:00','16:00',1990,'seed'),
(2,'7. Labeling',10,10,'2026-09-18','09:05','16:00',1990,'seed'),
(2,'8. Case Packing & Palletizing',12,NULL,'2026-09-18','09:15','16:00',1990,'seed');

/* ---------- Excise labels ---------- */
INSERT INTO dbo.ExciseLabelReceipts (ReceivedDate, PermitNo, SeriesFrom, SeriesTo, QtyReceived, CreatedBy) VALUES
('2025-11-01','EXP/25/0912','MH25A000001','MH25A005000',5000,'seed'),
('2026-09-01','EXP/26/0418','MH26A000001','MH26A010000',10000,'seed');

INSERT INTO dbo.ExciseLabelUsage (UseDate, RunId, SeriesFrom, SeriesTo, QtyUsed, QtyDamaged, CreatedBy) VALUES
('2025-11-10',1,'MH25A000001','MH25A004000',3985,15,'seed'),
('2026-09-18',2,'MH26A000001','MH26A002000',1990,10,'seed');

/* ---------- Store: purchases & issues ---------- */
INSERT INTO dbo.Purchases (PurchaseDate, InvoiceNo, VendorId, ItemId, Quantity, UnitRate, ReceivedById, CreatedBy) VALUES
('2026-01-10','INV-AG-1101',1,11,50,420,11,'seed'),
('2026-01-10','INV-AG-1101',1,12,60,180,11,'seed'),
('2026-01-18','INV-AG-1130',1,13,200,140,11,'seed'),
('2026-02-05','VT/2026/045',2,1,20,3200,11,'seed'),
('2026-02-05','VT/2026/045',2,2,50,260,11,'seed'),
('2026-02-05','VT/2026/045',2,3,80,95,11,'seed'),
('2026-02-05','VT/2026/045',2,4,25,410,11,'seed'),
('2026-02-05','VT/2026/045',2,5,10,1450,11,'seed'),
('2026-04-02','DE-5521',4,14,12,1850,11,'seed'),
('2026-04-02','DE-5521',4,15,300,42,11,'seed'),
('2026-05-15','PCM-090',5,16,40,385,11,'seed'),
('2026-05-15','PCM-090',5,17,150,92,11,'seed'),
('2026-08-20','SGW-778',3,6,6000,18,11,'seed'),
('2026-08-20','VT/2026/210',2,7,6000,9.5,11,'seed'),
('2026-08-22','PPL-332',6,8,6000,2.2,11,'seed'),
('2026-08-22','PPL-332',6,9,6000,3.5,11,'seed'),
('2026-08-22','PPL-333',6,10,500,38,11,'seed');

INSERT INTO dbo.StockIssues (IssueDate, ItemId, Quantity, Department, IssuedToId, Purpose, CreatedBy) VALUES
('2026-01-20',11,12,'Vineyard',4,'Downy mildew spray S1, S2','seed'),
('2026-01-25',13,60,'Vineyard',1,'Fertigation all sections','seed'),
('2026-02-20',1,6,'Winery',7,'Inoculation of 2026 batches','seed'),
('2026-02-20',2,8,'Winery',5,'SO2 additions','seed'),
('2026-03-02',4,18,'Winery',5,'Acid adjustment','seed'),
('2026-04-05',14,4,'Admin',11,'Cellar room lighting','seed'),
('2026-04-08',3,15,'Cellar',5,'Fining Chenin Blanc','seed'),
('2026-05-20',16,25,'Admin',11,'Tank pad repair','seed'),
('2026-09-17',6,2010,'Bottling',8,'Run R26-001','seed'),
('2026-09-17',7,2010,'Bottling',8,'Run R26-001','seed'),
('2026-09-17',8,2010,'Bottling',8,'Run R26-001','seed'),
('2026-09-17',9,2010,'Bottling',8,'Run R26-001','seed'),
('2026-09-17',10,170,'Bottling',8,'Run R26-001','seed'),
('2026-10-22',11,6,'Vineyard',4,'Spray S1','seed'),
('2026-10-23',12,5,'Vineyard',4,'Spray S2','seed');

/* ---------- Dispatches (with approval workflow) ---------- */
INSERT INTO dbo.Dispatches (DispatchNo, DispatchDate, RunId, BottlesQty, CasesQty, RecipientName, RecipientAddress, RecipientLicenseNo, TransportPermitNo, VehicleId, DriverName, HandledById, ApprovalStatus, ApprovedBy, ApprovedAt, ApprovalRemarks, CreatedBy) VALUES
('D-0001','2025-11-25',1,600,50,'Mumbai Wine Distributors','Lower Parel, Mumbai','FL-I/2025/337','TP/25/1189',1,'Deepak Thorat',12,'Approved','management','2025-11-24 17:00','Approved','seed'),
('D-0002','2026-01-15',1,1200,100,'Pune Fine Spirits LLP','Koregaon Park, Pune','FL-I/2024/122','TP/26/0031',1,'Deepak Thorat',12,'Approved','management','2026-01-14 12:00','Approved','seed'),
('D-0003','2026-08-10',1,240,20,'Sunrise Traders','Nashik Road','FL-II/2026/551',NULL,2,'Deepak Thorat',12,'Rejected','management','2026-08-09 16:00','Licence copy missing','seed'),
('D-0004','2026-10-26',1,360,30,'Hotel Grand Vineyard','Gangapur Road, Nashik','FL-III/2026/078','TP/26/0912',2,'Deepak Thorat',12,'Pending',NULL,NULL,NULL,'seed'),
('D-0005','2026-10-27',2,480,40,'Goa Coastal Traders','Panaji, Goa','GOA-WS/2026/19','TP/26/0915',1,'Deepak Thorat',12,'Pending',NULL,NULL,NULL,'seed');

/* ---------- Vehicle logs ---------- */
INSERT INTO dbo.VehicleLogs (LogDate, VehicleId, Purpose, DriverId, OutTime, InTime, StartKm, EndKm, FuelLitres, Remarks, CreatedBy) VALUES
('2026-01-15',1,'Wine Dispatch',12,'05:00','21:30',48210,48632,52,'D-0002 to Pune','seed'),
('2026-03-08',3,'Grape Transport',4,'06:00','11:00',12040,12058,6,'S2 crates to crush pad','seed'),
('2026-10-22',3,'Farm Operations',4,'05:45','09:15',12510,12522,4,'Spraying S1','seed'),
('2026-10-23',2,'Store Purchase',12,'10:00','14:00',30115,30171,7,'Spares from Nashik','seed');

COMMIT TRAN;
PRINT 'Seed data loaded.';
SET NOEXEC OFF;
