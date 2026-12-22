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
