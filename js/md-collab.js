/*
 * Markdown 小组实时协作客户端：
 * - 通过 markdowncollab.ashx 完成 Cookie/成员校验与初始快照；
 * - 优先走站点内嵌 WebSocket(8188) 实时收发 OT 操作与光标，失败自动降级为 HTTP 轮询/提交；
 * - 本地 localStorage 草稿、组员光标名字标记、只读态与提交状态提示。
 */
(function (root) {
    'use strict';

    var COLORS = ['#2563eb', '#dc2626', '#059669', '#d97706', '#7c3aed', '#0891b2', '#be185d', '#4d7c0f'];
    var state = null;
    // 协同撤销：只保存自己的编辑，按时间合并连续输入
    var MAX_HISTORY = 100;
    var TYPING_MERGE_MS = 800;
    var MAX_HISTORY_LOG = 3000;

    function endpoint() {
        return (state && state.cfg.endpoint) || 'markdowncollab.ashx';
    }

    function colorOf(snum) {
        var hash = 0;
        var s = String(snum || '');
        for (var i = 0; i < s.length; i++) hash = (hash * 31 + s.charCodeAt(i)) >>> 0;
        return COLORS[hash % COLORS.length];
    }

    function nowTime() {
        var d = new Date();
        function pad(n) { return n < 10 ? '0' + n : '' + n; }
        return pad(d.getHours()) + ':' + pad(d.getMinutes()) + ':' + pad(d.getSeconds());
    }

    function isSelf(snum) {
        return String(snum || '').toLowerCase() === String(state.cfg.snum || '').toLowerCase();
    }

    function makeCid() {
        state.cidSeq = (state.cidSeq || 0) + 1;
        return String(state.cfg.snum || 's') + '-' + state.clientTag + '-' + state.cidSeq;
    }

    function getTitleEl() {
        return document.getElementById('mdTitle');
    }

    function getTitleText() {
        var el = getTitleEl();
        if (!el) return '';
        return String(el.innerText || el.textContent || '').replace(/[\r\n]+/g, ' ').trim().slice(0, 200);
    }

    function isTitleFocused() {
        var el = getTitleEl();
        return !!(el && document.activeElement === el);
    }

    function setTitleText(text) {
        var el = getTitleEl();
        if (!el) return;
        var t = text == null ? '' : String(text);
        if (el.innerText !== t) el.innerText = t;
        state.lastTitleSent = t;
    }

    function fetchJson(action) {
        return fetch(endpoint() + '?action=' + action, {
            credentials: 'same-origin',
            cache: 'no-store'
        }).then(function (r) {
            if (!r.ok) throw new Error('HTTP ' + r.status);
            return r.json();
        });
    }

    function postJson(action, payload) {
        return fetch(endpoint() + '?action=' + action, {
            method: 'POST',
            credentials: 'same-origin',
            cache: 'no-store',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        }).then(function (r) {
            if (!r.ok) throw new Error('HTTP ' + r.status);
            return r.json();
        });
    }

    function postForm(action, formData) {
        return fetch(endpoint() + '?action=' + action, {
            method: 'POST',
            credentials: 'same-origin',
            cache: 'no-store',
            body: formData
        }).then(function (r) {
            if (!r.ok) throw new Error('HTTP ' + r.status);
            return r.json();
        });
    }

    /* ------------------------------------------------------------ 状态栏与在线成员 */

    function setStatusPill(text, kind) {
        if (!state || !state.statusEl) return;
        state.statusEl.textContent = text;
        state.statusEl.className = 'md-collab-status md-collab-status--' + (kind || 'info');
    }

    function updateStatus() {
        if (!state || !state.statusEl) return;
        if (state.cfg.mode === 'nogroup') {
            setStatusPill('本活动为小组协作，你还没有分组，请联系老师分组后再编辑', 'danger');
            return;
        }
        if (state.fatalMessage) {
            setStatusPill(state.fatalMessage, 'danger');
            return;
        }
        if (state.readonly) {
            setStatusPill('老师已评价本组作品，文档为只读状态', 'readonly');
            return;
        }
        if (state.saving) {
            setStatusPill('正在提交给老师…', 'warning');
            return;
        }
        if (state.offline) {
            setStatusPill('网络已断开，修改已暂存在本机，恢复后自动同步', 'danger');
            return;
        }
        if (state.pending.length > 0 || state.inflightCid) {
            setStatusPill('正在同步修改…', 'warning');
            return;
        }
        var prefix = '';
        if (state.mode === 'loading') prefix = '正在连接协作… · ';
        else if (state.mode === 'poll') prefix = '自动同步中 · ';
        var base;
        if (state.submitted) {
            var who = state.lastSave && state.lastSave.sname ? '（' + state.lastSave.sname + '）' : '';
            base = '已提交给老师' + who + ' · 可继续修改，草稿仍会自动保存';
        } else {
            base = '草稿已自动保存 · 尚未提交给老师';
        }
        setStatusPill(prefix + base, 'success');
    }

    function renderPeers() {
        if (!state || !state.peersEl) return;
        var box = state.peersEl;
        while (box.firstChild) box.removeChild(box.firstChild);
        var list = state.online || [];
        var label = document.createElement('span');
        label.className = 'md-collab-peers__label';
        label.textContent = '同组在线：';
        box.appendChild(label);
        if (!list.length) {
            var empty = document.createElement('span');
            empty.className = 'md-collab-peer md-collab-peer--empty';
            empty.textContent = '暂无';
            box.appendChild(empty);
            return;
        }
        for (var i = 0; i < list.length; i++) {
            var m = list[i];
            var item = document.createElement('span');
            item.className = 'md-collab-peer' + (isSelf(m.snum) ? ' is-self' : '');
            item.title = '学号 ' + (m.snum || '');
            var dot = document.createElement('i');
            dot.className = 'md-collab-peer__dot';
            dot.style.background = colorOf(m.snum);
            item.appendChild(dot);
            var name = document.createElement('span');
            name.textContent = (m.sname || m.snum || '') + (isSelf(m.snum) ? '（我）' : '');
            item.appendChild(name);
            box.appendChild(item);
        }
    }

    /* ------------------------------------------------------------ 只读与光标 */

    function setReadonly(ro) {
        if (!state) return;
        state.readonly = !!ro;
        if (state.cm) {
            try { state.cm.setOption('readOnly', state.readonly ? true : false); } catch (e) { }
        }
        var titleEl = getTitleEl();
        if (titleEl) titleEl.setAttribute('contenteditable', state.readonly ? 'false' : 'true');
        if (state.barEl) {
            if (state.readonly) state.barEl.classList.add('is-readonly');
            else state.barEl.classList.remove('is-readonly');
        }
        if (root.MdPreviewEdit && root.MdPreviewEdit.setEditable) {
            try { root.MdPreviewEdit.setEditable(!state.readonly); } catch (e) { }
        }
        updateStatus();
    }

    function indexToPos(text, index) {
        var line = 0;
        var lineStart = 0;
        var max = Math.min(index, text.length);
        for (var i = 0; i < max; i++) {
            if (text.charCodeAt(i) === 10) {
                line++;
                lineStart = i + 1;
            }
        }
        return { line: line, ch: index - lineStart };
    }

    function clampPos(line, ch) {
        var cm = state.cm;
        var count = cm.lineCount();
        if (line < 0) line = 0;
        if (line > count - 1) line = Math.max(0, count - 1);
        var text = cm.getLine(line) || '';
        if (ch < 0) ch = 0;
        if (ch > text.length) ch = text.length;
        return { line: line, ch: ch };
    }

    function replaceEditorText(newText) {
        var cm = state.cm;
        var oldText = cm.getValue();
        if (oldText === newText) {
            state.shadow = newText;
            return;
        }
        var prefix = 0;
        var oldLen = oldText.length;
        var newLen = newText.length;
        var maxPrefix = Math.min(oldLen, newLen);
        while (prefix < maxPrefix && oldText.charCodeAt(prefix) === newText.charCodeAt(prefix)) prefix++;
        var suffix = 0;
        while (suffix < oldLen - prefix && suffix < newLen - prefix &&
               oldText.charCodeAt(oldLen - 1 - suffix) === newText.charCodeAt(newLen - 1 - suffix)) {
            suffix++;
        }
        var from = indexToPos(oldText, prefix);
        var to = indexToPos(oldText, oldLen - suffix);
        var insert = newText.slice(prefix, newLen - suffix);
        state.applyingRemote = true;
        try {
            cm.replaceRange(insert, from, to, 'md-remote');
        } finally {
            state.applyingRemote = false;
        }
        state.shadow = newText;
    }

    function setEditorRaw(text) {
        var cm = state.cm;
        if (cm.getValue() === text) {
            state.shadow = text;
            resetCollabHistory();
            return;
        }
        state.applyingRemote = true;
        try {
            cm.setValue(text);
        } finally {
            state.applyingRemote = false;
        }
        state.shadow = text;
        resetCollabHistory();
        // 快照替换源码后立即刷新预览，避免协作加入/重同步时预览仍显示旧内容
        try {
            if (state.mdEditor && typeof state.mdEditor.save === 'function') {
                state.mdEditor.save();
            }
        } catch (e) { }
    }

    function setRemoteCursor(snum, sname, line, ch) {
        if (isSelf(snum)) return;
        var key = String(snum);
        var old = state.cursors[key];
        if (old && old.bookmark) {
            try { old.bookmark.clear(); } catch (e) { }
        }
        var pos = clampPos(line, ch);
        var color = colorOf(snum);
        var wrap = document.createElement('span');
        wrap.className = 'md-collab-cursor' + (pos.line === 0 ? ' md-collab-cursor--top' : '');
        wrap.style.borderLeftColor = color;
        var label = document.createElement('span');
        label.className = 'md-collab-cursor__label';
        label.style.background = color;
        label.textContent = sname || snum || '';
        wrap.appendChild(label);
        var bookmark = null;
        try {
            bookmark = state.cm.setBookmark(pos, { widget: wrap, insertLeft: true });
        } catch (e) {
            bookmark = null;
        }
        state.cursors[key] = { snum: key, sname: sname, line: pos.line, ch: pos.ch, bookmark: bookmark };
    }

    function removeRemoteCursor(snum) {
        var key = String(snum);
        var old = state.cursors[key];
        if (old && old.bookmark) {
            try { old.bookmark.clear(); } catch (e) { }
        }
        delete state.cursors[key];
    }

    function applyPresence(members) {
        state.online = members || [];
        renderPeers();
        var present = {};
        for (var i = 0; i < state.online.length; i++) {
            present[String(state.online[i].snum || '').toLowerCase()] = true;
        }
        for (var snum in state.cursors) {
            if (!state.cursors.hasOwnProperty(snum)) continue;
            if (!present[String(snum).toLowerCase()]) removeRemoteCursor(snum);
        }
    }

    function sendCursor(force) {
        if (!state.ws || !state.wsReady || state.ws.readyState !== 1) return;
        var pos = state.cm.getCursor();
        var key = pos.line + ':' + pos.ch;
        if (!force && key === state.lastCursorSent) return;
        state.lastCursorSent = key;
        try {
            state.ws.send(JSON.stringify({
                t: 'cursor',
                token: state.token,
                line: pos.line,
                ch: pos.ch
            }));
        } catch (e) { }
    }

    /* ------------------------------------------------------------ 本地草稿 */

    function draftKey() {
        return 'md_collab_draft_' + state.cfg.lid + '_' + String(state.cfg.snum || '').toLowerCase();
    }

    function scheduleDraftSave() {
        if (!state || state.draftTimer) return;
        state.draftTimer = setTimeout(function () {
            state.draftTimer = 0;
            saveDraftNow();
        }, 900);
    }

    function saveDraftNow() {
        if (!state || state.destroyed) return;
        try {
            var content = state.cm ? state.cm.getValue() : '';
            var payload = JSON.stringify({
                c: content,
                t: getTitleText(),
                ts: Date.now(),
                rev: state.revision,
                snum: state.cfg.snum,
                lid: state.cfg.lid
            });
            if (payload.length < 2 * 1024 * 1024) {
                root.localStorage.setItem(draftKey(), payload);
            }
        } catch (e) { }
    }

    function readDraft() {
        try {
            var raw = root.localStorage.getItem(draftKey());
            if (!raw) return null;
            var d = JSON.parse(raw);
            if (!d || typeof d.c !== 'string') return null;
            return d;
        } catch (e) {
            return null;
        }
    }

    function removeDraft() {
        try { root.localStorage.removeItem(draftKey()); } catch (e) { }
    }

    function formatDraftTime(ts) {
        if (!ts) return '未知时间';
        try {
            var d = new Date(ts);
            function pad(n) { return n < 10 ? '0' + n : '' + n; }
            return pad(d.getMonth() + 1) + '-' + pad(d.getDate()) + ' ' + pad(d.getHours()) + ':' + pad(d.getMinutes());
        } catch (e) {
            return '未知时间';
        }
    }

    /* ------------------------------------------------------------ 协同撤销（只撤销自己的编辑） */

    function resetCollabHistory() {
        if (!state) return;
        state.opLog = [];
        state.undoStack = [];
        state.redoStack = [];
        state.lastOwnMerge = null;
        state.historyKind = null;
        if (state.cm && state.cm.clearHistory) {
            try { state.cm.clearHistory(); } catch (e) { }
        }
    }

    function appendHistoryLog(op, beforeLen, afterLen, kind) {
        if (!state || !state.opLog) return;
        state.opLog.push({ op: op, beforeLen: beforeLen, afterLen: afterLen, kind: kind || '' });
    }

    function minHistoryBaseIndex() {
        var min = state.opLog ? state.opLog.length : 0;
        var i, e;
        for (i = 0; i < state.undoStack.length; i++) {
            e = state.undoStack[i];
            if (e.baseIndex < min) min = e.baseIndex;
        }
        for (i = 0; i < state.redoStack.length; i++) {
            e = state.redoStack[i];
            if (e.baseIndex < min) min = e.baseIndex;
        }
        if (min < 0) min = 0;
        if (state.opLog && min > state.opLog.length) min = state.opLog.length;
        return min;
    }

    function pruneHistoryLog() {
        if (!state || !state.opLog || !state.opLog.length) return;
        var min = minHistoryBaseIndex();
        // 超长会话保护：日志过旧时丢弃最老的撤销/重做条目，避免无限增长
        while (state.opLog.length > MAX_HISTORY_LOG && (state.undoStack.length || state.redoStack.length)) {
            if (state.undoStack.length) state.undoStack.shift();
            else state.redoStack.shift();
            min = minHistoryBaseIndex();
            if (min > 0) break;
        }
        if (state.opLog.length > MAX_HISTORY_LOG) {
            state.opLog = [];
            var j;
            for (j = 0; j < state.undoStack.length; j++) state.undoStack[j].baseIndex = 0;
            for (j = 0; j < state.redoStack.length; j++) state.redoStack[j].baseIndex = 0;
            state.lastOwnMerge = null;
            return;
        }
        if (min <= 0) return;
        state.opLog.splice(0, min);
        var i;
        for (i = 0; i < state.undoStack.length; i++) {
            if (state.undoStack[i].baseIndex >= min) state.undoStack[i].baseIndex -= min;
            else state.undoStack[i].baseIndex = 0;
        }
        for (i = 0; i < state.redoStack.length; i++) {
            if (state.redoStack[i].baseIndex >= min) state.redoStack[i].baseIndex -= min;
            else state.redoStack[i].baseIndex = 0;
        }
    }

    // 把某条历史操作按操作日志依次转换到当前文档坐标
    function transformOpThroughLog(op, baseIndex) {
        if (!op) return null;
        var current = op;
        if (!state || !state.opLog) return current;
        for (var k = baseIndex; k < state.opLog.length; k++) {
            var logOp = state.opLog[k];
            var pair = MdOt.transform(current, logOp.op);
            current = MdOt.normalize(pair[0], logOp.afterLen);
            if (!current) return null;
        }
        return current;
    }

    function recordOwnEdit(oldText, newText, canMerge) {
        if (canMerge && state.lastOwnMerge) {
            var merged = state.lastOwnMerge.entry;
            merged.undo = MdOt.diff(newText, state.lastOwnMerge.textBefore);
            merged.baseIndex = state.opLog ? state.opLog.length : 0;
            merged.baseLen = newText.length;
            state.lastOwnMerge.time = Date.now();
            return;
        }
        var entry = {
            undo: MdOt.diff(newText, oldText),
            baseIndex: state.opLog ? state.opLog.length : 0,
            baseLen: newText.length
        };
        state.undoStack.push(entry);
        if (state.undoStack.length > MAX_HISTORY) state.undoStack.shift();
        state.redoStack = [];
        state.lastOwnMerge = { textBefore: oldText, time: Date.now(), entry: entry };
    }

    // 只更新编辑区内容，不触发 change → emitLocal；由调用方按需发送本地操作
    function applyCollabText(newText, origin) {
        var cm = state.cm;
        var oldText = cm.getValue();
        if (oldText === newText) return false;
        var prefix = 0;
        var oldLen = oldText.length;
        var newLen = newText.length;
        var maxPrefix = Math.min(oldLen, newLen);
        while (prefix < maxPrefix && oldText.charCodeAt(prefix) === newText.charCodeAt(prefix)) prefix++;
        var suffix = 0;
        while (suffix < oldLen - prefix && suffix < newLen - prefix &&
               oldText.charCodeAt(oldLen - 1 - suffix) === newText.charCodeAt(newLen - 1 - suffix)) {
            suffix++;
        }
        var from = indexToPos(oldText, prefix);
        var to = indexToPos(oldText, oldLen - suffix);
        var insert = newText.slice(prefix, newLen - suffix);
        state.applyingRemote = true;
        try {
            cm.replaceRange(insert, from, to, origin || 'md-history');
        } finally {
            state.applyingRemote = false;
        }
        return true;
    }

    function performCollabUndo() {
        if (!state || state.destroyed || !state.cm) return;
        if (state.readonly || state.composing || state.cfg.mode === 'nogroup' || state.fatalMessage) return;
        if (!state.applyingRemote) emitLocal();
        if (!state.undoStack || !state.undoStack.length) return;
        state.lastOwnMerge = null;
        var guard = 0;
        while (state.undoStack.length && guard++ < MAX_HISTORY + 10) {
            var entry = state.undoStack.pop();
            var op = transformOpThroughLog(entry.undo, entry.baseIndex);
            if (!op || MdOt.isNoop(op)) continue;
            var oldText = state.cm.getValue();
            var newText = MdOt.apply(oldText, op);
            if (newText === oldText) continue;
            applyCollabText(newText, 'md-history');
            state.historyKind = 'undo';
            try {
                emitLocal();
            } finally {
                state.historyKind = null;
            }
            state.redoStack.push({
                redo: MdOt.diff(newText, oldText),
                baseIndex: state.opLog ? state.opLog.length : 0,
                baseLen: newText.length
            });
            pruneHistoryLog();
            return;
        }
    }

    function performCollabRedo() {
        if (!state || state.destroyed || !state.cm) return;
        if (state.readonly || state.composing || state.cfg.mode === 'nogroup' || state.fatalMessage) return;
        if (!state.applyingRemote) emitLocal();
        if (!state.redoStack || !state.redoStack.length) return;
        state.lastOwnMerge = null;
        var guard = 0;
        while (state.redoStack.length && guard++ < MAX_HISTORY + 10) {
            var entry = state.redoStack.pop();
            var op = transformOpThroughLog(entry.redo, entry.baseIndex);
            if (!op || MdOt.isNoop(op)) continue;
            var oldText = state.cm.getValue();
            var newText = MdOt.apply(oldText, op);
            if (newText === oldText) continue;
            applyCollabText(newText, 'md-history');
            state.historyKind = 'redo';
            try {
                emitLocal();
            } finally {
                state.historyKind = null;
            }
            state.undoStack.push({
                undo: MdOt.diff(newText, oldText),
                baseIndex: state.opLog ? state.opLog.length : 0,
                baseLen: newText.length
            });
            if (state.undoStack.length > MAX_HISTORY) state.undoStack.shift();
            pruneHistoryLog();
            return;
        }
    }

    /* ------------------------------------------------------------ OT 同步 */

    function emitLocal() {
        if (!state || state.composing || state.readonly) return;
        var oldText = state.shadow;
        var newText = state.cm.getValue();
        if (newText === oldText) return;
        var op = MdOt.diff(oldText, newText);
        if (MdOt.isNoop(op)) {
            state.shadow = newText;
            return;
        }
        var kind = state.historyKind || 'edit';
        var canMerge = false;
        if (kind === 'edit' && state.lastOwnMerge && state.undoStack &&
            state.undoStack.length > 0 &&
            state.lastOwnMerge.entry === state.undoStack[state.undoStack.length - 1] &&
            Date.now() - state.lastOwnMerge.time <= TYPING_MERGE_MS &&
            state.lastOwnMerge.entry.baseIndex === state.opLog.length) {
            canMerge = true;
        }
        appendHistoryLog(op, oldText.length, newText.length, kind);
        state.shadow = newText;
        if (kind === 'edit') {
            recordOwnEdit(oldText, newText, canMerge);
        } else {
            state.lastOwnMerge = null;
        }
        pruneHistoryLog();
        state.pending.push({ op: op, cid: makeCid() });
        scheduleDraftSave();
        flush();
        updateStatus();
    }

    var emitTimer = 0;
    function scheduleEmit() {
        if (emitTimer) return;
        emitTimer = setTimeout(function () {
            emitTimer = 0;
            emitLocal();
        }, 0);
    }

    function flush() {
        if (!state || state.readonly) return;
        if (state.batchDepth > 0) return;
        if (state.inflightCid) return;
        if (!state.pending.length) {
            updateStatus();
            return;
        }
        if (state.offline) return;
        var head = state.pending[0];
        if (state.ws && state.wsReady && state.ws.readyState === 1) {
            state.inflightCid = head.cid;
            try {
                state.ws.send(JSON.stringify({
                    t: 'op',
                    token: state.token,
                    baseRev: state.revision,
                    op: head.op,
                    cid: head.cid
                }));
            } catch (e) {
                state.inflightCid = null;
            }
            updateStatus();
            return;
        }
        if (state.httpBusy) return;
        sendOpHttp(head);
    }

    function sendOpHttp(head) {
        if (state.httpBusy) return;
        state.httpBusy = true;
        state.inflightCid = head.cid;
        updateStatus();
        postJson('op', {
            token: state.token,
            baseRev: state.revision,
            op: head.op,
            cid: head.cid
        }).then(function (data) {
            state.httpBusy = false;
            if (!data || !data.ok) {
                state.inflightCid = null;
                if (data && data.code === 'resync') {
                    hardResync();
                    return;
                }
                if (data && data.code === 'readonly') {
                    state.pending = [];
                    setReadonly(true);
                    return;
                }
                if (data && data.code === 'auth') {
                    showFatal((data && data.message) || '协作会话已过期，请刷新页面后重试');
                    return;
                }
                // 网络/服务异常：保留同一 cid 等待重试（服务端按 cid 去重）
                markOffline();
                return;
            }
            if (data.resync) {
                state.inflightCid = null;
                hardResync();
                return;
            }
            state.batchDepth++;
            var ops = data.ops || [];
            try {
                for (var i = 0; i < ops.length; i++) receiveRemoteOp(ops[i]);
            } finally {
                state.batchDepth--;
            }
            if (state.inflightCid === head.cid) {
                // 响应里没带上本次操作的结果，强制重新同步
                state.inflightCid = null;
                hardResync();
                return;
            }
            updateStatus();
            flush();
        }).catch(function () {
            state.httpBusy = false;
            state.inflightCid = null;
            markOffline();
        });
    }

    function receiveRemoteOp(evt) {
        if (!state || !evt) return;
        if (state.resyncing) {
            state.resyncQueue.push(evt);
            return;
        }
        if (state.composing) {
            state.remoteQueue.push(evt);
            return;
        }
        // 先把尚未生成操作的本地输入并入待确认队列，避免远端操作与未提交输入错位
        if (!state.applyingRemote) emitLocal();
        handleRemoteOp(evt);
    }

    function handleRemoteOp(evt) {
        var rev = parseInt(evt.rev, 10) || 0;
        var cid = evt.cid || '';
        // 自己发出的操作被服务端重发去重：本地文档已经包含该操作，直接清理待确认队列
        if (cid && state.pending.length > 0 && state.pending[0].cid === cid && rev <= state.revision) {
            state.pending.shift();
            if (state.inflightCid === cid) state.inflightCid = null;
            flush();
            updateStatus();
            return;
        }
        if (rev <= state.revision) return;
        if (rev !== state.revision + 1) {
            hardResync();
            return;
        }
        if (cid && state.inflightCid === cid && state.pending.length > 0 && state.pending[0].cid === cid) {
            // 自己的操作确认：本地已乐观应用，无需再次应用到文档
            state.pending.shift();
            state.inflightCid = null;
            state.revision = rev;
            state.lastSyncedAt = Date.now();
            scheduleDraftSave();
            updateStatus();
            flush();
            return;
        }
        var op = evt.op || [];
        var i;
        for (i = 0; i < state.pending.length; i++) {
            var res = MdOt.transform(state.pending[i].op, op);
            state.pending[i].op = res[0];
            op = res[1];
        }
        var oldText = state.cm.getValue();
        var newText = MdOt.apply(oldText, op);
        replaceEditorText(newText);
        var appliedOp = MdOt.diff(oldText, newText);
        if (!MdOt.isNoop(appliedOp)) {
            appendHistoryLog(appliedOp, oldText.length, newText.length, 'remote');
            state.lastOwnMerge = null;
            pruneHistoryLog();
        }
        state.revision = rev;
        state.lastSyncedAt = Date.now();
        scheduleDraftSave();
        updateStatus();
        flush();
    }

    function processRemoteQueue() {
        if (!state || state.composing) return;
        var guard = 0;
        while (state.remoteQueue.length && guard < 1000) {
            guard++;
            var item = state.remoteQueue.shift();
            if (item && item.__snapshot) applySnapshot(item.data);
            else handleRemoteOp(item);
        }
    }

    function hardResync() {
        if (!state || state.resyncing) return;
        if (!state.token) return;
        state.resyncing = true;
        state.resyncQueue = [];
        fetchJson('poll&token=' + encodeURIComponent(state.token) + '&since=-1')
            .then(function (data) {
                state.resyncing = false;
                if (!data || !data.ok) {
                    if (data && data.code === 'auth') {
                        showFatal((data && data.message) || '协作会话已过期，请刷新页面后重试');
                    } else {
                        markOffline();
                    }
                    return;
                }
                applySnapshot(data);
                var queue = state.resyncQueue;
                state.resyncQueue = [];
                state.batchDepth++;
                try {
                    for (var i = 0; i < queue.length; i++) handleRemoteOp(queue[i]);
                } finally {
                    state.batchDepth--;
                }
                flush();
                updateStatus();
            })
            .catch(function () {
                state.resyncing = false;
                markOffline();
            });
    }

    function applySnapshot(data) {
        var serverContent = data.content == null ? '' : String(data.content);
        var local = state.cm.getValue();
        var hasUnsynced = state.pending.length > 0 || state.inflightCid !== null;
        var target = (!data.readonly && hasUnsynced) ? local : serverContent;
        setEditorRaw(target);
        state.shadow = target;
        state.revision = parseInt(data.revision, 10) || 0;
        state.pending = [];
        state.inflightCid = null;
        state.remoteQueue = [];
        if (target !== serverContent) {
            var diffOp = MdOt.diff(serverContent, target);
            if (!MdOt.isNoop(diffOp)) state.pending.push({ op: diffOp, cid: makeCid() });
        }
        if (typeof data.title === 'string' && !isTitleFocused()) setTitleText(data.title);
        if (typeof data.readonly !== 'undefined') {
            if (!!data.readonly !== state.readonly) setReadonly(!!data.readonly);
        }
        if (data.online) applyPresence(data.online);
        if (data.lastSave) {
            state.lastSave = data.lastSave;
            state.submitted = true;
        }
        if (data.readonly) {
            state.pending = [];
            state.inflightCid = null;
        }
        scheduleDraftSave();
        updateStatus();
        flush();
    }

    /* ------------------------------------------------------------ 标题同步 */

    function applyRemoteTitle(msg) {
        if (!msg || msg.self) return;
        var t = typeof msg.title === 'string' ? msg.title : '';
        state.serverTitle = t;
        if (!isTitleFocused()) setTitleText(t);
    }

    function sendTitleNow() {
        if (!state || state.readonly || !state.token) return;
        var title = getTitleText();
        if (title === state.lastTitleSent) return;
        state.lastTitleSent = title;
        if (state.ws && state.wsReady && state.ws.readyState === 1) {
            try {
                state.ws.send(JSON.stringify({ t: 'title', token: state.token, title: title }));
            } catch (e) { }
        } else {
            postJson('title', { token: state.token, title: title }).then(function (data) {
                if (data && data.ok && typeof data.title === 'string' && !isTitleFocused()) {
                    setTitleText(data.title);
                }
            }).catch(function () {
                state.lastTitleSent = null;
            });
        }
        scheduleDraftSave();
    }

    function scheduleTitleSend(delay) {
        if (state.titleTimer) clearTimeout(state.titleTimer);
        state.titleTimer = setTimeout(function () {
            state.titleTimer = 0;
            if (state.titleComposing) return;
            sendTitleNow();
        }, delay);
    }

    function bindTitle() {
        var el = getTitleEl();
        if (!el) return;
        el.addEventListener('keydown', function (e) {
            if (e.keyCode === 13) {
                e.preventDefault();
                el.blur();
            }
        });
        el.addEventListener('input', function () {
            if (state.readonly) return;
            scheduleTitleSend(350);
            scheduleDraftSave();
        });
        el.addEventListener('compositionstart', function () { state.titleComposing = true; });
        el.addEventListener('compositionend', function () {
            state.titleComposing = false;
            scheduleTitleSend(150);
        });
        el.addEventListener('blur', function () {
            if (!state.readonly && state.lastTitleSent !== getTitleText()) sendTitleNow();
        });
    }

    /* ------------------------------------------------------------ WebSocket 与轮询 */

    function setMode(mode) {
        if (!state) return;
        state.mode = mode;
        if (mode !== 'offline') state.offline = false;
        updateStatus();
    }

    function markOffline() {
        if (!state) return;
        state.offline = true;
        state.mode = 'offline';
        saveDraftNow();
        updateStatus();
        startPolling();
    }

    function showFatal(message) {
        if (!state) return;
        state.fatalMessage = message || '协作连接异常，请刷新页面后重试';
        state.pending = [];
        state.inflightCid = null;
        stopPolling();
        if (state.ws) {
            try { state.ws.close(); } catch (e) { }
            state.ws = null;
            state.wsReady = false;
        }
        setReadonly(true);
        updateStatus();
    }

    function handleWsMessage(msg) {
        if (!msg || !msg.t) return;
        var t = msg.t;
        if (t === 'presence') {
            applyPresence(msg.members || []);
            return;
        }
        if (t === 'op') {
            receiveRemoteOp(msg);
            return;
        }
        if (t === 'ops') {
            var list = msg.ops || [];
            if (!state.composing && !state.applyingRemote) emitLocal();
            state.batchDepth++;
            try {
                for (var i = 0; i < list.length; i++) handleRemoteOp(list[i]);
            } finally {
                state.batchDepth--;
            }
            updateStatus();
            flush();
            return;
        }
        if (t === 'snapshot') {
            if (state.composing) {
                state.remoteQueue.push({ __snapshot: true, data: msg });
            } else {
                applySnapshot(msg);
            }
            return;
        }
        if (t === 'title') {
            applyRemoteTitle(msg);
            return;
        }
        if (t === 'saved') {
            state.submitted = true;
            state.lastSave = {
                snum: msg.snum || '',
                sname: msg.sname || '',
                time: msg.time || ''
            };
            updateStatus();
            return;
        }
        if (t === 'cursor') {
            setRemoteCursor(msg.snum, msg.sname, parseInt(msg.line, 10) || 0, parseInt(msg.ch, 10) || 0);
            return;
        }
        if (t === 'error') {
            handleServerError(msg);
            return;
        }
    }

    function handleServerError(msg) {
        var code = msg && msg.code ? msg.code : '';
        if (code === 'auth') {
            showFatal((msg && msg.message) || '协作会话已过期，请刷新页面后重试');
            return;
        }
        if (code === 'readonly') {
            state.pending = [];
            state.inflightCid = null;
            setReadonly(true);
            return;
        }
        if (code === 'resync') {
            hardResync();
            return;
        }
    }

    function connectWs() {
        if (!state || state.destroyed || !state.token) return;
        if (state.ws && (state.ws.readyState === 0 || state.ws.readyState === 1)) return;
        var host = root.location.hostname || 'localhost';
        var proto = root.location.protocol === 'https:' ? 'wss:' : 'ws:';
        var url = proto + '//' + host + ':8188/';
        var ws;
        try {
            ws = new root.WebSocket(url);
        } catch (e) {
            startPolling();
            return;
        }
        state.ws = ws;
        ws.onopen = function () {
            if (state.ws !== ws) return;
            state.wsReady = true;
            state.offline = false;
            state.wsAttempts = 0;
            setMode('ws');
            stopPolling();
            try {
                ws.send(JSON.stringify({ t: 'hello', token: state.token, since: state.revision }));
            } catch (e) { }
            flush();
            sendCursor(true);
            updateStatus();
        };
        ws.onmessage = function (evt) {
            if (state.ws !== ws) return;
            var msg;
            try { msg = JSON.parse(evt.data); } catch (e) { return; }
            handleWsMessage(msg);
        };
        ws.onclose = function () {
            if (state.ws !== ws) return;
            state.ws = null;
            state.wsReady = false;
            // 连接中断时未确认的操作可能已送达也可能未送达：保留同一 cid 重发，由服务端去重
            if (state.inflightCid) state.inflightCid = null;
            if (state.fatalMessage) return;
            setMode('poll');
            startPolling();
            scheduleWsReconnect();
        };
        ws.onerror = function () {
            if (state.ws !== ws) return;
            try { ws.close(); } catch (e) { }
        };
    }

    function scheduleWsReconnect() {
        if (!state || state.wsReconnectTimer || state.destroyed) return;
        state.wsReconnectTimer = setTimeout(function () {
            state.wsReconnectTimer = null;
            if (state.destroyed || !state.token) return;
            if (state.ws && (state.ws.readyState === 0 || state.ws.readyState === 1)) return;
            connectWs();
        }, 4000);
    }

    function startPolling() {
        if (!state || state.pollTimer || state.destroyed) return;
        if (state.ws && state.wsReady) return;
        state.pollTimer = setInterval(pollOnce, 550);
        pollOnce();
    }

    function stopPolling() {
        if (!state) return;
        if (state.pollTimer) {
            clearInterval(state.pollTimer);
            state.pollTimer = null;
        }
    }

    function pollOnce() {
        if (!state || state.polling || state.destroyed || state.wsReady || !state.token) return;
        if (state.ws && (state.ws.readyState === 0)) return;
        state.polling = true;
        fetchJson('poll&token=' + encodeURIComponent(state.token) + '&since=' + state.revision)
            .then(function (data) {
                state.polling = false;
                if (!data || !data.ok) {
                    if (data && data.code === 'auth') {
                        showFatal((data && data.message) || '协作会话已过期，请刷新页面后重试');
                    } else {
                        markOffline();
                    }
                    return;
                }
                if (state.wsReady) return;
                state.offline = false;
                setMode('poll');
                state.lastSyncedAt = Date.now();
                if (typeof data.readonly !== 'undefined' && !!data.readonly !== state.readonly) {
                    if (data.readonly) {
                        state.pending = [];
                        state.inflightCid = null;
                    }
                    setReadonly(!!data.readonly);
                }
                if (data.online) applyPresence(data.online);
                if (data.lastSave) {
                    state.lastSave = data.lastSave;
                    state.submitted = true;
                }
                if (data.snapshot) {
                    applySnapshot(data);
                    return;
                }
                var ops = data.ops || [];
                if (ops.length) {
                    if (state.composing) {
                        for (var i = 0; i < ops.length; i++) state.remoteQueue.push(ops[i]);
                    } else {
                        emitLocal();
                        state.batchDepth++;
                        try {
                            for (var j = 0; j < ops.length; j++) handleRemoteOp(ops[j]);
                        } finally {
                            state.batchDepth--;
                        }
                    }
                }
                updateStatus();
                flush();
            })
            .catch(function () {
                state.polling = false;
                markOffline();
            });
    }

    /* ------------------------------------------------------------ 保存与状态渲染 */

    function dataUrlToBlob(dataURI) {
        var mimeString = dataURI.split(',')[0].split(':')[1].split(';')[0];
        var byteString = atob(dataURI.split(',')[1]);
        var arrayBuffer = new ArrayBuffer(byteString.length);
        var intArray = new Uint8Array(arrayBuffer);
        for (var i = 0; i < byteString.length; i++) intArray[i] = byteString.charCodeAt(i);
        return new Blob([intArray], { type: mimeString });
    }

    function buildCover(done) {
        var preview = document.getElementById('md-preview');
        if (!preview || typeof root.html2canvas !== 'function') {
            done(null);
            return;
        }
        var finished = false;
        var timer = setTimeout(function () {
            if (!finished) {
                finished = true;
                done(null);
            }
        }, 6000);
        try {
            root.html2canvas(preview).then(function (canvas) {
                if (finished) return;
                finished = true;
                clearTimeout(timer);
                try {
                    var dataUrl = canvas.toDataURL('image/jpeg', 0.5);
                    done(dataUrlToBlob(dataUrl));
                } catch (e) {
                    done(null);
                }
            }).catch(function () {
                if (!finished) {
                    finished = true;
                    clearTimeout(timer);
                    done(null);
                }
            });
        } catch (e) {
            if (!finished) {
                finished = true;
                clearTimeout(timer);
                done(null);
            }
        }
    }

    function waitForSync(timeout, cb) {
        var start = Date.now();
        (function check() {
            if (!state || (state.pending.length === 0 && !state.inflightCid && !state.resyncing)) {
                cb(true);
                return;
            }
            if (Date.now() - start > timeout) {
                cb(false);
                return;
            }
            flush();
            setTimeout(check, 100);
        })();
    }

    function handleSaveError(data) {
        var code = data && data.code ? data.code : '';
        var msg = (data && data.message) || '保存失败，请稍后重试';
        if (code === 'readonly') {
            state.pending = [];
            state.inflightCid = null;
            setReadonly(true);
        } else if (code === 'auth') {
            showFatal(msg);
        }
        alert(msg);
        updateStatus();
    }

    function save() {
        if (!state) return;
        if (state.cfg.mode === 'nogroup') {
            alert('本活动为小组协作，你还没有分组，请联系老师分组后再保存');
            return;
        }
        if (state.readonly) {
            alert('老师已评价本组作品，不能再提交');
            return;
        }
        if (state.saving) return;
        if (!state.token) {
            alert('协作尚未连接完成，请稍候再试');
            return;
        }
        if (state.offline) {
            alert('当前网络异常，修改已暂存在本机，请检查网络后重试');
            return;
        }
        var content = state.cm.getValue();
        if (!content || !content.replace(/\s+/g, '')) {
            alert('请先写作，才可以保存！');
            return;
        }
        if (state.titleTimer) {
            clearTimeout(state.titleTimer);
            state.titleTimer = 0;
            sendTitleNow();
        }
        state.saving = true;
        updateStatus();
        waitForSync(6000, function (ok) {
            if (!ok) {
                state.saving = false;
                updateStatus();
                alert('还有修改尚未同步完成，请稍候再试');
                return;
            }
            buildCover(function (coverBlob) {
                var fd = new FormData();
                fd.append('title', getTitleText());
                if (coverBlob) fd.append('cover', coverBlob, 'cover.jpg');
                fd.append('content', state.cm.getValue());
                fd.append('ext', 'markdown');
                fd.append('lid', state.cfg.lid);
                fd.append('token', state.token);
                postForm('save&lid=' + encodeURIComponent(state.cfg.lid) + '&token=' + encodeURIComponent(state.token), fd)
                    .then(function (data) {
                        state.saving = false;
                        if (data && data.ok) {
                            state.submitted = true;
                            state.lastSave = {
                                snum: data.snum,
                                sname: data.sname,
                                time: data.savedAt || data.time
                            };
                            removeDraft();
                            if (typeof data.title === 'string' && data.title && getTitleText() !== data.title) {
                                setTitleText(data.title);
                            }
                            updateStatus();
                            alert('保存成功，已提交给老师！');
                        } else {
                            handleSaveError(data);
                        }
                    })
                    .catch(function () {
                        state.saving = false;
                        updateStatus();
                        alert('保存失败：网络异常，请检查网络后重试（草稿已保存在本机）');
                    });
            });
        });
    }

    /* ------------------------------------------------------------ 初始化 */

    function showBar() {
        if (state.barEl) state.barEl.style.display = 'flex';
    }

    function handleJoinFailure(data) {
        var msg = (data && data.message) || '进入小组协作失败，请刷新页面后重试';
        if (data && data.code === 'nogroup') {
            state.cfg.mode = 'nogroup';
            showBar();
            setReadonly(true);
            updateStatus();
            return;
        }
        showBar();
        showFatal(msg);
    }

    function handleDraftAfterJoin(data) {
        if (state.readonly) {
            removeDraft();
            return;
        }
        var draft = readDraft();
        if (!draft) {
            scheduleDraftSave();
            return;
        }
        var serverContent = data.content == null ? '' : String(data.content);
        if (draft.c === serverContent) {
            removeDraft();
            return;
        }
        var recover = root.confirm('检测到本机有尚未同步的草稿（' + formatDraftTime(draft.ts) + '），是否恢复到小组文档？\n\n确定：恢复草稿内容\n取消：使用小组最新内容');
        if (!recover) {
            removeDraft();
            return;
        }
        var diffOp = MdOt.diff(serverContent, draft.c);
        setEditorRaw(draft.c);
        state.shadow = draft.c;
        if (!MdOt.isNoop(diffOp)) {
            state.pending.push({ op: diffOp, cid: makeCid() });
            flush();
        }
        if (draft.t && draft.t !== getTitleText()) {
            setTitleText(draft.t);
            state.lastTitleSent = null;
            scheduleTitleSend(100);
        }
        scheduleDraftSave();
        updateStatus();
    }

    function joinAndStart() {
        state.mode = 'loading';
        updateStatus();
        fetchJson('join&lid=' + encodeURIComponent(state.cfg.lid))
            .then(function (data) {
                if (!state || state.destroyed) return;
                if (!data || !data.ok) {
                    handleJoinFailure(data);
                    return;
                }
                state.token = data.token;
                state.room = data.room;
                state.revision = parseInt(data.revision, 10) || 0;
                state.readonly = !!data.readonly;
                state.lastSave = data.lastSave || null;
                state.submitted = !!(data.lastSave && data.lastSave.time);
                state.mode = 'poll';
                showBar();
                setEditorRaw(data.content == null ? '' : String(data.content));
                state.shadow = state.cm.getValue();
                setTitleText(data.title == null ? '' : String(data.title));
                applyPresence(data.online || data.members || []);
                setReadonly(state.readonly);
                if (state.readonly) {
                    state.pending = [];
                }
                handleDraftAfterJoin(data);
                updateStatus();
                connectWs();
                if (!state.ws) startPolling();
            })
            .catch(function () {
                if (!state || state.destroyed) return;
                showBar();
                showFatal('进入小组协作失败：网络异常，请刷新页面后重试');
            });
    }

    function initCollabMode(editor, cfg) {
        state = {
            cfg: cfg,
            mdEditor: editor,
            cm: editor.cm || editor.codemirror,
            statusEl: document.getElementById('mdCollabStatus'),
            peersEl: document.getElementById('mdCollabPeers'),
            barEl: document.getElementById('mdCollabBar'),
            token: '',
            room: '',
            revision: 0,
            pending: [],
            inflightCid: null,
            opLog: [],
            undoStack: [],
            redoStack: [],
            lastOwnMerge: null,
            historyKind: null,
            shadow: '',
            applyingRemote: false,
            composing: false,
            remoteQueue: [],
            resyncQueue: [],
            resyncing: false,
            batchDepth: 0,
            ws: null,
            wsReady: false,
            wsAttempts: 0,
            wsReconnectTimer: null,
            pollTimer: null,
            polling: false,
            httpBusy: false,
            online: [],
            cursors: {},
            readonly: false,
            saving: false,
            submitted: false,
            lastSave: null,
            lastSyncedAt: 0,
            mode: 'loading',
            offline: false,
            fatalMessage: '',
            draftTimer: null,
            cursorTimer: null,
            lastCursorSent: '',
            titleTimer: null,
            titleComposing: false,
            lastTitleSent: '',
            serverTitle: '',
            cidSeq: 0,
            clientTag: Math.random().toString(36).slice(2, 8),
            destroyed: false
        };
        if (!state.cm) {
            showBar();
            showFatal('编辑器尚未就绪，请刷新页面后重试');
            return;
        }

        // 协作模式接管撤销/重做：只撤销/重做自己的编辑，避免误撤组员内容
        state.cm.undo = function () { performCollabUndo(); };
        state.cm.redo = function () { performCollabRedo(); };

        // 加入前先只读，避免在服务端快照到达前产生本地编辑
        setReadonly(true);
        showBar();
        bindTitle();

        state.cm.on('change', function () {
            if (state.applyingRemote) return;
            if (state.composing) return;
            scheduleEmit();
        });

        var wrapper = state.cm.getWrapperElement();
        if (wrapper) {
            wrapper.addEventListener('compositionstart', function () {
                state.composing = true;
            });
            wrapper.addEventListener('compositionend', function () {
                state.composing = false;
                setTimeout(function () {
                    if (!state || state.destroyed) return;
                    emitLocal();
                    processRemoteQueue();
                    scheduleDraftSave();
                }, 60);
            });
        }

        state.cm.on('cursorActivity', function () {
            if (state.cursorTimer) return;
            state.cursorTimer = setTimeout(function () {
                state.cursorTimer = 0;
                sendCursor(false);
            }, 100);
        });

        var titleEl = getTitleEl();
        if (titleEl) {
            titleEl.addEventListener('input', function () {
                if (!state.titleElBound) state.titleElBound = true;
            });
        }

        function onPageHide() {
            if (!state || state.destroyed) return;
            saveDraftNow();
        }
        root.addEventListener('pagehide', onPageHide);
        root.addEventListener('beforeunload', onPageHide);
        document.addEventListener('visibilitychange', function () {
            if (!state || state.destroyed) return;
            if (document.hidden) {
                saveDraftNow();
            } else if (state.token && !state.wsReady) {
                connectWs();
                if (!state.ws) startPolling();
            }
        });

        joinAndStart();
    }

    function init(editor, cfg) {
        cfg = cfg || {};
        if (!cfg || !cfg.mode || cfg.mode === 'personal') return;
        if (cfg.mode === 'nogroup') {
            state = {
                cfg: cfg,
                mdEditor: editor,
                cm: editor.cm || editor.codemirror,
                statusEl: document.getElementById('mdCollabStatus'),
                peersEl: document.getElementById('mdCollabPeers'),
                barEl: document.getElementById('mdCollabBar'),
                pending: [],
                inflightCid: null,
                online: [],
                cursors: {},
                readonly: true,
                mode: 'nogroup',
                titleTimer: null,
                draftTimer: null,
                cursorTimer: null
            };
            showBar();
            state.cm.setOption('readOnly', true);
            var titleEl = document.getElementById('mdTitle');
            if (titleEl) titleEl.setAttribute('contenteditable', 'false');
            updateStatus();
            return;
        }
        initCollabMode(editor, cfg);
    }

    function isCollabMode() {
        return !!(state && state.cfg && (state.cfg.mode === 'collab' || state.cfg.mode === 'nogroup'));
    }

    root.MdCollab = {
        init: init,
        save: save,
        isCollabMode: isCollabMode
    };
})(typeof window !== 'undefined' ? window : this);
