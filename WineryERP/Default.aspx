<%@ Page Title="Dashboard | Sukri Vineyards" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="DefaultPage" %>

<asp:Content ContentPlaceHolderID="Heading" runat="server">
    <span class="fw-semibold">Dashboard</span>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div id="dashboardPage">
        <div class="page-head">
            <div class="flex-grow-1 min-w-0">
                <h1 class="page-title">Good day, <%: FirstName %></h1>
                <p class="page-desc">Season <b id="seasonLabel">-</b> at a glance: vineyard, cellar, bottling, store and dispatch.</p>
            </div>
            <div class="page-actions">
                <button type="button" class="btn btn-outline-secondary" id="btnReload"><i class="bi bi-arrow-clockwise"></i><span class="d-none d-md-inline ms-1">Refresh</span></button>
            </div>
        </div>

        <div class="row row-cols-2 row-cols-md-3 row-cols-xl-6 g-3 mb-3" id="kpis">
            <div class="col"><div class="kpi skeleton"></div></div><div class="col"><div class="kpi skeleton"></div></div>
            <div class="col"><div class="kpi skeleton"></div></div><div class="col"><div class="kpi skeleton"></div></div>
            <div class="col"><div class="kpi skeleton"></div></div><div class="col"><div class="kpi skeleton"></div></div>
        </div>

        <div class="row g-3 mb-3">
            <div class="col-12 col-xl-8">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-database"></i> Tanks, vats &amp; barrels</h2>
                        <a href="Tanks.aspx" class="small">Tank capacity <i class="bi bi-arrow-right"></i></a>
                    </div>
                    <div class="panel-body" id="vessels"></div>
                </div>
            </div>
            <div class="col-12 col-xl-4">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-send-check"></i> Dispatches awaiting approval</h2>
                        <a href="Manage.aspx?e=Dispatches" class="small">All</a>
                    </div>
                    <div class="panel-body p-0" id="pending"></div>
                </div>
            </div>
        </div>

        <div class="row g-3 mb-3 d-none" id="monitorRow">
            <div class="col-12 col-xl-5">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-thermometer-half"></i> Temperature &amp; climate today</h2>
                        <a href="Manage.aspx?e=TankTempToday" class="small">Tanks</a>
                    </div>
                    <div class="panel-body" id="monitorTemp"></div>
                </div>
            </div>
            <div class="col-12 col-md-6 col-xl-3">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-prescription2"></i> Lab reagents</h2>
                        <a href="Manage.aspx?e=ReagentStock" class="small">Expiry</a>
                    </div>
                    <div class="panel-body p-0" id="monitorLab"></div>
                </div>
            </div>
            <div class="col-12 col-md-6 col-xl-4">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-lightning-charge"></i> Energy this month</h2>
                        <a href="Manage.aspx?e=EnergyMonthly" class="small">Summary</a>
                    </div>
                    <div class="panel-body p-0" id="monitorEnergy"></div>
                </div>
            </div>
        </div>
        <div class="row g-3 mb-3">
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-pie-chart"></i> Harvest by variety</h2></div>
                    <div class="panel-body"><div class="chart-box"><canvas id="chVariety" aria-label="Harvest by variety"></canvas></div></div>
                </div>
            </div>
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-calendar-week"></i> Harvest by week</h2></div>
                    <div class="panel-body"><div class="chart-box"><canvas id="chWeek" aria-label="Harvest by week"></canvas></div></div>
                </div>
            </div>
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-grid-3x3"></i> Harvest by section / row</h2></div>
                    <div class="panel-body"><div class="chart-box"><canvas id="chSection" aria-label="Harvest by section and row"></canvas></div></div>
                </div>
            </div>
        </div>

        <div class="row g-3 mb-3">
            <div class="col-12 col-lg-6">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-droplet-half"></i> Latest Brix by row <span class="text-body-secondary fw-normal small">(target 22-25)</span></h2>
                        <a href="Manage.aspx?e=BrixReadings" class="small">Readings</a>
                    </div>
                    <div class="panel-body p-0" id="brix"></div>
                </div>
            </div>
            <div class="col-12 col-lg-6">
                <div class="card panel h-100">
                    <div class="panel-head">
                        <h2 class="panel-title"><i class="bi bi-diagram-3"></i> Latest bottling run</h2>
                        <a href="Manage.aspx?e=BottlingStages" class="small">Line log</a>
                    </div>
                    <div class="panel-body" id="bottling"></div>
                </div>
            </div>
        </div>

        <div class="row g-3">
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-boxes"></i> Cellar room bottles</h2><a href="Manage.aspx?e=FinishedStock" class="small">Stock</a></div>
                    <div class="panel-body p-0" id="finished"></div>
                </div>
            </div>
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-journal-bookmark"></i> Cellar master log</h2><a href="Manage.aspx?e=CellarLogs" class="small">Logbook</a></div>
                    <div class="panel-body p-0" id="cellar"></div>
                </div>
            </div>
            <div class="col-12 col-lg-4">
                <div class="card panel h-100">
                    <div class="panel-head"><h2 class="panel-title"><i class="bi bi-exclamation-triangle"></i> Low stock</h2><a href="Manage.aspx?e=StockSummary" class="small">Store</a></div>
                    <div class="panel-body p-0" id="lowStock"></div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.4/dist/chart.umd.js"></script>
    <script src="Assets/js/dashboard.js"></script>
</asp:Content>
