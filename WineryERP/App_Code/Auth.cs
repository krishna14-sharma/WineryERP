using System;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Security;

/// <summary>Forms authentication with PBKDF2-SHA256 password hashes stored in dbo.Users.</summary>
public static class Auth
{
    static readonly object SyncRoot = new object();
    static bool _usersChecked;

    // ---------- hashing ----------
    public static byte[] NewSalt()
    {
        var b = new byte[16];
        using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(b);
        return b;
    }

    public static string Hash(string password, byte[] salt)
    {
        using (var kdf = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            return Convert.ToBase64String(kdf.GetBytes(32));
    }

    static bool SlowEquals(string a, string b)
    {
        if (a == null || b == null) return false;
        int diff = a.Length ^ b.Length;
        for (int i = 0; i < a.Length && i < b.Length; i++) diff |= a[i] ^ b[i];
        return diff == 0;
    }

    // ---------- login ----------
    public static bool Validate(string username, string password, out string role, out string fullName)
    {
        role = null; fullName = null;
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) return false;

        var dt = Db.Query("SELECT UserId, FullName, Role, PasswordHash, Salt FROM dbo.Users WHERE Username = @u AND IsActive = 1",
                          Db.P("@u", username));
        if (dt.Rows.Count == 0) return false;

        DataRow r = dt.Rows[0];
        string expected = Convert.ToString(r["PasswordHash"]);
        string actual = Hash(password, Convert.FromBase64String(Convert.ToString(r["Salt"])));
        if (!SlowEquals(expected, actual)) return false;

        role = Convert.ToString(r["Role"]);
        fullName = Convert.ToString(r["FullName"]);
        Db.Exec("UPDATE dbo.Users SET LastLoginAt = SYSDATETIME() WHERE UserId = @id", Db.P("@id", r["UserId"]));
        return true;
    }

    public static void SignIn(string username, string role, string fullName, bool persistent)
    {
        var ctx = HttpContext.Current;
        var ticket = new FormsAuthenticationTicket(1, username, DateTime.Now,
            DateTime.Now.AddHours(persistent ? 24 * 7 : 10), persistent,
            role + "|" + fullName, FormsAuthentication.FormsCookiePath);

        var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
        cookie.HttpOnly = true;
        cookie.Secure = FormsAuthentication.RequireSSL || ctx.Request.IsSecureConnection;
        cookie.Path = FormsAuthentication.FormsCookiePath;
        if (persistent) cookie.Expires = ticket.Expiration;
        ctx.Response.Cookies.Add(cookie);
    }

    /// <summary>Creates default logins the first time the application runs on an empty Users table.</summary>
    public static void EnsureDefaultUsers()
    {
        if (_usersChecked) return;
        lock (SyncRoot)
        {
            if (_usersChecked) return;
            int count = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Users"));
            if (count == 0)
            {
                string[,] users =
                {
                    { "admin",      "System Administrator", Roles.Admin,        "Admin@123" },
                    { "management", "Managing Director",    Roles.Management,   "Manage@123" },
                    { "cellar",     "Vikram Deshmukh",      Roles.CellarMaster, "Cellar@123" },
                    { "vineyard",   "Ramesh Yadav",         Roles.Vineyard,     "Vine@1234" },
                    { "bottling",   "Kavita More",          Roles.Bottling,     "Bottle@123" },
                    { "store",      "Amit Chavan",          Roles.Store,        "Store@123" },
                    { "dispatch",   "Deepak Thorat",        Roles.Dispatch,     "Dispatch@123" },
                    { "lab",        "Priya Kulkarni",       Roles.Lab,          "Lab@12345" },
                    { "maintenance","Nitin Bhosale",        Roles.Maintenance,  "Maint@123" }
                };
                for (int i = 0; i < users.GetLength(0); i++)
                {
                    byte[] salt = NewSalt();
                    Db.Exec("INSERT INTO dbo.Users (Username, FullName, Role, PasswordHash, Salt, IsActive, CreatedBy) VALUES (@u,@n,@r,@h,@s,1,'system')",
                        Db.P("@u", users[i, 0]), Db.P("@n", users[i, 1]), Db.P("@r", users[i, 2]),
                        Db.P("@h", Hash(users[i, 3], salt)), Db.P("@s", Convert.ToBase64String(salt)));
                }
            }
            _usersChecked = true;
        }
    }

    // ---------- current user ----------
    static string[] TicketParts()
    {
        var ctx = HttpContext.Current;
        if (ctx == null || ctx.User == null || !ctx.User.Identity.IsAuthenticated) return new[] { "", "" };
        var id = ctx.User.Identity as FormsIdentity;
        if (id == null) return new[] { "", ctx.User.Identity.Name };
        string[] p = (id.Ticket.UserData ?? "").Split(new[] { '|' }, 2);
        return new[] { p[0], p.Length > 1 ? p[1] : id.Name };
    }

    public static string UserName
    {
        get { var c = HttpContext.Current; return c != null && c.User != null ? c.User.Identity.Name : ""; }
    }
    public static string Role { get { return TicketParts()[0]; } }
    public static string FullName { get { return TicketParts()[1]; } }
    public static bool IsAdmin { get { return Role == Roles.Admin; } }

    public static bool InRole(params string[] roles)
    {
        string r = Role;
        return r == Roles.Admin || roles.Contains(r);
    }

    // ---------- permissions ----------
    public static bool CanRead(EntityDef e) { return !e.AdminOnly || IsAdmin; }
    public static bool CanWrite(EntityDef e) { return !e.ReadOnly && CanRead(e) && InRole(e.WriteRoles); }
    public static bool CanDelete(EntityDef e) { return CanWrite(e) && InRole(Roles.Management); }
    public static bool CanApprove() { return InRole(Roles.Management); }
}
