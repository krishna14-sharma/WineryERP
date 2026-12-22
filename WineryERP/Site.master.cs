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
