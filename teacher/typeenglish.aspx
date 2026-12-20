<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="typeenglish.aspx.cs" Inherits="Teacher_typeenglish" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/typing-course.css" rel="stylesheet" />
    <div class="troc-wrap">
        <div class="troc-head">
            <h1>英文单词管理</h1>
            <p>按「级别 → 词表 → 单词」管理英文跟打词库：复选框勾上 = 启用；点「编辑单词」就地修改词表和释义；
               每行一个单词，格式为 <b>word | 中文释义</b>，单个词表不超过 <b>500</b> 个单词。停用的词表学生端不再出现。</p>
        </div>

        <div class="troc-nav">
            <a href="typer.aspx">中文文章</a>
            <a href="typechinese.aspx">拼音词语</a>
            <a href="typeenglish.aspx" class="active">英文单词</a>
            <a href="typerset.aspx">打字设置</a>
        </div>

        <div class="troc-toolbar">
            <span class="troc-stat" id="trocStat">正在读取词库…</span>
            <button type="button" class="troc-btn primary" id="BtnSave">保存修改</button>
            <button type="button" class="troc-btn" id="BtnAddToggle">＋ 新增词表</button>
            <button type="button" class="troc-btn" id="BtnAddLevel">＋ 新增级别</button>
            <span class="troc-msg" id="trocMsg"></span>
        </div>

        <div class="troc-add" id="trocLevelBox" style="display:none">
            <h3>新增级别（级别号自动排在最后一级之后）</h3>
            <div class="troc-add-row">
                <label>级别标题</label>
                <input type="text" class="troc-in" id="trocLevelTitle" style="width:280px" maxlength="50" placeholder="例如：日常交际 / 科学英语" />
                <button type="button" class="troc-btn primary" id="BtnLevelSave">创建级别</button>
                <button type="button" class="troc-btn" id="BtnLevelCancel">取消</button>
            </div>
            <div class="troc-add-row"><span style="font-size:12px;color:#94a3b8">创建后用「＋ 新增词表」往里添加词表；空级别（0 个词表）不计入学生端词库列表。</span></div>
        </div>

        <div class="troc-levels" id="trocLevels"></div>

        <div class="troc-card">
            <table class="troc-table">
                <thead>
                    <tr>
                        <th style="width:46px"><input type="checkbox" class="troc-chk" id="trocAllChk" title="全选 = 本级全部词表启用；取消 = 整级停用（需点保存）" /></th>
                        <th style="width:80px">词表号</th>
                        <th>词表标题</th>
                        <th style="width:70px">词数</th>
                        <th style="width:110px">单词</th>
                        <th style="width:110px">操作</th>
                    </tr>
                </thead>
                <tbody id="trocBody"></tbody>
            </table>
        </div>

        <div class="troc-add" id="trocAddBox" style="display:none">
            <h3>新增词表（挂到第 <span id="trocAddLevel">1</span> 级）</h3>
            <div class="troc-add-row">
                <label>词表号</label><input type="number" class="troc-in" id="trocAddLesson" style="width:70px" min="1" max="999" />
                <label>标题</label><input type="text" class="troc-in" id="trocAddTitle" style="width:240px" maxlength="100" placeholder="例如：校园生活单词" />
                <span class="troc-cnt" id="trocAddCnt">0 / 500 词</span>
            </div>
            <div class="troc-add-row">
                <label>单词</label>
                <textarea class="troc-words-ta" id="trocAddContent" style="max-width:780px;width:100%" placeholder="每行一个：word | 中文释义&#10;例如：&#10;apple | 苹果&#10;look after | 照顾"></textarea>
            </div>
            <div class="troc-add-row">
                <button type="button" class="troc-btn primary" id="BtnAddSave">保存词表</button>
                <button type="button" class="troc-btn" id="BtnAddCancel">取消</button>
            </div>
        </div>

        <div class="troc-note">
            · 勾选框和标题改了立即记为待保存，点「保存修改」一次性提交；单词内容在行内编辑后同样点「保存修改」。<br />
            · 每行一个单词，格式 <code>word | 中文释义</code>（也可用 Tab 分隔）；英文单词支持空格短语、撇号和连字符。<br />
            · 内置级别不能删除，只能停用词表；后台新增级别/词表只有创建教师本人可以删除。<br />
            · 学生端 myfinger.aspx 的「词库跟打」只会显示教师在「打字设置」中开放且启用的词表。
        </div>
    </div>

    <style type="text/css">
        .troc-cnt { font-size: 12px; color: #94a3b8; }
        .troc-cnt.over { color: #dc2626; font-weight: 700; }
        .troc-body-ta { width: 100%; min-width: 720px; min-height: 150px; padding: 8px 10px; border: 1px solid #93c5fd; border-radius: 8px;
                       font-size: 13px; line-height: 1.8; font-family: Consolas, "Microsoft YaHei", monospace; color: #0f172a; box-sizing: border-box; resize: vertical; }
        .troc-body-row td { background: #f8fafc; padding: 8px; }
        .troc-body-head { display: flex; align-items: center; gap: 10px; margin-bottom: 6px; font-size: 12px; color: #64748b; }
        .troc-body-head b { color: #0f172a; font-size: 12.5px; }
        .troc-body-head .sp { margin-left: auto; }
    </style>

    <script type="text/javascript">
        (function () {
            var API = 'typeenglishapi.ashx';
            var MAXW = 500;
            var cfgMap = {};      // "l:les" -> {id,level,lesson,title,status,wordsText,custom,canDel,wordCount}
            var dirty = {};       // 待保存项
            var editedWords = {}; // 已编辑单词内容的 key
            var curLevel = 1;
            var LEVELS = [];

            function $(id) { return document.getElementById(id); }
            function esc(s) {
                return String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
            }
            function keyOf(l, les) { return l + ':' + les; }
            function words(s) {
                var arr = String(s || '').replace(/\r\n/g, '\n').split('\n'), n = 0;
                for (var i = 0; i < arr.length; i++) if (arr[i].replace(/^\s+|\s+$/g, '').length > 0) n++;
                return n;
            }
            function msg(t, isErr) {
                var el = $('trocMsg');
                el.textContent = t || '';
                el.className = 'troc-msg' + (isErr ? ' err' : '');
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

            function loadConfig() {
                return fetch(API + '?action=course&t=' + Date.now(), { credentials: 'same-origin' })
                    .then(function (r) { return r.json(); })
                    .then(function (d) {
                        if (!d || !d.ok) throw new Error(d && d.msg ? d.msg : '加载失败');
                        LEVELS = d.levels || [];
                        cfgMap = {};
                        (d.list || []).forEach(function (c) { cfgMap[keyOf(c.level, c.lesson)] = c; });
                        if (!findLevel(curLevel) && LEVELS.length) curLevel = LEVELS[0].level;
                        dirty = {};
                        editedWords = {};
                        renderLevels();
                        renderTable(curLevel);
                        renderStat();
                        msg('');
                    })
                    .catch(function (e) { msg('加载失败：' + e.message, true); });
            }

            function renderStat() {
                var on = 0, total = 0, wcount = 0;
                for (var k in cfgMap) {
                    if (!cfgMap.hasOwnProperty(k)) continue;
                    total++;
                    if (cfgMap[k].status !== 0) { on++; wcount += words(cfgMap[k].wordsText); }
                }
                $('trocStat').textContent = '启用 ' + on + ' / 共 ' + total + ' 个词表 · ' + wcount + ' 个单词 · 待保存 ' + Object.keys(dirty).length + ' 项';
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
                        + (lv.custom ? '<button type="button" class="troc-mini troc-level-del" data-level="' + lv.level + '" title="删除自定义级别（仅删除自己添加的词表）">✕</button>' : '')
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
                    var n = words(c.wordsText);
                    html += '<tr class="troc-item' + off + '" data-key="' + keys[i] + '" data-id="' + c.id + '" data-custom="' + c.custom + '">'
                        + '<td><input type="checkbox" class="troc-chk troc-status" data-key="' + keys[i] + '"' + (c.status === 1 ? ' checked' : '') + ' /></td>'
                        + '<td class="troc-no">' + level + '-' + c.lesson + (c.custom ? ' <span style="color:#4338ca;font-size:11px">新</span>' : '') + '</td>'
                        + '<td><input type="text" class="troc-title troc-title-in" data-key="' + keys[i] + '" value="' + esc(c.title) + '" maxlength="100" /></td>'
                        + '<td class="troc-no troc-wc">' + n + '</td>'
                        + '<td><button type="button" class="troc-words-btn troc-body-btn" data-key="' + keys[i] + '">编辑单词</button></td>'
                        + '<td>' + (c.canDel ? '<button type="button" class="troc-mini troc-del" data-key="' + keys[i] + '">删除</button>' : '') + '</td></tr>';
                }
                if (!keys.length) {
                    html = '<tr><td colspan="6" style="color:#94a3b8;padding:18px">这一级还没有词表，点「＋ 新增词表」添加一个。</td></tr>';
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
                    id: Number(tr.getAttribute('data-id')) || 0,
                    level: c.level, lesson: c.lesson,
                    title: tr.querySelector('.troc-title-in').value,
                    status: tr.querySelector('.troc-status').checked ? 1 : 0,
                    custom: c.custom
                };
            }

            function markDirty(ky) {
                var r = readRow(ky);
                if (!r) return;
                dirty[ky] = r;
                cfgMap[ky].title = r.title;
                cfgMap[ky].status = r.status;
                var tr = document.querySelector('.troc-item[data-key="' + ky + '"]');
                if (tr) tr.className = tr.className.replace(' dirty', '') + ' dirty';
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
                });
                body.addEventListener('input', function (ev) {
                    var cls = ev.target.className || '';
                    if (cls.indexOf('troc-body-ta') >= 0) {
                        var ky = ev.target.getAttribute('data-key');
                        markDirty(ky);
                        editedWords[ky] = true;
                        cfgMap[ky].wordsText = ev.target.value;
                        var tr = document.querySelector('.troc-item[data-key="' + ky + '"]');
                        if (tr) {
                            var wc = tr.querySelector('.troc-wc');
                            if (wc) wc.textContent = words(ev.target.value);
                        }
                        var cnt = document.querySelector('.troc-bcnt[data-key="' + ky + '"]');
                        if (cnt) {
                            var n = words(ev.target.value);
                            cnt.textContent = n + ' / ' + MAXW + ' 词';
                            cnt.style.color = n > MAXW ? '#dc2626' : '#94a3b8';
                        }
                    }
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
                    + '<div class="troc-body-head"><b>' + ky + '</b><span>每行一个：word | 中文释义（支持空格短语、撇号、连字符）</span>'
                    + '<span class="sp troc-bcnt" data-key="' + ky + '">' + words(c.wordsText) + ' / ' + MAXW + ' 词</span></div>'
                    + '<textarea class="troc-body-ta" data-key="' + ky + '">' + esc(c.wordsText) + '</textarea></td>';
                tr.parentNode.insertBefore(row, tr.nextElementSibling);

                var ta = row.querySelector('.troc-body-ta');
                syncBodyCount(ky, ta.value);
                ta.addEventListener('input', function () {
                    editedWords[ky] = true;
                    cfgMap[ky].wordsText = ta.value;
                    markDirty(ky);
                    syncBodyCount(ky, ta.value);
                });
                ta.focus();
            }

            function syncBodyCount(ky, text) {
                var cnt = document.querySelector('.troc-bcnt[data-key="' + ky + '"]');
                if (!cnt) return;
                var n = words(text);
                cnt.textContent = n + ' / ' + MAXW + ' 词';
                cnt.style.color = n > MAXW ? '#dc2626' : '#94a3b8';
            }

            function delLevel(level) {
                var n = levelKeys(level).length;
                if (!confirm('确定删除第 ' + level + ' 级？将删除该自定义级别及里面你添加的词表（内置级别或其他教师添加的词表会阻止删除），此操作不可恢复。')) return;
                fetch(API + '?action=leveldel', {
                    method: 'POST', credentials: 'same-origin',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ level: level })
                }).then(function (r) { return r.json(); }).then(function (d) {
                    if (d && d.ok) {
                        msg('第 ' + level + ' 级已删除。', false);
                        if (!findLevel(curLevel)) curLevel = 1;
                        loadConfig();
                    } else msg(d && d.msg ? d.msg : '删除失败', true);
                }).catch(function () { msg('网络错误', true); });
            }

            function delRow(ky) {
                if (!confirm('确定删除这个你添加的词表？此操作不可恢复。')) return;
                var c = cfgMap[ky];
                fetch(API + '?action=listdel', {
                    method: 'POST', credentials: 'same-origin',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ id: c.id })
                }).then(function (r) { return r.json(); }).then(function (d) {
                    if (d && d.ok) { msg('已删除。', false); loadConfig(); }
                    else msg(d && d.msg ? d.msg : '删除失败', true);
                }).catch(function () { msg('网络错误', true); });
            }

            function collect() {
                var items = [];
                for (var ky in dirty) {
                    if (!dirty.hasOwnProperty(ky)) continue;
                    var r = readRow(ky);
                    if (!r) r = dirty[ky];
                    var tr = document.querySelector('.troc-item[data-key="' + ky + '"]');
                    if (tr) {
                        r.title = tr.querySelector('.troc-title-in').value;
                        r.status = tr.querySelector('.troc-status').checked ? 1 : 0;
                    }
                    var ta = document.querySelector('.troc-body-ta[data-key="' + ky + '"]');
                    if (ta) {
                        r.wordsText = ta.value;
                        editedWords[ky] = true;
                    }
                    if (editedWords[ky]) {
                        r.wordsText = r.wordsText == null ? (cfgMap[ky].wordsText || '') : r.wordsText;
                        var n = words(r.wordsText);
                        if (n === 0) { msg('词表 ' + ky + ' 的单词内容不能为空。', true); return null; }
                        if (n > MAXW) { msg('词表 ' + ky + ' 有 ' + n + ' 个单词，超过 ' + MAXW + ' 个。', true); return null; }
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
                fetch(API + '?action=listsave', {
                    method: 'POST', credentials: 'same-origin',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ items: items })
                }).then(function (r) { return r.json(); }).then(function (d) {
                    btn.disabled = false;
                    if (d && d.ok) {
                        var saved = (typeof d.saved === 'number') ? d.saved : items.length;
                        if (saved < items.length) {
                            msg('只保存了 ' + saved + ' / ' + items.length + ' 项：' + (d.err || '请检查词表号（1~999）、单词格式与数量。'), true);
                        } else {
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
                var n = words($('trocAddContent').value);
                var el = $('trocAddCnt');
                el.textContent = n + ' / ' + MAXW + ' 词';
                el.className = 'troc-cnt' + (n > MAXW ? ' over' : '');
            }
            function saveAdd() {
                var lesson = Number($('trocAddLesson').value) || 0;
                var title = $('trocAddTitle').value.trim();
                var content = $('trocAddContent').value.replace(/\r\n/g, '\n').trim();
                if (lesson < 1 || lesson > 999) { msg('词表号需在 1~999 之间。', true); return; }
                if (!content) { msg('请填写单词内容，每行一个：word | 中文释义。', true); return; }
                var n = words(content);
                if (n > MAXW) { msg('单词数 ' + n + ' 超过上限 ' + MAXW + '，请拆成多个词表。', true); return; }
                var btn = $('BtnAddSave');
                btn.disabled = true;
                msg('正在保存词表…', false);
                fetch(API + '?action=listsave', {
                    method: 'POST', credentials: 'same-origin',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ items: [{ id: 0, level: curLevel, lesson: lesson, title: title, status: 1, wordsText: content }] })
                }).then(function (r) { return r.json(); }).then(function (d) {
                    btn.disabled = false;
                    if (d && d.ok && d.saved > 0) {
                        $('trocAddBox').style.display = 'none';
                        msg('词表已保存。', false);
                        loadConfig();
                    } else msg((d && d.err) ? d.err : (d && d.msg ? d.msg : '保存失败'), true);
                }).catch(function () { btn.disabled = false; msg('网络错误', true); });
            }

            function saveLevel() {
                var title = $('trocLevelTitle').value.trim();
                if (!title) { msg('请填写级别标题。', true); return; }
                fetch(API + '?action=leveladd', {
                    method: 'POST', credentials: 'same-origin',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ title: title })
                }).then(function (r) { return r.json(); }).then(function (d) {
                    if (d && d.ok) {
                        $('trocLevelBox').style.display = 'none';
                        $('trocLevelTitle').value = '';
                        curLevel = d.level || curLevel;
                        msg('级别已创建。', false);
                        loadConfig();
                    } else msg(d && d.msg ? d.msg : '创建失败', true);
                }).catch(function () { msg('网络错误', true); });
            }

            $('BtnSave').addEventListener('click', save);
            $('BtnAddToggle').addEventListener('click', function () {
                if ($('trocAddBox').style.display === 'none' || !$('trocAddBox').style.display) openAdd();
                else $('trocAddBox').style.display = 'none';
            });
            $('BtnAddCancel').addEventListener('click', function () { $('trocAddBox').style.display = 'none'; });
            $('BtnAddSave').addEventListener('click', saveAdd);
            $('trocAddContent').addEventListener('input', syncAddCnt);
            $('BtnAddLevel').addEventListener('click', function () {
                $('trocLevelBox').style.display = ($('trocLevelBox').style.display === 'none' || !$('trocLevelBox').style.display) ? '' : 'none';
                $('trocLevelTitle').focus();
            });
            $('BtnLevelSave').addEventListener('click', saveLevel);
            $('BtnLevelCancel').addEventListener('click', function () { $('trocLevelBox').style.display = 'none'; });

            loadConfig();
        })();
    </script>
</asp:Content>
