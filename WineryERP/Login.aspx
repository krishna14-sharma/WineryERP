<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="LoginPage" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="theme-color" content="#5b0714" />
    <title>Sign in | Sukri Vineyards ERP</title>
    <link rel="icon" href="favicon.ico" sizes="any" />
    <link rel="icon" type="image/png" sizes="32x32" href="Assets/img/favicon-32.png" />
    <link rel="apple-touch-icon" href="Assets/img/apple-touch-icon.png" />
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&amp;display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="Assets/css/site.css" rel="stylesheet" />
</head>
<body class="login-body">
    <div class="login-wrap">
        <section class="login-hero d-none d-lg-flex">
            <div>
                <img src="Assets/img/logo-white.png" alt="Sukri Vineyards" class="hero-logo" width="200" height="125" />
                <h1>From vine to bottle,<br />every litre accounted for.</h1>
                <p>Harvest and Brix by section and row, fermenters and barrels, lab and cellar logs, bottling line, excise labels, store and dispatch approvals - in one place.</p>
                <ul class="hero-points">
                    <li><i class="bi bi-check2-circle"></i> Live tank &amp; barrel volumes</li>
                    <li><i class="bi bi-check2-circle"></i> Batch traceability</li>
                    <li><i class="bi bi-check2-circle"></i> Works on mobile, tablet and desktop</li>
                </ul>
            </div>
            <div class="hero-tanks" id="heroTanks" aria-hidden="true"></div>
        </section>

        <section class="login-panel">
            <form id="form1" runat="server" class="login-card" defaultbutton="btnLogin">
                <div class="login-logo"><img src="Assets/img/logo.png" alt="Sukri Vineyards" width="180" height="112" /></div>
                <h2 class="h3 mb-1">Sign in</h2>
                <p class="text-body-secondary mb-4">Sukri Vineyards Estate ERP &middot; Jabalpur</p>

                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger py-2 small" role="alert">
                    <i class="bi bi-exclamation-triangle me-1"></i><asp:Literal ID="litError" runat="server" />
                </asp:Panel>

                <div class="mb-3">
                    <label class="form-label" for="txtUser">Username</label>
                    <asp:TextBox ID="txtUser" runat="server" CssClass="form-control form-control-lg" autocomplete="username" MaxLength="50" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtPass">Password</label>
                    <asp:TextBox ID="txtPass" runat="server" TextMode="Password" CssClass="form-control form-control-lg" autocomplete="current-password" MaxLength="100" />
                </div>
                <div class="form-check mb-4">
                    <asp:CheckBox ID="chkRemember" runat="server" />
                    <label class="form-check-label" for="chkRemember">Keep me signed in for 7 days</label>
                </div>
                <asp:Button ID="btnLogin" runat="server" Text="Sign in" CssClass="btn btn-primary btn-lg w-100" OnClick="btnLogin_Click" />

                <details class="demo-logins mt-4">
                    <summary>Demo logins</summary>
                    <table class="table table-sm small mt-2 mb-0">
                        <tr><td>admin</td><td>Admin@123</td><td>Admin</td></tr>
                        <tr><td>management</td><td>Manage@123</td><td>Approves dispatch</td></tr>
                        <tr><td>cellar</td><td>Cellar@123</td><td>Cellar Master</td></tr>
                        <tr><td>vineyard</td><td>Vine@1234</td><td>Vineyard</td></tr>
                        <tr><td>bottling</td><td>Bottle@123</td><td>Bottling</td></tr>
                        <tr><td>store</td><td>Store@123</td><td>Store</td></tr>
                        <tr><td>dispatch</td><td>Dispatch@123</td><td>Dispatch</td></tr>
                    </table>
                    <p class="small text-body-secondary mt-2 mb-0">Change these passwords in User Accounts after first login.</p>
                </details>
            </form>
        </section>
    </div>
    <script src="Assets/js/tankviz.js"></script>
    <script>
        (function () {
            var demo = [
                { VesselCode: 'F5', VesselType: 'Fermentation Tank', CapacityLitres: 6000, CurrentLitres: 4300, FillPct: 72, CurrentWineType: 'Red' },
                { VesselCode: 'V3', VesselType: 'Storage Tank', CapacityLitres: 4000, CurrentLitres: 1750, FillPct: 44, CurrentWineType: 'White' },
                { VesselCode: 'V5', VesselType: 'Concrete Vat', CapacityLitres: 2500, CurrentLitres: 1950, FillPct: 78, CurrentWineType: 'Red' },
                { VesselCode: 'B1', VesselType: 'Oak Barrel', CapacityLitres: 225, CurrentLitres: 225, FillPct: 96, CurrentWineType: 'Red' }
            ];
            var el = document.getElementById('heroTanks');
            if (el && window.TankViz) el.innerHTML = demo.map(function (v) { return '<div>' + TankViz.svg(v, { size: 'sm' }) + '</div>'; }).join('');
        })();
    </script>
</body>
</html>
