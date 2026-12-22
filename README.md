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
