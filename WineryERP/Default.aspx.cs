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
