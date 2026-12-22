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
