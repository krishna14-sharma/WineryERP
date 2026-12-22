/* Generic register page: grid + filters + paging + add/edit/delete/approve, all over AJAX. */
(function ($) {
    'use strict';

    var root = document.getElementById('managePage');
    if (!root) return;

    var entity = root.getAttribute('data-entity');
    var esc = App.esc;
    var state = { meta: null, page: 1, size: 25, sort: null, dir: 'desc', q: '', from: '', to: '', rows: [], total: 0 };
    var editingId = 0, viewOnly = false, modal = null, loadSeq = 0;

    var $head = $('#gridHead'), $body = $('#gridBody'), $form = $('#entityForm'), $errors = $('#formErrors');

    init();

    function init() {
        App.api('meta', { e: entity }).then(function (meta) {
            state.meta = meta;
            modal = new bootstrap.Modal(document.getElementById('formModal'));
            setupToolbar();
            buildHead();
            buildForm();
            load();
            if (window.PhotoEntryUI) PhotoEntryUI.init({ meta: meta, entity: entity, reload: load });
        }).catch(function (err) {
            $body.html('<tr class="empty-row"><td><i class="bi bi-exclamation-octagon text-danger me-2"></i>' + esc(err.message) + '</td></tr>');
        });
    }

    function gridFields() { return state.meta.fields.filter(function (f) { return f.grid; }); }
    function formFields() { return state.meta.fields.filter(function (f) { return f.form; }); }
    function isNum(f) { return (f.type === 'int' || f.type === 'decimal') && !f.options; }

    // ------------------------------------------------------------------ toolbar
    function setupToolbar() {
        var m = state.meta;
        if (m.canWrite) $('#btnAdd').removeClass('d-none').on('click', function () { openForm(0, false); });
        if (m.dateField) $('#dateRange').removeClass('d-none');

        $('#txtSearch').on('input', App.debounce(function () { state.q = this.value; state.page = 1; load(); }, 350));
        $('#dtFrom, #dtTo').on('change', function () { state.from = $('#dtFrom').val(); state.to = $('#dtTo').val(); state.page = 1; load(); });
        $('#ddlSize').on('change', function () { state.size = parseInt(this.value, 10); state.page = 1; load(); });
        $('#btnRefresh').on('click', function () { load(); });
        $('#btnExport').on('click', exportCsv);
        $('#btnSave').on('click', save);

        $head.on('click', 'th.sortable', function () {
            var name = $(this).data('name');
            if (state.sort === name) state.dir = state.dir === 'asc' ? 'desc' : 'asc';
            else { state.sort = name; state.dir = 'asc'; }
            buildHead();
            load();
        });
        $('#pager').on('click', 'a[data-page]', function (ev) {
            ev.preventDefault();
            var p = parseInt($(this).data('page'), 10);
            if (p && p !== state.page) { state.page = p; load(); }
        });
        $body.on('click', '[data-act]', function () {
            var id = parseInt($(this).closest('tr').data('id'), 10);
            var act = $(this).data('act');
            var row = state.rows.filter(function (r) { return r[state.meta.key] === id; })[0];
            if (act === 'edit') openForm(id, false);
            else if (act === 'view') openForm(id, true);
            else if (act === 'delete') remove(id, row);
            else if (act === 'approve' || act === 'reject') {
                App.approveDispatch(id, row ? row.DispatchNo : '#' + id, act === 'approve').then(function (changed) { if (changed) load(); });
            }
        });
    }

    // ------------------------------------------------------------------ grid
    function buildHead() {
        var html = '<tr>';
        gridFields().forEach(function (f) {
            var sorted = state.sort === f.name;
            var ind = sorted ? (state.dir === 'asc' ? 'bi-sort-up' : 'bi-sort-down') : 'bi-arrow-down-up';
            html += '<th class="sortable' + (sorted ? ' sorted' : '') + (isNum(f) ? ' num' : '') + '" data-name="' + esc(f.name) + '" scope="col">' +
                esc(f.label) + '<i class="bi ' + ind + ' sort-ind"></i></th>';
        });
        html += '<th scope="col" class="text-end"><span class="visually-hidden">Actions</span></th></tr>';
        $head.html(html);
    }

    function load() {
        var seq = ++loadSeq;
        var cols = gridFields().length + 1;
        $body.html('<tr class="empty-row"><td colspan="' + cols + '"><span class="spinner-border spinner-border-sm me-2"></span>Loading...</td></tr>');
        App.api('list', params(state.page, state.size)).then(function (res) {
            if (seq !== loadSeq) return;
            state.rows = res.rows; state.total = res.total;
            render();
        }).catch(function (err) {
            if (seq !== loadSeq) return;
            $body.html('<tr class="empty-row"><td colspan="' + cols + '"><i class="bi bi-exclamation-octagon text-danger me-2"></i>' + esc(err.message) + '</td></tr>');
        });
    }

    function params(page, size) {
        var p = { e: entity, page: page, size: size };
        if (state.q) p.q = state.q;
        if (state.from) p.from = state.from;
        if (state.to) p.to = state.to;
        if (state.sort) { p.sort = state.sort; p.dir = state.dir; }
        return p;
    }

    function cellText(f, row) {
        var v = row[f.name];
        if (f.type === 'lookup') return row[f.name + '__text'] || '';
        if (v === null || v === undefined || v === '') return '';
        if (f.type === 'bool') return v ? 'Yes' : 'No';
        if (f.type === 'date') return App.date(v);
        if (f.type === 'datetime') return App.dateTime(v);
        return String(v);
    }

    function cellHtml(f, row) {
        var v = row[f.name];
        if (f.badge) return App.badge(v);
        if (f.type === 'photo') {
            var n = Number(v) || 0, sid = row[state.meta.key];
            if (!n) return '<span class="text-body-tertiary">Not kept</span>';
            if (row.Source === 'Excel')
                return '<a href="PhotoView.ashx?id=' + encodeURIComponent(sid) + '&page=1" title="Download the uploaded file"><i class="bi bi-file-earmark-spreadsheet"></i> ' + esc(row.FileName || 'File') + '</a>';
            var links = [];
            for (var p = 1; p <= n; p++) links.push('<a href="PhotoView.ashx?id=' + encodeURIComponent(sid) + '&page=' + p + '" target="_blank" rel="noopener" title="Open photo page ' + p + '"><i class="bi bi-image"></i>' + (n > 1 ? ' ' + p : '') + '</a>');
            return '<span class="pe-photo-links">' + links.join(' ') + '</span>';
        }
        if (f.type === 'bool') return v ? '<i class="bi bi-check-circle-fill text-success" aria-label="Yes"></i>' : '<i class="bi bi-dash-circle text-body-tertiary" aria-label="No"></i>';
        if (isNum(f)) return /(Year|Vintage)$/.test(f.name) ? esc(v) : App.num(v);
        var t = cellText(f, row);
        if (f.type === 'textarea' && t.length > 80) t = t.substring(0, 80) + '...';
        return esc(t);
    }

    function render() {
        var m = state.meta, fields = gridFields();
        if (!state.rows.length) {
            $body.html('<tr class="empty-row"><td colspan="' + (fields.length + 1) + '"><i class="bi bi-inbox me-2"></i>No records found' +
                (state.q || state.from || state.to ? ' for this filter.' : '.') + '</td></tr>');
        } else {
            var html = state.rows.map(function (row) {
                var id = row[m.key];
                var tds = fields.map(function (f) {
                    var cls = isNum(f) ? 'num' : (f.type === 'textarea' ? 'wrap' : (f.type === 'date' || f.type === 'datetime' || f.type === 'time' ? 'nowrap' : ''));
                    return '<td class="' + cls + '" data-label="' + esc(f.label) + '">' + cellHtml(f, row) + '</td>';
                }).join('');
                return '<tr data-id="' + id + '">' + tds + '<td class="actions">' + actions(row) + '</td></tr>';
            }).join('');
            $body.html(html);
        }
        renderPager();
    }

    function actions(row) {
        var m = state.meta, out = '';
        var pending = !m.approval || row.ApprovalStatus === 'Pending';
        if (m.canApprove && row.ApprovalStatus === 'Pending') {
            out += btn('approve', 'bi-check2-circle', 'Approve', 'ok') + btn('reject', 'bi-x-circle', 'Reject', 'danger');
        }
        if (m.canWrite && pending) out += btn('edit', 'bi-pencil', 'Edit');
        else if (!m.readOnly) out += btn('view', 'bi-eye', 'View');
        if (m.canDelete) out += btn('delete', 'bi-trash3', 'Delete', 'danger');
        return out;
    }

    function btn(act, icon, title, cls) {
        return '<button type="button" class="btn btn-act ' + (cls || '') + '" data-act="' + act + '" title="' + title + '" aria-label="' + title + '"><i class="bi ' + icon + '"></i></button>';
    }

    function renderPager() {
        var pages = Math.max(1, Math.ceil(state.total / state.size));
        var from = state.total ? (state.page - 1) * state.size + 1 : 0;
        var to = Math.min(state.total, state.page * state.size);
        $('#gridInfo').text(state.total ? ('Showing ' + from + '-' + to + ' of ' + state.total.toLocaleString('en-IN')) : '');

        if (pages <= 1) { $('#pager').empty(); return; }
        var start = Math.max(1, state.page - 2), end = Math.min(pages, start + 4);
        start = Math.max(1, end - 4);
        var li = function (p, label, disabled, active) {
            return '<li class="page-item' + (disabled ? ' disabled' : '') + (active ? ' active' : '') + '">' +
                '<a class="page-link" href="#" data-page="' + p + '">' + label + '</a></li>';
        };
        var html = li(state.page - 1, '<i class="bi bi-chevron-left"></i>', state.page === 1, false);
        for (var p = start; p <= end; p++) html += li(p, p, false, p === state.page);
        html += li(state.page + 1, '<i class="bi bi-chevron-right"></i>', state.page === pages, false);
        $('#pager').html(html);
    }

    // ------------------------------------------------------------------ form
    function buildForm() {
        $form.empty();
        formFields().forEach(function (f) {
            var id = 'fld_' + f.name;
            var col = f.type === 'textarea' ? 12 : (f.col || 4);
            var $col = $('<div class="col-12 col-sm-6 col-md-' + col + '"></div>');
            if (col === 12) $col.attr('class', 'col-12');
            $col.attr('id', 'col_' + f.name);
            var req = f.required ? '<span class="req" aria-hidden="true">*</span>' : '';

            if (f.type === 'bool') {
                $col.append('<div class="form-check form-switch mt-sm-4 pt-sm-2"><input class="form-check-input" type="checkbox" role="switch" id="' + id +
                    '" name="' + esc(f.name) + '"><label class="form-check-label" for="' + id + '">' + esc(f.label) + '</label></div>');
                $form.append($col);
                return;
            }

            $col.append('<label class="form-label" for="' + id + '">' + esc(f.label) + req + '</label>');
            var $in;
            if (f.type === 'lookup' || f.options) {
                $in = $('<select class="form-select"></select>');
                if (f.options) {
                    $in.append('<option value="">' + (f.required ? '- Select -' : '- None -') + '</option>');
                    f.options.forEach(function (o) { $in.append($('<option></option>').val(o).text(o)); });
                }
            } else if (f.type === 'textarea') {
                $in = $('<textarea class="form-control" rows="3"></textarea>');
            } else {
                var type = { int: 'number', decimal: 'number', date: 'date', datetime: 'datetime-local', time: 'time', password: 'password' }[f.type] || 'text';
                $in = $('<input class="form-control">').attr('type', type);
                if (f.type === 'int') $in.attr({ step: 1, inputmode: 'numeric' });
                if (f.type === 'decimal') $in.attr({ step: 'any', inputmode: 'decimal' });
                if (f.type === 'password') $in.attr('autocomplete', 'new-password');
                if (f.min !== null && f.min !== undefined && (f.type === 'int' || f.type === 'decimal')) $in.attr('min', f.min);
                if (f.max !== null && f.max !== undefined && (f.type === 'int' || f.type === 'decimal')) $in.attr('max', f.max);
            }
            $in.attr({ id: id, name: f.name });
            if (f.required) $in.attr('required', 'required');
            $col.append($in);
            if (f.hint) $col.append('<div class="form-text" id="' + id + '_hint">' + esc(f.hint) + '</div>');
            $col.append('<div class="invalid-feedback">' + esc(f.label) + ' is required.</div>');
            $form.append($col);

            if (f.type === 'lookup') fillLookup(f, null);
        });

        // Cascading dropdowns, e.g. Row depends on Section.
        formFields().forEach(function (child) {
            if (!child.dependsOn) return;
            $('#fld_' + child.dependsOn).on('change', function () { fillLookup(child, this.value); });
        });

        // Conditional fields, e.g. Tank / Barrel only when Source is Tank or Barrel.
        var controls = {};
        formFields().forEach(function (f) { if (f.showWhen) controls[f.showWhen.field] = true; });
        Object.keys(controls).forEach(function (name) { $('#fld_' + name).on('change', applyVisibility); });
    }

    function isShown(f) {
        if (!f.showWhen) return true;
        var cur = $('#fld_' + f.showWhen.field).val();
        return (f.showWhen.values || []).indexOf(cur) >= 0;
    }

    function applyVisibility() {
        formFields().forEach(function (f) {
            if (f.showWhen) $('#col_' + f.name).toggleClass('d-none', !isShown(f));
        });
    }

    function fillLookup(f, parentVal) {
        var $sel = $('#fld_' + f.name), keep = $sel.val();
        var items = (state.meta.lookups[f.lookup] || []).filter(function (o) {
            return !f.dependsOn || !parentVal || String(o.ParentId) === String(parentVal);
        });
        var html = '<option value="">' + (f.required ? '- Select -' : '- None -') + '</option>';
        items.forEach(function (o) { html += '<option value="' + o.Id + '">' + esc(o.Text) + '</option>'; });
        $sel.html(html);
        if (keep && $sel.find('option[value="' + keep + '"]').length) $sel.val(keep);
    }

    function defaultValue(f) {
        if (!f.def) return '';
        if (f.def === 'today') return App.today();
        if (f.def === 'now') return App.now();
        if (f.def === 'year') return String(new Date().getFullYear());
        return f.def;
    }

    function setValues(obj) {
        formFields().forEach(function (f) {
            var $el = $('#fld_' + f.name);
            var v = obj ? obj[f.name] : defaultValue(f);
            if (f.dependsOn) fillLookup(f, $('#fld_' + f.dependsOn).val());
            if (f.type === 'bool') { $el.prop('checked', obj ? !!v : f.def === 'true'); return; }
            if (f.type === 'password') { $el.val(''); return; }
            $el.val(v === null || v === undefined ? '' : String(v));
        });
        applyVisibility();
        var pw = formFields().filter(function (f) { return f.type === 'password'; })[0];
        if (pw) {
            $('#fld_' + pw.name).prop('required', !obj);
            $('#fld_' + pw.name + '_hint').text(obj ? 'Leave blank to keep the current password.' : 'Minimum 8 characters.');
        }
    }

    function openForm(id, readonlyMode) {
        var m = state.meta;
        editingId = id; viewOnly = readonlyMode;
        clearErrors();
        $form.find('input, select, textarea').prop('disabled', false);
        $('#formTitle').html(esc(readonlyMode ? 'View record' : (id ? 'Edit record' : 'New record')) +
            ' <small class="text-body-secondary fw-normal fs-6 d-block d-sm-inline ms-sm-1">' + esc(m.title) + '</small>');
        $('#btnSave').toggleClass('d-none', readonlyMode).prop('disabled', false);

        if (!id) { setValues(null); modal.show(); focusFirst(); return; }

        $form.addClass('opacity-50');
        modal.show();
        App.api('get', { e: entity, id: id }).then(function (row) {
            setValues(row);
            if (readonlyMode) $form.find('input, select, textarea').prop('disabled', true);
            if (m.approval && row.ApprovalStatus && row.ApprovalStatus !== 'Pending') {
                showErrors('This dispatch was ' + row.ApprovalStatus.toLowerCase() + ' by ' + (row.ApprovedBy || '-') +
                    (row.ApprovedAt ? ' on ' + App.dateTime(row.ApprovedAt) : '') + (row.ApprovalRemarks ? ': ' + row.ApprovalRemarks : '') + '.', [], 'info');
            }
            focusFirst();
        }).catch(function (err) {
            showErrors(err.message, err.errors);
        }).then(function () { $form.removeClass('opacity-50'); });
    }

    function focusFirst() {
        setTimeout(function () { $form.find('input:enabled, select:enabled, textarea:enabled').first().trigger('focus'); }, 350);
    }

    function collect() {
        var data = {};
        data[state.meta.key] = editingId || 0;
        formFields().forEach(function (f) {
            var $el = $('#fld_' + f.name);
            if (!isShown(f)) { data[f.name] = f.type === 'bool' ? false : null; return; }
            if (f.type === 'bool') data[f.name] = $el.is(':checked');
            else { var v = $.trim($el.val() || ''); data[f.name] = v === '' ? null : v; }
        });
        return data;
    }

    function validateClient() {
        var ok = true;
        $form.find('.is-invalid').removeClass('is-invalid');
        $form.find('input, select, textarea').each(function () {
            if ($(this).closest('.d-none').length) return;
            if (this.checkValidity && !this.checkValidity()) {
                $(this).addClass('is-invalid');
                $(this).siblings('.invalid-feedback').text(this.validationMessage || 'Invalid value.');
                ok = false;
            }
        });
        return ok;
    }

    function save() {
        if (viewOnly) return;
        clearErrors();
        if (!validateClient()) { showErrors('Please complete the highlighted fields.', []); return; }
        var $b = $('#btnSave').prop('disabled', true).html('<span class="spinner-border spinner-border-sm me-1"></span>Saving...');
        App.api('save', { e: entity }, collect()).then(function (res) {
            modal.hide();
            App.toast(res.created ? 'Record added.' : 'Changes saved.');
            if (res.created) { state.page = 1; }
            load();
        }).catch(function (err) {
            showErrors(err.message, err.errors);
        }).then(function () {
            $b.prop('disabled', false).html('<i class="bi bi-check2 me-1"></i>Save');
        });
    }

    function remove(id, row) {
        var label = row ? (row[gridFields()[0].name + '__text'] || cellText(gridFields()[0], row)) : '#' + id;
        App.confirm({
            title: 'Delete record',
            message: 'Delete <b>' + esc(label) + '</b> from ' + esc(state.meta.title) + '? This cannot be undone.',
            okText: 'Delete', okClass: 'btn-danger'
        }).then(function (r) {
            if (!r.ok) return;
            App.api('delete', { e: entity, id: id }, {}).then(function () {
                App.toast('Record deleted.');
                if (state.rows.length === 1 && state.page > 1) state.page--;
                load();
            }).catch(function (err) {
                App.toast(err.message + (err.errors && err.errors.length ? ' ' + err.errors.join(' ') : ''), 'error');
            });
        });
    }

    function clearErrors() {
        $errors.addClass('d-none').removeClass('alert-info').addClass('alert-danger').empty();
        $form.find('.is-invalid').removeClass('is-invalid');
    }

    function showErrors(message, list, kind) {
        var html = '<div class="fw-semibold">' + esc(message) + '</div>';
        if (list && list.length) html += '<ul class="mb-0 mt-1 ps-3">' + list.map(function (e) { return '<li>' + esc(e) + '</li>'; }).join('') + '</ul>';
        $errors.toggleClass('alert-info', kind === 'info').toggleClass('alert-danger', kind !== 'info').html(html).removeClass('d-none');
        $errors[0].scrollIntoView({ block: 'nearest' });
    }

    // ------------------------------------------------------------------ export
    function exportCsv() {
        var $b = $('#btnExport').prop('disabled', true);
        App.api('list', params(1, 5000)).then(function (res) {
            var fields = gridFields();
            var q = function (s) { s = s === null || s === undefined ? '' : String(s); return /[",\n\r]/.test(s) ? '"' + s.replace(/"/g, '""') + '"' : s; };
            var lines = [fields.map(function (f) { return q(f.label); }).join(',')];
            res.rows.forEach(function (row) {
                lines.push(fields.map(function (f) {
                    var v = row[f.name];
                    if (f.type === 'lookup') return q(row[f.name + '__text']);
                    if (f.type === 'bool') return v ? 'Yes' : 'No';
                    return q(v);
                }).join(','));
            });
            var blob = new Blob(['\ufeff' + lines.join('\r\n')], { type: 'text/csv;charset=utf-8' });
            var a = document.createElement('a');
            a.href = URL.createObjectURL(blob);
            a.download = entity + '_' + App.today() + '.csv';
            document.body.appendChild(a); a.click(); a.remove();
            setTimeout(function () { URL.revokeObjectURL(a.href); }, 1000);
            if (res.total > res.rows.length) App.toast('Exported the first ' + res.rows.length + ' of ' + res.total + ' rows. Narrow the filter for the rest.', 'warn');
        }).catch(function (err) {
            App.toast(err.message, 'error');
        }).then(function () { $b.prop('disabled', false); });
    }
})(jQuery);
