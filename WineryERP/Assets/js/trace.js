/* Batch traceability: one batch from vineyard row to dispatch. */
(function ($) {
    'use strict';

    if (!document.getElementById('tracePage')) return;
    var esc = App.esc;
    var FLOW = [['harvest', 'Harvest'], ['crush', 'Crush'], ['fill', 'Fermenter'], ['ferment', 'Ferment'], ['transfers', 'Press / Rack'],
        ['aging', 'Age'], ['samples', 'Sample'], ['lab', 'Lab'], ['bottling', 'Bottle'], ['excise', 'Excise'], ['dispatch', 'Dispatch']];

    var $ddl = $('#ddlBatch'), $out = $('#traceOut');

    App.api('lookup', { name: 'lk_Batches' }).then(function (rows) {
        $ddl.html('<option value="">- Choose a batch -</option>' + rows.map(function (r) {
            return '<option value="' + r.Id + '">' + esc(r.Text) + '</option>';
        }).join(''));
        var pre = new URLSearchParams(window.location.search).get('batch');
        if (pre) $ddl.val(pre).trigger('change');
    }).catch(function (err) { App.toast(err.message, 'error'); });

    $ddl.on('change', function () {
        var id = this.value;
        $('#btnPrint').prop('disabled', !id);
        if (!id) { $out.html('<div class="empty-state"><i class="bi bi-diagram-2"></i><p>Choose a batch to see its full history.</p></div>'); return; }
        history.replaceState(null, '', 'Trace.aspx?batch=' + id);
        $out.html('<div class="empty-state"><span class="spinner-border"></span></div>');
        App.api('trace', { batchId: id }).then(render).catch(function (err) {
            $out.html('<div class="alert alert-danger">' + esc(err.message) + '</div>');
        });
    });
    $('#btnPrint').on('click', function () { window.print(); });

    function label(key) {
        return key.replace(/_/g, ' ').replace(/([a-z])([A-Z])/g, '$1 $2').replace(/([A-Z])([A-Z][a-z])/g, '$1 $2');
    }

    function cell(key, v) {
        if (v === null || v === undefined || v === '') return '<span class="text-body-tertiary">-</span>';
        if (/(Status|Result)$/.test(key)) return App.badge(v);
        if (typeof v === 'number') return App.num(v);
        if (/^\d{4}-\d{2}-\d{2}( \d{2}:\d{2})?$/.test(v)) return v.length > 10 ? App.dateTime(v) : App.date(v);
        return esc(v);
    }

    function table(rows) {
        var keys = Object.keys(rows[0]);
        return '<div class="table-responsive"><table class="mini"><thead><tr>' +
            keys.map(function (k) { return '<th class="' + (typeof rows[0][k] === 'number' ? 'num' : '') + '">' + esc(label(k)) + '</th>'; }).join('') +
            '</tr></thead><tbody>' + rows.map(function (r) {
                return '<tr>' + keys.map(function (k) { return '<td class="' + (typeof r[k] === 'number' ? 'num' : '') + '">' + cell(k, r[k]) + '</td>'; }).join('') + '</tr>';
            }).join('') + '</tbody></table></div>';
    }

    function render(d) {
        var b = d.batch, has = {};
        d.sections.forEach(function (s) { has[s.key] = s.rows.length > 0; });

        var html = '<div class="card panel trace-head"><div class="panel-body">' +
            '<div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3"><h2 class="h4 mb-0">' + esc(b.BatchCode) + '</h2>' + App.badge(b.Status) + '</div>' +
            '<ul class="flow">' + FLOW.map(function (f) { return '<li class="' + (has[f[0]] ? 'on' : '') + '">' + (has[f[0]] ? '<i class="bi bi-check2"></i>' : '') + esc(f[1]) + '</li>'; }).join('') + '</ul>' +
            '<dl><div><dt>Variety</dt><dd>' + esc(b.Variety) + '</dd></div><div><dt>Wine type</dt><dd>' + esc(b.WineType) + '</dd></div>' +
            '<div><dt>Season</dt><dd>' + esc(b.SeasonYear) + '</dd></div><div><dt>Started</dt><dd>' + App.date(b.StartDate) + '</dd></div>' +
            '<div><dt>Now in</dt><dd>' + (d.inVessels.length ? d.inVessels.map(function (v) { return esc(v.VesselCode) + ' (' + App.num(v.CurrentLitres) + ' L)'; }).join(', ') : '-') + '</dd></div></dl>' +
            (b.Notes ? '<p class="small text-body-secondary mt-3 mb-0">' + esc(b.Notes) + '</p>' : '') +
            '</div></div>';

        d.sections.forEach(function (s) {
            html += '<div class="card panel trace-sec"><div class="panel-head"><h3 class="panel-title"><i class="bi ' + esc(s.icon) + '"></i> ' + esc(s.title) +
                ' <span class="count">(' + s.rows.length + ')</span></h3></div>' +
                (s.rows.length ? table(s.rows) : '<div class="empty-state sm"><p class="mb-0">No entries.</p></div>') + '</div>';
        });
        $out.html(html);
    }
})(jQuery);
