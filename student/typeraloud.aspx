<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master" StylesheetTheme="Student" AutoEventWireup="true" CodeFile="typeraloud.aspx.cs" Inherits="Student_typeraloud" ResponseEncoding="utf-8" %>

<asp:Content ID="Head1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/student/typeraloud/style.css") %>?v=135" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/student/typeraloud/vendor/vkeyboardhand/vkeyboardhand.css") %>" />
    <style type="text/css">
        body.student-shell { background: var(--shell-surface, #f8fafc) !important; }
        body.student-shell > form > div.min-h-screen { overflow: visible !important; }

        .tro-shell { width: 100%; max-width: 100%; padding: 6px 0 8px; }

        /* 模块入口：与 myfinger 一致，固定在右侧竖排 */
        .tro-entries {
            position: fixed; right: 10px; top: 132px; z-index: 60;
            display: flex; flex-direction: column; gap: 8px;
            background: rgba(255,255,255,.92); border: 1px solid #e2e8f0;
            border-radius: 16px; padding: 8px; box-shadow: 0 6px 18px rgba(15,23,42,.08);
        }
        .tro-entries .lbl { display: none; }
        .tro-entry {
            display: inline-flex; align-items: center; justify-content: center;
            width: 48px; height: 48px; border-radius: 50%;
            border: 1px solid #cbd5e1; background: #fff;
            font-size: 12px; font-weight: 700; color: #334155; text-decoration: none;
        }
        .tro-entry:hover { transform: translateY(-1px); }
        .tro-entry.active { background: #fff7ed; border-color: #fdba74; color: #c2410c; box-shadow: 0 2px 8px rgba(249,115,22,.16); }
        .tro-entry.py { background: #f0fdf4; border-color: #86efac; color: #15803d; }
        .tro-entry.en { background: #eff6ff; border-color: #93c5fd; color: #1d4ed8; }
        .tro-entry.cn { background: #faf5ff; border-color: #d8b4fe; color: #7e22ce; }
        .tro-entry .tag { display: none; }
        @media (max-width: 1100px) {
            .tro-entries { position: static; flex-direction: row; padding: 6px; margin-bottom: 8px; }
            .tro-entry { width: 42px; height: 42px; }
        }

        .tro-resume {
            display: flex; align-items: center; gap: 12px;
            background: linear-gradient(135deg, #fff7ed, #ffedd5);
            border: 1px solid #fdba74; border-radius: 12px; padding: 9px 14px; margin-bottom: 10px;
        }
        .tro-resume .t { font-size: 13px; color: #7c2d12; font-weight: 700; }
        .tro-resume .s { font-size: 11.5px; color: #9a3412; margin-top: 2px; }
        .tro-resume button {
            margin-left: auto; background: #f97316; color: #fff; border: none;
            padding: 7px 16px; border-radius: 8px; font-size: 13px; font-weight: 600; cursor: pointer;
        }

        .tro-tabs { display: inline-flex; gap: 5px; background: #e2e8f0; padding: 4px; border-radius: 11px; margin-bottom: 10px; }
        .tro-tabs button {
            border: none; background: transparent; padding: 7px 18px; border-radius: 8px;
            font-size: 13px; font-weight: 600; color: #475569; cursor: pointer;
        }
        .tro-tabs button.active { background: #fff; color: #0f172a; box-shadow: 0 1px 3px rgba(15,23,42,.10); }

        .tro-view { display: none; }
        .tro-view.active { display: block; }

        /* 我的进度：10 级 × 24 课网格 */
        .tro-card { background: #fff; border: 1px solid #e2e8f0; border-radius: 14px; padding: 18px; }
        .tro-card h3 { margin: 0 0 4px; font-size: 15px; color: #0f172a; }
        .tro-card p.sub { margin: 0 0 14px; font-size: 13px; color: #64748b; }
        .tro-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 12px; }
        @media (max-width: 900px) { .tro-grid { grid-template-columns: 1fr; } }
        .tro-level { border: 1px solid #e2e8f0; border-radius: 12px; padding: 12px 14px; }
        .tro-level.cur { border-color: #fdba74; background: #fffbf5; }
        .tro-level .hd { display: flex; justify-content: space-between; margin-bottom: 8px; }
        .tro-level .hd b { font-size: 13.5px; color: #0f172a; }
        .tro-level .hd span { font-size: 12px; color: #64748b; }
        .tro-dots { display: grid; grid-template-columns: repeat(24, 1fr); gap: 2px; }
        .tro-dot { height: 9px; border-radius: 2px; background: #e2e8f0; }
        .tro-dot.done { background: #22c55e; }
        .tro-dot.part { background: #f59e0b; }
        .tro-level .ft { margin-top: 7px; font-size: 11.5px; color: #94a3b8; }
        .tro-legend { display: flex; gap: 16px; margin-top: 12px; font-size: 12px; color: #64748b; flex-wrap: wrap; }
        .tro-legend i { display: inline-block; width: 10px; height: 10px; border-radius: 2px; margin-right: 5px; vertical-align: -1px; }

        /* 排行榜 */
        .tro-seg { display: flex; background: #e2e8f0; padding: 4px; border-radius: 10px; gap: 4px; }
        .tro-seg button { border: none; background: transparent; padding: 7px 16px; border-radius: 7px; font-size: 13px; font-weight: 600; color: #475569; cursor: pointer; }
        .tro-seg button.active { background: #fff; color: #0f172a; box-shadow: 0 1px 3px rgba(15,23,42,.1); }
        .tro-rank-controls { display: flex; justify-content: space-between; gap: 12px; flex-wrap: wrap; margin: 14px 0; }
        .tro-rank-list { display: flex; flex-direction: column; gap: 8px; }
        .tro-rank-item {
            display: grid; grid-template-columns: 42px 34px minmax(0,1fr) 120px 96px;
            align-items: center; gap: 12px; padding: 10px 12px;
            border: 1px solid #e2e8f0; border-radius: 11px;
        }
        .tro-rank-item.me { border-color: #93c5fd; background: #f0f9ff; }
        .tro-rank-no { text-align: center; font-weight: 700; color: #94a3b8; font-size: 15px; }
        .tro-rank-no.t1 { color: #d97706; } .tro-rank-no.t2 { color: #64748b; } .tro-rank-no.t3 { color: #b45309; }
        .tro-avatar { width: 32px; height: 32px; border-radius: 50%; background: #e0e7ff; display: flex; align-items: center; justify-content: center; font-size: 13px; font-weight: 700; color: #4338ca; }
        .tro-rank-name { font-size: 14px; font-weight: 600; color: #0f172a; }
        .tro-rank-name small { display: block; font-size: 11.5px; color: #94a3b8; font-weight: 400; margin-top: 2px; }
        .tro-bar-wrap { height: 6px; background: #e2e8f0; border-radius: 99px; overflow: hidden; }
        .tro-bar { height: 100%; background: #22c55e; border-radius: 99px; }
        .tro-rank-val { text-align: right; font-size: 14px; font-weight: 700; color: #0f172a; }
        .tro-rank-val small { font-size: 11px; color: #94a3b8; font-weight: 400; margin-left: 3px; }
        .tro-empty { text-align: center; color: #94a3b8; font-size: 13px; padding: 26px 0; }
        .tro-note { margin-top: 12px; font-size: 12.5px; color: #64748b; line-height: 1.7; }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
<div class="tro-shell">
    <div class="tro-entries">
        <a class="tro-entry active" href="typeraloud.aspx" title="入门">入门</a>
        <a class="tro-entry en" href="myfinger.aspx" title="英文">英文</a>
        <a class="tro-entry py" href="mychinese.aspx" title="拼音">拼音</a>
        <a class="tro-entry cn" href="mytype.aspx" title="中文">中文</a>
    </div>

    <div class="tro-resume">
        <div>
            <div class="t">继续学习</div>
            <div class="s" id="troResumeTitle">正在读取上次进度…</div>
        </div>
        <button type="button" id="troResumeBtn" onclick="troResumeGo()">▶ 继续</button>
    </div>

    <div class="tro-tabs">
        <button type="button" class="active" data-tab="practice" onclick="troGo('practice')">练习台</button>
        <button type="button" data-tab="progress" onclick="troGo('progress')">我的进度</button>
        <button type="button" data-tab="rank" onclick="troGo('rank')">排行榜</button>
    </div>

    <div class="tro-view active" id="viewPractice">
        <asp:Literal ID="LitBody" runat="server" />
    </div>

    <div class="tro-view" id="viewProgress">
        <div class="tro-card">
            <h3>课程进度 · 共 240 课</h3>
            <p class="sub" id="troProgressSummary">正在读取进度…</p>
            <div class="tro-grid" id="troGrid"></div>
            <div class="tro-legend">
                <span><i style="background:#22c55e"></i>已掌握（本课全部词达标）</span>
                <span><i style="background:#f59e0b"></i>学习中</span>
                <span><i style="background:#e2e8f0"></i>未开始</span>
            </div>
            <div class="tro-note">
                掌握口径沿用 TypeAloud：一个词连续两次干净通过（cleanStreak ≥ 2）才算掌握；本课所有词都掌握，这一课才算完成。
            </div>
        </div>
    </div>

    <div class="tro-view" id="viewRank">
        <div class="tro-card">
            <h3>入门 · 盲打榜</h3>
            <p class="sub">速度单位：英文词/分，与「中文输入擂台」的字/分不是同一口径。</p>
            <div class="tro-rank-controls">
                <div class="tro-seg" id="troMetricSeg">
                    <button type="button" class="active" data-metric="progress" onclick="troSetMetric('progress')">进度</button>
                    <button type="button" data-metric="speed" onclick="troSetMetric('speed')">速度</button>
                    <button type="button" data-metric="acc" onclick="troSetMetric('acc')">正确率</button>
                </div>
                <div class="tro-seg" id="troScopeSeg">
                    <button type="button" data-scope="class" onclick="troSetScope('class')">班级</button>
                    <button type="button" data-scope="grade" onclick="troSetScope('grade')">年级</button>
                    <button type="button" class="active" data-scope="school" onclick="troSetScope('school')">校级</button>
                </div>
            </div>
            <div class="tro-rank-list" id="troRankList"><div class="tro-empty">加载中…</div></div>
            <div class="tro-note" id="troRankNote"></div>
        </div>
    </div>
</div>

<asp:Literal ID="LitConfig" runat="server" />
<script src="<%= ResolveUrl("~/student/typeraloud/vendor/vkeyboardhand/vkeyboardhand.umd.js") %>?v=131"></script>
<script src="<%= ResolveUrl("~/student/typeraloud/keyboard.js") %>?v=91"></script>
<script src="<%= ResolveUrl("~/student/typeraloud/curriculum-data.js") %>?v=91"></script>
<script src="<%= ResolveUrl("~/student/typeraloud/app.js") %>?v=139"></script>
<script type="text/javascript">
    var TRO_METRIC = 'progress';
    var TRO_SCOPE = 'school';
    var TRO_PROGRESS = null;

    function troSetTab(name) {
        var btns = document.querySelectorAll('.tro-tabs button');
        for (var i = 0; i < btns.length; i++) {
            btns[i].className = (btns[i].getAttribute('data-tab') === name) ? 'active' : '';
        }
    }

    function troShowView(id) {
        var vs = document.querySelectorAll('.tro-view');
        for (var i = 0; i < vs.length; i++) {
            vs[i].className = (vs[i].id === id) ? 'tro-view active' : 'tro-view';
        }
    }

    function troGo(name) {
        troSetTab(name);
        if (name === 'progress') {
            troShowView('viewProgress');
            troLoadProgress(troRenderGrid);
        } else if (name === 'rank') {
            troShowView('viewRank');
            troLoadRank();
        } else {
            troShowView('viewPractice');
            window.scrollTo({ top: 0, behavior: 'smooth' });
        }
    }

    function troLoadProgress(cb) {
        if (TRO_PROGRESS) { if (cb) cb(); return; }
        fetch(window.LS_ASHX + '?action=load&_=' + Date.now())
            .then(function (r) { return r.json(); })
            .then(function (d) {
                TRO_PROGRESS = (d && d.progress) ? d.progress : {};
                if (cb) cb();
            })
            .catch(function () { TRO_PROGRESS = {}; if (cb) cb(); });
    }

    function troLessonState(entry, words) {
        if (!entry || !entry.words) return 'todo';
        var keys = Object.keys(entry.words);
        if (!keys.length) return 'todo';
        var all = words.length > 0;
        for (var i = 0; i < words.length; i++) {
            var w = entry.words[words[i]];
            if (!w || !w.mastered) { all = false; break; }
        }
        return all ? 'done' : 'part';
    }

    function troRenderGrid() {
        var grid = document.getElementById('troGrid');
        if (!grid) return;
        var doneLessons = 0, doingLessons = 0;
        var html = '';
        for (var li = 0; li < LEVELS.length; li++) {
            var lv = LEVELS[li];
            var dots = '', done = 0, part = 0;
            for (var i = 0; i < lv.lessons.length; i++) {
                var lesson = lv.lessons[i];
                var st = troLessonState(TRO_PROGRESS[lv.id + ':' + lesson.id], lesson.words || []);
                if (st === 'done') { done++; doneLessons++; }
                else if (st === 'part') { part++; doingLessons++; }
                dots += '<span class="tro-dot ' + (st === 'done' ? 'done' : (st === 'part' ? 'part' : '')) + '"></span>';
            }
            var pct = Math.round(done / lv.lessons.length * 100);
            html += '<div class="tro-level' + (part > 0 ? ' cur' : '') + '">'
                + '<div class="hd"><b>第 ' + lv.id + ' 级 · ' + lv.title + '</b><span>' + pct + '%</span></div>'
                + '<div class="tro-dots">' + dots + '</div>'
                + '<div class="ft">已掌握 ' + done + ' / ' + lv.lessons.length + ' 课</div>'
                + '</div>';
        }
        grid.innerHTML = html;
        var total = (window.LS_ACTIVE_LESSONS || 240);
        document.getElementById('troProgressSummary').innerHTML =
            '已掌握 <b style="color:#16a34a">' + doneLessons + '</b> 课 ｜ 学习中 <b style="color:#d97706">'
            + doingLessons + '</b> 课 ｜ 未开始 ' + Math.max(0, total - doneLessons - doingLessons) + ' 课';
    }

    function troSetMetric(m) {
        TRO_METRIC = m;
        var btns = document.querySelectorAll('#troMetricSeg button');
        for (var i = 0; i < btns.length; i++) btns[i].className = (btns[i].getAttribute('data-metric') === m) ? 'active' : '';
        troLoadRank();
    }

    function troSetScope(s) {
        TRO_SCOPE = s;
        var btns = document.querySelectorAll('#troScopeSeg button');
        for (var i = 0; i < btns.length; i++) btns[i].className = (btns[i].getAttribute('data-scope') === s) ? 'active' : '';
        troLoadRank();
    }

    function troLoadRank() {
        var box = document.getElementById('troRankList');
        box.innerHTML = '<div class="tro-empty">加载中…</div>';
        var notes = {
            progress: '进度 = 已掌握课数（本课全部单词连续两次打对才算掌握）。',
            speed: '速度 = 最佳 WPM（英文词/分）。',
            acc: '正确率 = 各课首击正确率的平均；累计完成 ≥3 行才进榜。'
        };
        document.getElementById('troRankNote').textContent = notes[TRO_METRIC] || '';

        fetch(window.LS_ASHX + '?action=board&scope=' + encodeURIComponent(TRO_SCOPE)
            + '&metric=' + encodeURIComponent(TRO_METRIC) + '&_=' + Date.now())
            .then(function (r) { return r.json(); })
            .then(function (d) {
                var list = (d && d.ok) ? d.list : [];
                if (!list || !list.length) {
                    box.innerHTML = '<div class="tro-empty">还没有人上榜，练几行就能进来。</div>';
                    return;
                }
                var key = TRO_METRIC === 'speed' ? 'wpm' : (TRO_METRIC === 'acc' ? 'acc' : 'lessons');
                var units = { progress: '课', speed: '词/分', acc: '%' };
                var max = 1;
                for (var i = 0; i < list.length; i++) { if (Number(list[i][key]) > max) max = Number(list[i][key]); }
                var html = '';
                for (var j = 0; j < list.length; j++) {
                    var r = list[j], v = Number(r[key]) || 0;
                    var w = Math.max(6, Math.round(v / max * 100));
                    var noCls = j === 0 ? ' t1' : (j === 1 ? ' t2' : (j === 2 ? ' t3' : ''));
                    var no = j === 0 ? '1' : (j === 1 ? '2' : (j === 2 ? '3' : String(j + 1)));
                    var mine = (r.snum === (window.LS_STUDENT || {}).snum);
                    html += '<div class="tro-rank-item' + (mine ? ' me' : '') + '">'
                        + '<div class="tro-rank-no' + noCls + '">' + no + '</div>'
                        + '<div class="tro-avatar">' + (r.name || '?').charAt(0) + '</div>'
                        + '<div class="tro-rank-name">' + (r.name || r.snum)
                        + (mine ? ' <span style="font-size:11px;color:#2563eb">（我）</span>' : '')
                        + '<small>' + r.grade + ' 年级 ' + r.class + ' 班</small></div>'
                        + '<div class="tro-bar-wrap"><div class="tro-bar" style="width:' + w + '%"></div></div>'
                        + '<div class="tro-rank-val">' + v + '<small>' + (units[TRO_METRIC] || '') + '</small></div>'
                        + '</div>';
                }
                box.innerHTML = html;
            })
            .catch(function () {
                box.innerHTML = '<div class="tro-empty">网络错误，请稍后重试。</div>';
            });
    }

    // ---------- 继续学习 ----------
    var TRO_NEXT = null;          // 「继续」当前指向的课
    var TRO_USER_PICKED = false;  // 学生手动改过下拉后，不再自动覆盖

    function troFindLevel(levelId) {
        for (var i = 0; i < LEVELS.length; i++) {
            if (LEVELS[i].id === levelId) return LEVELS[i];
        }
        return null;
    }

    function troFindLesson(level, lessonId) {
        if (!level || !level.lessons) return null;
        for (var i = 0; i < level.lessons.length; i++) {
            if (level.lessons[i].id === lessonId) return level.lessons[i];
        }
        return null;
    }

    // 按课程顺序找第一个还没掌握的课（断点续学）
    function troNextTarget() {
        if (typeof LEVELS === 'undefined' || !LEVELS || !LEVELS.length) return null;
        var prog = TRO_PROGRESS || {};
        for (var i = 0; i < LEVELS.length; i++) {
            var lv = LEVELS[i];
            var lessons = lv.lessons || [];
            for (var j = 0; j < lessons.length; j++) {
                var les = lessons[j];
                if (troLessonState(prog[lv.id + ':' + les.id], les.words || []) !== 'done') {
                    return { levelId: lv.id, lessonId: les.id, level: lv, lesson: les };
                }
            }
        }
        return null;
    }

    function troLabel(t) {
        if (!t) return '课程已全部完成';
        // 与原版 startLesson 的标题口径一致：用级别标题，不用单课标题
        var title = (t.level && t.level.title) ? t.level.title : '';
        return '第 ' + t.levelId + ' 级 · 第 ' + t.lessonId + ' 课' + (title ? '：' + title : '');
    }

    function troSetResumeLabel(text) {
        var el = document.getElementById('troResumeTitle');
        if (el) el.textContent = text;
    }

    function troApplyResume() {
        troLoadProgress(function () {
            var t = troNextTarget();
            if (!t) {
                // 全部通关：回到第一课重练
                var lv0 = LEVELS[0];
                var les0 = (lv0 && lv0.lessons) ? lv0.lessons[0] : null;
                if (!lv0 || !les0) return;
                t = { levelId: lv0.id, lessonId: les0.id, level: lv0, lesson: les0 };
            }
            TRO_NEXT = t;
            // 「继续学习」永远显示真正的断点，不随下拉框变化 ——
            // 它是「上次练到哪」，下拉只是「我想练哪一课」，两者不能混。
            troSetResumeLabel(troLabel(t));
            // 页面刚进来时把下拉定位到断点课；学生自己改过就不覆盖
            if (!TRO_USER_PICKED) {
                var lvSel = document.getElementById('levelSelect');
                var lsSel = document.getElementById('lessonSelect');
                if (lvSel) lvSel.value = t.levelId;
                if (typeof populateLessonSelectForLevel === 'function') {
                    populateLessonSelectForLevel(t.levelId);
                }
                if (lsSel) lsSel.value = t.lessonId;
            }
        });
    }

    // 下拉只表示「我想练哪一课」，不改「继续学习」显示的断点
    function troOnSelectChange() {
        TRO_USER_PICKED = true;
    }

    // 点「继续」= 重新拉一次进度、定位到真正的断点课并开始
    function troResumeGo() {
        TRO_PROGRESS = null;   // 强制重拉，避免刚练完的课还算「未完成」
        troLoadProgress(function () {
            var t = troNextTarget() || TRO_NEXT;
            if (!t) {
                var lv0 = LEVELS[0];
                var les0 = (lv0 && lv0.lessons) ? lv0.lessons[0] : null;
                if (lv0 && les0) t = { levelId: lv0.id, lessonId: les0.id, level: lv0, lesson: les0 };
            }
            if (!t) return;
            TRO_NEXT = t;
            troSetResumeLabel(troLabel(t));

            // 下拉同步到断点课（学生看到的就是马上要打的那课）
            var lvSel = document.getElementById('levelSelect');
            var lsSel = document.getElementById('lessonSelect');
            if (lvSel) lvSel.value = t.levelId;
            if (typeof populateLessonSelectForLevel === 'function') {
                populateLessonSelectForLevel(t.levelId);
            }
            if (lsSel) lsSel.value = t.lessonId;

            troShowView('viewPractice');
            troSetTab('practice');

            if (typeof startLesson === 'function') {
                var hasState = (typeof state !== 'undefined');
                var sameLesson = hasState && state.levelId === t.levelId && state.lessonId === t.lessonId;
                if (sameLesson && state.active) {
                    // 正在练习这节课 —— 不重开，避免洗牌丢进度
                } else if (sameLesson && state.paused && typeof resumeLesson === 'function') {
                    resumeLesson();
                } else {
                    startLesson(t.levelId, t.lessonId);
                }
            }

            var box = document.getElementById('viewPractice');
            if (box && box.scrollIntoView) {
                try { box.scrollIntoView({ behavior: 'smooth', block: 'start' }); }
                catch (e) { box.scrollIntoView(); }
            }
        });
    }

    window.addEventListener('load', function () {
        troApplyResume();
        setTimeout(troApplyResume, 1500);

        var lvSel = document.getElementById('levelSelect');
        var lsSel = document.getElementById('lessonSelect');
        if (lvSel) lvSel.addEventListener('change', troOnSelectChange);
        if (lsSel) lsSel.addEventListener('change', troOnSelectChange);

        // 兜底：母版环境里元素可能在 init() 绑定之后被替换，导致点击无响应。
        // 先移除 init 里的监听，再用 onclick 挂一次，避免一次点击触发两次。
        var b = document.getElementById('startBtn');
        if (b) {
            b.removeEventListener('click', toggleStartPause);
            b.onclick = function (ev) {
                if (ev) ev.preventDefault();
                toggleStartPause();
            };
        }
    });
</script>
</asp:Content>
