/*
 * Photo entry and Excel upload: instead of typing entries one by one, the user
 *   - photographs a paper register and the AI service reads it (mode "photo"), or
 *   - uploads an Excel / CSV file with one entry per row (mode "excel").
 * Both end in the same review grid. Nothing is saved until the user presses Save; every entry then
 * goes through the same server checks as the form. Used by Manage.aspx for every register that can be added to.
 */
(function (w, $) {
    'use strict';

    var esc = App.esc;
    var LONG_EDGE = 2400, QUALITY = 0.85;           // photo: resize on the device before upload
    var PAGE_SIZE = 50, SAVE_CHUNK = 200, MAX_FILE_MB = 10;
    var ctx = null, modal = null, xhr = null;
    var mode = 'photo', pages = [], scan = null, rows = [], current = 0, zoom = 1, gridPage = 0, onlyIssues = false;

    w.PhotoEntryUI = { init: init };

    function init(c) {
        ctx = c;
        var m = ctx.meta;
        if (!m.photoEntry && !m.importEntry) return;
        if (m.photoEntry) $('#btnPhoto').removeClass('d-none').on('click', function () { open('photo'); });
        if (m.importEntry) $('#btnExcel').removeClass('d-none').on('click', function () { open('excel'); });
        modal = new bootstrap.Modal(document.getElementById('photoModal'), { backdrop: 'static' });
        var $m = $('#photoModal');
        $('#peMax').text(m.photoMaxPages);
        $('#peMaxRows').text(App.num(m.importMaxRows || 2000));
        $('#peTemplate').attr('href', 'Api.ashx?action=template&e=' + encodeURIComponent(ctx.entity));
        if (!m.photoReady) $('#peNotReady').removeClass('d-none');

        // photo
        $m.on('change', '#peCamera, #peGallery', function () { addFiles(this.files); this.value = ''; });
        $m.on('click', '[data-pe-remove]', function () { pages.splice(+$(this).data('pe-remove'), 1); renderThumbs(); });
        $m.on('click', '#peRead', read);
        $m.on('click', '[data-pe-page]', function () { current = +$(this).data('pe-page'); renderPhoto(); });
        $m.on('click', '[data-pe-zoom]', function () {
            var z = $(this).data('pe-zoom');
            zoom = z === 'fit' ? 1 : Math.max(1, Math.min(4, zoom + (z === 'in' ? 0.5 : -0.5)));
            $('#pePhotoImg').css('width', (zoom * 100) + '%');
        });
        // excel
        $m.on('change', '#peFile', function () { if (this.files && this.files[0]) upload(this.files[0]); this.value = ''; });
        var drop = document.getElementById('peDrop');
        ['dragenter', 'dragover'].forEach(function (t) { drop.addEventListener(t, function (ev) { ev.preventDefault(); $(drop).addClass('pe-drop-over'); }); });
        ['dragleave', 'drop'].forEach(function (t) { drop.addEventListener(t, function (ev) { ev.preventDefault(); $(drop).removeClass('pe-drop-over'); }); });
        drop.addEventListener('drop', function (ev) { var f = ev.dataTransfer && ev.dataTransfer.files[0]; if (f) upload(f); });
        $m.on('change', '.pe-col-map', remap);
        $m.on('change', '#peSheet', function () { remap(null, $(this).val()); });
        // review
        $m.on('click', '#peCancelRead', function () { if (xhr) xhr.abort(); });
        $m.on('click', '#peBack', function () { show(mode === 'excel' ? 'upload' : 'capture'); });
        $m.on('click', '#peSave', save);
        $m.on('click', '#peAddRow', function () { rows.push(blankRow()); onlyIssues = false; $('#peOnly').prop('checked', false); gridPage = lastPage(); renderGrid(); });
        $m.on('click', '[data-pe-del]', function () { rows.splice(+$(this).data('pe-del'), 1); renderGrid(); });
        $m.on('click', '[data-pe-gp]', function () { gridPage = +$(this).data('pe-gp'); renderGrid(); $('.pe-grid-wrap').scrollTop(0); });
        $m.on('change', '#peOnly', function () { onlyIssues = this.checked; gridPage = 0; renderGrid(); });
        $m.on('change', '#peAll', function () { rows.forEach(function (r) { if (!r.saved) r.include = this.checked; }, this); renderGrid(); });
        $m.on('change', '.pe-include', function () { rows[+$(this).data('row')].include = this.checked; updateFooter(); });
        $m.on('change input', '.pe-in', onCellChange);
        $m.on('change', '.pe-setall', onSetAll);
        $m.on('click', '#peDone', function () { modal.hide(); });
        $m.on('click', '#peToggleAll', function () { $('#peGrid').toggleClass('pe-show-all'); });
        $m.on('hidden.bs.modal', function () { if (xhr) xhr.abort(); if (anySaved()) ctx.reload(); });
    }

    function fields() { return ctx.meta.fields.filter(function (f) { return f.form && f.type !== 'password'; }); }
    function anySaved() { return rows.some(function (r) { return r.saved; }); }
    function isExcel() { return mode === 'excel'; }

    function open(m) {
        mode = m;
        pages = []; scan = null; rows = []; current = 0; zoom = 1; gridPage = 0; onlyIssues = false;
        $('#peOnly').prop('checked', false);
        $('#peTitle').text((isExcel() ? 'Upload Excel - ' : 'Enter from photo - ') + ctx.meta.title);
        $('#peBackLabel').text(isExcel() ? 'File' : 'Photos');
        $('#peLegendUnsure').text(isExcel() ? 'Check this value' : 'Check against the photo');
        $('#peRead').toggleClass('d-none', isExcel());
        renderThumbs();
        show(isExcel() ? 'upload' : 'capture');
        modal.show();
    }

    function show(step) {
        $('#peCapture').toggleClass('d-none', step !== 'capture');
        $('#peUpload').toggleClass('d-none', step !== 'upload');
        $('#peReading').toggleClass('d-none', step !== 'reading');
        $('#peReview').toggleClass('d-none', step !== 'review');
        $('#peFootCapture').toggleClass('d-none', step !== 'capture' && step !== 'upload');
        $('#peFootReading').toggleClass('d-none', step !== 'reading');
        $('#peFootReview').toggleClass('d-none', step !== 'review');
    }

    // ------------------------------------------------------------------ photo: capture
    function addFiles(list) {
        var files = Array.prototype.slice.call(list || []);
        var room = ctx.meta.photoMaxPages - pages.length;
        if (files.length > room) App.toast('Only ' + ctx.meta.photoMaxPages + ' photos can be read at a time; the extra ones were left out.', 'warn');
        files.slice(0, Math.max(0, room)).reduce(function (p, file) {
            return p.then(function () { return shrink(file).then(function (pg) { pages.push(pg); renderThumbs(); }); })
                    .catch(function () { App.toast(file.name + ' could not be opened. Use a JPEG or PNG photo.', 'error'); });
        }, Promise.resolve());
    }

    /** Resize to at most LONG_EDGE px on the long side and re-encode as JPEG. */
    function shrink(file) {
        return new Promise(function (resolve, reject) {
            var url = URL.createObjectURL(file), img = new Image();
            img.onload = function () {
                var s = Math.min(1, LONG_EDGE / Math.max(img.naturalWidth, img.naturalHeight));
                var cw = Math.round(img.naturalWidth * s), ch = Math.round(img.naturalHeight * s);
                var c = document.createElement('canvas');
                c.width = cw; c.height = ch;
                var g = c.getContext('2d');
                g.fillStyle = '#fff'; g.fillRect(0, 0, cw, ch);
                g.drawImage(img, 0, 0, cw, ch);
                URL.revokeObjectURL(url);
                var dataUrl = c.toDataURL('image/jpeg', QUALITY);
                resolve({ mediaType: 'image/jpeg', data: dataUrl.split(',')[1], preview: dataUrl, w: cw, h: ch });
            };
            img.onerror = function () { URL.revokeObjectURL(url); reject(); };
            img.src = url;
        });
    }

    function renderThumbs() {
        var html = pages.map(function (p, i) {
            return '<div class="pe-thumb"><img src="' + p.preview + '" alt="Page ' + (i + 1) + '"><span class="pe-thumb-n">' + (i + 1) + '</span>' +
                '<button type="button" class="pe-thumb-x" data-pe-remove="' + i + '" aria-label="Remove page ' + (i + 1) + '"><i class="bi bi-x-lg"></i></button></div>';
        }).join('');
        $('#peThumbs').html(html).toggleClass('d-none', !pages.length);
        $('#peRead').prop('disabled', !pages.length || !ctx.meta.photoReady)
            .html('<i class="bi bi-magic me-1"></i>Read ' + (pages.length > 1 ? pages.length + ' pages' : 'entries'));
    }

    // ------------------------------------------------------------------ photo: read
    function read() {
        if (!pages.length) return;
        show('reading');
        $('#peReadingText').text('Reading ' + (pages.length > 1 ? pages.length + ' pages' : 'the page') + '... this usually takes 15 to 60 seconds.');
        var body = { images: pages.map(function (p) { return { mediaType: p.mediaType, data: p.data }; }) };
        post('scan', body, 300000, 'capture', 'The photo could not be read.');
    }

    // ------------------------------------------------------------------ excel: upload, re-map
    function upload(file) {
        var name = file.name || 'upload.xlsx';
        if (/\.xls$/i.test(name)) { App.toast('This is an old .xls file. Open it in Excel and save it as an Excel Workbook (.xlsx), then upload that.', 'error'); return; }
        if (!/\.(xlsx|xlsm|csv)$/i.test(name)) { App.toast('Choose an Excel workbook (.xlsx) or a CSV file.', 'error'); return; }
        if (file.size > MAX_FILE_MB * 1024 * 1024) { App.toast('The file is larger than ' + MAX_FILE_MB + ' MB. Split it into smaller files.', 'error'); return; }
        var reader = new FileReader();
        reader.onload = function () {
            show('reading');
            $('#peReadingText').text('Reading ' + name + '...');
            post('import', { fileName: name, data: String(reader.result).split(',')[1] || '' }, 180000, 'upload', 'The file could not be read.');
        };
        reader.onerror = function () { App.toast(name + ' could not be opened.', 'error'); };
        reader.readAsDataURL(file);
    }

    function remap(ev, sheet) {
        if (!scan || anySaved()) return;
        var body = { importId: scan.scanId, sheet: sheet || scan.sheet };
        if (!sheet) {
            var map = {};
            $('.pe-col-map').each(function () { if ($(this).val()) map[$(this).data('col')] = $(this).val(); });
            body.mapping = map;
        }
        var wasOpen = $("#peColsPanel").prop("open");
        show('reading');
        $('#peReadingText').text('Reading the file again with the new columns...');
        post('importmap', body, 180000, 'review', 'The file could not be read again.', function () { $("#peColsPanel").prop("open", wasOpen); });
    }

    function post(action, body, timeout, backTo, failText, after) {
        xhr = $.ajax({
            url: 'Api.ashx?action=' + action + '&e=' + encodeURIComponent(ctx.entity),
            method: 'POST', dataType: 'json', contentType: 'application/json; charset=utf-8',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }, data: JSON.stringify(body), timeout: timeout
        }).done(function (r) {
            scan = r.data;
            rows = scan.entries.map(function (en) {
                return { values: en.values, uncertain: en.uncertain || [], readAs: en.readAs || {}, note: en.note || '', row: en.row, include: true };
            });
            current = 0; zoom = 1; gridPage = 0;
            renderReview();
            show('review');
            if (after) after();
        }).fail(function (x, status) {
            show(backTo);
            if (status === 'abort') return;
            if (x.status === 401) { w.location.href = 'Login.aspx'; return; }
            var r = x.responseJSON || {};
            App.toast(r.message || (status === 'timeout' ? 'This took too long. Try a smaller file or fewer pages.' : failText), 'error');
        }).always(function () { xhr = null; });
    }

    function blankRow() {
        var v = {};
        fields().forEach(function (f) { v[f.name] = f.type === 'bool' ? false : null; });
        return { values: v, uncertain: [], readAs: {}, note: '', include: true, added: true };
    }

    // ------------------------------------------------------------------ review
    function renderReview() {
        var toCheck = rows.reduce(function (n, r) { return n + r.uncertain.length; }, 0);
        var check = toCheck ? ' <span class="pe-key">' + toCheck + ' value' + (toCheck > 1 ? 's' : '') + ' to check</span> are highlighted.' : '';
        var sum;
        if (isExcel()) {
            var first = rows.length ? rows[0].row : 0, last = rows.length ? rows[rows.length - 1].row : 0;
            sum = '<b>' + App.num(rows.length) + '</b> ' + (rows.length === 1 ? 'entry' : 'entries') + ' read from ' +
                (scan.sheets.length > 1 ? 'sheet <b>' + esc(scan.sheet) + '</b> of ' : '') + '<b>' + esc(scan.fileName) + '</b>' +
                (rows.length ? ' (rows ' + first + (last !== first ? ' to ' + last : '') + ')' : '') + '.' + (check || ' Check the entries before saving.');
            $('#peEmpty').html('<i class="bi bi-exclamation-triangle me-1"></i>No entries were found. Check that the headings are in one row and the matching under <b>Columns</b> is right, or use the template.');
        } else {
            sum = '<b>' + rows.length + '</b> ' + (rows.length === 1 ? 'entry' : 'entries') + ' found on ' + pages.length + ' page' + (pages.length > 1 ? 's' : '') +
                ' in ' + scan.seconds + ' s.' + (check || ' Check each entry against the photo before saving.');
            $('#peEmpty').html('<i class="bi bi-exclamation-triangle me-1"></i>No entries were found on the photo. Go back and take a clearer photo, or add the entries with <b>Add a row</b>.');
        }
        $('#peSummary').html(sum);
        $('#peNotes').toggleClass('d-none', !scan.notes).html('<i class="bi bi-info-circle me-1"></i>' + esc(scan.notes || ''));
        $('#peEmpty').toggleClass('d-none', rows.length > 0);

        var missing = isExcel() ? (scan.missingRequired || []) : [];
        $('#peMissing').toggleClass('d-none', !missing.length)
            .html('<i class="bi bi-exclamation-triangle me-1"></i>No column was found for <b>' + missing.map(esc).join(', ') + '</b>. Pick the column under <b>Columns</b>, or fill it for every entry in the <b>All</b> row of the grid.');

        $('#pePhotoCol').toggleClass('d-none', isExcel());
        $('#peGridCol').toggleClass('col-lg-8', !isExcel());
        $('#peColsPanel').toggleClass('d-none', !isExcel());
        $('#peOnlyWrap').toggleClass('d-none', rows.length <= PAGE_SIZE && !isExcel());
        if (isExcel()) renderColumns(missing.length > 0 || rows.length === 0);
        else { renderPhoto(); $('#pePhotoPanel').prop('open', w.innerWidth >= 992); }
        $('#peGrid').removeClass('pe-show-all');
        renderGrid();
    }

    function renderPhoto() {
        var tabs = pages.length > 1 ? pages.map(function (p, i) {
            return '<button type="button" class="btn btn-sm ' + (i === current ? 'btn-primary' : 'btn-outline-secondary') + '" data-pe-page="' + i + '">Page ' + (i + 1) + '</button>';
        }).join('') : '';
        $('#pePageTabs').html(tabs);
        $('#pePhotoBox').html('<img id="pePhotoImg" src="' + pages[current].preview + '" alt="Photo of page ' + (current + 1) + '" style="width:' + (zoom * 100) + '%">');
    }

    function renderColumns(openPanel) {
        var fs = fields(), cols = scan.columns || [];
        var matched = cols.filter(function (c) { return c.field; }).length;
        $('#peColsSummary').html('Columns <span class="fw-normal text-body-secondary">- ' + matched + ' of ' + cols.length + ' matched' +
            (cols.length - matched ? ', ' + (cols.length - matched) + ' left out' : '') + '</span>');
        $('#peSheetWrap').toggleClass('d-none', scan.sheets.length < 2);
        $('#peSheet').html(scan.sheets.map(function (s) { return '<option' + (s === scan.sheet ? ' selected' : '') + '>' + esc(s) + '</option>'; }).join(''));
        var locked = anySaved();
        $('#peCols').html(cols.map(function (c) {
            var opts = '<option value="">- Leave out -</option>' + fs.map(function (f) {
                return '<option value="' + esc(f.name) + '"' + (c.field === f.name ? ' selected' : '') + '>' + esc(f.label) + (f.required ? ' *' : '') + '</option>';
            }).join('');
            return '<div class="pe-col' + (c.field ? '' : ' pe-col-off') + '">' +
                '<div class="pe-col-src"><span class="pe-col-letter">' + esc(c.letter) + '</span><span class="pe-col-head">' + (c.header ? esc(c.header) : '<i>no heading</i>') + '</span>' +
                (c.samples.length ? '<span class="pe-col-sample">' + c.samples.map(esc).join(' &middot; ') + '</span>' : '') + '</div>' +
                '<i class="bi bi-arrow-right pe-col-arrow" aria-hidden="true"></i>' +
                '<select class="form-select form-select-sm pe-col-map" data-col="' + c.index + '" aria-label="Field for column ' + esc(c.letter) + '"' + (locked ? ' disabled' : '') + '>' + opts + '</select></div>';
        }).join(''));
        $('#peSheet').prop('disabled', locked);
        $('#peColsPanel').prop('open', !!openPanel);
    }

    function control(f, r, i, setAll) {
        var v = setAll ? null : r.values[f.name];
        var cls = setAll ? 'form-control form-control-sm pe-setall' : 'form-control form-control-sm pe-in';
        var attrs = ' data-field="' + esc(f.name) + '"' + (setAll ? '' : ' data-row="' + i + '"') + (r && r.saved ? ' disabled' : '');
        var val = v === null || v === undefined ? '' : String(v);
        if (f.type === 'bool') {
            return '<input type="checkbox" class="form-check-input ' + (setAll ? 'pe-setall' : 'pe-in') + '"' + attrs + (!setAll && v ? ' checked' : '') + '>';
        }
        if (f.type === 'lookup' || f.options) {
            var opts = f.options ? f.options.map(function (o) { return { Id: o, Text: o }; }) : lookupItems(f, setAll ? null : r.values[f.dependsOn]);
            var html = '<select class="' + cls.replace('form-control', 'form-select') + '"' + attrs + '><option value="">' + (setAll ? '-' : '- Select -') + '</option>';
            opts.forEach(function (o) {
                html += '<option value="' + esc(o.Id) + '"' + (String(o.Id) === val ? ' selected' : '') + '>' + esc(o.Text) + '</option>';
            });
            return html + '</select>';
        }
        var type = { int: 'number', decimal: 'number', date: 'date', datetime: 'datetime-local', time: 'time' }[f.type] || 'text';
        var step = f.type === 'int' ? ' step="1"' : f.type === 'decimal' ? ' step="any"' : '';
        return '<input type="' + type + '" class="' + cls + '"' + attrs + step + ' value="' + esc(val) + '">';
    }

    function lookupItems(f, parentVal) {
        return (ctx.meta.lookups[f.lookup] || []).filter(function (o) {
            return !f.dependsOn || parentVal === null || parentVal === undefined || parentVal === '' || String(o.ParentId) === String(parentVal);
        });
    }

    function isMissing(f, r) {
        return f.required && !r.saved && f.type !== 'bool' && (r.values[f.name] === null || r.values[f.name] === '' || r.values[f.name] === undefined);
    }

    function needsCheck(r) {
        return !r.saved && (r.uncertain.length > 0 || !!r.errors || fields().some(function (f) { return isMissing(f, r); }));
    }

    function visibleIndexes() {
        var list = [];
        rows.forEach(function (r, i) { if (!onlyIssues || needsCheck(r)) list.push(i); });
        return list;
    }

    function lastPage() { return Math.max(0, Math.ceil(visibleIndexes().length / PAGE_SIZE) - 1); }

    function renderGrid() {
        var fs = fields();
        var vis = visibleIndexes();
        var pagesCount = Math.max(1, Math.ceil(vis.length / PAGE_SIZE));
        if (gridPage >= pagesCount) gridPage = pagesCount - 1;
        var slice = vis.slice(gridPage * PAGE_SIZE, gridPage * PAGE_SIZE + PAGE_SIZE);

        var head = '<tr><th class="pe-chk"><input type="checkbox" class="form-check-input" id="peAll" aria-label="Include all" checked></th><th class="pe-n">' + (isExcel() ? 'Row' : '#') + '</th>' +
            fs.map(function (f) { return '<th>' + esc(f.label) + (f.required ? '<span class="req">*</span>' : '') + '</th>'; }).join('') + '<th></th></tr>';
        var setAll = '<tr class="pe-setall-row"><td class="pe-chk"></td><td class="pe-n pe-setall-label" data-label="">All</td>' +
            fs.map(function (f) { return '<td data-label="' + esc(f.label) + ' (all rows)">' + control(f, null, -1, true) + '</td>'; }).join('') + '<td></td></tr>';
        var readLabel = isExcel() ? 'In file' : 'Read';
        var body = slice.map(function (i) {
            var r = rows[i];
            var cells = fs.map(function (f) {
                var unsure = r.uncertain.indexOf(f.name) >= 0;
                var missing = isMissing(f, r);
                var read = r.readAs[f.name] && (unsure || !isExcel()) ? '<div class="pe-read' + (unsure ? '' : ' pe-read-ok') + '">' + readLabel + ': "' + esc(r.readAs[f.name]) + '"</div>' : '';
                return '<td data-label="' + esc(f.label) + '" class="pe-t-' + f.type + (unsure ? ' pe-unsure' : '') + (missing ? ' pe-missing' : '') + '"' +
                    (unsure ? ' title="Check this value"' : '') + '>' + control(f, r, i, false) + read + '</td>';
            }).join('');
            var status = r.saved ? '<span class="st st-ok">Saved, no. ' + esc(r.savedId) + '</span>'
                : '<button type="button" class="btn btn-act danger" data-pe-del="' + i + '" title="Remove this entry" aria-label="Remove entry ' + (i + 1) + '"><i class="bi bi-trash3"></i></button>';
            var num = isExcel() && r.row ? r.row : (r.added && isExcel() ? 'new' : i + 1);
            var tr = '<tr class="pe-row' + (r.saved ? ' pe-saved' : '') + (r.errors ? ' pe-failed' : '') + '">' +
                '<td class="pe-chk"><input type="checkbox" class="form-check-input pe-include" data-row="' + i + '"' + (r.include && !r.saved ? ' checked' : '') + (r.saved ? ' disabled' : '') + ' aria-label="Include entry ' + (i + 1) + '"></td>' +
                '<td class="pe-n"' + (isExcel() && r.row ? ' title="Row ' + r.row + ' of the file"' : '') + '>' + (r.saved ? '<i class="bi bi-check-circle-fill text-success" title="Saved as record no. ' + esc(r.savedId) + '"></i>' : num) + '</td>' +
                cells + '<td class="pe-status">' + status + '</td></tr>';
            var msgs = [];
            if (r.note) msgs.push('<i class="bi bi-chat-left-text me-1"></i>' + esc(r.note));
            if (r.errors) msgs.push('<b>' + (isExcel() && r.row ? 'Row ' + r.row + ': ' : '') + esc(r.message || 'Not saved') + '</b>' + (r.errors.length ? ' ' + r.errors.map(esc).join(' ') : ''));
            if (msgs.length) tr += '<tr class="pe-msg' + (r.errors ? ' pe-msg-err' : '') + '"><td colspan="' + (fs.length + 3) + '">' + msgs.join('<br>') + '</td></tr>';
            return tr;
        }).join('');
        if (!slice.length && rows.length) body = '<tr><td colspan="' + (fs.length + 3) + '" class="text-center text-body-secondary py-4">No entries need checking.</td></tr>';
        $('#peGrid').html('<thead>' + head + '</thead><tbody>' + setAll + body + '</tbody>');
        renderPager(vis.length, pagesCount);
        updateFooter();
    }

    function renderPager(count, pagesCount) {
        var $p = $('#pePager');
        if (pagesCount <= 1) { $p.addClass('d-none').empty(); return; }
        var from = gridPage * PAGE_SIZE + 1, to = Math.min(count, from + PAGE_SIZE - 1);
        var btns = [];
        var add = function (pg, label, aria) {
            btns.push('<button type="button" class="btn btn-sm ' + (pg === gridPage ? 'btn-primary' : 'btn-outline-secondary') + '" data-pe-gp="' + pg + '"' +
                (aria ? ' aria-label="' + aria + '"' : '') + (pg < 0 || pg >= pagesCount ? ' disabled' : '') + '>' + label + '</button>');
        };
        add(gridPage - 1, '<i class="bi bi-chevron-left"></i>', 'Previous page');
        for (var p = 0; p < pagesCount; p++) {
            if (p === 0 || p === pagesCount - 1 || Math.abs(p - gridPage) <= 1) add(p, String(p + 1));
            else if (Math.abs(p - gridPage) === 2) btns.push('<span class="px-1 text-body-secondary">&hellip;</span>');
        }
        add(gridPage + 1, '<i class="bi bi-chevron-right"></i>', 'Next page');
        $p.removeClass('d-none').html('<span class="small text-body-secondary me-auto">Entries ' + App.num(from) + ' to ' + App.num(to) + ' of ' + App.num(count) + '</span>' + btns.join(''));
    }

    function updateFooter() {
        var n = rows.filter(function (r) { return r.include && !r.saved; }).length;
        var done = rows.length > 0 && rows.every(function (r) { return r.saved || !r.include; }) && anySaved();
        $('#peSave').prop('disabled', n === 0).html('<i class="bi bi-check2 me-1"></i>Save ' + App.num(n) + ' ' + (n === 1 ? 'entry' : 'entries'));
        $('#peSave').toggleClass('d-none', done);
        $('#peDone').toggleClass('d-none', !done);
        $('#peAddRow, #peBack').toggleClass('d-none', done);
    }

    function readValue(el, f) {
        if (f.type === 'bool') return el.checked;
        var v = $.trim($(el).val() || '');
        return v === '' ? null : v;
    }

    function fieldByName(name) { return fields().filter(function (f) { return f.name === name; })[0]; }

    function onCellChange(ev) {
        var $el = $(this), i = +$el.data('row'), f = fieldByName($el.data('field'));
        if (!f || isNaN(i)) return;
        rows[i].values[f.name] = readValue(this, f);
        if (ev.type === 'change') {
            rows[i].uncertain = rows[i].uncertain.filter(function (n) { return n !== f.name; });   // checked by the user
            $el.closest('td').removeClass('pe-unsure pe-missing').removeAttr('title');
            // a child dropdown (Row depends on Section) is rebuilt for the new parent
            var child = fields().filter(function (c) { return c.dependsOn === f.name; });
            if (child.length) renderGrid();
        }
    }

    function onSetAll() {
        var f = fieldByName($(this).data('field'));
        if (!f) return;
        var v = readValue(this, f);
        if (v === null && f.type !== 'bool') return;
        rows.forEach(function (r) {
            if (r.saved || !r.include) return;
            r.values[f.name] = v;
            r.uncertain = r.uncertain.filter(function (n) { return n !== f.name; });
        });
        renderGrid();
        App.toast(f.label + ' set for all included entries.');
    }

    // ------------------------------------------------------------------ save (in parts of SAVE_CHUNK rows)
    function save() {
        var list = [];
        rows.forEach(function (r, i) { if (r.include && !r.saved) list.push({ index: i, values: r.values }); });
        if (!list.length) return;
        var total = list.length, done = 0, saved = 0, bad = 0;
        var $b = $('#peSave').prop('disabled', true);
        $('#peAddRow, #peBack').prop('disabled', true);
        var progress = function () { $b.html('<span class="spinner-border spinner-border-sm me-1"></span>Saving' + (total > SAVE_CHUNK ? ' ' + App.num(done) + ' of ' + App.num(total) : '') + '...'); };

        var chunks = [];
        for (var k = 0; k < list.length; k += SAVE_CHUNK) chunks.push(list.slice(k, k + SAVE_CHUNK));
        progress();
        chunks.reduce(function (p, chunk) {
            return p.then(function () {
                return App.api('scansave', { e: ctx.entity }, { scanId: scan ? scan.scanId : 0, entries: chunk }).then(function (res) {
                    res.results.forEach(function (x) {
                        var r = rows[x.index];
                        if (!r) return;
                        if (x.ok) { r.saved = true; r.savedId = x.id; r.errors = null; r.uncertain = []; }
                        else { r.errors = x.errors || []; r.message = x.message; bad++; }
                    });
                    saved += res.saved; done += chunk.length;
                    progress();
                });
            });
        }, Promise.resolve()).then(function () {
            finishSave(saved, bad);
        }).catch(function (err) {
            finishSave(saved, bad);
            App.toast(err.message + (saved ? ' (' + saved + ' entries were saved before this.)' : ''), 'error');
        });
    }

    function finishSave(saved, bad) {
        $('#peAddRow, #peBack').prop('disabled', false);
        if (bad) { onlyIssues = true; $('#peOnly').prop('checked', true); $('#peOnlyWrap').removeClass('d-none'); gridPage = 0; }
        renderGrid();
        if (isExcel()) renderColumns(false);
        var savedAll = rows.filter(function (r) { return r.saved; }).length, left = rows.filter(function (r) { return r.include && !r.saved; }).length;
        $('#peSummary').html('<b>' + App.num(savedAll) + '</b> of ' + App.num(rows.length) + ' entries saved.' + (left ? ' <span class="pe-key">' + App.num(left) + ' still to fix</span> - see the red notes.' : ''));
        if (saved) ctx.reload();
        if (bad) App.toast(saved + ' saved. ' + bad + ' need' + (bad === 1 ? 's' : '') + ' fixing - see the red notes.', saved ? 'warn' : 'error');
        else if (saved) App.toast(App.num(saved) + ' ' + (saved === 1 ? 'entry' : 'entries') + ' saved.');
    }
})(window, jQuery);
