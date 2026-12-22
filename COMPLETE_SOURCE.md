# Sukri Vineyards ERP - complete source code

All 41 files of the project, in build order.

## Files

1. `README.md`
2. `WineryERP.sln`
3. `Database/01_Schema.sql`
4. `Database/02_SeedData.sql`
5. `Database/03_Upgrade_v1_to_v2.sql`
6. `Database/04_Lab_Climate_Utilities.sql`
7. `Database/05_SeedData_Lab_Climate_Utilities.sql`
8. `Database/06_PhotoEntry.sql`
9. `Database/07_ExcelImport.sql`
10. `WineryERP/Web.config`
11. `WineryERP/Global.asax`
12. `WineryERP/Api.ashx`
13. `WineryERP/PhotoView.ashx`
14. `WineryERP/App_Code/Db.cs`
15. `WineryERP/App_Code/Registry.cs`
16. `WineryERP/App_Code/Auth.cs`
17. `WineryERP/App_Code/EntityService.cs`
18. `WineryERP/App_Code/BusinessRules.cs`
19. `WineryERP/App_Code/DashboardService.cs`
20. `WineryERP/App_Code/PhotoEntry.cs`
21. `WineryERP/App_Code/ExcelImport.cs`
22. `WineryERP/Site.master`
23. `WineryERP/Site.master.cs`
24. `WineryERP/Login.aspx`
25. `WineryERP/Login.aspx.cs`
26. `WineryERP/Default.aspx`
27. `WineryERP/Default.aspx.cs`
28. `WineryERP/Tanks.aspx`
29. `WineryERP/Tanks.aspx.cs`
30. `WineryERP/Manage.aspx`
31. `WineryERP/Manage.aspx.cs`
32. `WineryERP/Trace.aspx`
33. `WineryERP/Trace.aspx.cs`
34. `WineryERP/Assets/css/site.css`
35. `WineryERP/Assets/js/app.js`
36. `WineryERP/Assets/js/tankviz.js`
37. `WineryERP/Assets/js/manage.js`
38. `WineryERP/Assets/js/photoentry.js`
39. `WineryERP/Assets/js/dashboard.js`
40. `WineryERP/Assets/js/tanks.js`
41. `WineryERP/Assets/js/trace.js`

---

## 1. `README.md`

````markdown
# Sukri Vineyards ERP

Vineyard & winery estate ERP for Sukri Vineyards, Jabalpur (Madhya Pradesh). The Sukri logo is used on the
sign-in page, in the side menu and as the browser icon (`Assets/img/`, `favicon.ico`); replace those files to rebrand.

ASP.NET Web Forms (.NET Framework 4.8) + SQL Server + Bootstrap 5 + jQuery AJAX.
Every screen loads and saves through AJAX (`Api.ashx`), so there are no page reloads or postbacks
(only the login page posts back). The layout is responsive: a fixed sidebar on desktop, a slide-out
menu on tablet and mobile, and register tables that turn into cards on phones.

## What is included

| Module | Registers |
|---|---|
| **Vineyard** | Brix readings (22-25 harvest window, auto-flagged), grape harvest by section and row (kg / ton, Feb wk 3-4 and Mar wk 1-2), drip / sprinkler / mulching / spraying / pruning log with who and timings, daily activity register, attendance, machinery allotment, medicine-room stock |
| **Winery & Cellar** | Batches, crushing and pressing (red must vs white pressed juice, yield L/ton), fermenter filling (date, time, qty, season, capacity-checked), additives, fermentation monitoring (red 22-30 C / white 12-18 C, auto-flagged), pressing / racking / fining / filtering / barrel transfers, aging (steel, concrete, oak type and toast), cellar master logbook, live tank and barrel status (8 fermenters, V0-V8 including empty, 6 barrels) |
| **Lab & Samples** | Sample register (sample ID, source: vine row, tank, barrel or bottle, sampler, time; auto-numbered SMP-year-0001), lab tests and instructions linked to a sample ID, reagent and chemical lots with expiry dates (and optional use-within days after opening), reagent usage (expired lots refused), reagent stock and expiry |
| **Temperature & Climate** | Tank temperature log for every vessel all year (setpoint vs actual, chiller and jacket status; OK within 1 C, Watch within 2 C, Alarm beyond, Equipment Fault), tank temperatures today, area climate log (winery interior, outside ambient, cellar, barrel room, bottle cellar), climate today, climate areas with temperature and humidity targets (barrel room 70-80 % RH) |
| **Bottling & Cellar Room** | Bottling runs (SO2 dose, nitrogen flush, closure, bottles filled / rejected, storage location), bottling line work log for all 8 stages (who, machine, timings), excise label receipts and usage with serial ranges, excise balance, cellar-room bottle stock with bottle age in years |
| **Store & Inventory** | Purchases with vendor, stock issues (balance-checked), stock summary by category (winery supplies, lighting & electrical, construction, packaging & labeling, agrochemicals), item master, vendors |
| **Dispatch & Vehicles** | Dispatches with recipient, licence, permit, vehicle and handler, plus a Management approval workflow (Pending, Approved, Rejected with reason); vehicle logs; vehicle master |
| **Utilities** | Electricity meter readings for the main meter and sub-meters (chiller / glycol plant, bottling line, cellar AC, lab) with units consumed worked out automatically (x CT multiplier, meter reset handled), DG set log (hour meter run hours, diesel used and filled, litres per hour, kWh), solar generation, monthly energy summary with unmetered load (main minus sub-meters), meter master, generators and solar plants |
| **Masters** | Employees, grape varieties, sections S1-S3, rows R1-R3, vessels, machinery, user accounts and roles |

**Tank Capacity** shows every vessel as an illustration (fermenters with cooling jackets and cone,
storage tanks, concrete egg vat, oak barrels) filled to its live level, red or gold by wine type, with
capacity, current, free litres, batch and variety. It has utilisation bars by vessel type, filters
(type, in use / empty, search) and a click-through history of every fill, transfer and bottling with a
running balance.

There is also a **Dashboard** (KPIs, live vessel illustrations, harvest charts, latest Brix per row,
bottling-line stage tracker, pending approvals you can approve in place, low stock, cellar log,
temperature and climate today, reagent expiry and energy this month) and a
**Batch Traceability** page that shows one lot end to end: harvest rows, crush, fill, additives,
fermentation, transfers, aging, samples, lab, bottling, excise labels and dispatches. It can be printed.

Every register has search, date-range filter, sorting, paging, add / edit / view / delete in a modal,
and CSV export.

**Enter from photo.** Every register that can be added to also has an *Enter from photo* button.
Staff photograph the paper register with a phone or tablet (or choose photos from the gallery, up to
six pages). The photos are read by an AI vision model (Anthropic Claude), which returns one entry per
line, already mapped to the register's fields and dropdowns. The entries open in a review grid next to
the photo: doubtful values are highlighted, names that do not clearly match the staff list are left
blank with what was read shown underneath, and a *Set for all rows* line fills a date or section into
every entry. Nothing is saved until the user presses Save, and every entry goes through the same
checks as typed entries. Each photo is kept on the server and listed in *Photo & Excel Import Log* with the
record numbers saved from it.

**Upload Excel.** Every register that can be added to also has an *Upload Excel* button. Users upload an
.xlsx workbook or a CSV file with one entry per row, either the register's own template (*Download template*:
one column per field, dropdowns for staff / tanks / choices, a help sheet) or any sheet of their own: columns
are matched by their headings, title rows and blank rows are skipped, and the matching can be changed on screen.
Values are converted by the same rules as photo entry (names and codes, P / A / HD, dd-mm-yyyy, 5:15 pm,
Excel date and time cells) and shown in the same review grid, 50 rows per page, with the file's row numbers.
Up to 2,000 rows per file; rows are saved in parts of 200 through the normal checks. No API key is needed.

## Business rules enforced on the server

- A fermenter fill cannot exceed the tank's free capacity.
- A transfer cannot move more wine than the source holds, or overfill the destination.
  Fining and filtering can be done in place (same vessel); the loss is deducted.
- A bottling run cannot use more wine than the tank holds, and bottles x size must match the volume.
- A dispatch cannot exceed the bottles left from that run after approved and pending dispatches.
  Only pending dispatches can be edited. Only Management or Admin can approve or reject; a rejection needs a reason.
- A stock issue cannot exceed the store balance. Excise label usage cannot exceed labels in hand.
- End time after start time, end km not below start km, end date not before start date.
- Every lab test needs a sample ID; the test takes its batch and vessel from the sample. A sample's
  source fields must match its type (row in the chosen section, a barrel for Barrel, a run for Bottle).
- An expired reagent lot cannot be used, and usage cannot exceed the lot's balance.
- A meter reading cannot be lower than the previous one (or higher than the next) unless *Meter
  replaced / reset* is ticked. A DG hour-meter start cannot be below the last recorded end.
- Live tank volumes are never typed in. They are calculated from fills, transfers and bottling
  (`dbo.fn_VesselVolume`), so they always agree with the transactions.

## Roles

| Role | Can change |
|---|---|
| Admin | Everything, including user accounts |
| Management | Everything except users; approves dispatches; can delete |
| CellarMaster | Winery & cellar registers, vessels, bottling, lab & samples, temperature and climate logs, climate areas |
| VineyardSupervisor | Vineyard registers, vehicle logs, machinery |
| BottlingSupervisor | Bottling registers, excise labels |
| Storekeeper | Store, items, vendors, excise labels |
| DispatchOfficer | Dispatches, vehicles, vehicle logs |
| LabChemist | Samples, lab tests, reagent lots and usage |
| MaintenanceEngineer | Tank temperature and climate logs, meter readings, DG and solar logs, meters and generators |
| Viewer | Read only |

Everyone signed in can view every register except User Accounts.

## Setup

**Requirements:** Windows with IIS or IIS Express, .NET Framework 4.8, SQL Server 2012 or later
(Express or LocalDB is fine), Visual Studio 2019 / 2022 (optional).

1. **Create the database.** In SQL Server Management Studio run, in order:
   - `Database/01_Schema.sql` (creates the `WineryERP` database, tables, views and functions)
   - `Database/02_SeedData.sql` (optional sample data: 2025 and 2026 seasons, staff, tanks, a bottled vintage, dispatches)
   - `Database/04_Lab_Climate_Utilities.sql` (Lab & Samples, Temperature & Climate, Utilities; safe to run again)
   - `Database/05_SeedData_Lab_Climate_Utilities.sql` (optional sample data for those modules, dated relative to today)
   - `Database/06_PhotoEntry.sql` (photo entry log; also run it on an existing database)
   - `Database/07_ExcelImport.sql` (Excel upload: adds Source / FileName to the log; run after 06)

   **Upgrading an existing database:** from the first version run `03_Upgrade_v1_to_v2.sql`, then
   `04_Lab_Climate_Utilities.sql`; from v2 run only `04_Lab_Climate_Utilities.sql`. It gives every existing
   lab test its own sample (codes `SMP-LT00001`...), so every test is linked to a sample ID.
2. **Set the connection string** in `WineryERP/Web.config` (`WineryDb`). The default is
   `Data Source=.\SQLEXPRESS;Initial Catalog=WineryERP;Integrated Security=True`.
   For LocalDB use `Data Source=(localdb)\MSSQLLocalDB`. For SQL logins replace
   `Integrated Security=True` with `User ID=...;Password=...`.
3. **Run it.**
   - *Visual Studio:* double-click `WineryERP.sln` (or File > Open > Web Site... and choose the `WineryERP` folder), then press F5.
   - *IIS:* point a site or application at the `WineryERP` folder, using an application pool on
     .NET CLR v4.0, Integrated pipeline. If you use Windows authentication to SQL Server, give the
     app pool identity (for example `IIS APPPOOL\WineryERP`) access to the database.
4. **Sign in.** On first run the application creates these logins (change the passwords afterwards in
   Masters & Setup > User Accounts):

   | Username | Password | Role |
   |---|---|---|
   | admin | Admin@123 | Admin |
   | management | Manage@123 | Management |
   | cellar | Cellar@123 | CellarMaster |
   | vineyard | Vine@1234 | VineyardSupervisor |
   | bottling | Bottle@123 | BottlingSupervisor |
   | store | Store@123 | Storekeeper |
   | dispatch | Dispatch@123 | DispatchOfficer |
   | lab | Lab@12345 | LabChemist |
   | maintenance | Maint@123 | MaintenanceEngineer |

   These logins are created only when the Users table is empty. On an existing installation, the
   Admin adds the lab and maintenance users in User Accounts.

## Setting up Excel upload

Run `Database/06_PhotoEntry.sql` and `Database/07_ExcelImport.sql`, and give the application pool write
access to `App_Data` (uploaded files are kept in `App_Data\Imports\yyyy\MM` and can be downloaded again from
the import log). Optional `Web.config` settings: `Import.MaxRows` (2000), `Import.MaxFileMB` (10),
`Import.Folder`. The template is generated on the fly from the register definition in `Registry.cs`, so a new
field appears in the template automatically. Old .xls (Excel 97-2003) files are refused with a message to
save them as .xlsx.

## Setting up photo entry

1. Run `Database/06_PhotoEntry.sql`.
2. Get an API key from the Claude Console (https://platform.claude.com) and put it in `Web.config`:
   `<add key="PhotoEntry.ApiKey" value="sk-ant-..." />`, or set the `ANTHROPIC_API_KEY` environment
   variable for the application pool instead (keeps the key out of the file).
3. The web server needs outbound HTTPS to `api.anthropic.com`, and the application pool identity needs
   write access to `App_Data` (photos are kept in `App_Data\PhotoEntry\yyyy\MM`, which IIS never serves
   directly; `PhotoView.ashx` shows them only to users who can view that register).
4. Optional settings in `Web.config`: `PhotoEntry.Model` (default `claude-sonnet-5-5`; `claude-opus-5-5`
   reads difficult handwriting better at twice the price, `claude-haiku-5-5` is cheapest), `MaxPages`,
   `KeepPhotos`, `DateOrder` (`DMY` reads 03/04/2026 as 3 April) and `TimeoutSeconds`.

Without a key the button still shows and explains that photo entry is not set up; typing entries works
as before. Cost is per page read: one photo is about 5,000 input tokens plus the entries returned, so
with Claude Sonnet 5.5 ($2 / $10 per million input / output tokens) a typical register page costs
roughly 2-4 US cents. The *Photo Entry Log* records the tokens used by every reading.

Photos are sent to Anthropic's API to be read. Check that this fits your data policy before switching
the feature on.

The project is a Web Site project (no build step, `App_Code` compiles at runtime), so it needs no
NuGet packages. Bootstrap, Bootstrap Icons, jQuery, Chart.js and the fonts load from CDNs; to run
fully offline, download those files into `Assets` and change the links in `Site.master`,
`Login.aspx` and `Default.aspx`. The C# is written to the C# 5 level so it compiles with the
compiler that ships with .NET Framework 4.8.

## How it is built

```
WineryERP/
  WineryERP.sln            Visual Studio solution (opens the web site)
  Database/
    01_Schema.sql          tables, computed columns, fn_VesselVolume, report views, lk_* lookup views
    02_SeedData.sql        sample data
    03_Upgrade_v1_to_v2.sql  view upgrade for databases created with the first version
    04_Lab_Climate_Utilities.sql          samples, reagents, temperature, climate, utilities (re-runnable)
    05_SeedData_Lab_Climate_Utilities.sql sample data for those modules
    06_PhotoEntry.sql                     photo entry log (ScanLogs, vw_ScanLogs)
    07_ExcelImport.sql                    Excel upload: Source and FileName columns on the log
  WineryERP/               the web site
    Web.config             connection string, forms authentication
    Global.asax            default users on first run, roles from the auth ticket
    Site.master(.cs)       responsive shell: sidebar menu built from the registry, top bar
    Login.aspx(.cs)        sign in / sign out
    Default.aspx(.cs)      dashboard
    Manage.aspx(.cs)       one generic page that renders any register
    Trace.aspx(.cs)        batch traceability
    Tanks.aspx(.cs)        tank capacity with vessel illustrations
    Api.ashx               JSON endpoint for all AJAX calls (incl. scan / scansave for photo entry,
                           import / importmap / template for Excel upload)
    favicon.ico            Sukri browser icon
    PhotoView.ashx         shows a kept photo to users allowed to view its register
    App_Code/
      Registry.cs          the catalogue of every register: fields, types, lookups, validation, roles
      EntityService.cs     generic list / get / save / delete / approve (parameterised SQL only)
      BusinessRules.cs     capacity, stock, approval and ordering rules
      DashboardService.cs  dashboard and traceability queries
      Auth.cs              PBKDF2 password hashing, sign-in, permissions
      Db.cs                ADO.NET helpers and JSON formatting
      PhotoEntry.cs        photo entry: prompt and JSON schema built from each register's fields,
                           Claude vision call, conversion of dates / numbers / names, bulk save
      ExcelImport.cs       Excel upload: .xlsx / .csv reader, template writer (dropdowns, help sheet),
                           heading matching, re-matching, stored files
    Assets/css/site.css    theme and responsive layout
    Assets/js/app.js       AJAX client, formatting, toasts, confirm dialog, approvals
    Assets/js/manage.js    grid, filters, paging, modal form, CSV export
    Assets/js/dashboard.js dashboard widgets and charts
    Assets/js/trace.js     traceability page
    Assets/js/tankviz.js   SVG tank / vat / barrel drawings with live liquid level
    Assets/js/tanks.js     tank capacity page
    Assets/js/photoentry.js  photo capture and Excel upload, column matching, paged review grid, save in parts
    Assets/img/            Sukri logo (colour and white), favicon and app icons
```

`Manage.aspx?e=<Register>` reads the register's metadata from `Api.ashx?action=meta` and builds the
grid and form from it. Data goes through `Api.ashx?action=list|get|save|delete|approve`.

### Adding a new register

1. Create the table in SQL Server (include the four audit columns `CreatedAt`, `CreatedBy`,
   `ModifiedAt`, `ModifiedBy` like the other tables).
2. Add one `Add(...)` call in `App_Code/Registry.cs` listing its fields.

It then appears in the menu with search, paging, the add / edit form, validation and export. For a
dropdown that points to a new table, create a `lk_<Name>` view returning `Id`, `Text` and `ParentId`.

## Security notes

- Forms authentication with an HttpOnly cookie; passwords are salted PBKDF2-SHA256 (10,000 iterations).
- Every SQL statement is parameterised; table and column names come only from `Registry.cs`.
- Permissions are checked on the server for every call, not just hidden in the UI.
- POST requests must carry `X-Requested-With`, which blocks simple cross-site form posts.
- Turn on HTTPS in production and add `requireSSL="true"` to the `<forms>` element in `Web.config`.
````

## 2. `WineryERP.sln`

````text

Microsoft Visual Studio Solution File, Format Version 12.00
# Visual Studio Version 17
VisualStudioVersion = 17.0.31903.59
MinimumVisualStudioVersion = 10.0.40219.1
Project("{E24C65DC-7377-472B-9ABA-BC803B73C61A}") = "WineryERP", "WineryERP\", "{7A3C1E52-9B4D-4F2A-8E61-3D5B9C0A2F17}"
	ProjectSection(WebsiteProperties) = preProject
		TargetFrameworkMoniker = ".NETFramework,Version%3Dv4.8"
		Debug.AspNetCompiler.VirtualPath = "/WineryERP"
		Debug.AspNetCompiler.PhysicalPath = "WineryERP\"
		Debug.AspNetCompiler.TargetPath = "PrecompiledWeb\WineryERP\"
		Debug.AspNetCompiler.Updateable = "true"
		Debug.AspNetCompiler.ForceOverwrite = "true"
		Debug.AspNetCompiler.FixedNames = "false"
		Debug.AspNetCompiler.Debug = "True"
		Release.AspNetCompiler.VirtualPath = "/WineryERP"
		Release.AspNetCompiler.PhysicalPath = "WineryERP\"
		Release.AspNetCompiler.TargetPath = "PrecompiledWeb\WineryERP\"
		Release.AspNetCompiler.Updateable = "true"
		Release.AspNetCompiler.ForceOverwrite = "true"
		Release.AspNetCompiler.FixedNames = "false"
		Release.AspNetCompiler.Debug = "False"
		VWDPort = "51234"
		SlnRelativePath = "WineryERP\"
	EndProjectSection
EndProject
Global
	GlobalSection(SolutionConfigurationPlatforms) = preSolution
		Debug|Any CPU = Debug|Any CPU
		Release|Any CPU = Release|Any CPU
	EndGlobalSection
	GlobalSection(ProjectConfigurationPlatforms) = postSolution
		{7A3C1E52-9B4D-4F2A-8E61-3D5B9C0A2F17}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
		{7A3C1E52-9B4D-4F2A-8E61-3D5B9C0A2F17}.Debug|Any CPU.Build.0 = Debug|Any CPU
		{7A3C1E52-9B4D-4F2A-8E61-3D5B9C0A2F17}.Release|Any CPU.ActiveCfg = Debug|Any CPU
		{7A3C1E52-9B4D-4F2A-8E61-3D5B9C0A2F17}.Release|Any CPU.Build.0 = Debug|Any CPU
	EndGlobalSection
	GlobalSection(SolutionProperties) = preSolution
		HideSolutionNode = FALSE
	EndGlobalSection
EndGlobal
````

## 3. `Database/01_Schema.sql`

````sql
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
````

## 4. `Database/02_SeedData.sql`

````sql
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
````

## 5. `Database/03_Upgrade_v1_to_v2.sql`

````sql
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
````

## 6. `Database/04_Lab_Climate_Utilities.sql`

````sql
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
````

## 7. `Database/05_SeedData_Lab_Climate_Utilities.sql`

````sql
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
````

## 8. `Database/06_PhotoEntry.sql`

````sql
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
````

## 9. `Database/07_ExcelImport.sql`

````sql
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
````

## 10. `WineryERP/Web.config`

````xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>

  <connectionStrings>
    <!-- Change Data Source to your SQL Server instance, e.g. "localhost", ".\SQLEXPRESS", "(localdb)\MSSQLLocalDB".
         For SQL authentication use: User ID=sa;Password=yourPassword  instead of Integrated Security=True -->
    <add name="WineryDb"
         connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=WineryERP;Integrated Security=True;MultipleActiveResultSets=False"
         providerName="System.Data.SqlClient" />
  </connectionStrings>

  <appSettings>
    <!-- Photo entry: photos of paper registers are read by an AI vision model (Anthropic Claude).
         Put your API key here, or set the ANTHROPIC_API_KEY environment variable on the server.
         Without a key the "Enter from photo" button explains that photo entry is not set up. -->
    <add key="PhotoEntry.ApiKey" value="" />
    <add key="PhotoEntry.Model" value="claude-sonnet-5-5" />
    <add key="PhotoEntry.ApiVersion" value="2026-10-21" />
    <add key="PhotoEntry.MaxPages" value="6" />
    <add key="PhotoEntry.KeepPhotos" value="true" />
    <add key="PhotoEntry.PhotoFolder" value="~/App_Data/PhotoEntry" />
    <add key="PhotoEntry.DateOrder" value="DMY" />
    <add key="PhotoEntry.TimeoutSeconds" value="240" />
    <!-- Excel upload: every register can take an .xlsx or .csv file; no key needed. -->
    <add key="Import.MaxRows" value="2000" />
    <add key="Import.MaxFileMB" value="10" />
    <add key="Import.Folder" value="~/App_Data/Imports" />
  </appSettings>

  <system.web>
    <compilation debug="true" targetFramework="4.8">
      <assemblies>
        <!-- Excel import / template (.xlsx files are zip packages) -->
        <add assembly="System.IO.Compression, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" />
      </assemblies>
    </compilation>
    <httpRuntime targetFramework="4.8" maxRequestLength="61440" executionTimeout="300" enableVersionHeader="false" />
    <globalization culture="en-IN" uiCulture="en-IN" requestEncoding="utf-8" responseEncoding="utf-8" fileEncoding="utf-8" />

    <authentication mode="Forms">
      <forms name=".WINERYAUTH" loginUrl="~/Login.aspx" defaultUrl="~/Default.aspx"
             timeout="600" slidingExpiration="true" protection="All" cookieless="UseCookies" />
    </authentication>
    <authorization>
      <deny users="?" />
    </authorization>

    <pages controlRenderingCompatibilityVersion="4.0" clientIDMode="Static" validateRequest="true" />
    <customErrors mode="RemoteOnly" />
    <sessionState mode="Off" />
  </system.web>

  <!-- Static assets and the API handler are reachable without a login cookie.
       Api.ashx checks the user itself and returns JSON 401 instead of a redirect. -->
  <location path="Assets">
    <system.web>
      <authorization><allow users="*" /></authorization>
    </system.web>
  </location>
  <location path="favicon.ico">
    <system.web>
      <authorization><allow users="*" /></authorization>
    </system.web>
  </location>
  <location path="Api.ashx">
    <system.web>
      <authorization><allow users="*" /></authorization>
    </system.web>
  </location>

  <system.webServer>
    <security>
      <requestFiltering>
        <!-- photo entry uploads up to 6 photos in one request (60 MB) -->
        <requestLimits maxAllowedContentLength="62914560" />
      </requestFiltering>
    </security>
    <defaultDocument>
      <files>
        <clear />
        <add value="Default.aspx" />
      </files>
    </defaultDocument>
    <httpProtocol>
      <customHeaders>
        <add name="X-Content-Type-Options" value="nosniff" />
        <add name="X-Frame-Options" value="SAMEORIGIN" />
        <add name="Referrer-Policy" value="same-origin" />
      </customHeaders>
    </httpProtocol>
    <staticContent>
      <clientCache cacheControlMode="UseMaxAge" cacheControlMaxAge="1.00:00:00" />
    </staticContent>
  </system.webServer>

</configuration>
````

## 11. `WineryERP/Global.asax`

````aspx
<%@ Application Language="C#" %>
<%@ Import Namespace="System.Security.Principal" %>
<%@ Import Namespace="System.Web.Security" %>

<script runat="server">

    void Application_Start(object sender, EventArgs e)
    {
        // Create the default logins on first run (ignored if the database is not reachable yet;
        // the login page retries and shows a clear message).
        try { Auth.EnsureDefaultUsers(); } catch { }
    }

    void Application_PostAuthenticateRequest(object sender, EventArgs e)
    {
        var ctx = HttpContext.Current;
        if (ctx.User == null || !ctx.User.Identity.IsAuthenticated) return;
        var id = ctx.User.Identity as FormsIdentity;
        if (id == null) return;
        string role = (id.Ticket.UserData ?? "").Split('|')[0];
        ctx.User = new GenericPrincipal(id, new[] { role });
    }

</script>
````

## 12. `WineryERP/Api.ashx`

````csharp
<%@ WebHandler Language="C#" Class="Api" %>

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

/// <summary>
/// Single JSON endpoint used by every page through jQuery AJAX (no postbacks / page reloads).
///   GET  Api.ashx?action=meta&e=Harvests
///   GET  Api.ashx?action=list&e=Harvests&q=&from=&to=&page=1&size=25&sort=&dir=
///   GET  Api.ashx?action=get&e=Harvests&id=5
///   POST Api.ashx?action=save&e=Harvests        (JSON body)
///   POST Api.ashx?action=delete&e=Harvests&id=5
///   POST Api.ashx?action=approve&e=Dispatches   (JSON body: id, status, remarks)
///   GET  Api.ashx?action=lookup&name=lk_Batches
///   GET  Api.ashx?action=dashboard
///   GET  Api.ashx?action=trace&batchId=2
///   GET  Api.ashx?action=tanks
///   GET  Api.ashx?action=vessel&id=5
///   POST Api.ashx?action=scan&e=Attendance       (JSON body: images [{mediaType, data(base64)}]) - read a photo, nothing saved
///   POST Api.ashx?action=scansave&e=Attendance   (JSON body: scanId, entries [{index, values}]) - save reviewed entries
///   GET  Api.ashx?action=template&e=Attendance   - Excel upload template (.xlsx file, not JSON)
///   POST Api.ashx?action=import&e=Attendance     (JSON body: fileName, data(base64)) - read an Excel / CSV file, nothing saved
///   POST Api.ashx?action=importmap&e=Attendance  (JSON body: importId, sheet, mapping {column: field}) - read it again with other columns
/// </summary>
public class Api : IHttpHandler
{
    public bool IsReusable { get { return true; } }

    public void ProcessRequest(HttpContext ctx)
    {
        ctx.Response.ContentType = "application/json";
        ctx.Response.ContentEncoding = Encoding.UTF8;
        ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        ctx.Response.TrySkipIisCustomErrors = true;
        ctx.Response.SuppressFormsAuthenticationRedirect = true;

        try
        {
            if (ctx.User == null || !ctx.User.Identity.IsAuthenticated)
                throw new ApiException(401, "Your session has expired. Please sign in again.");

            string action = (ctx.Request.QueryString["action"] ?? "").ToLowerInvariant();
            bool isPost = ctx.Request.HttpMethod == "POST";
            if (isPost && ctx.Request.Headers["X-Requested-With"] != "XMLHttpRequest")
                throw new ApiException(403, "Invalid request.");

            string user = ctx.User.Identity.Name;
            object result;
            switch (action)
            {
                case "meta":      result = EntityService.Meta(Entity(ctx)); break;
                case "list":      result = EntityService.List(Entity(ctx), ctx.Request.Unvalidated.QueryString); break;
                case "get":       result = EntityService.Get(Entity(ctx), IntQ(ctx, "id")); break;
                case "save":      Post(isPost); result = EntityService.Save(Entity(ctx), Body(ctx), user); break;
                case "delete":    Post(isPost); result = EntityService.Delete(Entity(ctx), IntQ(ctx, "id")); break;
                case "approve":   Post(isPost); result = EntityService.Approve(Entity(ctx), Body(ctx), user); break;
                case "lookup":    result = EntityService.Lookup(ctx.Request.QueryString["name"]); break;
                case "dashboard": result = DashboardService.Build(); break;
                case "trace":     result = DashboardService.Trace(IntQ(ctx, "batchId")); break;
                case "tanks":     result = DashboardService.Tanks(); break;
                case "vessel":    result = DashboardService.VesselHistory(IntQ(ctx, "id")); break;
                case "scan":      Post(isPost); result = PhotoEntry.Read(Entity(ctx), Body(ctx), user); break;
                case "scansave":  Post(isPost); result = PhotoEntry.SaveAll(Entity(ctx), Body(ctx), user); break;
                case "import":    Post(isPost); result = ExcelImport.Upload(Entity(ctx), Body(ctx), user); break;
                case "importmap": Post(isPost); result = ExcelImport.Remap(Entity(ctx), Body(ctx), user); break;
                case "template":
                {
                    var te = Entity(ctx);
                    byte[] file = ExcelImport.Template(te);
                    string name = System.Text.RegularExpressions.Regex.Replace(te.Title, @"[^A-Za-z0-9]+", "_").Trim('_') + "_upload_template.xlsx";
                    ctx.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    ctx.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + name + "\"");
                    ctx.Response.BinaryWrite(file);
                    return;
                }
                default: throw new ApiException(400, "Unknown action.");
            }
            Write(ctx, 200, new Dictionary<string, object> { { "ok", true }, { "data", result } });
        }
        catch (ApiException ex)
        {
            Write(ctx, ex.Status, Error(ex.Message, ex.Errors));
        }
        catch (SqlException ex)
        {
            Write(ctx, ex.Number == 547 || ex.Number == 2627 || ex.Number == 2601 || ex.Number == 8152 || ex.Number == 2628 ? 409 : 500,
                  Error(FriendlySql(ex), null));
        }
        catch (Exception ex)
        {
            Write(ctx, 500, Error("Unexpected error: " + ex.Message, null));
        }
    }

    static EntityDef Entity(HttpContext ctx)
    {
        var e = Registry.Get(ctx.Request.QueryString["e"]);
        if (e == null) throw new ApiException(404, "Unknown register.");
        if (!Auth.CanRead(e)) throw new ApiException(403, "You do not have access to " + e.Title + ".");
        return e;
    }

    static void Post(bool isPost)
    {
        if (!isPost) throw new ApiException(405, "POST required.");
    }

    static int IntQ(HttpContext ctx, string name)
    {
        int v;
        if (!int.TryParse(ctx.Request.QueryString[name], NumberStyles.Integer, CultureInfo.InvariantCulture, out v))
            throw new ApiException(400, "Missing or invalid " + name + ".");
        return v;
    }

    static Dictionary<string, object> Body(HttpContext ctx)
    {
        string json;
        using (var r = new StreamReader(ctx.Request.InputStream, Encoding.UTF8)) json = r.ReadToEnd();
        if (string.IsNullOrWhiteSpace(json)) return new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        var d = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Deserialize<Dictionary<string, object>>(json);
        return d == null
            ? new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, object>(d, StringComparer.OrdinalIgnoreCase);
    }

    static Dictionary<string, object> Error(string message, List<string> errors)
    {
        return new Dictionary<string, object> { { "ok", false }, { "message", message }, { "errors", errors ?? new List<string>() } };
    }

    static void Write(HttpContext ctx, int status, object payload)
    {
        var js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        ctx.Response.StatusCode = status;
        ctx.Response.Write(js.Serialize(payload));
    }

    static string FriendlySql(SqlException ex)
    {
        switch (ex.Number)
        {
            case 547:  return "This action conflicts with linked records. A referenced record may be missing, or other entries still use this record - remove those first.";
            case 2627:
            case 2601: return "A record with the same code / number already exists.";
            case 8152:
            case 2628: return "One of the text values is too long.";
            case 4060:
            case 18456:
            case 53:
            case 2:
            case -1:   return "Cannot connect to the database. Check the 'WineryDb' connection string in Web.config.";
            default:   return "Database error: " + ex.Message;
        }
    }
}
````

## 13. `WineryERP/PhotoView.ashx`

````csharp
<%@ WebHandler Language="C#" Class="PhotoView" %>

using System;
using System.Globalization;
using System.IO;
using System.Web;

/// <summary>
/// Shows a stored photo-entry page:  PhotoView.ashx?id=12&page=1
/// or, for an Excel import, downloads the uploaded file.
/// Only signed-in users who can view the register the photo was taken for may see it.
/// </summary>
public class PhotoView : IHttpHandler
{
    public bool IsReusable { get { return true; } }

    public void ProcessRequest(HttpContext ctx)
    {
        if (ctx.User == null || !ctx.User.Identity.IsAuthenticated) { ctx.Response.StatusCode = 401; return; }

        int id, page;
        if (!int.TryParse(ctx.Request.QueryString["id"], NumberStyles.Integer, CultureInfo.InvariantCulture, out id)) { ctx.Response.StatusCode = 400; return; }
        if (!int.TryParse(ctx.Request.QueryString["page"] ?? "1", NumberStyles.Integer, CultureInfo.InvariantCulture, out page)) page = 1;

        var dt = Db.Query("SELECT EntityName, PhotoFiles, Source, FileName FROM dbo.ScanLogs WHERE ScanId = @id", Db.P("@id", id));
        if (dt.Rows.Count == 0) { ctx.Response.StatusCode = 404; return; }

        var e = Registry.Get(Convert.ToString(dt.Rows[0]["EntityName"]));
        if (e == null || !Auth.CanRead(e)) { ctx.Response.StatusCode = 403; return; }

        if (Convert.ToString(dt.Rows[0]["Source"]) == "Excel")
        {
            string file = ExcelImport.FilePath(dt.Rows[0]["PhotoFiles"] as string);
            if (file == null || !File.Exists(file)) { ctx.Response.StatusCode = 404; ctx.Response.Write("File not kept."); return; }
            string fname = Path.GetFileName(Convert.ToString(dt.Rows[0]["FileName"]) ?? "");
            fname = System.Text.RegularExpressions.Regex.Replace(fname, @"[^\w.\- ]+", "_");
            if (fname.Length == 0) fname = Path.GetFileName(file);
            ctx.Response.ContentType = file.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) ? "text/csv"
                : "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            ctx.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + fname + "\"");
            ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
            ctx.Response.Cache.SetCacheability(HttpCacheability.Private);
            ctx.Response.TransmitFile(file);
            return;
        }

        string path = PhotoEntry.PhotoPath(dt.Rows[0]["PhotoFiles"] as string, page);
        if (path == null || !File.Exists(path)) { ctx.Response.StatusCode = 404; ctx.Response.Write("Photo not kept."); return; }

        string ext = Path.GetExtension(path).ToLowerInvariant();
        ctx.Response.ContentType = ext == ".png" ? "image/png" : ext == ".webp" ? "image/webp" : "image/jpeg";
        ctx.Response.Cache.SetCacheability(HttpCacheability.Private);
        ctx.Response.Cache.SetMaxAge(TimeSpan.FromHours(1));
        ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
        ctx.Response.TransmitFile(path);
    }
}
````

## 14. `WineryERP/App_Code/Db.cs`

````csharp
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

/// <summary>
/// Thin ADO.NET helper. Every query is parameterised; parameters are detached
/// after use so the same SqlParameter list can be reused for COUNT + SELECT.
/// </summary>
public static class Db
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string ConnectionString
    {
        get { return ConfigurationManager.ConnectionStrings["WineryDb"].ConnectionString; }
    }

    public static SqlParameter P(string name, object value)
    {
        return new SqlParameter(name, value ?? DBNull.Value);
    }

    public static DataTable Query(string sql, params SqlParameter[] ps)
    {
        using (var cn = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand(sql, cn))
        {
            cmd.CommandTimeout = 60;
            if (ps != null) cmd.Parameters.AddRange(ps);
            var dt = new DataTable();
            using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            cmd.Parameters.Clear();
            return dt;
        }
    }

    public static object Scalar(string sql, params SqlParameter[] ps)
    {
        using (var cn = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand(sql, cn))
        {
            if (ps != null) cmd.Parameters.AddRange(ps);
            cn.Open();
            object o = cmd.ExecuteScalar();
            cmd.Parameters.Clear();
            return o == DBNull.Value ? null : o;
        }
    }

    public static int Exec(string sql, params SqlParameter[] ps)
    {
        using (var cn = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand(sql, cn))
        {
            if (ps != null) cmd.Parameters.AddRange(ps);
            cn.Open();
            int n = cmd.ExecuteNonQuery();
            cmd.Parameters.Clear();
            return n;
        }
    }

    public static decimal Dec(string sql, params SqlParameter[] ps)
    {
        object o = Scalar(sql, ps);
        return o == null ? 0m : Convert.ToDecimal(o, Inv);
    }

    /// <summary>Converts a DataTable to JSON-friendly rows. typeOf maps a column name to a field type (may be null).</summary>
    public static List<Dictionary<string, object>> Rows(DataTable dt, Func<string, string> typeOf)
    {
        var list = new List<Dictionary<string, object>>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows)
        {
            var d = new Dictionary<string, object>(dt.Columns.Count);
            foreach (DataColumn c in dt.Columns)
                d[c.ColumnName] = Fmt(r[c], typeOf == null ? null : typeOf(c.ColumnName));
            list.Add(d);
        }
        return list;
    }

    public static List<Dictionary<string, object>> Rows(DataTable dt)
    {
        return Rows(dt, null);
    }

    public static object Fmt(object v, string type)
    {
        if (v == null || v is DBNull) return null;
        if (v is DateTime)
        {
            var d = (DateTime)v;
            if (type == "date") return d.ToString("yyyy-MM-dd", Inv);
            if (type == "datetime") return d.ToString("yyyy-MM-ddTHH:mm", Inv);
            return d.TimeOfDay.Ticks == 0 ? d.ToString("yyyy-MM-dd", Inv) : d.ToString("yyyy-MM-dd HH:mm", Inv);
        }
        if (v is TimeSpan) return ((TimeSpan)v).ToString(@"hh\:mm", Inv);
        if (v is byte[]) return null;
        return v;
    }
}

public class ApiException : Exception
{
    public int Status;
    public List<string> Errors;

    public ApiException(int status, string message) : base(message) { Status = status; }
    public ApiException(int status, string message, List<string> errors) : base(message) { Status = status; Errors = errors; }
}
````

## 15. `WineryERP/App_Code/Registry.cs`

````csharp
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
````

## 16. `WineryERP/App_Code/Auth.cs`

````csharp
using System;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Security;

/// <summary>Forms authentication with PBKDF2-SHA256 password hashes stored in dbo.Users.</summary>
public static class Auth
{
    static readonly object SyncRoot = new object();
    static bool _usersChecked;

    // ---------- hashing ----------
    public static byte[] NewSalt()
    {
        var b = new byte[16];
        using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(b);
        return b;
    }

    public static string Hash(string password, byte[] salt)
    {
        using (var kdf = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            return Convert.ToBase64String(kdf.GetBytes(32));
    }

    static bool SlowEquals(string a, string b)
    {
        if (a == null || b == null) return false;
        int diff = a.Length ^ b.Length;
        for (int i = 0; i < a.Length && i < b.Length; i++) diff |= a[i] ^ b[i];
        return diff == 0;
    }

    // ---------- login ----------
    public static bool Validate(string username, string password, out string role, out string fullName)
    {
        role = null; fullName = null;
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) return false;

        var dt = Db.Query("SELECT UserId, FullName, Role, PasswordHash, Salt FROM dbo.Users WHERE Username = @u AND IsActive = 1",
                          Db.P("@u", username));
        if (dt.Rows.Count == 0) return false;

        DataRow r = dt.Rows[0];
        string expected = Convert.ToString(r["PasswordHash"]);
        string actual = Hash(password, Convert.FromBase64String(Convert.ToString(r["Salt"])));
        if (!SlowEquals(expected, actual)) return false;

        role = Convert.ToString(r["Role"]);
        fullName = Convert.ToString(r["FullName"]);
        Db.Exec("UPDATE dbo.Users SET LastLoginAt = SYSDATETIME() WHERE UserId = @id", Db.P("@id", r["UserId"]));
        return true;
    }

    public static void SignIn(string username, string role, string fullName, bool persistent)
    {
        var ctx = HttpContext.Current;
        var ticket = new FormsAuthenticationTicket(1, username, DateTime.Now,
            DateTime.Now.AddHours(persistent ? 24 * 7 : 10), persistent,
            role + "|" + fullName, FormsAuthentication.FormsCookiePath);

        var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
        cookie.HttpOnly = true;
        cookie.Secure = FormsAuthentication.RequireSSL || ctx.Request.IsSecureConnection;
        cookie.Path = FormsAuthentication.FormsCookiePath;
        if (persistent) cookie.Expires = ticket.Expiration;
        ctx.Response.Cookies.Add(cookie);
    }

    /// <summary>Creates default logins the first time the application runs on an empty Users table.</summary>
    public static void EnsureDefaultUsers()
    {
        if (_usersChecked) return;
        lock (SyncRoot)
        {
            if (_usersChecked) return;
            int count = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Users"));
            if (count == 0)
            {
                string[,] users =
                {
                    { "admin",      "System Administrator", Roles.Admin,        "Admin@123" },
                    { "management", "Managing Director",    Roles.Management,   "Manage@123" },
                    { "cellar",     "Vikram Deshmukh",      Roles.CellarMaster, "Cellar@123" },
                    { "vineyard",   "Ramesh Yadav",         Roles.Vineyard,     "Vine@1234" },
                    { "bottling",   "Kavita More",          Roles.Bottling,     "Bottle@123" },
                    { "store",      "Amit Chavan",          Roles.Store,        "Store@123" },
                    { "dispatch",   "Deepak Thorat",        Roles.Dispatch,     "Dispatch@123" },
                    { "lab",        "Priya Kulkarni",       Roles.Lab,          "Lab@12345" },
                    { "maintenance","Nitin Bhosale",        Roles.Maintenance,  "Maint@123" }
                };
                for (int i = 0; i < users.GetLength(0); i++)
                {
                    byte[] salt = NewSalt();
                    Db.Exec("INSERT INTO dbo.Users (Username, FullName, Role, PasswordHash, Salt, IsActive, CreatedBy) VALUES (@u,@n,@r,@h,@s,1,'system')",
                        Db.P("@u", users[i, 0]), Db.P("@n", users[i, 1]), Db.P("@r", users[i, 2]),
                        Db.P("@h", Hash(users[i, 3], salt)), Db.P("@s", Convert.ToBase64String(salt)));
                }
            }
            _usersChecked = true;
        }
    }

    // ---------- current user ----------
    static string[] TicketParts()
    {
        var ctx = HttpContext.Current;
        if (ctx == null || ctx.User == null || !ctx.User.Identity.IsAuthenticated) return new[] { "", "" };
        var id = ctx.User.Identity as FormsIdentity;
        if (id == null) return new[] { "", ctx.User.Identity.Name };
        string[] p = (id.Ticket.UserData ?? "").Split(new[] { '|' }, 2);
        return new[] { p[0], p.Length > 1 ? p[1] : id.Name };
    }

    public static string UserName
    {
        get { var c = HttpContext.Current; return c != null && c.User != null ? c.User.Identity.Name : ""; }
    }
    public static string Role { get { return TicketParts()[0]; } }
    public static string FullName { get { return TicketParts()[1]; } }
    public static bool IsAdmin { get { return Role == Roles.Admin; } }

    public static bool InRole(params string[] roles)
    {
        string r = Role;
        return r == Roles.Admin || roles.Contains(r);
    }

    // ---------- permissions ----------
    public static bool CanRead(EntityDef e) { return !e.AdminOnly || IsAdmin; }
    public static bool CanWrite(EntityDef e) { return !e.ReadOnly && CanRead(e) && InRole(e.WriteRoles); }
    public static bool CanDelete(EntityDef e) { return CanWrite(e) && InRole(Roles.Management); }
    public static bool CanApprove() { return InRole(Roles.Management); }
}
````

## 17. `WineryERP/App_Code/EntityService.cs`

````csharp
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;

/// <summary>
/// Generic, metadata-driven CRUD over the registers in <see cref="Registry"/>.
/// Only names declared in the registry ever reach SQL text; all values are parameters.
/// </summary>
public static class EntityService
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    class SelectSql
    {
        public string Columns;
        public string From;
        public List<string> Search = new List<string>();
        public Dictionary<string, string> Sort = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }

    static SelectSql Build(EntityDef e)
    {
        var s = new SelectSql();
        var cols = new List<string> { "t.[" + e.Key + "]" };
        var joins = new StringBuilder();
        s.Sort[e.Key] = "t.[" + e.Key + "]";
        int j = 0;
        foreach (var f in e.Fields)
        {
            if (f.Type == "password" || string.Equals(f.Name, e.Key, StringComparison.OrdinalIgnoreCase)) continue;
            cols.Add("t.[" + f.Name + "]");
            s.Sort[f.Name] = "t.[" + f.Name + "]";
            if (f.Type == "lookup")
            {
                j++;
                string a = "j" + j;
                joins.Append(" LEFT JOIN dbo.[" + f.Lookup + "] " + a + " ON " + a + ".Id = t.[" + f.Name + "]");
                cols.Add(a + ".[Text] AS [" + f.Name + "__text]");
                s.Sort[f.Name] = a + ".[Text]";
                s.Search.Add(a + ".[Text] LIKE @q");
            }
            else if (f.Type == "text" || f.Type == "textarea")
            {
                s.Search.Add("t.[" + f.Name + "] LIKE @q");
            }
        }
        s.Columns = string.Join(", ", cols);
        s.From = "dbo.[" + e.Table + "] t" + joins;
        return s;
    }

    static Func<string, string> TypeMap(EntityDef e)
    {
        return col =>
        {
            if (col.EndsWith("__text", StringComparison.Ordinal)) return "text";
            var f = e.Field(col);
            return f == null ? null : f.Type;
        };
    }

    static string DefaultOrder(EntityDef e)
    {
        return e.DateField != null
            ? "t.[" + e.DateField + "] DESC, t.[" + e.Key + "] DESC"
            : "t.[" + e.Key + "] ASC";
    }

    // ---------------------------------------------------------------- metadata
    public static object Meta(EntityDef e)
    {
        var fields = new List<object>();
        var lookups = new Dictionary<string, object>();
        foreach (var f in e.Fields)
        {
            fields.Add(new Dictionary<string, object>
            {
                { "name", f.Name }, { "label", f.Label }, { "type", f.Type }, { "required", f.Required },
                { "grid", f.Grid }, { "form", !f.ReadOnly }, { "lookup", f.Lookup }, { "dependsOn", f.DependsOn },
                { "options", f.Options }, { "min", f.Min }, { "max", f.Max }, { "col", f.ColSize },
                { "def", f.Default }, { "hint", f.Hint }, { "badge", f.Badge },
                { "showWhen", f.ShowField == null ? null : new Dictionary<string, object> { { "field", f.ShowField }, { "values", f.ShowValues } } }
            });
            if (f.Lookup != null && !lookups.ContainsKey(f.Lookup)) lookups[f.Lookup] = Lookup(f.Lookup);
        }
        return new Dictionary<string, object>
        {
            { "name", e.Name }, { "title", e.Title }, { "module", e.Module }, { "icon", e.Icon },
            { "description", e.Description }, { "key", e.Key }, { "dateField", e.DateField },
            { "readOnly", e.ReadOnly }, { "approval", e.Approval },
            { "fields", fields }, { "lookups", lookups },
            { "canWrite", Auth.CanWrite(e) }, { "canDelete", Auth.CanDelete(e) },
            { "canApprove", e.Approval && Auth.CanApprove() },
            { "photoEntry", PhotoEntry.Supports(e) && Auth.CanWrite(e) },
            { "photoReady", PhotoEntry.IsConfigured },
            { "photoMaxPages", PhotoEntry.MaxPages },
            { "importEntry", PhotoEntry.Supports(e) && Auth.CanWrite(e) },
            { "importMaxRows", ExcelImport.MaxRows }
        };
    }

    public static object Lookup(string name)
    {
        if (name == null || !Registry.Lookups.Contains(name)) throw new ApiException(400, "Unknown lookup.");
        return Db.Rows(Db.Query("SELECT Id, [Text], ParentId FROM dbo.[" + name + "] ORDER BY [Text]"));
    }

    // ---------------------------------------------------------------- list
    public static object List(EntityDef e, System.Collections.Specialized.NameValueCollection qs)
    {
        int page = ParseInt(qs["page"], 1); if (page < 1) page = 1;
        int size = ParseInt(qs["size"], 25); if (size < 1 || size > 5000) size = 25;

        var b = Build(e);
        var where = new List<string>();
        var ps = new List<SqlParameter>();

        string q = (qs["q"] ?? "").Trim();
        if (q.Length > 0 && b.Search.Count > 0)
        {
            where.Add("(" + string.Join(" OR ", b.Search) + ")");
            ps.Add(Db.P("@q", "%" + q.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%"));
        }
        if (e.DateField != null)
        {
            DateTime d;
            if (DateTime.TryParseExact(qs["from"], "yyyy-MM-dd", Inv, DateTimeStyles.None, out d))
            { where.Add("t.[" + e.DateField + "] >= @from"); ps.Add(Db.P("@from", d)); }
            if (DateTime.TryParseExact(qs["to"], "yyyy-MM-dd", Inv, DateTimeStyles.None, out d))
            { where.Add("t.[" + e.DateField + "] < @to"); ps.Add(Db.P("@to", d.AddDays(1))); }
        }
        string whereSql = where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : "";

        string sortExpr;
        string order = qs["sort"] != null && b.Sort.TryGetValue(qs["sort"], out sortExpr)
            ? sortExpr + (qs["dir"] == "asc" ? " ASC" : " DESC") + ", t.[" + e.Key + "] DESC"
            : DefaultOrder(e);

        int total = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM " + b.From + whereSql, ps.ToArray()));

        var pageParams = new List<SqlParameter>(ps) { Db.P("@skip", (page - 1) * size), Db.P("@take", size) };
        var dt = Db.Query("SELECT " + b.Columns + " FROM " + b.From + whereSql + " ORDER BY " + order +
                          " OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY", pageParams.ToArray());

        return new Dictionary<string, object>
        {
            { "rows", Db.Rows(dt, TypeMap(e)) }, { "total", total }, { "page", page }, { "size", size }
        };
    }

    public static object Get(EntityDef e, int id)
    {
        var b = Build(e);
        var dt = Db.Query("SELECT " + b.Columns + " FROM " + b.From + " WHERE t.[" + e.Key + "] = @id", Db.P("@id", id));
        if (dt.Rows.Count == 0) throw new ApiException(404, "Record not found - it may have been deleted.");
        return Db.Rows(dt, TypeMap(e))[0];
    }

    // ---------------------------------------------------------------- save
    public static object Save(EntityDef e, Dictionary<string, object> body, string user)
    {
        if (e.ReadOnly) throw new ApiException(400, "This register is read-only.");
        if (!Auth.CanWrite(e)) throw new ApiException(403, "You do not have permission to change " + e.Title + ".");

        object raw;
        int id = 0;
        if (body.TryGetValue(e.Key, out raw) && raw != null) int.TryParse(Convert.ToString(raw, Inv), out id);

        var errors = new List<string>();
        var values = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        FieldDef pwField = null;

        foreach (var f in e.Fields)
        {
            if (f.ReadOnly) continue;
            if (f.Type == "password") { pwField = f; continue; }

            body.TryGetValue(f.Name, out raw);
            object v = ConvertValue(f, raw, errors);
            if (v == DBNull.Value)
            {
                if (f.Required) errors.Add(f.Label + " is required.");
            }
            else
            {
                if ((f.Min.HasValue || f.Max.HasValue) && (v is int || v is decimal))
                {
                    decimal d = Convert.ToDecimal(v, Inv);
                    if (f.Min.HasValue && d < f.Min.Value) errors.Add(f.Label + " must be at least " + f.Min.Value.ToString("0.###", Inv) + ".");
                    if (f.Max.HasValue && d > f.Max.Value) errors.Add(f.Label + " must not exceed " + f.Max.Value.ToString("0.###", Inv) + ".");
                }
                if (f.Options != null && Array.IndexOf(f.Options, Convert.ToString(v, Inv)) < 0)
                    errors.Add(f.Label + " has an invalid choice.");
            }
            values[f.Name] = v;
        }

        string pwd = null;
        if (pwField != null)
        {
            body.TryGetValue(pwField.Name, out raw);
            pwd = raw == null ? "" : Convert.ToString(raw, Inv);
            if (id == 0 && pwd.Length == 0) errors.Add("Password is required for a new user.");
            if (pwd.Length > 0 && pwd.Length < 8) errors.Add("Password must be at least 8 characters.");
        }

        if (errors.Count == 0) BusinessRules.Validate(e, id, values, errors);
        if (errors.Count > 0) throw new ApiException(422, "Please correct the following:", errors);

        if (pwField != null && pwd.Length > 0)
        {
            byte[] salt = Auth.NewSalt();
            values["PasswordHash"] = Auth.Hash(pwd, salt);
            values["Salt"] = Convert.ToBase64String(salt);
        }

        var ps = new List<SqlParameter>();
        var colNames = new List<string>();
        var paramNames = new List<string>();
        int i = 0;
        foreach (var kv in values)
        {
            string p = "@p" + i++;
            colNames.Add("[" + kv.Key + "]");
            paramNames.Add(p);
            ps.Add(Db.P(p, kv.Value));
        }
        ps.Add(Db.P("@__user", user));

        if (id == 0)
        {
            string sql = "INSERT INTO dbo.[" + e.Table + "] (" + string.Join(", ", colNames) + ", [CreatedBy]) OUTPUT INSERTED.[" + e.Key +
                         "] VALUES (" + string.Join(", ", paramNames) + ", @__user)";
            id = Convert.ToInt32(Db.Scalar(sql, ps.ToArray()));
            return new Dictionary<string, object> { { "id", id }, { "created", true } };
        }

        var sets = colNames.Select((c, k) => c + " = " + paramNames[k]).ToList();
        sets.Add("[ModifiedAt] = SYSDATETIME()");
        sets.Add("[ModifiedBy] = @__user");
        ps.Add(Db.P("@__id", id));
        int n = Db.Exec("UPDATE dbo.[" + e.Table + "] SET " + string.Join(", ", sets) + " WHERE [" + e.Key + "] = @__id", ps.ToArray());
        if (n == 0) throw new ApiException(404, "Record not found - it may have been deleted.");
        return new Dictionary<string, object> { { "id", id }, { "created", false } };
    }

    // ---------------------------------------------------------------- delete
    public static object Delete(EntityDef e, int id)
    {
        if (e.ReadOnly) throw new ApiException(400, "This register is read-only.");
        if (!Auth.CanDelete(e)) throw new ApiException(403, "Only Management or Admin can delete records.");
        var errors = new List<string>();
        BusinessRules.ValidateDelete(e, id, errors);
        if (errors.Count > 0) throw new ApiException(422, "This record cannot be deleted:", errors);
        int n = Db.Exec("DELETE FROM dbo.[" + e.Table + "] WHERE [" + e.Key + "] = @id", Db.P("@id", id));
        if (n == 0) throw new ApiException(404, "Record not found.");
        return new Dictionary<string, object> { { "id", id } };
    }

    // ---------------------------------------------------------------- approval workflow
    public static object Approve(EntityDef e, Dictionary<string, object> body, string user)
    {
        if (!e.Approval) throw new ApiException(400, "This register has no approval workflow.");
        if (!Auth.CanApprove()) throw new ApiException(403, "Only Management can approve or reject.");

        object raw;
        int id = 0;
        if (body.TryGetValue("id", out raw) && raw != null) int.TryParse(Convert.ToString(raw, Inv), out id);
        string status = body.TryGetValue("status", out raw) ? Convert.ToString(raw, Inv) : "";
        string remarks = body.TryGetValue("remarks", out raw) && raw != null ? Convert.ToString(raw, Inv).Trim() : "";

        if (status != "Approved" && status != "Rejected") throw new ApiException(400, "Invalid approval status.");
        if (status == "Rejected" && remarks.Length == 0) throw new ApiException(422, "Please give a reason for rejecting.", new List<string> { "Remarks are required when rejecting." });
        if (remarks.Length > 300) remarks = remarks.Substring(0, 300);

        int n = Db.Exec("UPDATE dbo.[" + e.Table + "] SET ApprovalStatus = @s, ApprovedBy = @u, ApprovedAt = SYSDATETIME(), " +
                        "ApprovalRemarks = @r, ModifiedAt = SYSDATETIME(), ModifiedBy = @u WHERE [" + e.Key + "] = @id AND ApprovalStatus = 'Pending'",
                        Db.P("@s", status), Db.P("@u", user), Db.P("@r", remarks.Length == 0 ? null : remarks), Db.P("@id", id));
        if (n == 0) throw new ApiException(409, "This record is no longer pending - it may already have been processed.");
        return new Dictionary<string, object> { { "id", id }, { "status", status } };
    }

    // ---------------------------------------------------------------- value conversion
    public static object ConvertValue(FieldDef f, object raw, List<string> errors)
    {
        if (f.Type == "bool")
        {
            if (raw is bool) return (bool)raw;
            string b = raw == null ? "" : Convert.ToString(raw, Inv).Trim().ToLowerInvariant();
            return b == "true" || b == "1" || b == "on" || b == "yes";
        }
        if (raw == null) return DBNull.Value;
        string s = Convert.ToString(raw, Inv).Trim();
        if (s.Length == 0) return DBNull.Value;
        try
        {
            switch (f.Type)
            {
                case "int":
                case "lookup":
                    return int.Parse(s, NumberStyles.Integer, Inv);
                case "decimal":
                    return decimal.Parse(s, NumberStyles.Float, Inv);
                case "date":
                    return DateTime.ParseExact(s.Length > 10 ? s.Substring(0, 10) : s, "yyyy-MM-dd", Inv, DateTimeStyles.None);
                case "datetime":
                    return DateTime.Parse(s, Inv, DateTimeStyles.None);
                case "time":
                    return TimeSpan.Parse(s, Inv);
                default:
                    return s;
            }
        }
        catch (FormatException) { errors.Add(f.Label + " has an invalid value."); }
        catch (OverflowException) { errors.Add(f.Label + " is out of range."); }
        return DBNull.Value;
    }

    static int ParseInt(string s, int fallback)
    {
        int v;
        return int.TryParse(s, NumberStyles.Integer, Inv, out v) ? v : fallback;
    }
}
````

## 18. `WineryERP/App_Code/BusinessRules.cs`

````csharp
using System;
using System.Collections.Generic;
using System.Globalization;

/// <summary>
/// Domain rules applied on top of the generic field validation:
/// tank capacity, available wine for transfers / bottling, bottle stock for dispatch,
/// store balance for issues, excise label balance, time / km ordering.
/// </summary>
public static class BusinessRules
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static object V(Dictionary<string, object> v, string name)
    {
        object o;
        return v.TryGetValue(name, out o) && o != DBNull.Value ? o : null;
    }

    static decimal D(Dictionary<string, object> v, string name)
    {
        object o = V(v, name);
        return o == null ? 0m : Convert.ToDecimal(o, Inv);
    }

    static int I(Dictionary<string, object> v, string name)
    {
        object o = V(v, name);
        return o == null ? 0 : Convert.ToInt32(o, Inv);
    }

    static string L(decimal d) { return d.ToString("#,##0.##", Inv) + " L"; }
    static string N(decimal d) { return d.ToString("#,##0.##", Inv); }
    static string Day(DateTime d) { return d.ToString("d MMM yyyy", Inv); }
    static string S(Dictionary<string, object> v, string name) { object o = V(v, name); return o == null ? null : Convert.ToString(o, Inv); }
    static void Clear(Dictionary<string, object> v, params string[] names) { foreach (var n in names) if (v.ContainsKey(n)) v[n] = DBNull.Value; }
    static int? NInt(object o) { return o == null || o is DBNull ? (int?)null : Convert.ToInt32(o, Inv); }

    static void Order(Dictionary<string, object> v, string first, string second, bool allowEqual, string message, List<string> err)
    {
        var a = V(v, first) as IComparable;
        var b = V(v, second);
        if (a == null || b == null) return;
        int c = a.CompareTo(b);
        if (c > 0 || (!allowEqual && c == 0)) err.Add(message);
    }

    static decimal VesselVolume(int vesselId, int exFill, int exTransfer, int exRun)
    {
        return Db.Dec("SELECT dbo.fn_VesselVolume(@v, @f, @t, @r)",
            Db.P("@v", vesselId), Db.P("@f", exFill), Db.P("@t", exTransfer), Db.P("@r", exRun));
    }

    static decimal Capacity(int vesselId, out string code)
    {
        var dt = Db.Query("SELECT VesselCode, CapacityLitres FROM dbo.Vessels WHERE VesselId = @v", Db.P("@v", vesselId));
        if (dt.Rows.Count == 0) { code = "?"; return 0m; }
        code = Convert.ToString(dt.Rows[0]["VesselCode"]);
        return Convert.ToDecimal(dt.Rows[0]["CapacityLitres"], Inv);
    }

    public static void Validate(EntityDef e, int id, Dictionary<string, object> v, List<string> err)
    {
        // A DG set can run past midnight, so its stop time may be "earlier" than its start time.
        if (e.Name != "DGLogs")
            Order(v, "StartTime", "EndTime", false, "End time must be after start time.", err);
        Order(v, "IssueTime", "ReturnTime", false, "Return time must be after issue time.", err);
        // Attendance: staff come IN, then go OUT. Vehicle logs: the vehicle goes OUT, then comes back IN.
        if (e.Name == "VehicleLogs")
            Order(v, "OutTime", "InTime", false, "In (return) time must be after out time.", err);
        else
            Order(v, "InTime", "OutTime", false, "Out time must be after in time.", err);
        Order(v, "StartKm", "EndKm", true, "End km cannot be less than start km.", err);
        Order(v, "StartDate", "EndDate", true, "End date cannot be before start date.", err);
        Order(v, "ReceivedDate", "ExpiryDate", false, "Expiry date must be after the date received.", err);
        Order(v, "ReceivedDate", "OpenedDate", true, "Opened date cannot be before the date received.", err);
        Order(v, "HourMeterStart", "HourMeterEnd", true, "Hour meter end cannot be less than hour meter start.", err);
        Order(v, "TempMinC", "TempMaxC", true, "Temp Min cannot be above Temp Max.", err);
        Order(v, "RHMinPct", "RHMaxPct", true, "RH Min cannot be above RH Max.", err);
        if (err.Count > 0) return;

        string code;
        switch (e.Name)
        {
            case "TankFillings":
            {
                int vessel = I(v, "VesselId");
                decimal cap = Capacity(vessel, out code);
                decimal cur = VesselVolume(vessel, id, 0, 0);
                decimal vol = D(v, "VolumeLitres");
                if (cur + vol > cap)
                    err.Add("Tank " + code + " can take only " + L(Math.Max(0, cap - cur)) + " more (capacity " + L(cap) + ", holding " + L(cur) + ").");
                break;
            }
            case "Transfers":
            {
                int from = I(v, "FromVesselId"), to = I(v, "ToVesselId");
                decimal vol = D(v, "VolumeLitres"), loss = D(v, "LossLitres");
                string op = Convert.ToString(V(v, "Operation"));
                bool inPlace = op == "Fining" || op == "Filtering";
                if (loss > vol) { err.Add("Loss cannot be more than the volume moved."); break; }
                if (from == to && !inPlace) { err.Add("From and To vessel must be different for " + op + "."); break; }

                decimal curFrom = VesselVolume(from, 0, id, 0);
                Capacity(from, out code);
                if (vol > curFrom) err.Add("Only " + L(curFrom) + " is available in " + code + ".");
                if (from != to)
                {
                    decimal cap = Capacity(to, out code);
                    decimal curTo = VesselVolume(to, 0, id, 0);
                    if (curTo + vol - loss > cap)
                        err.Add(code + " has only " + L(Math.Max(0, cap - curTo)) + " free (capacity " + L(cap) + ").");
                }
                break;
            }
            case "BottlingRuns":
            {
                int vessel = I(v, "VesselId");
                decimal vol = D(v, "VolumeUsedLitres");
                decimal cur = VesselVolume(vessel, 0, 0, id);
                Capacity(vessel, out code);
                if (vol > cur) err.Add("Only " + L(cur) + " of wine is available in " + code + ".");
                decimal bottled = I(v, "BottlesFilled") * D(v, "BottleSizeMl") / 1000m;
                if (bottled > vol * 1.02m)
                    err.Add("Bottles filled x bottle size (" + L(bottled) + ") is more than the wine used (" + L(vol) + ").");
                break;
            }
            case "Dispatches":
            {
                if (id > 0)
                {
                    string status = Convert.ToString(Db.Scalar("SELECT ApprovalStatus FROM dbo.Dispatches WHERE DispatchId = @id", Db.P("@id", id)));
                    if (status != "Pending") { err.Add("Only pending dispatches can be edited (this one is " + status + ")."); break; }
                }
                int run = I(v, "RunId");
                decimal available = Db.Dec(
                    "SELECT r.BottlesFilled - ISNULL((SELECT SUM(BottlesQty) FROM dbo.Dispatches d WHERE d.RunId = r.RunId " +
                    "AND d.ApprovalStatus <> 'Rejected' AND d.DispatchId <> @id), 0) FROM dbo.BottlingRuns r WHERE r.RunId = @run",
                    Db.P("@id", id), Db.P("@run", run));
                if (I(v, "BottlesQty") > available)
                    err.Add("Only " + available.ToString("#,##0", Inv) + " bottles are available from this run (after approved and pending dispatches).");
                break;
            }
            case "StockIssues":
            {
                int item = I(v, "ItemId");
                decimal bal = Db.Dec(
                    "SELECT ISNULL((SELECT SUM(Quantity) FROM dbo.Purchases WHERE ItemId = @i), 0) - " +
                    "ISNULL((SELECT SUM(Quantity) FROM dbo.StockIssues WHERE ItemId = @i AND IssueId <> @id), 0)",
                    Db.P("@i", item), Db.P("@id", id));
                if (D(v, "Quantity") > bal) err.Add("Only " + bal.ToString("#,##0.##", Inv) + " is in stock for this item.");
                break;
            }
            case "ExciseLabelUsage":
            {
                decimal bal = Db.Dec(
                    "SELECT ISNULL((SELECT SUM(QtyReceived) FROM dbo.ExciseLabelReceipts), 0) - " +
                    "ISNULL((SELECT SUM(QtyUsed + ISNULL(QtyDamaged, 0)) FROM dbo.ExciseLabelUsage WHERE UsageId <> @id), 0)",
                    Db.P("@id", id));
                if (I(v, "QtyUsed") + I(v, "QtyDamaged") > bal)
                    err.Add("Only " + bal.ToString("#,##0", Inv) + " excise labels are in hand.");
                break;
            }
            case "Samples":
                ValidateSample(id, v, err);
                break;

            case "LabTests":
            {
                var sm = Db.Query("SELECT SampleCode, SampledAt, BatchId, VesselId FROM dbo.Samples WHERE SampleId = @s", Db.P("@s", I(v, "SampleId")));
                if (sm.Rows.Count == 0) { err.Add("The chosen sample no longer exists."); break; }
                var r = sm.Rows[0];
                string scode = Convert.ToString(r["SampleCode"]);
                int? sBatch = NInt(r["BatchId"]), sVessel = NInt(r["VesselId"]);
                if (V(v, "BatchId") == null && sBatch.HasValue) v["BatchId"] = sBatch.Value;
                else if (V(v, "BatchId") != null && sBatch.HasValue && I(v, "BatchId") != sBatch.Value)
                    err.Add("Sample " + scode + " belongs to a different batch. Leave Batch blank to take it from the sample.");
                if (V(v, "VesselId") == null && sVessel.HasValue) v["VesselId"] = sVessel.Value;
                else if (V(v, "VesselId") != null && sVessel.HasValue && I(v, "VesselId") != sVessel.Value)
                    err.Add("Sample " + scode + " was taken from a different vessel. Leave Vessel blank to take it from the sample.");
                DateTime sampled = Convert.ToDateTime(r["SampledAt"], Inv);
                if (V(v, "TestDate") != null && Convert.ToDateTime(V(v, "TestDate"), Inv).Date < sampled.Date)
                    err.Add("Test date cannot be before the sample was taken (" + Day(sampled) + ").");
                break;
            }

            case "BrixReadings":
            {
                if (V(v, "SampleId") == null) break;
                var sm = Db.Query("SELECT SampleCode, SourceType, SectionId, RowId FROM dbo.Samples WHERE SampleId = @s", Db.P("@s", I(v, "SampleId")));
                if (sm.Rows.Count == 0) { err.Add("The chosen sample no longer exists."); break; }
                var r = sm.Rows[0];
                if (Convert.ToString(r["SourceType"]) != "Vine Row") { err.Add("A Brix reading can only be linked to a Vine Row sample."); break; }
                int? sSec = NInt(r["SectionId"]), sRow = NInt(r["RowId"]);
                if (sSec.HasValue && I(v, "SectionId") != sSec.Value) err.Add("Sample " + r["SampleCode"] + " was taken in a different section.");
                if (V(v, "RowId") == null && sRow.HasValue) v["RowId"] = sRow.Value;
                else if (sRow.HasValue && I(v, "RowId") != sRow.Value) err.Add("Sample " + r["SampleCode"] + " was taken from a different row.");
                break;
            }

            case "ReagentLots":
            {
                if (id > 0)
                {
                    decimal used = Db.Dec("SELECT ISNULL(SUM(Quantity), 0) FROM dbo.ReagentUsage WHERE LotId = @id", Db.P("@id", id));
                    if (D(v, "QtyReceived") < used) err.Add(N(used) + " has already been used from this lot; the quantity cannot be less.");
                }
                break;
            }

            case "ReagentUsage":
            {
                var lot = Db.Query(@"SELECT l.ReagentName, l.LotNo, l.ReceivedDate, l.EffectiveExpiry, l.Unit,
                                            l.QtyReceived - ISNULL((SELECT SUM(Quantity) FROM dbo.ReagentUsage WHERE LotId = l.LotId AND UsageId <> @id), 0) AS Balance
                                     FROM dbo.ReagentLots l WHERE l.LotId = @l", Db.P("@l", I(v, "LotId")), Db.P("@id", id));
                if (lot.Rows.Count == 0) { err.Add("The chosen reagent lot no longer exists."); break; }
                var r = lot.Rows[0];
                DateTime use = Convert.ToDateTime(V(v, "UseDate"), Inv).Date;
                DateTime expiry = Convert.ToDateTime(r["EffectiveExpiry"], Inv).Date;
                string name = r["ReagentName"] + " lot " + r["LotNo"];
                if (use > expiry) err.Add(name + " expired on " + Day(expiry) + " and must not be used. Discard it and use a new lot.");
                if (use < Convert.ToDateTime(r["ReceivedDate"], Inv).Date) err.Add("The date is before " + name + " was received.");
                decimal bal = Convert.ToDecimal(r["Balance"], Inv);
                if (D(v, "Quantity") > bal) err.Add("Only " + N(bal) + " " + r["Unit"] + " of " + name + " is left.");
                break;
            }

            case "MeterReadings":
            {
                if (Convert.ToBoolean(V(v, "MeterReset") ?? false)) break;
                int meter = I(v, "MeterId");
                DateTime dt = Convert.ToDateTime(V(v, "ReadingDate"), Inv).Date;
                decimal reading = D(v, "ReadingKwh");
                var prev = Db.Query("SELECT TOP 1 ReadingDate, ReadingKwh FROM dbo.MeterReadings WHERE MeterId = @m AND ReadingDate < @d AND ReadingId <> @id ORDER BY ReadingDate DESC",
                                    Db.P("@m", meter), Db.P("@d", dt), Db.P("@id", id));
                if (prev.Rows.Count > 0 && reading < Convert.ToDecimal(prev.Rows[0]["ReadingKwh"], Inv))
                    err.Add("Reading " + N(reading) + " is lower than the previous reading " + N(Convert.ToDecimal(prev.Rows[0]["ReadingKwh"], Inv)) +
                            " on " + Day(Convert.ToDateTime(prev.Rows[0]["ReadingDate"], Inv)) + ". If the meter was replaced or rolled over, tick 'Meter replaced / reset to zero'.");
                var next = Db.Query("SELECT TOP 1 ReadingDate, ReadingKwh, MeterReset FROM dbo.MeterReadings WHERE MeterId = @m AND ReadingDate > @d AND ReadingId <> @id ORDER BY ReadingDate",
                                    Db.P("@m", meter), Db.P("@d", dt), Db.P("@id", id));
                if (next.Rows.Count > 0 && !Convert.ToBoolean(next.Rows[0]["MeterReset"]) && reading > Convert.ToDecimal(next.Rows[0]["ReadingKwh"], Inv))
                    err.Add("Reading " + N(reading) + " is higher than the later reading " + N(Convert.ToDecimal(next.Rows[0]["ReadingKwh"], Inv)) +
                            " on " + Day(Convert.ToDateTime(next.Rows[0]["ReadingDate"], Inv)) + ".");
                break;
            }

            case "DGLogs":
            {
                int gen = I(v, "GeneratorId");
                if (Convert.ToString(Db.Scalar("SELECT SourceType FROM dbo.Generators WHERE GeneratorId = @g", Db.P("@g", gen))) != "DG Set")
                { err.Add("Choose a DG set, not a solar plant."); break; }
                var last = Db.Query(@"SELECT TOP 1 LogDate, HourMeterEnd FROM dbo.DGLogs
                                      WHERE GeneratorId = @g AND DGLogId <> @id AND (LogDate < @d OR (LogDate = @d AND DGLogId < @id2))
                                      ORDER BY LogDate DESC, DGLogId DESC",
                                    Db.P("@g", gen), Db.P("@id", id), Db.P("@d", V(v, "LogDate")), Db.P("@id2", id == 0 ? int.MaxValue : id));
                if (last.Rows.Count > 0 && D(v, "HourMeterStart") < Convert.ToDecimal(last.Rows[0]["HourMeterEnd"], Inv))
                    err.Add("Hour meter start " + N(D(v, "HourMeterStart")) + " is below the last recorded end reading " +
                            N(Convert.ToDecimal(last.Rows[0]["HourMeterEnd"], Inv)) + " on " + Day(Convert.ToDateTime(last.Rows[0]["LogDate"], Inv)) + ".");
                break;
            }

            case "SolarLogs":
            {
                if (Convert.ToString(Db.Scalar("SELECT SourceType FROM dbo.Generators WHERE GeneratorId = @g", Db.P("@g", I(v, "GeneratorId")))) != "Solar Plant")
                    err.Add("Choose a solar plant, not a DG set.");
                if (V(v, "ExportKwh") != null && D(v, "ExportKwh") > D(v, "GenerationKwh"))
                    err.Add("Exported kWh cannot be more than the generation.");
                break;
            }
        }
    }

    /// <summary>
    /// Sample Register: keeps only the source fields that match the source type, checks them,
    /// fills the batch from the tank / barrel / run, and numbers the sample if no ID was typed.
    /// </summary>
    static void ValidateSample(int id, Dictionary<string, object> v, List<string> err)
    {
        string src = S(v, "SourceType");
        if (src != "Vine Row") Clear(v, "SectionId", "RowId");
        if (src != "Tank" && src != "Barrel") Clear(v, "VesselId");
        if (src != "Bottle") Clear(v, "RunId");

        if (src == "Vine Row")
        {
            if (V(v, "SectionId") == null || V(v, "RowId") == null) { err.Add("Choose the section and row the sample was taken from."); return; }
            int sec = Convert.ToInt32(Db.Scalar("SELECT SectionId FROM dbo.VineyardRows WHERE RowId = @r", Db.P("@r", I(v, "RowId"))));
            if (sec != I(v, "SectionId")) err.Add("That row is not in the chosen section.");
        }
        else if (src == "Tank" || src == "Barrel")
        {
            if (V(v, "VesselId") == null) { err.Add("Choose the " + src.ToLowerInvariant() + " the sample was taken from."); return; }
            var ves = Db.Query("SELECT VesselCode, VesselType, CurrentLitres, CurrentBatch FROM dbo.vw_VesselStatus WHERE VesselId = @v", Db.P("@v", I(v, "VesselId")));
            if (ves.Rows.Count == 0) { err.Add("The chosen vessel no longer exists."); return; }
            bool barrel = Convert.ToString(ves.Rows[0]["VesselType"]) == "Oak Barrel";
            if (src == "Barrel" && !barrel) err.Add(ves.Rows[0]["VesselCode"] + " is not a barrel. Choose Source = Tank.");
            if (src == "Tank" && barrel) err.Add(ves.Rows[0]["VesselCode"] + " is a barrel. Choose Source = Barrel.");
            if (V(v, "BatchId") == null && !(ves.Rows[0]["CurrentBatch"] is DBNull))
            {
                object b = Db.Scalar("SELECT BatchId FROM dbo.Batches WHERE BatchCode = @c", Db.P("@c", ves.Rows[0]["CurrentBatch"]));
                if (b != null) v["BatchId"] = Convert.ToInt32(b, Inv);
            }
        }
        else if (src == "Bottle")
        {
            if (V(v, "RunId") == null) { err.Add("Choose the bottling run the bottle came from."); return; }
            int runBatch = Convert.ToInt32(Db.Scalar("SELECT BatchId FROM dbo.BottlingRuns WHERE RunId = @r", Db.P("@r", I(v, "RunId"))));
            if (V(v, "BatchId") == null) v["BatchId"] = runBatch;
            else if (I(v, "BatchId") != runBatch) err.Add("That bottling run is from a different batch. Leave Batch blank to take it from the run.");
        }

        if (err.Count == 0 && string.IsNullOrWhiteSpace(S(v, "SampleCode")))
        {
            DateTime at = V(v, "SampledAt") == null ? DateTime.Now : Convert.ToDateTime(V(v, "SampledAt"), Inv);
            string prefix = "SMP-" + at.Year.ToString(Inv) + "-";
            object max = Db.Scalar(@"SELECT MAX(TRY_CAST(SUBSTRING(SampleCode, LEN(@p) + 1, 10) AS INT)) FROM dbo.Samples
                                     WHERE SampleCode LIKE @p + '%' AND SampleId <> @id", Db.P("@p", prefix), Db.P("@id", id));
            int next = (max == null ? 0 : Convert.ToInt32(max, Inv)) + 1;
            v["SampleCode"] = prefix + next.ToString("0000", Inv);
        }
    }

    public static void ValidateDelete(EntityDef e, int id, List<string> err)
    {
        if (e.Name == "Dispatches" && !Auth.IsAdmin)
        {
            string status = Convert.ToString(Db.Scalar("SELECT ApprovalStatus FROM dbo.Dispatches WHERE DispatchId = @id", Db.P("@id", id)));
            if (status == "Approved") err.Add("Approved dispatches can only be deleted by an Admin.");
        }
        if (e.Name == "Users")
        {
            string name = Convert.ToString(Db.Scalar("SELECT Username FROM dbo.Users WHERE UserId = @id", Db.P("@id", id)));
            if (string.Equals(name, Auth.UserName, StringComparison.OrdinalIgnoreCase)) err.Add("You cannot delete your own account.");
        }
    }
}
````

## 19. `WineryERP/App_Code/DashboardService.cs`

````csharp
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
````

## 20. `WineryERP/App_Code/PhotoEntry.cs`

````csharp
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Hosting;
using System.Web.Script.Serialization;

/// <summary>
/// Photo entry: a user photographs a paper register or data sheet; an AI vision model
/// reads it and returns one entry per line, already mapped to the register's fields.
/// Normalise and SaveAll are shared with Excel import (ExcelImport.cs).
/// Nothing is saved until the user has checked the entries in the review grid.
///
/// Settings (Web.config appSettings, all optional except the API key):
///   PhotoEntry.ApiKey        Anthropic API key (or set the ANTHROPIC_API_KEY environment variable)
///   PhotoEntry.Model         default claude-sonnet-5-5
///   PhotoEntry.ApiVersion    default 2026-10-21
///   PhotoEntry.Endpoint      default https://api.anthropic.com/v1/messages
///   PhotoEntry.MaxPages      default 6
///   PhotoEntry.MaxTokens     default 16000
///   PhotoEntry.TimeoutSeconds default 240
///   PhotoEntry.KeepPhotos    default true  (photos kept under PhotoFolder for audit)
///   PhotoEntry.PhotoFolder   default ~/App_Data/PhotoEntry
///   PhotoEntry.DateOrder     default DMY   (how 03/04/2026 is read: DMY = 3 April, MDY = 4 March)
/// </summary>
public static class PhotoEntry
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    const int MaxImageBytes = 7 * 1024 * 1024;     // per page, before base64 (API limit is 10 MB base64)
    const int MaxLookupItems = 400;

    // ------------------------------------------------------------------ settings
    static string Setting(string name, string fallback)
    {
        string v = ConfigurationManager.AppSettings["PhotoEntry." + name];
        return string.IsNullOrWhiteSpace(v) ? fallback : v.Trim();
    }

    static int SettingInt(string name, int fallback)
    {
        int v;
        return int.TryParse(Setting(name, ""), NumberStyles.Integer, Inv, out v) && v > 0 ? v : fallback;
    }

    public static string ApiKey
    {
        get
        {
            string k = Setting("ApiKey", "");
            if (k.Length == 0) k = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY") ?? "";
            return k.Trim();
        }
    }

    public static bool IsConfigured { get { return ApiKey.Length > 0; } }
    public static string Model { get { return Setting("Model", "claude-sonnet-5-5"); } }
    public static int MaxPages { get { return SettingInt("MaxPages", 6); } }
    static bool KeepPhotos { get { return !string.Equals(Setting("KeepPhotos", "true"), "false", StringComparison.OrdinalIgnoreCase); } }
    static bool DayFirst { get { return !string.Equals(Setting("DateOrder", "DMY"), "MDY", StringComparison.OrdinalIgnoreCase); } }

    /// <summary>Registers photo entry is offered on: writable, not user accounts.</summary>
    public static bool Supports(EntityDef e)
    {
        return e != null && !e.ReadOnly && !e.AdminOnly && WritableFields(e).Count > 0;
    }

    public static List<FieldDef> WritableFields(EntityDef e)
    {
        return e.Fields.Where(f => !f.ReadOnly && f.Type != "password").ToList();
    }

    // ------------------------------------------------------------------ read photos
    public class Page { public string MediaType; public byte[] Bytes; }

    public static object Read(EntityDef e, Dictionary<string, object> body, string user)
    {
        if (!Supports(e)) throw new ApiException(400, "Photo entry is not available for " + e.Title + ".");
        if (!Auth.CanWrite(e)) throw new ApiException(403, "You do not have permission to add to " + e.Title + ".");
        if (!IsConfigured)
            throw new ApiException(503, "Photo entry is not set up yet. Ask the administrator to add the AI service key (PhotoEntry.ApiKey) in Web.config.");

        var pages = ParsePages(body);
        var lookups = LoadLookups(e);
        var sw = Stopwatch.StartNew();

        int scanId = Convert.ToInt32(Db.Scalar(
            "INSERT INTO dbo.ScanLogs (EntityName, EntityTitle, PageCount, Model, Status, ScannedBy, ScannedAt, CreatedBy) " +
            "OUTPUT INSERTED.ScanId VALUES (@e, @t, @p, @m, 'Reading', @u, SYSDATETIME(), @u)",
            Db.P("@e", e.Name), Db.P("@t", e.Title), Db.P("@p", pages.Count), Db.P("@m", Model), Db.P("@u", user)));

        string files = KeepPhotos ? SavePhotos(scanId, pages) : null;
        try
        {
            string requestJson = BuildRequest(e, lookups, pages);
            int inTok, outTok;
            string answer = CallModel(requestJson, out inTok, out outTok);
            var parsed = ParseAnswer(answer);
            var entries = Normalise(e, lookups, parsed);
            string notes = Convert.ToString(Get(parsed, "page_notes") ?? "", Inv);

            Db.Exec("UPDATE dbo.ScanLogs SET Status = 'Read', PhotoFiles = @f, EntriesFound = @n, Notes = @notes, InputTokens = @it, OutputTokens = @ot, " +
                    "DurationMs = @ms, ModifiedAt = SYSDATETIME(), ModifiedBy = @u WHERE ScanId = @id",
                Db.P("@f", files), Db.P("@n", entries.Count), Db.P("@notes", Trunc(notes, 2000)), Db.P("@it", inTok), Db.P("@ot", outTok),
                Db.P("@ms", (int)sw.ElapsedMilliseconds), Db.P("@u", user), Db.P("@id", scanId));

            return new Dictionary<string, object>
            {
                { "scanId", scanId }, { "entries", entries }, { "notes", notes }, { "pages", pages.Count },
                { "photosKept", files != null }, { "seconds", Math.Round(sw.Elapsed.TotalSeconds, 1) }
            };
        }
        catch (Exception ex)
        {
            Db.Exec("UPDATE dbo.ScanLogs SET Status = 'Failed', PhotoFiles = @f, ErrorMessage = @m, DurationMs = @ms, ModifiedAt = SYSDATETIME(), ModifiedBy = @u WHERE ScanId = @id",
                Db.P("@f", files), Db.P("@m", Trunc(ex.Message, 1000)), Db.P("@ms", (int)sw.ElapsedMilliseconds), Db.P("@u", user), Db.P("@id", scanId));
            if (ex is ApiException) throw;
            throw new ApiException(502, "The photo could not be read: " + ex.Message);
        }
    }

    static List<Page> ParsePages(Dictionary<string, object> body)
    {
        object raw;
        var list = body.TryGetValue("images", out raw) ? raw as System.Collections.ArrayList : null;
        if (list == null || list.Count == 0) throw new ApiException(400, "Take or choose at least one photo.");
        if (list.Count > MaxPages) throw new ApiException(400, "Up to " + MaxPages + " photos can be read at a time.");

        var pages = new List<Page>();
        foreach (object o in list)
        {
            var d = o as Dictionary<string, object>;
            if (d == null) throw new ApiException(400, "Invalid photo.");
            string type = Convert.ToString(Get(d, "mediaType") ?? "image/jpeg", Inv).ToLowerInvariant();
            if (type != "image/jpeg" && type != "image/png" && type != "image/webp")
                throw new ApiException(400, "Photos must be JPEG, PNG or WebP.");
            byte[] bytes;
            try { bytes = Convert.FromBase64String(Convert.ToString(Get(d, "data") ?? "", Inv)); }
            catch (FormatException) { throw new ApiException(400, "A photo could not be decoded. Please take it again."); }
            if (bytes.Length == 0) throw new ApiException(400, "A photo is empty. Please take it again.");
            if (bytes.Length > MaxImageBytes) throw new ApiException(400, "A photo is larger than 7 MB. Take it at a lower resolution.");
            pages.Add(new Page { MediaType = type, Bytes = bytes });
        }
        return pages;
    }

    static string SavePhotos(int scanId, List<Page> pages)
    {
        string root = HostingEnvironment.MapPath(Setting("PhotoFolder", "~/App_Data/PhotoEntry"));
        if (root == null) return null;
        string rel = DateTime.Now.ToString("yyyy'/'MM", Inv);
        string dir = Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(dir);
        var names = new List<string>();
        for (int i = 0; i < pages.Count; i++)
        {
            string ext = pages[i].MediaType == "image/png" ? ".png" : pages[i].MediaType == "image/webp" ? ".webp" : ".jpg";
            string name = "scan" + scanId.ToString("000000", Inv) + "-p" + (i + 1) + ext;
            File.WriteAllBytes(Path.Combine(dir, name), pages[i].Bytes);
            names.Add(rel + "/" + name);
        }
        return string.Join(";", names);
    }

    /// <summary>Full path of a stored photo page (1-based), or null.</summary>
    public static string PhotoPath(string photoFiles, int page)
    {
        if (string.IsNullOrEmpty(photoFiles)) return null;
        string[] parts = photoFiles.Split(';');
        if (page < 1 || page > parts.Length) return null;
        string rel = parts[page - 1];
        if (rel.Contains("..")) return null;
        string root = HostingEnvironment.MapPath(Setting("PhotoFolder", "~/App_Data/PhotoEntry"));
        return root == null ? null : Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
    }

    // ------------------------------------------------------------------ lookups
    class Choice { public int Id; public string Text; public string Parent; }

    /// <summary>The register's dropdown choices, for Normalise (used by Excel import too).</summary>
    public static object LoadLookupsFor(EntityDef e) { return LoadLookups(e); }

    static Dictionary<string, List<Choice>> LoadLookups(EntityDef e)
    {
        var map = new Dictionary<string, List<Choice>>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in WritableFields(e))
        {
            if (f.Lookup == null || map.ContainsKey(f.Lookup)) continue;
            var rows = (List<Dictionary<string, object>>)EntityService.Lookup(f.Lookup);
            map[f.Lookup] = rows.Select(r => new Choice
            {
                Id = Convert.ToInt32(r["Id"], Inv),
                Text = Convert.ToString(r["Text"], Inv),
                Parent = r["ParentId"] == null ? null : Convert.ToString(r["ParentId"], Inv)
            }).ToList();
        }
        return map;
    }

    // ------------------------------------------------------------------ request
    static string FieldGuide(FieldDef f, Dictionary<string, List<Choice>> lookups)
    {
        switch (f.Type)
        {
            case "date": return "a date, written as YYYY-MM-DD";
            case "datetime": return "a date and time, written as YYYY-MM-DD HH:MM (24-hour)";
            case "time": return "a time, written as HH:MM (24-hour)";
            case "int": return "a whole number, digits only";
            case "decimal": return "a number, digits and a decimal point only (no units, no thousands separators)";
            case "bool": return "\"yes\" or \"no\"";
            case "lookup":
                return "one of the choices listed below for " + f.Name + ": answer \"id:<number>\" for the choice it matches, " +
                       "or, if none clearly matches, the text exactly as written";
            default:
                if (f.Options != null) return "one of: " + string.Join(" | ", f.Options) + " (map abbreviations such as P, A or HD to the full value)";
                return "text as written";
        }
    }

    static string BuildRequest(EntityDef e, Dictionary<string, List<Choice>> lookups, List<Page> pages)
    {
        var fields = WritableFields(e);
        var text = new StringBuilder();
        text.AppendLine("These photos show a paper register or data sheet from a winery and vineyard estate in India.");
        text.AppendLine("Read every entry on them and convert each entry into one record for the register \"" + e.Title + "\".");
        text.AppendLine("Register purpose: " + e.Description);
        text.AppendLine("Today's date is " + DateTime.Today.ToString("yyyy-MM-dd", Inv) + ". Handwritten dates are usually day first (DD/MM/YYYY).");
        text.AppendLine();
        text.AppendLine("Fields of one record (use these names exactly in \"values\"):");
        foreach (var f in fields)
        {
            text.Append("- ").Append(f.Name).Append(" (").Append(f.Label).Append(f.Required ? ", required" : "").Append("): ")
                .AppendLine(FieldGuide(f, lookups));
            if (!string.IsNullOrEmpty(f.Hint)) text.Append("    note: ").AppendLine(f.Hint);
        }
        foreach (var f in fields.Where(x => x.Lookup != null))
        {
            List<Choice> list;
            if (!lookups.TryGetValue(f.Lookup, out list) || list.Count == 0) continue;
            text.AppendLine();
            text.AppendLine("Choices for " + f.Name + ":");
            foreach (var c in list.Take(MaxLookupItems)) text.Append("  id:").Append(c.Id).Append(" = ").AppendLine(c.Text);
            if (list.Count > MaxLookupItems) text.AppendLine("  (more exist: if the entry is not listed, give the text as written)");
        }
        text.AppendLine();
        text.AppendLine("Rules:");
        text.AppendLine("1. One record per line or entry of the register. Keep the order of the paper, page by page.");
        text.AppendLine("2. A value written once for the whole sheet (date, section, supervisor, tank in a heading) applies to every record on that sheet.");
        text.AppendLine("3. Skip headings, column titles, totals, signatures, blank lines and entries that are struck out.");
        text.AppendLine("4. Never invent a value. If a field is not on the paper or cannot be read, give an empty string.");
        text.AppendLine("5. Put a field's name in uncertain_fields whenever you are not sure of its value (unclear handwriting, overwriting, a guessed choice).");
        text.AppendLine("6. Use \"note\" for anything about one entry the user should check, and \"page_notes\" for the sheet as a whole. Keep notes short.");
        text.AppendLine("7. If the photos are not a register of this kind, return no entries and say so in page_notes.");

        // Schema: every value is a string, so no field can fail on a type; the server converts them.
        var valueProps = new Dictionary<string, object>();
        foreach (var f in fields)
            valueProps[f.Name] = new Dictionary<string, object> { { "type", "string" }, { "description", f.Label + ": " + FieldGuide(f, lookups) } };
        var entrySchema = new Dictionary<string, object>
        {
            { "type", "object" },
            { "properties", new Dictionary<string, object>
                {
                    { "values", new Dictionary<string, object> {
                        { "type", "object" }, { "properties", valueProps },
                        { "required", fields.Select(f => f.Name).ToArray() }, { "additionalProperties", false } } },
                    { "uncertain_fields", new Dictionary<string, object> {
                        { "type", "array" }, { "items", new Dictionary<string, object> { { "type", "string" }, { "enum", fields.Select(f => f.Name).ToArray() } } } } },
                    { "note", new Dictionary<string, object> { { "type", "string" } } }
                } },
            { "required", new[] { "values", "uncertain_fields", "note" } },
            { "additionalProperties", false }
        };
        var schema = new Dictionary<string, object>
        {
            { "type", "object" },
            { "properties", new Dictionary<string, object>
                {
                    { "entries", new Dictionary<string, object> { { "type", "array" }, { "items", entrySchema } } },
                    { "page_notes", new Dictionary<string, object> { { "type", "string" } } }
                } },
            { "required", new[] { "entries", "page_notes" } },
            { "additionalProperties", false }
        };

        var content = new List<object>();
        foreach (var p in pages)
            content.Add(new Dictionary<string, object>
            {
                { "type", "image" },
                { "source", new Dictionary<string, object> { { "type", "base64" }, { "media_type", p.MediaType }, { "data", Convert.ToBase64String(p.Bytes) } } }
            });
        content.Add(new Dictionary<string, object> { { "type", "text" }, { "text", text.ToString() } });

        var request = new Dictionary<string, object>
        {
            { "model", Model },
            { "max_tokens", SettingInt("MaxTokens", 16000) },
            { "system", "You transcribe handwritten and printed estate registers into structured records for data entry. " +
                        "Accuracy matters more than completeness: leave a value empty rather than guess, and flag doubtful values." },
            { "messages", new object[] { new Dictionary<string, object> { { "role", "user" }, { "content", content } } } },
            { "output_config", new Dictionary<string, object> {
                { "format", new Dictionary<string, object> { { "type", "json_schema" }, { "schema", schema } } } } }
        };
        return new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(request);
    }

    // ------------------------------------------------------------------ call the model
    static string CallModel(string json, out int inputTokens, out int outputTokens)
    {
        inputTokens = 0; outputTokens = 0;
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        var req = (HttpWebRequest)WebRequest.Create(Setting("Endpoint", "https://api.anthropic.com/v1/messages"));
        req.Method = "POST";
        req.ContentType = "application/json";
        req.Headers["x-api-key"] = ApiKey;
        req.Headers["anthropic-version"] = Setting("ApiVersion", "2026-10-21");
        req.Timeout = SettingInt("TimeoutSeconds", 240) * 1000;
        req.ReadWriteTimeout = req.Timeout;
        byte[] payload = Encoding.UTF8.GetBytes(json);
        req.ContentLength = payload.Length;

        string body;
        int status;
        try
        {
            using (var s = req.GetRequestStream()) s.Write(payload, 0, payload.Length);
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var r = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
            { status = (int)resp.StatusCode; body = r.ReadToEnd(); }
        }
        catch (WebException ex)
        {
            var resp = ex.Response as HttpWebResponse;
            if (resp == null)
                throw new ApiException(504, ex.Status == WebExceptionStatus.Timeout
                    ? "The AI service took too long. Try fewer pages at a time."
                    : "Cannot reach the AI service (" + ex.Status + "). Check the server's internet connection.");
            using (var r = new StreamReader(resp.GetResponseStream(), Encoding.UTF8)) body = r.ReadToEnd();
            status = (int)resp.StatusCode;
        }

        var js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        Dictionary<string, object> doc = null;
        try { doc = js.Deserialize<Dictionary<string, object>>(body); } catch { }

        if (status != 200)
        {
            string detail = "";
            var err = doc == null ? null : Get(doc, "error") as Dictionary<string, object>;
            if (err != null) detail = Convert.ToString(Get(err, "message") ?? "", Inv);
            switch (status)
            {
                case 401: throw new ApiException(502, "The AI service rejected the API key. Ask the administrator to check PhotoEntry.ApiKey.");
                case 403: throw new ApiException(502, "The AI service refused the request (permission). " + detail);
                case 413: throw new ApiException(400, "The photos are too large. Take them again at a lower resolution, or send fewer pages.");
                case 429: throw new ApiException(503, "The AI service is busy (rate limit). Wait a minute and try again.");
                case 529:
                case 503: throw new ApiException(503, "The AI service is overloaded right now. Try again in a few minutes.");
                default: throw new ApiException(502, "The AI service returned an error (" + status + "). " + detail);
            }
        }
        if (doc == null) throw new ApiException(502, "The AI service returned an unreadable answer.");

        var usage = Get(doc, "usage") as Dictionary<string, object>;
        if (usage != null)
        {
            inputTokens = Convert.ToInt32(Get(usage, "input_tokens") ?? 0, Inv);
            outputTokens = Convert.ToInt32(Get(usage, "output_tokens") ?? 0, Inv);
        }
        string stop = Convert.ToString(Get(doc, "stop_reason") ?? "", Inv);
        if (stop == "max_tokens") throw new ApiException(422, "The sheet has more entries than can be read at once. Photograph fewer pages at a time.");
        if (stop == "refusal") throw new ApiException(422, "The AI service declined to read these photos.");

        var blocks = Get(doc, "content") as System.Collections.ArrayList;
        if (blocks != null)
            foreach (object b in blocks)
            {
                var bd = b as Dictionary<string, object>;
                if (bd != null && Convert.ToString(Get(bd, "type"), Inv) == "text") return Convert.ToString(Get(bd, "text"), Inv);
            }
        throw new ApiException(502, "The AI service returned no entries.");
    }

    static Dictionary<string, object> ParseAnswer(string text)
    {
        try
        {
            var d = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Deserialize<Dictionary<string, object>>(text);
            if (d != null) return d;
        }
        catch { }
        throw new ApiException(502, "The AI service's answer could not be understood. Please try again.");
    }

    // ------------------------------------------------------------------ normalisation
    /// <summary>Turns the model's strings into form values; flags anything doubtful. Public for testing.</summary>
    public static List<Dictionary<string, object>> Normalise(EntityDef e, object lookupsObj, Dictionary<string, object> parsed)
    {
        var lookups = (Dictionary<string, List<Choice>>)lookupsObj;
        var result = new List<Dictionary<string, object>>();
        var entries = Get(parsed, "entries") as System.Collections.ArrayList;
        if (entries == null) return result;
        var fields = WritableFields(e);

        foreach (object o in entries)
        {
            var en = o as Dictionary<string, object>;
            if (en == null) continue;
            var raw = Get(en, "values") as Dictionary<string, object> ?? new Dictionary<string, object>();
            var uncertain = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var flagged = Get(en, "uncertain_fields") as System.Collections.ArrayList;
            if (flagged != null) foreach (object x in flagged) uncertain.Add(Convert.ToString(x, Inv));

            var values = new Dictionary<string, object>();
            var readAs = new Dictionary<string, object>();
            bool any = false;
            foreach (var f in fields)
            {
                string s = (Convert.ToString(Get(raw, f.Name) ?? "", Inv) ?? "").Trim();
                if (s.Length == 0) { values[f.Name] = f.Type == "bool" ? (object)false : null; continue; }
                any = true;
                bool ok;
                object v = Convert1(f, s, lookups, values, out ok);
                values[f.Name] = v;
                if (!ok) { uncertain.Add(f.Name); readAs[f.Name] = s; }
                else if (f.Type == "lookup" && !s.StartsWith("id:", StringComparison.OrdinalIgnoreCase)) readAs[f.Name] = s;
            }
            if (!any) continue;

            // A season / year field left blank: take the year of the register's main date.
            foreach (var f in fields.Where(x => x.Type == "int" && x.Default == "year"))
            {
                if (values[f.Name] != null) continue;
                object dv;
                if (e.DateField != null && values.TryGetValue(e.DateField, out dv) && dv is string && ((string)dv).Length >= 4)
                { values[f.Name] = ((string)dv).Substring(0, 4); uncertain.Add(f.Name); }
            }

            var item = new Dictionary<string, object>
            {
                { "values", values },
                { "uncertain", uncertain.Where(n => fields.Any(f => string.Equals(f.Name, n, StringComparison.OrdinalIgnoreCase))).ToList() },
                { "readAs", readAs },
                { "note", Convert.ToString(Get(en, "note") ?? "", Inv) }
            };
            object srcRow = Get(en, "row");                  // Excel import: the row number in the file
            if (srcRow != null) item["row"] = srcRow;
            result.Add(item);
        }
        return result;
    }

    static object Convert1(FieldDef f, string s, Dictionary<string, List<Choice>> lookups, Dictionary<string, object> rowSoFar, out bool ok)
    {
        ok = true;
        switch (f.Type)
        {
            case "int":
            case "decimal":
            {
                string n = CleanNumber(s);
                decimal d;
                if (n == null || !decimal.TryParse(n, NumberStyles.Float, Inv, out d)) { ok = false; return null; }
                if (f.Type == "int" && d != Math.Round(d)) ok = false;
                if ((f.Min.HasValue && d < f.Min.Value) || (f.Max.HasValue && d > f.Max.Value)) ok = false;
                return f.Type == "int" ? Math.Round(d).ToString("0", Inv) : d.ToString("0.###", Inv);
            }
            case "date":
            {
                DateTime d;
                if (!ParseDate(s, out d)) { ok = false; return null; }
                if (d > DateTime.Today.AddDays(1) || d < DateTime.Today.AddYears(-5)) ok = false;
                return d.ToString("yyyy-MM-dd", Inv);
            }
            case "datetime":
            {
                DateTime d; TimeSpan t;
                string datePart = s, timePart = null;
                var m = Regex.Match(s, @"^(.*?)[\sT]+(\d{1,2}[:.]\d{2}\s*(?:[ap]\.?m\.?)?|\d{1,2}\s*[ap]\.?m\.?)$", RegexOptions.IgnoreCase);
                if (m.Success) { datePart = m.Groups[1].Value; timePart = m.Groups[2].Value; }
                if (!ParseDate(datePart, out d)) { ok = false; return null; }
                if (timePart == null || !ParseTime(timePart, out t)) { t = TimeSpan.Zero; ok = false; }
                if (d > DateTime.Today.AddDays(1)) ok = false;
                return d.Add(t).ToString("yyyy-MM-dd'T'HH:mm", Inv);
            }
            case "time":
            {
                TimeSpan t;
                if (!ParseTime(s, out t)) { ok = false; return null; }
                return new DateTime(2000, 1, 1).Add(t).ToString("HH:mm", Inv);
            }
            case "bool":
            {
                string b = s.ToLowerInvariant();
                if (b == "yes" || b == "y" || b == "true" || b == "1" || b == "✓" || b == "✔" || b == "tick" || b == "ok") return true;
                if (b == "no" || b == "n" || b == "false" || b == "0" || b == "x" || b == "-") return false;
                ok = false; return false;
            }
            case "lookup":
            {
                List<Choice> list;
                if (!lookups.TryGetValue(f.Lookup, out list)) { ok = false; return null; }
                string parent = null;
                object pv;
                if (f.DependsOn != null && rowSoFar.TryGetValue(f.DependsOn, out pv) && pv != null) parent = Convert.ToString(pv, Inv);
                var candidates = parent == null ? list : list.Where(c => c.Parent == null || c.Parent == parent).ToList();
                var mId = Regex.Match(s, @"^id\s*:\s*(\d+)$", RegexOptions.IgnoreCase);
                if (mId.Success)
                {
                    int id = int.Parse(mId.Groups[1].Value, Inv);
                    if (candidates.Any(c => c.Id == id)) return id.ToString(Inv);
                    ok = false; return null;
                }
                bool exact;
                var hit = MatchChoice(s, candidates, out exact);
                if (hit == null) { ok = false; return null; }
                if (!exact) ok = false;
                return hit.Id.ToString(Inv);
            }
            default:
            {
                if (f.Options != null)
                {
                    string opt = MatchOption(s, f.Options);
                    if (opt == null) { ok = false; return null; }
                    return opt;
                }
                return s;
            }
        }
    }

    public static string CleanNumber(string s)
    {
        string t = s.Replace("−", "-").Replace(",", "").Replace(" ", "");
        var m = Regex.Match(t, @"-?\d+(\.\d+)?");
        if (!m.Success) return null;
        // Two separate numbers ("12 / 15") are ambiguous.
        if (Regex.Matches(t, @"\d+(\.\d+)?").Count > 1 && !Regex.IsMatch(t, @"^-?\d+(\.\d+)?[^\d]*$")) return null;
        return m.Value;
    }

    public static bool ParseDate(string s, out DateTime d)
    {
        s = s.Trim().TrimEnd('.');
        string[] iso = { "yyyy-MM-dd", "yyyy-M-d", "yyyy/MM/dd" };
        if (DateTime.TryParseExact(s, iso, Inv, DateTimeStyles.None, out d)) return true;

        var m = Regex.Match(s, @"^(\d{1,2})\s*[/\-.]\s*(\d{1,2})(?:\s*[/\-.]\s*(\d{2,4}))?$");
        if (m.Success)
        {
            int a = int.Parse(m.Groups[1].Value, Inv), b = int.Parse(m.Groups[2].Value, Inv);
            int y = m.Groups[3].Success ? int.Parse(m.Groups[3].Value, Inv) : DateTime.Today.Year;
            if (y < 100) y += 2000;
            int day = DayFirst ? a : b, month = DayFirst ? b : a;
            if (month > 12 && day <= 12) { int t = day; day = month; month = t; }
            if (month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(Math.Max(1, Math.Min(9999, y)), month)) { d = default(DateTime); return false; }
            d = new DateTime(y, month, day);
            return true;
        }
        string[] named = { "d MMM yyyy", "d MMMM yyyy", "d-MMM-yyyy", "d-MMM-yy", "d MMM yy", "MMM d yyyy", "MMMM d yyyy", "d MMM", "d MMMM" };
        string cleaned = Regex.Replace(s, @"(\d)(st|nd|rd|th)\b", "$1", RegexOptions.IgnoreCase).Replace(",", " ");
        cleaned = Regex.Replace(cleaned, @"\s+", " ").Trim();
        return DateTime.TryParseExact(cleaned, named, Inv, DateTimeStyles.AllowWhiteSpaces, out d);
    }

    public static bool ParseTime(string s, out TimeSpan t)
    {
        t = TimeSpan.Zero;
        var m = Regex.Match(s.Trim().ToLowerInvariant(), @"^(\d{1,2})(?:\s*[:.h]\s*(\d{2})|(\d{2}))?\s*(a\.?m\.?|p\.?m\.?)?\s*(?:hrs|hours)?$");
        if (!m.Success) return false;
        int h = int.Parse(m.Groups[1].Value, Inv);
        int min = m.Groups[2].Success ? int.Parse(m.Groups[2].Value, Inv) : m.Groups[3].Success ? int.Parse(m.Groups[3].Value, Inv) : 0;
        string ap = m.Groups[4].Value;
        if (ap.StartsWith("p") && h < 12) h += 12;
        if (ap.StartsWith("a") && h == 12) h = 0;
        if (h > 23 || min > 59) return false;
        t = new TimeSpan(h, min, 0);
        return true;
    }

    static string Norm(string s)
    {
        string t = Regex.Replace((s ?? "").ToLowerInvariant(), @"[^a-z0-9]+", " ").Trim();
        return Regex.Replace(t, @"\s+", " ");
    }

    public static string MatchOption(string s, string[] options)
    {
        string n = Norm(s);
        foreach (var o in options) if (Norm(o) == n) return o;
        // Initials: P = Present, HD = Half Day, WO = Weekly Off
        string compact = n.Replace(" ", "");
        var byInitials = options.Where(o => string.Concat(Norm(o).Split(' ').Where(w => w.Length > 0).Select(w => w[0])) == compact).ToList();
        if (byInitials.Count == 1) return byInitials[0];
        var starts = options.Where(o => Norm(o).StartsWith(n)).ToList();
        if (starts.Count == 1 && n.Length >= 2) return starts[0];
        var contains = options.Where(o => n.Length >= 3 && Norm(o).Contains(n)).ToList();
        if (contains.Count == 1) return contains[0];
        return null;
    }

    static Choice MatchChoice(string s, List<Choice> list, out bool exact)
    {
        exact = false;
        string n = Norm(s);
        if (n.Length == 0) return null;
        // 1. whole text, or the code before " - " (EMP002, F5, B26-SHZ-01, S1 / R2)
        foreach (var c in list)
        {
            string[] parts = c.Text.Split(new[] { " - " }, 2, StringSplitOptions.None);
            string code = Norm(parts[0]);
            if (Norm(c.Text) == n || code == n || code.Replace(" ", "") == n.Replace(" ", "")) { exact = true; return c; }
        }
        // 1b. the full name after the code ("Ramesh Yadav" for "EMP001 - Ramesh Yadav"), if only one choice has it
        var byName = list.Where(c => { var p = c.Text.Split(new[] { " - " }, 2, StringSplitOptions.None); return p.Length == 2 && Norm(p[1]) == n; }).ToList();
        if (byName.Count == 1) { exact = true; return byName[0]; }
        // 2. word match: every word written matches the start of a word in the choice (handles "Suresh P.")
        var words = n.Split(' ');
        Choice best = null; double bestScore = 0, second = 0;
        foreach (var c in list)
        {
            var cw = Norm(c.Text).Split(' ');
            int hits = words.Count(w => cw.Any(x => x == w || (w.Length >= 1 && x.StartsWith(w) && (w.Length >= 3 || w == words.Last()))));
            double score = (double)hits / words.Length;
            if (hits > 0 && words.Length == 1 && words[0].Length < 3 && !cw.Contains(words[0])) score = 0;   // a lone initial is not enough; "R1" is
            if (score > bestScore) { second = bestScore; bestScore = score; best = c; }
            else if (score > second) second = score;
        }
        if (best != null && bestScore >= 0.99 && second < bestScore) return best;
        return null;
    }

    // ------------------------------------------------------------------ save reviewed entries
    public static object SaveAll(EntityDef e, Dictionary<string, object> body, string user)
    {
        if (!Auth.CanWrite(e)) throw new ApiException(403, "You do not have permission to add to " + e.Title + ".");
        int scanId = 0;
        object raw;
        if (body.TryGetValue("scanId", out raw) && raw != null) int.TryParse(Convert.ToString(raw, Inv), out scanId);
        var rows = body.TryGetValue("entries", out raw) ? raw as System.Collections.ArrayList : null;
        if (rows == null || rows.Count == 0) throw new ApiException(400, "Nothing to save.");
        if (rows.Count > 500) throw new ApiException(400, "Save at most 500 entries at a time.");

        var results = new List<object>();
        var savedIds = new List<string>();
        foreach (object o in rows)
        {
            var row = o as Dictionary<string, object>;
            if (row == null) continue;
            object idx; row.TryGetValue("index", out idx);
            var values = row.TryGetValue("values", out raw) ? raw as Dictionary<string, object> : null;
            var r = new Dictionary<string, object> { { "index", idx } };
            if (values == null) { r["ok"] = false; r["message"] = "No values."; results.Add(r); continue; }
            var v = new Dictionary<string, object>(values, StringComparer.OrdinalIgnoreCase);
            v[e.Key] = 0;                                    // photo entry only ever adds new records
            try
            {
                var res = (Dictionary<string, object>)EntityService.Save(e, v, user);
                r["ok"] = true; r["id"] = res["id"];
                savedIds.Add(Convert.ToString(res["id"], Inv));
            }
            catch (ApiException ex) { r["ok"] = false; r["message"] = ex.Message; r["errors"] = ex.Errors ?? new List<string>(); }
            catch (System.Data.SqlClient.SqlException ex)
            {
                r["ok"] = false;
                r["message"] = ex.Number == 2627 || ex.Number == 2601 ? "A record with the same code / number already exists."
                             : ex.Number == 547 ? "A chosen value refers to a record that does not exist."
                             : "Database error: " + ex.Message;
                r["errors"] = new List<string>();
            }
            results.Add(r);
        }

        if (scanId > 0 && savedIds.Count > 0)
            Db.Exec("UPDATE dbo.ScanLogs SET EntriesSaved = ISNULL(EntriesSaved, 0) + @n, " +
                    "SavedIds = CASE WHEN SavedIds IS NULL OR SavedIds = '' THEN @ids ELSE SavedIds + ',' + @ids END, " +
                    "Status = CASE WHEN ISNULL(EntriesSaved, 0) + @n >= ISNULL(EntriesFound, 0) THEN 'Saved' ELSE 'Partly Saved' END, " +
                    "ModifiedAt = SYSDATETIME(), ModifiedBy = @u WHERE ScanId = @id AND EntityName = @e",
                Db.P("@n", savedIds.Count), Db.P("@ids", string.Join(",", savedIds)), Db.P("@u", user), Db.P("@id", scanId), Db.P("@e", e.Name));

        return new Dictionary<string, object> { { "results", results }, { "saved", savedIds.Count } };
    }

    // ------------------------------------------------------------------ helpers
    static object Get(Dictionary<string, object> d, string key)
    {
        object v;
        return d != null && d.TryGetValue(key, out v) ? v : null;
    }

    static string Trunc(string s, int max) { return s == null || s.Length <= max ? s : s.Substring(0, max); }

    /// <summary>For tests: build lookups from (lookupName, id, text, parent) rows without a database.</summary>
    public static object TestLookups(IEnumerable<Tuple<string, int, string, string>> rows)
    {
        var map = new Dictionary<string, List<Choice>>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in rows)
        {
            if (!map.ContainsKey(r.Item1)) map[r.Item1] = new List<Choice>();
            map[r.Item1].Add(new Choice { Id = r.Item2, Text = r.Item3, Parent = r.Item4 });
        }
        return map;
    }

    /// <summary>For tests: the request JSON the service would send.</summary>
    public static string TestRequest(EntityDef e, object lookups, byte[] jpeg)
    {
        return BuildRequest(e, (Dictionary<string, List<Choice>>)lookups, new List<Page> { new Page { MediaType = "image/jpeg", Bytes = jpeg } });
    }
}
````

## 21. `WineryERP/App_Code/ExcelImport.cs`

````csharp
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Hosting;
using System.Xml.Linq;

/// <summary>
/// Excel import: a user uploads an .xlsx (or .csv) file; each data row becomes one entry of the
/// register, shown in the same review grid as photo entry. Nothing is saved until the user presses Save,
/// and every row then goes through EntityService.Save with all its checks.
///
/// Columns are matched to fields by their heading (the template uses the field labels), and the user can
/// change the matching in the review step. Text values (names, codes, Present / P, 03/04/2026, 8.05 am)
/// are converted by the same rules as photo entry (PhotoEntry.Normalise).
///
/// Settings (Web.config appSettings, optional):
///   Import.MaxRows       default 2000   data rows per file
///   Import.MaxFileMB     default 10
///   Import.Folder        default ~/App_Data/Imports   (uploaded files are kept for the import log)
/// </summary>
public static class ExcelImport
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static string Setting(string name, string fallback)
    {
        string v = ConfigurationManager.AppSettings["Import." + name];
        return string.IsNullOrWhiteSpace(v) ? fallback : v.Trim();
    }

    static int SettingInt(string name, int fallback)
    {
        int v;
        return int.TryParse(Setting(name, ""), NumberStyles.Integer, Inv, out v) && v > 0 ? v : fallback;
    }

    public static int MaxRows { get { return SettingInt("MaxRows", 2000); } }
    static int MaxBytes { get { return SettingInt("MaxFileMB", 10) * 1024 * 1024; } }
    const int TemplateRows = 1000;        // rows that get dropdowns and formats in the template

    // ==================================================================== cells and sheets
    /// <summary>One cell: text, or a number (Excel stores dates and times as numbers).</summary>
    public class Cell
    {
        public string Text;
        public double? Num;
        public bool IsDate;      // the number has a date / time format
        public override string ToString() { return Num.HasValue ? Num.Value.ToString("0.##########", Inv) : (Text ?? ""); }
    }

    public class Sheet
    {
        public string Name;
        public List<Cell[]> Rows = new List<Cell[]>();     // row 0 = Excel row 1
        public bool Date1904;
    }

    // ==================================================================== template
    /// <summary>An .xlsx file with one column per field, dropdowns for choices, and a help sheet.</summary>
    public static byte[] Template(EntityDef e)
    {
        if (!PhotoEntry.Supports(e)) throw new ApiException(400, "Excel upload is not available for " + e.Title + ".");
        return BuildTemplate(e, name => ((List<Dictionary<string, object>>)EntityService.Lookup(name)).Select(r => Convert.ToString(r["Text"], Inv)).ToList());
    }

    /// <summary>The template, with the dropdown choices of each lookup from <paramref name="lookupItems"/> (public for tests).</summary>
    public static byte[] BuildTemplate(EntityDef e, Func<string, List<string>> lookupItems)
    {
        var fields = PhotoEntry.WritableFields(e);
        var lists = new List<KeyValuePair<FieldDef, List<string>>>();
        foreach (var f in fields)
        {
            List<string> items = null;
            if (f.Options != null) items = f.Options.ToList();
            else if (f.Type == "bool") items = new List<string> { "Yes", "No" };
            else if (f.Lookup != null) items = lookupItems(f.Lookup);
            if (items != null && items.Count > 0) lists.Add(new KeyValuePair<FieldDef, List<string>>(f, items));
        }

        var shared = new SharedStrings();
        var data = new StringBuilder();
        data.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
        data.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">");
        data.Append("<sheetViews><sheetView workbookViewId=\"0\" tabSelected=\"1\"><pane ySplit=\"1\" topLeftCell=\"A2\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>");
        data.Append("<sheetFormatPr defaultRowHeight=\"18\"/><cols>");
        for (int i = 0; i < fields.Count; i++)
        {
            var f = fields[i];
            int width = Math.Max(f.Label.Length + 4, f.Type == "lookup" ? 30 : f.Type == "datetime" ? 18 : f.Type == "text" || f.Type == "textarea" ? 24 : 14);
            int style = ColumnStyle(f);
            data.AppendFormat(Inv, "<col min=\"{0}\" max=\"{0}\" width=\"{1}\" customWidth=\"1\"{2}/>", i + 1, Math.Min(width, 48),
                style > 0 ? " style=\"" + style + "\"" : "");
        }
        data.Append("</cols><sheetData><row r=\"1\" ht=\"22\" customHeight=\"1\">");
        for (int i = 0; i < fields.Count; i++)
            data.AppendFormat(Inv, "<c r=\"{0}1\" t=\"s\" s=\"{1}\"><v>{2}</v></c>", ColName(i), fields[i].Required ? 2 : 1, shared.Add(HeaderText(fields[i])));
        data.Append("</row></sheetData>");
        data.AppendFormat(Inv, "<autoFilter ref=\"A1:{0}1\"/>", ColName(fields.Count - 1));

        if (lists.Count > 0)
        {
            data.AppendFormat(Inv, "<dataValidations count=\"{0}\">", lists.Count);
            for (int li = 0; li < lists.Count; li++)
            {
                int col = fields.IndexOf(lists[li].Key);
                string colName = ColName(col);
                data.AppendFormat(Inv,
                    "<dataValidation type=\"list\" errorStyle=\"warning\" allowBlank=\"1\" showInputMessage=\"1\" showErrorMessage=\"1\" " +
                    "errorTitle=\"Not in the list\" error=\"{0}\" promptTitle=\"{1}\" prompt=\"Choose from the list\" sqref=\"{2}2:{2}{3}\">" +
                    "<formula1>Lists!${4}$2:${4}${5}</formula1></dataValidation>",
                    X("This value is not in the list. It will be checked when you upload the file."), X(Trunc(lists[li].Key.Label, 32)),
                    colName, TemplateRows + 1, ColName(li), lists[li].Value.Count + 1);
            }
            data.Append("</dataValidations>");
        }
        data.Append("<pageMargins left=\"0.5\" right=\"0.5\" top=\"0.6\" bottom=\"0.6\" header=\"0.3\" footer=\"0.3\"/>");
        data.Append("<pageSetup orientation=\"landscape\" fitToHeight=\"0\"/></worksheet>");

        // Lists sheet: the choices behind the dropdowns
        var lx = new StringBuilder();
        lx.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
        lx.Append("<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"1\" topLeftCell=\"A2\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews><cols>");
        for (int i = 0; i < Math.Max(1, lists.Count); i++) lx.AppendFormat(Inv, "<col min=\"{0}\" max=\"{0}\" width=\"34\" customWidth=\"1\"/>", i + 1);
        lx.Append("</cols><sheetData>");
        int maxLen = lists.Count == 0 ? 0 : lists.Max(l => l.Value.Count);
        for (int r = 0; r <= maxLen; r++)
        {
            lx.AppendFormat(Inv, "<row r=\"{0}\">", r + 1);
            for (int li = 0; li < lists.Count; li++)
            {
                string v = r == 0 ? lists[li].Key.Label : r <= lists[li].Value.Count ? lists[li].Value[r - 1] : null;
                if (v != null) lx.AppendFormat(Inv, "<c r=\"{0}{1}\" t=\"s\"{2}><v>{3}</v></c>", ColName(li), r + 1, r == 0 ? " s=\"1\"" : "", shared.Add(v));
            }
            lx.Append("</row>");
        }
        lx.Append("</sheetData></worksheet>");

        // Help sheet
        var help = new List<string[]>
        {
            new[] { e.Title + " - upload template" },
            new[] { e.Description ?? "" },
            new string[0],
            new[] { "How to use" },
            new[] { "1. Type one entry per row on the Data sheet, starting in row 2. Do not change the headings in row 1." },
            new[] { "2. Columns marked * must be filled. Columns with a dropdown take a value from the list (see the Lists sheet)." },
            new[] { "3. Dates as dd-mm-yyyy (for example 28-11-2026), times as hh:mm (for example 08:30 or 5:15 pm)." },
            new[] { "4. Save the file, open " + e.Title + " in the ERP, click Upload Excel and choose the file." },
            new[] { "5. Check the entries on screen and press Save. Nothing is saved before that." },
            new string[0],
            new[] { "Column", "Required", "What to enter" }
        };
        foreach (var f in fields)
            help.Add(new[] { f.Label, f.Required ? "Yes" : "", HelpText(f) + (string.IsNullOrEmpty(f.Hint) ? "" : " - " + f.Hint) });
        var hx = new StringBuilder();
        hx.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
        hx.Append("<cols><col min=\"1\" max=\"1\" width=\"28\" customWidth=\"1\"/><col min=\"2\" max=\"2\" width=\"11\" customWidth=\"1\"/><col min=\"3\" max=\"3\" width=\"90\" customWidth=\"1\"/></cols><sheetData>");
        for (int r = 0; r < help.Count; r++)
        {
            hx.AppendFormat(Inv, "<row r=\"{0}\">", r + 1);
            for (int c = 0; c < help[r].Length; c++)
            {
                int s = r == 0 ? 3 : (r == 3 || r == 10) ? 4 : 0;
                hx.AppendFormat(Inv, "<c r=\"{0}{1}\" t=\"s\"{2}><v>{3}</v></c>", ColName(c), r + 1, s > 0 ? " s=\"" + s + "\"" : "", shared.Add(help[r][c]));
            }
            hx.Append("</row>");
        }
        hx.Append("</sheetData></worksheet>");

        using (var ms = new MemoryStream())
        {
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
            {
                Put(zip, "[Content_Types].xml",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                    "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                    "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                    "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                    "<Override PartName=\"/xl/worksheets/sheet2.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                    "<Override PartName=\"/xl/worksheets/sheet3.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                    "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
                    "<Override PartName=\"/xl/sharedStrings.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sharedStrings+xml\"/>" +
                    "<Override PartName=\"/docProps/core.xml\" ContentType=\"application/vnd.openxmlformats-package.core-properties+xml\"/></Types>");
                Put(zip, "_rels/.rels",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                    "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                    "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties\" Target=\"docProps/core.xml\"/></Relationships>");
                Put(zip, "docProps/core.xml",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><cp:coreProperties xmlns:cp=\"http://schemas.openxmlformats.org/package/2006/metadata/core-properties\" " +
                    "xmlns:dc=\"http://purl.org/dc/elements/1.1/\" xmlns:dcterms=\"http://purl.org/dc/terms/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">" +
                    "<dc:title>" + X(e.Title) + " upload template</dc:title><dc:creator>Sukri Vineyards ERP</dc:creator>" +
                    "<dcterms:created xsi:type=\"dcterms:W3CDTF\">" + DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", Inv) + "</dcterms:created></cp:coreProperties>");
                Put(zip, "xl/workbook.xml",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" " +
                    "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><bookViews><workbookView activeTab=\"0\"/></bookViews><sheets>" +
                    "<sheet name=\"Data\" sheetId=\"1\" r:id=\"rId1\"/><sheet name=\"Lists\" sheetId=\"2\" r:id=\"rId2\"/><sheet name=\"Help\" sheetId=\"3\" r:id=\"rId3\"/></sheets>" +
                    "<definedNames><definedName name=\"_xlnm._FilterDatabase\" localSheetId=\"0\" hidden=\"1\">Data!$A$1:$" + ColName(fields.Count - 1) + "$1</definedName></definedNames></workbook>");
                Put(zip, "xl/_rels/workbook.xml.rels",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                    "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                    "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet2.xml\"/>" +
                    "<Relationship Id=\"rId3\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet3.xml\"/>" +
                    "<Relationship Id=\"rId4\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
                    "<Relationship Id=\"rId5\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings\" Target=\"sharedStrings.xml\"/></Relationships>");
                // styles: 0 normal, 1 header, 2 required header, 3 title, 4 bold, 5 date, 6 date-time, 7 time, 8 text
                Put(zip, "xl/styles.xml",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
                    "<numFmts count=\"3\"><numFmt numFmtId=\"164\" formatCode=\"dd\\-mm\\-yyyy\"/><numFmt numFmtId=\"165\" formatCode=\"dd\\-mm\\-yyyy\\ hh:mm\"/><numFmt numFmtId=\"166\" formatCode=\"hh:mm\"/></numFmts>" +
                    "<fonts count=\"4\"><font><sz val=\"11\"/><name val=\"Calibri\"/><family val=\"2\"/></font>" +
                    "<font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Calibri\"/><family val=\"2\"/></font>" +
                    "<font><b/><sz val=\"13\"/><color rgb=\"FF5B0714\"/><name val=\"Calibri\"/><family val=\"2\"/></font>" +
                    "<font><b/><sz val=\"11\"/><name val=\"Calibri\"/><family val=\"2\"/></font></fonts>" +
                    "<fills count=\"4\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill>" +
                    "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF7A1626\"/><bgColor indexed=\"64\"/></patternFill></fill>" +
                    "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF5B0714\"/><bgColor indexed=\"64\"/></patternFill></fill></fills>" +
                    "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>" +
                    "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs><cellXfs count=\"9\">" +
                    "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
                    "<xf numFmtId=\"49\" fontId=\"1\" fillId=\"2\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyAlignment=\"1\"><alignment vertical=\"center\"/></xf>" +
                    "<xf numFmtId=\"49\" fontId=\"1\" fillId=\"3\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyAlignment=\"1\"><alignment vertical=\"center\"/></xf>" +
                    "<xf numFmtId=\"0\" fontId=\"2\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
                    "<xf numFmtId=\"0\" fontId=\"3\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
                    "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                    "<xf numFmtId=\"165\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                    "<xf numFmtId=\"166\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                    "<xf numFmtId=\"49\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                    "</cellXfs><cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles></styleSheet>");
                Put(zip, "xl/sharedStrings.xml", shared.Xml());
                Put(zip, "xl/worksheets/sheet1.xml", data.ToString());
                Put(zip, "xl/worksheets/sheet2.xml", lx.ToString());
                Put(zip, "xl/worksheets/sheet3.xml", hx.ToString());
            }
            return ms.ToArray();
        }
    }

    static int ColumnStyle(FieldDef f)
    {
        switch (f.Type)
        {
            case "date": return 5;
            case "datetime": return 6;
            case "time": return 7;
            case "text": case "textarea": return f.Options == null ? 8 : 0;   // codes like 001 keep their zeros
            default: return 0;
        }
    }

    public static string HeaderText(FieldDef f) { return f.Label + (f.Required ? " *" : ""); }

    static string HelpText(FieldDef f)
    {
        switch (f.Type)
        {
            case "date": return "Date, dd-mm-yyyy";
            case "datetime": return "Date and time, dd-mm-yyyy hh:mm";
            case "time": return "Time, hh:mm (24-hour) or with am / pm";
            case "int": return "Whole number" + Range(f);
            case "decimal": return "Number" + Range(f);
            case "bool": return "Yes or No";
            case "lookup": return "Choose from the list (code or name)";
            default: return f.Options != null ? "One of: " + string.Join(", ", f.Options) : "Text";
        }
    }

    static string Range(FieldDef f)
    {
        if (f.Min.HasValue && f.Max.HasValue) return ", " + f.Min.Value.ToString("0.###", Inv) + " to " + f.Max.Value.ToString("0.###", Inv);
        if (f.Min.HasValue) return ", at least " + f.Min.Value.ToString("0.###", Inv);
        if (f.Max.HasValue) return ", at most " + f.Max.Value.ToString("0.###", Inv);
        return "";
    }

    class SharedStrings
    {
        readonly Dictionary<string, int> index = new Dictionary<string, int>();
        readonly List<string> list = new List<string>();
        int count;
        public int Add(string s)
        {
            s = s ?? "";
            count++;
            int i;
            if (!index.TryGetValue(s, out i)) { i = list.Count; list.Add(s); index[s] = i; }
            return i;
        }
        public string Xml()
        {
            var sb = new StringBuilder();
            sb.AppendFormat(Inv, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><sst xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" count=\"{0}\" uniqueCount=\"{1}\">", count, list.Count);
            foreach (var s in list) sb.Append("<si><t xml:space=\"preserve\">").Append(X(s)).Append("</t></si>");
            return sb.Append("</sst>").ToString();
        }
    }

    static void Put(ZipArchive zip, string name, string xml)
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        using (var s = entry.Open())
        {
            byte[] b = new UTF8Encoding(false).GetBytes(xml);
            s.Write(b, 0, b.Length);
        }
    }

    static string X(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        var sb = new StringBuilder(s.Length);
        foreach (char ch in s)
            if (ch == '\t' || ch == '\n' || ch == '\r' || ch >= 0x20) sb.Append(ch);      // drop control characters XML cannot hold
        return SecurityElement.Escape(sb.ToString());
    }

    public static string ColName(int index)
    {
        string s = "";
        index++;
        while (index > 0) { int m = (index - 1) % 26; s = (char)('A' + m) + s; index = (index - 1) / 26; }
        return s;
    }

    static int ColIndex(string cellRef)
    {
        int n = 0;
        foreach (char ch in cellRef)
        {
            if (ch >= 'A' && ch <= 'Z') n = n * 26 + (ch - 'A' + 1);
            else if (ch >= 'a' && ch <= 'z') n = n * 26 + (ch - 'a' + 1);
            else break;
        }
        return n - 1;
    }

    // ==================================================================== reading files
    /// <summary>Reads every sheet of an .xlsx file, or the single table of a .csv file.</summary>
    public static List<Sheet> ReadFile(string fileName, byte[] bytes)
    {
        string ext = Path.GetExtension(fileName ?? "").ToLowerInvariant();
        bool isZip = bytes.Length > 4 && bytes[0] == 'P' && bytes[1] == 'K';
        if (ext == ".xls" || (bytes.Length > 8 && bytes[0] == 0xD0 && bytes[1] == 0xCF))
            throw new ApiException(400, "This is an old Excel 97-2003 (.xls) file. Open it in Excel, choose File > Save As > Excel Workbook (.xlsx), and upload that.");
        if (ext == ".xlsm" || ext == ".xlsx" || (isZip && ext != ".csv")) return ReadXlsx(bytes);
        if (ext == ".csv" || ext == ".txt" || ext == "") return new List<Sheet> { ReadCsv(bytes) };
        throw new ApiException(400, "Upload an Excel workbook (.xlsx) or a CSV file.");
    }

    static readonly XNamespace Ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    static readonly XNamespace RelNs = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    static readonly XNamespace PkgNs = "http://schemas.openxmlformats.org/package/2006/relationships";

    public static List<Sheet> ReadXlsx(byte[] bytes)
    {
        try
        {
            using (var ms = new MemoryStream(bytes))
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Read))
            {
                var wb = LoadXml(zip, "xl/workbook.xml");
                if (wb == null) throw new ApiException(400, "The file is not an Excel workbook.");
                bool date1904 = wb.Descendants(Ns + "workbookPr").Any(x => (string)x.Attribute("date1904") == "1" || (string)x.Attribute("date1904") == "true");

                var rels = new Dictionary<string, string>();
                var relDoc = LoadXml(zip, "xl/_rels/workbook.xml.rels");
                if (relDoc != null)
                    foreach (var r in relDoc.Descendants(PkgNs + "Relationship"))
                        rels[(string)r.Attribute("Id")] = (string)r.Attribute("Target");

                var strings = new List<string>();
                var sst = LoadXml(zip, "xl/sharedStrings.xml");
                if (sst != null)
                    foreach (var si in sst.Root.Elements(Ns + "si"))
                        strings.Add(TextOf(si));

                var dateStyles = DateStyles(LoadXml(zip, "xl/styles.xml"));

                var sheets = new List<Sheet>();
                foreach (var s in wb.Descendants(Ns + "sheet"))
                {
                    string rid = (string)s.Attribute(RelNs + "id");
                    string target;
                    if (rid == null || !rels.TryGetValue(rid, out target)) continue;
                    string path = target.StartsWith("/") ? target.TrimStart('/') : "xl/" + target;
                    path = path.Replace("xl/./", "xl/");
                    var doc = LoadXml(zip, path);
                    if (doc == null) continue;
                    sheets.Add(ReadSheet((string)s.Attribute("name") ?? "Sheet", doc, strings, dateStyles, date1904));
                }
                if (sheets.Count == 0) throw new ApiException(400, "No sheets were found in the workbook.");
                return sheets;
            }
        }
        catch (InvalidDataException) { throw new ApiException(400, "The file could not be opened as an Excel workbook. It may be damaged or password-protected."); }
        catch (System.Xml.XmlException) { throw new ApiException(400, "The workbook could not be read. Save it again in Excel as .xlsx and retry."); }
    }

    static XDocument LoadXml(ZipArchive zip, string path)
    {
        var entry = zip.GetEntry(path) ?? zip.Entries.FirstOrDefault(x => string.Equals(x.FullName, path, StringComparison.OrdinalIgnoreCase));
        if (entry == null) return null;
        if (entry.Length > 200L * 1024 * 1024) throw new ApiException(400, "The workbook is too large to read.");
        using (var s = entry.Open())
        {
            var settings = new System.Xml.XmlReaderSettings { DtdProcessing = System.Xml.DtdProcessing.Prohibit, XmlResolver = null };
            using (var r = System.Xml.XmlReader.Create(s, settings)) return XDocument.Load(r);
        }
    }

    static string TextOf(XElement si)
    {
        // plain <t>, or rich text runs <r><t>; phonetic hints <rPh> are skipped
        var t = si.Element(Ns + "t");
        if (t != null) return t.Value;
        return string.Concat(si.Elements(Ns + "r").Select(r => { var rt = r.Element(Ns + "t"); return rt == null ? "" : rt.Value; }));
    }

    static HashSet<int> DateStyles(XDocument styles)
    {
        var result = new HashSet<int>();
        if (styles == null) return result;
        var custom = new Dictionary<int, string>();
        foreach (var nf in styles.Descendants(Ns + "numFmt"))
        {
            int id;
            if (int.TryParse((string)nf.Attribute("numFmtId"), out id)) custom[id] = (string)nf.Attribute("formatCode") ?? "";
        }
        var xfs = styles.Root.Element(Ns + "cellXfs");
        if (xfs == null) return result;
        int i = 0;
        foreach (var xf in xfs.Elements(Ns + "xf"))
        {
            int id;
            int.TryParse((string)xf.Attribute("numFmtId") ?? "0", out id);
            string code;
            bool isDate = (id >= 14 && id <= 22) || (id >= 27 && id <= 36) || (id >= 45 && id <= 47) || (id >= 50 && id <= 58)
                          || (custom.TryGetValue(id, out code) && IsDateFormat(code));
            if (isDate) result.Add(i);
            i++;
        }
        return result;
    }

    public static bool IsDateFormat(string code)
    {
        if (string.IsNullOrEmpty(code)) return false;
        string c = Regex.Replace(code, "\"[^\"]*\"", "");       // quoted text
        c = Regex.Replace(c, @"\[[^\]]*\]", "");                 // [Red], [$-409], [h]
        c = Regex.Replace(c, @"\\.", "");                       // escaped characters
        c = c.Split(';')[0].ToLowerInvariant();
        if (c.Contains("general")) return false;
        return Regex.IsMatch(c, "[dmyhs]");
    }

    static Sheet ReadSheet(string name, XDocument doc, List<string> strings, HashSet<int> dateStyles, bool date1904)
    {
        var sheet = new Sheet { Name = name, Date1904 = date1904 };
        var data = doc.Root.Element(Ns + "sheetData");
        if (data == null) return sheet;
        int rowIndex = -1;
        foreach (var row in data.Elements(Ns + "row"))
        {
            int r;
            rowIndex = int.TryParse((string)row.Attribute("r"), out r) ? r - 1 : rowIndex + 1;
            if (rowIndex >= MaxRows + 70) break;              // far past the limit: the row count check reports it
            var cells = new List<Cell>();
            int colIndex = -1;
            foreach (var c in row.Elements(Ns + "c"))
            {
                string cref = (string)c.Attribute("r");
                colIndex = cref != null ? ColIndex(cref) : colIndex + 1;
                if (colIndex < 0 || colIndex > 300) continue;
                while (cells.Count <= colIndex) cells.Add(null);
                cells[colIndex] = ReadCell(c, strings, dateStyles);
            }
            while (sheet.Rows.Count < rowIndex) sheet.Rows.Add(new Cell[0]);
            sheet.Rows.Add(cells.ToArray());
        }
        return sheet;
    }

    static Cell ReadCell(XElement c, List<string> strings, HashSet<int> dateStyles)
    {
        string t = (string)c.Attribute("t") ?? "n";
        var v = c.Element(Ns + "v");
        switch (t)
        {
            case "s":
            {
                int i;
                if (v == null || !int.TryParse(v.Value, out i) || i < 0 || i >= strings.Count) return null;
                return new Cell { Text = strings[i] };
            }
            case "inlineStr":
            {
                var isEl = c.Element(Ns + "is");
                return isEl == null ? null : new Cell { Text = TextOf(isEl) };
            }
            case "str":
                return v == null ? null : new Cell { Text = v.Value };
            case "b":
                return v == null ? null : new Cell { Text = v.Value == "1" ? "Yes" : "No" };
            case "e":
                return null;                                     // #N/A, #REF! ...
            default:
            {
                if (v == null || v.Value.Length == 0) return null;
                double d;
                if (!double.TryParse(v.Value, NumberStyles.Float, Inv, out d)) return new Cell { Text = v.Value };
                int s;
                bool isDate = int.TryParse((string)c.Attribute("s") ?? "0", out s) && dateStyles.Contains(s);
                return new Cell { Num = d, IsDate = isDate };
            }
        }
    }

    public static Sheet ReadCsv(byte[] bytes)
    {
        string text;
        if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF) text = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
        else if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE) text = Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
        else
        {
            try { text = new UTF8Encoding(false, true).GetString(bytes); }
            catch (DecoderFallbackException) { text = Encoding.GetEncoding(1252).GetString(bytes); }
        }
        // delimiter: the most common of , ; tab in the first line
        string first = text.Split('\n')[0];
        char delim = new[] { ',', ';', '\t' }.OrderByDescending(ch => first.Count(x => x == ch)).First();

        var sheet = new Sheet { Name = "CSV" };
        var row = new List<Cell>();
        var field = new StringBuilder();
        bool quoted = false, any = false;
        for (int i = 0; i < text.Length; i++)
        {
            char ch = text[i];
            if (quoted)
            {
                if (ch == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                    else quoted = false;
                }
                else field.Append(ch);
                continue;
            }
            if (ch == '"' && field.Length == 0) { quoted = true; any = true; }
            else if (ch == delim) { row.Add(CsvCell(field)); field.Clear(); any = true; }
            else if (ch == '\n' || ch == '\r')
            {
                if (ch == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                row.Add(CsvCell(field)); field.Clear();
                sheet.Rows.Add(row.ToArray()); row = new List<Cell>(); any = false;
                if (sheet.Rows.Count > MaxRows + 70) break;
            }
            else { field.Append(ch); any = true; }
        }
        if (any || field.Length > 0) { row.Add(CsvCell(field)); sheet.Rows.Add(row.ToArray()); }
        return sheet;
    }

    static Cell CsvCell(StringBuilder sb)
    {
        string s = sb.ToString().Trim();
        return s.Length == 0 ? null : new Cell { Text = s };
    }

    // ==================================================================== matching columns to fields
    static string NormHead(string s)
    {
        string t = (s ?? "").ToLowerInvariant().Replace("*", " ").Replace("°", " ");
        t = Regex.Replace(t, @"[^a-z0-9]+", " ").Trim();
        return Regex.Replace(t, @"\s+", " ");
    }

    static string StripUnits(string s) { return Regex.Replace(s ?? "", @"\([^)]*\)", " "); }

    /// <summary>The field a column heading stands for, or null.</summary>
    public static FieldDef MatchHeader(string header, List<FieldDef> fields, ICollection<string> taken)
    {
        string h = NormHead(header);
        if (h.Length == 0) return null;
        string hNoUnits = NormHead(StripUnits(header)), hCompact = h.Replace(" ", "");
        Func<FieldDef, bool> free = f => taken == null || !taken.Contains(f.Name);
        // 1. the label or the field name, exactly
        var hit = fields.FirstOrDefault(f => free(f) && (NormHead(f.Label) == h || NormHead(f.Name) == h || NormHead(f.Name).Replace(" ", "") == hCompact));
        if (hit != null) return hit;
        // 2. the label without units: "Temp" for "Temp (°C)", "Quantity" for "Quantity (ton)"
        hit = fields.FirstOrDefault(f => free(f) && (NormHead(StripUnits(f.Label)) == hNoUnits || NormHead(StripUnits(f.Label)).Replace(" ", "") == hNoUnits.Replace(" ", "")));
        if (hit != null) return hit;
        // 3. field name without a trailing "Id": EmployeeId <- "Employee"
        hit = fields.FirstOrDefault(f => free(f) && f.Name.EndsWith("Id") && f.Name.Length > 2 && NormHead(f.Name.Substring(0, f.Name.Length - 2)).Replace(" ", "") == hCompact);
        if (hit != null) return hit;
        // 4. the heading is the start of exactly one label ("Staff" -> "Staff Name"), at least 4 letters
        if (hNoUnits.Length >= 4)
        {
            var starts = fields.Where(f => free(f) && NormHead(StripUnits(f.Label)).StartsWith(hNoUnits)).ToList();
            if (starts.Count == 1) return starts[0];
        }
        return null;
    }

    class Layout { public int HeaderRow; public Dictionary<int, string> Map = new Dictionary<int, string>(); public int Score; }

    static Layout FindLayout(Sheet sheet, List<FieldDef> fields)
    {
        var best = new Layout { HeaderRow = -1 };
        for (int r = 0; r < Math.Min(sheet.Rows.Count, 20); r++)
        {
            var row = sheet.Rows[r];
            if (row.All(c => c == null)) continue;
            var lay = new Layout { HeaderRow = r };
            var taken = new HashSet<string>();
            for (int c = 0; c < row.Length; c++)
            {
                if (row[c] == null) continue;
                var f = MatchHeader(row[c].ToString(), fields, taken);
                if (f != null) { lay.Map[c] = f.Name; taken.Add(f.Name); }
            }
            lay.Score = lay.Map.Count;
            if (best.HeaderRow < 0 || lay.Score > best.Score) best = lay;
        }
        if (best.HeaderRow < 0) best.HeaderRow = 0;
        return best;
    }

    // ==================================================================== upload, re-map
    public static object Upload(EntityDef e, Dictionary<string, object> body, string user)
    {
        Check(e);
        string fileName = Path.GetFileName(Convert.ToString(Get(body, "fileName") ?? "upload.xlsx", Inv));
        byte[] bytes;
        try { bytes = Convert.FromBase64String(Convert.ToString(Get(body, "data") ?? "", Inv)); }
        catch (FormatException) { throw new ApiException(400, "The file could not be uploaded. Please try again."); }
        if (bytes.Length == 0) throw new ApiException(400, "The file is empty.");
        if (bytes.Length > MaxBytes) throw new ApiException(400, "The file is larger than " + (MaxBytes / 1024 / 1024) + " MB. Split it into smaller files.");

        var sheets = ReadFile(fileName, bytes);          // throws a friendly message for a bad file

        string ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (ext != ".csv" && ext != ".xlsm") ext = ".xlsx";
        int importId;
        try
        {
            importId = Convert.ToInt32(Db.Scalar(
                "INSERT INTO dbo.ScanLogs (EntityName, EntityTitle, PageCount, Source, FileName, Status, ScannedBy, ScannedAt, CreatedBy) " +
                "OUTPUT INSERTED.ScanId VALUES (@e, @t, 1, 'Excel', @f, 'Reading', @u, SYSDATETIME(), @u)",
                Db.P("@e", e.Name), Db.P("@t", e.Title), Db.P("@f", Trunc(fileName, 200)), Db.P("@u", user)));
        }
        catch (System.Data.SqlClient.SqlException ex)
        {
            if (ex.Number == 207 || ex.Number == 208)        // column / table missing
                throw new ApiException(503, "Excel upload is not set up on the database yet. Ask the administrator to run Database/06_PhotoEntry.sql and 07_ExcelImport.sql.");
            throw;
        }
        string rel = SaveFile(importId, ext, bytes);
        Db.Exec("UPDATE dbo.ScanLogs SET PhotoFiles = @p WHERE ScanId = @id", Db.P("@p", rel), Db.P("@id", importId));

        return Build(e, importId, fileName, sheets, null, null, user);
    }

    public static object Remap(EntityDef e, Dictionary<string, object> body, string user)
    {
        Check(e);
        int importId;
        if (!int.TryParse(Convert.ToString(Get(body, "importId") ?? "", Inv), out importId)) throw new ApiException(400, "Missing import.");
        var dt = Db.Query("SELECT FileName, PhotoFiles FROM dbo.ScanLogs WHERE ScanId = @id AND EntityName = @e AND Source = 'Excel'",
                          Db.P("@id", importId), Db.P("@e", e.Name));
        if (dt.Rows.Count == 0) throw new ApiException(404, "This upload was not found. Upload the file again.");
        string fileName = Convert.ToString(dt.Rows[0]["FileName"], Inv);
        string path = FilePath(dt.Rows[0]["PhotoFiles"] as string);
        if (path == null || !File.Exists(path)) throw new ApiException(404, "The uploaded file is no longer on the server. Upload it again.");
        var sheets = ReadFile(fileName, File.ReadAllBytes(path));

        string sheetName = Convert.ToString(Get(body, "sheet") ?? "", Inv);
        Dictionary<int, string> map = null;
        var rawMap = Get(body, "mapping") as Dictionary<string, object>;
        if (rawMap != null)
        {
            map = new Dictionary<int, string>();
            foreach (var kv in rawMap)
            {
                int col;
                string field = Convert.ToString(kv.Value ?? "", Inv);
                if (int.TryParse(kv.Key, NumberStyles.Integer, Inv, out col) && field.Length > 0) map[col] = field;
            }
        }
        return Build(e, importId, fileName, sheets, sheetName, map, user);
    }

    static void Check(EntityDef e)
    {
        if (!PhotoEntry.Supports(e)) throw new ApiException(400, "Excel upload is not available for " + e.Title + ".");
        if (!Auth.CanWrite(e)) throw new ApiException(403, "You do not have permission to add to " + e.Title + ".");
    }

    static object Build(EntityDef e, int importId, string fileName, List<Sheet> sheets, string sheetName, Dictionary<int, string> map, string user)
    {
        var fields = PhotoEntry.WritableFields(e);

        // the sheet: the one asked for, else the one whose headings match best
        Sheet sheet = null;
        Layout layout = null;
        if (!string.IsNullOrEmpty(sheetName)) sheet = sheets.FirstOrDefault(s => s.Name == sheetName);
        if (sheet == null)
        {
            foreach (var s in sheets)
            {
                var l = FindLayout(s, fields);
                if (layout == null || l.Score > layout.Score) { layout = l; sheet = s; }
            }
        }
        else layout = FindLayout(sheet, fields);

        if (map != null)
        {
            // keep only real, writable fields, each once
            var clean = new Dictionary<int, string>();
            var used = new HashSet<string>();
            foreach (var kv in map.OrderBy(k => k.Key))
            {
                var f = fields.FirstOrDefault(x => x.Name == kv.Value);
                if (f != null && used.Add(f.Name)) clean[kv.Key] = f.Name;
            }
            layout.Map = clean;
        }

        var parsed = ToEntries(sheet, layout, fields);
        int dataRows = ((System.Collections.ArrayList)parsed["entries"]).Count;
        if (dataRows > MaxRows)
            throw new ApiException(400, "The sheet has more than " + MaxRows.ToString("N0", Inv) + " rows. Upload at most " + MaxRows.ToString("N0", Inv) + " rows at a time; split the file into parts.");

        var lookups = PhotoEntry.LoadLookupsFor(e);
        var entries = PhotoEntry.Normalise(e, lookups, parsed);

        // columns for the matching panel
        var header = layout.HeaderRow < sheet.Rows.Count ? sheet.Rows[layout.HeaderRow] : new Cell[0];
        int width = Math.Max(header.Length, sheet.Rows.Skip(layout.HeaderRow + 1).Take(200).Select(r => r.Length).DefaultIfEmpty(0).Max());
        var columns = new List<object>();
        for (int c = 0; c < width; c++)
        {
            string head = c < header.Length && header[c] != null ? header[c].ToString() : "";
            var samples = sheet.Rows.Skip(layout.HeaderRow + 1).Select(r => c < r.Length && r[c] != null ? r[c] : null)
                               .Where(x => x != null).Take(3).Select(x => Display(x, sheet.Date1904)).ToList();
            if (head.Length == 0 && samples.Count == 0) continue;
            string field;
            layout.Map.TryGetValue(c, out field);
            columns.Add(new Dictionary<string, object> { { "index", c }, { "letter", ColName(c) }, { "header", head }, { "field", field }, { "samples", samples } });
        }
        var mapped = new HashSet<string>(layout.Map.Values);
        var missingRequired = fields.Where(f => f.Required && !mapped.Contains(f.Name) && f.Default != "year").Select(f => f.Label).ToList();

        Db.Exec("UPDATE dbo.ScanLogs SET Status = 'Read', EntriesFound = @n, Notes = @notes, ModifiedAt = SYSDATETIME(), ModifiedBy = @u WHERE ScanId = @id",
            Db.P("@n", entries.Count), Db.P("@notes", Trunc("Sheet " + sheet.Name + ", " + layout.Map.Count + " of " + columns.Count + " columns matched", 2000)),
            Db.P("@u", user), Db.P("@id", importId));

        return new Dictionary<string, object>
        {
            { "scanId", importId }, { "fileName", fileName }, { "entries", entries },
            { "sheets", sheets.Select(s => s.Name).ToList() }, { "sheet", sheet.Name }, { "headerRow", layout.HeaderRow + 1 },
            { "columns", columns }, { "missingRequired", missingRequired }, { "maxRows", MaxRows }
        };
    }

    /// <summary>Turns the data rows under the heading row into raw string entries, as PhotoEntry.Normalise expects.</summary>
    public static Dictionary<string, object> ToEntries(Sheet sheet, object layoutObj, List<FieldDef> fields)
    {
        var layout = (Layout)layoutObj;
        var list = new System.Collections.ArrayList();
        for (int r = layout.HeaderRow + 1; r < sheet.Rows.Count; r++)
        {
            var row = sheet.Rows[r];
            var values = new Dictionary<string, object>();
            bool any = false;
            foreach (var kv in layout.Map)
            {
                var f = fields.FirstOrDefault(x => x.Name == kv.Value);
                if (f == null) continue;
                var cell = kv.Key < row.Length ? row[kv.Key] : null;
                string s = cell == null ? "" : CellText(cell, f, sheet.Date1904);
                values[f.Name] = s;
                if (s.Length > 0) any = true;
            }
            if (!any) continue;                       // blank row, or a row with nothing in the matched columns
            list.Add(new Dictionary<string, object>
            {
                { "values", values }, { "uncertain_fields", new System.Collections.ArrayList() }, { "note", "" }, { "row", r + 1 }
            });
        }
        return new Dictionary<string, object> { { "entries", list } };
    }

    /// <summary>For tests: the layout as FindLayout sees it.</summary>
    public static object TestLayout(Sheet sheet, List<FieldDef> fields, out int headerRow, out Dictionary<int, string> map)
    {
        var l = FindLayout(sheet, fields);
        headerRow = l.HeaderRow; map = l.Map;
        return l;
    }

    /// <summary>A cell as text for one field: Excel date numbers become ISO dates / times.</summary>
    public static string CellText(Cell c, FieldDef f, bool date1904)
    {
        if (!c.Num.HasValue) return (c.Text ?? "").Trim();
        double n = c.Num.Value;
        DateTime d;
        switch (f.Type)
        {
            case "date":
                if (!ToDate(n, date1904, out d)) return n.ToString("0.##########", Inv);
                return d.ToString("yyyy-MM-dd", Inv);
            case "datetime":
                if (!ToDate(n, date1904, out d)) return n.ToString("0.##########", Inv);
                return d.ToString("yyyy-MM-dd HH:mm", Inv);
            case "time":
                if (n >= 0 && n < 1) return TimeText(n);
                if (c.IsDate && ToDate(n, date1904, out d)) return d.ToString("HH:mm", Inv);
                return n.ToString("0.##", Inv);            // 8.05 -> read as 8:05
            default:
                if (c.IsDate && ToDate(n, date1904, out d))
                    return n < 1 ? TimeText(n)
                         : d.TimeOfDay.TotalMinutes >= 1 ? d.ToString("dd-MM-yyyy HH:mm", Inv) : d.ToString("dd-MM-yyyy", Inv);
                return n.ToString("0.##########", Inv);
        }
    }

    /// <summary>A fraction of a day (Excel time) as HH:mm, rounded to the minute.</summary>
    static string TimeText(double dayFraction)
    {
        int minutes = (int)Math.Round(dayFraction * 1440) % 1440;
        return (minutes / 60).ToString("00", Inv) + ":" + (minutes % 60).ToString("00", Inv);
    }

    static bool ToDate(double n, bool date1904, out DateTime d)
    {
        d = default(DateTime);
        if (date1904) n += 1462;
        if (n < 1 || n > 2958465) return false;
        try { d = DateTime.FromOADate(n); d = d.AddSeconds(Math.Round(d.TimeOfDay.TotalSeconds / 60.0) * 60 - d.TimeOfDay.TotalSeconds); return true; }
        catch (ArgumentException) { return false; }
    }

    static string Display(Cell c, bool date1904)
    {
        if (!c.Num.HasValue) return Trunc(c.Text, 60);
        DateTime d;
        if (c.IsDate && ToDate(c.Num.Value, date1904, out d))
            return c.Num.Value < 1 ? TimeText(c.Num.Value)
                 : d.TimeOfDay.TotalMinutes >= 1 ? d.ToString("dd-MM-yyyy HH:mm", Inv) : d.ToString("dd-MM-yyyy", Inv);
        return c.Num.Value.ToString("0.##########", Inv);
    }

    // ==================================================================== stored files
    static string Root { get { return HostingEnvironment.MapPath(Setting("Folder", "~/App_Data/Imports")); } }

    static string SaveFile(int importId, string ext, byte[] bytes)
    {
        string root = Root;
        if (root == null) return null;
        string rel = DateTime.Now.ToString("yyyy'/'MM", Inv);
        string dir = Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(dir);
        string name = "import" + importId.ToString("000000", Inv) + ext;
        File.WriteAllBytes(Path.Combine(dir, name), bytes);
        return rel + "/" + name;
    }

    /// <summary>Full path of a kept upload, or null.</summary>
    public static string FilePath(string rel)
    {
        if (string.IsNullOrEmpty(rel) || rel.Contains("..") || rel.Contains(";")) return null;
        string root = Root;
        return root == null ? null : Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
    }

    static object Get(Dictionary<string, object> d, string key)
    {
        object v;
        return d != null && d.TryGetValue(key, out v) ? v : null;
    }

    static string Trunc(string s, int max) { return s == null || s.Length <= max ? s : s.Substring(0, max); }
}
````

## 22. `WineryERP/Site.master`

````aspx
<%@ Master Language="C#" AutoEventWireup="true" CodeFile="Site.master.cs" Inherits="SiteMaster" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <meta name="theme-color" content="#5b0714" />
    <title>Sukri Vineyards ERP</title>
    <link rel="icon" href="favicon.ico" sizes="any" />
    <link rel="icon" type="image/png" sizes="32x32" href="Assets/img/favicon-32.png" />
    <link rel="apple-touch-icon" href="Assets/img/apple-touch-icon.png" />
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&amp;display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="Assets/css/site.css" rel="stylesheet" />
</head>
<body>
    <div class="app">
        <div class="sidebar-col">
            <aside class="offcanvas-lg offcanvas-start sidebar" tabindex="-1" id="sidebar" aria-labelledby="sidebarLabel">
                <div class="offcanvas-header">
                    <span class="brand brand-sm" id="sidebarLabel"><img src="Assets/img/logo-white.png" alt="Sukri Vineyards" class="brand-logo-sm" /><span class="visually-hidden">Sukri Vineyards ERP</span></span>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="offcanvas" data-bs-target="#sidebar" aria-label="Close"></button>
                </div>
                <div class="offcanvas-body">
                    <div class="sidebar-inner">
                        <a class="brand brand-logo d-none d-lg-flex" href="Default.aspx" title="Dashboard">
                            <img src="Assets/img/logo-white.png" alt="Sukri Vineyards" width="148" height="92" />
                            <small>Estate ERP</small>
                        </a>
                        <nav class="nav-menu" aria-label="Main">
                            <asp:Literal ID="litMenu" runat="server" />
                        </nav>
                    </div>
                </div>
            </aside>
        </div>

        <div class="main">
            <header class="topbar">
                <button class="btn btn-icon d-lg-none" type="button" data-bs-toggle="offcanvas" data-bs-target="#sidebar" aria-controls="sidebar" aria-label="Open menu">
                    <i class="bi bi-list"></i>
                </button>
                <div class="topbar-title text-truncate"><asp:ContentPlaceHolder ID="Heading" runat="server" /></div>
                <div class="dropdown ms-auto">
                    <button class="btn user-chip dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">
                        <span class="avatar"><%: Initials %></span>
                        <span class="d-none d-sm-inline text-start lh-sm">
                            <span class="d-block fw-semibold"><%: DisplayName %></span>
                            <small class="text-body-secondary"><%: RoleName %></small>
                        </span>
                    </button>
                    <ul class="dropdown-menu dropdown-menu-end shadow-sm">
                        <li><span class="dropdown-item-text small text-body-secondary">Signed in as <b><%: LoginName %></b></span></li>
                        <li><hr class="dropdown-divider" /></li>
                        <li><a class="dropdown-item" href="Login.aspx?logout=1"><i class="bi bi-box-arrow-right me-2"></i>Sign out</a></li>
                    </ul>
                </div>
            </header>

            <main class="content">
                <asp:ContentPlaceHolder ID="MainContent" runat="server" />
            </main>
        </div>
    </div>

    <div class="toast-container position-fixed bottom-0 end-0 p-3" id="toasts" aria-live="polite"></div>

    <script>window.APP = <asp:Literal ID="litApp" runat="server" />;</script>
    <script src="https://cdn.jsdelivr.net/npm/jquery@3.7.1/dist/jquery.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
    <script src="Assets/js/app.js"></script>
    <script src="Assets/js/tankviz.js"></script>
    <asp:ContentPlaceHolder ID="Scripts" runat="server" />
</body>
</html>
````

## 23. `WineryERP/Site.master.cs`

````csharp
using System;
using System.Linq;
using System.Text;
using System.Web;

public partial class SiteMaster : System.Web.UI.MasterPage
{
    protected string DisplayName, RoleName, LoginName, Initials;

    protected void Page_Load(object sender, EventArgs e)
    {
        LoginName = Auth.UserName;
        DisplayName = Auth.FullName;
        RoleName = Auth.Role;
        Initials = string.Concat((DisplayName ?? "?").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                   .Take(2).Select(p => char.ToUpperInvariant(p[0])));

        litMenu.Text = BuildMenu();
        litApp.Text = "{\"user\":\"" + HttpUtility.JavaScriptStringEncode(LoginName) +
                      "\",\"name\":\"" + HttpUtility.JavaScriptStringEncode(DisplayName) +
                      "\",\"role\":\"" + HttpUtility.JavaScriptStringEncode(RoleName) +
                      "\",\"canApprove\":" + (Auth.CanApprove() ? "true" : "false") + "}";
    }

    string BuildMenu()
    {
        string page = (Request.AppRelativeCurrentExecutionFilePath ?? "").ToLowerInvariant();
        string current = page.EndsWith("/manage.aspx") ? (Request.QueryString["e"] ?? "") : "";
        var sb = new StringBuilder();

        sb.Append(Link("Default.aspx", "bi-speedometer2", "Dashboard", page.EndsWith("/default.aspx")));
        sb.Append(Link("Tanks.aspx", "bi-bucket-fill", "Tank Capacity", page.EndsWith("/tanks.aspx")));
        sb.Append(Link("Trace.aspx", "bi-diagram-2", "Batch Traceability", page.EndsWith("/trace.aspx")));

        int i = 0;
        foreach (string module in Registry.Modules)
        {
            var items = Registry.List.Where(x => x.Module == module && Auth.CanRead(x)).ToList();
            if (items.Count == 0) continue;
            bool open = items.Any(x => string.Equals(x.Name, current, StringComparison.OrdinalIgnoreCase));
            string id = "mod" + (i++);
            sb.Append("<div class=\"nav-section\">");
            sb.Append("<button type=\"button\" class=\"nav-section-toggle" + (open ? "" : " collapsed") + "\" data-bs-toggle=\"collapse\" data-bs-target=\"#" + id +
                      "\" aria-expanded=\"" + (open ? "true" : "false") + "\"><span>" + HttpUtility.HtmlEncode(module) + "</span><i class=\"bi bi-chevron-down\"></i></button>");
            sb.Append("<div class=\"collapse" + (open ? " show" : "") + "\" id=\"" + id + "\">");
            foreach (var en in items)
            {
                bool active = string.Equals(en.Name, current, StringComparison.OrdinalIgnoreCase);
                sb.Append(Link("Manage.aspx?e=" + HttpUtility.UrlEncode(en.Name), en.Icon, en.Title, active));
            }
            sb.Append("</div></div>");
        }
        return sb.ToString();
    }

    static string Link(string href, string icon, string text, bool active)
    {
        return "<a class=\"nav-item-link" + (active ? " active" : "") + "\" href=\"" + HttpUtility.HtmlAttributeEncode(href) + "\"" +
               (active ? " aria-current=\"page\"" : "") + "><i class=\"bi " + icon + "\"></i><span>" + HttpUtility.HtmlEncode(text) + "</span></a>";
    }
}
````

## 24. `WineryERP/Login.aspx`

````aspx
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="LoginPage" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="theme-color" content="#5b0714" />
    <title>Sign in | Sukri Vineyards ERP</title>
    <link rel="icon" href="favicon.ico" sizes="any" />
    <link rel="icon" type="image/png" sizes="32x32" href="Assets/img/favicon-32.png" />
    <link rel="apple-touch-icon" href="Assets/img/apple-touch-icon.png" />
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&amp;display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="Assets/css/site.css" rel="stylesheet" />
</head>
<body class="login-body">
    <div class="login-wrap">
        <section class="login-hero d-none d-lg-flex">
            <div>
                <img src="Assets/img/logo-white.png" alt="Sukri Vineyards" class="hero-logo" width="200" height="125" />
                <h1>From vine to bottle,<br />every litre accounted for.</h1>
                <p>Harvest and Brix by section and row, fermenters and barrels, lab and cellar logs, bottling line, excise labels, store and dispatch approvals - in one place.</p>
                <ul class="hero-points">
                    <li><i class="bi bi-check2-circle"></i> Live tank &amp; barrel volumes</li>
                    <li><i class="bi bi-check2-circle"></i> Batch traceability</li>
                    <li><i class="bi bi-check2-circle"></i> Works on mobile, tablet and desktop</li>
                </ul>
            </div>
            <div class="hero-tanks" id="heroTanks" aria-hidden="true"></div>
        </section>

        <section class="login-panel">
            <form id="form1" runat="server" class="login-card" defaultbutton="btnLogin">
                <div class="login-logo"><img src="Assets/img/logo.png" alt="Sukri Vineyards" width="180" height="112" /></div>
                <h2 class="h3 mb-1">Sign in</h2>
                <p class="text-body-secondary mb-4">Sukri Vineyards Estate ERP &middot; Jabalpur</p>

                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger py-2 small" role="alert">
                    <i class="bi bi-exclamation-triangle me-1"></i><asp:Literal ID="litError" runat="server" />
                </asp:Panel>

                <div class="mb-3">
                    <label class="form-label" for="txtUser">Username</label>
                    <asp:TextBox ID="txtUser" runat="server" CssClass="form-control form-control-lg" autocomplete="username" MaxLength="50" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtPass">Password</label>
                    <asp:TextBox ID="txtPass" runat="server" TextMode="Password" CssClass="form-control form-control-lg" autocomplete="current-password" MaxLength="100" />
                </div>
                <div class="form-check mb-4">
                    <asp:CheckBox ID="chkRemember" runat="server" />
                    <label class="form-check-label" for="chkRemember">Keep me signed in for 7 days</label>
                </div>
                <asp:Button ID="btnLogin" runat="server" Text="Sign in" CssClass="btn btn-primary btn-lg w-100" OnClick="btnLogin_Click" />

                <details class="demo-logins mt-4">
                    <summary>Demo logins</summary>
                    <table class="table table-sm small mt-2 mb-0">
                        <tr><td>admin</td><td>Admin@123</td><td>Admin</td></tr>
                        <tr><td>management</td><td>Manage@123</td><td>Approves dispatch</td></tr>
                        <tr><td>cellar</td><td>Cellar@123</td><td>Cellar Master</td></tr>
                        <tr><td>vineyard</td><td>Vine@1234</td><td>Vineyard</td></tr>
                        <tr><td>bottling</td><td>Bottle@123</td><td>Bottling</td></tr>
                        <tr><td>store</td><td>Store@123</td><td>Store</td></tr>
                        <tr><td>dispatch</td><td>Dispatch@123</td><td>Dispatch</td></tr>
                    </table>
                    <p class="small text-body-secondary mt-2 mb-0">Change these passwords in User Accounts after first login.</p>
                </details>
            </form>
        </section>
    </div>
    <script src="Assets/js/tankviz.js"></script>
    <script>
        (function () {
            var demo = [
                { VesselCode: 'F5', VesselType: 'Fermentation Tank', CapacityLitres: 6000, CurrentLitres: 4300, FillPct: 72, CurrentWineType: 'Red' },
                { VesselCode: 'V3', VesselType: 'Storage Tank', CapacityLitres: 4000, CurrentLitres: 1750, FillPct: 44, CurrentWineType: 'White' },
                { VesselCode: 'V5', VesselType: 'Concrete Vat', CapacityLitres: 2500, CurrentLitres: 1950, FillPct: 78, CurrentWineType: 'Red' },
                { VesselCode: 'B1', VesselType: 'Oak Barrel', CapacityLitres: 225, CurrentLitres: 225, FillPct: 96, CurrentWineType: 'Red' }
            ];
            var el = document.getElementById('heroTanks');
            if (el && window.TankViz) el.innerHTML = demo.map(function (v) { return '<div>' + TankViz.svg(v, { size: 'sm' }) + '</div>'; }).join('');
        })();
    </script>
</body>
</html>
````

## 25. `WineryERP/Login.aspx.cs`

````csharp
using System;
using System.Web;
using System.Web.Security;

public partial class LoginPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        chkRemember.InputAttributes["class"] = "form-check-input";
        if (Request.QueryString["logout"] == "1")
        {
            FormsAuthentication.SignOut();
            Response.Redirect("Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        if (!IsPostBack)
        {
            if (User.Identity.IsAuthenticated) { Response.Redirect("Default.aspx", false); Context.ApplicationInstance.CompleteRequest(); return; }
            try { Auth.EnsureDefaultUsers(); }
            catch (Exception ex) { ShowError("Database is not reachable. Check the connection string in Web.config and that 01_Schema.sql has been run. (" + ex.Message + ")"); }
            txtUser.Focus();
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string role, fullName;
        string user = txtUser.Text.Trim();
        try
        {
            Auth.EnsureDefaultUsers();
            if (!Auth.Validate(user, txtPass.Text, out role, out fullName))
            {
                ShowError("Invalid username or password.");
                return;
            }
        }
        catch (Exception ex)
        {
            ShowError("Cannot sign in - database error: " + ex.Message);
            return;
        }

        Auth.SignIn(user, role, fullName, chkRemember.Checked);
        string ret = Request.QueryString["ReturnUrl"];
        bool local = !string.IsNullOrEmpty(ret) && ret.StartsWith("/") && !ret.StartsWith("//") && !ret.StartsWith("/\\")
                     && !ret.ToLowerInvariant().Contains("login.aspx");
        Response.Redirect(local ? ret : "Default.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }

    void ShowError(string message)
    {
        pnlError.Visible = true;
        litError.Text = HttpUtility.HtmlEncode(message);
    }
}
````

## 26. `WineryERP/Default.aspx`

````aspx
<%@ Page Title="Dashboard | Sukri Vineyards" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="DefaultPage" %>

<asp:Content ContentPlaceHolderID="Heading" runat="server">
    <span class="fw-semibold">Dashboard</span>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div id="dashboardPage">
        <div class="page-head">
            <div class="flex-grow-1 min-w-0">
                <h1 class="page-title">Good day, <%: FirstName %></h1>
                <p class="page-desc">Season <b id="seasonLabel">-</b> at a glance: vineyard, cellar, bottling, store and dispatch.</p>
            </div>
            <div class="page-actions">
                <button type="button" class="btn btn-outline-secondary" id="btnReload"><i class="bi bi-arrow-clockwise"></i><span class="d-none d-md-inline ms-1">Refresh</span></button>
            </div>
        </div>

        <div class="row row-cols-2 row-cols-md-3 row-cols-xl-6 g-3 mb-3" id="kpis">
            <div class="col"><div class="kpi skeleton"></div></div><div class="col"><div class="kpi skeleton"></div></div>
            <div class="col"><div class="kpi skeleton"></div></div><div class="col"><div class="kpi skeleton"></div></div>
            <div class="col"><div class="kpi skeleton"></div></div><div class="col"><div class="kpi skeleton"></div></div>
        </div>

        <div class="row g-3 mb-3">
            <div class="col-12 col-xl-8">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-database"></i> Tanks, vats &amp; barrels</h2>
                        <a href="Tanks.aspx" class="small">Tank capacity <i class="bi bi-arrow-right"></i></a>
                    </div>
                    <div class="panel-body" id="vessels"></div>
                </div>
            </div>
            <div class="col-12 col-xl-4">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-send-check"></i> Dispatches awaiting approval</h2>
                        <a href="Manage.aspx?e=Dispatches" class="small">All</a>
                    </div>
                    <div class="panel-body p-0" id="pending"></div>
                </div>
            </div>
        </div>

        <div class="row g-3 mb-3 d-none" id="monitorRow">
            <div class="col-12 col-xl-5">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-thermometer-half"></i> Temperature &amp; climate today</h2>
                        <a href="Manage.aspx?e=TankTempToday" class="small">Tanks</a>
                    </div>
                    <div class="panel-body" id="monitorTemp"></div>
                </div>
            </div>
            <div class="col-12 col-md-6 col-xl-3">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-prescription2"></i> Lab reagents</h2>
                        <a href="Manage.aspx?e=ReagentStock" class="small">Expiry</a>
                    </div>
                    <div class="panel-body p-0" id="monitorLab"></div>
                </div>
            </div>
            <div class="col-12 col-md-6 col-xl-4">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-lightning-charge"></i> Energy this month</h2>
                        <a href="Manage.aspx?e=EnergyMonthly" class="small">Summary</a>
                    </div>
                    <div class="panel-body p-0" id="monitorEnergy"></div>
                </div>
            </div>
        </div>
        <div class="row g-3 mb-3">
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-pie-chart"></i> Harvest by variety</h2></div>
                    <div class="panel-body"><div class="chart-box"><canvas id="chVariety" aria-label="Harvest by variety"></canvas></div></div>
                </div>
            </div>
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-calendar-week"></i> Harvest by week</h2></div>
                    <div class="panel-body"><div class="chart-box"><canvas id="chWeek" aria-label="Harvest by week"></canvas></div></div>
                </div>
            </div>
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-grid-3x3"></i> Harvest by section / row</h2></div>
                    <div class="panel-body"><div class="chart-box"><canvas id="chSection" aria-label="Harvest by section and row"></canvas></div></div>
                </div>
            </div>
        </div>

        <div class="row g-3 mb-3">
            <div class="col-12 col-lg-6">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-droplet-half"></i> Latest Brix by row <span class="text-body-secondary fw-normal small">(target 22-25)</span></h2>
                        <a href="Manage.aspx?e=BrixReadings" class="small">Readings</a>
                    </div>
                    <div class="panel-body p-0" id="brix"></div>
                </div>
            </div>
            <div class="col-12 col-lg-6">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-diagram-3"></i> Latest bottling run</h2>
                        <a href="Manage.aspx?e=BottlingStages" class="small">Line log</a>
                    </div>
                    <div class="panel-body" id="bottling"></div>
                </div>
            </div>
        </div>

        <div class="row g-3">
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-boxes"></i> Cellar room bottles</h2><a href="Manage.aspx?e=FinishedStock" class="small">Stock</a></div>
                    <div class="panel-body p-0" id="finished"></div>
                </div>
            </div>
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-journal-bookmark"></i> Cellar master log</h2><a href="Manage.aspx?e=CellarLogs" class="small">Logbook</a></div>
                    <div class="panel-body p-0" id="cellar"></div>
                </div>
            </div>
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-exclamation-triangle"></i> Low stock</h2><a href="Manage.aspx?e=StockSummary" class="small">Store</a></div>
                    <div class="panel-body p-0" id="lowStock"></div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.4/dist/chart.umd.js"></script>
    <script src="Assets/js/dashboard.js"></script>
</asp:Content>
````

## 27. `WineryERP/Default.aspx.cs`

````csharp
using System;

public partial class DefaultPage : System.Web.UI.Page
{
    protected string FirstName;

    protected void Page_Load(object sender, EventArgs e)
    {
        string name = Auth.FullName ?? "";
        FirstName = name.Split(' ')[0];
    }
}
````

## 28. `WineryERP/Tanks.aspx`

````aspx
<%@ Page Title="Tank Capacity | Sukri Vineyards" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Tanks.aspx.cs" Inherits="TanksPage" %>

<asp:Content ContentPlaceHolderID="Heading" runat="server">
    <span class="crumb">Winery &amp; Cellar</span><span class="crumb-sep">/</span><span class="fw-semibold">Tank Capacity</span>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div id="tanksPage">
        <div class="page-head">
            <div class="page-head-icon"><i class="bi bi-bucket-fill"></i></div>
            <div class="flex-grow-1 min-w-0">
                <h1 class="page-title">Tank capacity</h1>
                <p class="page-desc">Live level of every fermenter, storage tank, vat and barrel, calculated from fills, transfers and bottling. Select a vessel for its movement history.</p>
            </div>
            <div class="page-actions">
                <a class="btn btn-outline-secondary" href="Manage.aspx?e=TankFillings"><i class="bi bi-box-arrow-in-down"></i><span class="d-none d-md-inline ms-1">Fill tank</span></a>
                <a class="btn btn-outline-secondary" href="Manage.aspx?e=Transfers"><i class="bi bi-arrow-left-right"></i><span class="d-none d-md-inline ms-1">Transfer</span></a>
                <button type="button" class="btn btn-primary" id="btnReload"><i class="bi bi-arrow-clockwise"></i><span class="ms-1">Refresh</span></button>
            </div>
        </div>

        <div class="row g-3 mb-3" id="tankSummary">
            <div class="col-6 col-lg-3"><div class="kpi skeleton"></div></div>
            <div class="col-6 col-lg-3"><div class="kpi skeleton"></div></div>
            <div class="col-6 col-lg-3"><div class="kpi skeleton"></div></div>
            <div class="col-6 col-lg-3"><div class="kpi skeleton"></div></div>
        </div>

        <div class="card panel mb-3">
            <div class="panel-head flex-wrap">
                <h2 class="panel-title"><i class="bi bi-bar-chart-steps"></i> Utilisation by vessel type</h2>
                <div class="legend-inline"><span><i class="sw sw-red"></i>Red wine</span><span><i class="sw sw-white"></i>White wine</span><span><i class="sw sw-free"></i>Free capacity</span></div>
            </div>
            <div class="panel-body" id="typeBars"></div>
        </div>

        <div class="toolbar toolbar-plain mb-3">
            <div class="btn-group seg" role="group" aria-label="Vessel type" id="typeFilter">
                <button type="button" class="btn active" data-type="">All</button>
                <button type="button" class="btn" data-type="Fermentation Tank">Fermenters</button>
                <button type="button" class="btn" data-type="Storage">Storage &amp; vats</button>
                <button type="button" class="btn" data-type="Oak Barrel">Barrels</button>
            </div>
            <div class="btn-group seg" role="group" aria-label="Fill state" id="stateFilter">
                <button type="button" class="btn active" data-state="">Any level</button>
                <button type="button" class="btn" data-state="filled">In use</button>
                <button type="button" class="btn" data-state="empty">Empty</button>
            </div>
            <div class="input-group search-box ms-lg-auto">
                <span class="input-group-text"><i class="bi bi-search"></i></span>
                <input type="search" class="form-control" id="txtTankSearch" placeholder="Vessel, batch or variety" aria-label="Search vessels" />
            </div>
        </div>

        <div class="tank-grid" id="tankGrid">
            <div class="empty-state"><span class="spinner-border"></span></div>
        </div>

        <div class="modal fade" id="vesselModal" tabindex="-1" aria-labelledby="vesselTitle" aria-hidden="true">
            <div class="modal-dialog modal-xl modal-dialog-scrollable modal-fullscreen-md-down">
                <div class="modal-content">
                    <div class="modal-header">
                        <h2 class="modal-title h5" id="vesselTitle">Vessel</h2>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body" id="vesselBody"></div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script src="Assets/js/tanks.js"></script>
</asp:Content>
````

## 29. `WineryERP/Tanks.aspx.cs`

````csharp
using System;

/// <summary>Tank capacity page: visual live levels of all vessels. Data comes from Api.ashx?action=tanks.</summary>
public partial class TanksPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e) { }
}
````

## 30. `WineryERP/Manage.aspx`

````aspx
<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Manage.aspx.cs" Inherits="ManagePage" %>

<asp:Content ContentPlaceHolderID="Heading" runat="server">
    <span class="crumb"><%: Entity.Module %></span>
    <span class="crumb-sep">/</span>
    <span class="fw-semibold"><%: Entity.Title %></span>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div id="managePage" data-entity="<%: Entity.Name %>">

        <div class="page-head">
            <div class="page-head-icon"><i class="bi <%: Entity.Icon %>"></i></div>
            <div class="flex-grow-1 min-w-0">
                <h1 class="page-title"><%: Entity.Title %></h1>
                <p class="page-desc"><%: Entity.Description %></p>
            </div>
            <div class="page-actions">
                <button type="button" class="btn btn-outline-secondary" id="btnRefresh" title="Refresh"><i class="bi bi-arrow-clockwise"></i><span class="d-none d-md-inline ms-1">Refresh</span></button>
                <button type="button" class="btn btn-outline-secondary" id="btnExport" title="Export CSV"><i class="bi bi-filetype-csv"></i><span class="d-none d-md-inline ms-1">Export</span></button>
                <button type="button" class="btn btn-outline-primary d-none" id="btnPhoto" title="Take a photo of the paper register and let the system fill in the entries"><i class="bi bi-camera"></i><span class="ms-1">Enter from photo</span></button>
                <button type="button" class="btn btn-outline-primary d-none" id="btnExcel" title="Upload entries from an Excel or CSV file"><i class="bi bi-file-earmark-spreadsheet"></i><span class="ms-1">Upload Excel</span></button>
                <button type="button" class="btn btn-primary d-none" id="btnAdd"><i class="bi bi-plus-lg"></i><span class="ms-1">Add</span></button>
            </div>
        </div>

        <div class="card panel">
            <div class="toolbar">
                <div class="input-group search-box">
                    <span class="input-group-text"><i class="bi bi-search"></i></span>
                    <input type="search" class="form-control" id="txtSearch" placeholder="Search..." aria-label="Search" />
                </div>
                <div class="date-range d-none" id="dateRange">
                    <input type="date" class="form-control" id="dtFrom" aria-label="From date" />
                    <span class="text-body-secondary small">to</span>
                    <input type="date" class="form-control" id="dtTo" aria-label="To date" />
                </div>
                <select class="form-select page-size" id="ddlSize" aria-label="Rows per page">
                    <option value="10">10 / page</option>
                    <option value="25" selected="selected">25 / page</option>
                    <option value="50">50 / page</option>
                    <option value="100">100 / page</option>
                </select>
            </div>

            <div class="table-responsive grid-wrap">
                <table class="table table-hover align-middle grid table-cards mb-0">
                    <thead id="gridHead"></thead>
                    <tbody id="gridBody">
                        <tr><td class="text-center py-5 text-body-secondary"><span class="spinner-border spinner-border-sm me-2"></span>Loading...</td></tr>
                    </tbody>
                </table>
            </div>

            <div class="grid-footer">
                <div class="small text-body-secondary" id="gridInfo"></div>
                <nav aria-label="Pages"><ul class="pagination pagination-sm mb-0" id="pager"></ul></nav>
            </div>
        </div>

        <!-- Add / edit form (built from metadata) -->
        <div class="modal fade" id="formModal" tabindex="-1" aria-labelledby="formTitle" aria-hidden="true">
            <div class="modal-dialog modal-lg modal-dialog-scrollable modal-fullscreen-sm-down">
                <div class="modal-content">
                    <div class="modal-header">
                        <h2 class="modal-title h5" id="formTitle">Record</h2>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <div class="alert alert-danger d-none" id="formErrors" role="alert"></div>
                        <div class="row g-3" id="entityForm" novalidate="novalidate"></div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancel</button>
                        <button type="button" class="btn btn-primary" id="btnSave"><i class="bi bi-check2 me-1"></i>Save</button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Photo entry and Excel upload: capture (photo) or upload (file) -> reading -> review -->
        <div class="modal fade" id="photoModal" tabindex="-1" aria-labelledby="peTitle" aria-hidden="true">
            <div class="modal-dialog modal-xl modal-dialog-scrollable modal-fullscreen-lg-down pe-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h2 class="modal-title h5" id="peTitle">Enter from photo</h2>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">

                        <div id="peCapture">
                            <div class="alert alert-warning d-none" id="peNotReady" role="alert">
                                <i class="bi bi-exclamation-triangle me-1"></i>Photo entry is not set up on this server yet. The administrator needs to add the AI service key in Web.config (see the user manual, section 15). You can still use <b>Add</b> to type entries.
                            </div>
                            <p class="mb-3">Photograph the page of the paper register. The entries are read for you and shown here for checking; <b>nothing is saved until you press Save</b>.</p>
                            <div class="pe-capture-btns">
                                <label class="btn btn-primary btn-lg pe-big">
                                    <input type="file" id="peCamera" accept="image/*" capture="environment" hidden />
                                    <i class="bi bi-camera-fill"></i><span>Take photo</span>
                                </label>
                                <label class="btn btn-outline-secondary btn-lg pe-big">
                                    <input type="file" id="peGallery" accept="image/jpeg,image/png,image/webp,image/*" multiple hidden />
                                    <i class="bi bi-images"></i><span>Choose photos</span>
                                </label>
                            </div>
                            <div class="pe-thumbs d-none" id="peThumbs"></div>
                            <div class="pe-tips">
                                <div class="fw-semibold mb-1"><i class="bi bi-lightbulb me-1"></i>For the best reading</div>
                                <ul class="mb-0">
                                    <li>Lay the page flat in good light, without shadows or glare.</li>
                                    <li>Fit the whole page in the frame, including the headings and the date.</li>
                                    <li>One page per photo; up to <span id="peMax">6</span> pages at a time.</li>
                                    <li>Write the date and section once at the top of the sheet; it is applied to every line.</li>
                                </ul>
                            </div>
                            <p class="small text-body-secondary mt-3 mb-0"><i class="bi bi-shield-lock me-1"></i>Photos are sent securely to the AI reading service to be read, and kept on this server with the photo entry log so entries can be checked later.</p>
                        </div>

                        <div id="peUpload" class="d-none">
                            <p class="mb-3">Upload an Excel workbook (.xlsx) or a CSV file with one entry per row. The entries are shown here for checking; <b>nothing is saved until you press Save</b>.</p>
                            <div class="pe-drop" id="peDrop">
                                <i class="bi bi-file-earmark-spreadsheet pe-drop-icon"></i>
                                <div class="fw-semibold pe-drop-hint">Drop the Excel file here</div>
                                <div class="small text-body-secondary mb-2 pe-drop-hint">or</div>
                                <label class="btn btn-primary">
                                    <input type="file" id="peFile" accept=".xlsx,.xlsm,.csv,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet,text/csv" hidden />
                                    <i class="bi bi-folder2-open me-1"></i>Choose file
                                </label>
                            </div>
                            <div class="pe-tips">
                                <div class="fw-semibold mb-1"><i class="bi bi-lightbulb me-1"></i>Starting a new sheet?</div>
                                <p class="mb-2">Download the template for this register: it has the right columns, dropdowns for names and choices, and a help sheet.</p>
                                <a class="btn btn-outline-secondary btn-sm" id="peTemplate" href="#" download><i class="bi bi-download me-1"></i>Download template</a>
                                <ul class="mt-3 mb-0">
                                    <li>Your own sheet works too: columns are matched by their headings, and you can change the matching after upload.</li>
                                    <li>One entry per row. Title rows above the headings and blank rows are skipped.</li>
                                    <li>Up to <span id="peMaxRows">2,000</span> rows per file. An old .xls file must be saved as .xlsx first.</li>
                                </ul>
                            </div>
                        </div>

                        <div id="peReading" class="d-none">
                            <div class="pe-reading">
                                <div class="spinner-border text-primary" role="status"></div>
                                <p class="mt-3 mb-1 fw-semibold" id="peReadingText">Reading...</p>
                                <p class="small text-body-secondary mb-0">Keep this screen open.</p>
                            </div>
                        </div>

                        <div id="peReview" class="d-none">
                            <p class="mb-2" id="peSummary"></p>
                            <div class="alert alert-info py-2 small d-none" id="peNotes"></div>
                            <div class="alert alert-warning d-none" id="peEmpty"></div>
                            <div class="alert alert-warning py-2 small d-none" id="peMissing"></div>
                            <details class="pe-cols-panel d-none" id="peColsPanel">
                                <summary class="fw-semibold" id="peColsSummary">Columns</summary>
                                <div class="pe-cols-body">
                                    <div class="d-flex flex-wrap align-items-center gap-2 mb-2" id="peSheetWrap">
                                        <label class="form-label mb-0" for="peSheet">Sheet</label>
                                        <select class="form-select form-select-sm w-auto" id="peSheet"></select>
                                    </div>
                                    <p class="small text-body-secondary mb-2">Each column of the file and the field it fills. Changing a column reads the file again and replaces the entries below.</p>
                                    <div class="pe-cols" id="peCols"></div>
                                </div>
                            </details>
                            <div class="row g-3">
                                <div class="col-12 col-lg-4" id="pePhotoCol">
                                    <details class="pe-photo-panel" id="pePhotoPanel" open>
                                        <summary class="fw-semibold">Photo</summary>
                                        <div class="d-flex flex-wrap gap-1 align-items-center my-2">
                                            <div class="d-flex flex-wrap gap-1" id="pePageTabs"></div>
                                            <div class="btn-group btn-group-sm ms-auto" role="group" aria-label="Zoom">
                                                <button type="button" class="btn btn-outline-secondary" data-pe-zoom="out" aria-label="Zoom out"><i class="bi bi-zoom-out"></i></button>
                                                <button type="button" class="btn btn-outline-secondary" data-pe-zoom="fit">Fit</button>
                                                <button type="button" class="btn btn-outline-secondary" data-pe-zoom="in" aria-label="Zoom in"><i class="bi bi-zoom-in"></i></button>
                                            </div>
                                        </div>
                                        <div class="pe-photo" id="pePhotoBox"></div>
                                    </details>
                                </div>
                                <div class="col-12 col-lg-8" id="peGridCol">
                                    <div class="pe-legend small text-body-secondary mb-2">
                                        <span><i class="pe-sw pe-sw-unsure"></i><span id="peLegendUnsure">Check against the photo</span></span>
                                        <span><i class="pe-sw pe-sw-missing"></i>Required, still empty</span>
                                        <span>Untick an entry to leave it out.</span>
                                        <label class="form-check form-check-inline mb-0 d-none" id="peOnlyWrap"><input type="checkbox" class="form-check-input" id="peOnly" /> <span class="form-check-label">Only entries to check</span></label>
                                        <button type="button" class="btn btn-sm btn-outline-secondary d-lg-none ms-auto" id="peToggleAll"><i class="bi bi-ui-checks-grid me-1"></i>Set for all rows</button>
                                    </div>
                                    <div class="table-responsive pe-grid-wrap">
                                        <table class="table table-sm align-middle pe-table mb-0" id="peGrid"></table>
                                    </div>
                                    <div class="pe-pager d-none" id="pePager"></div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <div id="peFootCapture" class="d-flex gap-2 w-100 justify-content-end">
                            <button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancel</button>
                            <button type="button" class="btn btn-primary" id="peRead" disabled="disabled"><i class="bi bi-magic me-1"></i>Read entries</button>
                        </div>
                        <div id="peFootReading" class="d-none w-100 text-end">
                            <button type="button" class="btn btn-light" id="peCancelRead">Cancel</button>
                        </div>
                        <div id="peFootReview" class="d-none d-flex flex-wrap gap-2 w-100">
                            <button type="button" class="btn btn-outline-secondary" id="peBack"><i class="bi bi-arrow-left me-1"></i><span id="peBackLabel">Photos</span></button>
                            <button type="button" class="btn btn-outline-secondary" id="peAddRow"><i class="bi bi-plus-lg me-1"></i>Add a row</button>
                            <button type="button" class="btn btn-primary ms-auto" id="peSave"><i class="bi bi-check2 me-1"></i>Save</button>
                            <button type="button" class="btn btn-success ms-auto d-none" id="peDone"><i class="bi bi-check2-all me-1"></i>Done</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script src="Assets/js/photoentry.js"></script>
    <script src="Assets/js/manage.js"></script>
</asp:Content>
````

## 31. `WineryERP/Manage.aspx.cs`

````csharp
using System;

/// <summary>
/// Generic register page. The grid, filters and add/edit form are rendered client-side
/// from the register's metadata and all data moves through Api.ashx with AJAX.
/// </summary>
public partial class ManagePage : System.Web.UI.Page
{
    protected EntityDef Entity;

    protected void Page_PreInit(object sender, EventArgs e)
    {
        Entity = Registry.Get(Request.QueryString["e"]);
        if (Entity == null || !Auth.CanRead(Entity))
            Response.Redirect("Default.aspx", true);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Title = Entity.Title + " | Sukri Vineyards";
    }
}
````

## 32. `WineryERP/Trace.aspx`

````aspx
<%@ Page Title="Batch Traceability | Sukri Vineyards" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Trace.aspx.cs" Inherits="TracePage" %>

<asp:Content ContentPlaceHolderID="Heading" runat="server">
    <span class="fw-semibold">Batch Traceability</span>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div id="tracePage">
        <div class="page-head">
            <div class="page-head-icon"><i class="bi bi-diagram-2"></i></div>
            <div class="flex-grow-1 min-w-0">
                <h1 class="page-title">Batch traceability</h1>
                <p class="page-desc">Follow one lot of wine from the vineyard rows through crushing, fermentation, aging, lab, bottling, excise labels and dispatch.</p>
            </div>
            <div class="page-actions no-print">
                <select class="form-select" id="ddlBatch" aria-label="Choose batch" style="min-width:240px"><option value="">Loading batches...</option></select>
                <button type="button" class="btn btn-outline-secondary" id="btnPrint" disabled="disabled"><i class="bi bi-printer"></i><span class="d-none d-md-inline ms-1">Print</span></button>
            </div>
        </div>
        <div id="traceOut">
            <div class="empty-state"><i class="bi bi-diagram-2"></i><p>Choose a batch to see its full history.</p></div>
        </div>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script src="Assets/js/trace.js"></script>
</asp:Content>
````

## 33. `WineryERP/Trace.aspx.cs`

````csharp
using System;

public partial class TracePage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e) { }
}
````

## 34. `WineryERP/Assets/css/site.css`

````css
/* ==========================================================================
   Sukri Vineyards ERP - enterprise theme
   Neutral slate surfaces, one maroon accent from the Sukri logo, Inter throughout.
   Mobile first: phone < 576, tablet 576-991, desktop >= 992.
   ========================================================================== */
:root {
    /* brand */
    /* Sukri Vineyards maroon (logo colour #5b0714) */
    --brand-900: #3a040d;
    --brand-800: #4a0610;
    --brand-700: #5b0714;
    --brand-600: #7a1626;
    --brand-500: #9e2f42;
    --brand-50:  #fbf1f2;
    /* neutrals */
    --ink:      #101828;
    --text:     #344054;
    --muted:    #667085;
    --subtle:   #98a2b3;
    --line:     #e4e7ec;
    --line-2:   #f2f4f7;
    --surface:  #ffffff;
    --canvas:   #f5f6f8;
    --side:     #17121a;
    --side-2:   #221a24;
    /* status */
    --ok: #067647;   --ok-bg: #ecfdf3;
    --warn: #b54708; --warn-bg: #fffaeb;
    --bad: #b42318;  --bad-bg: #fef3f2;
    --info: #175cd3; --info-bg: #eff8ff;

    --radius: 10px;
    --shadow-xs: 0 1px 2px rgba(16, 24, 40, .05);
    --shadow-md: 0 4px 8px -2px rgba(16, 24, 40, .08), 0 2px 4px -2px rgba(16, 24, 40, .04);
    --sidebar-w: 264px;

    --bs-body-font-family: "Inter", system-ui, -apple-system, "Segoe UI", Roboto, sans-serif;
    --bs-body-font-size: .9rem;
    --bs-body-color: var(--text);
    --bs-body-bg: var(--canvas);
    --bs-emphasis-color: var(--ink);
    --bs-secondary-color: var(--muted);
    --bs-primary: var(--brand-700);
    --bs-primary-rgb: 91, 7, 20;
    --bs-link-color: var(--brand-700);
    --bs-link-color-rgb: 91, 7, 20;
    --bs-link-hover-color: var(--brand-900);
    --bs-link-hover-color-rgb: 58, 4, 13;
    --bs-border-color: var(--line);
    --bs-border-radius: 8px;
}

body { background: var(--canvas); -webkit-font-smoothing: antialiased; font-feature-settings: "cv11", "ss01"; }
h1, h2, h3, h4, h5, h6 { color: var(--ink); letter-spacing: -.01em; }
.min-w-0 { min-width: 0; }
a { text-decoration: none; }
small, .small { font-size: .8em; }

/* ---------- buttons & forms ---------- */
.btn { font-weight: 500; border-radius: 8px; --bs-btn-padding-y: .45rem; --bs-btn-padding-x: .85rem; --bs-btn-font-size: .875rem; }
.btn-primary {
    --bs-btn-bg: var(--brand-700); --bs-btn-border-color: var(--brand-700);
    --bs-btn-hover-bg: var(--brand-800); --bs-btn-hover-border-color: var(--brand-800);
    --bs-btn-active-bg: var(--brand-900); --bs-btn-active-border-color: var(--brand-900);
    --bs-btn-disabled-bg: var(--brand-600); --bs-btn-disabled-border-color: var(--brand-600);
    --bs-btn-focus-shadow-rgb: 91, 7, 20;
    box-shadow: var(--shadow-xs);
}
.btn-outline-secondary {
    --bs-btn-color: var(--text); --bs-btn-bg: #fff; --bs-btn-border-color: #d0d5dd;
    --bs-btn-hover-color: var(--ink); --bs-btn-hover-bg: #f9fafb; --bs-btn-hover-border-color: #d0d5dd;
    --bs-btn-active-color: var(--ink); --bs-btn-active-bg: #f2f4f7; --bs-btn-active-border-color: #d0d5dd;
    box-shadow: var(--shadow-xs);
}
.btn-light { --bs-btn-bg: #fff; --bs-btn-border-color: #d0d5dd; --bs-btn-hover-bg: #f9fafb; --bs-btn-hover-border-color: #d0d5dd; }
.btn-icon { width: 40px; height: 40px; display: inline-flex; align-items: center; justify-content: center; font-size: 1.35rem; color: var(--ink); }
.form-control, .form-select { border-color: #d0d5dd; border-radius: 8px; font-size: .875rem; padding: .5rem .75rem; box-shadow: var(--shadow-xs); color: var(--ink); }
.form-control:focus, .form-select:focus { border-color: var(--brand-500); box-shadow: 0 0 0 4px rgba(158, 47, 66, .12); }
.form-check-input:focus { box-shadow: 0 0 0 4px rgba(158, 47, 66, .12); border-color: var(--brand-500); }
.form-check-input:checked { background-color: var(--brand-700); border-color: var(--brand-700); }
.form-label { font-weight: 500; font-size: .82rem; color: var(--text); margin-bottom: .35rem; }
.form-label .req { color: var(--bad); margin-left: 2px; }
.form-text { font-size: .76rem; color: var(--muted); }
.input-group-text { background: #fff; border-color: #d0d5dd; color: var(--subtle); }
.page-link { color: var(--text); border-color: var(--line); }
.page-link:hover { color: var(--brand-700); background: var(--brand-50); }
.active > .page-link, .page-link.active { background-color: var(--brand-700); border-color: var(--brand-700); color: #fff; }
.modal-content { border: 0; border-radius: 14px; box-shadow: 0 24px 48px -12px rgba(16, 24, 40, .25); }
.modal-header, .modal-footer { border-color: var(--line); }
.modal-header { padding: 1rem 1.25rem; }
.modal-body { padding: 1.25rem; }
.dropdown-menu { border-color: var(--line); border-radius: 10px; box-shadow: var(--shadow-md); font-size: .875rem; }

/* segmented control */
.seg { background: #fff; border: 1px solid #d0d5dd; border-radius: 8px; padding: 2px; box-shadow: var(--shadow-xs); }
.seg .btn { border: 0; border-radius: 6px !important; color: var(--muted); padding: .35rem .75rem; font-size: .82rem; box-shadow: none; }
.seg .btn:hover { color: var(--ink); background: var(--line-2); }
.seg .btn.active { background: var(--brand-50); color: var(--brand-700); font-weight: 600; }

/* ---------- app shell ---------- */
.app { display: flex; min-height: 100vh; }
.main { flex: 1 1 auto; min-width: 0; display: flex; flex-direction: column; }
.sidebar-col { flex: 0 0 auto; }
.sidebar { --bs-offcanvas-width: 280px; --bs-offcanvas-bg: var(--side); color: #d0d5dd; }
.sidebar .offcanvas-header { border-bottom: 1px solid rgba(255, 255, 255, .08); color: #fff; }
.sidebar-inner { width: 100%; padding: .25rem .75rem 2rem; }

@media (min-width: 992px) {
    .sidebar-col {
        width: var(--sidebar-w); position: sticky; top: 0; height: 100vh; overflow-y: auto;
        background: var(--side); border-right: 1px solid #000;
        scrollbar-width: thin; scrollbar-color: rgba(255, 255, 255, .12) transparent;
    }
    .sidebar .offcanvas-body { display: block; }
}

.brand { display: flex; align-items: center; gap: .7rem; color: #fff; font-size: .98rem; font-weight: 700; line-height: 1.15; letter-spacing: -.01em; }
.brand small { display: block; font-weight: 500; font-size: .7rem; letter-spacing: .06em; text-transform: uppercase; color: #98a2b3; margin-top: 2px; }
.sidebar-inner > .brand { padding: 1.15rem .5rem 1.25rem; margin-bottom: .25rem; border-bottom: 1px solid rgba(255, 255, 255, .06); }
.brand:hover { color: #fff; }
.brand-mark {
    width: 36px; height: 36px; border-radius: 9px; display: inline-flex; align-items: center; justify-content: center; flex: 0 0 auto;
    background: linear-gradient(140deg, var(--brand-500), var(--brand-800)); color: #fff;
    box-shadow: 0 1px 2px rgba(0, 0, 0, .3), inset 0 1px 0 rgba(255, 255, 255, .18);
}
.brand-mark.lg { width: 56px; height: 56px; border-radius: 14px; margin-bottom: 1.75rem; }

.nav-menu { display: flex; flex-direction: column; gap: 1px; padding-top: .5rem; }
.nav-item-link {
    display: flex; align-items: center; gap: .7rem; padding: .5rem .7rem; border-radius: 7px;
    color: #c4c9d4; font-size: .85rem; font-weight: 500; transition: background .12s, color .12s;
}
.nav-item-link i { font-size: 1rem; width: 1.15rem; text-align: center; color: #7d8594; transition: color .12s; }
.nav-item-link:hover { background: rgba(255, 255, 255, .05); color: #fff; }
.nav-item-link:hover i { color: #c4c9d4; }
.nav-item-link.active { background: var(--side-2); color: #fff; box-shadow: inset 0 0 0 1px rgba(255, 255, 255, .06); }
.nav-item-link.active i { color: #f27aa4; }
.nav-section { margin-top: .9rem; }
.nav-section-toggle {
    width: 100%; display: flex; justify-content: space-between; align-items: center; background: none; border: 0;
    padding: .3rem .7rem .4rem; color: #6b7280; font-size: .68rem; font-weight: 600; letter-spacing: .09em; text-transform: uppercase;
}
.nav-section-toggle i { transition: transform .2s; font-size: .7rem; }
.nav-section-toggle.collapsed i { transform: rotate(-90deg); }
.nav-section-toggle:hover { color: #d0d5dd; }

.topbar {
    position: sticky; top: 0; z-index: 1020; display: flex; align-items: center; gap: .75rem;
    min-height: 60px; padding: .55rem 1rem; background: rgba(255, 255, 255, .92);
    backdrop-filter: saturate(160%) blur(8px); border-bottom: 1px solid var(--line);
}
.topbar-title { font-size: .875rem; min-width: 0; color: var(--ink); }
.crumb { color: var(--muted); }
.crumb-sep { color: #d0d5dd; margin: 0 .45rem; }
.user-chip { display: flex; align-items: center; gap: .6rem; border: 1px solid var(--line); background: #fff; border-radius: 999px; padding: .2rem .75rem .2rem .2rem; font-size: .82rem; box-shadow: var(--shadow-xs); }
.user-chip:hover { border-color: #d0d5dd; background: #f9fafb; }
.avatar { width: 32px; height: 32px; border-radius: 50%; background: var(--brand-50); color: var(--brand-700); display: inline-flex; align-items: center; justify-content: center; font-weight: 700; font-size: .75rem; }
.content { padding: 1rem; flex: 1 1 auto; width: 100%; max-width: 1680px; }
@media (min-width: 768px) { .content { padding: 1.5rem; } .topbar { padding: .55rem 1.5rem; } }
@media (min-width: 1400px) { .content { padding: 2rem 2.5rem; } }

/* ---------- page header ---------- */
.page-head { display: flex; flex-wrap: wrap; align-items: center; gap: 1rem; margin-bottom: 1.5rem; }
.page-head-icon {
    width: 44px; height: 44px; border-radius: 10px; flex: 0 0 auto; display: flex; align-items: center; justify-content: center;
    background: #fff; border: 1px solid var(--line); color: var(--brand-700); font-size: 1.25rem; box-shadow: var(--shadow-xs);
}
.page-title { font-size: 1.5rem; font-weight: 700; margin: 0; line-height: 1.25; }
.page-desc { margin: .2rem 0 0; color: var(--muted); font-size: .875rem; max-width: 820px; }
.page-actions { display: flex; gap: .5rem; flex-wrap: wrap; align-items: center; }
@media (max-width: 575.98px) {
    .page-actions { width: 100%; } .page-actions > * { flex: 1 1 auto; }
    .page-title { font-size: 1.25rem; } .page-head { margin-bottom: 1rem; }
}

/* ---------- panels ---------- */
.panel { border: 1px solid var(--line); border-radius: 12px; background: var(--surface); box-shadow: var(--shadow-xs); overflow: hidden; }
.panel-head { display: flex; justify-content: space-between; align-items: center; gap: .5rem 1rem; padding: .9rem 1.1rem; border-bottom: 1px solid var(--line); }
.panel-title { font-size: .92rem; font-weight: 600; margin: 0; display: flex; align-items: center; gap: .5rem; color: var(--ink); }
.panel-title i { color: var(--muted); font-size: 1rem; }
.panel-head a.small { font-weight: 600; }
.panel-body { padding: 1.1rem; }
.chart-box { position: relative; height: 250px; }

/* ---------- toolbar & data grid ---------- */
.toolbar { display: flex; flex-wrap: wrap; align-items: center; gap: .6rem; padding: .8rem 1.1rem; border-bottom: 1px solid var(--line); }
.toolbar-plain { padding: 0; border: 0; }
.search-box { flex: 1 1 240px; max-width: 380px; }
.search-box .form-control { border-left: 0; padding-left: 0; }
.search-box .input-group-text { border-right: 0; }
.date-range { display: flex; align-items: center; gap: .4rem; }
.date-range .form-control { width: 150px; }
.page-size { width: auto; margin-left: auto; }
@media (max-width: 575.98px) {
    .search-box { max-width: none; flex-basis: 100%; }
    .date-range { flex: 1 1 100%; } .date-range .form-control { width: auto; flex: 1 1 0; }
    .page-size { margin-left: 0; flex: 1 1 100%; }
    .seg { display: flex; width: 100%; } .seg .btn { flex: 1 1 0; }
}

.grid { font-size: .85rem; color: var(--text); }
.grid thead th {
    background: #f9fafb; color: var(--muted); font-weight: 600; font-size: .72rem; text-transform: uppercase; letter-spacing: .04em;
    white-space: nowrap; border-bottom: 1px solid var(--line); padding: .7rem .9rem; position: sticky; top: 0; z-index: 1;
}
.grid thead th.sortable { cursor: pointer; user-select: none; }
.grid thead th.sortable:hover { color: var(--ink); }
.grid thead th .sort-ind { margin-left: .3rem; opacity: .35; font-size: .7rem; }
.grid thead th.sorted { color: var(--ink); }
.grid thead th.sorted .sort-ind { opacity: 1; color: var(--brand-700); }
.grid td { padding: .7rem .9rem; border-color: var(--line-2); }
.grid tbody tr:hover > * { background: #fcfcfd; }
.grid td:first-child { color: var(--ink); font-weight: 500; }
.grid td.num { text-align: right; font-variant-numeric: tabular-nums; white-space: nowrap; }
.grid th.num { text-align: right; }
.grid td.wrap { max-width: 300px; white-space: normal; }
.grid td.nowrap { white-space: nowrap; }
.grid td.actions { white-space: nowrap; text-align: right; width: 1%; }
.grid .btn-act { width: 32px; height: 32px; padding: 0; display: inline-flex; align-items: center; justify-content: center; border-radius: 7px; color: var(--muted); border: 1px solid transparent; background: transparent; }
.grid .btn-act:hover { background: var(--line-2); color: var(--ink); }
.grid .btn-act.ok:hover { background: var(--ok-bg); color: var(--ok); }
.grid .btn-act.danger:hover { background: var(--bad-bg); color: var(--bad); }
.grid-wrap { max-height: calc(100vh - 300px); min-height: 240px; }
.grid-footer { display: flex; flex-wrap: wrap; justify-content: space-between; align-items: center; gap: .6rem; padding: .75rem 1.1rem; border-top: 1px solid var(--line); }
.empty-row td { text-align: center; color: var(--muted); padding: 3.5rem 1rem !important; font-weight: 400 !important; }

/* status badges */
.st { display: inline-flex; align-items: center; gap: .35rem; padding: .15rem .55rem .15rem .45rem; border-radius: 999px; font-size: .72rem; font-weight: 600; white-space: nowrap; border: 1px solid transparent; line-height: 1.5; }
.st::before { content: ""; width: 6px; height: 6px; border-radius: 50%; background: currentColor; }
.st-ok   { background: var(--ok-bg);   color: var(--ok);   border-color: #abefc6; }
.st-warn { background: var(--warn-bg); color: var(--warn); border-color: #fedf89; }
.st-bad  { background: var(--bad-bg);  color: var(--bad);  border-color: #fecdca; }
.st-info { background: var(--info-bg); color: var(--info); border-color: #b2ddff; }
.st-mute { background: #f9fafb; color: #475467; border-color: var(--line); }

/* phones: table rows become cards */
@media (max-width: 767.98px) {
    .grid-wrap { max-height: none; }
    .table-cards thead { display: none; }
    .table-cards, .table-cards tbody, .table-cards tr, .table-cards td { display: block; width: 100%; }
    .table-cards tr { border-bottom: 1px solid var(--line); padding: .6rem .25rem; }
    .table-cards td { display: flex; justify-content: space-between; gap: 1rem; border: 0; padding: .3rem .85rem; text-align: right; max-width: none !important; }
    .table-cards td::before { content: attr(data-label); font-weight: 500; color: var(--muted); font-size: .76rem; text-align: left; flex: 0 0 42%; }
    .table-cards td.actions { justify-content: flex-end; width: 100%; padding-top: .45rem; }
    .table-cards td.actions::before, .table-cards tr.empty-row td::before { content: none; }
    .table-cards tr.empty-row td { justify-content: center; }
}

/* ---------- KPI cards ---------- */
.kpi {
    background: var(--surface); border: 1px solid var(--line); border-radius: 12px; padding: 1rem 1.1rem; height: 100%;
    display: block; color: inherit; box-shadow: var(--shadow-xs); transition: box-shadow .15s, border-color .15s;
}
a.kpi:hover { border-color: #d0d5dd; box-shadow: var(--shadow-md); color: inherit; }
.kpi-top { display: flex; align-items: center; gap: .6rem; margin-bottom: .7rem; }
.kpi-label { font-size: .8rem; color: var(--muted); font-weight: 500; line-height: 1.2; }
.kpi-value { font-size: 1.6rem; font-weight: 700; color: var(--ink); line-height: 1.15; letter-spacing: -.02em; font-variant-numeric: tabular-nums; }
.kpi-value small { font-size: .9rem; font-weight: 500; color: var(--muted); letter-spacing: 0; }
.kpi-sub { font-size: .78rem; color: var(--muted); margin-top: .25rem; }
.kpi-icon { width: 34px; height: 34px; border-radius: 8px; display: inline-flex; align-items: center; justify-content: center; font-size: 1rem; flex: 0 0 auto; }
.tone-wine  { background: var(--brand-50); color: var(--brand-700); }
.tone-green { background: var(--ok-bg); color: var(--ok); }
.tone-amber { background: var(--warn-bg); color: var(--warn); }
.tone-blue  { background: var(--info-bg); color: var(--info); }
.tone-slate { background: var(--line-2); color: #475467; }
.kpi.alert-kpi { border-color: #fedf89; background: linear-gradient(180deg, #fffcf5, #fff); }
.kpi.skeleton { min-height: 116px; background: linear-gradient(90deg, #fff, #f2f4f7, #fff); background-size: 200% 100%; animation: sk 1.2s infinite; }
@keyframes sk { 0% { background-position: 200% 0; } 100% { background-position: -200% 0; } }
@media (max-width: 575.98px) { .kpi-value { font-size: 1.3rem; } .kpi { padding: .85rem; } }

/* ---------- tank illustrations ---------- */
.tv { display: block; width: 100%; height: auto; overflow: visible; font-family: "Inter", system-ui, sans-serif; }
.tv .tv-liquid { animation: tvRise .9s cubic-bezier(.2, .8, .2, 1) both; transform-box: fill-box; }
.tv .tv-wave { animation: tvWave 4s ease-in-out infinite alternate; }
@keyframes tvRise { from { transform: translateY(24px); opacity: 0; } to { transform: none; opacity: 1; } }
@keyframes tvWave { from { transform: translateX(-6px); } to { transform: translateX(6px); } }
@media (prefers-reduced-motion: reduce) { .tv .tv-liquid, .tv .tv-wave { animation: none; } }

/* dashboard strip */
.vessel-group + .vessel-group { margin-top: 1.25rem; padding-top: 1.1rem; border-top: 1px dashed var(--line); }
.vessel-group h3 { font-size: .78rem; font-weight: 600; color: var(--ink); margin-bottom: .75rem; display: flex; justify-content: space-between; gap: 1rem; }
.vessel-group h3 span { color: var(--muted); font-weight: 500; font-variant-numeric: tabular-nums; }
.vessel-strip { display: grid; grid-template-columns: repeat(auto-fill, minmax(84px, 1fr)); gap: .5rem .75rem; }
.vessel-mini { display: block; text-align: center; color: var(--text); border-radius: 10px; padding: .35rem .25rem .4rem; transition: background .12s; }
.vessel-mini:hover { background: var(--line-2); color: var(--ink); }
.vessel-mini .tv-plate, .vessel-mini .tv-pointer { display: none; }
.vessel-mini .vm-c { display: block; font-size: .78rem; font-weight: 700; color: var(--ink); margin-top: .2rem; }
.vessel-mini .vm-l { display: block; font-size: .7rem; color: var(--muted); font-variant-numeric: tabular-nums; white-space: nowrap; }

/* tank capacity page */
.tank-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 1rem; }
@media (max-width: 575.98px) { .tank-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); gap: .65rem; } }
.tank-card {
    background: var(--surface); border: 1px solid var(--line); border-radius: 12px; padding: .9rem 1rem 1rem; cursor: pointer;
    box-shadow: var(--shadow-xs); transition: box-shadow .15s, border-color .15s, transform .15s; display: flex; flex-direction: column;
}
.tank-card:hover, .tank-card:focus-visible { border-color: #d0d5dd; box-shadow: var(--shadow-md); transform: translateY(-2px); outline: none; }
.tank-card:focus-visible { box-shadow: 0 0 0 4px rgba(158, 47, 66, .18); }
.tank-card-head { display: flex; justify-content: space-between; align-items: flex-start; gap: .5rem; }
.tank-code { font-size: 1.05rem; font-weight: 700; color: var(--ink); line-height: 1.2; }
.tank-type { font-size: .74rem; color: var(--muted); }
.tank-art { padding: .6rem .5rem .25rem; max-width: 190px; margin: 0 auto; width: 100%; }
.tank-art-lg { max-width: 260px; background: radial-gradient(circle at 50% 40%, #f9fafb, #fff 70%); border-radius: 12px; }
.tank-stats { display: grid; grid-template-columns: repeat(3, 1fr); gap: .25rem; margin-top: .4rem; }
.tank-stats div { text-align: center; min-width: 0; }
.tank-stats span { display: block; font-size: .68rem; color: var(--muted); text-transform: uppercase; letter-spacing: .04em; }
.tank-stats b { display: block; font-size: .82rem; color: var(--ink); font-variant-numeric: tabular-nums; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
.cap-bar { height: 6px; border-radius: 99px; background: var(--line-2); margin: .7rem 0 .6rem; overflow: hidden; }
.cap-bar span { display: block; height: 100%; border-radius: 99px; background: var(--brand-600); transition: width .6s ease; }
.cap-bar.cap-warn span { background: #dc6803; }
.cap-bar.cap-bad span { background: var(--bad); }
.tank-foot { font-size: .78rem; color: var(--text); white-space: nowrap; overflow: hidden; text-overflow: ellipsis; margin-top: auto; }
.tank-foot i { color: var(--muted); margin-right: .15rem; }
@media (max-width: 575.98px) { .tank-stats b { font-size: .74rem; } .tank-card { padding: .7rem; } }

.vessel-facts { display: grid; grid-template-columns: repeat(3, 1fr); gap: .75rem; margin: 1rem 0 0; }
.vessel-facts dt { font-size: .68rem; text-transform: uppercase; letter-spacing: .05em; color: var(--muted); font-weight: 600; }
.vessel-facts dd { margin: 0; font-weight: 600; color: var(--ink); font-size: .85rem; overflow-wrap: anywhere; }

/* utilisation bars */
.ubar { display: grid; grid-template-columns: 180px 1fr 200px; align-items: center; gap: 1rem; padding: .45rem 0; }
.ubar + .ubar { border-top: 1px solid var(--line-2); }
.ubar-label { display: flex; flex-direction: column; font-size: .84rem; line-height: 1.3; }
.ubar-label span + span { font-size: .74rem; }
.ubar-track { height: 12px; border-radius: 99px; background: repeating-linear-gradient(135deg, #f2f4f7, #f2f4f7 6px, #eaecf0 6px, #eaecf0 12px); overflow: hidden; display: flex; }
.ubar-red { background: linear-gradient(90deg, #7a1626, #9e2f42); }
.ubar-white { background: linear-gradient(90deg, #d9a93a, #f0d77a); }
.ubar-val { font-size: .82rem; text-align: right; font-variant-numeric: tabular-nums; color: var(--text); }
@media (max-width: 767.98px) { .ubar { grid-template-columns: 1fr auto; gap: .4rem 1rem; } .ubar-track { grid-column: 1 / -1; grid-row: 2; } }
.legend-inline { display: flex; flex-wrap: wrap; gap: .4rem 1rem; font-size: .76rem; color: var(--muted); }
.legend-inline span { display: inline-flex; align-items: center; gap: .35rem; }
.sw { width: 10px; height: 10px; border-radius: 3px; display: inline-block; }
.sw-red { background: #a32f5a; } .sw-white { background: #e3bb52; } .sw-free { background: #eaecf0; border: 1px solid #d0d5dd; }

/* ---------- bottling line stepper ---------- */
.stepper { list-style: none; padding: 0; margin: 0; display: grid; grid-template-columns: 1fr; gap: .5rem; }
@media (min-width: 576px) { .stepper { grid-template-columns: 1fr 1fr; } }
.stepper li { display: flex; gap: .65rem; align-items: flex-start; padding: .6rem .7rem; border-radius: 10px; border: 1px solid var(--line); background: #fff; }
.stepper li.done { border-color: #abefc6; background: #fbfffc; }
.stepper .n { width: 24px; height: 24px; border-radius: 50%; display: inline-flex; align-items: center; justify-content: center; background: var(--line-2); color: var(--muted); font-size: .74rem; font-weight: 700; flex: 0 0 auto; }
.stepper li.done .n { background: var(--ok); color: #fff; }
.stepper .s-name { font-weight: 600; font-size: .82rem; color: var(--ink); line-height: 1.3; }
.stepper .s-meta { font-size: .74rem; color: var(--muted); }

/* ---------- compact tables & lists ---------- */
.mini { width: 100%; font-size: .83rem; margin: 0; border-collapse: collapse; }
.mini th { font-size: .7rem; text-transform: uppercase; letter-spacing: .04em; color: var(--muted); font-weight: 600; padding: .6rem 1.1rem; background: #f9fafb; white-space: nowrap; border-bottom: 1px solid var(--line); }
.mini td { padding: .6rem 1.1rem; border-top: 1px solid var(--line-2); vertical-align: middle; }
.mini td.num, .mini th.num { text-align: right; font-variant-numeric: tabular-nums; }
.mini td.nowrap { white-space: nowrap; }
.mini-bordered { border: 1px solid var(--line); border-radius: 10px; overflow: hidden; }
.mini-bordered th, .mini-bordered td { padding: .55rem .8rem; }
.list-item { display: flex; gap: .75rem; align-items: center; padding: .75rem 1.1rem; border-top: 1px solid var(--line-2); }
.list-item:first-child { border-top: 0; }
.list-item .grow { flex: 1 1 auto; min-width: 0; }
.list-item .t { font-weight: 600; font-size: .85rem; color: var(--ink); }
.list-item .s { font-size: .76rem; color: var(--muted); white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }

.empty-state { text-align: center; color: var(--muted); padding: 3rem 1rem; }
.empty-state i { font-size: 1.6rem; color: var(--subtle); display: inline-flex; width: 48px; height: 48px; align-items: center; justify-content: center; border-radius: 50%; background: var(--line-2); margin-bottom: .75rem; }
.empty-state.sm { padding: 1.75rem 1rem; }
.empty-state.sm i { font-size: 1.15rem; width: 38px; height: 38px; }

/* ---------- traceability ---------- */
.flow { display: flex; flex-wrap: wrap; gap: .35rem; margin: 0 0 1.1rem; padding: 0; list-style: none; }
.flow li { display: inline-flex; align-items: center; gap: .3rem; padding: .3rem .65rem; border-radius: 999px; font-size: .76rem; font-weight: 600; background: #f9fafb; color: var(--subtle); border: 1px solid var(--line); }
.flow li.on { background: var(--ok-bg); color: var(--ok); border-color: #abefc6; }
.trace-head dl { display: grid; grid-template-columns: repeat(auto-fill, minmax(150px, 1fr)); gap: .9rem 1.25rem; margin: 0; }
.trace-head dt { font-size: .7rem; text-transform: uppercase; letter-spacing: .05em; color: var(--muted); font-weight: 600; }
.trace-head dd { margin: 0; font-weight: 600; color: var(--ink); }
.trace-sec { margin-top: 1rem; }
.trace-sec .count { font-size: .76rem; color: var(--muted); font-weight: 500; }

/* ---------- login ---------- */
.login-body { background: #fff; }
.login-wrap { min-height: 100vh; display: flex; }
.login-hero {
    flex: 1 1 56%; flex-direction: column; justify-content: space-between; padding: 3.5rem 4rem; color: #d0d5dd; position: relative; overflow: hidden;
    background: radial-gradient(900px 500px at 100% 0%, rgba(158, 47, 66, .35), transparent 60%), linear-gradient(160deg, #5b0714 0%, #2a030a 100%);
}
.login-hero h1 { font-size: clamp(1.9rem, 2.6vw, 2.6rem); font-weight: 700; line-height: 1.15; color: #fff; margin-bottom: 1rem; letter-spacing: -.025em; }
.login-hero p { max-width: 520px; color: #a7adba; font-size: 1rem; line-height: 1.6; }
.hero-points { list-style: none; padding: 0; margin: 1.5rem 0 0; display: grid; gap: .55rem; color: #d0d5dd; font-size: .92rem; }
.hero-points i { color: #f27aa4; margin-right: .45rem; }
.hero-tanks { display: flex; align-items: flex-end; gap: 1.25rem; margin-top: 2.5rem; max-width: 560px; }
.hero-tanks > div { flex: 1 1 0; }
.hero-tanks .tv text { fill: #fff; }
.hero-tanks .tv .tv-plate text { fill: #101828; }
.hero-tanks .tv .tv-pointer path { fill: #fff; }
.login-panel { flex: 1 1 44%; display: flex; align-items: center; justify-content: center; padding: 2rem 1.25rem; }
.login-card { width: 100%; max-width: 380px; }
.login-card h2 { font-weight: 700; letter-spacing: -.02em; }
.login-card .form-control-lg { font-size: .95rem; padding: .65rem .85rem; }
.demo-logins { border: 1px solid var(--line); border-radius: 10px; padding: .6rem .85rem; background: #f9fafb; }
.demo-logins summary { cursor: pointer; color: var(--text); font-size: .84rem; font-weight: 500; }
.demo-logins td { padding: .2rem .4rem; background: transparent; }

/* ---------- toasts & print ---------- */
.toast { border: 1px solid var(--line); border-radius: 10px; box-shadow: var(--shadow-md); font-size: .875rem; }
@media print {
    .sidebar-col, .topbar, .no-print, .page-actions, .toast-container { display: none !important; }
    .content { padding: 0; max-width: none; }
    .panel { box-shadow: none; break-inside: avoid; }
    body { background: #fff; }
}

/* ---------- monitoring panels (temperature, climate, lab, energy) ---------- */
.mstats { display: grid; grid-template-columns: repeat(auto-fit, minmax(96px, 1fr)); gap: .5rem; }
.mstat { display: flex; flex-direction: column; gap: .1rem; padding: .55rem .7rem; border-radius: 10px; border: 1px solid var(--line); background: #fff; color: var(--text); }
.mstat:hover { border-color: #d0d5dd; color: var(--ink); }
.mstat-v { font-size: 1.25rem; font-weight: 700; color: var(--ink); line-height: 1.2; font-variant-numeric: tabular-nums; }
.mstat-v small { font-size: .78rem; color: var(--muted); font-weight: 500; }
.mstat-l { font-size: .72rem; color: var(--muted); }
.mstat.tone-bad { border-color: #fecdca; background: var(--bad-bg); }
.mstat.tone-bad .mstat-v { color: var(--bad); }
.mstat.tone-amber { border-color: #fedf89; background: var(--warn-bg); }
.mstat.tone-amber .mstat-v { color: var(--warn); }
.mstat.tone-green .mstat-v { color: var(--ok); }
.mini-tight th, .mini-tight td { padding: .45rem .75rem; }
.panel-body .mini-tight { border: 1px solid var(--line); border-radius: 10px; overflow: hidden; border-collapse: separate; border-spacing: 0; }
.mini tr.row-target td { background: #fcfaff; }
.mini tr.row-main td { font-weight: 600; color: var(--ink); background: #f9fafb; }
.mini-head { font-size: .72rem; text-transform: uppercase; letter-spacing: .05em; color: var(--muted); font-weight: 600; }
.issue-list { display: grid; gap: .35rem; margin-top: .45rem; }
.issue { display: flex; align-items: center; gap: .6rem; font-size: .8rem; padding: .4rem .6rem; border: 1px solid var(--line); border-radius: 8px; }
.issue b { min-width: 2.2rem; color: var(--ink); }
.issue .grow { flex: 1 1 auto; min-width: 0; color: var(--text); }
.share-col { width: 38%; }
.share { display: inline-block; width: calc(100% - 3rem); height: 6px; border-radius: 99px; background: var(--line-2); vertical-align: middle; overflow: hidden; }
.share span { display: block; height: 100%; background: var(--brand-600); border-radius: 99px; }
.share-v { display: inline-block; width: 2.6rem; text-align: right; font-size: .72rem; color: var(--muted); font-variant-numeric: tabular-nums; }
.temp-chip { display: inline-flex; align-items: center; gap: .3rem; font-size: .74rem; color: var(--text); font-variant-numeric: tabular-nums; }
.temp-chip i { color: var(--muted); }
.tank-temp { display: flex; justify-content: space-between; align-items: center; gap: .5rem; margin: -.1rem 0 .5rem; }
.mini td.num { white-space: nowrap; }

/* ---------- photo entry ---------- */
.btn-outline-primary {
    --bs-btn-color: var(--brand-700); --bs-btn-border-color: var(--brand-600);
    --bs-btn-hover-color: #fff; --bs-btn-hover-bg: var(--brand-700); --bs-btn-hover-border-color: var(--brand-700);
    --bs-btn-active-color: #fff; --bs-btn-active-bg: var(--brand-800); --bs-btn-active-border-color: var(--brand-800);
    --bs-btn-focus-shadow-rgb: 91, 7, 20; background: #fff; box-shadow: var(--shadow-xs);
}
.pe-capture-btns { display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: .75rem; margin-bottom: 1rem; }
.pe-big { display: flex; flex-direction: column; align-items: center; justify-content: center; gap: .35rem; padding: 1.1rem .75rem; font-weight: 600; }
.pe-big i { font-size: 1.8rem; }
.pe-thumbs { display: grid; grid-template-columns: repeat(auto-fill, minmax(110px, 1fr)); gap: .6rem; margin-bottom: 1rem; }
.pe-thumb { position: relative; border: 1px solid var(--line); border-radius: 10px; overflow: hidden; background: #f9fafb; aspect-ratio: 3 / 4; }
.pe-thumb img { width: 100%; height: 100%; object-fit: cover; display: block; }
.pe-thumb-n { position: absolute; left: 6px; top: 6px; background: rgba(16, 24, 40, .75); color: #fff; font-size: .72rem; font-weight: 700; border-radius: 999px; padding: .05rem .5rem; }
.pe-thumb-x { position: absolute; right: 6px; top: 6px; width: 28px; height: 28px; border-radius: 50%; border: 0; background: rgba(255, 255, 255, .92); color: var(--bad); display: flex; align-items: center; justify-content: center; box-shadow: var(--shadow-xs); }
.pe-tips { background: #f9fafb; border: 1px solid var(--line); border-radius: 10px; padding: .75rem 1rem; font-size: .85rem; }
.pe-tips ul { padding-left: 1.1rem; }
.pe-reading { text-align: center; padding: 4rem 1rem; }
.pe-reading .spinner-border { width: 3rem; height: 3rem; }
.pe-key { background: var(--warn-bg); color: var(--warn); border: 1px solid #fedf89; border-radius: 6px; padding: 0 .35rem; font-weight: 600; }
.pe-photo-panel summary { cursor: pointer; }
.pe-photo { border: 1px solid var(--line); border-radius: 10px; overflow: auto; max-height: 70vh; background: #f2f4f7; }
.pe-photo img { display: block; max-width: none; }
@media (min-width: 992px) { .pe-photo-panel { position: sticky; top: 0; } }
.pe-legend { display: flex; flex-wrap: wrap; gap: .3rem 1rem; align-items: center; }
.pe-sw { display: inline-block; width: 12px; height: 12px; border-radius: 3px; margin-right: .35rem; vertical-align: -1px; }
.pe-sw-unsure { background: #fef0c7; border: 1px solid #fdb022; }
.pe-sw-missing { background: #fff; border: 1px solid #f04438; }
.pe-grid-wrap { max-height: 70vh; border: 1px solid var(--line); border-radius: 10px; }
.pe-table { font-size: .82rem; }
.pe-table thead th { position: sticky; top: 0; z-index: 2; background: #f9fafb; font-size: .7rem; text-transform: uppercase; letter-spacing: .04em; color: var(--muted); white-space: nowrap; padding: .5rem; border-bottom: 1px solid var(--line); }
.pe-table thead th .req { color: var(--bad); margin-left: 2px; }
.pe-table td { padding: .35rem .4rem; vertical-align: top; min-width: 120px; }
.pe-table td.pe-chk, .pe-table th.pe-chk { min-width: 34px; width: 34px; text-align: center; }
.pe-table td.pe-n, .pe-table th.pe-n { min-width: 34px; width: 34px; color: var(--muted); font-weight: 600; text-align: center; padding-top: .55rem; }
.pe-table td.pe-status { min-width: 60px; white-space: nowrap; text-align: right; }
.pe-table .form-control-sm, .pe-table .form-select-sm { font-size: .8rem; padding-top: .3rem; padding-bottom: .3rem; box-shadow: none; }
.pe-table td.pe-unsure { background: #fffaeb; box-shadow: inset 0 0 0 1px #fdb022; }
.pe-table td.pe-unsure .form-control, .pe-table td.pe-unsure .form-select { border-color: #fdb022; background-color: #fffcf5; }
.pe-table td.pe-missing .form-control, .pe-table td.pe-missing .form-select { border-color: #f04438; }
.pe-read { font-size: .7rem; color: var(--warn); margin-top: 2px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; max-width: 200px; }
.pe-setall-row td { background: #f5f8ff; border-bottom: 2px solid #c7d7fe; }
.pe-setall-label { font-size: .7rem; text-transform: uppercase; color: var(--info) !important; }
.pe-row.pe-saved td { background: #f6fef9; }
.pe-row.pe-saved .form-control, .pe-row.pe-saved .form-select { background: transparent; border-color: transparent; }
.pe-row.pe-failed td { background: #fffbfa; }
.pe-msg td { font-size: .78rem; color: var(--muted); padding: .2rem .5rem .5rem 4.6rem; border-top: 0; }
.pe-msg-err td { color: var(--bad); }
.pe-photo-links a { margin-right: .35rem; }
@media (max-width: 991.98px) {
    .pe-grid-wrap { max-height: none; border: 0; }
    .pe-table thead { display: none; }
    .pe-table, .pe-table tbody, .pe-table tr, .pe-table td { display: block; width: 100%; }
    .pe-table tr.pe-row, .pe-table tr.pe-setall-row { border: 1px solid var(--line); border-radius: 10px; margin-bottom: .75rem; padding: .4rem .5rem; position: relative; background: #fff; }
    .pe-table tr.pe-setall-row { background: #f5f8ff; }
    .pe-table td { display: flex; align-items: center; gap: .6rem; border: 0; padding: .25rem .2rem; min-width: 0; }
    .pe-table td::before { content: attr(data-label); flex: 0 0 38%; font-size: .74rem; color: var(--muted); font-weight: 500; }
    .pe-table td.pe-chk, .pe-table td.pe-n { display: inline-flex; width: auto; }
    .pe-table td.pe-chk::before, .pe-table td.pe-n::before, .pe-table td.pe-status::before { content: none; }
    .pe-table td.pe-status { justify-content: flex-end; }
    .pe-table td > .form-control, .pe-table td > .form-select { flex: 1 1 auto; }
    .pe-table td.pe-unsure { border-radius: 6px; }
    .pe-read { max-width: none; }
    .pe-msg td { padding: 0 .3rem .6rem; margin-top: -.6rem; }
    .pe-setall-label::before { content: none; }
}

.pe-table td.pe-t-lookup { min-width: 210px; }
.pe-table td.pe-t-date, .pe-table td.pe-t-time { min-width: 130px; }
.pe-table td.pe-t-datetime { min-width: 190px; }
.pe-read.pe-read-ok { color: var(--subtle); }
@media (max-width: 991.98px) {
    .pe-table:not(.pe-show-all) .pe-setall-row { display: none; }
    .pe-table td.pe-t-lookup, .pe-table td.pe-t-date, .pe-table td.pe-t-time, .pe-table td.pe-t-datetime { min-width: 0; }
}
@media (max-width: 991.98px) {
    .pe-table td { flex-wrap: wrap; }
    .pe-table td .pe-read { flex: 1 0 100%; padding-left: calc(38% + .6rem); margin-top: 0; }
}

/* ---------- Sukri Vineyards logo ---------- */
.brand-logo { flex-direction: column; align-items: center; gap: .35rem; text-align: center; }
.sidebar-inner > .brand-logo { padding: 1.1rem .5rem 1rem; }
.brand-logo img { width: 148px; height: auto; display: block; }
.brand-logo small { color: #98a2b3; margin-top: 0; letter-spacing: .18em; font-size: .64rem; }
.brand-logo-sm { height: 40px; width: auto; display: block; }
.hero-logo { width: 200px; height: auto; display: block; margin-bottom: 2rem; }
.login-logo { margin-bottom: 1.5rem; }
.login-logo img { width: 180px; height: auto; display: block; }
@media (min-width: 992px) { .login-logo { display: none; } }

/* ---------- Excel upload ---------- */
.pe-drop {
    border: 2px dashed #d0d5dd; border-radius: 12px; background: #fcfcfd; text-align: center;
    padding: 1.75rem 1rem; margin-bottom: 1rem; transition: border-color .15s, background .15s;
}
.pe-drop-over { border-color: var(--brand-500); background: var(--brand-50); }
.pe-drop-icon { font-size: 2.4rem; color: #067647; display: block; margin-bottom: .35rem; }
.pe-cols-panel { border: 1px solid var(--line); border-radius: 10px; padding: .55rem .85rem; margin-bottom: .85rem; background: #fcfcfd; }
.pe-cols-panel summary { cursor: pointer; }
.pe-cols-body { padding-top: .6rem; }
.pe-cols { display: grid; grid-template-columns: 1fr; gap: .4rem; max-height: 320px; overflow-y: auto; }
@media (min-width: 768px) { .pe-cols { grid-template-columns: 1fr 1fr; } }
.pe-col { display: flex; align-items: center; gap: .5rem; border: 1px solid var(--line); border-radius: 8px; padding: .4rem .5rem; background: #fff; min-width: 0; }
.pe-col-off { background: #f9fafb; }
.pe-col-off .pe-col-head { color: var(--muted); }
.pe-col-src { flex: 1 1 50%; min-width: 0; display: flex; flex-wrap: wrap; align-items: baseline; column-gap: .4rem; }
.pe-col-letter { font-size: .7rem; font-weight: 700; color: var(--muted); background: var(--line-2); border-radius: 4px; padding: 0 .3rem; }
.pe-col-head { font-weight: 600; color: var(--ink); font-size: .84rem; overflow-wrap: anywhere; }
.pe-col-sample { flex-basis: 100%; font-size: .74rem; color: var(--muted); white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
.pe-col-arrow { color: var(--subtle); flex: 0 0 auto; }
.pe-col .form-select { flex: 1 1 45%; min-width: 0; }
.pe-pager { display: flex; flex-wrap: wrap; align-items: center; gap: .3rem; padding-top: .6rem; }
.pe-pager .btn { min-width: 34px; }
@media (hover: none) and (pointer: coarse) { .pe-drop-hint { display: none; } .pe-drop-icon { margin-bottom: .75rem; } }
````

## 35. `WineryERP/Assets/js/app.js`

````javascript
/* Shared helpers: AJAX API client, formatting, badges, toasts, confirm dialog. */
(function (w, $) {
    'use strict';

    var App = w.App = w.App || {};
    var MONTHS = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];

    /** Calls Api.ashx. GET when body is undefined, otherwise POST JSON. Resolves with `data`. */
    App.api = function (action, params, body) {
        var qs = $.param($.extend({ action: action }, params || {}));
        var opts = {
            url: 'Api.ashx?' + qs,
            dataType: 'json',
            cache: false,
            method: body === undefined ? 'GET' : 'POST',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        };
        if (body !== undefined) {
            opts.contentType = 'application/json; charset=utf-8';
            opts.data = JSON.stringify(body);
        }
        return new Promise(function (resolve, reject) {
            $.ajax(opts)
                .done(function (r) { resolve(r && r.data); })
                .fail(function (xhr) {
                    var r = xhr.responseJSON || {};
                    if (xhr.status === 401) {
                        w.location.href = 'Login.aspx?ReturnUrl=' + encodeURIComponent(w.location.pathname + w.location.search);
                        return;
                    }
                    reject({
                        status: xhr.status,
                        message: r.message || (xhr.status === 0 ? 'Network error - check your connection.' : 'Request failed (' + xhr.status + ').'),
                        errors: r.errors || []
                    });
                });
        });
    };

    App.esc = function (s) {
        if (s === null || s === undefined) return '';
        return String(s).replace(/[&<>"']/g, function (c) {
            return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
        });
    };

    App.num = function (n, dec) {
        if (n === null || n === undefined || n === '') return '';
        var v = Number(n);
        if (isNaN(v)) return App.esc(n);
        var d = dec === undefined ? (Math.round(v) === v ? 0 : 2) : dec;
        return v.toLocaleString('en-IN', { minimumFractionDigits: d, maximumFractionDigits: d });
    };

    /** 'yyyy-MM-dd' (or with time) -> '24 Oct 2026' without timezone shifts. */
    App.date = function (s) {
        if (!s) return '';
        var m = /^(\d{4})-(\d{2})-(\d{2})/.exec(s);
        if (!m) return App.esc(s);
        return parseInt(m[3], 10) + ' ' + MONTHS[parseInt(m[2], 10) - 1] + ' ' + m[1];
    };

    App.dateTime = function (s) {
        if (!s) return '';
        var m = /^(\d{4}-\d{2}-\d{2})[T ](\d{2}:\d{2})/.exec(s);
        return m ? App.date(m[1]) + ', ' + m[2] : App.date(s);
    };

    App.today = function () {
        var d = new Date();
        return d.getFullYear() + '-' + pad(d.getMonth() + 1) + '-' + pad(d.getDate());
    };
    App.now = function () {
        var d = new Date();
        return App.today() + 'T' + pad(d.getHours()) + ':' + pad(d.getMinutes());
    };
    function pad(n) { return (n < 10 ? '0' : '') + n; }

    /** Colour a status word: green / amber / red / blue / grey. */
    App.badge = function (text) {
        if (text === null || text === undefined || text === '') return '';
        var t = String(text).toLowerCase(), cls = 'st-info';
        if (/^(ready|ok|pass|approved|present|completed|done|returned|available|filled|bottled|saved)/.test(t)) cls = 'st-ok';
        else if (/(above|fail|reject|absent|out of|repair|maintenance|retired|alarm|fault|expired|rh low|rh high|temp high|temp low)/.test(t)) cls = 'st-bad';
        else if (/(below|hold|pending|low|half|planned|in progress|allotted|leave|running|clarifying|reserved|watch|expiring|not logged|partly|reading)/.test(t)) cls = 'st-warn';
        else if (/(empty|closed|weekly off|cleaning|none|used up|no target)/.test(t)) cls = 'st-mute';
        return '<span class="st ' + cls + '">' + App.esc(text) + '</span>';
    };

    App.toast = function (message, type) {
        var icon = type === 'error' ? 'bi-x-circle-fill text-danger' : (type === 'warn' ? 'bi-exclamation-triangle-fill text-warning' : 'bi-check-circle-fill text-success');
        var $t = $('<div class="toast align-items-center" role="status" aria-live="polite" aria-atomic="true">' +
            '<div class="d-flex"><div class="toast-body"><i class="bi ' + icon + ' me-2"></i>' + App.esc(message) + '</div>' +
            '<button type="button" class="btn-close me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button></div></div>');
        $('#toasts').append($t);
        var t = new bootstrap.Toast($t[0], { delay: type === 'error' ? 6000 : 3000 });
        $t.on('hidden.bs.toast', function () { $t.remove(); });
        t.show();
    };

    /**
     * Promise-based confirm dialog.
     * opts: { title, message, okText, okClass, input: bool, inputLabel, inputRequired }
     * Resolves { ok: bool, value: string }.
     */
    App.confirm = function (opts) {
        opts = opts || {};
        return new Promise(function (resolve) {
            var id = 'cf' + Date.now();
            var $m = $('<div class="modal fade" tabindex="-1" aria-labelledby="' + id + 'T"><div class="modal-dialog modal-dialog-centered"><div class="modal-content">' +
                '<div class="modal-header"><h2 class="modal-title h5" id="' + id + 'T">' + App.esc(opts.title || 'Please confirm') + '</h2>' +
                '<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button></div>' +
                '<div class="modal-body"><p class="mb-0">' + (opts.message || '') + '</p>' +
                (opts.input ? '<label class="form-label mt-3" for="' + id + 'I">' + App.esc(opts.inputLabel || 'Remarks') + '</label>' +
                    '<textarea class="form-control" id="' + id + 'I" rows="3" maxlength="300"></textarea><div class="invalid-feedback">Please enter remarks.</div>' : '') +
                '</div><div class="modal-footer"><button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancel</button>' +
                '<button type="button" class="btn ' + (opts.okClass || 'btn-primary') + '" data-ok>' + App.esc(opts.okText || 'OK') + '</button></div>' +
                '</div></div></div>');
            var result = { ok: false, value: '' };
            $('body').append($m);
            var modal = new bootstrap.Modal($m[0]);
            $m.on('click', '[data-ok]', function () {
                var v = opts.input ? $.trim($m.find('textarea').val()) : '';
                if (opts.input && opts.inputRequired && !v) { $m.find('textarea').addClass('is-invalid').trigger('focus'); return; }
                result = { ok: true, value: v };
                modal.hide();
            });
            $m.on('shown.bs.modal', function () { $m.find(opts.input ? 'textarea' : '[data-ok]').trigger('focus'); });
            $m.on('hidden.bs.modal', function () { $m.remove(); resolve(result); });
            modal.show();
        });
    };

    /** Shared approve / reject flow for dispatches. Resolves true when something changed. */
    App.approveDispatch = function (id, label, approve) {
        return App.confirm({
            title: approve ? 'Approve dispatch' : 'Reject dispatch',
            message: (approve ? 'Approve ' : 'Reject ') + '<b>' + App.esc(label) + '</b>?',
            okText: approve ? 'Approve' : 'Reject',
            okClass: approve ? 'btn-success' : 'btn-danger',
            input: true,
            inputLabel: approve ? 'Remarks (optional)' : 'Reason for rejection',
            inputRequired: !approve
        }).then(function (r) {
            if (!r.ok) return false;
            return App.api('approve', { e: 'Dispatches' }, { id: id, status: approve ? 'Approved' : 'Rejected', remarks: r.value })
                .then(function () { App.toast('Dispatch ' + (approve ? 'approved' : 'rejected') + '.'); return true; })
                .catch(function (err) { App.toast(err.message, 'error'); return false; });
        });
    };

    App.debounce = function (fn, ms) {
        var t;
        return function () {
            var args = arguments, ctx = this;
            clearTimeout(t);
            t = setTimeout(function () { fn.apply(ctx, args); }, ms);
        };
    };

    // Close the mobile sidebar after choosing a page.
    $(document).on('click', '#sidebar .nav-item-link', function () {
        var oc = bootstrap.Offcanvas.getInstance(document.getElementById('sidebar'));
        if (oc) oc.hide();
    });
})(window, jQuery);
````

## 36. `WineryERP/Assets/js/tankviz.js`

````javascript
/*
 * TankViz - draws vessels as SVG with a live liquid level.
 *   TankViz.svg(vessel, { size: 'sm' | 'lg' })  ->  SVG markup string
 * vessel: { VesselCode, VesselType, CapacityLitres, CurrentLitres, FillPct, CurrentWineType }
 * Types: Fermentation Tank (dome top, cone bottom, cooling jackets, legs),
 *        Storage Tank (dished ends), Concrete Vat (egg), Oak Barrel (hooped, on a cradle).
 * No dependencies, so it also runs on the login page.
 */
(function (w) {
    'use strict';

    var seq = 0;
    var WINE = {
        red:   { top: '#9e2c4f', bottom: '#4a0f24', surface: '#c24a6e' },
        white: { top: '#f2dc85', bottom: '#c9972b', surface: '#f8eab0' },
        rose:  { top: '#f3a6b8', bottom: '#c75b78', surface: '#fbd0db' }
    };
    var SKIN = {
        steel:    [['0', '#7d8690'], ['.16', '#e8ecf0'], ['.38', '#c3cad1'], ['.55', '#f6f8fa'], ['.8', '#a9b1ba'], ['1', '#6f7882']],
        concrete: [['0', '#9b958d'], ['.3', '#d9d4cd'], ['.62', '#c2bcb4'], ['1', '#8f8981']],
        oak:      [['0', '#5a3620'], ['.25', '#a6713f'], ['.5', '#c08a52'], ['.75', '#93602f'], ['1', '#4e2f1b']]
    };

    function esc(s) {
        return String(s === null || s === undefined ? '' : s).replace(/[&<>"]/g, function (c) {
            return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c];
        });
    }
    function clamp(n) { n = Number(n) || 0; return Math.max(0, Math.min(100, n)); }
    function wine(v) {
        var t = String(v.CurrentWineType || '').toLowerCase();
        if (t === 'white' || t === 'sparkling') return WINE.white;
        if (t === 'rose' || t === 'ros\u00e9') return WINE.rose;
        return WINE.red;
    }

    function gradient(id, stops, vertical) {
        return '<linearGradient id="' + id + '" x1="0" y1="0" x2="' + (vertical ? 0 : 1) + '" y2="' + (vertical ? 1 : 0) + '">' +
            stops.map(function (s) { return '<stop offset="' + s[0] + '" stop-color="' + s[1] + '"/>'; }).join('') + '</linearGradient>';
    }

    /** Liquid body with a wavy surface, from level y down to bottom. */
    function liquid(id, pal, x0, x1, y, bottom, amp, alpha) {
        var seg = (x1 - x0) / 6, d = 'M' + (x0 - seg) + ' ' + y;
        for (var i = -1; i < 7; i++) {
            d += ' Q' + (x0 + seg * i + seg / 2) + ' ' + (y + (i % 2 ? amp : -amp)) + ' ' + (x0 + seg * (i + 1)) + ' ' + y;
        }
        d += ' L' + (x1 + seg) + ' ' + bottom + ' L' + (x0 - seg) + ' ' + bottom + ' Z';
        return '<g clip-path="url(#' + id + 'c)"><g class="tv-liquid">' +
            '<path class="tv-wave" d="' + d + '" fill="url(#' + id + 'w)" fill-opacity="' + (alpha || 1) + '"/>' +
            '<rect x="' + x0 + '" y="' + (y - 1.2) + '" width="' + (x1 - x0) + '" height="2.4" fill="' + pal.surface + '" opacity=".55"/>' +
            '</g></g>';
    }

    /** Level pointer and percentage outside the right edge. */
    function pointer(x, y, pct, lg) {
        return '<g class="tv-pointer"><path d="M' + x + ' ' + y + ' l7 -4.5 v9 z" fill="#1d2433"/>' +
            '<text x="' + (x + 10) + '" y="' + (y + 4) + '" font-size="' + (lg ? 12 : 13) + '" font-weight="700" fill="#1d2433">' + Math.round(pct) + '%</text></g>';
    }

    function scale(x, top, bottom, lg) {
        if (!lg) return '';
        var out = '<g class="tv-scale" stroke="#98a2b3" stroke-width="1">';
        for (var p = 0; p <= 100; p += 10) {
            var y = bottom - (bottom - top) * p / 100, major = p % 25 === 0 || p === 100 || p === 0;
            out += '<line x1="' + x + '" x2="' + (x + (major ? 7 : 4)) + '" y1="' + y + '" y2="' + y + '"/>';
        }
        return out + '</g>';
    }

    function plate(cx, y, code, sub) {
        var wdt = Math.max(40, String(code).length * 9 + 16);
        return '<g class="tv-plate"><rect x="' + (cx - wdt / 2) + '" y="' + y + '" width="' + wdt + '" height="' + (sub ? 30 : 20) + '" rx="4" fill="#fff" fill-opacity=".94" stroke="#1d2433" stroke-opacity=".15"/>' +
            '<text x="' + cx + '" y="' + (y + 14) + '" text-anchor="middle" font-size="12" font-weight="700" fill="#1d2433">' + esc(code) + '</text>' +
            (sub ? '<text x="' + cx + '" y="' + (y + 25) + '" text-anchor="middle" font-size="8.5" fill="#667085">' + esc(sub) + '</text>' : '') + '</g>';
    }

    function svg(v, opts) {
        opts = opts || {};
        var lg = opts.size === 'lg';
        var id = 'tv' + (++seq);
        var pct = clamp(v.FillPct);
        var empty = !(Number(v.CurrentLitres) > 0);
        var pal = wine(v);
        var type = String(v.VesselType || '');
        var cap = Math.round(Number(v.CapacityLitres) || 0).toLocaleString('en-IN') + ' L';
        var sub = empty ? 'EMPTY' : (lg ? cap : '');
        var body, clip, extras = '', front = '', top, bottom, x0, x1, skin = 'steel', vertical = false, px = 128;

        if (type === 'Oak Barrel') {
            skin = 'oak'; vertical = true;
            body = 'M20 104 Q70 84 120 104 L120 186 Q70 206 20 186 Z';
            top = 96; bottom = 200; x0 = 20; x1 = 120;
            extras =
                '<path d="M40 212 L52 194 L64 212 Z M76 212 L88 194 L100 212 Z" fill="#5b4636"/>' +
                '<rect x="26" y="210" width="88" height="6" rx="2" fill="#3f3027"/>';
            front =
                [30, 50, 90, 110].map(function (x) {
                    var bow = x < 70 ? -3 : 3;
                    return '<path d="M' + x + ' ' + (x === 30 || x === 110 ? 100 : 94) + ' Q' + (x + bow) + ' 145 ' + x + ' ' + (x === 30 || x === 110 ? 190 : 196) + '" stroke="#2b2b2b" stroke-width="' + (x === 30 || x === 110 ? 5 : 4) + '" fill="none" opacity=".8"/>';
                }).join('') +
                [120, 145, 170].map(function (y) { return '<path d="M20 ' + y + ' Q70 ' + (y + (y - 145) * .15) + ' 120 ' + y + '" stroke="#3b2414" stroke-opacity=".25" fill="none"/>'; }).join('') +
                '<ellipse cx="70" cy="90" rx="5" ry="2.6" fill="#2b1a10"/>';
            px = 124;
        } else if (type === 'Concrete Vat') {
            skin = 'concrete';
            body = 'M70 40 C112 40 122 110 120 150 C118 192 96 206 70 206 C44 206 22 192 20 150 C18 110 28 40 70 40 Z';
            top = 40; bottom = 206; x0 = 18; x1 = 122;
            extras = '<rect x="30" y="202" width="80" height="18" rx="3" fill="#8a847c"/><rect x="24" y="218" width="92" height="6" rx="2" fill="#6f6962"/>';
            front = '<rect x="62" y="186" width="16" height="9" rx="2" fill="#4d5560"/><circle cx="70" cy="190" r="2.2" fill="#c3cad1"/>';
        } else if (type === 'Storage Tank') {
            body = 'M20 74 Q70 46 120 74 L120 194 Q70 212 20 194 Z';
            top = 60; bottom = 203; x0 = 20; x1 = 120;
            extras =
                '<rect x="28" y="196" width="7" height="30" fill="#8b949e"/><rect x="105" y="196" width="7" height="30" fill="#8b949e"/>' +
                '<rect x="22" y="224" width="19" height="4" rx="1" fill="#5d6670"/><rect x="99" y="224" width="19" height="4" rx="1" fill="#5d6670"/>';
            front =
                '<ellipse cx="96" cy="170" rx="11" ry="14" fill="none" stroke="#5d6670" stroke-width="2.5"/>' +
                '<rect x="64" y="56" width="12" height="7" rx="1.5" fill="#8b949e"/>' +
                '<rect x="114" y="184" width="12" height="6" rx="1.5" fill="#4d5560"/>';
        } else {
            // Fermentation tank: dome top, cooling jackets, cone bottom, three legs, bottom valve
            body = 'M20 54 Q70 18 120 54 L120 172 L70 204 L20 172 Z';
            top = 36; bottom = 204; x0 = 20; x1 = 120;
            extras =
                '<rect x="24" y="168" width="7" height="60" fill="#8b949e"/><rect x="109" y="168" width="7" height="60" fill="#8b949e"/>' +
                '<rect x="18" y="226" width="19" height="4" rx="1" fill="#5d6670"/><rect x="103" y="226" width="19" height="4" rx="1" fill="#5d6670"/>' +
                '<rect x="66" y="203" width="8" height="10" fill="#5d6670"/><rect x="60" y="212" width="20" height="6" rx="2" fill="#4d5560"/>';
            front =
                '<rect x="20" y="70" width="100" height="14" fill="#fff" fill-opacity=".08" stroke="#5d6670" stroke-opacity=".55"/>' +
                '<rect x="20" y="138" width="100" height="14" fill="#fff" fill-opacity=".08" stroke="#5d6670" stroke-opacity=".55"/>' +
                '<line x1="20" x2="120" y1="77" y2="77" stroke="#5d6670" stroke-opacity=".3" stroke-dasharray="3 3"/>' +
                '<line x1="20" x2="120" y1="145" y2="145" stroke="#5d6670" stroke-opacity=".3" stroke-dasharray="3 3"/>' +
                '<ellipse cx="102" cy="112" rx="9" ry="12" fill="none" stroke="#5d6670" stroke-width="2.5"/>' +
                '<rect x="64" y="34" width="12" height="7" rx="1.5" fill="#8b949e"/>';
        }

        var level = bottom - (bottom - top) * pct / 100;
        clip = '<clipPath id="' + id + 'c"><path d="' + body + '"/></clipPath>';

        var out =
            '<svg class="tv tv-' + (lg ? 'lg' : 'sm') + (empty ? ' tv-empty' : '') + '" viewBox="0 0 168 236" role="img" aria-label="' +
            esc(v.VesselCode + ': ' + (empty ? 'empty' : Math.round(pct) + '% full') + ', capacity ' + cap) + '" xmlns="http://www.w3.org/2000/svg">' +
            '<defs>' + gradient(id + 'm', SKIN[skin], vertical) +
            '<linearGradient id="' + id + 'w" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="' + pal.top + '"/><stop offset="1" stop-color="' + pal.bottom + '"/></linearGradient>' +
            '<linearGradient id="' + id + 'h" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#fff" stop-opacity="0"/><stop offset=".5" stop-color="#fff" stop-opacity=".55"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></linearGradient>' +
            clip + '</defs>' +
            '<ellipse cx="70" cy="231" rx="58" ry="4" fill="#101828" opacity=".08"/>' +
            extras +
            '<path d="' + body + '" fill="url(#' + id + 'm)"/>' +
            (empty ? '' : liquid(id, pal, x0, x1, level, bottom + 4, lg ? 2.2 : 2.6, skin === 'steel' ? 1 : .86)) +
            // glass-like window so the level reads clearly over metal / wood / concrete
            '<path d="' + body + '" fill="#fff" fill-opacity="' + (empty ? '0' : '.06') + '"/>' +
            (type === 'Oak Barrel' ? '' : '<rect x="' + (x0 + 10) + '" y="' + (top + 22) + '" width="9" height="' + (bottom - top - 60) + '" rx="4.5" fill="url(#' + id + 'h)" opacity=".7"/>') +
            front +
            '<path d="' + body + '" fill="none" stroke="#344054" stroke-opacity=".55" stroke-width="1.5"/>' +
            (empty ? '' : '<line x1="' + x0 + '" x2="' + x1 + '" y1="' + level + '" y2="' + level + '" stroke="#1d2433" stroke-opacity=".35" stroke-dasharray="2 3"/>') +
            scale(x1 + 2, top, bottom, lg) +
            plate(70, type === 'Oak Barrel' ? 128 : (type === 'Concrete Vat' ? 96 : 92), v.VesselCode, sub) +
            (empty ? '' : pointer(px, level, pct, lg)) +
            '</svg>';
        return out;
    }

    w.TankViz = { svg: svg };
    if (w.App) w.App.tankSvg = svg;
})(window);
````

## 37. `WineryERP/Assets/js/manage.js`

````javascript
/* Generic register page: grid + filters + paging + add/edit/delete/approve, all over AJAX. */
(function ($) {
    'use strict';

    var root = document.getElementById('managePage');
    if (!root) return;

    var entity = root.getAttribute('data-entity');
    var esc = App.esc;
    var state = { meta: null, page: 1, size: 25, sort: null, dir: 'desc', q: '', from: '', to: '', rows: [], total: 0 };
    var editingId = 0, viewOnly = false, modal = null, loadSeq = 0;

    var $head = $('#gridHead'), $body = $('#gridBody'), $form = $('#entityForm'), $errors = $('#formErrors');

    init();

    function init() {
        App.api('meta', { e: entity }).then(function (meta) {
            state.meta = meta;
            modal = new bootstrap.Modal(document.getElementById('formModal'));
            setupToolbar();
            buildHead();
            buildForm();
            load();
            if (window.PhotoEntryUI) PhotoEntryUI.init({ meta: meta, entity: entity, reload: load });
        }).catch(function (err) {
            $body.html('<tr class="empty-row"><td><i class="bi bi-exclamation-octagon text-danger me-2"></i>' + esc(err.message) + '</td></tr>');
        });
    }

    function gridFields() { return state.meta.fields.filter(function (f) { return f.grid; }); }
    function formFields() { return state.meta.fields.filter(function (f) { return f.form; }); }
    function isNum(f) { return (f.type === 'int' || f.type === 'decimal') && !f.options; }

    // ------------------------------------------------------------------ toolbar
    function setupToolbar() {
        var m = state.meta;
        if (m.canWrite) $('#btnAdd').removeClass('d-none').on('click', function () { openForm(0, false); });
        if (m.dateField) $('#dateRange').removeClass('d-none');

        $('#txtSearch').on('input', App.debounce(function () { state.q = this.value; state.page = 1; load(); }, 350));
        $('#dtFrom, #dtTo').on('change', function () { state.from = $('#dtFrom').val(); state.to = $('#dtTo').val(); state.page = 1; load(); });
        $('#ddlSize').on('change', function () { state.size = parseInt(this.value, 10); state.page = 1; load(); });
        $('#btnRefresh').on('click', function () { load(); });
        $('#btnExport').on('click', exportCsv);
        $('#btnSave').on('click', save);

        $head.on('click', 'th.sortable', function () {
            var name = $(this).data('name');
            if (state.sort === name) state.dir = state.dir === 'asc' ? 'desc' : 'asc';
            else { state.sort = name; state.dir = 'asc'; }
            buildHead();
            load();
        });
        $('#pager').on('click', 'a[data-page]', function (ev) {
            ev.preventDefault();
            var p = parseInt($(this).data('page'), 10);
            if (p && p !== state.page) { state.page = p; load(); }
        });
        $body.on('click', '[data-act]', function () {
            var id = parseInt($(this).closest('tr').data('id'), 10);
            var act = $(this).data('act');
            var row = state.rows.filter(function (r) { return r[state.meta.key] === id; })[0];
            if (act === 'edit') openForm(id, false);
            else if (act === 'view') openForm(id, true);
            else if (act === 'delete') remove(id, row);
            else if (act === 'approve' || act === 'reject') {
                App.approveDispatch(id, row ? row.DispatchNo : '#' + id, act === 'approve').then(function (changed) { if (changed) load(); });
            }
        });
    }

    // ------------------------------------------------------------------ grid
    function buildHead() {
        var html = '<tr>';
        gridFields().forEach(function (f) {
            var sorted = state.sort === f.name;
            var ind = sorted ? (state.dir === 'asc' ? 'bi-sort-up' : 'bi-sort-down') : 'bi-arrow-down-up';
            html += '<th class="sortable' + (sorted ? ' sorted' : '') + (isNum(f) ? ' num' : '') + '" data-name="' + esc(f.name) + '" scope="col">' +
                esc(f.label) + '<i class="bi ' + ind + ' sort-ind"></i></th>';
        });
        html += '<th scope="col" class="text-end"><span class="visually-hidden">Actions</span></th></tr>';
        $head.html(html);
    }

    function load() {
        var seq = ++loadSeq;
        var cols = gridFields().length + 1;
        $body.html('<tr class="empty-row"><td colspan="' + cols + '"><span class="spinner-border spinner-border-sm me-2"></span>Loading...</td></tr>');
        App.api('list', params(state.page, state.size)).then(function (res) {
            if (seq !== loadSeq) return;
            state.rows = res.rows; state.total = res.total;
            render();
        }).catch(function (err) {
            if (seq !== loadSeq) return;
            $body.html('<tr class="empty-row"><td colspan="' + cols + '"><i class="bi bi-exclamation-octagon text-danger me-2"></i>' + esc(err.message) + '</td></tr>');
        });
    }

    function params(page, size) {
        var p = { e: entity, page: page, size: size };
        if (state.q) p.q = state.q;
        if (state.from) p.from = state.from;
        if (state.to) p.to = state.to;
        if (state.sort) { p.sort = state.sort; p.dir = state.dir; }
        return p;
    }

    function cellText(f, row) {
        var v = row[f.name];
        if (f.type === 'lookup') return row[f.name + '__text'] || '';
        if (v === null || v === undefined || v === '') return '';
        if (f.type === 'bool') return v ? 'Yes' : 'No';
        if (f.type === 'date') return App.date(v);
        if (f.type === 'datetime') return App.dateTime(v);
        return String(v);
    }

    function cellHtml(f, row) {
        var v = row[f.name];
        if (f.badge) return App.badge(v);
        if (f.type === 'photo') {
            var n = Number(v) || 0, sid = row[state.meta.key];
            if (!n) return '<span class="text-body-tertiary">Not kept</span>';
            if (row.Source === 'Excel')
                return '<a href="PhotoView.ashx?id=' + encodeURIComponent(sid) + '&page=1" title="Download the uploaded file"><i class="bi bi-file-earmark-spreadsheet"></i> ' + esc(row.FileName || 'File') + '</a>';
            var links = [];
            for (var p = 1; p <= n; p++) links.push('<a href="PhotoView.ashx?id=' + encodeURIComponent(sid) + '&page=' + p + '" target="_blank" rel="noopener" title="Open photo page ' + p + '"><i class="bi bi-image"></i>' + (n > 1 ? ' ' + p : '') + '</a>');
            return '<span class="pe-photo-links">' + links.join(' ') + '</span>';
        }
        if (f.type === 'bool') return v ? '<i class="bi bi-check-circle-fill text-success" aria-label="Yes"></i>' : '<i class="bi bi-dash-circle text-body-tertiary" aria-label="No"></i>';
        if (isNum(f)) return /(Year|Vintage)$/.test(f.name) ? esc(v) : App.num(v);
        var t = cellText(f, row);
        if (f.type === 'textarea' && t.length > 80) t = t.substring(0, 80) + '...';
        return esc(t);
    }

    function render() {
        var m = state.meta, fields = gridFields();
        if (!state.rows.length) {
            $body.html('<tr class="empty-row"><td colspan="' + (fields.length + 1) + '"><i class="bi bi-inbox me-2"></i>No records found' +
                (state.q || state.from || state.to ? ' for this filter.' : '.') + '</td></tr>');
        } else {
            var html = state.rows.map(function (row) {
                var id = row[m.key];
                var tds = fields.map(function (f) {
                    var cls = isNum(f) ? 'num' : (f.type === 'textarea' ? 'wrap' : (f.type === 'date' || f.type === 'datetime' || f.type === 'time' ? 'nowrap' : ''));
                    return '<td class="' + cls + '" data-label="' + esc(f.label) + '">' + cellHtml(f, row) + '</td>';
                }).join('');
                return '<tr data-id="' + id + '">' + tds + '<td class="actions">' + actions(row) + '</td></tr>';
            }).join('');
            $body.html(html);
        }
        renderPager();
    }

    function actions(row) {
        var m = state.meta, out = '';
        var pending = !m.approval || row.ApprovalStatus === 'Pending';
        if (m.canApprove && row.ApprovalStatus === 'Pending') {
            out += btn('approve', 'bi-check2-circle', 'Approve', 'ok') + btn('reject', 'bi-x-circle', 'Reject', 'danger');
        }
        if (m.canWrite && pending) out += btn('edit', 'bi-pencil', 'Edit');
        else if (!m.readOnly) out += btn('view', 'bi-eye', 'View');
        if (m.canDelete) out += btn('delete', 'bi-trash3', 'Delete', 'danger');
        return out;
    }

    function btn(act, icon, title, cls) {
        return '<button type="button" class="btn btn-act ' + (cls || '') + '" data-act="' + act + '" title="' + title + '" aria-label="' + title + '"><i class="bi ' + icon + '"></i></button>';
    }

    function renderPager() {
        var pages = Math.max(1, Math.ceil(state.total / state.size));
        var from = state.total ? (state.page - 1) * state.size + 1 : 0;
        var to = Math.min(state.total, state.page * state.size);
        $('#gridInfo').text(state.total ? ('Showing ' + from + '-' + to + ' of ' + state.total.toLocaleString('en-IN')) : '');

        if (pages <= 1) { $('#pager').empty(); return; }
        var start = Math.max(1, state.page - 2), end = Math.min(pages, start + 4);
        start = Math.max(1, end - 4);
        var li = function (p, label, disabled, active) {
            return '<li class="page-item' + (disabled ? ' disabled' : '') + (active ? ' active' : '') + '">' +
                '<a class="page-link" href="#" data-page="' + p + '">' + label + '</a></li>';
        };
        var html = li(state.page - 1, '<i class="bi bi-chevron-left"></i>', state.page === 1, false);
        for (var p = start; p <= end; p++) html += li(p, p, false, p === state.page);
        html += li(state.page + 1, '<i class="bi bi-chevron-right"></i>', state.page === pages, false);
        $('#pager').html(html);
    }

    // ------------------------------------------------------------------ form
    function buildForm() {
        $form.empty();
        formFields().forEach(function (f) {
            var id = 'fld_' + f.name;
            var col = f.type === 'textarea' ? 12 : (f.col || 4);
            var $col = $('<div class="col-12 col-sm-6 col-md-' + col + '"></div>');
            if (col === 12) $col.attr('class', 'col-12');
            $col.attr('id', 'col_' + f.name);
            var req = f.required ? '<span class="req" aria-hidden="true">*</span>' : '';

            if (f.type === 'bool') {
                $col.append('<div class="form-check form-switch mt-sm-4 pt-sm-2"><input class="form-check-input" type="checkbox" role="switch" id="' + id +
                    '" name="' + esc(f.name) + '"><label class="form-check-label" for="' + id + '">' + esc(f.label) + '</label></div>');
                $form.append($col);
                return;
            }

            $col.append('<label class="form-label" for="' + id + '">' + esc(f.label) + req + '</label>');
            var $in;
            if (f.type === 'lookup' || f.options) {
                $in = $('<select class="form-select"></select>');
                if (f.options) {
                    $in.append('<option value="">' + (f.required ? '- Select -' : '- None -') + '</option>');
                    f.options.forEach(function (o) { $in.append($('<option></option>').val(o).text(o)); });
                }
            } else if (f.type === 'textarea') {
                $in = $('<textarea class="form-control" rows="3"></textarea>');
            } else {
                var type = { int: 'number', decimal: 'number', date: 'date', datetime: 'datetime-local', time: 'time', password: 'password' }[f.type] || 'text';
                $in = $('<input class="form-control">').attr('type', type);
                if (f.type === 'int') $in.attr({ step: 1, inputmode: 'numeric' });
                if (f.type === 'decimal') $in.attr({ step: 'any', inputmode: 'decimal' });
                if (f.type === 'password') $in.attr('autocomplete', 'new-password');
                if (f.min !== null && f.min !== undefined && (f.type === 'int' || f.type === 'decimal')) $in.attr('min', f.min);
                if (f.max !== null && f.max !== undefined && (f.type === 'int' || f.type === 'decimal')) $in.attr('max', f.max);
            }
            $in.attr({ id: id, name: f.name });
            if (f.required) $in.attr('required', 'required');
            $col.append($in);
            if (f.hint) $col.append('<div class="form-text" id="' + id + '_hint">' + esc(f.hint) + '</div>');
            $col.append('<div class="invalid-feedback">' + esc(f.label) + ' is required.</div>');
            $form.append($col);

            if (f.type === 'lookup') fillLookup(f, null);
        });

        // Cascading dropdowns, e.g. Row depends on Section.
        formFields().forEach(function (child) {
            if (!child.dependsOn) return;
            $('#fld_' + child.dependsOn).on('change', function () { fillLookup(child, this.value); });
        });

        // Conditional fields, e.g. Tank / Barrel only when Source is Tank or Barrel.
        var controls = {};
        formFields().forEach(function (f) { if (f.showWhen) controls[f.showWhen.field] = true; });
        Object.keys(controls).forEach(function (name) { $('#fld_' + name).on('change', applyVisibility); });
    }

    function isShown(f) {
        if (!f.showWhen) return true;
        var cur = $('#fld_' + f.showWhen.field).val();
        return (f.showWhen.values || []).indexOf(cur) >= 0;
    }

    function applyVisibility() {
        formFields().forEach(function (f) {
            if (f.showWhen) $('#col_' + f.name).toggleClass('d-none', !isShown(f));
        });
    }

    function fillLookup(f, parentVal) {
        var $sel = $('#fld_' + f.name), keep = $sel.val();
        var items = (state.meta.lookups[f.lookup] || []).filter(function (o) {
            return !f.dependsOn || !parentVal || String(o.ParentId) === String(parentVal);
        });
        var html = '<option value="">' + (f.required ? '- Select -' : '- None -') + '</option>';
        items.forEach(function (o) { html += '<option value="' + o.Id + '">' + esc(o.Text) + '</option>'; });
        $sel.html(html);
        if (keep && $sel.find('option[value="' + keep + '"]').length) $sel.val(keep);
    }

    function defaultValue(f) {
        if (!f.def) return '';
        if (f.def === 'today') return App.today();
        if (f.def === 'now') return App.now();
        if (f.def === 'year') return String(new Date().getFullYear());
        return f.def;
    }

    function setValues(obj) {
        formFields().forEach(function (f) {
            var $el = $('#fld_' + f.name);
            var v = obj ? obj[f.name] : defaultValue(f);
            if (f.dependsOn) fillLookup(f, $('#fld_' + f.dependsOn).val());
            if (f.type === 'bool') { $el.prop('checked', obj ? !!v : f.def === 'true'); return; }
            if (f.type === 'password') { $el.val(''); return; }
            $el.val(v === null || v === undefined ? '' : String(v));
        });
        applyVisibility();
        var pw = formFields().filter(function (f) { return f.type === 'password'; })[0];
        if (pw) {
            $('#fld_' + pw.name).prop('required', !obj);
            $('#fld_' + pw.name + '_hint').text(obj ? 'Leave blank to keep the current password.' : 'Minimum 8 characters.');
        }
    }

    function openForm(id, readonlyMode) {
        var m = state.meta;
        editingId = id; viewOnly = readonlyMode;
        clearErrors();
        $form.find('input, select, textarea').prop('disabled', false);
        $('#formTitle').html(esc(readonlyMode ? 'View record' : (id ? 'Edit record' : 'New record')) +
            ' <small class="text-body-secondary fw-normal fs-6 d-block d-sm-inline ms-sm-1">' + esc(m.title) + '</small>');
        $('#btnSave').toggleClass('d-none', readonlyMode).prop('disabled', false);

        if (!id) { setValues(null); modal.show(); focusFirst(); return; }

        $form.addClass('opacity-50');
        modal.show();
        App.api('get', { e: entity, id: id }).then(function (row) {
            setValues(row);
            if (readonlyMode) $form.find('input, select, textarea').prop('disabled', true);
            if (m.approval && row.ApprovalStatus && row.ApprovalStatus !== 'Pending') {
                showErrors('This dispatch was ' + row.ApprovalStatus.toLowerCase() + ' by ' + (row.ApprovedBy || '-') +
                    (row.ApprovedAt ? ' on ' + App.dateTime(row.ApprovedAt) : '') + (row.ApprovalRemarks ? ': ' + row.ApprovalRemarks : '') + '.', [], 'info');
            }
            focusFirst();
        }).catch(function (err) {
            showErrors(err.message, err.errors);
        }).then(function () { $form.removeClass('opacity-50'); });
    }

    function focusFirst() {
        setTimeout(function () { $form.find('input:enabled, select:enabled, textarea:enabled').first().trigger('focus'); }, 350);
    }

    function collect() {
        var data = {};
        data[state.meta.key] = editingId || 0;
        formFields().forEach(function (f) {
            var $el = $('#fld_' + f.name);
            if (!isShown(f)) { data[f.name] = f.type === 'bool' ? false : null; return; }
            if (f.type === 'bool') data[f.name] = $el.is(':checked');
            else { var v = $.trim($el.val() || ''); data[f.name] = v === '' ? null : v; }
        });
        return data;
    }

    function validateClient() {
        var ok = true;
        $form.find('.is-invalid').removeClass('is-invalid');
        $form.find('input, select, textarea').each(function () {
            if ($(this).closest('.d-none').length) return;
            if (this.checkValidity && !this.checkValidity()) {
                $(this).addClass('is-invalid');
                $(this).siblings('.invalid-feedback').text(this.validationMessage || 'Invalid value.');
                ok = false;
            }
        });
        return ok;
    }

    function save() {
        if (viewOnly) return;
        clearErrors();
        if (!validateClient()) { showErrors('Please complete the highlighted fields.', []); return; }
        var $b = $('#btnSave').prop('disabled', true).html('<span class="spinner-border spinner-border-sm me-1"></span>Saving...');
        App.api('save', { e: entity }, collect()).then(function (res) {
            modal.hide();
            App.toast(res.created ? 'Record added.' : 'Changes saved.');
            if (res.created) { state.page = 1; }
            load();
        }).catch(function (err) {
            showErrors(err.message, err.errors);
        }).then(function () {
            $b.prop('disabled', false).html('<i class="bi bi-check2 me-1"></i>Save');
        });
    }

    function remove(id, row) {
        var label = row ? (row[gridFields()[0].name + '__text'] || cellText(gridFields()[0], row)) : '#' + id;
        App.confirm({
            title: 'Delete record',
            message: 'Delete <b>' + esc(label) + '</b> from ' + esc(state.meta.title) + '? This cannot be undone.',
            okText: 'Delete', okClass: 'btn-danger'
        }).then(function (r) {
            if (!r.ok) return;
            App.api('delete', { e: entity, id: id }, {}).then(function () {
                App.toast('Record deleted.');
                if (state.rows.length === 1 && state.page > 1) state.page--;
                load();
            }).catch(function (err) {
                App.toast(err.message + (err.errors && err.errors.length ? ' ' + err.errors.join(' ') : ''), 'error');
            });
        });
    }

    function clearErrors() {
        $errors.addClass('d-none').removeClass('alert-info').addClass('alert-danger').empty();
        $form.find('.is-invalid').removeClass('is-invalid');
    }

    function showErrors(message, list, kind) {
        var html = '<div class="fw-semibold">' + esc(message) + '</div>';
        if (list && list.length) html += '<ul class="mb-0 mt-1 ps-3">' + list.map(function (e) { return '<li>' + esc(e) + '</li>'; }).join('') + '</ul>';
        $errors.toggleClass('alert-info', kind === 'info').toggleClass('alert-danger', kind !== 'info').html(html).removeClass('d-none');
        $errors[0].scrollIntoView({ block: 'nearest' });
    }

    // ------------------------------------------------------------------ export
    function exportCsv() {
        var $b = $('#btnExport').prop('disabled', true);
        App.api('list', params(1, 5000)).then(function (res) {
            var fields = gridFields();
            var q = function (s) { s = s === null || s === undefined ? '' : String(s); return /[",\n\r]/.test(s) ? '"' + s.replace(/"/g, '""') + '"' : s; };
            var lines = [fields.map(function (f) { return q(f.label); }).join(',')];
            res.rows.forEach(function (row) {
                lines.push(fields.map(function (f) {
                    var v = row[f.name];
                    if (f.type === 'lookup') return q(row[f.name + '__text']);
                    if (f.type === 'bool') return v ? 'Yes' : 'No';
                    return q(v);
                }).join(','));
            });
            var blob = new Blob(['\ufeff' + lines.join('\r\n')], { type: 'text/csv;charset=utf-8' });
            var a = document.createElement('a');
            a.href = URL.createObjectURL(blob);
            a.download = entity + '_' + App.today() + '.csv';
            document.body.appendChild(a); a.click(); a.remove();
            setTimeout(function () { URL.revokeObjectURL(a.href); }, 1000);
            if (res.total > res.rows.length) App.toast('Exported the first ' + res.rows.length + ' of ' + res.total + ' rows. Narrow the filter for the rest.', 'warn');
        }).catch(function (err) {
            App.toast(err.message, 'error');
        }).then(function () { $b.prop('disabled', false); });
    }
})(jQuery);
````

## 38. `WineryERP/Assets/js/photoentry.js`

````javascript
/*
 * Photo entry and Excel upload: instead of typing entries one by one, the user
 *   - photographs a paper register and the AI service reads it (mode "photo"), or
 *   - uploads an Excel / CSV file with one entry per row (mode "excel").
 * Both end in the same review grid. Nothing is saved until the user presses Save; every entry then
 * goes through the same server checks as the form. Used by Manage.aspx for every register that can be added to.
 */
(function (w, $) {
    'use strict';

    var esc = App.esc;
    var LONG_EDGE = 2400, QUALITY = 0.85;           // photo: resize on the device before upload
    var PAGE_SIZE = 50, SAVE_CHUNK = 200, MAX_FILE_MB = 10;
    var ctx = null, modal = null, xhr = null;
    var mode = 'photo', pages = [], scan = null, rows = [], current = 0, zoom = 1, gridPage = 0, onlyIssues = false;

    w.PhotoEntryUI = { init: init };

    function init(c) {
        ctx = c;
        var m = ctx.meta;
        if (!m.photoEntry && !m.importEntry) return;
        if (m.photoEntry) $('#btnPhoto').removeClass('d-none').on('click', function () { open('photo'); });
        if (m.importEntry) $('#btnExcel').removeClass('d-none').on('click', function () { open('excel'); });
        modal = new bootstrap.Modal(document.getElementById('photoModal'), { backdrop: 'static' });
        var $m = $('#photoModal');
        $('#peMax').text(m.photoMaxPages);
        $('#peMaxRows').text(App.num(m.importMaxRows || 2000));
        $('#peTemplate').attr('href', 'Api.ashx?action=template&e=' + encodeURIComponent(ctx.entity));
        if (!m.photoReady) $('#peNotReady').removeClass('d-none');

        // photo
        $m.on('change', '#peCamera, #peGallery', function () { addFiles(this.files); this.value = ''; });
        $m.on('click', '[data-pe-remove]', function () { pages.splice(+$(this).data('pe-remove'), 1); renderThumbs(); });
        $m.on('click', '#peRead', read);
        $m.on('click', '[data-pe-page]', function () { current = +$(this).data('pe-page'); renderPhoto(); });
        $m.on('click', '[data-pe-zoom]', function () {
            var z = $(this).data('pe-zoom');
            zoom = z === 'fit' ? 1 : Math.max(1, Math.min(4, zoom + (z === 'in' ? 0.5 : -0.5)));
            $('#pePhotoImg').css('width', (zoom * 100) + '%');
        });
        // excel
        $m.on('change', '#peFile', function () { if (this.files && this.files[0]) upload(this.files[0]); this.value = ''; });
        var drop = document.getElementById('peDrop');
        ['dragenter', 'dragover'].forEach(function (t) { drop.addEventListener(t, function (ev) { ev.preventDefault(); $(drop).addClass('pe-drop-over'); }); });
        ['dragleave', 'drop'].forEach(function (t) { drop.addEventListener(t, function (ev) { ev.preventDefault(); $(drop).removeClass('pe-drop-over'); }); });
        drop.addEventListener('drop', function (ev) { var f = ev.dataTransfer && ev.dataTransfer.files[0]; if (f) upload(f); });
        $m.on('change', '.pe-col-map', remap);
        $m.on('change', '#peSheet', function () { remap(null, $(this).val()); });
        // review
        $m.on('click', '#peCancelRead', function () { if (xhr) xhr.abort(); });
        $m.on('click', '#peBack', function () { show(mode === 'excel' ? 'upload' : 'capture'); });
        $m.on('click', '#peSave', save);
        $m.on('click', '#peAddRow', function () { rows.push(blankRow()); onlyIssues = false; $('#peOnly').prop('checked', false); gridPage = lastPage(); renderGrid(); });
        $m.on('click', '[data-pe-del]', function () { rows.splice(+$(this).data('pe-del'), 1); renderGrid(); });
        $m.on('click', '[data-pe-gp]', function () { gridPage = +$(this).data('pe-gp'); renderGrid(); $('.pe-grid-wrap').scrollTop(0); });
        $m.on('change', '#peOnly', function () { onlyIssues = this.checked; gridPage = 0; renderGrid(); });
        $m.on('change', '#peAll', function () { rows.forEach(function (r) { if (!r.saved) r.include = this.checked; }, this); renderGrid(); });
        $m.on('change', '.pe-include', function () { rows[+$(this).data('row')].include = this.checked; updateFooter(); });
        $m.on('change input', '.pe-in', onCellChange);
        $m.on('change', '.pe-setall', onSetAll);
        $m.on('click', '#peDone', function () { modal.hide(); });
        $m.on('click', '#peToggleAll', function () { $('#peGrid').toggleClass('pe-show-all'); });
        $m.on('hidden.bs.modal', function () { if (xhr) xhr.abort(); if (anySaved()) ctx.reload(); });
    }

    function fields() { return ctx.meta.fields.filter(function (f) { return f.form && f.type !== 'password'; }); }
    function anySaved() { return rows.some(function (r) { return r.saved; }); }
    function isExcel() { return mode === 'excel'; }

    function open(m) {
        mode = m;
        pages = []; scan = null; rows = []; current = 0; zoom = 1; gridPage = 0; onlyIssues = false;
        $('#peOnly').prop('checked', false);
        $('#peTitle').text((isExcel() ? 'Upload Excel - ' : 'Enter from photo - ') + ctx.meta.title);
        $('#peBackLabel').text(isExcel() ? 'File' : 'Photos');
        $('#peLegendUnsure').text(isExcel() ? 'Check this value' : 'Check against the photo');
        $('#peRead').toggleClass('d-none', isExcel());
        renderThumbs();
        show(isExcel() ? 'upload' : 'capture');
        modal.show();
    }

    function show(step) {
        $('#peCapture').toggleClass('d-none', step !== 'capture');
        $('#peUpload').toggleClass('d-none', step !== 'upload');
        $('#peReading').toggleClass('d-none', step !== 'reading');
        $('#peReview').toggleClass('d-none', step !== 'review');
        $('#peFootCapture').toggleClass('d-none', step !== 'capture' && step !== 'upload');
        $('#peFootReading').toggleClass('d-none', step !== 'reading');
        $('#peFootReview').toggleClass('d-none', step !== 'review');
    }

    // ------------------------------------------------------------------ photo: capture
    function addFiles(list) {
        var files = Array.prototype.slice.call(list || []);
        var room = ctx.meta.photoMaxPages - pages.length;
        if (files.length > room) App.toast('Only ' + ctx.meta.photoMaxPages + ' photos can be read at a time; the extra ones were left out.', 'warn');
        files.slice(0, Math.max(0, room)).reduce(function (p, file) {
            return p.then(function () { return shrink(file).then(function (pg) { pages.push(pg); renderThumbs(); }); })
                    .catch(function () { App.toast(file.name + ' could not be opened. Use a JPEG or PNG photo.', 'error'); });
        }, Promise.resolve());
    }

    /** Resize to at most LONG_EDGE px on the long side and re-encode as JPEG. */
    function shrink(file) {
        return new Promise(function (resolve, reject) {
            var url = URL.createObjectURL(file), img = new Image();
            img.onload = function () {
                var s = Math.min(1, LONG_EDGE / Math.max(img.naturalWidth, img.naturalHeight));
                var cw = Math.round(img.naturalWidth * s), ch = Math.round(img.naturalHeight * s);
                var c = document.createElement('canvas');
                c.width = cw; c.height = ch;
                var g = c.getContext('2d');
                g.fillStyle = '#fff'; g.fillRect(0, 0, cw, ch);
                g.drawImage(img, 0, 0, cw, ch);
                URL.revokeObjectURL(url);
                var dataUrl = c.toDataURL('image/jpeg', QUALITY);
                resolve({ mediaType: 'image/jpeg', data: dataUrl.split(',')[1], preview: dataUrl, w: cw, h: ch });
            };
            img.onerror = function () { URL.revokeObjectURL(url); reject(); };
            img.src = url;
        });
    }

    function renderThumbs() {
        var html = pages.map(function (p, i) {
            return '<div class="pe-thumb"><img src="' + p.preview + '" alt="Page ' + (i + 1) + '"><span class="pe-thumb-n">' + (i + 1) + '</span>' +
                '<button type="button" class="pe-thumb-x" data-pe-remove="' + i + '" aria-label="Remove page ' + (i + 1) + '"><i class="bi bi-x-lg"></i></button></div>';
        }).join('');
        $('#peThumbs').html(html).toggleClass('d-none', !pages.length);
        $('#peRead').prop('disabled', !pages.length || !ctx.meta.photoReady)
            .html('<i class="bi bi-magic me-1"></i>Read ' + (pages.length > 1 ? pages.length + ' pages' : 'entries'));
    }

    // ------------------------------------------------------------------ photo: read
    function read() {
        if (!pages.length) return;
        show('reading');
        $('#peReadingText').text('Reading ' + (pages.length > 1 ? pages.length + ' pages' : 'the page') + '... this usually takes 15 to 60 seconds.');
        var body = { images: pages.map(function (p) { return { mediaType: p.mediaType, data: p.data }; }) };
        post('scan', body, 300000, 'capture', 'The photo could not be read.');
    }

    // ------------------------------------------------------------------ excel: upload, re-map
    function upload(file) {
        var name = file.name || 'upload.xlsx';
        if (/\.xls$/i.test(name)) { App.toast('This is an old .xls file. Open it in Excel and save it as an Excel Workbook (.xlsx), then upload that.', 'error'); return; }
        if (!/\.(xlsx|xlsm|csv)$/i.test(name)) { App.toast('Choose an Excel workbook (.xlsx) or a CSV file.', 'error'); return; }
        if (file.size > MAX_FILE_MB * 1024 * 1024) { App.toast('The file is larger than ' + MAX_FILE_MB + ' MB. Split it into smaller files.', 'error'); return; }
        var reader = new FileReader();
        reader.onload = function () {
            show('reading');
            $('#peReadingText').text('Reading ' + name + '...');
            post('import', { fileName: name, data: String(reader.result).split(',')[1] || '' }, 180000, 'upload', 'The file could not be read.');
        };
        reader.onerror = function () { App.toast(name + ' could not be opened.', 'error'); };
        reader.readAsDataURL(file);
    }

    function remap(ev, sheet) {
        if (!scan || anySaved()) return;
        var body = { importId: scan.scanId, sheet: sheet || scan.sheet };
        if (!sheet) {
            var map = {};
            $('.pe-col-map').each(function () { if ($(this).val()) map[$(this).data('col')] = $(this).val(); });
            body.mapping = map;
        }
        var wasOpen = $("#peColsPanel").prop("open");
        show('reading');
        $('#peReadingText').text('Reading the file again with the new columns...');
        post('importmap', body, 180000, 'review', 'The file could not be read again.', function () { $("#peColsPanel").prop("open", wasOpen); });
    }

    function post(action, body, timeout, backTo, failText, after) {
        xhr = $.ajax({
            url: 'Api.ashx?action=' + action + '&e=' + encodeURIComponent(ctx.entity),
            method: 'POST', dataType: 'json', contentType: 'application/json; charset=utf-8',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }, data: JSON.stringify(body), timeout: timeout
        }).done(function (r) {
            scan = r.data;
            rows = scan.entries.map(function (en) {
                return { values: en.values, uncertain: en.uncertain || [], readAs: en.readAs || {}, note: en.note || '', row: en.row, include: true };
            });
            current = 0; zoom = 1; gridPage = 0;
            renderReview();
            show('review');
            if (after) after();
        }).fail(function (x, status) {
            show(backTo);
            if (status === 'abort') return;
            if (x.status === 401) { w.location.href = 'Login.aspx'; return; }
            var r = x.responseJSON || {};
            App.toast(r.message || (status === 'timeout' ? 'This took too long. Try a smaller file or fewer pages.' : failText), 'error');
        }).always(function () { xhr = null; });
    }

    function blankRow() {
        var v = {};
        fields().forEach(function (f) { v[f.name] = f.type === 'bool' ? false : null; });
        return { values: v, uncertain: [], readAs: {}, note: '', include: true, added: true };
    }

    // ------------------------------------------------------------------ review
    function renderReview() {
        var toCheck = rows.reduce(function (n, r) { return n + r.uncertain.length; }, 0);
        var check = toCheck ? ' <span class="pe-key">' + toCheck + ' value' + (toCheck > 1 ? 's' : '') + ' to check</span> are highlighted.' : '';
        var sum;
        if (isExcel()) {
            var first = rows.length ? rows[0].row : 0, last = rows.length ? rows[rows.length - 1].row : 0;
            sum = '<b>' + App.num(rows.length) + '</b> ' + (rows.length === 1 ? 'entry' : 'entries') + ' read from ' +
                (scan.sheets.length > 1 ? 'sheet <b>' + esc(scan.sheet) + '</b> of ' : '') + '<b>' + esc(scan.fileName) + '</b>' +
                (rows.length ? ' (rows ' + first + (last !== first ? ' to ' + last : '') + ')' : '') + '.' + (check || ' Check the entries before saving.');
            $('#peEmpty').html('<i class="bi bi-exclamation-triangle me-1"></i>No entries were found. Check that the headings are in one row and the matching under <b>Columns</b> is right, or use the template.');
        } else {
            sum = '<b>' + rows.length + '</b> ' + (rows.length === 1 ? 'entry' : 'entries') + ' found on ' + pages.length + ' page' + (pages.length > 1 ? 's' : '') +
                ' in ' + scan.seconds + ' s.' + (check || ' Check each entry against the photo before saving.');
            $('#peEmpty').html('<i class="bi bi-exclamation-triangle me-1"></i>No entries were found on the photo. Go back and take a clearer photo, or add the entries with <b>Add a row</b>.');
        }
        $('#peSummary').html(sum);
        $('#peNotes').toggleClass('d-none', !scan.notes).html('<i class="bi bi-info-circle me-1"></i>' + esc(scan.notes || ''));
        $('#peEmpty').toggleClass('d-none', rows.length > 0);

        var missing = isExcel() ? (scan.missingRequired || []) : [];
        $('#peMissing').toggleClass('d-none', !missing.length)
            .html('<i class="bi bi-exclamation-triangle me-1"></i>No column was found for <b>' + missing.map(esc).join(', ') + '</b>. Pick the column under <b>Columns</b>, or fill it for every entry in the <b>All</b> row of the grid.');

        $('#pePhotoCol').toggleClass('d-none', isExcel());
        $('#peGridCol').toggleClass('col-lg-8', !isExcel());
        $('#peColsPanel').toggleClass('d-none', !isExcel());
        $('#peOnlyWrap').toggleClass('d-none', rows.length <= PAGE_SIZE && !isExcel());
        if (isExcel()) renderColumns(missing.length > 0 || rows.length === 0);
        else { renderPhoto(); $('#pePhotoPanel').prop('open', w.innerWidth >= 992); }
        $('#peGrid').removeClass('pe-show-all');
        renderGrid();
    }

    function renderPhoto() {
        var tabs = pages.length > 1 ? pages.map(function (p, i) {
            return '<button type="button" class="btn btn-sm ' + (i === current ? 'btn-primary' : 'btn-outline-secondary') + '" data-pe-page="' + i + '">Page ' + (i + 1) + '</button>';
        }).join('') : '';
        $('#pePageTabs').html(tabs);
        $('#pePhotoBox').html('<img id="pePhotoImg" src="' + pages[current].preview + '" alt="Photo of page ' + (current + 1) + '" style="width:' + (zoom * 100) + '%">');
    }

    function renderColumns(openPanel) {
        var fs = fields(), cols = scan.columns || [];
        var matched = cols.filter(function (c) { return c.field; }).length;
        $('#peColsSummary').html('Columns <span class="fw-normal text-body-secondary">- ' + matched + ' of ' + cols.length + ' matched' +
            (cols.length - matched ? ', ' + (cols.length - matched) + ' left out' : '') + '</span>');
        $('#peSheetWrap').toggleClass('d-none', scan.sheets.length < 2);
        $('#peSheet').html(scan.sheets.map(function (s) { return '<option' + (s === scan.sheet ? ' selected' : '') + '>' + esc(s) + '</option>'; }).join(''));
        var locked = anySaved();
        $('#peCols').html(cols.map(function (c) {
            var opts = '<option value="">- Leave out -</option>' + fs.map(function (f) {
                return '<option value="' + esc(f.name) + '"' + (c.field === f.name ? ' selected' : '') + '>' + esc(f.label) + (f.required ? ' *' : '') + '</option>';
            }).join('');
            return '<div class="pe-col' + (c.field ? '' : ' pe-col-off') + '">' +
                '<div class="pe-col-src"><span class="pe-col-letter">' + esc(c.letter) + '</span><span class="pe-col-head">' + (c.header ? esc(c.header) : '<i>no heading</i>') + '</span>' +
                (c.samples.length ? '<span class="pe-col-sample">' + c.samples.map(esc).join(' &middot; ') + '</span>' : '') + '</div>' +
                '<i class="bi bi-arrow-right pe-col-arrow" aria-hidden="true"></i>' +
                '<select class="form-select form-select-sm pe-col-map" data-col="' + c.index + '" aria-label="Field for column ' + esc(c.letter) + '"' + (locked ? ' disabled' : '') + '>' + opts + '</select></div>';
        }).join(''));
        $('#peSheet').prop('disabled', locked);
        $('#peColsPanel').prop('open', !!openPanel);
    }

    function control(f, r, i, setAll) {
        var v = setAll ? null : r.values[f.name];
        var cls = setAll ? 'form-control form-control-sm pe-setall' : 'form-control form-control-sm pe-in';
        var attrs = ' data-field="' + esc(f.name) + '"' + (setAll ? '' : ' data-row="' + i + '"') + (r && r.saved ? ' disabled' : '');
        var val = v === null || v === undefined ? '' : String(v);
        if (f.type === 'bool') {
            return '<input type="checkbox" class="form-check-input ' + (setAll ? 'pe-setall' : 'pe-in') + '"' + attrs + (!setAll && v ? ' checked' : '') + '>';
        }
        if (f.type === 'lookup' || f.options) {
            var opts = f.options ? f.options.map(function (o) { return { Id: o, Text: o }; }) : lookupItems(f, setAll ? null : r.values[f.dependsOn]);
            var html = '<select class="' + cls.replace('form-control', 'form-select') + '"' + attrs + '><option value="">' + (setAll ? '-' : '- Select -') + '</option>';
            opts.forEach(function (o) {
                html += '<option value="' + esc(o.Id) + '"' + (String(o.Id) === val ? ' selected' : '') + '>' + esc(o.Text) + '</option>';
            });
            return html + '</select>';
        }
        var type = { int: 'number', decimal: 'number', date: 'date', datetime: 'datetime-local', time: 'time' }[f.type] || 'text';
        var step = f.type === 'int' ? ' step="1"' : f.type === 'decimal' ? ' step="any"' : '';
        return '<input type="' + type + '" class="' + cls + '"' + attrs + step + ' value="' + esc(val) + '">';
    }

    function lookupItems(f, parentVal) {
        return (ctx.meta.lookups[f.lookup] || []).filter(function (o) {
            return !f.dependsOn || parentVal === null || parentVal === undefined || parentVal === '' || String(o.ParentId) === String(parentVal);
        });
    }

    function isMissing(f, r) {
        return f.required && !r.saved && f.type !== 'bool' && (r.values[f.name] === null || r.values[f.name] === '' || r.values[f.name] === undefined);
    }

    function needsCheck(r) {
        return !r.saved && (r.uncertain.length > 0 || !!r.errors || fields().some(function (f) { return isMissing(f, r); }));
    }

    function visibleIndexes() {
        var list = [];
        rows.forEach(function (r, i) { if (!onlyIssues || needsCheck(r)) list.push(i); });
        return list;
    }

    function lastPage() { return Math.max(0, Math.ceil(visibleIndexes().length / PAGE_SIZE) - 1); }

    function renderGrid() {
        var fs = fields();
        var vis = visibleIndexes();
        var pagesCount = Math.max(1, Math.ceil(vis.length / PAGE_SIZE));
        if (gridPage >= pagesCount) gridPage = pagesCount - 1;
        var slice = vis.slice(gridPage * PAGE_SIZE, gridPage * PAGE_SIZE + PAGE_SIZE);

        var head = '<tr><th class="pe-chk"><input type="checkbox" class="form-check-input" id="peAll" aria-label="Include all" checked></th><th class="pe-n">' + (isExcel() ? 'Row' : '#') + '</th>' +
            fs.map(function (f) { return '<th>' + esc(f.label) + (f.required ? '<span class="req">*</span>' : '') + '</th>'; }).join('') + '<th></th></tr>';
        var setAll = '<tr class="pe-setall-row"><td class="pe-chk"></td><td class="pe-n pe-setall-label" data-label="">All</td>' +
            fs.map(function (f) { return '<td data-label="' + esc(f.label) + ' (all rows)">' + control(f, null, -1, true) + '</td>'; }).join('') + '<td></td></tr>';
        var readLabel = isExcel() ? 'In file' : 'Read';
        var body = slice.map(function (i) {
            var r = rows[i];
            var cells = fs.map(function (f) {
                var unsure = r.uncertain.indexOf(f.name) >= 0;
                var missing = isMissing(f, r);
                var read = r.readAs[f.name] && (unsure || !isExcel()) ? '<div class="pe-read' + (unsure ? '' : ' pe-read-ok') + '">' + readLabel + ': "' + esc(r.readAs[f.name]) + '"</div>' : '';
                return '<td data-label="' + esc(f.label) + '" class="pe-t-' + f.type + (unsure ? ' pe-unsure' : '') + (missing ? ' pe-missing' : '') + '"' +
                    (unsure ? ' title="Check this value"' : '') + '>' + control(f, r, i, false) + read + '</td>';
            }).join('');
            var status = r.saved ? '<span class="st st-ok">Saved, no. ' + esc(r.savedId) + '</span>'
                : '<button type="button" class="btn btn-act danger" data-pe-del="' + i + '" title="Remove this entry" aria-label="Remove entry ' + (i + 1) + '"><i class="bi bi-trash3"></i></button>';
            var num = isExcel() && r.row ? r.row : (r.added && isExcel() ? 'new' : i + 1);
            var tr = '<tr class="pe-row' + (r.saved ? ' pe-saved' : '') + (r.errors ? ' pe-failed' : '') + '">' +
                '<td class="pe-chk"><input type="checkbox" class="form-check-input pe-include" data-row="' + i + '"' + (r.include && !r.saved ? ' checked' : '') + (r.saved ? ' disabled' : '') + ' aria-label="Include entry ' + (i + 1) + '"></td>' +
                '<td class="pe-n"' + (isExcel() && r.row ? ' title="Row ' + r.row + ' of the file"' : '') + '>' + (r.saved ? '<i class="bi bi-check-circle-fill text-success" title="Saved as record no. ' + esc(r.savedId) + '"></i>' : num) + '</td>' +
                cells + '<td class="pe-status">' + status + '</td></tr>';
            var msgs = [];
            if (r.note) msgs.push('<i class="bi bi-chat-left-text me-1"></i>' + esc(r.note));
            if (r.errors) msgs.push('<b>' + (isExcel() && r.row ? 'Row ' + r.row + ': ' : '') + esc(r.message || 'Not saved') + '</b>' + (r.errors.length ? ' ' + r.errors.map(esc).join(' ') : ''));
            if (msgs.length) tr += '<tr class="pe-msg' + (r.errors ? ' pe-msg-err' : '') + '"><td colspan="' + (fs.length + 3) + '">' + msgs.join('<br>') + '</td></tr>';
            return tr;
        }).join('');
        if (!slice.length && rows.length) body = '<tr><td colspan="' + (fs.length + 3) + '" class="text-center text-body-secondary py-4">No entries need checking.</td></tr>';
        $('#peGrid').html('<thead>' + head + '</thead><tbody>' + setAll + body + '</tbody>');
        renderPager(vis.length, pagesCount);
        updateFooter();
    }

    function renderPager(count, pagesCount) {
        var $p = $('#pePager');
        if (pagesCount <= 1) { $p.addClass('d-none').empty(); return; }
        var from = gridPage * PAGE_SIZE + 1, to = Math.min(count, from + PAGE_SIZE - 1);
        var btns = [];
        var add = function (pg, label, aria) {
            btns.push('<button type="button" class="btn btn-sm ' + (pg === gridPage ? 'btn-primary' : 'btn-outline-secondary') + '" data-pe-gp="' + pg + '"' +
                (aria ? ' aria-label="' + aria + '"' : '') + (pg < 0 || pg >= pagesCount ? ' disabled' : '') + '>' + label + '</button>');
        };
        add(gridPage - 1, '<i class="bi bi-chevron-left"></i>', 'Previous page');
        for (var p = 0; p < pagesCount; p++) {
            if (p === 0 || p === pagesCount - 1 || Math.abs(p - gridPage) <= 1) add(p, String(p + 1));
            else if (Math.abs(p - gridPage) === 2) btns.push('<span class="px-1 text-body-secondary">&hellip;</span>');
        }
        add(gridPage + 1, '<i class="bi bi-chevron-right"></i>', 'Next page');
        $p.removeClass('d-none').html('<span class="small text-body-secondary me-auto">Entries ' + App.num(from) + ' to ' + App.num(to) + ' of ' + App.num(count) + '</span>' + btns.join(''));
    }

    function updateFooter() {
        var n = rows.filter(function (r) { return r.include && !r.saved; }).length;
        var done = rows.length > 0 && rows.every(function (r) { return r.saved || !r.include; }) && anySaved();
        $('#peSave').prop('disabled', n === 0).html('<i class="bi bi-check2 me-1"></i>Save ' + App.num(n) + ' ' + (n === 1 ? 'entry' : 'entries'));
        $('#peSave').toggleClass('d-none', done);
        $('#peDone').toggleClass('d-none', !done);
        $('#peAddRow, #peBack').toggleClass('d-none', done);
    }

    function readValue(el, f) {
        if (f.type === 'bool') return el.checked;
        var v = $.trim($(el).val() || '');
        return v === '' ? null : v;
    }

    function fieldByName(name) { return fields().filter(function (f) { return f.name === name; })[0]; }

    function onCellChange(ev) {
        var $el = $(this), i = +$el.data('row'), f = fieldByName($el.data('field'));
        if (!f || isNaN(i)) return;
        rows[i].values[f.name] = readValue(this, f);
        if (ev.type === 'change') {
            rows[i].uncertain = rows[i].uncertain.filter(function (n) { return n !== f.name; });   // checked by the user
            $el.closest('td').removeClass('pe-unsure pe-missing').removeAttr('title');
            // a child dropdown (Row depends on Section) is rebuilt for the new parent
            var child = fields().filter(function (c) { return c.dependsOn === f.name; });
            if (child.length) renderGrid();
        }
    }

    function onSetAll() {
        var f = fieldByName($(this).data('field'));
        if (!f) return;
        var v = readValue(this, f);
        if (v === null && f.type !== 'bool') return;
        rows.forEach(function (r) {
            if (r.saved || !r.include) return;
            r.values[f.name] = v;
            r.uncertain = r.uncertain.filter(function (n) { return n !== f.name; });
        });
        renderGrid();
        App.toast(f.label + ' set for all included entries.');
    }

    // ------------------------------------------------------------------ save (in parts of SAVE_CHUNK rows)
    function save() {
        var list = [];
        rows.forEach(function (r, i) { if (r.include && !r.saved) list.push({ index: i, values: r.values }); });
        if (!list.length) return;
        var total = list.length, done = 0, saved = 0, bad = 0;
        var $b = $('#peSave').prop('disabled', true);
        $('#peAddRow, #peBack').prop('disabled', true);
        var progress = function () { $b.html('<span class="spinner-border spinner-border-sm me-1"></span>Saving' + (total > SAVE_CHUNK ? ' ' + App.num(done) + ' of ' + App.num(total) : '') + '...'); };

        var chunks = [];
        for (var k = 0; k < list.length; k += SAVE_CHUNK) chunks.push(list.slice(k, k + SAVE_CHUNK));
        progress();
        chunks.reduce(function (p, chunk) {
            return p.then(function () {
                return App.api('scansave', { e: ctx.entity }, { scanId: scan ? scan.scanId : 0, entries: chunk }).then(function (res) {
                    res.results.forEach(function (x) {
                        var r = rows[x.index];
                        if (!r) return;
                        if (x.ok) { r.saved = true; r.savedId = x.id; r.errors = null; r.uncertain = []; }
                        else { r.errors = x.errors || []; r.message = x.message; bad++; }
                    });
                    saved += res.saved; done += chunk.length;
                    progress();
                });
            });
        }, Promise.resolve()).then(function () {
            finishSave(saved, bad);
        }).catch(function (err) {
            finishSave(saved, bad);
            App.toast(err.message + (saved ? ' (' + saved + ' entries were saved before this.)' : ''), 'error');
        });
    }

    function finishSave(saved, bad) {
        $('#peAddRow, #peBack').prop('disabled', false);
        if (bad) { onlyIssues = true; $('#peOnly').prop('checked', true); $('#peOnlyWrap').removeClass('d-none'); gridPage = 0; }
        renderGrid();
        if (isExcel()) renderColumns(false);
        var savedAll = rows.filter(function (r) { return r.saved; }).length, left = rows.filter(function (r) { return r.include && !r.saved; }).length;
        $('#peSummary').html('<b>' + App.num(savedAll) + '</b> of ' + App.num(rows.length) + ' entries saved.' + (left ? ' <span class="pe-key">' + App.num(left) + ' still to fix</span> - see the red notes.' : ''));
        if (saved) ctx.reload();
        if (bad) App.toast(saved + ' saved. ' + bad + ' need' + (bad === 1 ? 's' : '') + ' fixing - see the red notes.', saved ? 'warn' : 'error');
        else if (saved) App.toast(App.num(saved) + ' ' + (saved === 1 ? 'entry' : 'entries') + ' saved.');
    }
})(window, jQuery);
````

## 39. `WineryERP/Assets/js/dashboard.js`

````javascript
/* Dashboard: KPIs, live vessels, harvest charts, Brix, bottling line, approvals. */
(function ($) {
    'use strict';

    if (!document.getElementById('dashboardPage')) return;
    var esc = App.esc, charts = {};
    var WINE = ['#6b1d38', '#a8335a', '#c49a3a', '#4d6b2f', '#8a6f5c', '#d97a8f', '#7a8f4d', '#3a1020'];

    $('#btnReload').on('click', load);
    $(document).on('click', '#pending [data-approve]', function () {
        var $b = $(this);
        App.approveDispatch($b.data('id'), $b.data('label'), $b.data('approve') === 1).then(function (changed) { if (changed) load(); });
    });

    load();

    function load() {
        App.api('dashboard').then(render).catch(function (err) {
            $('#kpis').html('<div class="col-12"><div class="alert alert-danger mb-0"><i class="bi bi-exclamation-octagon me-2"></i>' + esc(err.message) + '</div></div>');
        });
    }

    function render(d) {
        $('#seasonLabel').text(d.season);
        renderKpis(d.kpi, d.season);
        renderVessels(d.vessels);
        renderPending(d.pending, d.canApprove);
        renderBrix(d.brix);
        renderBottling(d.bottling);
        renderFinished(d.finished);
        renderCellar(d.cellar);
        renderLowStock(d.lowStock);
        renderCharts(d);
        renderMonitoring(d.monitoring, d.energy);
    }

    // ---------- temperature, climate, lab reagents, energy ----------
    function mstat(label, value, tone, href) {
        return '<a class="mstat tone-' + tone + '" href="' + href + '"><span class="mstat-v">' + value + '</span><span class="mstat-l">' + esc(label) + '</span></a>';
    }

    function renderMonitoring(m, e) {
        if (!m) return;
        $('#monitorRow').removeClass('d-none');
        var s = m.summary;
        var html = '<div class="mstats">' +
            mstat('Vessels logged', s.VesselsLogged + '<small>/' + s.Vessels + '</small>', s.VesselsLogged < s.Vessels ? 'amber' : 'green', 'Manage.aspx?e=TankTempToday') +
            mstat('Alarms / faults', s.VesselAlarms, s.VesselAlarms > 0 ? 'bad' : 'green', 'Manage.aspx?e=TankTempToday') +
            mstat('Watch', s.VesselWatch, s.VesselWatch > 0 ? 'amber' : 'green', 'Manage.aspx?e=TankTempToday') +
            mstat('Areas logged', s.AreasLogged + '<small>/' + s.Areas + '</small>', s.AreasLogged < s.Areas ? 'amber' : 'green', 'Manage.aspx?e=ClimateToday') +
            '</div>';

        if (m.climate.length) {
            html += '<table class="mini mini-tight mt-3"><thead><tr><th>Area</th><th class="num">Temp</th><th class="num">RH</th><th>Target</th><th>Status</th></tr></thead><tbody>' +
                m.climate.map(function (c) {
                    var logged = c.TodayStatus !== 'Not logged';
                    return '<tr' + (c.RHTarget ? ' class="row-target"' : '') + '><td>' + esc(c.AreaName) + '</td>' +
                        '<td class="num">' + (logged ? App.num(c.TemperatureC, 1) + ' \u00b0C' : '-') + '</td>' +
                        '<td class="num">' + (logged ? App.num(c.HumidityPct, 0) + ' %' : '-') + '</td>' +
                        '<td class="small text-body-secondary">' + esc([c.TempTarget, c.RHTarget ? c.RHTarget + ' RH' : null].filter(Boolean).join(', ') || '-') + '</td>' +
                        '<td>' + App.badge(c.TodayStatus) + '</td></tr>';
                }).join('') + '</tbody></table>';
        }

        if (m.tempIssues.length) {
            html += '<div class="mini-head mt-3">Vessels needing attention</div><div class="issue-list">' +
                m.tempIssues.map(function (t) {
                    var detail = t.TodayStatus === 'Not logged' ? 'No reading yet today'
                        : App.num(t.ActualC, 1) + ' \u00b0C, set ' + App.num(t.SetpointC, 1) + ' (' + (t.DeviationC > 0 ? '+' : '') + App.num(t.DeviationC, 1) + ')' +
                          (t.TodayStatus === 'Equipment Fault' ? ' - chiller ' + esc(t.ChillerStatus) + ', jacket ' + esc(t.JacketStatus) : '');
                    return '<div class="issue"><b>' + esc(t.VesselCode) + '</b><span class="grow">' + detail + '</span>' + App.badge(t.TodayStatus) + '</div>';
                }).join('') + '</div>';
        } else {
            html += '<p class="small text-success mt-3 mb-0"><i class="bi bi-check-circle me-1"></i>Every vessel is logged and within 1 \u00b0C of its setpoint.</p>';
        }
        $('#monitorTemp').html(html);

        // Lab reagents
        var lab = '<div class="mstats p-3 pb-0">' +
            mstat('Expired lots', s.ReagentsExpired, s.ReagentsExpired > 0 ? 'bad' : 'green', 'Manage.aspx?e=ReagentStock') +
            mstat('Expiring in 30 days', s.ReagentsExpiring, s.ReagentsExpiring > 0 ? 'amber' : 'green', 'Manage.aspx?e=ReagentStock') +
            mstat('Samples not tested', s.SamplesAwaiting, s.SamplesAwaiting > 0 ? 'amber' : 'green', 'Manage.aspx?e=Samples') +
            '</div>';
        lab += m.reagents.length ? '<div class="mt-2">' + m.reagents.map(function (r) {
            var days = r.DaysToExpiry < 0 ? 'expired ' + App.date(r.EffectiveExpiry) : 'use by ' + App.date(r.EffectiveExpiry) + ' (' + r.DaysToExpiry + ' d)';
            return '<div class="list-item"><div class="grow"><div class="t">' + esc(r.ReagentName) + '</div><div class="s">Lot ' + esc(r.LotNo) + ' - ' + days +
                ' - ' + App.num(r.Balance) + ' ' + esc(r.Unit) + ' left</div></div>' + App.badge(r.ExpiryStatus) + '</div>';
        }).join('') + '</div>' : '<div class="empty-state sm"><i class="bi bi-check2-circle"></i><p class="mb-0">No lots expired or expiring.</p></div>';
        $('#monitorLab').html(lab);

        // Energy
        var rows = (e && e.month) || [];
        if (!rows.length) { $('#monitorEnergy').html('<div class="empty-state sm"><i class="bi bi-lightning"></i><p class="mb-0">No readings this month yet.</p></div>'); return; }
        var main = rows.filter(function (r) { return r.SourceType === 'Grid - main meter'; }).reduce(function (a, r) { return a + (Number(r.UnitsKwh) || 0); }, 0);
        var last = ((e && e.lastMonth) || []).filter(function (r) { return r.SourceType === 'Grid - main meter'; })[0];
        var en = '<table class="mini mini-tight"><thead><tr><th>Source</th><th class="num">kWh</th><th class="share-col"></th></tr></thead><tbody>';
        rows.forEach(function (r) {
            var kwh = Number(r.UnitsKwh) || 0;
            var grid = r.SourceType.indexOf('Grid - sub') === 0 || r.SourceType.indexOf('Calculated') === 0;
            var pct = grid && main > 0 ? Math.max(0, Math.min(100, kwh * 100 / main)) : null;
            var name = esc(r.Source.replace(/^[A-Z0-9-]+ - /, ''));
            var extra = r.SourceType === 'DG set' ? '<div class="s">' + App.num(r.RunHours, 1) + ' h run, ' + App.num(r.DieselL, 0) + ' L diesel</div>' : '';
            var cls = r.SourceType === 'Grid - main meter' ? ' class="row-main"' : '';
            en += '<tr' + cls + '><td><div>' + name + '</div>' + extra + '</td><td class="num">' + App.num(kwh, 0) + '</td><td class="share-col">' +
                (pct === null ? '' : '<div class="share"><span style="width:' + pct + '%"></span></div><span class="share-v">' + Math.round(pct) + '%</span>') + '</td></tr>';
        });
        en += '</tbody></table>';
        if (last) en += '<p class="small text-body-secondary px-3 py-2 mb-0">Main meter last month: ' + App.num(last.UnitsKwh, 0) + ' kWh. % = share of the main meter.</p>';
        $('#monitorEnergy').html(en);
    }

    function kpi(label, value, sub, icon, href, tone, alert) {
        return '<div class="col"><a class="kpi' + (alert ? ' alert-kpi' : '') + '" href="' + href + '">' +
            '<div class="kpi-top"><span class="kpi-icon tone-' + tone + '"><i class="bi ' + icon + '"></i></span><span class="kpi-label">' + esc(label) + '</span></div>' +
            '<div class="kpi-value">' + value + '</div><div class="kpi-sub">' + sub + '</div></a></div>';
    }

    function renderKpis(k, season) {
        var yieldLt = k.HarvestKg ? Math.round(k.JuiceLitres * 1000 / k.HarvestKg) : 0;
        $('#kpis').html(
            kpi('Grapes harvested', App.num(k.HarvestKg / 1000, 2) + '<small> t</small>', App.num(k.HarvestKg) + ' kg in ' + season, 'bi-basket', 'Manage.aspx?e=Harvests', 'green') +
            kpi('Juice extracted', App.num(k.JuiceLitres) + '<small> L</small>', yieldLt + ' L per ton', 'bi-funnel', 'Manage.aspx?e=CrushPress', 'amber') +
            kpi('Wine in cellar', App.num(k.WineInVessels) + '<small> L</small>', k.EmptyVessels + ' of ' + k.TotalVessels + ' vessels empty', 'bi-bucket-fill', 'Tanks.aspx', 'wine') +
            kpi('Bottles in stock', App.num(k.BottlesAvailable), 'available in cellar room', 'bi-boxes', 'Manage.aspx?e=FinishedStock', 'blue') +
            kpi('Awaiting approval', App.num(k.PendingApprovals), 'dispatches pending', 'bi-send-check', 'Manage.aspx?e=Dispatches', 'wine', k.PendingApprovals > 0) +
            kpi('Staff present', App.num(k.PresentToday) + '<small> / ' + k.ActiveStaff + '</small>',
                k.LowStock ? '<span class="text-danger">' + k.LowStock + ' store items low</span>' : 'store stock OK', 'bi-person-check', 'Manage.aspx?e=Attendance', 'slate', false)
        );
    }

    function renderVessels(list) {
        if (!list.length) { $('#vessels').html(empty('bi-database', 'No vessels set up yet.')); return; }
        var groups = [
            { name: 'Fermentation tanks', test: function (v) { return v.VesselType === 'Fermentation Tank'; } },
            { name: 'Storage tanks & vats', test: function (v) { return v.VesselType === 'Storage Tank' || v.VesselType === 'Concrete Vat'; } },
            { name: 'Oak barrels', test: function (v) { return v.VesselType === 'Oak Barrel'; } }
        ];
        var html = '';
        groups.forEach(function (g) {
            var items = list.filter(g.test);
            if (!items.length) return;
            var cap = 0, total = 0;
            items.forEach(function (v) { cap += Number(v.CapacityLitres) || 0; total += v.CurrentLitres > 0 ? v.CurrentLitres : 0; });
            html += '<div class="vessel-group"><h3>' + esc(g.name) + '<span>' + App.num(total) + ' / ' + App.num(cap) + ' L</span></h3><div class="vessel-strip">';
            items.forEach(function (v) {
                var isEmpty = !(v.CurrentLitres > 0);
                html += '<a class="vessel-mini" href="Tanks.aspx" title="' + esc(v.VesselCode + ' - ' + (isEmpty ? 'Empty' : App.num(v.CurrentLitres) + ' of ' + App.num(v.CapacityLitres) + ' L')) + '">' +
                    TankViz.svg(v, { size: 'sm' }) +
                    '<span class="vm-c">' + esc(v.VesselCode) + '</span><span class="vm-l">' + (isEmpty ? 'Empty' : App.num(v.CurrentLitres) + ' L - ' + Math.round(v.FillPct) + '%') + '</span></a>';
            });
            html += '</div></div>';
        });
        $('#vessels').html(html);
    }

    function renderPending(list, canApprove) {
        if (!list.length) { $('#pending').html(empty('bi-check2-all', 'Nothing waiting for approval.', true)); return; }
        $('#pending').html(list.map(function (d) {
            var acts = canApprove
                ? '<div class="d-flex gap-1"><button type="button" class="btn btn-sm btn-success" data-approve="1" data-id="' + d.DispatchId + '" data-label="' + esc(d.DispatchNo) + '" title="Approve"><i class="bi bi-check2"></i></button>' +
                  '<button type="button" class="btn btn-sm btn-outline-danger" data-approve="0" data-id="' + d.DispatchId + '" data-label="' + esc(d.DispatchNo) + '" title="Reject"><i class="bi bi-x"></i></button></div>'
                : App.badge('Pending');
            return '<div class="list-item"><div class="grow"><div class="t">' + esc(d.DispatchNo) + ' - ' + esc(d.RecipientName) + '</div>' +
                '<div class="s">' + App.date(d.DispatchDate) + ' - ' + App.num(d.BottlesQty) + ' btl from ' + esc(d.RunCode) + ' (' + esc(d.BatchCode) + ')</div></div>' + acts + '</div>';
        }).join(''));
    }

    function renderBrix(list) {
        if (!list.length) { $('#brix').html(empty('bi-droplet', 'No Brix readings this season.', true)); return; }
        var rows = list.map(function (b) {
            return '<tr><td>' + esc(b.SectionCode) + (b.RowCode ? ' / ' + esc(b.RowCode) : '') + '</td><td>' + esc(b.Variety) + '</td>' +
                '<td class="nowrap">' + App.date(b.ReadingDate) + '</td><td class="num fw-semibold">' + App.num(b.BrixValue, 1) + '</td><td>' + App.badge(b.HarvestStatus) + '</td></tr>';
        }).join('');
        $('#brix').html('<div class="table-responsive"><table class="mini"><thead><tr><th>Section / Row</th><th>Variety</th><th>Date</th><th class="num">Brix</th><th>Status</th></tr></thead><tbody>' + rows + '</tbody></table></div>');
    }

    function renderBottling(b) {
        if (!b) { $('#bottling').html(empty('bi-cup-straw', 'No bottling runs yet.', true)); return; }
        var stages = ['1. Depalletizing & Uncasing', '2. Bottle Rinsing / Cleaning', '3. Drying / Sparging', '4. Filling',
            '5. Sealing / Capping / Corking', '6. Capsule Application', '7. Labeling', '8. Case Packing & Palletizing'];
        var byStage = {};
        b.stages.forEach(function (s) { (byStage[s.Stage] = byStage[s.Stage] || []).push(s); });
        var html = '<div class="d-flex flex-wrap justify-content-between gap-2 mb-3"><div><div class="fw-semibold">' + esc(b.run.RunCode) + ' - ' + esc(b.run.BatchCode) + '</div>' +
            '<div class="small text-body-secondary">' + App.date(b.run.RunDate) + ' - ' + App.num(b.run.BottlesFilled) + ' bottles</div></div>' + App.badge(b.run.Status) + '</div><ol class="stepper">';
        stages.forEach(function (name, i) {
            var done = byStage[name];
            var meta = done ? done.map(function (s) { return esc(s.FullName) + (s.StartTime ? ' ' + s.StartTime + '-' + (s.EndTime || '') : ''); }).join(', ') : 'Not logged';
            html += '<li class="' + (done ? 'done' : '') + '"><span class="n">' + (done ? '<i class="bi bi-check"></i>' : (i + 1)) + '</span>' +
                '<div class="min-w-0"><div class="s-name">' + esc(name.replace(/^\d+\.\s*/, '')) + '</div><div class="s-meta">' + meta + '</div></div></li>';
        });
        $('#bottling').html(html + '</ol>');
    }

    function renderFinished(list) {
        if (!list.length) { $('#finished').html(empty('bi-boxes', 'No bottles in stock.', true)); return; }
        $('#finished').html('<table class="mini"><thead><tr><th>Run</th><th>Wine</th><th class="num">Bottles</th><th class="num">Age</th></tr></thead><tbody>' +
            list.map(function (f) {
                return '<tr><td>' + esc(f.RunCode) + '</td><td>' + esc(f.Variety) + ' ' + esc(f.Vintage) + '</td><td class="num fw-semibold">' + App.num(f.Available) +
                    '</td><td class="num">' + App.num(f.AgingYears, 1) + ' y</td></tr>';
            }).join('') + '</tbody></table>');
    }

    function renderCellar(list) {
        if (!list.length) { $('#cellar').html(empty('bi-journal', 'No log entries.', true)); return; }
        $('#cellar').html(list.map(function (c) {
            var where = [c.BatchCode, c.VesselCode].filter(Boolean).join(' - ');
            return '<div class="list-item"><div class="grow"><div class="t">' + esc(c.Activity) + (where ? ' <span class="text-body-secondary fw-normal">' + esc(where) + '</span>' : '') + '</div>' +
                '<div class="s">' + App.dateTime(c.LogDateTime) + ' - ' + esc(c.FullName || '') + ' - ' + esc(c.Details) + '</div></div>' + App.badge(c.Status) + '</div>';
        }).join(''));
    }

    function renderLowStock(list) {
        if (!list.length) { $('#lowStock').html(empty('bi-check2-circle', 'All items above reorder level.', true)); return; }
        $('#lowStock').html(list.map(function (s) {
            return '<div class="list-item"><div class="grow"><div class="t">' + esc(s.ItemName) + '</div><div class="s">' + esc(s.Category) +
                ' - reorder at ' + App.num(s.ReorderLevel) + ' ' + esc(s.Unit) + '</div></div><div class="text-end"><div class="fw-semibold">' +
                App.num(s.Balance) + ' ' + esc(s.Unit) + '</div>' + App.badge(s.StockStatus) + '</div></div>';
        }).join(''));
    }

    function renderCharts(d) {
        if (!window.Chart) return;
        Chart.defaults.font.family = 'Inter, system-ui, sans-serif';
        Chart.defaults.color = '#6f6468';
        var kg = function (ctx) { return ' ' + App.num(ctx.parsed.y !== undefined ? ctx.parsed.y : ctx.parsed) + ' kg'; };

        draw('chVariety', {
            type: 'doughnut',
            data: {
                labels: d.byVariety.map(function (x) { return x.Label; }),
                datasets: [{ data: d.byVariety.map(function (x) { return x.Kg; }), backgroundColor: WINE, borderColor: '#fff', borderWidth: 2 }]
            },
            options: { maintainAspectRatio: false, cutout: '62%', plugins: { legend: { position: 'bottom', labels: { boxWidth: 10, usePointStyle: true } }, tooltip: { callbacks: { label: kg } } } }
        });
        draw('chWeek', bar(d.byWeek, '#a8335a', kg));
        draw('chSection', bar(d.bySection, '#4d6b2f', kg));
    }

    function bar(rows, color, kg) {
        return {
            type: 'bar',
            data: { labels: rows.map(function (x) { return x.Label; }), datasets: [{ data: rows.map(function (x) { return x.Kg; }), backgroundColor: color, borderRadius: 5, maxBarThickness: 34 }] },
            options: {
                maintainAspectRatio: false,
                plugins: { legend: { display: false }, tooltip: { callbacks: { label: kg } } },
                scales: { y: { beginAtZero: true, grid: { color: '#f0ebe6' }, ticks: { callback: function (v) { return v >= 1000 ? (v / 1000) + 't' : v; } } }, x: { grid: { display: false } } }
            }
        };
    }

    function draw(id, cfg) {
        if (charts[id]) charts[id].destroy();
        var el = document.getElementById(id);
        if (!el) return;
        if (!cfg.data.labels.length) { $(el).parent().html(empty('bi-bar-chart', 'No harvest data yet.', true)); return; }
        charts[id] = new Chart(el, cfg);
    }

    function empty(icon, text, small) {
        return '<div class="empty-state' + (small ? ' sm' : '') + '"><i class="bi ' + icon + '"></i><p class="mb-0">' + esc(text) + '</p></div>';
    }
})(jQuery);
````

## 40. `WineryERP/Assets/js/tanks.js`

````javascript
/* Tank Capacity page: illustrated vessels with live levels, filters, utilisation bars and history. */
(function ($) {
    'use strict';

    if (!document.getElementById('tanksPage')) return;
    var esc = App.esc, all = [], filter = { type: '', state: '', q: '' }, modal;

    $('#btnReload').on('click', load);
    $('#typeFilter').on('click', 'button', function () { seg(this); filter.type = $(this).data('type'); draw(); });
    $('#stateFilter').on('click', 'button', function () { seg(this); filter.state = $(this).data('state'); draw(); });
    $('#txtTankSearch').on('input', App.debounce(function () { filter.q = this.value.toLowerCase(); draw(); }, 200));
    $('#tankGrid').on('click keydown', '.tank-card', function (ev) {
        if (ev.type === 'keydown' && ev.key !== 'Enter' && ev.key !== ' ') return;
        ev.preventDefault();
        openVessel($(this).data('id'));
    });

    load();

    function seg(btn) { $(btn).addClass('active').siblings().removeClass('active'); }
    function used(v) { return Math.max(0, Number(v.CurrentLitres) || 0); }
    function isWhite(v) { return /white|sparkling/i.test(v.CurrentWineType || ''); }

    function load() {
        App.api('tanks').then(function (d) {
            all = d.vessels;
            summary();
            typeBars();
            draw();
        }).catch(function (err) {
            $('#tankGrid').html('<div class="alert alert-danger w-100"><i class="bi bi-exclamation-octagon me-2"></i>' + esc(err.message) + '</div>');
        });
    }

    function summary() {
        var cap = 0, use = 0, filled = 0;
        all.forEach(function (v) { cap += Number(v.CapacityLitres) || 0; use += used(v); if (used(v) > 0) filled++; });
        var pct = cap ? use * 100 / cap : 0;
        var card = function (label, value, sub, icon, tone) {
            return '<div class="col-6 col-lg-3"><div class="kpi"><div class="kpi-top"><span class="kpi-icon tone-' + tone + '"><i class="bi ' + icon + '"></i></span>' +
                '<span class="kpi-label">' + esc(label) + '</span></div><div class="kpi-value">' + value + '</div><div class="kpi-sub">' + sub + '</div></div></div>';
        };
        $('#tankSummary').html(
            card('Total capacity', App.num(cap) + '<small> L</small>', all.length + ' vessels', 'bi-database', 'wine') +
            card('Wine in vessels', App.num(use) + '<small> L</small>', App.num(pct, 1) + '% of capacity', 'bi-droplet-fill', 'wine') +
            card('Free capacity', App.num(cap - use) + '<small> L</small>', 'available to fill', 'bi-box', 'green') +
            card('Vessels in use', filled + '<small> / ' + all.length + '</small>', (all.length - filled) + ' empty', 'bi-grid-3x3-gap', 'amber'));
    }

    function typeBars() {
        var groups = [
            { name: 'Fermentation tanks', test: function (v) { return v.VesselType === 'Fermentation Tank'; } },
            { name: 'Storage tanks', test: function (v) { return v.VesselType === 'Storage Tank'; } },
            { name: 'Concrete vats', test: function (v) { return v.VesselType === 'Concrete Vat'; } },
            { name: 'Oak barrels', test: function (v) { return v.VesselType === 'Oak Barrel'; } }
        ];
        var html = '';
        groups.forEach(function (g) {
            var items = all.filter(g.test);
            if (!items.length) return;
            var cap = 0, red = 0, white = 0;
            items.forEach(function (v) { cap += Number(v.CapacityLitres) || 0; if (isWhite(v)) white += used(v); else red += used(v); });
            var rp = cap ? red * 100 / cap : 0, wp = cap ? white * 100 / cap : 0;
            html += '<div class="ubar"><div class="ubar-label"><span class="fw-semibold">' + esc(g.name) + '</span><span class="text-body-secondary">' + items.length + ' vessels</span></div>' +
                '<div class="ubar-track" role="img" aria-label="' + esc(g.name) + ': ' + Math.round(rp + wp) + '% used">' +
                '<span class="ubar-red" style="width:' + rp + '%"></span><span class="ubar-white" style="width:' + wp + '%"></span></div>' +
                '<div class="ubar-val"><b>' + App.num(red + white) + '</b> / ' + App.num(cap) + ' L <span class="text-body-secondary">(' + Math.round(rp + wp) + '%)</span></div></div>';
        });
        $('#typeBars').html(html);
    }

    function match(v) {
        if (filter.type === 'Storage' && v.VesselType !== 'Storage Tank' && v.VesselType !== 'Concrete Vat') return false;
        if (filter.type && filter.type !== 'Storage' && v.VesselType !== filter.type) return false;
        if (filter.state === 'filled' && !(used(v) > 0)) return false;
        if (filter.state === 'empty' && used(v) > 0) return false;
        if (filter.q) {
            var hay = [v.VesselCode, v.VesselType, v.CurrentBatch, v.CurrentVariety, v.Location, v.Material].join(' ').toLowerCase();
            if (hay.indexOf(filter.q) < 0) return false;
        }
        return true;
    }

    function draw() {
        var items = all.filter(match);
        if (!items.length) { $('#tankGrid').html('<div class="empty-state w-100"><i class="bi bi-funnel"></i><p class="mb-0">No vessels match this filter.</p></div>'); return; }
        $('#tankGrid').html(items.map(card).join(''));
    }

    function card(v) {
        var u = used(v), pct = Math.max(0, Math.min(100, Number(v.FillPct) || 0));
        var tone = pct >= 95 ? 'bad' : (pct >= 80 ? 'warn' : 'ok');
        return '<div class="tank-card" tabindex="0" role="button" data-id="' + v.VesselId + '" aria-label="' + esc(v.VesselCode) + ' details">' +
            '<div class="tank-card-head"><div><div class="tank-code">' + esc(v.VesselCode) + '</div><div class="tank-type">' + esc(v.VesselType) + '</div></div>' + App.badge(v.Status) + '</div>' +
            '<div class="tank-art">' + TankViz.svg(v, { size: 'lg' }) + '</div>' +
            '<div class="tank-stats">' +
            '<div><span>Current</span><b>' + App.num(u) + ' L</b></div>' +
            '<div><span>Capacity</span><b>' + App.num(v.CapacityLitres) + ' L</b></div>' +
            '<div><span>Free</span><b>' + App.num(Math.max(0, v.FreeLitres)) + ' L</b></div></div>' +
            '<div class="cap-bar cap-' + tone + '"><span style="width:' + pct + '%"></span></div>' +
            tempLine(v) +
            '<div class="tank-foot">' + (u > 0
                ? '<i class="bi bi-tag"></i> ' + esc(v.CurrentBatch || '-') + (v.CurrentVariety ? ' <span class="text-body-secondary">- ' + esc(v.CurrentVariety) + '</span>' : '')
                : '<span class="text-body-secondary"><i class="bi bi-dash-circle"></i> Empty - ready to fill</span>') + '</div>' +
            '</div>';
    }

    function tempLine(v) {
        if (v.TempStatus === undefined) return '';
        if (!v.TempStatus || v.TempStatus === 'Not logged')
            return '<div class="tank-temp"><span class="temp-chip"><i class="bi bi-thermometer"></i>No reading today</span>' + App.badge('Not logged') + '</div>';
        return '<div class="tank-temp"><span class="temp-chip"><i class="bi bi-thermometer-half"></i>' + App.num(v.ActualC, 1) + ' \u00b0C' +
            ' <span class="text-body-secondary">set ' + App.num(v.SetpointC, 1) + '</span></span>' + App.badge(v.TempStatus) + '</div>';
    }

    function tempTable(temps) {
        if (!temps) return '';
        var body = temps.length ? temps.map(function (t) {
            return '<tr><td class="nowrap">' + App.dateTime(t.LogDateTime) + '</td><td class="num">' + App.num(t.SetpointC, 1) + '</td><td class="num">' + App.num(t.ActualC, 1) +
                '</td><td class="num">' + (t.DeviationC > 0 ? '+' : '') + App.num(t.DeviationC, 1) + '</td><td>' + esc(t.ChillerStatus) + '</td><td>' + esc(t.JacketStatus) +
                '</td><td>' + App.badge(t.TempStatus) + '</td></tr>';
        }).join('') : '<tr><td colspan="7" class="text-center text-body-secondary py-4">No temperature readings recorded for this vessel.</td></tr>';
        return '<h3 class="h6 fw-semibold mt-4 mb-2">Temperature log (latest 14)</h3><div class="table-responsive"><table class="mini mini-bordered"><thead><tr>' +
            '<th>Date</th><th class="num">Set \u00b0C</th><th class="num">Actual \u00b0C</th><th class="num">Dev.</th><th>Chiller</th><th>Jacket</th><th>Status</th></tr></thead><tbody>' +
            body + '</tbody></table></div>';
    }

    function openVessel(id) {
        modal = modal || new bootstrap.Modal(document.getElementById('vesselModal'));
        $('#vesselTitle').text('Vessel');
        $('#vesselBody').html('<div class="empty-state"><span class="spinner-border"></span></div>');
        modal.show();
        App.api('vessel', { id: id }).then(function (d) {
            var v = d.vessel;
            $('#vesselTitle').html(esc(v.VesselCode) + ' <small class="text-body-secondary fw-normal fs-6 ms-1">' + esc(v.VesselType) + '</small>');
            var info = [
                ['Capacity', App.num(v.CapacityLitres) + ' L'], ['Current', App.num(used(v)) + ' L'], ['Free', App.num(Math.max(0, v.FreeLitres)) + ' L'],
                ['Fill level', App.num(v.FillPct, 1) + '%'], ['Batch', v.CurrentBatch || '-'], ['Variety', v.CurrentVariety || '-'],
                ['Material', v.Material || '-'], ['Location', v.Location || '-'], ['Installed', v.YearInstalled || '-']
            ];
            var rows = d.moves.length ? d.moves.map(function (m) {
                var neg = m.Litres < 0;
                return '<tr><td class="nowrap">' + App.dateTime(m.Date) + '</td><td>' + esc(m.Movement) + '</td><td>' + esc(m.Batch || '') + '</td><td>' + esc(m.Detail || '') + '</td>' +
                    '<td class="num ' + (neg ? 'text-danger' : 'text-success') + '">' + (neg ? '' : '+') + App.num(m.Litres) + '</td><td class="num fw-semibold">' + App.num(m.Balance) + '</td></tr>';
            }).join('') : '<tr><td colspan="6" class="text-center text-body-secondary py-4">No movements recorded for this vessel.</td></tr>';

            $('#vesselBody').html(
                '<div class="row g-4"><div class="col-12 col-md-4"><div class="tank-art tank-art-lg">' + TankViz.svg(v, { size: 'lg' }) + '</div>' +
                '<dl class="vessel-facts">' + info.map(function (i) { return '<div><dt>' + i[0] + '</dt><dd>' + esc(i[1]) + '</dd></div>'; }).join('') + '</dl></div>' +
                '<div class="col-12 col-md-8"><h3 class="h6 fw-semibold mb-2">Movement history</h3><div class="table-responsive"><table class="mini mini-bordered"><thead><tr>' +
                '<th>Date</th><th>Movement</th><th>Batch</th><th>Detail</th><th class="num">Litres</th><th class="num">Balance</th></tr></thead><tbody>' + rows + '</tbody></table></div>' +
                tempTable(d.temps) + '</div></div>');
        }).catch(function (err) {
            $('#vesselBody').html('<div class="alert alert-danger mb-0">' + esc(err.message) + '</div>');
        });
    }
})(jQuery);
````

## 41. `WineryERP/Assets/js/trace.js`

````javascript
/* Batch traceability: one batch from vineyard row to dispatch. */
(function ($) {
    'use strict';

    if (!document.getElementById('tracePage')) return;
    var esc = App.esc;
    var FLOW = [['harvest', 'Harvest'], ['crush', 'Crush'], ['fill', 'Fermenter'], ['ferment', 'Ferment'], ['transfers', 'Press / Rack'],
        ['aging', 'Age'], ['samples', 'Sample'], ['lab', 'Lab'], ['bottling', 'Bottle'], ['excise', 'Excise'], ['dispatch', 'Dispatch']];

    var $ddl = $('#ddlBatch'), $out = $('#traceOut');

    App.api('lookup', { name: 'lk_Batches' }).then(function (rows) {
        $ddl.html('<option value="">- Choose a batch -</option>' + rows.map(function (r) {
            return '<option value="' + r.Id + '">' + esc(r.Text) + '</option>';
        }).join(''));
        var pre = new URLSearchParams(window.location.search).get('batch');
        if (pre) $ddl.val(pre).trigger('change');
    }).catch(function (err) { App.toast(err.message, 'error'); });

    $ddl.on('change', function () {
        var id = this.value;
        $('#btnPrint').prop('disabled', !id);
        if (!id) { $out.html('<div class="empty-state"><i class="bi bi-diagram-2"></i><p>Choose a batch to see its full history.</p></div>'); return; }
        history.replaceState(null, '', 'Trace.aspx?batch=' + id);
        $out.html('<div class="empty-state"><span class="spinner-border"></span></div>');
        App.api('trace', { batchId: id }).then(render).catch(function (err) {
            $out.html('<div class="alert alert-danger">' + esc(err.message) + '</div>');
        });
    });
    $('#btnPrint').on('click', function () { window.print(); });

    function label(key) {
        return key.replace(/_/g, ' ').replace(/([a-z])([A-Z])/g, '$1 $2').replace(/([A-Z])([A-Z][a-z])/g, '$1 $2');
    }

    function cell(key, v) {
        if (v === null || v === undefined || v === '') return '<span class="text-body-tertiary">-</span>';
        if (/(Status|Result)$/.test(key)) return App.badge(v);
        if (typeof v === 'number') return App.num(v);
        if (/^\d{4}-\d{2}-\d{2}( \d{2}:\d{2})?$/.test(v)) return v.length > 10 ? App.dateTime(v) : App.date(v);
        return esc(v);
    }

    function table(rows) {
        var keys = Object.keys(rows[0]);
        return '<div class="table-responsive"><table class="mini"><thead><tr>' +
            keys.map(function (k) { return '<th class="' + (typeof rows[0][k] === 'number' ? 'num' : '') + '">' + esc(label(k)) + '</th>'; }).join('') +
            '</tr></thead><tbody>' + rows.map(function (r) {
                return '<tr>' + keys.map(function (k) { return '<td class="' + (typeof r[k] === 'number' ? 'num' : '') + '">' + cell(k, r[k]) + '</td>'; }).join('') + '</tr>';
            }).join('') + '</tbody></table></div>';
    }

    function render(d) {
        var b = d.batch, has = {};
        d.sections.forEach(function (s) { has[s.key] = s.rows.length > 0; });

        var html = '<div class="card panel trace-head"><div class="panel-body">' +
            '<div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3"><h2 class="h4 mb-0">' + esc(b.BatchCode) + '</h2>' + App.badge(b.Status) + '</div>' +
            '<ul class="flow">' + FLOW.map(function (f) { return '<li class="' + (has[f[0]] ? 'on' : '') + '">' + (has[f[0]] ? '<i class="bi bi-check2"></i>' : '') + esc(f[1]) + '</li>'; }).join('') + '</ul>' +
            '<dl><div><dt>Variety</dt><dd>' + esc(b.Variety) + '</dd></div><div><dt>Wine type</dt><dd>' + esc(b.WineType) + '</dd></div>' +
            '<div><dt>Season</dt><dd>' + esc(b.SeasonYear) + '</dd></div><div><dt>Started</dt><dd>' + App.date(b.StartDate) + '</dd></div>' +
            '<div><dt>Now in</dt><dd>' + (d.inVessels.length ? d.inVessels.map(function (v) { return esc(v.VesselCode) + ' (' + App.num(v.CurrentLitres) + ' L)'; }).join(', ') : '-') + '</dd></div></dl>' +
            (b.Notes ? '<p class="small text-body-secondary mt-3 mb-0">' + esc(b.Notes) + '</p>' : '') +
            '</div></div>';

        d.sections.forEach(function (s) {
            html += '<div class="card panel trace-sec"><div class="panel-head"><h3 class="panel-title"><i class="bi ' + esc(s.icon) + '"></i> ' + esc(s.title) +
                ' <span class="count">(' + s.rows.length + ')</span></h3></div>' +
                (s.rows.length ? table(s.rows) : '<div class="empty-state sm"><p class="mb-0">No entries.</p></div>') + '</div>';
        });
        $out.html(html);
    }
})(jQuery);
````
