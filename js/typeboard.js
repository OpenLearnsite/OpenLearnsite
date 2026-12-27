/* ============================================================
   打字宝典英雄榜 · mytype.aspx / mychinese.aspx / myfinger.aspx 共用
   - 数据源：student/typeboard.ashx（各模块用各自成绩表，不混算）
   - 班级 / 年级范围由服务端 Cookie 判定，前端只传 class|grade（校级榜已隐藏）
   - 视图切换：.tro-tabs[data-tab] ↔ .tro-view
   - 单模块页面可在榜单视图容器上加 data-rank-mod="english" 指定默认模块
   - 入门盲打榜依赖 TypeAloud，本环境未合入该模块，暂不提供
   ============================================================ */
(function () {
    var METRICS = {
        pinyin: [
            { k: 'apple', t: '苹果数', u: '个', note: '苹果数取自 Pchinese.Ptotal，按当前学期 Pterm 过滤。' },
            { k: 'speed', t: '速度', u: '词/分', note: '速度取自 Pchinese.Pspeed，按当前学期 Pterm 过滤。' }
        ],
        type: [
            { k: 'speed', t: '速度', u: '字/分', note: '速度取 Ptyper.Pscore（字/分），同一学生多篇范文取最好成绩。' },
            { k: 'count', t: '次数', u: '次', note: '次数 = Ptyper 有效成绩条数，同一学生累计。数据源 Ptyper。' }
        ],
        english: [
            { k: 'speed', t: '速度', u: '字母/分', note: '速度取 Pfinger.Pspd（字母/分），同一学生取最好成绩。' }
        ]
    };
    // 校级榜已隐藏：只保留班级/年级
    var state = { mod: 'pinyin', scope: 'class', metric: 'apple' };
    var cache = {};

    function $(id) { return document.getElementById(id); }
    function esc(s) {
        return String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;')
            .replace(/>/g, '&gt;').replace(/"/g, '&quot;');
    }
    function segButtons(box, attr, val) {
        if (!box) return;
        var bs = box.getElementsByTagName('button');
        for (var i = 0; i < bs.length; i++) {
            var b = bs[i];
            b.className = (b.getAttribute(attr) === val) ? 'active' : '';
        }
    }

    /* ---------- 视图 tab：练习台 / 排行榜 ---------- */
    function showTab(name) {
        var tabs = document.querySelectorAll('.tro-tabs button[data-tab]');
        for (var i = 0; i < tabs.length; i++) {
            tabs[i].className = (tabs[i].getAttribute('data-tab') === name) ? 'active' : '';
        }
        var views = document.querySelectorAll('.tro-view');
        for (var j = 0; j < views.length; j++) {
            views[j].className = (views[j].getAttribute('data-view') === name) ? 'tro-view active' : 'tro-view';
        }
        if (name === 'rank') load();
        else if (window.scrollTo) window.scrollTo({ top: 0, behavior: 'smooth' });
    }

    /* ---------- 指标按钮随模块变化 ---------- */
    function renderMetricSeg() {
        var box = $('tbMetricSeg');
        if (!box) return;
        var ms = METRICS[state.mod] || METRICS.pinyin;
        if (ms.map(function (m) { return m.k; }).indexOf(state.metric) < 0) state.metric = ms[0].k;
        var html = '';
        for (var i = 0; i < ms.length; i++) {
            html += '<button type="button" data-metric="' + ms[i].k + '"'
                + (ms[i].k === state.metric ? ' class="active"' : '') + '>' + ms[i].t + '</button>';
        }
        box.innerHTML = html;
        var bs = box.getElementsByTagName('button');
        for (var j = 0; j < bs.length; j++) {
            bs[j].onclick = function () {
                state.metric = this.getAttribute('data-metric');
                segButtons(box, 'data-metric', state.metric);
                load();
            };
        }
        var note = $('tbNote');
        var cur = null;
        for (var k = 0; k < ms.length; k++) if (ms[k].k === state.metric) cur = ms[k];
        if (note && cur) note.textContent = cur.note + '　范围（班级/年级）一律由服务端 Cookie 判定。';
    }

    function unitOf() {
        var ms = METRICS[state.mod] || METRICS.pinyin;
        for (var i = 0; i < ms.length; i++) if (ms[i].k === state.metric) return ms[i].u;
        return '';
    }

    /* ---------- 拉榜 + 渲染 tro-rank-item ---------- */
    function load() {
        var box = $('tbList');
        if (!box) return;
        if (state.scope !== 'class' && state.scope !== 'grade') state.scope = 'class';
        var key = state.mod + '|' + state.scope + '|' + state.metric;
        box.innerHTML = '<div class="tro-empty">加载中…</div>';
        var url = 'typeboard.ashx?mod=' + encodeURIComponent(state.mod)
            + '&scope=' + encodeURIComponent(state.scope)
            + '&metric=' + encodeURIComponent(state.metric) + '&_=' + Date.now();
        fetch(url, { credentials: 'same-origin' })
            .then(function (r) { return r.json(); })
            .then(function (d) { cache[key] = d; render(d); })
            .catch(function () { box.innerHTML = '<div class="tro-empty">网络错误，请稍后重试。</div>'; });
    }

    function render(d) {
        var box = $('tbList');
        if (!box) return;
        var list = (d && d.ok) ? d.list : [];
        if (!list || !list.length) {
            box.innerHTML = '<div class="tro-empty">这个范围还没有人上榜，练一会儿就能进来。</div>';
            return;
        }
        var max = 0;
        for (var i = 0; i < list.length; i++) { if (Number(list[i].val) > max) max = Number(list[i].val); }
        if (max <= 0) max = 1;
        var unit = (d && d.unit) ? d.unit : unitOf();
        var me = (d && d.me) ? String(d.me) : '';
        var html = '';
        for (var j = 0; j < list.length; j++) {
            var r = list[j], v = Number(r.val) || 0;
            var w = Math.max(6, Math.round(v / max * 100));
            var noCls = j === 0 ? ' t1' : (j === 1 ? ' t2' : (j === 2 ? ' t3' : ''));
            var mine = (me && String(r.snum) === me);
            html += '<div class="tro-rank-item' + (mine ? ' me' : '') + '">'
                + '<div class="tro-rank-no' + noCls + '">' + (j + 1) + '</div>'
                + '<div class="tro-avatar">' + esc((r.name || '?').charAt(0)) + '</div>'
                + '<div class="tro-rank-name">' + esc(r.name || r.snum)
                + (mine ? ' <span style="font-size:11px;color:#2563eb">（我）</span>' : '')
                + '<small>' + esc(r.grade) + ' 年级 ' + esc(r.class) + ' 班</small></div>'
                + '<div class="tro-bar-wrap"><div class="tro-bar" style="width:' + w + '%"></div></div>'
                + '<div class="tro-rank-val">' + v + '<small>' + esc(unit) + '</small></div>'
                + '</div>';
        }
        box.innerHTML = html;
    }

    /* ---------- 初始化 ---------- */
    function init() {
        var tabs = document.querySelectorAll('.tro-tabs button[data-tab]');
        for (var i = 0; i < tabs.length; i++) {
            tabs[i].onclick = function () { showTab(this.getAttribute('data-tab')); };
        }
        // 单模块页面（如 myfinger 英文打字）可用 data-rank-mod 指定默认榜单模块
        var rankHost = document.querySelector('[data-rank-mod]');
        if (rankHost) {
            var rm = rankHost.getAttribute('data-rank-mod');
            if (rm && METRICS[rm]) state.mod = rm;
        }
        var modSeg = $('tbModuleSeg'), scopeSeg = $('tbScopeSeg');
        if (modSeg) {
            var mb = modSeg.getElementsByTagName('button');
            for (var j = 0; j < mb.length; j++) {
                mb[j].onclick = function () {
                    state.mod = this.getAttribute('data-mod');
                    state.metric = '';
                    segButtons(modSeg, 'data-mod', state.mod);
                    renderMetricSeg();
                    load();
                };
            }
            var first = modSeg.querySelector('button.active');
            if (first) state.mod = first.getAttribute('data-mod');
            state.metric = (METRICS[state.mod] || METRICS.pinyin)[0].k;
        }
        if (scopeSeg) {
            var sb = scopeSeg.getElementsByTagName('button');
            for (var k = 0; k < sb.length; k++) {
                sb[k].onclick = function () {
                    state.scope = this.getAttribute('data-scope');
                    segButtons(scopeSeg, 'data-scope', state.scope);
                    load();
                };
            }
            var sf = scopeSeg.querySelector('button.active');
            if (sf) state.scope = sf.getAttribute('data-scope');
        }
        renderMetricSeg();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else { init(); }
    window.TypeBoard = { showTab: showTab, load: load };
})();
