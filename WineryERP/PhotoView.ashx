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
