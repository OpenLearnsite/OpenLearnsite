/* ============================================================
   打字课程进度 · 共用脚本（拼音词语 mychinese / 中文文章 mytype）

   存储：**服务端** `TypeCourseProgress`（按学号 + 模块 + 课程id 一行）
         接口 `student/typecourse.ashx`（get / save）
         localStorage 只做两件事：①页面秒开时的缓存 ②网络断了的离线兜底；
         每次进入页面都先从服务端拉一次并合并，换机器/重装浏览器也接得上。

   口径：
     · 本课内容「全部打对一遍」= 本课通过，通过后自动进入下一课；
     · 拼音：一课的每个词打对过一次即算完成（Chinese.js 只在输对后才切词）；
     · 中文：整篇文章打完一次即算完成（Typer.js 的 ln == wln 判定）。

   页面只需输出：
     <script>window.TC_BOOT = {mod:"py", stu:"20210101", base:"mychinese.aspx",
        param:"Nid", cur:"12", courses:[{id:"12",lv:5,lvt:"三年级上册",ls:1,t:"大青树下的小学"}]};</script>

   对外 API：
     TC.wordDone(word, pos, total)  拼音：打完一个词（记进度 + 刷本课条 + 排队上传）
     TC.lesson(done, total)         刷新「本课 x/y」进度条
     TC.courseEnd()                拼音：整课打完 → true=已记录并跳下一课
     TC.done(id) / TC.nextId(id) / TC.go(id)   中文页打完后跳课用
     TC.render()                    渲染「我的进度」选项卡
     TC.toast(text)                 底部轻提示
     TC.syncNow(beacon)             立即上传（跳转前用）
   ============================================================ */
