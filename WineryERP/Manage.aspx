<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Manage.aspx.cs" Inherits="ManagePage" %>

<asp:Content ContentPlaceHolderID="Heading" runat="server">
    <span class="crumb"><%: Entity.Module %></span>
    <span class="crumb-sep">/</span>
    <span class="fw-semibold"><%: Entity.Title %></span>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div id="managePage" data-entity="<%: Entity.Name %>">

        <div class="page-head">
            <div class="page-head-icon"><i class="bi <%: Entity.Icon %>"></i></div>
            <div class="flex-grow-1 min-w-0">
                <h1 class="page-title"><%: Entity.Title %></h1>
                <p class="page-desc"><%: Entity.Description %></p>
            </div>
            <div class="page-actions">
                <button type="button" class="btn btn-outline-secondary" id="btnRefresh" title="Refresh"><i class="bi bi-arrow-clockwise"></i><span class="d-none d-md-inline ms-1">Refresh</span></button>
                <button type="button" class="btn btn-outline-secondary" id="btnExport" title="Export CSV"><i class="bi bi-filetype-csv"></i><span class="d-none d-md-inline ms-1">Export</span></button>
                <button type="button" class="btn btn-outline-primary d-none" id="btnPhoto" title="Take a photo of the paper register and let the system fill in the entries"><i class="bi bi-camera"></i><span class="ms-1">Enter from photo</span></button>
                <button type="button" class="btn btn-outline-primary d-none" id="btnExcel" title="Upload entries from an Excel or CSV file"><i class="bi bi-file-earmark-spreadsheet"></i><span class="ms-1">Upload Excel</span></button>
                <button type="button" class="btn btn-primary d-none" id="btnAdd"><i class="bi bi-plus-lg"></i><span class="ms-1">Add</span></button>
            </div>
        </div>

        <div class="card panel">
            <div class="toolbar">
                <div class="input-group search-box">
                    <span class="input-group-text"><i class="bi bi-search"></i></span>
                    <input type="search" class="form-control" id="txtSearch" placeholder="Search..." aria-label="Search" />
                </div>
                <div class="date-range d-none" id="dateRange">
                    <input type="date" class="form-control" id="dtFrom" aria-label="From date" />
                    <span class="text-body-secondary small">to</span>
                    <input type="date" class="form-control" id="dtTo" aria-label="To date" />
                </div>
                <select class="form-select page-size" id="ddlSize" aria-label="Rows per page">
                    <option value="10">10 / page</option>
                    <option value="25" selected="selected">25 / page</option>
                    <option value="50">50 / page</option>
                    <option value="100">100 / page</option>
                </select>
            </div>

            <div class="table-responsive grid-wrap">
                <table class="table table-hover align-middle grid table-cards mb-0">
                    <thead id="gridHead"></thead>
                    <tbody id="gridBody">
                        <tr><td class="text-center py-5 text-body-secondary"><span class="spinner-border spinner-border-sm me-2"></span>Loading...</td></tr>
                    </tbody>
                </table>
            </div>

            <div class="grid-footer">
                <div class="small text-body-secondary" id="gridInfo"></div>
                <nav aria-label="Pages"><ul class="pagination pagination-sm mb-0" id="pager"></ul></nav>
            </div>
        </div>

        <!-- Add / edit form (built from metadata) -->
        <div class="modal fade" id="formModal" tabindex="-1" aria-labelledby="formTitle" aria-hidden="true">
            <div class="modal-dialog modal-lg modal-dialog-scrollable modal-fullscreen-sm-down">
                <div class="modal-content">
                    <div class="modal-header">
                        <h2 class="modal-title h5" id="formTitle">Record</h2>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <div class="alert alert-danger d-none" id="formErrors" role="alert"></div>
                        <div class="row g-3" id="entityForm" novalidate="novalidate"></div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancel</button>
                        <button type="button" class="btn btn-primary" id="btnSave"><i class="bi bi-check2 me-1"></i>Save</button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Photo entry and Excel upload: capture (photo) or upload (file) -> reading -> review -->
        <div class="modal fade" id="photoModal" tabindex="-1" aria-labelledby="peTitle" aria-hidden="true">
            <div class="modal-dialog modal-xl modal-dialog-scrollable modal-fullscreen-lg-down pe-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h2 class="modal-title h5" id="peTitle">Enter from photo</h2>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">

                        <div id="peCapture">
                            <div class="alert alert-warning d-none" id="peNotReady" role="alert">
                                <i class="bi bi-exclamation-triangle me-1"></i>Photo entry is not set up on this server yet. The administrator needs to add the AI service key in Web.config (see the user manual, section 15). You can still use <b>Add</b> to type entries.
                            </div>
                            <p class="mb-3">Photograph the page of the paper register. The entries are read for you and shown here for checking; <b>nothing is saved until you press Save</b>.</p>
                            <div class="pe-capture-btns">
                                <label class="btn btn-primary btn-lg pe-big">
                                    <input type="file" id="peCamera" accept="image/*" capture="environment" hidden />
                                    <i class="bi bi-camera-fill"></i><span>Take photo</span>
                                </label>
                                <label class="btn btn-outline-secondary btn-lg pe-big">
                                    <input type="file" id="peGallery" accept="image/jpeg,image/png,image/webp,image/*" multiple hidden />
                                    <i class="bi bi-images"></i><span>Choose photos</span>
                                </label>
                            </div>
                            <div class="pe-thumbs d-none" id="peThumbs"></div>
                            <div class="pe-tips">
                                <div class="fw-semibold mb-1"><i class="bi bi-lightbulb me-1"></i>For the best reading</div>
                                <ul class="mb-0">
                                    <li>Lay the page flat in good light, without shadows or glare.</li>
                                    <li>Fit the whole page in the frame, including the headings and the date.</li>
                                    <li>One page per photo; up to <span id="peMax">6</span> pages at a time.</li>
                                    <li>Write the date and section once at the top of the sheet; it is applied to every line.</li>
                                </ul>
                            </div>
                            <p class="small text-body-secondary mt-3 mb-0"><i class="bi bi-shield-lock me-1"></i>Photos are sent securely to the AI reading service to be read, and kept on this server with the photo entry log so entries can be checked later.</p>
                        </div>

                        <div id="peUpload" class="d-none">
                            <p class="mb-3">Upload an Excel workbook (.xlsx) or a CSV file with one entry per row. The entries are shown here for checking; <b>nothing is saved until you press Save</b>.</p>
                            <div class="pe-drop" id="peDrop">
                                <i class="bi bi-file-earmark-spreadsheet pe-drop-icon"></i>
                                <div class="fw-semibold pe-drop-hint">Drop the Excel file here</div>
                                <div class="small text-body-secondary mb-2 pe-drop-hint">or</div>
                                <label class="btn btn-primary">
                                    <input type="file" id="peFile" accept=".xlsx,.xlsm,.csv,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet,text/csv" hidden />
                                    <i class="bi bi-folder2-open me-1"></i>Choose file
                                </label>
                            </div>
                            <div class="pe-tips">
                                <div class="fw-semibold mb-1"><i class="bi bi-lightbulb me-1"></i>Starting a new sheet?</div>
                                <p class="mb-2">Download the template for this register: it has the right columns, dropdowns for names and choices, and a help sheet.</p>
                                <a class="btn btn-outline-secondary btn-sm" id="peTemplate" href="#" download><i class="bi bi-download me-1"></i>Download template</a>
                                <ul class="mt-3 mb-0">
                                    <li>Your own sheet works too: columns are matched by their headings, and you can change the matching after upload.</li>
                                    <li>One entry per row. Title rows above the headings and blank rows are skipped.</li>
                                    <li>Up to <span id="peMaxRows">2,000</span> rows per file. An old .xls file must be saved as .xlsx first.</li>
                                </ul>
                            </div>
                        </div>

                        <div id="peReading" class="d-none">
                            <div class="pe-reading">
                                <div class="spinner-border text-primary" role="status"></div>
                                <p class="mt-3 mb-1 fw-semibold" id="peReadingText">Reading...</p>
                                <p class="small text-body-secondary mb-0">Keep this screen open.</p>
                            </div>
                        </div>

                        <div id="peReview" class="d-none">
                            <p class="mb-2" id="peSummary"></p>
                            <div class="alert alert-info py-2 small d-none" id="peNotes"></div>
                            <div class="alert alert-warning d-none" id="peEmpty"></div>
                            <div class="alert alert-warning py-2 small d-none" id="peMissing"></div>
                            <details class="pe-cols-panel d-none" id="peColsPanel">
                                <summary class="fw-semibold" id="peColsSummary">Columns</summary>
                                <div class="pe-cols-body">
                                    <div class="d-flex flex-wrap align-items-center gap-2 mb-2" id="peSheetWrap">
                                        <label class="form-label mb-0" for="peSheet">Sheet</label>
                                        <select class="form-select form-select-sm w-auto" id="peSheet"></select>
                                    </div>
                                    <p class="small text-body-secondary mb-2">Each column of the file and the field it fills. Changing a column reads the file again and replaces the entries below.</p>
                                    <div class="pe-cols" id="peCols"></div>
                                </div>
                            </details>
                            <div class="row g-3">
                                <div class="col-12 col-lg-4" id="pePhotoCol">
                                    <details class="pe-photo-panel" id="pePhotoPanel" open>
                                        <summary class="fw-semibold">Photo</summary>
                                        <div class="d-flex flex-wrap gap-1 align-items-center my-2">
                                            <div class="d-flex flex-wrap gap-1" id="pePageTabs"></div>
                                            <div class="btn-group btn-group-sm ms-auto" role="group" aria-label="Zoom">
                                                <button type="button" class="btn btn-outline-secondary" data-pe-zoom="out" aria-label="Zoom out"><i class="bi bi-zoom-out"></i></button>
                                                <button type="button" class="btn btn-outline-secondary" data-pe-zoom="fit">Fit</button>
                                                <button type="button" class="btn btn-outline-secondary" data-pe-zoom="in" aria-label="Zoom in"><i class="bi bi-zoom-in"></i></button>
                                            </div>
                                        </div>
                                        <div class="pe-photo" id="pePhotoBox"></div>
                                    </details>
                                </div>
                                <div class="col-12 col-lg-8" id="peGridCol">
                                    <div class="pe-legend small text-body-secondary mb-2">
                                        <span><i class="pe-sw pe-sw-unsure"></i><span id="peLegendUnsure">Check against the photo</span></span>
                                        <span><i class="pe-sw pe-sw-missing"></i>Required, still empty</span>
                                        <span>Untick an entry to leave it out.</span>
                                        <label class="form-check form-check-inline mb-0 d-none" id="peOnlyWrap"><input type="checkbox" class="form-check-input" id="peOnly" /> <span class="form-check-label">Only entries to check</span></label>
                                        <button type="button" class="btn btn-sm btn-outline-secondary d-lg-none ms-auto" id="peToggleAll"><i class="bi bi-ui-checks-grid me-1"></i>Set for all rows</button>
                                    </div>
                                    <div class="table-responsive pe-grid-wrap">
                                        <table class="table table-sm align-middle pe-table mb-0" id="peGrid"></table>
                                    </div>
                                    <div class="pe-pager d-none" id="pePager"></div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <div id="peFootCapture" class="d-flex gap-2 w-100 justify-content-end">
                            <button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancel</button>
                            <button type="button" class="btn btn-primary" id="peRead" disabled="disabled"><i class="bi bi-magic me-1"></i>Read entries</button>
                        </div>
                        <div id="peFootReading" class="d-none w-100 text-end">
                            <button type="button" class="btn btn-light" id="peCancelRead">Cancel</button>
                        </div>
                        <div id="peFootReview" class="d-none d-flex flex-wrap gap-2 w-100">
                            <button type="button" class="btn btn-outline-secondary" id="peBack"><i class="bi bi-arrow-left me-1"></i><span id="peBackLabel">Photos</span></button>
                            <button type="button" class="btn btn-outline-secondary" id="peAddRow"><i class="bi bi-plus-lg me-1"></i>Add a row</button>
                            <button type="button" class="btn btn-primary ms-auto" id="peSave"><i class="bi bi-check2 me-1"></i>Save</button>
                            <button type="button" class="btn btn-success ms-auto d-none" id="peDone"><i class="bi bi-check2-all me-1"></i>Done</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script src="Assets/js/photoentry.js"></script>
    <script src="Assets/js/manage.js"></script>
</asp:Content>
