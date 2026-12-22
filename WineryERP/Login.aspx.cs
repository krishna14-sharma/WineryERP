using System;
using System.Web;
using System.Web.Security;

public partial class LoginPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        chkRemember.InputAttributes["class"] = "form-check-input";
        if (Request.QueryString["logout"] == "1")
        {
            FormsAuthentication.SignOut();
            Response.Redirect("Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        if (!IsPostBack)
        {
            if (User.Identity.IsAuthenticated) { Response.Redirect("Default.aspx", false); Context.ApplicationInstance.CompleteRequest(); return; }
            try { Auth.EnsureDefaultUsers(); }
            catch (Exception ex) { ShowError("Database is not reachable. Check the connection string in Web.config and that 01_Schema.sql has been run. (" + ex.Message + ")"); }
            txtUser.Focus();
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string role, fullName;
        string user = txtUser.Text.Trim();
        try
        {
            Auth.EnsureDefaultUsers();
            if (!Auth.Validate(user, txtPass.Text, out role, out fullName))
            {
                ShowError("Invalid username or password.");
                return;
            }
        }
        catch (Exception ex)
        {
            ShowError("Cannot sign in - database error: " + ex.Message);
            return;
        }

        Auth.SignIn(user, role, fullName, chkRemember.Checked);
        string ret = Request.QueryString["ReturnUrl"];
        bool local = !string.IsNullOrEmpty(ret) && ret.StartsWith("/") && !ret.StartsWith("//") && !ret.StartsWith("/\\")
                     && !ret.ToLowerInvariant().Contains("login.aspx");
        Response.Redirect(local ? ret : "Default.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }

    void ShowError(string message)
    {
        pnlError.Visible = true;
        litError.Text = HttpUtility.HtmlEncode(message);
    }
}
