using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Application roles. Admin can do everything.</summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Management = "Management";
    public const string CellarMaster = "CellarMaster";
    public const string Vineyard = "VineyardSupervisor";
    public const string Bottling = "BottlingSupervisor";
    public const string Store = "Storekeeper";
    public const string Dispatch = "DispatchOfficer";
    public const string Lab = "LabChemist";
    public const string Maintenance = "MaintenanceEngineer";
    public const string Viewer = "Viewer";

    public static readonly string[] All = { Admin, Management, CellarMaster, Vineyard, Bottling, Store, Dispatch, Lab, Maintenance, Viewer };
}

/// <summary>One column of a register: drives the grid, the form, validation and SQL.</summary>
public class FieldDef
{
    public string Name;
    public string Label;
    public string Type;          // text, textarea, int, decimal, date, datetime, time, bool, lookup, password
    public string Lookup;        // lk_* view for dropdowns
    public string DependsOn;     // parent field for cascading dropdowns (e.g. Row depends on Section)
    public string Hint;
    public string Default;       // today | now | year | literal
    public string[] Options;     // fixed dropdown values
    public bool Required;
    public bool Grid = true;     // shown as a grid column
    public bool ReadOnly;        // computed / system column: shown, never written
    public bool Badge;           // render as a coloured status badge
    public decimal? Min;
    public decimal? Max;
    public int ColSize = 4;      // bootstrap column width in the form (md and up)
    public string ShowField;     // show this field in the form only when ShowField has one of ShowValues
    public string[] ShowValues;

    public FieldDef(string name, string label, string type) { Name = name; Label = label; Type = type; }

    public FieldDef Req() { Required = true; return this; }
    public FieldDef Hide() { Grid = false; return this; }
    public FieldDef Ro() { ReadOnly = true; return this; }
    public FieldDef Opt(params string[] options) { Options = options; return this; }
    public FieldDef Range(double min, double max) { Min = (decimal)min; Max = (decimal)max; return this; }
    public FieldDef MinVal(double min) { Min = (decimal)min; return this; }
    public FieldDef Dep(string parent) { DependsOn = parent; return this; }
    public FieldDef Col(int size) { ColSize = size; return this; }
    public FieldDef Tip(string hint) { Hint = hint; return this; }
    public FieldDef Def(string value) { Default = value; return this; }
    public FieldDef Bdg() { Badge = true; return this; }
    public FieldDef When(string field, params string[] values) { ShowField = field; ShowValues = values; return this; }
}

/// <summary>A register (table or read-only view) exposed through the generic AJAX API.</summary>
public class EntityDef
{
    public string Name;
    public string Title;
    public string Module;
    public string Icon;
    public string Table;
    public string Key;
    public string DateField;
    public string Description;
    public List<FieldDef> Fields = new List<FieldDef>();
    public string[] WriteRoles = new string[0];
    public bool ReadOnly;
    public bool Approval;
    public bool AdminOnly;

    public FieldDef Field(string name)
    {
        return Fields.FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase));
    }
}

/// <summary>
/// Central catalogue of every register in the system. Adding a new register =
/// create its table in SQL + add one Add(...) call here. Grid, form, search,
/// paging, export and CRUD are then provided automatically.
/// </summary>
public static class Registry
{
    public static readonly List<EntityDef> List = new List<EntityDef>();
    public static readonly Dictionary<string, EntityDef> Map = new Dictionary<string, EntityDef>(StringComparer.OrdinalIgnoreCase);
    public static readonly HashSet<string> Lookups = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public static readonly string[] Modules =
    {
        "Vineyard", "Winery & Cellar", "Lab & Samples", "Temperature & Climate", "Bottling & Cellar Room",
        "Store & Inventory", "Dispatch & Vehicles", "Utilities", "Masters & Setup"
    };

    public static EntityDef Get(string name)
    {
        EntityDef e;
        return name != null && Map.TryGetValue(name, out e) ? e : null;
    }

    // ---------- field helpers ----------
    static FieldDef Txt(string n, string l) { return new FieldDef(n, l, "text"); }
    static FieldDef Area(string n, string l) { return new FieldDef(n, l, "textarea").Col(12).Hide(); }
    static FieldDef Int(string n, string l) { return new FieldDef(n, l, "int"); }
    static FieldDef Num(string n, string l) { return new FieldDef(n, l, "decimal"); }
    static FieldDef Dt(string n, string l) { return new FieldDef(n, l, "date"); }
    static FieldDef DtTm(string n, string l) { return new FieldDef(n, l, "datetime"); }
    static FieldDef Tm(string n, string l) { return new FieldDef(n, l, "time"); }
    static FieldDef Bool(string n, string l) { return new FieldDef(n, l, "bool"); }
    static FieldDef Pwd(string n, string l) { return new FieldDef(n, l, "password").Hide(); }
    static FieldDef Sel(string n, string l, params string[] o) { return new FieldDef(n, l, "text").Opt(o); }
    static FieldDef Lk(string n, string l, string lookup) { var f = new FieldDef(n, l, "lookup"); f.Lookup = lookup; return f; }
    static FieldDef Calc(string n, string l, string type) { return new FieldDef(n, l, type).Ro(); }
    static FieldDef Emp(string n, string l) { return Lk(n, l, "lk_Employees"); }

    static EntityDef Add(string module, string name, string title, string icon, string table, string key,
                         string dateField, string desc, string[] writeRoles, params FieldDef[] fields)
    {
        var e = new EntityDef
        {
            Module = module, Name = name, Title = title, Icon = icon, Table = table, Key = key,
            DateField = dateField, Description = desc, WriteRoles = writeRoles ?? new string[0]
        };
        e.Fields.AddRange(fields);
        List.Add(e);
        Map[name] = e;
        foreach (var f in fields) if (f.Lookup != null) Lookups.Add(f.Lookup);
        return e;
    }

    static EntityDef View(string module, string name, string title, string icon, string view, string key,
                          string dateField, string desc, params FieldDef[] fields)
    {
        var e = Add(module, name, title, icon, view, key, dateField, desc, null, fields);
        e.ReadOnly = true;
        foreach (var f in fields) f.ReadOnly = true;
        return e;
    }

    // ---------- option lists ----------
    static readonly string[] Departments = { "Vineyard", "Winery", "Cellar", "Lab", "Bottling", "Store", "Dispatch", "Maintenance", "Admin" };
    static readonly string[] HarvestWeeks = { "Feb - Week 3", "Feb - Week 4", "Mar - Week 1", "Mar - Week 2", "Other" };
    static readonly string[] FieldOps = { "Drip Irrigation", "Sprinkler Irrigation", "Mulching", "Pruning", "Spraying", "Fertigation", "Weeding", "Canopy Management", "Other" };
    static readonly string[] Categories = { "Winery Supplies", "Lighting & Electrical", "Construction Materials", "Packaging & Labeling", "Agrochemicals & Medicine" };
    static readonly string[] Units = { "Kg", "g", "Litre", "ml", "Nos", "Set", "Box", "Roll", "Bag", "Metre" };
    static readonly string[] Stages =
    {
        "1. Depalletizing & Uncasing", "2. Bottle Rinsing / Cleaning", "3. Drying / Sparging", "4. Filling",
        "5. Sealing / Capping / Corking", "6. Capsule Application", "7. Labeling", "8. Case Packing & Palletizing"
    };

