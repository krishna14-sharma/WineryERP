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
