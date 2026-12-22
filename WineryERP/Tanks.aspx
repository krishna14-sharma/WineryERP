<%@ Page Title="Tank Capacity | Sukri Vineyards" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Tanks.aspx.cs" Inherits="TanksPage" %>

<asp:Content ContentPlaceHolderID="Heading" runat="server">
    <span class="crumb">Winery &amp; Cellar</span><span class="crumb-sep">/</span><span class="fw-semibold">Tank Capacity</span>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div id="tanksPage">
        <div class="page-head">
            <div class="page-head-icon"><i class="bi bi-bucket-fill"></i></div>
            <div class="flex-grow-1 min-w-0">
                <h1 class="page-title">Tank capacity</h1>
                <p class="page-desc">Live level of every fermenter, storage tank, vat and barrel, calculated from fills, transfers and bottling. Select a vessel for its movement history.</p>
            </div>
            <div class="page-actions">
                <a class="btn btn-outline-secondary" href="Manage.aspx?e=TankFillings"><i class="bi bi-box-arrow-in-down"></i><span class="d-none d-md-inline ms-1">Fill tank</span></a>
                <a class="btn btn-outline-secondary" href="Manage.aspx?e=Transfers"><i class="bi bi-arrow-left-right"></i><span class="d-none d-md-inline ms-1">Transfer</span></a>
                <button type="button" class="btn btn-primary" id="btnReload"><i class="bi bi-arrow-clockwise"></i><span class="ms-1">Refresh</span></button>
            </div>
        </div>

        <div class="row g-3 mb-3" id="tankSummary">
            <div class="col-6 col-lg-3"><div class="kpi skeleton"></div></div>
            <div class="col-6 col-lg-3"><div class="kpi skeleton"></div></div>
            <div class="col-6 col-lg-3"><div class="kpi skeleton"></div></div>
            <div class="col-6 col-lg-3"><div class="kpi skeleton"></div></div>
        </div>

        <div class="card panel mb-3">
            <div class="panel-head flex-wrap">
                <h2 class="panel-title"><i class="bi bi-bar-chart-steps"></i> Utilisation by vessel type</h2>
                <div class="legend-inline"><span><i class="sw sw-red"></i>Red wine</span><span><i class="sw sw-white"></i>White wine</span><span><i class="sw sw-free"></i>Free capacity</span></div>
            </div>
            <div class="panel-body" id="typeBars"></div>
        </div>

        <div class="toolbar toolbar-plain mb-3">
            <div class="btn-group seg" role="group" aria-label="Vessel type" id="typeFilter">
                <button type="button" class="btn active" data-type="">All</button>
                <button type="button" class="btn" data-type="Fermentation Tank">Fermenters</button>
                <button type="button" class="btn" data-type="Storage">Storage &amp; vats</button>
                <button type="button" class="btn" data-type="Oak Barrel">Barrels</button>
            </div>
            <div class="btn-group seg" role="group" aria-label="Fill state" id="stateFilter">
                <button type="button" class="btn active" data-state="">Any level</button>
                <button type="button" class="btn" data-state="filled">In use</button>
                <button type="button" class="btn" data-state="empty">Empty</button>
            </div>
            <div class="input-group search-box ms-lg-auto">
                <span class="input-group-text"><i class="bi bi-search"></i></span>
                <input type="search" class="form-control" id="txtTankSearch" placeholder="Vessel, batch or variety" aria-label="Search vessels" />
            </div>
        </div>

        <div class="tank-grid" id="tankGrid">
            <div class="empty-state"><span class="spinner-border"></span></div>
        </div>

        <div class="modal fade" id="vesselModal" tabindex="-1" aria-labelledby="vesselTitle" aria-hidden="true">
            <div class="modal-dialog modal-xl modal-dialog-scrollable modal-fullscreen-md-down">
                <div class="modal-content">
                    <div class="modal-header">
                        <h2 class="modal-title h5" id="vesselTitle">Vessel</h2>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body" id="vesselBody"></div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script src="Assets/js/tanks.js"></script>
</asp:Content>
