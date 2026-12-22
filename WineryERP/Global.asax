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
