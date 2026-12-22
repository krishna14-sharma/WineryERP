/* Shared helpers: AJAX API client, formatting, badges, toasts, confirm dialog. */
(function (w, $) {
    'use strict';

    var App = w.App = w.App || {};
    var MONTHS = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];

    /** Calls Api.ashx. GET when body is undefined, otherwise POST JSON. Resolves with `data`. */
    App.api = function (action, params, body) {
        var qs = $.param($.extend({ action: action }, params || {}));
        var opts = {
            url: 'Api.ashx?' + qs,
            dataType: 'json',
            cache: false,
            method: body === undefined ? 'GET' : 'POST',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        };
        if (body !== undefined) {
            opts.contentType = 'application/json; charset=utf-8';
            opts.data = JSON.stringify(body);
        }
        return new Promise(function (resolve, reject) {
            $.ajax(opts)
                .done(function (r) { resolve(r && r.data); })
                .fail(function (xhr) {
                    var r = xhr.responseJSON || {};
                    if (xhr.status === 401) {
                        w.location.href = 'Login.aspx?ReturnUrl=' + encodeURIComponent(w.location.pathname + w.location.search);
                        return;
                    }
                    reject({
                        status: xhr.status,
                        message: r.message || (xhr.status === 0 ? 'Network error - check your connection.' : 'Request failed (' + xhr.status + ').'),
                        errors: r.errors || []
                    });
                });
        });
    };

    App.esc = function (s) {
        if (s === null || s === undefined) return '';
        return String(s).replace(/[&<>"']/g, function (c) {
            return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
        });
    };

    App.num = function (n, dec) {
        if (n === null || n === undefined || n === '') return '';
        var v = Number(n);
        if (isNaN(v)) return App.esc(n);
        var d = dec === undefined ? (Math.round(v) === v ? 0 : 2) : dec;
        return v.toLocaleString('en-IN', { minimumFractionDigits: d, maximumFractionDigits: d });
    };

    /** 'yyyy-MM-dd' (or with time) -> '24 Oct 2026' without timezone shifts. */
    App.date = function (s) {
        if (!s) return '';
        var m = /^(\d{4})-(\d{2})-(\d{2})/.exec(s);
        if (!m) return App.esc(s);
        return parseInt(m[3], 10) + ' ' + MONTHS[parseInt(m[2], 10) - 1] + ' ' + m[1];
    };

    App.dateTime = function (s) {
        if (!s) return '';
        var m = /^(\d{4}-\d{2}-\d{2})[T ](\d{2}:\d{2})/.exec(s);
        return m ? App.date(m[1]) + ', ' + m[2] : App.date(s);
    };

    App.today = function () {
        var d = new Date();
        return d.getFullYear() + '-' + pad(d.getMonth() + 1) + '-' + pad(d.getDate());
    };
    App.now = function () {
        var d = new Date();
        return App.today() + 'T' + pad(d.getHours()) + ':' + pad(d.getMinutes());
    };
    function pad(n) { return (n < 10 ? '0' : '') + n; }

    /** Colour a status word: green / amber / red / blue / grey. */
    App.badge = function (text) {
        if (text === null || text === undefined || text === '') return '';
        var t = String(text).toLowerCase(), cls = 'st-info';
        if (/^(ready|ok|pass|approved|present|completed|done|returned|available|filled|bottled|saved)/.test(t)) cls = 'st-ok';
        else if (/(above|fail|reject|absent|out of|repair|maintenance|retired|alarm|fault|expired|rh low|rh high|temp high|temp low)/.test(t)) cls = 'st-bad';
        else if (/(below|hold|pending|low|half|planned|in progress|allotted|leave|running|clarifying|reserved|watch|expiring|not logged|partly|reading)/.test(t)) cls = 'st-warn';
        else if (/(empty|closed|weekly off|cleaning|none|used up|no target)/.test(t)) cls = 'st-mute';
        return '<span class="st ' + cls + '">' + App.esc(text) + '</span>';
    };

    App.toast = function (message, type) {
        var icon = type === 'error' ? 'bi-x-circle-fill text-danger' : (type === 'warn' ? 'bi-exclamation-triangle-fill text-warning' : 'bi-check-circle-fill text-success');
        var $t = $('<div class="toast align-items-center" role="status" aria-live="polite" aria-atomic="true">' +
            '<div class="d-flex"><div class="toast-body"><i class="bi ' + icon + ' me-2"></i>' + App.esc(message) + '</div>' +
            '<button type="button" class="btn-close me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button></div></div>');
        $('#toasts').append($t);
        var t = new bootstrap.Toast($t[0], { delay: type === 'error' ? 6000 : 3000 });
        $t.on('hidden.bs.toast', function () { $t.remove(); });
        t.show();
    };

    /**
     * Promise-based confirm dialog.
     * opts: { title, message, okText, okClass, input: bool, inputLabel, inputRequired }
     * Resolves { ok: bool, value: string }.
     */
    App.confirm = function (opts) {
        opts = opts || {};
        return new Promise(function (resolve) {
            var id = 'cf' + Date.now();
            var $m = $('<div class="modal fade" tabindex="-1" aria-labelledby="' + id + 'T"><div class="modal-dialog modal-dialog-centered"><div class="modal-content">' +
                '<div class="modal-header"><h2 class="modal-title h5" id="' + id + 'T">' + App.esc(opts.title || 'Please confirm') + '</h2>' +
                '<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button></div>' +
                '<div class="modal-body"><p class="mb-0">' + (opts.message || '') + '</p>' +
                (opts.input ? '<label class="form-label mt-3" for="' + id + 'I">' + App.esc(opts.inputLabel || 'Remarks') + '</label>' +
                    '<textarea class="form-control" id="' + id + 'I" rows="3" maxlength="300"></textarea><div class="invalid-feedback">Please enter remarks.</div>' : '') +
                '</div><div class="modal-footer"><button type="button" class="btn btn-light" data-bs-dismiss="modal">Cancel</button>' +
                '<button type="button" class="btn ' + (opts.okClass || 'btn-primary') + '" data-ok>' + App.esc(opts.okText || 'OK') + '</button></div>' +
                '</div></div></div>');
            var result = { ok: false, value: '' };
            $('body').append($m);
            var modal = new bootstrap.Modal($m[0]);
            $m.on('click', '[data-ok]', function () {
                var v = opts.input ? $.trim($m.find('textarea').val()) : '';
                if (opts.input && opts.inputRequired && !v) { $m.find('textarea').addClass('is-invalid').trigger('focus'); return; }
                result = { ok: true, value: v };
                modal.hide();
            });
            $m.on('shown.bs.modal', function () { $m.find(opts.input ? 'textarea' : '[data-ok]').trigger('focus'); });
            $m.on('hidden.bs.modal', function () { $m.remove(); resolve(result); });
            modal.show();
        });
    };

    /** Shared approve / reject flow for dispatches. Resolves true when something changed. */
    App.approveDispatch = function (id, label, approve) {
        return App.confirm({
            title: approve ? 'Approve dispatch' : 'Reject dispatch',
            message: (approve ? 'Approve ' : 'Reject ') + '<b>' + App.esc(label) + '</b>?',
            okText: approve ? 'Approve' : 'Reject',
            okClass: approve ? 'btn-success' : 'btn-danger',
            input: true,
            inputLabel: approve ? 'Remarks (optional)' : 'Reason for rejection',
            inputRequired: !approve
        }).then(function (r) {
            if (!r.ok) return false;
            return App.api('approve', { e: 'Dispatches' }, { id: id, status: approve ? 'Approved' : 'Rejected', remarks: r.value })
                .then(function () { App.toast('Dispatch ' + (approve ? 'approved' : 'rejected') + '.'); return true; })
                .catch(function (err) { App.toast(err.message, 'error'); return false; });
        });
    };

    App.debounce = function (fn, ms) {
        var t;
        return function () {
            var args = arguments, ctx = this;
            clearTimeout(t);
            t = setTimeout(function () { fn.apply(ctx, args); }, ms);
        };
    };

    // Close the mobile sidebar after choosing a page.
    $(document).on('click', '#sidebar .nav-item-link', function () {
        var oc = bootstrap.Offcanvas.getInstance(document.getElementById('sidebar'));
        if (oc) oc.hide();
    });
})(window, jQuery);
