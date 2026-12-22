<%@ Page Title="Batch Traceability | Sukri Vineyards" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Trace.aspx.cs" Inherits="TracePage" %>

<asp:Content ContentPlaceHolderID="Heading" runat="server">
    <span class="fw-semibold">Batch Traceability</span>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div id="tracePage">
        <div class="page-head">
            <div class="page-head-icon"><i class="bi bi-diagram-2"></i></div>
            <div class="flex-grow-1 min-w-0">
                <h1 class="page-title">Batch traceability</h1>
                <p class="page-desc">Follow one lot of wine from the vineyard rows through crushing, fermentation, aging, lab, bottling, excise labels and dispatch.</p>
            </div>
            <div class="page-actions no-print">
                <select class="form-select" id="ddlBatch" aria-label="Choose batch" style="min-width:240px"><option value="">Loading batches...</option></select>
                <button type="button" class="btn btn-outline-secondary" id="btnPrint" disabled="disabled"><i class="bi bi-printer"></i><span class="d-none d-md-inline ms-1">Print</span></button>
            </div>
        </div>
        <div id="traceOut">
            <div class="empty-state"><i class="bi bi-diagram-2"></i><p>Choose a batch to see its full history.</p></div>
        </div>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script src="Assets/js/trace.js"></script>
</asp:Content>
