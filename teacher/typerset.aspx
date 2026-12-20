<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher"  AutoEventWireup="true" CodeFile="typerset.aspx.cs" Inherits="Teacher_typerset" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/typing-admin.css" rel="stylesheet" />
    <link href="../css/theme/teacher/typing-course.css" rel="stylesheet" />
    <style type="text/css">
        .typing-article-set-page {
            --typing-admin-page-bg: linear-gradient(180deg, #f8fafc 0%, #eef6ff 100%);
            --typing-admin-hero-bg: linear-gradient(135deg, #0f766e 0%, #0f9b8e 55%, #22c55e 100%);
            --typing-admin-hero-shadow: 0 22px 45px -28px rgba(15, 118, 110, 0.72);
            --typing-admin-primary-bg: #0f766e;
            --typing-admin-primary-hover: #0d675f;
            --typing-admin-primary-shadow: 0 14px 24px -18px rgba(15, 118, 110, 0.85);
            --typing-admin-secondary-border: #99f6e4;
            --typing-admin-secondary-bg: #ecfeff;
            --typing-admin-secondary-hover: #cffafe;
            --typing-admin-secondary-fg: #115e59;
        }

        /* 年级切换条 */
        .ts-grades { display: flex; flex-wrap: wrap; gap: 6px; margin: 0 0 14px; }
        .ts-grade {
            padding: 7px 16px; border: 1px solid #e2e8f0; background: #fff; border-radius: 10px;
            font-size: 13.5px; font-weight: 700; color: #475569; cursor: pointer; line-height: 1.2;
        }
        .ts-grade:hover { border-color: #99f6e4; color: #0f766e; }
        .ts-grade.on { background: #0f766e; border-color: #0f766e; color: #fff; box-shadow: 0 8px 18px -12px rgba(15,118,110,.9); }

        /* 状态一句话 */
        .ts-stat { display: flex; align-items: center; gap: 10px; flex-wrap: wrap;
                   padding: 10px 14px; margin: 0 0 14px; border-radius: 12px;
                   background: #f0fdfa; border: 1px solid #99f6e4; font-size: 13px; color: #115e59; }
        .ts-stat b { font-weight: 800; }
        .ts-stat .ts-pill { padding: 2px 9px; border-radius: 999px; background: #0f766e; color: #fff;
                            font-size: 11.5px; font-weight: 700; letter-spacing: .5px; }
        .ts-stat .ts-pill.gray { background: #e2e8f0; color: #475569; }

        /* 级别卡片 */
        .ts-cards { display: grid; grid-template-columns: repeat(auto-fill, minmax(210px, 1fr)); gap: 12px; }
        .ts-card {
            position: relative; padding: 16px 18px 14px; border-radius: 14px;
            border: 2px solid #e2e8f0; background: #fff; cursor: pointer;
            transition: border-color .15s, box-shadow .15s, transform .12s;
            min-height: 104px; box-sizing: border-box;
        }
        .ts-card:hover { border-color: #cbd5e1; box-shadow: 0 10px 22px -18px rgba(15,23,42,.5); }
        .ts-card.on { border-color: #0f9b8e; background: linear-gradient(180deg, #f0fdfa 0%, #ffffff 70%); }
        .ts-card.off { opacity: .78; }
        .ts-card .ts-short {
            position: absolute; top: 12px; right: 14px; font-size: 11.5px; font-weight: 800;
            padding: 2px 8px; border-radius: 999px; background: #f1f5f9; color: #64748b; letter-spacing: .5px;
        }
        .ts-card.on .ts-short { background: #ccfbf1; color: #0f766e; }
        .ts-card .ts-title { font-size: 15.5px; font-weight: 800; color: #0f172a; margin: 0 0 6px; padding-right: 40px; }
        .ts-card .ts-meta { font-size: 12.5px; color: #64748b; line-height: 1.6; }
        .ts-card .ts-state { margin-top: 10px; font-size: 12.5px; font-weight: 700; color: #94a3b8; }
        .ts-card.on .ts-state { color: #0f766e; }

        .ts-msg { margin: 12px 0 0; font-size: 12.5px; color: #64748b; min-height: 18px; }
        .ts-msg.err { color: #dc2626; }
        .ts-msg.ok { color: #0f766e; }

        .ts-foot { margin: 16px 0 0; font-size: 12.5px; color: #64748b; line-height: 1.85; }
        .ts-foot code { background: #f1f5f9; padding: 1px 5px; border-radius: 4px; }
    </style>
    <div class="typing-admin-page typing-article-set-page">
        <div class="typing-admin-shell">
            <section class="typing-admin-hero">
                <div class="typing-admin-hero-content">
                    <div class="typing-admin-eyebrow">Typing Practice</div>
                    <h1 class="typing-admin-title">打字设置</h1>
                    <p class="typing-admin-subtitle">按年级开放中文文章课文级别与英文词库级别，点一下卡片就保存；中文默认本年级上下册和经典短文，英文默认全部内置级别。</p>
                </div>
            </section>

            <div class="troc-nav">
                <a href="typer.aspx">中文文章</a>
                <a href="typechinese.aspx">拼音词语</a>
                <a href="typeenglish.aspx">英文单词</a>
                <a href="typerset.aspx" class="active">打字设置</a>
            </div>

            <section class="typing-admin-panel">
                <div class="typing-admin-toolbar">
                    <div>
                        <h2 class="typing-admin-section-title">开放哪些级别</h2>
                        <p class="typing-admin-section-desc">点亮 = 任教班级的学生能看到并练习该册课文；再点一次即可关闭。仅对当前教师生效，改完立刻生效。</p>
                    </div>
                </div>

                <div id="tsGrades" class="ts-grades"></div>
                <div id="tsStat" class="ts-stat">正在读取…</div>
                <div id="tsCards" class="ts-cards"></div>
                <div id="tsMsg" class="ts-msg"></div>
            </section>

            <section class="typing-admin-actions">
                <div class="typing-admin-action-row">
                    <button type="button" id="tsReset" class="typing-admin-btn typing-admin-btn--secondary">恢复默认</button>
                    <button type="button" id="tsAll" class="typing-admin-btn typing-admin-btn--secondary">全部开放</button>
                    <a href="typer.aspx" class="typing-admin-btn typing-admin-btn--primary">返回文章列表</a>
                </div>
            </section>

            <section class="typing-admin-panel" style="margin-top:24px">
                <div class="typing-admin-toolbar">
                    <div>
                        <h2 class="typing-admin-section-title">英文词库开放级别</h2>
                        <p class="typing-admin-section-desc">点亮 = 该年级学生在 myfinger.aspx「词库跟打」中能看到对应级别下已启用的词表；再点一次即可关闭。仅对当前教师生效，改完立刻生效。</p>
                    </div>
                </div>

                <div id="tsEnStat" class="ts-stat">正在读取…</div>
                <div id="tsEnCards" class="ts-cards"></div>
                <div id="tsEnMsg" class="ts-msg"></div>
                <div class="typing-admin-action-row" style="margin-top:14px;display:flex;gap:10px;flex-wrap:wrap;">
                    <button type="button" id="tsEnReset" class="typing-admin-btn typing-admin-btn--secondary">恢复默认</button>
                    <button type="button" id="tsEnAll" class="typing-admin-btn typing-admin-btn--secondary">全部开放</button>
                    <a href="typeenglish.aspx" class="typing-admin-btn typing-admin-btn--secondary">管理英文单词</a>
                </div>
            </section>

            <p class="ts-foot">
                中文默认推荐 = <code>本年级上册 + 下册 + 经典短文</code>（初中默认六年级上册 + 下册 + 经典短文），所以新班级什么都不用设置就能用；也可以自由勾选或取消任意级别。<br />
                英文词库默认开放全部内置级别（小学 / 中考 / 高考 / 编程），自定义级别需要手动点亮；恢复默认会回到内置级别。<br />
                这里的设置<b>按教师个人生效</b>：只作用于当前教师所教班级（同一年级多个班共用一份设置），其他教师互不影响。<br />
                「全部开放」会把题库中的全部级别、所有课文/词表都放给学生，一般不建议在低年级使用。
            </p>
        </div>
    </div>
    <asp:HiddenField ID="HidGrades" runat="server" ClientIDMode="Static" />
    <script type="text/javascript">
    (function () {
        var API = 'typersetapi.ashx';
        var GRADES = [];
        var cur = 1;
        var state = { levels: '', all: false, isDefault: true, items: [] };

        function $(id) { return document.getElementById(id); }
        function cn(n) { return ['', '一', '二', '三', '四', '五', '六', '七', '八', '九'][n] || (n + '年级'); }

        function buildGrades() {
            var el = $('HidGrades');
            var raw = el ? (el.value || '') : '';
            try { GRADES = JSON.parse(raw); } catch (e) { GRADES = []; }
            if (!GRADES || !GRADES.length) GRADES = [1, 2, 3, 4, 5, 6, 7, 8, 9];
            cur = parseInt(GRADES[0], 10);
            var box = $('tsGrades');
            box.innerHTML = '';
            for (var i = 0; i < GRADES.length; i++) {
                var g = parseInt(GRADES[i], 10);
                var b = document.createElement('button');
                b.type = 'button';
                b.className = 'ts-grade' + (g === cur ? ' on' : '');
                b.setAttribute('data-grade', g);
                b.textContent = cn(g) + '年级';
                box.appendChild(b);
            }
            box.onclick = function (ev) {
                var t = ev.target;
                while (t && t !== box && !t.getAttribute('data-grade')) t = t.parentNode;
                if (!t || t === box) return;
                var g = parseInt(t.getAttribute('data-grade'), 10);
                if (g === cur) return;
                cur = g;
                var list = box.getElementsByTagName('button');
                for (var k = 0; k < list.length; k++) {
                    list[k].className = 'ts-grade' + (parseInt(list[k].getAttribute('data-grade'), 10) === cur ? ' on' : '');
                }
                load();
                loadEn();
            };
        }

        function msg(t, cls) {
            var el = $('tsMsg');
            el.textContent = t || '';
            el.className = 'ts-msg' + (cls ? ' ' + cls : '');
        }

        function load() {
            msg('正在读取…');
            fetch(API + '?action=get&grade=' + cur + '&t=' + Date.now(), { credentials: 'same-origin' })
                .then(function (r) { return r.json(); })
                .then(function (d) {
                    if (!d || !d.ok) throw new Error((d && d.msg) ? d.msg : '读取失败');
                    apply(d);
                    msg('');
                })
                .catch(function (e) {
                    var s = $('tsStat');
                    if (s) s.innerHTML = '<span class="ts-pill gray">未读取</span><span>级别读取失败，请刷新页面。</span>';
                    msg('读取失败：' + e.message, 'err');
                });
        }

        function apply(d) {
            state.levels = d.levels || '';
            state.all = !!d.all;
            state.isDefault = !!d.isDefault;
            state.items = d.items || [];
            render();
        }

        function render() {
            var items = state.items || [];
            var total = 0, onNames = [];
            var box = $('tsCards');
            box.innerHTML = '';
            for (var i = 0; i < items.length; i++) {
                var it = items[i];
                if (it.on) { total += (it.count || 0); onNames.push(it.title); }

                var card = document.createElement('div');
                card.className = 'ts-card ' + (it.on ? 'on' : 'off');
                card.setAttribute('data-level', it.level);
                card.innerHTML = '<span class="ts-short">' + it.short + '</span>'
                    + '<div class="ts-title">' + it.title + '</div>'
                    + '<div class="ts-meta">共 ' + (it.count || 0) + ' 课' + (it.recommended ? ' · 默认推荐' : '') + '</div>'
                    + '<div class="ts-state">' + (it.on ? '✓ 已开放' : '已关闭') + '</div>';
                box.appendChild(card);
            }
            box.onclick = function (ev) {
                var t = ev.target;
                while (t && t !== box && !t.getAttribute('data-level')) t = t.parentNode;
                if (!t || t === box) return;
                toggle(parseInt(t.getAttribute('data-level'), 10));
            };

            var stat = $('tsStat');
            if (state.all) {
                stat.innerHTML = '<span class="ts-pill">全部开放</span>'
                    + '<span>' + cn(cur) + '年级学生可以看到<b>全部 ' + items.length + ' 个级别</b>的所有课文，共 ' + total + ' 课。</span>';
            } else {
                var tag = state.isDefault ? '<span class="ts-pill gray">默认</span>' : '<span class="ts-pill">已自定义</span>';
                stat.innerHTML = tag + '<span><b>' + cn(cur) + '年级</b>当前开放：'
                    + (onNames.length ? onNames.join(' ＋ ') : '无')
                    + '，共 <b>' + total + '</b> 课。</span>';
            }
        }

        function toggle(lv) {
            var items = state.items || [];
            var on = [];
            var i;
            if (state.all) {
                // 从「全部开放」退回：只保留没点的那几册
                for (i = 0; i < items.length; i++) {
                    if (parseInt(items[i].level, 10) !== lv) on.push(items[i].level);
                }
            } else {
                var was = false;
                for (i = 0; i < items.length; i++) {
                    if (parseInt(items[i].level, 10) === lv) was = !!items[i].on;
                    else if (items[i].on) on.push(items[i].level);
                }
                if (!was) on.push(lv);
            }
            if (!on.length) { doReset(); return; }
            save(on.join(','));
        }

        function save(levels) {
            msg('正在保存…');
            fetch(API + '?action=save', {
                method: 'POST', credentials: 'same-origin',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ grade: cur, levels: levels })
            }).then(function (r) { return r.json(); }).then(function (d) {
                if (!d || !d.ok) throw new Error((d && d.msg) ? d.msg : '保存失败');
                apply(d);
                msg('已保存，学生端刷新页面即可看到。', 'ok');
            }).catch(function (e) { msg('保存失败：' + e.message, 'err'); });
        }

        function doReset() {
            msg('正在恢复默认…');
            fetch(API + '?action=reset', {
                method: 'POST', credentials: 'same-origin',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ grade: cur })
            }).then(function (r) { return r.json(); }).then(function (d) {
                if (!d || !d.ok) throw new Error((d && d.msg) ? d.msg : '恢复失败');
                apply(d);
                msg('已恢复默认：本年级上册 + 下册 + 经典短文。', 'ok');
            }).catch(function (e) { msg('恢复失败：' + e.message, 'err'); });
        }

        // ===== 英文词库开放设置 =====
        var enState = { levels: '', all: false, isDefault: true, items: [] };

        function enMsg(t, cls) {
            var el = $('tsEnMsg');
            if (!el) return;
            el.textContent = t || '';
            el.className = 'ts-msg' + (cls ? ' ' + cls : '');
        }

        function loadEn() {
            enMsg('正在读取…');
            fetch(API + '?action=englishget&grade=' + cur + '&t=' + Date.now(), { credentials: 'same-origin' })
                .then(function (r) { return r.json(); })
                .then(function (d) {
                    if (!d || !d.ok) throw new Error((d && d.msg) ? d.msg : '读取失败');
                    enApply(d);
                    enMsg('');
                })
                .catch(function (e) {
                    var s = $('tsEnStat');
                    if (s) s.innerHTML = '<span class="ts-pill gray">未读取</span><span>英文词库读取失败，请刷新页面。</span>';
                    enMsg('读取失败：' + e.message, 'err');
                });
        }

        function enApply(d) {
            enState.levels = d.levels || '';
            enState.all = !!d.all;
            enState.isDefault = !!d.isDefault;
            enState.items = d.items || [];
            enRender();
        }

        function enRender() {
            var items = enState.items || [];
            var onTotal = 0, wordTotal = 0, onNames = [];
            var box = $('tsEnCards');
            box.innerHTML = '';
            for (var i = 0; i < items.length; i++) {
                var it = items[i];
                if (it.on) { onTotal += (it.lists || 0); wordTotal += (it.count || 0); onNames.push(it.title); }

                var card = document.createElement('div');
                card.className = 'ts-card ' + (it.on ? 'on' : 'off');
                card.setAttribute('data-level', it.level);
                card.innerHTML = '<span class="ts-short">' + it.short + '</span>'
                    + '<div class="ts-title">' + it.title + '</div>'
                    + '<div class="ts-meta">启用 ' + (it.lists || 0) + ' 个词表 / ' + (it.count || 0) + ' 个单词' + (it.recommended ? ' · 默认推荐' : '') + '</div>'
                    + '<div class="ts-state">' + (it.on ? '✓ 已开放' : '已关闭') + '</div>';
                box.appendChild(card);
            }
            box.onclick = function (ev) {
                var t = ev.target;
                while (t && t !== box && !t.getAttribute('data-level')) t = t.parentNode;
                if (!t || t === box) return;
                enToggle(parseInt(t.getAttribute('data-level'), 10));
            };

            var stat = $('tsEnStat');
            if (enState.all) {
                stat.innerHTML = '<span class="ts-pill">全部开放</span>'
                    + '<span>' + cn(cur) + '年级学生可以看到<b>全部 ' + items.length + ' 个英文级别</b>，共启用 ' + onTotal + ' 个词表 / ' + wordTotal + ' 个单词。</span>';
            } else {
                var tag = enState.isDefault ? '<span class="ts-pill gray">默认</span>' : '<span class="ts-pill">已自定义</span>';
                stat.innerHTML = tag + '<span><b>' + cn(cur) + '年级</b>当前开放：'
                    + (onNames.length ? onNames.join(' ＋ ') : '无')
                    + '，共启用 <b>' + onTotal + '</b> 个词表 / <b>' + wordTotal + '</b> 个单词。</span>';
            }
        }

        function enToggle(lv) {
            var items = enState.items || [];
            var on = [];
            var i;
            if (enState.all) {
                for (i = 0; i < items.length; i++) {
                    if (parseInt(items[i].level, 10) !== lv) on.push(items[i].level);
                }
            } else {
                var was = false;
                for (i = 0; i < items.length; i++) {
                    if (parseInt(items[i].level, 10) === lv) was = !!items[i].on;
                    else if (items[i].on) on.push(items[i].level);
                }
                if (!was) on.push(lv);
            }
            if (!on.length) { enDoReset(); return; }
            enSave(on.join(','));
        }

        function enSave(levels) {
            enMsg('正在保存…');
            fetch(API + '?action=englishsave', {
                method: 'POST', credentials: 'same-origin',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ grade: cur, levels: levels })
            }).then(function (r) { return r.json(); }).then(function (d) {
                if (!d || !d.ok) throw new Error((d && d.msg) ? d.msg : '保存失败');
                enApply(d);
                enMsg('已保存，学生端刷新页面即可看到。', 'ok');
            }).catch(function (e) { enMsg('保存失败：' + e.message, 'err'); });
        }

        function enDoReset() {
            enMsg('正在恢复默认…');
            fetch(API + '?action=englishreset', {
                method: 'POST', credentials: 'same-origin',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ grade: cur })
            }).then(function (r) { return r.json(); }).then(function (d) {
                if (!d || !d.ok) throw new Error((d && d.msg) ? d.msg : '恢复失败');
                enApply(d);
                enMsg('已恢复默认：开放全部内置英文级别。', 'ok');
            }).catch(function (e) { enMsg('恢复失败：' + e.message, 'err'); });
        }

        buildGrades();
        load();
        loadEn();
        $('tsReset').onclick = doReset;
        $('tsAll').onclick = function () {
            if (!confirm('全部开放会把题库中全部 ' + (state.items.length || '') + ' 个级别的课文都给学生，确定吗？')) return;
            save('*');
        };
        $('tsEnReset').onclick = enDoReset;
        $('tsEnAll').onclick = function () {
            if (!confirm('全部开放会把题库中全部 ' + (enState.items.length || '') + ' 个英文级别（含自定义级别）都给学生，确定吗？')) return;
            enSave('*');
        };
    })();
    </script>
</asp:Content>
