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