    static Registry()
    {
        string[] wVine = { Roles.Management, Roles.Vineyard };
        string[] wCellar = { Roles.Management, Roles.CellarMaster };
        string[] wBottle = { Roles.Management, Roles.Bottling, Roles.CellarMaster };
        string[] wExcise = { Roles.Management, Roles.Bottling, Roles.Store };
        string[] wStore = { Roles.Management, Roles.Store };
        string[] wDisp = { Roles.Management, Roles.Dispatch };
        string[] wMaster = { Roles.Management };
        string[] wLab = { Roles.Management, Roles.CellarMaster, Roles.Lab };
        string[] wClimate = { Roles.Management, Roles.CellarMaster, Roles.Maintenance };
        string[] wUtil = { Roles.Management, Roles.Maintenance };

        // ================= VINEYARD =================
        Add("Vineyard", "BrixReadings", "Brix (Sugar) Readings", "bi-droplet-half", "BrixReadings", "ReadingId", "ReadingDate",
            "Daily sugar measurement per section / row before harvest. Harvest window is 22 - 25 °Brix.", wVine,
            Dt("ReadingDate", "Reading Date").Req().Def("today"),
            Int("SeasonYear", "Season").Req().Def("year").Range(2000, 2100),
            Lk("VarietyId", "Grape Variety", "lk_GrapeVarieties").Req(),
            Lk("SectionId", "Section", "lk_VineyardSections").Req(),
            Lk("RowId", "Row", "lk_VineyardRows").Dep("SectionId"),
            Num("BrixValue", "Brix (°Bx)").Req().Range(0, 35).Tip("Target 22 - 25"),
            Num("pHValue", "pH").Range(2, 5),
            Num("TA_gL", "TA (g/L)").Range(0, 20),
            Emp("RecordedById", "Recorded By"),
            Lk("SampleId", "Sample ID", "lk_Samples").Hide().Tip("Optional: the vine-row sample this reading was taken from"),
            Calc("HarvestStatus", "Harvest Status", "text").Bdg(),
            Area("Remarks", "Remarks"));

        Add("Vineyard", "Harvests", "Grape Harvest", "bi-basket", "Harvests", "HarvestId", "HarvestDate",
            "Section and row-wise harvest quantity (kg / ton). Harvest runs in the 3rd-4th week of February and 1st-2nd week of March.", wVine,
            Dt("HarvestDate", "Harvest Date").Req().Def("today"),
            Int("SeasonYear", "Season").Req().Def("year").Range(2000, 2100),
            Sel("HarvestWeek", "Harvest Week", HarvestWeeks),
            Lk("SectionId", "Section", "lk_VineyardSections").Req(),
            Lk("RowId", "Row", "lk_VineyardRows").Dep("SectionId"),
            Lk("VarietyId", "Grape Variety", "lk_GrapeVarieties").Req(),
            Sel("Method", "Method", "Hand", "Machine").Req().Def("Hand"),
            Tm("StartTime", "Start Time").Tip("Hand picking is best early morning"),
            Tm("EndTime", "End Time"),
            Num("QuantityKg", "Quantity (kg)").Req().Range(0.01, 1000000),
            Calc("QuantityTon", "Quantity (ton)", "decimal"),
            Num("BrixAtHarvest", "Brix at Harvest").Range(0, 35),
            Emp("SupervisorId", "Supervisor"),
            Area("Remarks", "Remarks"));

        Add("Vineyard", "FieldOperations", "Irrigation, Mulching & Field Ops", "bi-moisture", "FieldOperations", "OpId", "OpDate",
            "Drip irrigation, sprinkler, mulching, spraying, pruning - who did it and when.", wVine,
            Dt("OpDate", "Date").Req().Def("today"),
            Sel("OperationType", "Operation", FieldOps).Req(),
            Lk("SectionId", "Section", "lk_VineyardSections").Req(),
            Lk("RowId", "Row", "lk_VineyardRows").Dep("SectionId"),
            Emp("EmployeeId", "Done By").Req(),
            Tm("StartTime", "Start Time"),
            Tm("EndTime", "End Time"),
            Calc("DurationMin", "Duration (min)", "int"),
            Lk("ItemId", "Material / Chemical Used", "lk_Items").Hide(),
            Num("QuantityUsed", "Qty Used").MinVal(0),
            Area("Remarks", "Remarks"));

        Add("Vineyard", "DailyActivities", "Daily Activity Register", "bi-journal-text", "DailyActivities", "ActivityId", "ActivityDate",
            "Daily tasks per staff member: name and work done.", wVine,
            Dt("ActivityDate", "Date").Req().Def("today"),
            Emp("EmployeeId", "Staff Name").Req(),
            Lk("SectionId", "Section", "lk_VineyardSections"),
            Num("HoursWorked", "Hours").Range(0, 24),
            new FieldDef("WorkDone", "Work Done", "textarea").Col(12).Req(),
            Area("Remarks", "Remarks"));

        Add("Vineyard", "Attendance", "Attendance Register", "bi-person-check", "Attendance", "AttendanceId", "AttDate",
            "Daily attendance log for farm staff.", wVine,
            Dt("AttDate", "Date").Req().Def("today"),
            Emp("EmployeeId", "Employee").Req(),
            Sel("Status", "Status", "Present", "Absent", "Half Day", "Leave", "Weekly Off").Req().Def("Present").Bdg(),
            Tm("InTime", "In Time"),
            Tm("OutTime", "Out Time"),
            Txt("Remarks", "Remarks"));

        Add("Vineyard", "MachineryAllotments", "Machinery Allotment", "bi-truck-front", "MachineryAllotments", "AllotmentId", "AllotDate",
            "Machinery and equipment issued to each worker, with allotment status.", wVine,
            Dt("AllotDate", "Date").Req().Def("today"),
            Lk("MachineId", "Machine", "lk_Machinery").Req(),
            Emp("EmployeeId", "Worker").Req(),
            Txt("Purpose", "Purpose"),
            Tm("IssueTime", "Issue Time"),
            Tm("ReturnTime", "Return Time"),
            Sel("Status", "Status", "Allotted", "Returned", "Under Repair").Req().Def("Allotted").Bdg(),
            Area("Remarks", "Remarks"));

        View("Vineyard", "MedicineRoom", "Medicine Room Stock", "bi-capsule", "vw_MedicineRoom", "ItemId", null,
            "Agrochemicals / medicines stock. Receive via Purchases, issue via Stock Issues.",
            Txt("ItemCode", "Code"), Txt("ItemName", "Item"), Txt("Unit", "Unit"),
            Num("Purchased", "Received"), Num("Issued", "Issued"), Num("Balance", "Balance"),
            Num("ReorderLevel", "Reorder Level"), Txt("StockStatus", "Status").Bdg(), Dt("LastPurchase", "Last Purchase"));

        // ================= WINERY & CELLAR =================
        Add("Winery & Cellar", "Batches", "Wine Batches / Lots", "bi-collection", "Batches", "BatchId", "StartDate",
            "Each lot of wine from crush to bottle. Used to trace every operation.", wCellar,
            Txt("BatchCode", "Batch Code").Req().Tip("e.g. B26-SHZ-01"),
            Int("SeasonYear", "Season / Vintage").Req().Def("year").Range(2000, 2100),
            Lk("VarietyId", "Grape Variety", "lk_GrapeVarieties").Req(),
            Sel("WineType", "Wine Type", "Red", "White", "Rose", "Sparkling").Req(),
            Dt("StartDate", "Start Date").Req().Def("today"),
            Sel("Status", "Status", "Crushing", "Fermenting", "Pressed", "Aging", "Clarifying", "Ready for Bottling", "Bottled", "Closed").Req().Def("Crushing").Bdg(),
            Area("Notes", "Notes"));

        Add("Winery & Cellar", "CrushPress", "Crushing & Pressing", "bi-funnel", "CrushPress", "CrushId", "CrushDate",
            "Grapes crushed and juice extracted. Reds: whole must to fermenter. Whites: pressed, only clear juice moves on.", wCellar,
            Dt("CrushDate", "Date").Req().Def("today"),
            Lk("BatchId", "Batch", "lk_Batches").Req(),
            Sel("MustType", "Must / Juice", "Red - Must with skins & seeds", "White - Pressed clear juice").Req(),
            Num("GrapesKg", "Grapes (kg)").Req().Range(0.01, 1000000),
            Num("JuiceLitres", "Juice / Must (L)").Req().Range(0, 1000000),
            Calc("YieldLPerTon", "Yield (L/ton)", "decimal"),
            Lk("MachineId", "Machine", "lk_Machinery"),
            Emp("OperatorId", "Operator"),
            Tm("StartTime", "Start Time").Hide(),
            Tm("EndTime", "End Time").Hide(),
            Area("Remarks", "Remarks"));

        Add("Winery & Cellar", "TankFillings", "Fermenter Filling", "bi-box-arrow-in-down", "TankFillings", "FillId", "FillDateTime",
            "Juice / must added to tanks: date, time, quantity and season. Capacity is checked on save.", wCellar,
            DtTm("FillDateTime", "Date & Time").Req().Def("now"),
            Int("SeasonYear", "Season").Req().Def("year").Range(2000, 2100),
            Lk("BatchId", "Batch", "lk_Batches").Req(),
            Lk("VesselId", "Tank", "lk_Vessels").Req(),
            Sel("Source", "Source", "Juice / Must", "Pressed Wine", "Blend", "Top-up").Req().Def("Juice / Must"),
            Num("VolumeLitres", "Volume (L)").Req().Range(0.01, 1000000),
            Emp("FilledById", "Filled By"),
            Area("Remarks", "Remarks"));

        Add("Winery & Cellar", "Additives", "Additives & Chemicals", "bi-eyedropper", "Additives", "AdditiveId", "AddDateTime",
            "Yeast, SO2, nutrients, acids, fining agents added to tanks.", wCellar,
            DtTm("AddDateTime", "Date & Time").Req().Def("now"),
            Lk("BatchId", "Batch", "lk_Batches").Req(),
            Lk("VesselId", "Tank / Vessel", "lk_Vessels"),
            Sel("AdditiveName", "Additive", "Cultured Yeast", "Yeast Nutrient", "SO2 / KMS", "Tartaric Acid", "Pectic Enzyme",
                "Bentonite", "Egg White", "Tannin", "Malolactic Bacteria", "Other").Req(),
            Num("Quantity", "Quantity").Req().Range(0.001, 1000000),
            Sel("Unit", "Unit", "g", "Kg", "ml", "Litre", "mg/L").Req().Def("g"),
            Txt("Purpose", "Purpose"),
            Lk("ItemId", "Store Item", "lk_Items").Hide(),
            Emp("AddedById", "Added By"));

        Add("Winery & Cellar", "FermentationLogs", "Fermentation Monitoring", "bi-thermometer-half", "FermentationLogs", "LogId", "LogDateTime",
            "Temperature and sugar drop. Reds 22-30 °C, whites 12-18 °C - out-of-range readings are flagged.", wCellar,
            DtTm("LogDateTime", "Date & Time").Req().Def("now"),
            Lk("BatchId", "Batch", "lk_Batches").Req(),
            Lk("VesselId", "Tank", "lk_Vessels"),
            Num("TemperatureC", "Temp (°C)").Req().Range(-5, 45),
            Num("BrixValue", "Brix").Range(-5, 35),
            Num("SpecificGravity", "SG").Range(0.9, 1.2).Hide(),
            Num("pHValue", "pH").Range(2, 5),
            Calc("TempStatus", "Temp Status", "text").Bdg(),
            Emp("RecordedById", "Recorded By"),
            Area("Remarks", "Remarks"));

        Add("Winery & Cellar", "Transfers", "Pressing, Racking & Filtering", "bi-arrow-left-right", "Transfers", "TransferId", "TransferDate",
            "Wine moved between vessels (pressing, racking off lees, barrel filling) or treated in place (fining, filtering). Live tank volumes update automatically.", wCellar,
            DtTm("TransferDate", "Date & Time").Req().Def("now"),
            Lk("BatchId", "Batch", "lk_Batches").Req(),
            Sel("Operation", "Operation", "Pressing", "Racking", "Fining", "Filtering", "Transfer", "Blending").Req(),
            Lk("FromVesselId", "From Vessel", "lk_Vessels").Req(),
            Lk("ToVesselId", "To Vessel", "lk_Vessels").Req().Tip("Same vessel for in-place fining / filtering"),
            Num("VolumeLitres", "Volume (L)").Req().Range(0.01, 1000000),
            Num("LossLitres", "Loss / Lees (L)").Range(0, 1000000),
            Txt("FiningAgent", "Fining Agent"),
            Emp("DoneById", "Done By"),
            Area("Remarks", "Remarks"));

        Add("Winery & Cellar", "AgingRecords", "Aging (Tank / Vat / Oak)", "bi-hourglass-split", "AgingRecords", "AgingId", "StartDate",
            "Aging in stainless steel, concrete or oak, with oak type, toast and flavour notes.", wCellar,
            Lk("BatchId", "Batch", "lk_Batches").Req(),
            Lk("VesselId", "Vessel", "lk_Vessels").Req(),
            Dt("StartDate", "Start Date").Req().Def("today"),
            Dt("EndDate", "End Date"),
            Calc("AgingDays", "Days Aged", "int"),
            Sel("OakType", "Oak Type", "None", "French Oak", "American Oak", "Hungarian Oak"),
            Sel("ToastLevel", "Toast Level", "None", "Light", "Medium", "Medium Plus", "Heavy"),
            Txt("FlavourNotes", "Flavour Notes").Col(8),
            Area("Remarks", "Remarks"));

        Add("Winery & Cellar", "CellarLogs", "Cellar Master Logbook", "bi-journal-bookmark", "CellarLogs", "CellarLogId", "LogDateTime",
            "Digital logbook of the cellar master's activities and instructions.", wCellar,
            DtTm("LogDateTime", "Date & Time").Req().Def("now"),
            Sel("Activity", "Activity", "Pump Over", "Punch Down", "Temperature Check", "Topping", "Racking", "Cleaning", "Sampling", "Instruction", "Other").Req(),
            Lk("BatchId", "Batch", "lk_Batches"),
            Lk("VesselId", "Vessel", "lk_Vessels"),
            Emp("DoneById", "Done By"),
            Sel("Status", "Status", "Planned", "In Progress", "Done").Req().Def("Done").Bdg(),
            new FieldDef("Details", "Details", "textarea").Col(12).Req());

        View("Winery & Cellar", "VesselStatus", "Tank & Barrel Status", "bi-database", "vw_VesselStatus", "VesselId", null,
            "Live quantity in every fermenter, storage tank (V0-V8) and barrel, including empty ones.",
            Txt("VesselCode", "Vessel"), Txt("VesselType", "Type"), Txt("Material", "Material"),
            Num("CapacityLitres", "Capacity (L)"), Num("CurrentLitres", "Current (L)"), Num("FreeLitres", "Free (L)"),
            Num("FillPct", "Fill %"), Txt("CurrentBatch", "Batch"), Txt("CurrentVariety", "Variety"), Txt("CurrentWineType", "Wine"),
            Txt("Status", "Status").Bdg(), Txt("Location", "Location"));

        // ================= LAB & SAMPLES =================
        Add("Lab & Samples", "Samples", "Sample Register", "bi-eyedropper", "Samples", "SampleId", "SampledAt",
            "Every sample taken for testing: where it came from (vine row, tank, barrel or bottle), who took it and when. All lab tests are linked to a sample ID.", wLab,
            Txt("SampleCode", "Sample ID").Tip("Leave blank to number automatically (SMP-year-0001)"),
            DtTm("SampledAt", "Sampled At").Req().Def("now"),
            Sel("SourceType", "Source", "Vine Row", "Tank", "Barrel", "Bottle").Req().Def("Tank"),
            Calc("SourceRef", "Taken From", "text"),
            Lk("SectionId", "Section", "lk_VineyardSections").Hide().When("SourceType", "Vine Row"),
            Lk("RowId", "Row", "lk_VineyardRows").Dep("SectionId").Hide().When("SourceType", "Vine Row"),
            Lk("VesselId", "Tank / Barrel", "lk_SampleVessels").Dep("SourceType").Hide().When("SourceType", "Tank", "Barrel"),
            Lk("RunId", "Bottling Run", "lk_BottlingRuns").Hide().When("SourceType", "Bottle"),
            Lk("BatchId", "Batch", "lk_Batches").Tip("Filled automatically from the tank, barrel or run if left blank"),
            Emp("SampledById", "Sampled By").Req(),
            Txt("Purpose", "Purpose"),
            Num("QuantityMl", "Quantity (ml)").Range(0, 100000).Hide(),
            Area("Remarks", "Remarks"));

        Add("Lab & Samples", "LabTests", "Lab Tests & Instructions", "bi-clipboard2-pulse", "LabTests", "TestId", "TestDate",
            "Alcohol, pH, acidity, SO2, residual sugar and the lab's instructions. Every test is recorded against a sample ID.", wLab,
            Lk("SampleId", "Sample ID", "lk_Samples").Req().Col(8),
            Dt("TestDate", "Test Date").Req().Def("today"),
            Lk("BatchId", "Batch", "lk_Batches").Tip("Taken from the sample if left blank"),
            Lk("VesselId", "Vessel", "lk_Vessels").Tip("Taken from the sample if left blank"),
            Num("AlcoholPct", "Alcohol %").Range(0, 25),
            Num("pHValue", "pH").Range(2, 5),
            Num("TA_gL", "TA g/L").Range(0, 20),
            Num("VA_gL", "VA g/L").Range(0, 5),
            Num("FreeSO2", "Free SO2").Range(0, 200),
            Num("TotalSO2", "Total SO2").Range(0, 400),
            Num("ResidualSugar", "RS g/L").Range(0, 300).Hide(),
            Sel("Result", "Result", "Pass", "Hold", "Fail").Req().Def("Pass").Bdg(),
            Emp("TestedById", "Tested By"),
            new FieldDef("Instructions", "Instructions", "textarea").Col(12));

        Add("Lab & Samples", "ReagentLots", "Reagents & Chemicals (Lots)", "bi-prescription2", "ReagentLots", "LotId", "ReceivedDate",
            "Each lot of lab reagent or chemical received, with its expiry date. Optional in-use shelf life after opening shortens the expiry.", wLab,
            Txt("ReagentName", "Reagent / Chemical").Req().Col(8),
            Txt("Grade", "Grade"),
            Txt("LotNo", "Lot / Batch No.").Req(),
            Lk("VendorId", "Supplier", "lk_Vendors").Hide(),
            Dt("ReceivedDate", "Received On").Req().Def("today"),
            Dt("ExpiryDate", "Expiry Date").Req(),
            Dt("OpenedDate", "Opened On"),
            Int("ShelfLifeAfterOpeningDays", "Use Within (days after opening)").Range(1, 3650).Hide(),
            Calc("EffectiveExpiry", "Use By", "date"),
            Num("QtyReceived", "Quantity").Req().Range(0.001, 100000000),
            Sel("Unit", "Unit", "ml", "Litre", "g", "Kg", "Nos", "tests").Req().Def("ml"),
            Txt("StorageLocation", "Storage Location").Hide(),
            Area("Remarks", "Remarks"));

        Add("Lab & Samples", "ReagentUsage", "Reagent Usage", "bi-droplet", "ReagentUsage", "UsageId", "UseDate",
            "Reagent taken from a lot, optionally against a lab test. Expired lots and more than the balance are refused.", wLab,
            Dt("UseDate", "Date").Req().Def("today"),
            Lk("LotId", "Reagent Lot", "lk_ReagentLots").Req().Col(8),
            Num("Quantity", "Quantity").Req().Range(0.001, 100000000),
            Lk("TestId", "Lab Test", "lk_LabTests").Col(8),
            Txt("Purpose", "Purpose"),
            Emp("UsedById", "Used By"),
            Area("Remarks", "Remarks"));

        View("Lab & Samples", "ReagentStock", "Reagent Stock & Expiry", "bi-hourglass-bottom", "vw_ReagentStock", "LotId", "ReceivedDate",
            "Balance and expiry of every reagent lot. Expiring Soon = use by date within 30 days.",
            Txt("ReagentName", "Reagent"), Txt("LotNo", "Lot"), Txt("Unit", "Unit"),
            Num("QtyReceived", "Received"), Num("Used", "Used"), Num("Balance", "Balance"),
            Dt("EffectiveExpiry", "Use By"), Int("DaysToExpiry", "Days Left"), Txt("ExpiryStatus", "Status").Bdg(),
            Dt("OpenedDate", "Opened"), Txt("StorageLocation", "Location"), Txt("Vendor", "Supplier"));

        // ================= TEMPERATURE & CLIMATE =================
        Add("Temperature & Climate", "TankTempLogs", "Tank Temperature Log", "bi-thermometer-snow", "TankTempLogs", "TempLogId", "LogDateTime",
            "Daily setpoint vs actual temperature with chiller and jacket status, for every vessel, all year. OK within 1 C of setpoint, Watch within 2 C, Alarm beyond.", wClimate,
            DtTm("LogDateTime", "Date & Time").Req().Def("now"),
            Lk("VesselId", "Vessel", "lk_Vessels").Req(),
            Num("SetpointC", "Setpoint (°C)").Req().Range(-10, 40),
            Num("ActualC", "Actual (°C)").Req().Range(-10, 45),
            Calc("DeviationC", "Deviation (°C)", "decimal"),
            Sel("ChillerStatus", "Chiller", "Running", "Standby", "Off", "Fault", "Not Fitted").Req().Def("Running"),
            Sel("JacketStatus", "Jacket", "Cooling", "Heating", "Idle", "Off", "Fault", "Not Fitted").Req().Def("Cooling"),
            Calc("TempStatus", "Status", "text").Bdg(),
            Emp("RecordedById", "Recorded By"),
            Area("Remarks", "Remarks"));

        View("Temperature & Climate", "TankTempToday", "Tank Temperatures Today", "bi-thermometer-half", "vw_TankTempToday", "VesselId", null,
            "Every vessel with its latest reading today. Not logged = no reading yet today.",
            Txt("VesselCode", "Vessel"), Txt("VesselType", "Type"), Txt("TodayStatus", "Status").Bdg(),
            DtTm("LastReadingAt", "Last Reading"), Num("SetpointC", "Setpoint (°C)"), Num("ActualC", "Actual (°C)"),
            Num("DeviationC", "Deviation"), Txt("ChillerStatus", "Chiller"), Txt("JacketStatus", "Jacket"), Int("ReadingsToday", "Readings Today"));

        Add("Temperature & Climate", "ClimateLogs", "Area Climate Log", "bi-cloud-sun", "ClimateLogs", "ClimateLogId", "LogDateTime",
            "Daily temperature and humidity for the winery interior, outside, cellar, barrel room and bottle cellar. Barrel room target 70-80 % RH.", wClimate,
            DtTm("LogDateTime", "Date & Time").Req().Def("now"),
            Lk("AreaId", "Area", "lk_ClimateAreas").Req(),
            Num("TemperatureC", "Temperature (°C)").Req().Range(-20, 60),
            Num("HumidityPct", "Humidity (% RH)").Req().Range(0, 100),
            Calc("ClimateStatus", "Status", "text").Bdg(),
            Txt("Instrument", "Instrument").Hide(),
            Emp("RecordedById", "Recorded By"),
            Area("Remarks", "Remarks"));

        View("Temperature & Climate", "ClimateToday", "Climate Today", "bi-moisture", "vw_ClimateToday", "AreaId", null,
            "Each area's latest reading today against its targets. Not logged = no reading yet today.",
            Txt("AreaName", "Area"), Txt("TodayStatus", "Status").Bdg(), DtTm("LastReadingAt", "Last Reading"),
            Num("TemperatureC", "Temp (°C)"), Num("HumidityPct", "RH (%)"), Txt("TempTarget", "Temp Target"), Txt("RHTarget", "RH Target"),
            Int("ReadingsToday", "Readings Today"));

        Add("Temperature & Climate", "ClimateAreas", "Climate Areas & Targets", "bi-bullseye", "ClimateAreas", "AreaId", null,
            "Areas that are monitored, with optional temperature and humidity limits. Leave a limit blank for no target.", new[] { Roles.Management, Roles.CellarMaster },
            Txt("AreaName", "Area").Req(),
            Num("TempMinC", "Temp Min (°C)").Range(-20, 60),
            Num("TempMaxC", "Temp Max (°C)").Range(-20, 60),
            Num("RHMinPct", "RH Min (%)").Range(0, 100),
            Num("RHMaxPct", "RH Max (%)").Range(0, 100),
            Area("Notes", "Notes"));

        // ================= BOTTLING & CELLAR ROOM =================
        Add("Bottling & Cellar Room", "BottlingRuns", "Bottling Runs", "bi-cup-straw", "BottlingRuns", "RunId", "RunDate",
            "Each bottling run: source tank, SO2 dose, nitrogen flush, closures, bottles filled and where they are stored.", wBottle,
            Txt("RunCode", "Run Code").Req().Tip("e.g. R26-002"),
            Dt("RunDate", "Run Date").Req().Def("today"),
            Lk("BatchId", "Batch", "lk_Batches").Req(),
            Lk("VesselId", "Source Tank", "lk_Vessels").Req(),
            Tm("StartTime", "Start").Hide(),
            Tm("EndTime", "End").Hide(),
            Num("VolumeUsedLitres", "Wine Used (L)").Req().Range(0.01, 1000000),
            Int("BottleSizeMl", "Bottle (ml)").Opt("187", "375", "750", "1500").Req().Def("750"),
            Int("BottlesFilled", "Bottles Filled").Req().Range(0, 10000000),
            Int("BottlesRejected", "Rejected").Range(0, 10000000),
            Sel("ClosureType", "Closure", "Natural Cork", "Synthetic Cork", "Screw Cap", "Crown Cap").Req().Def("Natural Cork"),
            Num("SO2DoseMgL", "SO2 Dose (mg/L)").Range(0, 200).Hide(),
            Bool("NitrogenFlushed", "Nitrogen Flushed").Def("true").Hide(),
            Txt("StorageLocation", "Storage Location").Hide(),
            Dt("StoredDate", "Stored On").Hide(),
            Emp("SupervisorId", "Supervisor").Hide(),
            Sel("Status", "Status", "Planned", "Running", "Completed").Req().Def("Completed").Bdg(),
            Area("Remarks", "Remarks"));

        Add("Bottling & Cellar Room", "BottlingStages", "Bottling Line Work Log", "bi-diagram-3", "BottlingStages", "StageId", "StageDate",
            "Who did what on the bottling line, stage by stage (depalletizing to palletizing), with timings.", wBottle,
            Lk("RunId", "Bottling Run", "lk_BottlingRuns").Req(),
            Sel("Stage", "Stage", Stages).Req(),
            Dt("StageDate", "Date").Req().Def("today"),
            Emp("EmployeeId", "Operator").Req(),
            Lk("MachineId", "Machine", "lk_Machinery"),
            Tm("StartTime", "Start"),
            Tm("EndTime", "End"),
            Int("BottlesProcessed", "Bottles").Range(0, 10000000),
            Area("Remarks", "Remarks"));

        Add("Bottling & Cellar Room", "ExciseLabelReceipts", "Excise Labels - Receipts", "bi-upc-scan", "ExciseLabelReceipts", "ReceiptId", "ReceivedDate",
            "Excise label stock received against permits, with serial ranges.", wExcise,
            Dt("ReceivedDate", "Received On").Req().Def("today"),
            Txt("PermitNo", "Permit No."),
            Txt("SeriesFrom", "Series From"),
            Txt("SeriesTo", "Series To"),
            Int("QtyReceived", "Quantity").Req().Range(1, 100000000),
            Area("Remarks", "Remarks"));

        Add("Bottling & Cellar Room", "ExciseLabelUsage", "Excise Labels - Usage", "bi-upc", "ExciseLabelUsage", "UsageId", "UseDate",
            "Excise labels applied per bottling run - links each bottle serial to its run.", wExcise,
            Dt("UseDate", "Date").Req().Def("today"),
            Lk("RunId", "Bottling Run", "lk_BottlingRuns").Req(),
            Txt("SeriesFrom", "Series From"),
            Txt("SeriesTo", "Series To"),
            Int("QtyUsed", "Used").Req().Range(0, 100000000),
            Int("QtyDamaged", "Damaged").Range(0, 100000000),
            Area("Remarks", "Remarks"));

        View("Bottling & Cellar Room", "FinishedStock", "Cellar Room Bottle Stock", "bi-boxes", "vw_FinishedStock", "RunId", "RunDate",
            "Bottle count in the cellar room per run, with bottle aging in years. Reserved = pending dispatch approval.",
            Txt("RunCode", "Run"), Dt("RunDate", "Bottled On"), Txt("BatchCode", "Batch"), Txt("Variety", "Variety"),
            Int("Vintage", "Vintage"), Int("BottleSizeMl", "Size (ml)"), Int("BottlesFilled", "Bottled"),
            Int("Dispatched", "Dispatched"), Int("Reserved", "Reserved"), Int("Available", "Available"),
            Txt("StorageLocation", "Location"), Num("AgingYears", "Bottle Age (yrs)"));

        View("Bottling & Cellar Room", "ExciseStock", "Excise Label Balance", "bi-clipboard-data", "vw_ExciseStock", "StockId", null,
            "Excise labels received, used, damaged and in hand.",
            Int("Received", "Received"), Int("Used", "Used"), Int("Damaged", "Damaged"), Int("Balance", "Balance"));

        // ================= STORE & INVENTORY =================
        Add("Store & Inventory", "Purchases", "Purchases (Inward)", "bi-cart-plus", "Purchases", "PurchaseId", "PurchaseDate",
            "Vendor, purchase date, item and quantity received.", wStore,
            Dt("PurchaseDate", "Purchase Date").Req().Def("today"),
            Txt("InvoiceNo", "Invoice No."),
            Lk("VendorId", "Vendor", "lk_Vendors").Req(),
            Lk("ItemId", "Item", "lk_Items").Req(),
            Num("Quantity", "Quantity").Req().Range(0.01, 100000000),
            Num("UnitRate", "Rate (Rs.)").Range(0, 100000000),
            Calc("Amount", "Amount (Rs.)", "decimal"),
            Emp("ReceivedById", "Received By").Hide(),
            Area("Remarks", "Remarks"));

        Add("Store & Inventory", "StockIssues", "Stock Issues (Outward)", "bi-box-arrow-up-right", "StockIssues", "IssueId", "IssueDate",
            "Items issued to departments / staff. Balance is checked before issue.", wStore,
            Dt("IssueDate", "Issue Date").Req().Def("today"),
            Lk("ItemId", "Item", "lk_Items").Req(),
            Num("Quantity", "Quantity").Req().Range(0.01, 100000000),
            Sel("Department", "Department", Departments),
            Emp("IssuedToId", "Issued To"),
            Txt("Purpose", "Purpose"),
            Area("Remarks", "Remarks"));

        View("Store & Inventory", "StockSummary", "Stock Summary", "bi-clipboard-check", "vw_StockSummary", "ItemId", null,
            "Issued vs remaining inventory, by category: winery supplies, lighting & electrical, construction, packaging & labeling, agrochemicals.",
            Txt("ItemCode", "Code"), Txt("ItemName", "Item"), Txt("Category", "Category"), Txt("Unit", "Unit"),
            Num("Purchased", "Received"), Num("Issued", "Issued"), Num("Balance", "Balance"),
            Num("ReorderLevel", "Reorder Lvl"), Txt("StockStatus", "Status").Bdg(), Dt("LastPurchase", "Last Purchase"));

        Add("Store & Inventory", "Items", "Item Master", "bi-tags", "Items", "ItemId", null,
            "Inventory items in separate categories.", wStore,
            Txt("ItemCode", "Item Code").Req(),
            Txt("ItemName", "Item Name").Req().Col(8),
            Sel("Category", "Category", Categories).Req(),
            Sel("Unit", "Unit", Units).Req(),
            Num("ReorderLevel", "Reorder Level").Range(0, 100000000));

        Add("Store & Inventory", "Vendors", "Vendors", "bi-shop", "Vendors", "VendorId", null,
            "Supplier details.", wStore,
            Txt("VendorName", "Vendor Name").Req().Col(8),
            Txt("ContactPerson", "Contact Person"),
            Txt("Phone", "Phone"),
            Txt("Email", "Email"),
            Txt("GSTNo", "GST No."),
            Area("Address", "Address"));

        // ================= DISPATCH & VEHICLES =================
        var disp = Add("Dispatch & Vehicles", "Dispatches", "Wine Dispatch", "bi-send-check", "Dispatches", "DispatchId", "DispatchDate",
            "Wine dispatched, recipient and handler. Every dispatch must be approved by Management before it leaves.", wDisp,
            Txt("DispatchNo", "Dispatch No.").Req(),
            Dt("DispatchDate", "Dispatch Date").Req().Def("today"),
            Lk("RunId", "Bottling Run (stock)", "lk_BottlingRuns").Req(),
            Int("BottlesQty", "Bottles").Req().Range(1, 10000000),
            Int("CasesQty", "Cases").Range(0, 10000000),
            Txt("RecipientName", "Recipient").Req(),
            Txt("RecipientLicenseNo", "Recipient Licence No.").Hide(),
            Txt("TransportPermitNo", "Transport Permit No.").Hide(),
            Lk("VehicleId", "Vehicle", "lk_Vehicles"),
            Txt("DriverName", "Driver").Hide(),
            Emp("HandledById", "Handled By"),
            new FieldDef("RecipientAddress", "Recipient Address", "textarea").Col(12).Hide(),
            Calc("ApprovalStatus", "Approval", "text").Bdg(),
            Calc("ApprovedBy", "Approved By", "text"),
            Calc("ApprovedAt", "Approved At", "datetime").Hide(),
            Calc("ApprovalRemarks", "Approval Remarks", "text").Hide(),
            Area("Remarks", "Remarks"));
        disp.Approval = true;

        Add("Dispatch & Vehicles", "VehicleLogs", "Vehicle Logs", "bi-speedometer", "VehicleLogs", "VehicleLogId", "LogDate",
            "Vehicle usage and allocation for farm and transport operations.", wDisp.Concat(new[] { Roles.Vineyard }).ToArray(),
            Dt("LogDate", "Date").Req().Def("today"),
            Lk("VehicleId", "Vehicle", "lk_Vehicles").Req(),
            Sel("Purpose", "Purpose", "Farm Operations", "Grape Transport", "Wine Dispatch", "Store Purchase", "Other").Req(),
            Emp("DriverId", "Driver / Operator"),
            Tm("OutTime", "Out Time"),
            Tm("InTime", "In Time"),
            Num("StartKm", "Start Km").Range(0, 10000000),
            Num("EndKm", "End Km").Range(0, 10000000),
            Calc("DistanceKm", "Distance (km)", "decimal"),
            Num("FuelLitres", "Fuel (L)").Range(0, 10000),
            Area("Remarks", "Remarks"));

        Add("Dispatch & Vehicles", "Vehicles", "Vehicle Master", "bi-truck", "Vehicles", "VehicleId", null,
            "Farm and transport vehicles.", wDisp,
            Txt("RegNo", "Registration No.").Req(),
            Sel("VehicleType", "Type", "Truck", "Tempo", "Pickup", "Tractor", "Car", "Other"),
            Num("CapacityKg", "Capacity (kg)").Range(0, 100000),
            Sel("Status", "Status", "Available", "In Use", "Under Repair", "Retired").Req().Def("Available").Bdg(),
            Area("Notes", "Notes"));

        // ================= UTILITIES =================
        Add("Utilities", "MeterReadings", "Electricity Meter Readings", "bi-lightning-charge", "MeterReadings", "ReadingId", "ReadingDate",
            "Main and sub-meter readings (chiller / glycol plant, bottling line, cellar AC, lab). Units consumed are worked out from the previous reading.", wUtil,
            Dt("ReadingDate", "Reading Date").Req().Def("today"),
            Lk("MeterId", "Meter", "lk_Meters").Req(),
            Num("ReadingKwh", "Meter Reading (kWh)").Req().Range(0, 1000000000),
            Calc("PreviousKwh", "Previous Reading", "decimal"),
            Calc("UnitsKwh", "Units Consumed (kWh)", "decimal"),
            Bool("MeterReset", "Meter replaced / reset to zero").Hide(),
            Emp("ReadById", "Read By"),
            Area("Remarks", "Remarks"));

        Add("Utilities", "DGLogs", "DG Set Log", "bi-fuel-pump", "DGLogs", "DGLogId", "LogDate",
            "Diesel generator run hours from the hour meter, diesel used and filled, and energy generated.", wUtil,
            Dt("LogDate", "Date").Req().Def("today"),
            Lk("GeneratorId", "DG Set", "lk_DGSets").Req(),
            Sel("Reason", "Reason", "Power Cut", "Test Run", "Load Sharing", "Maintenance", "Other").Req().Def("Power Cut"),
            Tm("StartTime", "Start Time"),
            Tm("EndTime", "Stop Time"),
            Num("HourMeterStart", "Hour Meter Start").Req().Range(0, 1000000),
            Num("HourMeterEnd", "Hour Meter End").Req().Range(0, 1000000),
            Calc("RunHours", "Run Hours", "decimal"),
            Num("DieselConsumedL", "Diesel Used (L)").Req().Range(0, 100000),
            Num("DieselFilledL", "Diesel Filled (L)").Range(0, 100000),
            Calc("LitresPerHour", "L / Hour", "decimal"),
            Num("EnergyKwh", "Energy (kWh)").Range(0, 1000000),
            Emp("OperatorId", "Operator").Hide(),
            Area("Remarks", "Remarks"));

        Add("Utilities", "SolarLogs", "Solar Generation", "bi-sun", "SolarLogs", "SolarLogId", "LogDate",
            "Daily solar plant generation from the inverter, with peak output, export to grid and weather.", wUtil,
            Dt("LogDate", "Date").Req().Def("today"),
            Lk("GeneratorId", "Solar Plant", "lk_SolarPlants").Req(),
            Num("GenerationKwh", "Generation (kWh)").Req().Range(0, 1000000),
            Num("PeakKw", "Peak (kW)").Range(0, 100000),
            Num("ExportKwh", "Exported (kWh)").Range(0, 1000000),
            Num("InverterReadingKwh", "Inverter Total (kWh)").Range(0, 1000000000).Hide(),
            Sel("Weather", "Weather", "Sunny", "Partly Cloudy", "Cloudy", "Rain"),
            Emp("RecordedById", "Recorded By").Hide(),
            Area("Remarks", "Remarks"));

        View("Utilities", "EnergyMonthly", "Energy Summary (Monthly)", "bi-bar-chart-line", "vw_EnergyMonthly", "RowId", "MonthStart",
            "Units per meter each month, unmetered / common load (main minus sub-meters), DG run hours and diesel, and solar generation.",
            Dt("MonthStart", "Month"), Txt("Source", "Source"), Txt("SourceType", "Type"),
            Num("UnitsKwh", "Energy (kWh)"), Num("RunHours", "Run Hours"), Num("DieselL", "Diesel (L)"), Int("Entries", "Entries"));

        Add("Utilities", "ElectricMeters", "Meter Master", "bi-speedometer", "ElectricMeters", "MeterId", null,
            "Main meter and sub-meters. Multiplier = CT ratio printed on the meter (1 if none).", wUtil,
            Txt("MeterCode", "Meter Code").Req(),
            Txt("MeterName", "Name").Req(),
            Sel("MeterType", "Type", "Main", "Sub-meter").Req().Def("Sub-meter"),
            Sel("Feeds", "Feeds", "Whole estate", "Chiller / Glycol Plant", "Bottling Line", "Cellar AC", "Lab", "Vineyard Pumps", "Office", "Other"),
            Num("Multiplier", "Multiplier").Req().Def("1").Range(0.001, 100000),
            Txt("SerialNo", "Serial No.").Hide(),
            Bool("IsActive", "Active").Def("true"),
            Area("Notes", "Notes"));

        Add("Utilities", "Generators", "Generators & Solar Plants", "bi-plug", "Generators", "GeneratorId", null,
            "DG sets and solar plants.", wUtil,
            Txt("Code", "Code").Req(),
            Txt("Name", "Name").Req(),
            Sel("SourceType", "Type", "DG Set", "Solar Plant").Req(),
            Txt("Rating", "Rating").Tip("e.g. 125 kVA or 50 kWp"),
            Bool("IsActive", "Active").Def("true"),
            Area("Notes", "Notes"));

        // ================= MASTERS & SETUP =================
        Add("Masters & Setup", "Employees", "Employees", "bi-people", "Employees", "EmployeeId", null,
            "All staff - vineyard, winery, cellar, lab, bottling, store and dispatch.", wMaster,
            Txt("EmpCode", "Emp Code").Req(),
            Txt("FullName", "Full Name").Req(),
            Sel("Department", "Department", Departments).Req(),
            Txt("Designation", "Designation"),
            Txt("Phone", "Phone"),
            Dt("JoinDate", "Joining Date").Hide(),
            Bool("IsActive", "Active").Def("true"));

        Add("Masters & Setup", "GrapeVarieties", "Grape Varieties", "bi-flower1", "GrapeVarieties", "VarietyId", null,
            "Tempranillo, Shiraz, Zinfandel, Chenin Blanc, Cabernet Sauvignon ...", wMaster,
            Txt("Name", "Variety").Req(),
            Sel("Color", "Colour", "Red", "White").Req(),
            Txt("Notes", "Notes"));

        Add("Masters & Setup", "VineyardSections", "Vineyard Sections", "bi-grid-3x3", "VineyardSections", "SectionId", null,
            "Farm sections (S1, S2, S3 ...).", wMaster,
            Txt("SectionCode", "Section Code").Req(),
            Txt("SectionName", "Name"),
            Lk("VarietyId", "Main Variety", "lk_GrapeVarieties"),
            Num("AreaAcres", "Area (acres)").Range(0, 100000),
            Area("Notes", "Notes"));

        Add("Masters & Setup", "VineyardRows", "Vineyard Rows", "bi-list-columns", "VineyardRows", "RowId", null,
            "Rows within each section (R1, R2, R3 ...).", wMaster,
            Lk("SectionId", "Section", "lk_VineyardSections").Req(),
            Txt("RowCode", "Row Code").Req(),
            Lk("VarietyId", "Variety", "lk_GrapeVarieties"),
            Int("VineCount", "Vines").Range(0, 1000000),
            Area("Notes", "Notes"));

        Add("Masters & Setup", "Vessels", "Tanks, Vats & Barrels", "bi-bucket", "Vessels", "VesselId", null,
            "Fermenters (different capacities), storage tanks V0-V8, concrete vats and oak barrels.", new[] { Roles.Management, Roles.CellarMaster },
            Txt("VesselCode", "Code").Req(),
            Sel("VesselType", "Type", "Fermentation Tank", "Storage Tank", "Concrete Vat", "Oak Barrel").Req(),
            Sel("Material", "Material", "Stainless Steel", "Concrete", "French Oak", "American Oak", "Hungarian Oak"),
            Num("CapacityLitres", "Capacity (L)").Req().Range(1, 1000000),
            Int("YearInstalled", "Year").Range(1950, 2100),
            Txt("Location", "Location"),
            Sel("Status", "Status", "Available", "Fermenting", "Aging", "Clarifying", "Cleaning", "Maintenance").Req().Def("Available").Bdg()
                .Tip("Live volume and Empty/Filled status come from transactions"),
            Area("Notes", "Notes"));

        Add("Masters & Setup", "Machinery", "Machinery & Equipment", "bi-gear-wide-connected", "Machinery", "MachineId", null,
            "Tractors, sprayers, crushers, presses, pumps, bottling equipment.", new[] { Roles.Management, Roles.Vineyard, Roles.CellarMaster },
            Txt("MachineCode", "Code").Req(),
            Txt("Name", "Name").Req(),
            Sel("MachineType", "Type", "Tractor", "Sprayer", "Harvester", "Crusher-Destemmer", "Press", "Pump", "Filter", "Bottling Equipment", "Other"),
            Sel("Status", "Status", "Available", "Allotted", "Under Repair", "Retired").Req().Def("Available").Bdg(),
            Area("Notes", "Notes"));

        var users = Add("Masters & Setup", "Users", "User Accounts", "bi-shield-lock", "Users", "UserId", null,
            "Application logins and roles. Leave password blank when editing to keep the current one.", new string[0],
            Txt("Username", "Username").Req(),
            Txt("FullName", "Full Name").Req(),
            Sel("Role", "Role", Roles.All).Req().Def(Roles.Viewer),
            Pwd("Password", "Password").Tip("Minimum 8 characters"),
            Bool("IsActive", "Active").Def("true"),
            Calc("LastLoginAt", "Last Login", "datetime"));
        users.AdminOnly = true;

        View("Masters & Setup", "PhotoEntryLog", "Photo & Excel Import Log", "bi-cloud-arrow-up", "vw_ScanLogs", "ScanId", "ScannedAt",
            "Every register photo and Excel file uploaded: who sent it, what was found and which records were saved from it. Open the photo or file to compare it with the saved entries.",
            DtTm("ScannedAt", "Uploaded At"),
            Txt("EntityTitle", "Register"),
            Txt("Source", "Source"),
            Txt("ScannedBy", "By"),
            new FieldDef("Photos", "Photo / File", "photo"),
            Txt("FileName", "File Name").Hide(),
            Txt("Status", "Status").Bdg(),
            Int("EntriesFound", "Found"),
            Int("EntriesSaved", "Saved"),
            Txt("SavedIds", "Record Nos.").Hide(),
            Num("Seconds", "Seconds").Hide(),
            Int("InputTokens", "Input Tokens").Hide(),
            Int("OutputTokens", "Output Tokens").Hide(),
            Txt("Model", "AI Model").Hide(),
            new FieldDef("Notes", "Notes", "textarea").Hide(),
            new FieldDef("ErrorMessage", "Error", "textarea").Hide());
    }
}
