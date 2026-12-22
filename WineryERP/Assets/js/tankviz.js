/*
 * TankViz - draws vessels as SVG with a live liquid level.
 *   TankViz.svg(vessel, { size: 'sm' | 'lg' })  ->  SVG markup string
 * vessel: { VesselCode, VesselType, CapacityLitres, CurrentLitres, FillPct, CurrentWineType }
 * Types: Fermentation Tank (dome top, cone bottom, cooling jackets, legs),
 *        Storage Tank (dished ends), Concrete Vat (egg), Oak Barrel (hooped, on a cradle).
 * No dependencies, so it also runs on the login page.
 */
(function (w) {
    'use strict';

    var seq = 0;
    var WINE = {
        red:   { top: '#9e2c4f', bottom: '#4a0f24', surface: '#c24a6e' },
        white: { top: '#f2dc85', bottom: '#c9972b', surface: '#f8eab0' },
        rose:  { top: '#f3a6b8', bottom: '#c75b78', surface: '#fbd0db' }
    };
    var SKIN = {
        steel:    [['0', '#7d8690'], ['.16', '#e8ecf0'], ['.38', '#c3cad1'], ['.55', '#f6f8fa'], ['.8', '#a9b1ba'], ['1', '#6f7882']],
        concrete: [['0', '#9b958d'], ['.3', '#d9d4cd'], ['.62', '#c2bcb4'], ['1', '#8f8981']],
        oak:      [['0', '#5a3620'], ['.25', '#a6713f'], ['.5', '#c08a52'], ['.75', '#93602f'], ['1', '#4e2f1b']]
    };

    function esc(s) {
        return String(s === null || s === undefined ? '' : s).replace(/[&<>"]/g, function (c) {
            return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c];
        });
    }
    function clamp(n) { n = Number(n) || 0; return Math.max(0, Math.min(100, n)); }
    function wine(v) {
        var t = String(v.CurrentWineType || '').toLowerCase();
        if (t === 'white' || t === 'sparkling') return WINE.white;
        if (t === 'rose' || t === 'ros\u00e9') return WINE.rose;
        return WINE.red;
    }

    function gradient(id, stops, vertical) {
        return '<linearGradient id="' + id + '" x1="0" y1="0" x2="' + (vertical ? 0 : 1) + '" y2="' + (vertical ? 1 : 0) + '">' +
            stops.map(function (s) { return '<stop offset="' + s[0] + '" stop-color="' + s[1] + '"/>'; }).join('') + '</linearGradient>';
    }

    /** Liquid body with a wavy surface, from level y down to bottom. */
    function liquid(id, pal, x0, x1, y, bottom, amp, alpha) {
        var seg = (x1 - x0) / 6, d = 'M' + (x0 - seg) + ' ' + y;
        for (var i = -1; i < 7; i++) {
            d += ' Q' + (x0 + seg * i + seg / 2) + ' ' + (y + (i % 2 ? amp : -amp)) + ' ' + (x0 + seg * (i + 1)) + ' ' + y;
        }
        d += ' L' + (x1 + seg) + ' ' + bottom + ' L' + (x0 - seg) + ' ' + bottom + ' Z';
        return '<g clip-path="url(#' + id + 'c)"><g class="tv-liquid">' +
            '<path class="tv-wave" d="' + d + '" fill="url(#' + id + 'w)" fill-opacity="' + (alpha || 1) + '"/>' +
            '<rect x="' + x0 + '" y="' + (y - 1.2) + '" width="' + (x1 - x0) + '" height="2.4" fill="' + pal.surface + '" opacity=".55"/>' +
            '</g></g>';
    }

    /** Level pointer and percentage outside the right edge. */
    function pointer(x, y, pct, lg) {
        return '<g class="tv-pointer"><path d="M' + x + ' ' + y + ' l7 -4.5 v9 z" fill="#1d2433"/>' +
            '<text x="' + (x + 10) + '" y="' + (y + 4) + '" font-size="' + (lg ? 12 : 13) + '" font-weight="700" fill="#1d2433">' + Math.round(pct) + '%</text></g>';
    }

    function scale(x, top, bottom, lg) {
        if (!lg) return '';
        var out = '<g class="tv-scale" stroke="#98a2b3" stroke-width="1">';
        for (var p = 0; p <= 100; p += 10) {
            var y = bottom - (bottom - top) * p / 100, major = p % 25 === 0 || p === 100 || p === 0;
            out += '<line x1="' + x + '" x2="' + (x + (major ? 7 : 4)) + '" y1="' + y + '" y2="' + y + '"/>';
        }
        return out + '</g>';
    }

    function plate(cx, y, code, sub) {
        var wdt = Math.max(40, String(code).length * 9 + 16);
        return '<g class="tv-plate"><rect x="' + (cx - wdt / 2) + '" y="' + y + '" width="' + wdt + '" height="' + (sub ? 30 : 20) + '" rx="4" fill="#fff" fill-opacity=".94" stroke="#1d2433" stroke-opacity=".15"/>' +
            '<text x="' + cx + '" y="' + (y + 14) + '" text-anchor="middle" font-size="12" font-weight="700" fill="#1d2433">' + esc(code) + '</text>' +
            (sub ? '<text x="' + cx + '" y="' + (y + 25) + '" text-anchor="middle" font-size="8.5" fill="#667085">' + esc(sub) + '</text>' : '') + '</g>';
    }

    function svg(v, opts) {
        opts = opts || {};
        var lg = opts.size === 'lg';
        var id = 'tv' + (++seq);
        var pct = clamp(v.FillPct);
        var empty = !(Number(v.CurrentLitres) > 0);
        var pal = wine(v);
        var type = String(v.VesselType || '');
        var cap = Math.round(Number(v.CapacityLitres) || 0).toLocaleString('en-IN') + ' L';
        var sub = empty ? 'EMPTY' : (lg ? cap : '');
        var body, clip, extras = '', front = '', top, bottom, x0, x1, skin = 'steel', vertical = false, px = 128;

        if (type === 'Oak Barrel') {
            skin = 'oak'; vertical = true;
            body = 'M20 104 Q70 84 120 104 L120 186 Q70 206 20 186 Z';
            top = 96; bottom = 200; x0 = 20; x1 = 120;
            extras =
                '<path d="M40 212 L52 194 L64 212 Z M76 212 L88 194 L100 212 Z" fill="#5b4636"/>' +
                '<rect x="26" y="210" width="88" height="6" rx="2" fill="#3f3027"/>';
            front =
                [30, 50, 90, 110].map(function (x) {
                    var bow = x < 70 ? -3 : 3;
                    return '<path d="M' + x + ' ' + (x === 30 || x === 110 ? 100 : 94) + ' Q' + (x + bow) + ' 145 ' + x + ' ' + (x === 30 || x === 110 ? 190 : 196) + '" stroke="#2b2b2b" stroke-width="' + (x === 30 || x === 110 ? 5 : 4) + '" fill="none" opacity=".8"/>';
                }).join('') +
                [120, 145, 170].map(function (y) { return '<path d="M20 ' + y + ' Q70 ' + (y + (y - 145) * .15) + ' 120 ' + y + '" stroke="#3b2414" stroke-opacity=".25" fill="none"/>'; }).join('') +
                '<ellipse cx="70" cy="90" rx="5" ry="2.6" fill="#2b1a10"/>';
            px = 124;
        } else if (type === 'Concrete Vat') {
            skin = 'concrete';
            body = 'M70 40 C112 40 122 110 120 150 C118 192 96 206 70 206 C44 206 22 192 20 150 C18 110 28 40 70 40 Z';
            top = 40; bottom = 206; x0 = 18; x1 = 122;
            extras = '<rect x="30" y="202" width="80" height="18" rx="3" fill="#8a847c"/><rect x="24" y="218" width="92" height="6" rx="2" fill="#6f6962"/>';
            front = '<rect x="62" y="186" width="16" height="9" rx="2" fill="#4d5560"/><circle cx="70" cy="190" r="2.2" fill="#c3cad1"/>';
        } else if (type === 'Storage Tank') {
            body = 'M20 74 Q70 46 120 74 L120 194 Q70 212 20 194 Z';
            top = 60; bottom = 203; x0 = 20; x1 = 120;
            extras =
                '<rect x="28" y="196" width="7" height="30" fill="#8b949e"/><rect x="105" y="196" width="7" height="30" fill="#8b949e"/>' +
                '<rect x="22" y="224" width="19" height="4" rx="1" fill="#5d6670"/><rect x="99" y="224" width="19" height="4" rx="1" fill="#5d6670"/>';
            front =
                '<ellipse cx="96" cy="170" rx="11" ry="14" fill="none" stroke="#5d6670" stroke-width="2.5"/>' +
                '<rect x="64" y="56" width="12" height="7" rx="1.5" fill="#8b949e"/>' +
                '<rect x="114" y="184" width="12" height="6" rx="1.5" fill="#4d5560"/>';
        } else {
            // Fermentation tank: dome top, cooling jackets, cone bottom, three legs, bottom valve
            body = 'M20 54 Q70 18 120 54 L120 172 L70 204 L20 172 Z';
            top = 36; bottom = 204; x0 = 20; x1 = 120;
            extras =
                '<rect x="24" y="168" width="7" height="60" fill="#8b949e"/><rect x="109" y="168" width="7" height="60" fill="#8b949e"/>' +
                '<rect x="18" y="226" width="19" height="4" rx="1" fill="#5d6670"/><rect x="103" y="226" width="19" height="4" rx="1" fill="#5d6670"/>' +
                '<rect x="66" y="203" width="8" height="10" fill="#5d6670"/><rect x="60" y="212" width="20" height="6" rx="2" fill="#4d5560"/>';
            front =
                '<rect x="20" y="70" width="100" height="14" fill="#fff" fill-opacity=".08" stroke="#5d6670" stroke-opacity=".55"/>' +
                '<rect x="20" y="138" width="100" height="14" fill="#fff" fill-opacity=".08" stroke="#5d6670" stroke-opacity=".55"/>' +
                '<line x1="20" x2="120" y1="77" y2="77" stroke="#5d6670" stroke-opacity=".3" stroke-dasharray="3 3"/>' +
                '<line x1="20" x2="120" y1="145" y2="145" stroke="#5d6670" stroke-opacity=".3" stroke-dasharray="3 3"/>' +
                '<ellipse cx="102" cy="112" rx="9" ry="12" fill="none" stroke="#5d6670" stroke-width="2.5"/>' +
                '<rect x="64" y="34" width="12" height="7" rx="1.5" fill="#8b949e"/>';
        }

        var level = bottom - (bottom - top) * pct / 100;
        clip = '<clipPath id="' + id + 'c"><path d="' + body + '"/></clipPath>';

        var out =
            '<svg class="tv tv-' + (lg ? 'lg' : 'sm') + (empty ? ' tv-empty' : '') + '" viewBox="0 0 168 236" role="img" aria-label="' +
            esc(v.VesselCode + ': ' + (empty ? 'empty' : Math.round(pct) + '% full') + ', capacity ' + cap) + '" xmlns="http://www.w3.org/2000/svg">' +
            '<defs>' + gradient(id + 'm', SKIN[skin], vertical) +
            '<linearGradient id="' + id + 'w" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="' + pal.top + '"/><stop offset="1" stop-color="' + pal.bottom + '"/></linearGradient>' +
            '<linearGradient id="' + id + 'h" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#fff" stop-opacity="0"/><stop offset=".5" stop-color="#fff" stop-opacity=".55"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></linearGradient>' +
            clip + '</defs>' +
            '<ellipse cx="70" cy="231" rx="58" ry="4" fill="#101828" opacity=".08"/>' +
            extras +
            '<path d="' + body + '" fill="url(#' + id + 'm)"/>' +
            (empty ? '' : liquid(id, pal, x0, x1, level, bottom + 4, lg ? 2.2 : 2.6, skin === 'steel' ? 1 : .86)) +
            // glass-like window so the level reads clearly over metal / wood / concrete
            '<path d="' + body + '" fill="#fff" fill-opacity="' + (empty ? '0' : '.06') + '"/>' +
            (type === 'Oak Barrel' ? '' : '<rect x="' + (x0 + 10) + '" y="' + (top + 22) + '" width="9" height="' + (bottom - top - 60) + '" rx="4.5" fill="url(#' + id + 'h)" opacity=".7"/>') +
            front +
            '<path d="' + body + '" fill="none" stroke="#344054" stroke-opacity=".55" stroke-width="1.5"/>' +
            (empty ? '' : '<line x1="' + x0 + '" x2="' + x1 + '" y1="' + level + '" y2="' + level + '" stroke="#1d2433" stroke-opacity=".35" stroke-dasharray="2 3"/>') +
            scale(x1 + 2, top, bottom, lg) +
            plate(70, type === 'Oak Barrel' ? 128 : (type === 'Concrete Vat' ? 96 : 92), v.VesselCode, sub) +
            (empty ? '' : pointer(px, level, pct, lg)) +
            '</svg>';
        return out;
    }

    w.TankViz = { svg: svg };
    if (w.App) w.App.tankSvg = svg;
})(window);