(function (w, d) {
    var B = w.TC_BOOT;
    if (!B || !B.courses || !B.courses.length) { return; }

    var KEY = 'typecourse_v1_' + (B.stu || 'anon');
    var API = 'typecourse.ashx';
    var store = load();
    var bucket = store[B.mod];
    var dirty = {};          // 待上传：cid -> true
    var saveTimer = null;
    var booted = false;
    var serverPos = -1;      // 服务端记录的本课词位（拼音用来跨机续打）
    var lastTouch = 0;

    /* ---------- 存取 ---------- */
    function load() {
        var o = null;
        try { o = JSON.parse(localStorage.getItem(KEY) || '{}'); } catch (e) { o = null; }
        if (!o || typeof o !== 'object') { o = {}; }
        if (!o.py || typeof o.py !== 'object') { o.py = {}; }
        if (!o.cn || typeof o.cn !== 'object') { o.cn = {}; }
        return o;
    }
    function save() {
        try { localStorage.setItem(KEY, JSON.stringify(store)); } catch (e) { /* 隐私模式/配额满：不影响练习 */ }
    }
    function rec(id) {
        id = String(id);
        if (!bucket[id] || typeof bucket[id] !== 'object') { bucket[id] = { words: {}, pos: 0, best: 0 }; }
        if (!bucket[id].words) { bucket[id].words = {}; }
        return bucket[id];
    }
    function isDone(id) { var r = bucket[String(id)]; return !!(r && r.done); }
    function isPart(id) {
        var r = bucket[String(id)];
        if (!r || r.done) { return false; }
        if (r.pos > 0 || r.best > 0) { return true; }
        return !!(r.words && Object.keys(r.words).length > 0);
    }

    /* ---------- 服务端同步 ---------- */
    function markDirty(id) {
        if (id !== undefined) { dirty[String(id)] = true; }
        if (saveTimer) { return; }
        saveTimer = setTimeout(function () { saveTimer = null; syncNow(false); }, 1200);
    }

    function buildBody() {
        var items = [], any = false;
        for (var id in dirty) {
            if (!dirty.hasOwnProperty(id)) { continue; }
            var r = bucket[id];
            if (!r) { continue; }
            items.push({ cid: parseInt(id, 10), done: r.done ? 1 : 0, pos: r.pos || 0, best: r.best || 0 });
            any = true;
        }
        if (!any) { return null; }
        return JSON.stringify({ mod: B.mod, items: items });
    }

    function syncNow(useBeacon) {
        if (saveTimer) { clearTimeout(saveTimer); saveTimer = null; }
        var body = buildBody();
        if (!body) { return; }
        var sent = {};
        for (var k in dirty) { if (dirty.hasOwnProperty(k)) { sent[k] = true; } }
        dirty = {};

        var ok = false;
        if (useBeacon && w.navigator && w.navigator.sendBeacon) {
            try {
                ok = w.navigator.sendBeacon(API + '?action=save',
                    new Blob([body], { type: 'application/json' }));
            } catch (e) { ok = false; }
        }
        if (!ok) {
            try {
                var xhr = new XMLHttpRequest();
                xhr.open('POST', API + '?action=save', true);
                xhr.setRequestHeader('Content-Type', 'application/json');
                xhr.send(body);
                ok = true;
            } catch (e2) { ok = false; }
        }
        if (!ok) {                             // 发不出去就放回队列，下次再来
            for (var k2 in sent) { if (sent.hasOwnProperty(k2)) { dirty[k2] = true; } }
        }
    }

    /* 把服务端进度合并进本地（取并集，不会把已有的打回去） */
    function merge(text) {
        if (!text) { return; }
        var data = null;
        try { data = JSON.parse(text); } catch (e) { return; }
        if (!data || !data.ok || !data.items) { return; }
        var push = false;
        for (var i = 0; i < data.items.length; i++) {
            var it = data.items[i];
            if (!it || !it.cid) { continue; }
            var id = String(it.cid);
            var r = rec(id);
            var newer = false;
            if (it.done && !r.done) { r.done = 1; newer = false; }
            if (it.pos > (r.pos || 0)) { r.pos = it.pos; newer = false; }
            if (it.best > (r.best || 0)) { r.best = it.best; newer = false; }
            // 本地比服务端新（离线期间打的）→ 补传
            if ((r.done && !it.done) || (r.pos || 0) > it.pos || (r.best || 0) > it.best) { newer = true; }
            if (newer) { dirty[id] = true; push = true; }
            if (id === String(B.cur)) {
                if (it.pos > serverPos) { serverPos = it.pos; }
                if (it.best > 0 && (r.best || 0) < it.best) { r.best = it.best; }
            }
        }
        save();
        if (push) { markDirty(); }
    }

    function fetchServer() {
        var finished = false;
        function fin(txt) {
            if (finished) { return; }
            finished = true;
            try { merge(txt); } catch (e) { }
            boot();
        }
        if (!B.stu) { fin(''); return; }
        try {
            var xhr = new XMLHttpRequest();
            xhr.open('GET', API + '?action=get&mod=' + encodeURIComponent(B.mod) + '&_=' + (+new Date()), true);
            xhr.timeout = 6000;
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4) { return; }
                fin(xhr.status === 200 ? xhr.responseText : '');
            };
            xhr.ontimeout = function () { fin(''); };
            xhr.onerror = function () { fin(''); };
            xhr.send();
        } catch (e2) { fin(''); }
    }

    /* ---------- 课程顺序 ---------- */
    var idx = {};
    (function () {
        for (var i = 0; i < B.courses.length; i++) { idx[String(B.courses[i].id)] = i; }
    })();
    function firstOpen() {
        for (var i = 0; i < B.courses.length; i++) {
            if (!isDone(B.courses[i].id)) { return String(B.courses[i].id); }
        }
        return null;
    }
    function nextId(id) {
        var i = idx[String(id)];
        if (i === undefined || i + 1 >= B.courses.length) { return null; }
        return String(B.courses[i + 1].id);
    }
    function go(id) { w.location.href = B.base + '?' + B.param + '=' + encodeURIComponent(id); }

    /* ---------- 小工具 ---------- */
    function esc(s) {
        return String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;')
            .replace(/>/g, '&gt;').replace(/"/g, '&quot;');
    }
    function pad(n) { n = parseInt(n, 10); return (n > 0 && n < 10) ? ('0' + n) : (n > 0 ? String(n) : ''); }
    function toast(text) {
        var el = d.getElementById('TcToast');
        if (!el) { return; }
        el.innerHTML = esc(text);
        el.className = 'tc-toast on';
        if (toast._t) { clearTimeout(toast._t); }
        toast._t = setTimeout(function () { el.className = 'tc-toast'; }, 2600);
    }

    /* ---------- 本课进度条 ---------- */
    function lesson(done, total) {
        var fill = d.getElementById('TcLessonFill'), txt = d.getElementById('TcLessonText');
        done = parseInt(done, 10); total = parseInt(total, 10);
        if (isNaN(done) || done < 0) { done = 0; }
        if (isNaN(total) || total <= 0) { return; }
        if (done > total) { done = total; }
        var pct = Math.round(done * 100 / total);
        if (fill) { fill.style.width = pct + '%'; }
        if (txt) { txt.innerHTML = '本课 ' + done + ' / ' + total + (B.mod === 'py' ? ' 词' : ' 字') + ' · ' + pct + '%'; }
    }

    /* ---------- 拼音：打完一个词 ---------- */
    function wordDone(word, pos, total) {
        var r = rec(B.cur);
        if (word) { r.words[String(word)] = 1; }
        r.pos = parseInt(pos, 10) || 0;
        save();
        lesson(r.pos, total);
        markDirty(B.cur);
    }

    /* ---------- 完成本课 ---------- */
    function done(id) {
        var r = rec(id);
        r.done = 1;
        r.date = +new Date();
        r.best = 100;                        // 已通过 = 100%，避免进度条与状态不一致
        save();
        markDirty(id);
        syncNow(true);                       // 跳转前必须落地
    }

    /* 拼音整课打完：记录通过 → 跳下一课；返回 true 表示已接管（Chinese.js 不要再 pos=0） */
    function courseEnd() {
        var id = String(B.cur);
        var r = rec(id);
        r.done = 1;
        r.date = +new Date();
        save();
        markDirty(id);
        syncNow(true);
        var nid = nextId(id);
        if (nid) {
            toast('✅ 本课完成，正在进入下一课…');
            setTimeout(function () { go(nid); }, 1100);
            return true;
        }
        // 全部通过：清掉本课词进度，留在本课自由复习
        r.pos = 0; r.words = {}; r.best = 0;
        save();
        markDirty(id); syncNow(false);
        if (d.getElementById('TcLessonFill')) { d.getElementById('TcLessonFill').style.width = '0%'; }
        toast('🎉 本年级课程全部通过！可以点任意一课复习。');
        return false;
    }

    /* ---------- 中文：本次练习的完成度（用于「学习中」标记） ---------- */
    function partial(ratio) {
        ratio = Number(ratio);
        if (!(ratio > 0)) { return; }
        if (ratio > 1) { ratio = 1; }
        if (ratio >= 0.999) { return; }              // 收尾由 done() 负责
        var r = rec(B.cur);
        if (r.done) { return; }
        var now = +new Date();
        var pct = Math.round(ratio * 100);
        if (pct > (r.best || 0)) { r.best = pct; markDirty(B.cur); }
        if (now - lastTouch < 2000) { return; }       // 每次按键都写盘/上传太重
        lastTouch = now;
        save();
    }

    /* ---------- 「我的进度」选项卡 ---------- */
    function curCourse() {
        var i = idx[String(B.cur)];
        return (i === undefined) ? null : B.courses[i];
    }
    function render() {
        var grid = d.getElementById('TroGrid');
        if (!grid) { return; }
        var groups = [], map = {}, i, j;
        for (i = 0; i < B.courses.length; i++) {
            var c = B.courses[i], k = String(c.lv);
            if (!map[k]) { map[k] = { title: c.lvt || ('第' + c.lv + '级'), items: [] }; groups.push(map[k]); }
            map[k].items.push(c);
        }

        var total = B.courses.length, allDone = 0, allPart = 0, html = '';
        for (i = 0; i < groups.length; i++) {
            var gr = groups[i], dn = 0, pt = 0, dots = '', isCur = false;
            for (j = 0; j < gr.items.length; j++) {
                var it = gr.items[j], d1 = isDone(it.id), p1 = (!d1 && isPart(it.id));
                if (d1) { dn++; } else if (p1) { pt++; }
                if (String(it.id) === String(B.cur)) { isCur = true; }
                var cls = 'tro-dot' + (d1 ? ' done' : (p1 ? ' part' : '')) + (String(it.id) === String(B.cur) ? ' cur' : '');
                var tip = pad(it.ls) + ' ' + it.t + (d1 ? ' · 已通过' : (p1 ? ' · 学习中' : ' · 未开始'));
                dots += '<a class="' + cls + '" href="' + B.base + '?' + B.param + '=' + encodeURIComponent(it.id)
                    + '" title="' + esc(tip) + '"></a>';
            }
            allDone += dn; allPart += pt;
            html += '<div class="tro-level' + (isCur ? ' cur' : '') + '">'
                + '<div class="hd"><b>' + esc(gr.title) + '</b><span>已通过 ' + dn + ' / ' + gr.items.length + '</span></div>'
                + '<div class="tro-dots">' + dots + '</div>'
                + '<div class="ft">' + (pt > 0 ? ('学习中 ' + pt + ' 课') : (isCur ? '当前练习的这一课' : '点色块可直接跳到该课'))
                + '</div></div>';
        }
        grid.innerHTML = html;

        var tEl = d.getElementById('TroTotal');
        if (tEl) { tEl.innerHTML = String(total); }
        var sEl = d.getElementById('TroProgressSummary');
        if (sEl) {
            var pct = Math.round(allDone * 100 / total);
            var cur = curCourse();
            var s = '本年级共 ' + total + ' 课，已通过 ' + allDone + ' 课（' + pct + '%）';
            if (allPart > 0) { s += ' · 学习中 ' + allPart + ' 课'; }
            if (cur) { s += '　｜　当前：' + pad(cur.ls) + ' ' + cur.t; }
            sEl.innerHTML = esc(s);
        }
    }

    /* ---------- 拼音：把服务端记的词位接上（跨机续打） ---------- */
    function pendingSeek() {
        if (B.mod !== 'py' || serverPos <= 0) { return false; }
        if (typeof w.seekWord !== 'function') { return false; }
        if (typeof w.wordscount !== 'number' || w.wordscount <= 0) { return false; }
        if (serverPos >= w.wordscount) { return false; }
        try { w.seekWord(serverPos); } catch (e) { return false; }
        return true;
    }

    /* ---------- 自动接着「第一个未通过的课」（只在 URL 没带课程参数时做一次） ---------- */
    function resume() {
        var q = w.location.search || '';
        if (new RegExp('[?&]' + B.param + '=', 'i').test(q)) { return false; }
        var id = firstOpen();
        if (id && String(id) !== String(B.cur)) { go(id); return true; }
        return false;
    }

    function boot() {
        if (booted) { return; }
        booted = true;
        try { render(); } catch (e) { }
        try { pendingSeek(); } catch (e) { }
        try { resume(); } catch (e) { }
    }

    /* ---------- 导出 ---------- */
    w.TC = {
        boot: B,
        curId: function () { return String(B.cur); },
        isDone: isDone,
        isPart: isPart,
        done: done,
        wordDone: wordDone,
        lesson: lesson,
        courseEnd: courseEnd,
        partial: partial,
        nextId: nextId,
        firstOpen: firstOpen,
        go: go,
        render: render,
        resume: resume,
        pendingSeek: pendingSeek,
        syncNow: syncNow,
        toast: toast
    };

    /* ---------- 自启：先拉服务端，再渲染/续课 ---------- */
    var pbtn = d.querySelector ? d.querySelector('.tro-tabs button[data-tab="progress"]') : null;
    if (pbtn && pbtn.addEventListener) {
        pbtn.addEventListener('click', function () { try { render(); } catch (e) { } }, false);
    }
    // 关页/切后台前把没上传的补上
    w.addEventListener('beforeunload', function () { if (buildBody()) { syncNow(true); } }, false);
    if (d.addEventListener) {
        d.addEventListener('visibilitychange', function () {
            if (d.visibilityState === 'hidden' && buildBody()) { syncNow(true); }
        }, false);
    }

    fetchServer();
})(window, document);
