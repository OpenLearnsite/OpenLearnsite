<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master"  StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="typechinese.aspx.cs" Inherits="Teacher_typechinese" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/typing-course.css" rel="stylesheet" />
    <div class="troc-wrap">
        <div class="troc-head">
            <h1>拼音词语管理</h1>
            <p>按「级-课程」管理拼音词语：复选框勾上 = 启用；词语点「编辑词语」就地改，一课的词语列表不超过
               <b>400 字</b>（约 40 个四字词语）；新增课挂在所选级别末尾。停用的课学生端不再出现。</p>
        </div>

        <div class="troc-nav">
            <a href="typer.aspx">中文文章</a>
            <a href="typechinese.aspx" class="active">拼音词语</a>
            <a href="typeenglish.aspx">英文单词</a>
            <a href="typerset.aspx">打字设置</a>
        </div>

        <div class="troc-toolbar">
            <span class="troc-stat" id="trocStat">正在读取课程…</span>
            <button type="button" class="troc-btn primary" id="BtnSave">保存修改</button>
            <button type="button" class="troc-btn" id="BtnAddToggle">＋ 新增课</button>
            <button type="button" class="troc-btn" id="BtnAddLevel">＋ 新增级别</button>
            <asp:Button ID="BtnAdd" runat="server" Text="词语添加" onclick="BtnAdd_Click" CssClass="troc-btn" />
            <asp:Button ID="BtnTypeSet" runat="server" Text="年级开放设置" onclick="BtnTypeSet_Click" CssClass="troc-btn" />
            <span class="troc-msg" id="trocMsg"></span>
        </div>

        <div class="troc-add" id="trocLevelBox" style="display:none">
            <h3>新增级别（级别号自动排在最后一级之后）</h3>
            <div class="troc-add-row">
                <label>级别标题</label>
                <input type="text" class="troc-in" id="trocLevelTitle" style="width:280px" maxlength="50" placeholder="例如：四年级词汇 / 成语积累" />
                <button type="button" class="troc-btn primary" id="BtnLevelSave">创建级别</button>
                <button type="button" class="troc-btn" id="BtnLevelCancel">取消</button>
            </div>
            <div class="troc-add-row"><span style="font-size:12px;color:#94a3b8">创建后用「＋ 新增课」往里加课；空级别（0 课）不计入学生列表。</span></div>
        </div>

        <div class="troc-levels" id="trocLevels"></div>

        <div class="troc-card">
            <table class="troc-table">
                <thead>
                    <tr>
                        <th style="width:46px"><input type="checkbox" class="troc-chk" id="trocAllChk" title="全选 = 本级全部课程启用；取消 = 整级停用（需点保存）" /></th>
                        <th style="width:60px">课号</th>
                        <th>标题</th>
                        <th style="width:70px">词数</th>
                        <th style="width:110px">词语</th>
                        <th style="width:110px">操作</th>
                    </tr>
                </thead>
                <tbody id="trocBody"></tbody>
            </table>
        </div>

        <div class="troc-add" id="trocAddBox" style="display:none">
            <h3>新增课（挂到第 <span id="trocAddLevel">1</span> 级）</h3>
            <div class="troc-add-row">
                <label>课号</label><input type="number" class="troc-in" id="trocAddLesson" style="width:70px" min="1" max="999" />
                <label>标题</label><input type="text" class="troc-in" id="trocAddTitle" style="width:240px" maxlength="100" placeholder="例如：三年级词汇 4" />
                <span class="troc-cnt" id="trocAddCnt">0 词 / 0 字</span>
            </div>
            <div class="troc-add-row">
                <label>词语</label>
                <textarea class="troc-words-ta" id="trocAddContent" style="max-width:780px;width:100%" placeholder="词语之间用中文逗号「，」分隔，一行不要写太长；例如：乌黑，活泼，春日"></textarea>
            </div>
            <div class="troc-add-row">
                <button type="button" class="troc-btn primary" id="BtnAddSave">保存新课</button>
                <button type="button" class="troc-btn" id="BtnAddCancel">取消</button>
            </div>
        </div>

        <div class="troc-note">
            · 勾选框改了立即记为待保存，点「保存修改」一次性提交。<br />
            · 一课 = 一组词语（同一主题/同一课），词语之间用「，」分隔，换行只是排版。<br />
            · 内置课不能删除，只能停用；后台新增的课可以删除。<br />
            · 停用的课学生端「选择词语」里不再出现，已产生的成绩保留。
        </div>
    </div>

