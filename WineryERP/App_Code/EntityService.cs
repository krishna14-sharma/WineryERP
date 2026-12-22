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
