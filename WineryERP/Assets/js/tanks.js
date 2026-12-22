/* Tank Capacity page: illustrated vessels with live levels, filters, utilisation bars and history. */
(function ($) {
    'use strict';

    if (!document.getElementById('tanksPage')) return;
    var esc = App.esc, all = [], filter = { type: '', state: '', q: '' }, modal;

    $('#btnReload').on('click', load);
    $('#typeFilter').on('click', 'button', function () { seg(this); filter.type = $(this).data('type'); draw(); });
    $('#stateFilter').on('click', 'button', function () { seg(this); filter.state = $(this).data('state'); draw(); });
    $('#txtTankSearch').on('input', App.debounce(function () { filter.q = this.value.toLowerCase(); draw(); }, 200));
    $('#tankGrid').on('click keydown', '.tank-card', function (ev) {
        if (ev.type === 'keydown' && ev.key !== 'Enter' && ev.key !== ' ') return;
        ev.preventDefault();
        openVessel($(this).data('id'));
    });

    load();

    function seg(btn) { $(btn).addClass('active').siblings().removeClass('active'); }
    function used(v) { return Math.max(0, Number(v.CurrentLitres) || 0); }
    function isWhite(v) { return /white|sparkling/i.test(v.CurrentWineType || ''); }

    function load() {
        App.api('tanks').then(function (d) {
            all = d.vessels;
            summary();
            typeBars();
            draw();
        }).catch(function (err) {
            $('#tankGrid').html('<div class="alert alert-danger w-100"><i class="bi bi-exclamation-octagon me-2"></i>' + esc(err.message) + '</div>');
        });
    }

    function summary() {
        var cap = 0, use = 0, filled = 0;
        all.forEach(function (v) { cap += Number(v.CapacityLitres) || 0; use += used(v); if (used(v) > 0) filled++; });
        var pct = cap ? use * 100 / cap : 0;
        var card = function (label, value, sub, icon, tone) {
            return '<div class="col-6 col-lg-3"><div class="kpi"><div class="kpi-top"><span class="kpi-icon tone-' + tone + '"><i class="bi ' + icon + '"></i></span>' +
                '<span class="kpi-label">' + esc(label) + '</span></div><div class="kpi-value">' + value + '</div><div class="kpi-sub">' + sub + '</div></div></div>';
        };
        $('#tankSummary').html(
            card('Total capacity', App.num(cap) + '<small> L</small>', all.length + ' vessels', 'bi-database', 'wine') +
            card('Wine in vessels', App.num(use) + '<small> L</small>', App.num(pct, 1) + '% of capacity', 'bi-droplet-fill', 'wine') +
            card('Free capacity', App.num(cap - use) + '<small> L</small>', 'available to fill', 'bi-box', 'green') +
            card('Vessels in use', filled + '<small> / ' + all.length + '</small>', (all.length - filled) + ' empty', 'bi-grid-3x3-gap', 'amber'));
    }

    function typeBars() {
        var groups = [
            { name: 'Fermentation tanks', test: function (v) { return v.VesselType === 'Fermentation Tank'; } },
            { name: 'Storage tanks', test: function (v) { return v.VesselType === 'Storage Tank'; } },
            { name: 'Concrete vats', test: function (v) { return v.VesselType === 'Concrete Vat'; } },
            { name: 'Oak barrels', test: function (v) { return v.VesselType === 'Oak Barrel'; } }
        ];
        var html = '';
        groups.forEach(function (g) {
            var items = all.filter(g.test);
            if (!items.length) return;
            var cap = 0, red = 0, white = 0;
            items.forEach(function (v) { cap += Number(v.CapacityLitres) || 0; if (isWhite(v)) white += used(v); else red += used(v); });
            var rp = cap ? red * 100 / cap : 0, wp = cap ? white * 100 / cap : 0;
            html += '<div class="ubar"><div class="ubar-label"><span class="fw-semibold">' + esc(g.name) + '</span><span class="text-body-secondary">' + items.length + ' vessels</span></div>' +
                '<div class="ubar-track" role="img" aria-label="' + esc(g.name) + ': ' + Math.round(rp + wp) + '% used">' +
                '<span class="ubar-red" style="width:' + rp + '%"></span><span class="ubar-white" style="width:' + wp + '%"></span></div>' +
                '<div class="ubar-val"><b>' + App.num(red + white) + '</b> / ' + App.num(cap) + ' L <span class="text-body-secondary">(' + Math.round(rp + wp) + '%)</span></div></div>';
        });
        $('#typeBars').html(html);
    }

    function match(v) {
        if (filter.type === 'Storage' && v.VesselType !== 'Storage Tank' && v.VesselType !== 'Concrete Vat') return false;
        if (filter.type && filter.type !== 'Storage' && v.VesselType !== filter.type) return false;
        if (filter.state === 'filled' && !(used(v) > 0)) return false;
        if (filter.state === 'empty' && used(v) > 0) return false;
        if (filter.q) {
            var hay = [v.VesselCode, v.VesselType, v.CurrentBatch, v.CurrentVariety, v.Location, v.Material].join(' ').toLowerCase();
            if (hay.indexOf(filter.q) < 0) return false;
        }
        return true;
    }

    function draw() {
        var items = all.filter(match);
        if (!items.length) { $('#tankGrid').html('<div class="empty-state w-100"><i class="bi bi-funnel"></i><p class="mb-0">No vessels match this filter.</p></div>'); return; }
        $('#tankGrid').html(items.map(card).join(''));
    }

    function card(v) {
        var u = used(v), pct = Math.max(0, Math.min(100, Number(v.FillPct) || 0));
        var tone = pct >= 95 ? 'bad' : (pct >= 80 ? 'warn' : 'ok');
        return '<div class="tank-card" tabindex="0" role="button" data-id="' + v.VesselId + '" aria-label="' + esc(v.VesselCode) + ' details">' +
            '<div class="tank-card-head"><div><div class="tank-code">' + esc(v.VesselCode) + '</div><div class="tank-type">' + esc(v.VesselType) + '</div></div>' + App.badge(v.Status) + '</div>' +
            '<div class="tank-art">' + TankViz.svg(v, { size: 'lg' }) + '</div>' +
            '<div class="tank-stats">' +
            '<div><span>Current</span><b>' + App.num(u) + ' L</b></div>' +
            '<div><span>Capacity</span><b>' + App.num(v.CapacityLitres) + ' L</b></div>' +
            '<div><span>Free</span><b>' + App.num(Math.max(0, v.FreeLitres)) + ' L</b></div></div>' +
            '<div class="cap-bar cap-' + tone + '"><span style="width:' + pct + '%"></span></div>' +
            tempLine(v) +
            '<div class="tank-foot">' + (u > 0
                ? '<i class="bi bi-tag"></i> ' + esc(v.CurrentBatch || '-') + (v.CurrentVariety ? ' <span class="text-body-secondary">- ' + esc(v.CurrentVariety) + '</span>' : '')
                : '<span class="text-body-secondary"><i class="bi bi-dash-circle"></i> Empty - ready to fill</span>') + '</div>' +
            '</div>';
    }

    function tempLine(v) {
        if (v.TempStatus === undefined) return '';
        if (!v.TempStatus || v.TempStatus === 'Not logged')
            return '<div class="tank-temp"><span class="temp-chip"><i class="bi bi-thermometer"></i>No reading today</span>' + App.badge('Not logged') + '</div>';
        return '<div class="tank-temp"><span class="temp-chip"><i class="bi bi-thermometer-half"></i>' + App.num(v.ActualC, 1) + ' \u00b0C' +
            ' <span class="text-body-secondary">set ' + App.num(v.SetpointC, 1) + '</span></span>' + App.badge(v.TempStatus) + '</div>';
    }

    function tempTable(temps) {
        if (!temps) return '';
        var body = temps.length ? temps.map(function (t) {
            return '<tr><td class="nowrap">' + App.dateTime(t.LogDateTime) + '</td><td class="num">' + App.num(t.SetpointC, 1) + '</td><td class="num">' + App.num(t.ActualC, 1) +
                '</td><td class="num">' + (t.DeviationC > 0 ? '+' : '') + App.num(t.DeviationC, 1) + '</td><td>' + esc(t.ChillerStatus) + '</td><td>' + esc(t.JacketStatus) +
                '</td><td>' + App.badge(t.TempStatus) + '</td></tr>';
        }).join('') : '<tr><td colspan="7" class="text-center text-body-secondary py-4">No temperature readings recorded for this vessel.</td></tr>';
        return '<h3 class="h6 fw-semibold mt-4 mb-2">Temperature log (latest 14)</h3><div class="table-responsive"><table class="mini mini-bordered"><thead><tr>' +
            '<th>Date</th><th class="num">Set \u00b0C</th><th class="num">Actual \u00b0C</th><th class="num">Dev.</th><th>Chiller</th><th>Jacket</th><th>Status</th></tr></thead><tbody>' +
            body + '</tbody></table></div>';
    }

    function openVessel(id) {
        modal = modal || new bootstrap.Modal(document.getElementById('vesselModal'));
        $('#vesselTitle').text('Vessel');
        $('#vesselBody').html('<div class="empty-state"><span class="spinner-border"></span></div>');
        modal.show();
        App.api('vessel', { id: id }).then(function (d) {
            var v = d.vessel;
            $('#vesselTitle').html(esc(v.VesselCode) + ' <small class="text-body-secondary fw-normal fs-6 ms-1">' + esc(v.VesselType) + '</small>');
            var info = [
                ['Capacity', App.num(v.CapacityLitres) + ' L'], ['Current', App.num(used(v)) + ' L'], ['Free', App.num(Math.max(0, v.FreeLitres)) + ' L'],
                ['Fill level', App.num(v.FillPct, 1) + '%'], ['Batch', v.CurrentBatch || '-'], ['Variety', v.CurrentVariety || '-'],
                ['Material', v.Material || '-'], ['Location', v.Location || '-'], ['Installed', v.YearInstalled || '-']
            ];
            var rows = d.moves.length ? d.moves.map(function (m) {
                var neg = m.Litres < 0;
                return '<tr><td class="nowrap">' + App.dateTime(m.Date) + '</td><td>' + esc(m.Movement) + '</td><td>' + esc(m.Batch || '') + '</td><td>' + esc(m.Detail || '') + '</td>' +
                    '<td class="num ' + (neg ? 'text-danger' : 'text-success') + '">' + (neg ? '' : '+') + App.num(m.Litres) + '</td><td class="num fw-semibold">' + App.num(m.Balance) + '</td></tr>';
            }).join('') : '<tr><td colspan="6" class="text-center text-body-secondary py-4">No movements recorded for this vessel.</td></tr>';

            $('#vesselBody').html(
                '<div class="row g-4"><div class="col-12 col-md-4"><div class="tank-art tank-art-lg">' + TankViz.svg(v, { size: 'lg' }) + '</div>' +
                '<dl class="vessel-facts">' + info.map(function (i) { return '<div><dt>' + i[0] + '</dt><dd>' + esc(i[1]) + '</dd></div>'; }).join('') + '</dl></div>' +
                '<div class="col-12 col-md-8"><h3 class="h6 fw-semibold mb-2">Movement history</h3><div class="table-responsive"><table class="mini mini-bordered"><thead><tr>' +
                '<th>Date</th><th>Movement</th><th>Batch</th><th>Detail</th><th class="num">Litres</th><th class="num">Balance</th></tr></thead><tbody>' + rows + '</tbody></table></div>' +
                tempTable(d.temps) + '</div></div>');
        }).catch(function (err) {
            $('#vesselBody').html('<div class="alert alert-danger mb-0">' + esc(err.message) + '</div>');
        });
    }
})(jQuery);
