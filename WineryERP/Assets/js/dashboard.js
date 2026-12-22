/* Dashboard: KPIs, live vessels, harvest charts, Brix, bottling line, approvals. */
(function ($) {
    'use strict';

    if (!document.getElementById('dashboardPage')) return;
    var esc = App.esc, charts = {};
    var WINE = ['#6b1d38', '#a8335a', '#c49a3a', '#4d6b2f', '#8a6f5c', '#d97a8f', '#7a8f4d', '#3a1020'];

    $('#btnReload').on('click', load);
    $(document).on('click', '#pending [data-approve]', function () {
        var $b = $(this);
        App.approveDispatch($b.data('id'), $b.data('label'), $b.data('approve') === 1).then(function (changed) { if (changed) load(); });
    });

    load();

    function load() {
        App.api('dashboard').then(render).catch(function (err) {
            $('#kpis').html('<div class="col-12"><div class="alert alert-danger mb-0"><i class="bi bi-exclamation-octagon me-2"></i>' + esc(err.message) + '</div></div>');
        });
    }

    function render(d) {
        $('#seasonLabel').text(d.season);
        renderKpis(d.kpi, d.season);
        renderVessels(d.vessels);
        renderPending(d.pending, d.canApprove);
        renderBrix(d.brix);
        renderBottling(d.bottling);
        renderFinished(d.finished);
        renderCellar(d.cellar);
        renderLowStock(d.lowStock);
        renderCharts(d);
        renderMonitoring(d.monitoring, d.energy);
    }

    // ---------- temperature, climate, lab reagents, energy ----------
    function mstat(label, value, tone, href) {
        return '<a class="mstat tone-' + tone + '" href="' + href + '"><span class="mstat-v">' + value + '</span><span class="mstat-l">' + esc(label) + '</span></a>';
    }

    function renderMonitoring(m, e) {
        if (!m) return;
        $('#monitorRow').removeClass('d-none');
        var s = m.summary;
        var html = '<div class="mstats">' +
            mstat('Vessels logged', s.VesselsLogged + '<small>/' + s.Vessels + '</small>', s.VesselsLogged < s.Vessels ? 'amber' : 'green', 'Manage.aspx?e=TankTempToday') +
            mstat('Alarms / faults', s.VesselAlarms, s.VesselAlarms > 0 ? 'bad' : 'green', 'Manage.aspx?e=TankTempToday') +
            mstat('Watch', s.VesselWatch, s.VesselWatch > 0 ? 'amber' : 'green', 'Manage.aspx?e=TankTempToday') +
            mstat('Areas logged', s.AreasLogged + '<small>/' + s.Areas + '</small>', s.AreasLogged < s.Areas ? 'amber' : 'green', 'Manage.aspx?e=ClimateToday') +
            '</div>';

        if (m.climate.length) {
            html += '<table class="mini mini-tight mt-3"><thead><tr><th>Area</th><th class="num">Temp</th><th class="num">RH</th><th>Target</th><th>Status</th></tr></thead><tbody>' +
                m.climate.map(function (c) {
                    var logged = c.TodayStatus !== 'Not logged';
                    return '<tr' + (c.RHTarget ? ' class="row-target"' : '') + '><td>' + esc(c.AreaName) + '</td>' +
                        '<td class="num">' + (logged ? App.num(c.TemperatureC, 1) + ' \u00b0C' : '-') + '</td>' +
                        '<td class="num">' + (logged ? App.num(c.HumidityPct, 0) + ' %' : '-') + '</td>' +
                        '<td class="small text-body-secondary">' + esc([c.TempTarget, c.RHTarget ? c.RHTarget + ' RH' : null].filter(Boolean).join(', ') || '-') + '</td>' +
                        '<td>' + App.badge(c.TodayStatus) + '</td></tr>';
                }).join('') + '</tbody></table>';
        }

        if (m.tempIssues.length) {
            html += '<div class="mini-head mt-3">Vessels needing attention</div><div class="issue-list">' +
                m.tempIssues.map(function (t) {
                    var detail = t.TodayStatus === 'Not logged' ? 'No reading yet today'
                        : App.num(t.ActualC, 1) + ' \u00b0C, set ' + App.num(t.SetpointC, 1) + ' (' + (t.DeviationC > 0 ? '+' : '') + App.num(t.DeviationC, 1) + ')' +
                          (t.TodayStatus === 'Equipment Fault' ? ' - chiller ' + esc(t.ChillerStatus) + ', jacket ' + esc(t.JacketStatus) : '');
                    return '<div class="issue"><b>' + esc(t.VesselCode) + '</b><span class="grow">' + detail + '</span>' + App.badge(t.TodayStatus) + '</div>';
                }).join('') + '</div>';
        } else {
            html += '<p class="small text-success mt-3 mb-0"><i class="bi bi-check-circle me-1"></i>Every vessel is logged and within 1 \u00b0C of its setpoint.</p>';
        }
        $('#monitorTemp').html(html);

        // Lab reagents
        var lab = '<div class="mstats p-3 pb-0">' +
            mstat('Expired lots', s.ReagentsExpired, s.ReagentsExpired > 0 ? 'bad' : 'green', 'Manage.aspx?e=ReagentStock') +
            mstat('Expiring in 30 days', s.ReagentsExpiring, s.ReagentsExpiring > 0 ? 'amber' : 'green', 'Manage.aspx?e=ReagentStock') +
            mstat('Samples not tested', s.SamplesAwaiting, s.SamplesAwaiting > 0 ? 'amber' : 'green', 'Manage.aspx?e=Samples') +
            '</div>';
        lab += m.reagents.length ? '<div class="mt-2">' + m.reagents.map(function (r) {
            var days = r.DaysToExpiry < 0 ? 'expired ' + App.date(r.EffectiveExpiry) : 'use by ' + App.date(r.EffectiveExpiry) + ' (' + r.DaysToExpiry + ' d)';
            return '<div class="list-item"><div class="grow"><div class="t">' + esc(r.ReagentName) + '</div><div class="s">Lot ' + esc(r.LotNo) + ' - ' + days +
                ' - ' + App.num(r.Balance) + ' ' + esc(r.Unit) + ' left</div></div>' + App.badge(r.ExpiryStatus) + '</div>';
        }).join('') + '</div>' : '<div class="empty-state sm"><i class="bi bi-check2-circle"></i><p class="mb-0">No lots expired or expiring.</p></div>';
        $('#monitorLab').html(lab);

        // Energy
        var rows = (e && e.month) || [];
        if (!rows.length) { $('#monitorEnergy').html('<div class="empty-state sm"><i class="bi bi-lightning"></i><p class="mb-0">No readings this month yet.</p></div>'); return; }
        var main = rows.filter(function (r) { return r.SourceType === 'Grid - main meter'; }).reduce(function (a, r) { return a + (Number(r.UnitsKwh) || 0); }, 0);
        var last = ((e && e.lastMonth) || []).filter(function (r) { return r.SourceType === 'Grid - main meter'; })[0];
        var en = '<table class="mini mini-tight"><thead><tr><th>Source</th><th class="num">kWh</th><th class="share-col"></th></tr></thead><tbody>';
        rows.forEach(function (r) {
            var kwh = Number(r.UnitsKwh) || 0;
            var grid = r.SourceType.indexOf('Grid - sub') === 0 || r.SourceType.indexOf('Calculated') === 0;
            var pct = grid && main > 0 ? Math.max(0, Math.min(100, kwh * 100 / main)) : null;
            var name = esc(r.Source.replace(/^[A-Z0-9-]+ - /, ''));
            var extra = r.SourceType === 'DG set' ? '<div class="s">' + App.num(r.RunHours, 1) + ' h run, ' + App.num(r.DieselL, 0) + ' L diesel</div>' : '';
            var cls = r.SourceType === 'Grid - main meter' ? ' class="row-main"' : '';
            en += '<tr' + cls + '><td><div>' + name + '</div>' + extra + '</td><td class="num">' + App.num(kwh, 0) + '</td><td class="share-col">' +
                (pct === null ? '' : '<div class="share"><span style="width:' + pct + '%"></span></div><span class="share-v">' + Math.round(pct) + '%</span>') + '</td></tr>';
        });
        en += '</tbody></table>';
        if (last) en += '<p class="small text-body-secondary px-3 py-2 mb-0">Main meter last month: ' + App.num(last.UnitsKwh, 0) + ' kWh. % = share of the main meter.</p>';
        $('#monitorEnergy').html(en);
    }

    function kpi(label, value, sub, icon, href, tone, alert) {
        return '<div class="col"><a class="kpi' + (alert ? ' alert-kpi' : '') + '" href="' + href + '">' +
            '<div class="kpi-top"><span class="kpi-icon tone-' + tone + '"><i class="bi ' + icon + '"></i></span><span class="kpi-label">' + esc(label) + '</span></div>' +
            '<div class="kpi-value">' + value + '</div><div class="kpi-sub">' + sub + '</div></a></div>';
    }

    function renderKpis(k, season) {
        var yieldLt = k.HarvestKg ? Math.round(k.JuiceLitres * 1000 / k.HarvestKg) : 0;
        $('#kpis').html(
            kpi('Grapes harvested', App.num(k.HarvestKg / 1000, 2) + '<small> t</small>', App.num(k.HarvestKg) + ' kg in ' + season, 'bi-basket', 'Manage.aspx?e=Harvests', 'green') +
            kpi('Juice extracted', App.num(k.JuiceLitres) + '<small> L</small>', yieldLt + ' L per ton', 'bi-funnel', 'Manage.aspx?e=CrushPress', 'amber') +
            kpi('Wine in cellar', App.num(k.WineInVessels) + '<small> L</small>', k.EmptyVessels + ' of ' + k.TotalVessels + ' vessels empty', 'bi-bucket-fill', 'Tanks.aspx', 'wine') +
            kpi('Bottles in stock', App.num(k.BottlesAvailable), 'available in cellar room', 'bi-boxes', 'Manage.aspx?e=FinishedStock', 'blue') +
            kpi('Awaiting approval', App.num(k.PendingApprovals), 'dispatches pending', 'bi-send-check', 'Manage.aspx?e=Dispatches', 'wine', k.PendingApprovals > 0) +
            kpi('Staff present', App.num(k.PresentToday) + '<small> / ' + k.ActiveStaff + '</small>',
                k.LowStock ? '<span class="text-danger">' + k.LowStock + ' store items low</span>' : 'store stock OK', 'bi-person-check', 'Manage.aspx?e=Attendance', 'slate', false)
        );
    }

    function renderVessels(list) {
        if (!list.length) { $('#vessels').html(empty('bi-database', 'No vessels set up yet.')); return; }
        var groups = [
            { name: 'Fermentation tanks', test: function (v) { return v.VesselType === 'Fermentation Tank'; } },
            { name: 'Storage tanks & vats', test: function (v) { return v.VesselType === 'Storage Tank' || v.VesselType === 'Concrete Vat'; } },
            { name: 'Oak barrels', test: function (v) { return v.VesselType === 'Oak Barrel'; } }
        ];
        var html = '';
        groups.forEach(function (g) {
            var items = list.filter(g.test);
            if (!items.length) return;
            var cap = 0, total = 0;
            items.forEach(function (v) { cap += Number(v.CapacityLitres) || 0; total += v.CurrentLitres > 0 ? v.CurrentLitres : 0; });
            html += '<div class="vessel-group"><h3>' + esc(g.name) + '<span>' + App.num(total) + ' / ' + App.num(cap) + ' L</span></h3><div class="vessel-strip">';
            items.forEach(function (v) {
                var isEmpty = !(v.CurrentLitres > 0);
                html += '<a class="vessel-mini" href="Tanks.aspx" title="' + esc(v.VesselCode + ' - ' + (isEmpty ? 'Empty' : App.num(v.CurrentLitres) + ' of ' + App.num(v.CapacityLitres) + ' L')) + '">' +
                    TankViz.svg(v, { size: 'sm' }) +
                    '<span class="vm-c">' + esc(v.VesselCode) + '</span><span class="vm-l">' + (isEmpty ? 'Empty' : App.num(v.CurrentLitres) + ' L - ' + Math.round(v.FillPct) + '%') + '</span></a>';
            });
            html += '</div></div>';
        });
        $('#vessels').html(html);
    }

    function renderPending(list, canApprove) {
        if (!list.length) { $('#pending').html(empty('bi-check2-all', 'Nothing waiting for approval.', true)); return; }
        $('#pending').html(list.map(function (d) {
            var acts = canApprove
                ? '<div class="d-flex gap-1"><button type="button" class="btn btn-sm btn-success" data-approve="1" data-id="' + d.DispatchId + '" data-label="' + esc(d.DispatchNo) + '" title="Approve"><i class="bi bi-check2"></i></button>' +
                  '<button type="button" class="btn btn-sm btn-outline-danger" data-approve="0" data-id="' + d.DispatchId + '" data-label="' + esc(d.DispatchNo) + '" title="Reject"><i class="bi bi-x"></i></button></div>'
                : App.badge('Pending');
            return '<div class="list-item"><div class="grow"><div class="t">' + esc(d.DispatchNo) + ' - ' + esc(d.RecipientName) + '</div>' +
                '<div class="s">' + App.date(d.DispatchDate) + ' - ' + App.num(d.BottlesQty) + ' btl from ' + esc(d.RunCode) + ' (' + esc(d.BatchCode) + ')</div></div>' + acts + '</div>';
        }).join(''));
    }

    function renderBrix(list) {
        if (!list.length) { $('#brix').html(empty('bi-droplet', 'No Brix readings this season.', true)); return; }
        var rows = list.map(function (b) {
            return '<tr><td>' + esc(b.SectionCode) + (b.RowCode ? ' / ' + esc(b.RowCode) : '') + '</td><td>' + esc(b.Variety) + '</td>' +
                '<td class="nowrap">' + App.date(b.ReadingDate) + '</td><td class="num fw-semibold">' + App.num(b.BrixValue, 1) + '</td><td>' + App.badge(b.HarvestStatus) + '</td></tr>';
        }).join('');
        $('#brix').html('<div class="table-responsive"><table class="mini"><thead><tr><th>Section / Row</th><th>Variety</th><th>Date</th><th class="num">Brix</th><th>Status</th></tr></thead><tbody>' + rows + '</tbody></table></div>');
    }

    function renderBottling(b) {
        if (!b) { $('#bottling').html(empty('bi-cup-straw', 'No bottling runs yet.', true)); return; }
        var stages = ['1. Depalletizing & Uncasing', '2. Bottle Rinsing / Cleaning', '3. Drying / Sparging', '4. Filling',
            '5. Sealing / Capping / Corking', '6. Capsule Application', '7. Labeling', '8. Case Packing & Palletizing'];
        var byStage = {};
        b.stages.forEach(function (s) { (byStage[s.Stage] = byStage[s.Stage] || []).push(s); });
        var html = '<div class="d-flex flex-wrap justify-content-between gap-2 mb-3"><div><div class="fw-semibold">' + esc(b.run.RunCode) + ' - ' + esc(b.run.BatchCode) + '</div>' +
            '<div class="small text-body-secondary">' + App.date(b.run.RunDate) + ' - ' + App.num(b.run.BottlesFilled) + ' bottles</div></div>' + App.badge(b.run.Status) + '</div><ol class="stepper">';
        stages.forEach(function (name, i) {
            var done = byStage[name];
            var meta = done ? done.map(function (s) { return esc(s.FullName) + (s.StartTime ? ' ' + s.StartTime + '-' + (s.EndTime || '') : ''); }).join(', ') : 'Not logged';
            html += '<li class="' + (done ? 'done' : '') + '"><span class="n">' + (done ? '<i class="bi bi-check"></i>' : (i + 1)) + '</span>' +
                '<div class="min-w-0"><div class="s-name">' + esc(name.replace(/^\d+\.\s*/, '')) + '</div><div class="s-meta">' + meta + '</div></div></li>';
        });
        $('#bottling').html(html + '</ol>');
    }

    function renderFinished(list) {
        if (!list.length) { $('#finished').html(empty('bi-boxes', 'No bottles in stock.', true)); return; }
        $('#finished').html('<table class="mini"><thead><tr><th>Run</th><th>Wine</th><th class="num">Bottles</th><th class="num">Age</th></tr></thead><tbody>' +
            list.map(function (f) {
                return '<tr><td>' + esc(f.RunCode) + '</td><td>' + esc(f.Variety) + ' ' + esc(f.Vintage) + '</td><td class="num fw-semibold">' + App.num(f.Available) +
                    '</td><td class="num">' + App.num(f.AgingYears, 1) + ' y</td></tr>';
            }).join('') + '</tbody></table>');
    }

    function renderCellar(list) {
        if (!list.length) { $('#cellar').html(empty('bi-journal', 'No log entries.', true)); return; }
        $('#cellar').html(list.map(function (c) {
            var where = [c.BatchCode, c.VesselCode].filter(Boolean).join(' - ');
            return '<div class="list-item"><div class="grow"><div class="t">' + esc(c.Activity) + (where ? ' <span class="text-body-secondary fw-normal">' + esc(where) + '</span>' : '') + '</div>' +
                '<div class="s">' + App.dateTime(c.LogDateTime) + ' - ' + esc(c.FullName || '') + ' - ' + esc(c.Details) + '</div></div>' + App.badge(c.Status) + '</div>';
        }).join(''));
    }

    function renderLowStock(list) {
        if (!list.length) { $('#lowStock').html(empty('bi-check2-circle', 'All items above reorder level.', true)); return; }
        $('#lowStock').html(list.map(function (s) {
            return '<div class="list-item"><div class="grow"><div class="t">' + esc(s.ItemName) + '</div><div class="s">' + esc(s.Category) +
                ' - reorder at ' + App.num(s.ReorderLevel) + ' ' + esc(s.Unit) + '</div></div><div class="text-end"><div class="fw-semibold">' +
                App.num(s.Balance) + ' ' + esc(s.Unit) + '</div>' + App.badge(s.StockStatus) + '</div></div>';
        }).join(''));
    }

    function renderCharts(d) {
        if (!window.Chart) return;
        Chart.defaults.font.family = 'Inter, system-ui, sans-serif';
        Chart.defaults.color = '#6f6468';
        var kg = function (ctx) { return ' ' + App.num(ctx.parsed.y !== undefined ? ctx.parsed.y : ctx.parsed) + ' kg'; };

        draw('chVariety', {
            type: 'doughnut',
            data: {
                labels: d.byVariety.map(function (x) { return x.Label; }),
                datasets: [{ data: d.byVariety.map(function (x) { return x.Kg; }), backgroundColor: WINE, borderColor: '#fff', borderWidth: 2 }]
            },
            options: { maintainAspectRatio: false, cutout: '62%', plugins: { legend: { position: 'bottom', labels: { boxWidth: 10, usePointStyle: true } }, tooltip: { callbacks: { label: kg } } } }
        });
        draw('chWeek', bar(d.byWeek, '#a8335a', kg));
        draw('chSection', bar(d.bySection, '#4d6b2f', kg));
    }

    function bar(rows, color, kg) {
        return {
            type: 'bar',
            data: { labels: rows.map(function (x) { return x.Label; }), datasets: [{ data: rows.map(function (x) { return x.Kg; }), backgroundColor: color, borderRadius: 5, maxBarThickness: 34 }] },
            options: {
                maintainAspectRatio: false,
                plugins: { legend: { display: false }, tooltip: { callbacks: { label: kg } } },
                scales: { y: { beginAtZero: true, grid: { color: '#f0ebe6' }, ticks: { callback: function (v) { return v >= 1000 ? (v / 1000) + 't' : v; } } }, x: { grid: { display: false } } }
            }
        };
    }

    function draw(id, cfg) {
        if (charts[id]) charts[id].destroy();
        var el = document.getElementById(id);
        if (!el) return;
        if (!cfg.data.labels.length) { $(el).parent().html(empty('bi-bar-chart', 'No harvest data yet.', true)); return; }
        charts[id] = new Chart(el, cfg);
    }

    function empty(icon, text, small) {
        return '<div class="empty-state' + (small ? ' sm' : '') + '"><i class="bi ' + icon + '"></i><p class="mb-0">' + esc(text) + '</p></div>';
    }
})(jQuery);