<style type="text/css">
    .troc-cnt { font-size: 12px; color: #94a3b8; }
    .troc-cnt.over { color: #dc2626; font-weight: 700; }
    .troc-body-ta { width: 100%; min-width: 720px; min-height: 110px; padding: 8px 10px; border: 1px solid #93c5fd; border-radius: 8px;
                   font-size: 13px; line-height: 1.9; font-family: "Microsoft YaHei", serif; color: #0f172a; box-sizing: border-box; resize: vertical; }
    .troc-body-row td { background: #f8fafc; padding: 8px; }
    .troc-body-head { display: flex; align-items: center; gap: 10px; margin-bottom: 6px; font-size: 12px; color: #64748b; }
    .troc-body-head b { color: #0f172a; font-size: 12.5px; }
    .troc-body-head .sp { margin-left: auto; }
</style>

<script type="text/javascript">
    (function () {
        var API = 'typechineseapi.ashx';
        var MAXC = 400;
        var cfgMap = {};      // "l:les" -> {tid,level,lesson,title,content,status,custom}
        var dirty = {};       // 待保存项
        var curLevel = 1;
        var LEVELS = [];

        function $(id) { return document.getElementById(id); }
        function esc(s) {
            return String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
        }
        function keyOf(l, les) { return l + ':' + les; }
        function chars(s) { return String(s || '').replace(/\s/g, '').length; }
        // 词数：按中文/英文逗号、顿号、分号切分后计数
        function words(s) {
            var t = String(s || '').replace(/\s/g, '');
            if (!t) return 0;
            var arr = t.split(/[，,、;；]+/), n = 0;
            for (var i = 0; i < arr.length; i++) if (arr[i]) n++;
            return n;
        }
        function msg(t, isErr) {
            var el = $('trocMsg');
            el.textContent = t;
            el.className = 'troc-msg' + (isErr ? ' err' : '');
        }

        function loadConfig() {
            return fetch(API + '?action=course&t=' + Date.now(), { credentials: 'same-origin' })
                .then(function (r) { return r.json(); })
                .then(function (d) {
                    if (!d || !d.ok) throw new Error(d && d.msg ? d.msg : '加载失败');
                    LEVELS = d.levels || [];
                    cfgMap = {};
                    (d.list || []).forEach(function (c) { cfgMap[keyOf(c.level, c.lesson)] = c; });
                    if (!findLevel(curLevel) && LEVELS.length) curLevel = LEVELS[0].level;
                    renderLevels();
                    renderTable(curLevel);
                    renderStat();
                });
        }

        function findLevel(lv) {
            for (var i = 0; i < LEVELS.length; i++) if (LEVELS[i].level === lv) return LEVELS[i];
            return null;
        }
        function levelKeys(lv) {
            var keys = [];
            for (var k in cfgMap) if (cfgMap.hasOwnProperty(k) && cfgMap[k].level === lv) keys.push(k);
            return keys;
        }
        function renderStat() {
            var on = 0, total = 0;
            for (var k in cfgMap) {
                if (!cfgMap.hasOwnProperty(k)) continue;
                total++;
                if (cfgMap[k].status !== 0) on++;
            }
            $('trocStat').textContent = '启用 ' + on + ' / 共 ' + total + ' 课 · 待保存 ' + Object.keys(dirty).length + ' 项';
        }

        function renderLevels() {
            var html = '';
            for (var i = 0; i < LEVELS.length; i++) {
                var lv = LEVELS[i];
                var keys = levelKeys(lv.level);
                var on = 0;
                for (var j = 0; j < keys.length; j++) if (cfgMap[keys[j]].status !== 0) on++;
                html += '<span class="troc-level-wrap">'
                    + '<button type="button" class="troc-level' + (lv.level === curLevel ? ' active' : '') + '" data-level="' + lv.level + '">'
                    + '第 ' + lv.level + ' 级 ' + esc(lv.title) + '（' + on + '/' + keys.length + '）</button>'
                    + (lv.custom ? '<button type="button" class="troc-mini troc-level-del" data-level="' + lv.level + '" title="删除自定义级别（仅删除自己添加的课）">✕</button>' : '')
                    + '</span>';
            }
            var box = $('trocLevels');
            box.innerHTML = html;
            var btns = box.querySelectorAll('.troc-level');
            for (var b = 0; b < btns.length; b++) {
                btns[b].addEventListener('click', function () {
                    curLevel = Number(this.getAttribute('data-level')) || 1;
                    renderLevels();
                    renderTable(curLevel);
                });
            }
            var dels = box.querySelectorAll('.troc-level-del');
            for (var d2 = 0; d2 < dels.length; d2++) {
                dels[d2].addEventListener('click', function (ev) {
                    ev.stopPropagation();
                    var lv = Number(this.getAttribute('data-level'));
                    // 两级确认：第一次点只「上膛」，3 秒内再点一次才真删（防误触删掉整级）
                    if (this.getAttribute('data-arm') !== '1') {
                        var self = this;
                        var list = box.querySelectorAll('.troc-level-del');
                        for (var z = 0; z < list.length; z++) {
                            list[z].setAttribute('data-arm', '');
                            list[z].textContent = '✕';
                            list[z].style.color = '';
                        }
                        self.setAttribute('data-arm', '1');
                        self.textContent = '确认删除';
                        self.style.color = '#dc2626';
                        setTimeout(function () {
                            if (self.getAttribute('data-arm') === '1') {
                                self.setAttribute('data-arm', '');
                                self.textContent = '✕';
                                self.style.color = '';
                            }
                        }, 3000);
                        return;
                    }
                    delLevel(lv);
                });
            }
        }

        function renderTable(level) {
            var keys = levelKeys(level);
            keys.sort(function (a, b) { return cfgMap[a].lesson - cfgMap[b].lesson; });
            var html = '';
            for (var i = 0; i < keys.length; i++) {
                var c = cfgMap[keys[i]];
                var off = c.status === 0 ? ' troc-off' : '';
                var n = words(c.content);
                var over = chars(c.content) > MAXC ? ' style="color:#dc2626"' : '';
                html += '<tr class="troc-item' + off + '" data-key="' + keys[i] + '" data-tid="' + c.tid + '" data-custom="' + c.custom + '">'
                    + '<td><input type="checkbox" class="troc-chk troc-status" data-key="' + keys[i] + '"' + (c.status === 1 ? ' checked' : '') + ' /></td>'
                    + '<td class="troc-no">' + level + '-' + c.lesson + (c.custom ? ' <span style="color:#4338ca;font-size:11px">新</span>' : '') + '</td>'
                    + '<td><input type="text" class="troc-title troc-title-in" data-key="' + keys[i] + '" value="' + esc(c.title) + '" maxlength="100" /></td>'
                    + '<td class="troc-no"' + over + '>' + n + '</td>'
                    + '<td><button type="button" class="troc-words-btn troc-body-btn" data-key="' + keys[i] + '">编辑词语</button></td>'
                    + '<td>' + (c.canDel ? '<button type="button" class="troc-mini troc-del" data-key="' + keys[i] + '">删除</button>' : '') + '</td></tr>';
            }
            if (!keys.length) {
                html = '<tr><td colspan="6" style="color:#94a3b8;padding:18px">这一级还没有课，点「＋ 新增课」加一门。</td></tr>';
            }
            $('trocBody').innerHTML = html;
            bindRows();
            syncAllChk();
        }

        function syncAllChk() {
            var all = document.getElementById('trocAllChk');
            if (!all) return;
            var rows = document.querySelectorAll('#trocBody .troc-status');
            if (!rows.length) { all.checked = false; all.indeterminate = false; return; }
            var on = 0;
            for (var i = 0; i < rows.length; i++) if (rows[i].checked) on++;
            all.checked = (on === rows.length);
            all.indeterminate = (on > 0 && on < rows.length);
        }

        function readRow(ky) {
            var tr = document.querySelector('.troc-item[data-key="' + ky + '"]');
            if (!tr) return null;
            var c = cfgMap[ky];
            var ta = document.querySelector('.troc-body-ta[data-key="' + ky + '"]');
            return {
                tid: Number(tr.getAttribute('data-tid')) || 0,
                level: c.level, lesson: c.lesson,
                title: tr.querySelector('.troc-title-in').value,
                content: ta ? ta.value : c.content,
                status: tr.querySelector('.troc-status').checked ? 1 : 0,
                custom: c.custom
            };
        }

        function markDirty(ky) {
            var r = readRow(ky);
            if (!r) return;
            dirty[ky] = r;
            cfgMap[ky].title = r.title;
            cfgMap[ky].content = r.content;
            cfgMap[ky].status = r.status;
            var tr = document.querySelector('.troc-item[data-key="' + ky + '"]');
            if (tr) {
                tr.className = tr.className.replace(' dirty', '') + ' dirty';
                var tds = tr.querySelectorAll('td');
                if (tds.length > 3) {
                    tds[3].textContent = words(r.content);
                    tds[3].style.color = chars(r.content) > MAXC ? '#dc2626' : '';
                }
            }
            renderStat();
        }

        var rowsBound = false;
        function bindRows() {
            if (rowsBound) return;
            rowsBound = true;
            var body = $('trocBody');

            body.addEventListener('change', function (ev) {
                var cls = ev.target.className || '';
                if (cls.indexOf('troc-status') >= 0) { markDirty(ev.target.getAttribute('data-key')); syncAllChk(); }
                if (cls.indexOf('troc-title-in') >= 0) markDirty(ev.target.getAttribute('data-key'));
                if (cls.indexOf('troc-body-ta') >= 0) markDirty(ev.target.getAttribute('data-key'));
            });
            body.addEventListener('input', function (ev) {
                var cls = ev.target.className || '';
                if (cls.indexOf('troc-body-ta') >= 0) markDirty(ev.target.getAttribute('data-key'));
            });

            var allChk = document.getElementById('trocAllChk');
            allChk.addEventListener('change', function () {
                var on = allChk.checked;
                var rows = document.querySelectorAll('#trocBody .troc-item');
                for (var i = 0; i < rows.length; i++) {
                    var chk = rows[i].querySelector('.troc-status');
                    if (!chk || chk.checked === on) continue;
                    chk.checked = on;
                    rows[i].className = rows[i].className.replace(' troc-off', '') + (on ? '' : ' troc-off');
                    markDirty(chk.getAttribute('data-key'));
                }
                syncAllChk();
            });

            body.addEventListener('click', function (ev) {
                var t = ev.target;
                var cls = t.className || '';
                if (cls.indexOf('troc-body-btn') >= 0) toggleBody(t.getAttribute('data-key'));
                else if (cls.indexOf('troc-del') >= 0) delRow(t.getAttribute('data-key'));
            });
        }

        function toggleBody(ky) {
            var tr = document.querySelector('.troc-item[data-key="' + ky + '"]');
            if (!tr) return;
            var next = tr.nextElementSibling;
            if (next && (next.className || '').indexOf('troc-body-row') >= 0) {
                next.parentNode.removeChild(next);
                return;
            }
            var c = cfgMap[ky];
            var row = document.createElement('tr');
            row.className = 'troc-body-row';
            row.innerHTML = '<td colspan="6">'
                + '<div class="troc-body-head"><b>' + ky + '</b><span>词语之间用「，」分隔，换行只影响显示</span>'
                + '<span class="sp troc-bcnt">' + words(c.content) + ' 词 / ' + chars(c.content) + ' 字</span></div>'
                + '<textarea class="troc-body-ta" data-key="' + ky + '">' + esc(c.content) + '</textarea></td>';
            tr.parentNode.insertBefore(row, tr.nextElementSibling);

            var ta = row.querySelector('.troc-body-ta');
            var cnt = row.querySelector('.troc-bcnt');
            function sync() {
                var n = chars(ta.value);
                cnt.textContent = words(ta.value) + ' 词 / ' + n + ' 字';
                cnt.style.color = n > MAXC ? '#dc2626' : '#94a3b8';
            }
            ta.addEventListener('input', function () { sync(); markDirty(ky); });
            ta.addEventListener('change', function () { sync(); markDirty(ky); });
            sync();
            ta.focus();
        }

        function delLevel(level) {
            var n = levelKeys(level).length;
            if (!confirm('确定删除第 ' + level + ' 级？将删除该自定义级别及里面你添加的课（内置课或其他教师添加的课会阻止删除），此操作不可恢复。')) return;
            fetch(API + '?action=leveldel', {
                method: 'POST', credentials: 'same-origin',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ level: level })
            }).then(function (r) { return r.json(); }).then(function (d) {
                if (d && d.ok) {
                    msg('第 ' + level + ' 级已删除。', false);
                    for (var k in dirty) if (dirty.hasOwnProperty(k) && Number(k.split(':')[0]) === level) delete dirty[k];
                    curLevel = 1;
                    loadConfig();
                } else msg(d && d.msg ? d.msg : '删除失败', true);
            }).catch(function () { msg('网络错误', true); });
        }

        function delRow(ky) {
            if (!confirm('确定删除这门你添加的课？此操作不可恢复。')) return;
            var c = cfgMap[ky];
            fetch(API + '?action=coursedel', {
                method: 'POST', credentials: 'same-origin',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ tid: c.tid, level: c.level, lesson: c.lesson })
            }).then(function (r) { return r.json(); }).then(function (d) {
                if (d && d.ok) { delete dirty[ky]; msg('已删除。', false); loadConfig(); }
                else msg(d && d.msg ? d.msg : '删除失败', true);
            }).catch(function () { msg('网络错误', true); });
        }

        function collect() {
            var items = [];
            for (var ky in dirty) {
                if (!dirty.hasOwnProperty(ky)) continue;
                var r = dirty[ky];
                if (chars(r.content) > MAXC) {
                    msg('第 ' + r.level + '-' + r.lesson + ' 课词语 ' + chars(r.content) + ' 字，超过 ' + MAXC + ' 字，请拆成两课。', true);
                    return null;
                }
                items.push(r);
            }
            return items;
        }

        function save() {
            var items = collect();
            if (!items) return;
            if (!items.length) { msg('没有改动需要保存。', false); return; }
            var btn = $('BtnSave');
            btn.disabled = true;
            msg('正在保存 ' + items.length + ' 项…', false);
            fetch(API + '?action=coursesave', {
                method: 'POST', credentials: 'same-origin',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ items: items })
            }).then(function (r) { return r.json(); }).then(function (d) {
                btn.disabled = false;
                if (d && d.ok) {
                    var saved = (typeof d.saved === 'number') ? d.saved : items.length;
                    if (saved < items.length) {
                        msg('只保存了 ' + saved + ' / ' + items.length + ' 项：' + (d.err || '请检查课号（1~999）、词语是否超 400 字。'), true);
                    } else {
                        dirty = {};
                        msg('已保存 ' + saved + ' 项，学生端刷新页面后生效。', false);
                    }
                    loadConfig();
                } else msg(d && d.msg ? d.msg : '保存失败', true);
            }).catch(function () { btn.disabled = false; msg('网络错误', true); });
        }

        function openAdd() {
            $('trocAddBox').style.display = '';
            $('trocAddLevel').textContent = curLevel;
            var max = 0;
            var keys = levelKeys(curLevel);
            for (var i = 0; i < keys.length; i++) max = Math.max(max, cfgMap[keys[i]].lesson);
            $('trocAddLesson').value = max + 1;
            $('trocAddTitle').value = '';
            $('trocAddContent').value = '';
            syncAddCnt();
        }
        function syncAddCnt() {
            var n = chars($('trocAddContent').value);
            var el = $('trocAddCnt');
            el.textContent = words($('trocAddContent').value) + ' 词 / ' + n + ' 字';
            el.className = 'troc-cnt' + (n > MAXC ? ' over' : '');
        }
        function saveAdd() {
            var lesson = Number($('trocAddLesson').value) || 0;
            var title = $('trocAddTitle').value.trim();
            var content = $('trocAddContent').value.replace(/\r\n/g, '\n').trim();
            if (lesson < 1 || lesson > 999) { msg('课号需在 1~999 之间。', true); return; }
            if (!content) { msg('词语不能为空。', true); return; }
            if (chars(content) > MAXC) { msg('词语 ' + chars(content) + ' 字，超过 ' + MAXC + ' 字，请拆成两课。', true); return; }
            fetch(API + '?action=coursesave', {
                method: 'POST', credentials: 'same-origin',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ items: [{ tid: 0, level: curLevel, lesson: lesson, title: title || null, content: content, status: 1, custom: 1 }] })
            }).then(function (r) { return r.json(); }).then(function (d) {
                if (d && d.ok && d.saved > 0) {
                    msg('新课已保存（' + curLevel + '-' + lesson + '）。', false);
                    $('trocAddBox').style.display = 'none';
                    loadConfig();
                } else msg(d && (d.err || d.msg) ? (d.err || d.msg) : '保存失败', true);
            }).catch(function () { msg('网络错误', true); });
        }

        function addLevel() {
            var title = $('trocLevelTitle').value.trim();
            if (!title) { msg('请输入级别标题。', true); return; }
            fetch(API + '?action=leveladd', {
                method: 'POST', credentials: 'same-origin',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ title: title })
            }).then(function (r) { return r.json(); }).then(function (d) {
                if (d && d.ok) {
                    msg('第 ' + d.level + ' 级已创建，现在可以用「＋ 新增课」往里加课。', false);
                    $('trocLevelBox').style.display = 'none';
                    $('trocLevelTitle').value = '';
                    curLevel = d.level;
                    loadConfig();
                } else msg(d && d.msg ? d.msg : '创建失败', true);
            }).catch(function () { msg('网络错误', true); });
        }

        $('BtnSave').addEventListener('click', save);
        $('BtnAddToggle').addEventListener('click', function () {
            if ($('trocAddBox').style.display === 'none') openAdd();
            else $('trocAddBox').style.display = 'none';
        });
        $('BtnAddSave').addEventListener('click', saveAdd);
        $('BtnAddCancel').addEventListener('click', function () { $('trocAddBox').style.display = 'none'; });
        $('trocAddContent').addEventListener('input', syncAddCnt);
        $('BtnAddLevel').addEventListener('click', function () {
            var box = $('trocLevelBox');
            box.style.display = (box.style.display === 'none') ? '' : 'none';
            if (box.style.display !== 'none') $('trocLevelTitle').focus();
        });
        $('BtnLevelSave').addEventListener('click', addLevel);
        $('BtnLevelCancel').addEventListener('click', function () { $('trocLevelBox').style.display = 'none'; });

        loadConfig().catch(function (e) {
            $('trocStat').textContent = '';
            msg('课程配置加载失败：' + (e.message || e), true);
        });
    })();
</script>
</asp:Content>
