/*
 * 在线协作感知（阶段 B）：同组在线成员位置展示 + 版本更新提示。
 *
 * 约束：
 * 1. 只读取 iframe 内应用的公开状态与事件（同源），不改 vibeoffice/app 下任何文件；
 * 2. 仅当活动开启协作（cfg.coop）、有分组（cfg.gid）且不是教师预览时启动；
 * 3. 每 1 秒心跳一次，位置变化时即时补发；离开/隐藏标签页停止上报；
 * 4. 协作信息失败不影响编辑与保存。
 */
(function () {
    var cfg = window.__voConfig;
    if (!cfg || !cfg.coop || !cfg.gid || cfg.mode === 'preview' || !cfg.presenceUrl) return;

    var frame = document.getElementById('voFrame');
    var stage = document.querySelector('.vo-stage');
    var collabBar = document.getElementById('voCollabBar');
    var peerList = document.getElementById('voPeerList');
    var softHint = document.getElementById('voSoftHint');
    var banner = document.getElementById('voBanner');
    var bannerText = document.getElementById('voBannerText');
    var bannerLoad = document.getElementById('voBannerLoad');
    var bannerClose = document.getElementById('voBannerClose');
    var overlay = document.getElementById('voPeers');
    var assignRow = document.getElementById('voAssignRow');
    var assignMine = document.getElementById('voAssignMine');
    var assignBtn = document.getElementById('voAssignBtn');
    var assignPanel = document.getElementById('voAssignPanel');
    var assignList = document.getElementById('voAssignList');
    var assignSave = document.getElementById('voAssignSave');
    var assignClear = document.getElementById('voAssignClear');
    var assignClose = document.getElementById('voAssignClose');

    var COLORS = ['#2563eb', '#dc2626', '#059669', '#d97706', '#7c3aed', '#0891b2', '#be185d', '#4d7c0f'];
    var selfSnum = cfg.snum || '';
    var tabId = makeTabId();
    var lastPos = { type: 'none', label: '' };
    var lastPosKey = '';
    var localSheet = '';
    var members = [];
    var serverVersion = null;
    var dismissedVersion = 0;
    var inflight = false;
    var pendingSend = false;
    var failCount = 0;
    var lastSendAt = 0;
    var stopped = false;
    var hidden = document.hidden;
    var timer = 0;
    var sampler = 0;
    var groupChangedNotified = false;
    var assignData = null;
    var assignBusy = false;
    var assignTimer = 0;

    /* D4 自适应心跳：活跃（选区变化/有未保存修改）1s，空闲 8s 后降到 2s，空闲 25s 后降到 3s。
       位置变化与保存成功仍会立即补发一次，保证位置跟随和版本提示的及时性。 */
    var HB_ACTIVE = 1000;
    var HB_IDLE1 = 2000;
    var HB_IDLE2 = 3000;
    var ACTIVE_WINDOW = 8000;
    var IDLE1_WINDOW = 25000;
    var lastActivity = Date.now();
    var hbSent = 0;
    var lastDelay = 0;

    function heartbeatDelay() {
        if (isDirty()) return HB_ACTIVE;
        var idle = Date.now() - lastActivity;
        if (idle < ACTIVE_WINDOW) return HB_ACTIVE;
        if (idle < IDLE1_WINDOW) return HB_IDLE1;
        return HB_IDLE2;
    }

    /* ------------------------------------------------------------ 基础工具 */

    function shell() {
        return window.__voShell || null;
    }

    function isDirty() {
        var s = shell();
        return !!(s && typeof s.getDirty === 'function' && s.getDirty());
    }

    function localVersion() {
        var s = shell();
        if (s && typeof s.getVersion === 'function') return s.getVersion() || 0;
        return cfg.version || 0;
    }

    function appWin() {
        var s = shell();
        if (s && typeof s.getWindow === 'function') {
            var w = s.getWindow();
            if (w && w.L) return w;
        }
        try {
            if (frame && frame.contentWindow) return frame.contentWindow;
        } catch (e) {
        }
        return null;
    }

    function makeTabId() {
        var key = 'vo_collab_tab';
        try {
            var existing = window.sessionStorage.getItem(key);
            if (existing) return existing;
            var id = 't-' + Math.random().toString(36).slice(2, 10);
            window.sessionStorage.setItem(key, id);
            return id;
        } catch (e) {
            return 't-' + Math.random().toString(36).slice(2, 10);
        }
    }

    function colorOf(snum) {
        var hash = 0;
        var s = String(snum || '');
        for (var i = 0; i < s.length; i++) hash = (hash * 31 + s.charCodeAt(i)) >>> 0;
        return COLORS[hash % COLORS.length];
    }

    function isSelf(m) {
        return selfSnum && String(m.snum || '').toLowerCase() === selfSnum.toLowerCase();
    }

    function colName(c) {
        var s = '';
        c = c + 1;
        while (c > 0) {
            var m = (c - 1) % 26;
            s = String.fromCharCode(65 + m) + s;
            c = Math.floor((c - 1) / 26);
        }
        return s;
    }

    function cellLabel(r, c) {
        return colName(c) + (r + 1);
    }

    /* ------------------------------------------------------------ 位置采集 */

    function collectLedger(win) {
        var sheet = null;
        var sel = null;
        try {
            var grid = win.L && win.L.grid;
            if (grid && typeof grid.sheet === 'function' && typeof grid.sel === 'function') {
                sheet = grid.sheet();
                sel = grid.sel();
            }
        } catch (e) {
        }
        if (!sheet || !sel) {
            try {
                var A = win.L.app;
                var b = A.books[A.cur];
                sheet = b.sheets[b.active];
                sel = sheet.view.sel;
            } catch (e) {
                return { type: 'none', label: '' };
            }
        }
        if (!sheet || !sel) return { type: 'none', label: '' };

        var rg = (sel.ranges && sel.ranges.length) ? sel.ranges[0] : null;
        if (!rg) {
            if (typeof sel.r !== 'number' || typeof sel.c !== 'number') return { type: 'none', label: '' };
            rg = { r1: sel.r, c1: sel.c, r2: sel.r, c2: sel.c };
        }
        var r1 = Number(rg.r1), c1 = Number(rg.c1), r2 = Number(rg.r2), c2 = Number(rg.c2);
        if (isNaN(r1) || isNaN(c1)) return { type: 'none', label: '' };
        if (isNaN(r2)) r2 = r1;
        if (isNaN(c2)) c2 = c1;
        if (r2 < r1) { var tr = r1; r1 = r2; r2 = tr; }
        if (c2 < c1) { var tc = c1; c1 = c2; c2 = tc; }

        var sheetName = sheet.name || 'Sheet1';
        localSheet = sheetName;
        var text = sheetName + '!' + cellLabel(r1, c1);
        if (r1 !== r2 || c1 !== c2) text += ':' + cellLabel(r2, c2);
        return { type: 'cell', sheet: sheetName, r: r1, c: c1, r2: r2, c2: c2, label: text };
    }

    function collectQuire(win) {
        try {
            var sel = win.getSelection ? win.getSelection() : null;
            var root = win.L && win.L.layout && win.L.layout.root;
            if (!sel || !sel.rangeCount || !root) return { type: 'none', label: '' };
            var node = sel.anchorNode;
            if (!node || !root.contains(node)) return { type: 'none', label: '' };
            var el = node.nodeType === 1 ? node : node.parentNode;
            var para = null;
            while (el && el !== root) {
                if (el.nodeType === 1 && el.classList && el.classList.contains('p')) {
                    para = el;
                    break;
                }
                el = el.parentNode;
            }
            if (!para) return { type: 'none', label: '' };
            var paras = root.querySelectorAll('.p');
            var idx = Array.prototype.indexOf.call(paras, para) + 1;
            if (idx <= 0) return { type: 'none', label: '' };
            return { type: 'para', para: idx, label: '第 ' + idx + ' 段' };
        } catch (e) {
            return { type: 'none', label: '' };
        }
    }

    function collectLectern(win) {
        try {
            var ed = win.L && win.L.ed;
            if (!ed || typeof ed.idx !== 'number') return { type: 'none', label: '' };
            var n = ed.idx + 1;
            return { type: 'slide', slide: n, label: '第 ' + n + ' 页' };
        } catch (e) {
            return { type: 'none', label: '' };
        }
    }

    function collectCurrent() {
        var win = appWin();
        var pos = { type: 'none', label: '' };
        if (win && win.L) {
            try {
                if (cfg.app === 'ledger') pos = collectLedger(win);
                else if (cfg.app === 'lectern') pos = collectLectern(win);
                else pos = collectQuire(win);
            } catch (e) {
                pos = { type: 'none', label: '' };
            }
        }
        lastPos = pos || { type: 'none', label: '' };
        lastPosKey = JSON.stringify(lastPos);
        return lastPos;
    }

    /* ------------------------------------------------------------ 心跳上报 */

    function scheduleNext(delay) {
        clearTimeout(timer);
        if (stopped || hidden) return;
        lastDelay = delay;
        timer = setTimeout(function () {
            if (inflight) {
                scheduleNext(500);
                return;
            }
            sendHeartbeat();
        }, delay);
    }

    function sendHeartbeat() {
        if (stopped || hidden || inflight) return;
        inflight = true;
        pendingSend = false;
        lastSendAt = Date.now();
        hbSent++;
        var pos = collectCurrent();
        var payload = {
            tabId: tabId,
            app: cfg.app,
            dirty: isDirty(),
            version: localVersion(),
            pos: {
                type: pos.type || 'none',
                label: pos.label || '',
                sheet: pos.sheet || '',
                r: pos.r || 0,
                c: pos.c || 0,
                r2: pos.r2 || 0,
                c2: pos.c2 || 0,
                para: pos.para || 0,
                slide: pos.slide || 0
            }
        };

        fetch(cfg.presenceUrl, {
            method: 'POST',
            credentials: 'same-origin',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        })
            .then(function (response) {
                if (!response.ok) throw new Error('HTTP ' + response.status);
                return response.json();
            })
            .then(function (data) {
                inflight = false;
                if (!data || !data.ok) {
                    if (data && data.code === 'kicked') {
                        // 教师强制下线：停掉心跳，避免把学生重新加回在线表
                        stopped = true;
                        if (collabBar) collabBar.hidden = true;
                        var st = document.getElementById('voStatus');
                        if (st) st.textContent = data.message || '你已被老师暂时下线，请稍后再试';
                        return;
                    }
                    if (data && (data.code === 'nogroup' || data.code === 'notcoop')) {
                        stopped = true;
                        if (collabBar) collabBar.hidden = true;
                        return;
                    }
                    throw new Error((data && data.message) || 'bad response');
                }
                failCount = 0;
                handleResponse(data);
                scheduleNext(heartbeatDelay());
                if (pendingSend) {
                    pendingSend = false;
                    setTimeout(function () {
                        if (!inflight) sendHeartbeat();
                    }, 150);
                }
            })
            .catch(function () {
                inflight = false;
                failCount++;
                if (failCount >= 3) showUnavailable();
                scheduleNext(failCount >= 3 ? 30000 : 2000);
            });
    }

    function showUnavailable() {
        if (collabBar) collabBar.hidden = false;
        if (peerList) {
            while (peerList.firstChild) peerList.removeChild(peerList.firstChild);
            var span = document.createElement('span');
            span.className = 'vo-peer-empty';
            span.textContent = '协作信息暂不可用（编辑与保存不受影响）';
            peerList.appendChild(span);
        }
        if (overlay) {
            while (overlay.firstChild) overlay.removeChild(overlay.firstChild);
        }
        if (softHint) softHint.hidden = true;
    }

    function sendBye() {
        try {
            if (navigator.sendBeacon) {
                navigator.sendBeacon(cfg.presenceUrl + '&bye=1&tabId=' + encodeURIComponent(tabId));
            }
        } catch (e) {
        }
    }

    /* ------------------------------------------------------------ 响应渲染 */

    function handleResponse(data) {
        if (data.groupId && cfg.gid && Number(data.groupId) !== Number(cfg.gid) && !groupChangedNotified) {
            groupChangedNotified = true;
            showBannerNotice('分组已发生变化，请刷新本页后再继续协作。', false);
        }
        serverVersion = data.version || { n: 0 };
        members = data.members || [];
        renderPeerList();
        renderOverlay();
        updateSoftHint();
        updateBanner();
    }

    function renderPeerList() {
        if (!collabBar || !peerList) return;
        collabBar.hidden = false;
        while (peerList.firstChild) peerList.removeChild(peerList.firstChild);

        var title = document.createElement('span');
        title.className = 'vo-peer-title';
        title.textContent = '同组在线';
        peerList.appendChild(title);

        if (!members.length) {
            var empty = document.createElement('span');
            empty.className = 'vo-peer-empty';
            empty.textContent = '暂无其他在线成员';
            peerList.appendChild(empty);
            return;
        }

        for (var i = 0; i < members.length; i++) {
            var m = members[i];
            var item = document.createElement('span');
            item.className = 'vo-peer' + (isSelf(m) ? ' is-self' : '');
            item.title = '学号 ' + (m.snum || '');

            var dot = document.createElement('i');
            dot.className = 'vo-peer-dot';
            dot.style.background = colorOf(m.snum);
            item.appendChild(dot);

            var name = document.createElement('span');
            name.className = 'vo-peer-name';
            name.textContent = (m.leader ? '★ ' : '') + (m.sname || m.snum || '') + (isSelf(m) ? '（我）' : '');
            item.appendChild(name);

            var bits = [];
            if (m.pos && m.pos.label && m.pos.type && m.pos.type !== 'none') bits.push(m.pos.label);
            if (m.dirty) bits.push('未保存');
            if (bits.length) {
                var info = document.createElement('span');
                info.className = 'vo-peer-pos';
                info.textContent = bits.join(' · ');
                item.appendChild(info);
            }
            peerList.appendChild(item);
        }
    }

    function updateBanner() {
        if (!banner || !bannerText) return;
        if (banner.getAttribute('data-kind') === 'notice') return;

        var sv = serverVersion || { n: 0 };
        var lv = localVersion();
        if (!(sv.n > lv) || dismissedVersion >= sv.n) {
            if (banner.getAttribute('data-kind') === 'version') {
                banner.hidden = true;
                banner.removeAttribute('data-kind');
            }
            return;
        }

        var who = sv.lastSname || '组员';
        var t = sv.time || '';
        if (t.length >= 16) t = t.substring(11, 16);
        var text = who + ' 已在 ' + t + ' 保存新版本（第 ' + sv.n + ' 版）';
        if (isDirty()) {
            text += '；你本地还有未保存修改，保存时会提示冲突';
            if (bannerLoad) bannerLoad.hidden = true;
        } else {
            if (bannerLoad) bannerLoad.hidden = false;
        }
        bannerText.textContent = text;
        banner.setAttribute('data-kind', 'version');
        banner.hidden = false;
    }

    function showBannerNotice(text, withLoad) {
        if (!banner || !bannerText) return;
        bannerText.textContent = text;
        if (bannerLoad) bannerLoad.hidden = !withLoad;
        banner.setAttribute('data-kind', 'notice');
        banner.hidden = false;
    }

    function rectsIntersect(a, b) {
        if (!a || !b) return false;
        if (a.sheet !== b.sheet) return false;
        if (a.r2 < b.r || b.r2 < a.r) return false;
        if (a.c2 < b.c || b.c2 < a.c) return false;
        return true;
    }

    function updateSoftHint() {
        if (!softHint) return;
        if (lastPos.type === 'none' || !members.length) {
            softHint.hidden = true;
            return;
        }
        var names = [];
        for (var i = 0; i < members.length; i++) {
            var m = members[i];
            if (isSelf(m) || !m.pos || m.pos.type !== lastPos.type) continue;
            var p = m.pos;
            if (lastPos.type === 'cell') {
                if (rectsIntersect(lastPos, p)) names.push(m.sname || m.snum);
            } else if (lastPos.type === 'para') {
                if (p.para && p.para === lastPos.para) names.push(m.sname || m.snum);
            } else if (lastPos.type === 'slide') {
                if (p.slide && p.slide === lastPos.slide) names.push(m.sname || m.snum);
            }
        }
        if (!names.length) {
            softHint.hidden = true;
            return;
        }
        var tail = lastPos.type === 'slide' ? ' 也在这一页，注意不要重复修改' : ' 正在编辑同一位置，注意不要重复修改';
        softHint.textContent = names.join('、') + tail;
        softHint.hidden = false;
    }

    function renderOverlay() {
        if (!overlay) return;
        while (overlay.firstChild) overlay.removeChild(overlay.firstChild);
        if (cfg.app !== 'ledger' || !members.length || !frame) return;

        var win = appWin();
        if (!win || !win.L || !win.L.grid || typeof win.L.grid.cellRect !== 'function') return;
        var gridwrap = null;
        try {
            gridwrap = win.document.getElementById('gridwrap');
        } catch (e) {
        }
        if (!gridwrap) return;

        var stageRect = stage ? stage.getBoundingClientRect() : { left: 0, top: 0 };
        var frameRect = frame.getBoundingClientRect();
        var gwRect = gridwrap.getBoundingClientRect();
        var offsetX = frameRect.left - stageRect.left + gwRect.left;
        var offsetY = frameRect.top - stageRect.top + gwRect.top;
        var visW = gwRect.width;
        var visH = gwRect.height;

        for (var i = 0; i < members.length; i++) {
            var m = members[i];
            if (isSelf(m)) continue;
            var p = m.pos;
            if (!p || p.type !== 'cell' || !p.sheet) continue;
            if (localSheet && p.sheet !== localSheet) continue;

            var q1, q2;
            try {
                q1 = win.L.grid.cellRect(p.r, p.c);
                q2 = win.L.grid.cellRect(p.r2, p.c2);
            } catch (e) {
                continue;
            }
            if (!q1 || !q2) continue;
            var left = q1.x;
            var top = q1.y;
            var right = q2.x + q2.w;
            var bottom = q2.y + q2.h;
            if (right < 0 || bottom < 0 || left > visW || top > visH) continue;
            if (left < 0) left = 0;
            if (top < 0) top = 0;
            if (right > visW) right = visW;
            if (bottom > visH) bottom = visH;
            if (right <= left || bottom <= top) continue;

            var box = document.createElement('div');
            box.className = 'vo-peer-box';
            box.style.left = (offsetX + left) + 'px';
            box.style.top = (offsetY + top) + 'px';
            box.style.width = (right - left) + 'px';
            box.style.height = (bottom - top) + 'px';
            box.style.borderColor = colorOf(m.snum);

            var tag = document.createElement('span');
            tag.className = 'vo-peer-tag';
            tag.style.background = colorOf(m.snum);
            tag.textContent = m.sname || m.snum || '';
            box.appendChild(tag);
            overlay.appendChild(box);
        }
    }

    /* ------------------------------------------------------ 组长区间分工（D2） */

    function assignBase() {
        return cfg.assignUrl || ('api/assign.aspx?lid=' + cfg.lid);
    }

    function isLedger() {
        return cfg.app === 'ledger';
    }

    function toastTip(text, warn) {
        if (typeof window.__voToast === 'function') {
            window.__voToast(text, !!warn);
        }
    }

    function loadAssign() {
        if (!isLedger() || stopped || hidden || assignBusy) return;
        fetch(assignBase(), { credentials: 'same-origin', cache: 'no-store' })
            .then(function (r) {
                if (!r.ok) throw new Error('HTTP ' + r.status);
                return r.json();
            })
            .then(function (data) {
                if (!data || !data.ok) return;
                assignData = data;
                renderAssign();
            })
            .catch(function () { });
    }

    function memberRanges(m) {
        return (m && m.ranges) ? m.ranges : [];
    }

    function assignHasAny() {
        var list = (assignData && assignData.members) || [];
        for (var i = 0; i < list.length; i++) {
            if (memberRanges(list[i]).length) return true;
        }
        return false;
    }

    function renderAssign() {
        if (!assignRow) return;
        if (!isLedger() || !assignData) {
            assignRow.hidden = true;
            return;
        }

        var list = assignData.members || [];
        var me = null;
        for (var i = 0; i < list.length; i++) {
            if (isSelf(list[i])) { me = list[i]; break; }
        }
        var myRanges = me ? memberRanges(me) : [];
        var hasAny = assignHasAny();
        var showBtn = !!assignData.leader;
        if (assignMine) {
            if (myRanges.length) {
                assignMine.textContent = '我的分工：' + myRanges.join('、');
                assignMine.hidden = false;
            } else if (hasAny) {
                assignMine.textContent = '我的分工：未分配（保存时仍按合并/冲突处理）';
                assignMine.hidden = false;
            } else {
                assignMine.textContent = '';
                assignMine.hidden = true;
            }
        }
        if (assignBtn) {
            assignBtn.hidden = !showBtn;
        }
        // 没有任何分工信息且不是组长时不占位
        var mineHidden = assignMine ? assignMine.hidden : true;
        var btnHidden = assignBtn ? assignBtn.hidden : true;
        assignRow.hidden = mineHidden && btnHidden;
    }

    function closeAssignPanel() {
        if (assignPanel) assignPanel.hidden = true;
    }

    function buildAssignRows() {
        if (!assignList) return;
        while (assignList.firstChild) assignList.removeChild(assignList.firstChild);
        var list = (assignData && assignData.members) || [];
        for (var i = 0; i < list.length; i++) {
            var m = list[i];
            var row = document.createElement('div');
            row.className = 'vo-assign-item';

            var label = document.createElement('label');
            label.className = 'vo-assign-name';
            label.textContent = (m.leader ? '★ ' : '') + (m.sname || m.snum || '')
                + (m.snum ? '（' + m.snum + '）' : '');
            label.title = label.textContent;
            row.appendChild(label);

            var input = document.createElement('input');
            input.type = 'text';
            input.className = 'vo-assign-input';
            input.setAttribute('data-snum', m.snum || '');
            input.placeholder = '如 A1:C10 或 Sheet1!A1:C10，留空不限制';
            input.value = memberRanges(m).join(', ');
            row.appendChild(input);

            assignList.appendChild(row);
        }
    }

    function openAssignPanel() {
        if (!isLedger() || !assignData || !assignData.leader) return;
        buildAssignRows();
        if (assignPanel) assignPanel.hidden = false;
    }

    function postAssign(body, okText) {
        if (assignBusy) return;
        assignBusy = true;
        if (assignSave) assignSave.disabled = true;
        fetch(assignBase(), {
            method: 'POST',
            credentials: 'same-origin',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(body)
        })
            .then(function (r) { return r.json(); })
            .then(function (data) {
                assignBusy = false;
                if (assignSave) assignSave.disabled = false;
                if (!data || !data.ok) {
                    toastTip((data && data.message) || '分工保存失败', true);
                    return;
                }
                assignData = data;
                renderAssign();
                closeAssignPanel();
                toastTip(okText, false);
            })
            .catch(function () {
                assignBusy = false;
                if (assignSave) assignSave.disabled = false;
                toastTip('分工保存失败：网络异常，请重试', true);
            });
    }

    function saveAssignFromPanel() {
        if (!assignList) return;
        var inputs = assignList.querySelectorAll('.vo-assign-input');
        var ranges = {};
        for (var i = 0; i < inputs.length; i++) {
            var snum = inputs[i].getAttribute('data-snum') || '';
            if (!snum) continue;
            ranges[snum] = inputs[i].value || '';
        }
        postAssign({ ranges: ranges }, '分工已保存，组员保存时将只接受自己区域内的改动');
    }

    if (assignBtn) {
        assignBtn.addEventListener('click', function () {
            openAssignPanel();
        });
    }
    if (assignSave) {
        assignSave.addEventListener('click', function () {
            saveAssignFromPanel();
        });
    }
    if (assignClear) {
        assignClear.addEventListener('click', function () {
            postAssign({ clear: true }, '已清除分工，保存恢复为合并/冲突处理');
        });
    }
    if (assignClose) {
        assignClose.addEventListener('click', function () {
            closeAssignPanel();
        });
    }
    if (assignPanel) {
        assignPanel.addEventListener('click', function (event) {
            if (event.target === assignPanel) closeAssignPanel();
        });
    }

    /* ------------------------------------------------------------ 采样与事件 */

    function tick() {
        if (stopped || hidden) return;
        var oldKey = lastPosKey;
        var pos = collectCurrent();
        if (JSON.stringify(pos) !== oldKey) {
            lastActivity = Date.now();
            pendingSend = true;
            if (!inflight && Date.now() - lastSendAt >= 300) {
                clearTimeout(timer);
                sendHeartbeat();
            }
        }
        // 有未保存修改时保持活跃心跳，组员能及时看到“未保存”
        if (isDirty()) lastActivity = Date.now();
        renderOverlay();
        updateSoftHint();
    }

    if (bannerLoad) {
        bannerLoad.addEventListener('click', function () {
            if (!serverVersion) return;
            var v = serverVersion.n || 0;
            if (!(v > localVersion())) {
                banner.hidden = true;
                return;
            }
            banner.hidden = true;
            var s = shell();
            if (s && typeof s.loadVersion === 'function') {
                s.loadVersion(v);
            }
        });
    }

    if (bannerClose) {
        bannerClose.addEventListener('click', function () {
            if (banner.getAttribute('data-kind') === 'version' && serverVersion) {
                dismissedVersion = serverVersion.n || 0;
            }
            banner.hidden = true;
        });
    }

    document.addEventListener('visibilitychange', function () {
        hidden = document.hidden;
        if (hidden) {
            clearTimeout(timer);
            sendBye();
        } else {
            lastSendAt = 0;
            lastActivity = Date.now();
            scheduleNext(200);
        }
    });

    // 保存成功后立即补报一次，并回到活跃心跳，让组员尽快看到新版本号
    document.addEventListener('vo:saved', function () {
        lastActivity = Date.now();
        pendingSend = true;
        if (!inflight && Date.now() - lastSendAt >= 300) {
            clearTimeout(timer);
            sendHeartbeat();
        }
    });

    window.addEventListener('pagehide', function () {
        stopped = true;
        clearTimeout(timer);
        clearInterval(sampler);
        clearInterval(assignTimer);
        sendBye();
    });

    // 启动：立即上线，然后按自适应间隔心跳（活跃 1s / 空闲 2~3s）；本地每 500ms 采样位置；分工每 5 秒刷新一次
    collectCurrent();
    sendHeartbeat();
    sampler = setInterval(tick, 500);
    loadAssign();
    assignTimer = setInterval(function () {
        if (!hidden && !stopped) loadAssign();
    }, 5000);

    // 供 shell.js 在保存时附带当前位置（用于冲突提示“他当时的位置”）
    window.__voCollab = {
        getPos: function () { return lastPos; },
        getTabId: function () { return tabId; },
        getStats: function () {
            return {
                sent: hbSent,
                lastDelay: lastDelay,
                idle: Date.now() - lastActivity,
                dirty: isDirty(),
                hidden: hidden,
                stopped: stopped
            };
        }
    };
})();
