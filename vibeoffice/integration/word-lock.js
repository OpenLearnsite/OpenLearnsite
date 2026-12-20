/**
 * 在线 Office 文字处理（Word）范例锁定：
 * 开启后学生只能在正文和表格单元格里补充纯文本，不能删除/覆盖范例文字，
 * 不能修改段落/表格/页面等框架结构，也不能改字体格式、插入图片/表格/链接等。
 * 只在外壳层接管 Quire 的编辑入口，不改动 vibeoffice/app 下的编辑器文件。
 */
(function () {
    'use strict';

    var cfg = window.__voConfig;
    if (!cfg || cfg.app !== 'quire' || cfg.mode === 'preview' || !cfg.tplLock) return;

    var installedWin = null;
    var lastHintAt = 0;

    function toast(msg, warn) {
        try {
            if (typeof window.__voToast === 'function') window.__voToast(msg, warn);
        } catch (e) { }
    }

    function setup(win) {
        if (!win || installedWin === win) return;
        var L = win.L;
        if (!L || !L.ed || !L.D || !L.O || !L.app) return;
        var E = L.ed, D = L.D, O = L.O, A = L.app;
        if (typeof E.edit !== 'function' || typeof D.snapshot !== 'function' || E.__voWordLock) return;

        installedWin = win;
        E.__voWordLock = true;
        showTip();

        var locked = false;
        var allow = false;
        var baseline = null;
        var announced = false;

        function blockHint(msg) {
            var now = Date.now();
            if (now - lastHintAt < 900) return;
            lastHintAt = now;
            toast(msg || '范例已锁定：只能在正文中添加文本，不能修改范例或其他内容与格式。', true);
        }

        /* ------------------------------------------------------------ 稳定序列化与范例基线 */

        function stable(v, depth) {
            depth = depth || 0;
            if (depth > 80) return '"[deep]"';
            if (v === null) return 'null';
            var t = typeof v;
            if (t === 'string') return JSON.stringify(v);
            if (t === 'number') return isFinite(v) ? String(v) : 'null';
            if (t === 'boolean') return v ? 'true' : 'false';
            if (t === 'undefined' || t === 'function' || t === 'symbol') return 'null';
            if (Array.isArray(v)) {
                var arr = [];
                for (var i = 0; i < v.length; i++) arr.push(stable(v[i], depth + 1));
                return '[' + arr.join(',') + ']';
            }
            if (v instanceof Date) return 'D' + v.getTime();
            if (Object.prototype.toString.call(v) === '[object ArrayBuffer]') {
                try { return 'AB' + Array.prototype.join.call(new Uint8Array(v), ','); } catch (e) { return '[AB]'; }
            }
            if (typeof ArrayBuffer !== 'undefined' && ArrayBuffer.isView && ArrayBuffer.isView(v)) {
                try { return 'TA' + Array.prototype.join.call(v, ','); } catch (e) { return '[TA]'; }
            }
            if (t === 'object') {
                var keys = Object.keys(v).filter(function (k) {
                    return k.charAt(0) !== '_' && k !== 'paras' && k !== 'owner'
                        && typeof v[k] !== 'function' && v[k] !== undefined;
                }).sort();
                var parts = [];
                for (var j = 0; j < keys.length; j++) {
                    var key = keys[j];
                    parts.push(JSON.stringify(key) + ':' + stable(v[key], depth + 1));
                }
                return '{' + parts.join(',') + '}';
            }
            return JSON.stringify(String(v));
        }

        function rPrSig(rPr) {
            return stable(rPr || {});
        }

        /** 文字是否带颜色底纹：Word 高亮（hl）或字符底纹（shd 有实际填充色） */
        function isShadedRun(it) {
            var rp = it && it.rPr;
            if (!rp) return false;
            if (rp.hl != null && rp.hl !== false) {
                var hl = String(rp.hl).trim().toLowerCase();
                if (hl && hl !== 'none' && hl !== 'auto' && hl !== 'transparent' && hl !== 'false') return true;
            }
            if (rp.shd) {
                var fill = rp.shd.fill == null ? '' : String(rp.shd.fill).trim().toLowerCase();
                if (fill && fill !== 'auto' && fill !== 'ffffff') return true;
            }
            return false;
        }

        function paraPropsSig(p) {
            return stable({ t: p.t, id: p.id, pPr: p.pPr || {}, rPr: p.rPr || {}, sect: p.sect, mark: p.mark, ids: p.ids });
        }

        function paraInfo(p) {
            var units = [], markers = [], objs = [], off = 0;
            var runs = p.runs || [];
            for (var i = 0; i < runs.length; i++) {
                var it = runs[i];
                if (it.t === 'text') {
                    var sig = rPrSig(it.rPr);
                    var shaded = isShadedRun(it);
                    var s = it.text || '';
                    for (var j = 0; j < s.length; j++) {
                        units.push({ kind: 't', ch: s.charAt(j), sig: sig, pos: off, editable: shaded });
                        off++;
                    }
                } else {
                    var n = D.ilen(it);
                    var isig = stable(it);
                    if (n === 0) markers.push(isig);
                    else {
                        objs.push(isig);
                        for (var k = 0; k < n; k++) units.push({ kind: 'o', sig: isig, pos: off + k });
                        off += n;
                    }
                }
            }
            return { id: p.id, plen: off, units: units, markers: markers, objs: objs, props: paraPropsSig(p) };
        }

        /** 当前段落与范例段落对比：返回可删除的新增字符偏移；范例被改动或结构变化时返回 null */
        function matchPara(base, cur) {
            if (!base || !cur) return null;
            if (base.props !== cur.props) return null;
            if (base.markers.length !== cur.markers.length) return null;
            for (var i = 0; i < base.markers.length; i++) if (base.markers[i] !== cur.markers[i]) return null;
            if (base.objs.length !== cur.objs.length) return null;
            for (var j = 0; j < base.objs.length; j++) if (base.objs[j] !== cur.objs[j]) return null;
            var baseText = [];
            for (var a = 0; a < base.units.length; a++) if (base.units[a].kind === 't') baseText.push(base.units[a]);
            var extra = Object.create(null);
            var bi = 0;
            for (var b = 0; b < cur.units.length; b++) {
                var u = cur.units[b];
                if (u.kind !== 't') continue;
                if (bi < baseText.length && u.ch === baseText[bi].ch && u.sig === baseText[bi].sig) {
                    bi++;
                } else {
                    extra[u.pos] = true;
                }
            }
            if (bi !== baseText.length) return null;
            return { extra: extra };
        }

        function captureBaseline() {
            if (!D.doc) {
                baseline = null;
                locked = false;
                return;
            }
            baseline = { paras: new Map() };
            try {
                var stories = D.stories ? D.stories(D.doc) : [D.doc.main];
                for (var s = 0; s < stories.length; s++) {
                    D.walk(stories[s], function (b) {
                        if (b && b.t === 'p') baseline.paras.set(b.id, paraInfo(b));
                    });
                }
            } catch (e) {
                baseline.paras = new Map();
            }
            D.walk(D.doc.main, function (b) {
                if (b && b.t === 'p' && !baseline.paras.has(b.id)) baseline.paras.set(b.id, paraInfo(b));
            });
            // 范例里存在带颜色底纹的文字时，只允许在这些底纹位置补充文本；没有底纹则沿用整篇正文可补充
            baseline.shadedOnly = false;
            baseline.paras.forEach(function (info) {
                if (baseline.shadedOnly || !info || !info.units) return;
                for (var i = 0; i < info.units.length; i++) {
                    var u = info.units[i];
                    if (u.kind === 't' && u.editable) {
                        baseline.shadedOnly = true;
                        break;
                    }
                }
            });
            updateLockTip();
            locked = true;
            E.pending = null;
        }

        function updateLockTip() {
            try {
                var el = document.getElementById('voTplLockTip');
                if (!el) return;
                el.hidden = false;
                el.textContent = (baseline && baseline.shadedOnly)
                    ? '范例锁定：仅可在有颜色底纹处补充文本'
                    : '范例锁定：仅可补充文本';
                el.title = (baseline && baseline.shadedOnly)
                    ? '范例中带有颜色底纹（高亮或字符底纹）的位置才可以补充文本，其余内容和格式均不可修改'
                    : '只能在正文和表格中补充文本，不能修改范例和其他内容/格式';
            } catch (e) { }
        }

        function showTip() {
            updateLockTip();
        }

        /** 当前光标位置是否紧邻带颜色底纹的文字；返回应继承的底纹 rPr */
        function shadedRPrAt(p, o) {
            var runs = (p && p.runs) || [];
            var off = 0;
            for (var i = 0; i < runs.length; i++) {
                var it = runs[i];
                if (it.t === 'text') {
                    var len = (it.text || '').length;
                    if (len > 0 && isShadedRun(it) && o >= off && o <= off + len) {
                        return it.rPr || {};
                    }
                    off += len;
                } else {
                    off += D.ilen(it);
                }
            }
            return null;
        }

        function paragraphStillValid(p) {
            if (!baseline || !p) return false;
            var base = baseline.paras.get(p.id);
            if (!base) return false;
            return !!matchPara(base, paraInfo(p));
        }

        /** [a,b) 必须全部落在学生自己新增的文本字符上，才允许删除 */
        function canDeleteOffsets(p, a, b) {
            if (!baseline || !p || a == null || b == null || b <= a) return false;
            var base = baseline.paras.get(p.id);
            if (!base) return false;
            var cur = paraInfo(p);
            var m = matchPara(base, cur);
            if (!m) return false;
            if (a < 0 || b > cur.plen) return false;
            for (var off = a; off < b; off++) {
                if (!m.extra[off]) return false;
            }
            return true;
        }

        function prevOffset(p, o) {
            var t = D.ptext(p);
            var k = o - 1;
            if (k > 0 && /[\uDC00-\uDFFF]/.test(t.charAt(k)) && /[\uD800-\uDBFF]/.test(t.charAt(k - 1))) k--;
            return Math.max(0, k);
        }

        function nextOffset(p, o) {
            var t = D.ptext(p);
            var k = o + 1;
            if (k < t.length && /[\uDC00-\uDFFF]/.test(t.charAt(k)) && /[\uD800-\uDBFF]/.test(t.charAt(k - 1))) k++;
            return Math.min(t.length, k);
        }

        /* ------------------------------------------------------------ 纯文本插入 */

        function sanitizeText(value) {
            var s = value == null ? '' : String(value);
            s = s.replace(/\r\n?/g, '\n');
            s = s.replace(/[ \t]*\n+[ \t]*/g, ' ');
            s = s.replace(/[\t\v\f\u2028\u2029]+/g, ' ');
            s = s.replace(/\u00a0/g, ' ');
            s = s.replace(/[\u0000-\u0008\u000b\u000c\u000e-\u001f]/g, '');
            return s;
        }

        function sanitizePaste(value) {
            var s = sanitizeText(value).replace(/^ +| +$/g, '');
            return s;
        }

        function currentMainPos() {
            if (!E.sel) return null;
            if (E.objSel) {
                blockHint('范例已锁定：不能修改图片、形状等对象，只能添加文本。');
                return null;
            }
            if (!E.collapsed()) {
                /* 选中文字后直接输入：折叠到选区末尾并追加，不覆盖范例 */
                var f = E.sel.f;
                E.setSel(f, f);
            }
            var pos = E.sel && E.sel.f;
            if (!pos || !pos.p || !D.doc) return null;
            if (D.storyOf(D.doc, pos.p) !== D.doc.main) {
                blockHint('范例已锁定：只能在正文和表格单元格里添加文本，不能修改页眉页脚、文本框或脚注。');
                return null;
            }
            if (!baseline || !baseline.paras.has(pos.p.id)) {
                blockHint();
                return null;
            }
            var shadedRPr = null;
            if (baseline.shadedOnly) {
                shadedRPr = shadedRPrAt(pos.p, pos.o);
                if (!shadedRPr) {
                    blockHint('范例已锁定：只能在带有颜色底纹（高亮或字符底纹）的位置补充文本。');
                    return null;
                }
            }
            return { p: pos.p, o: pos.o, rPr: shadedRPr };
        }

        function insertPlainText(text, label) {
            var pos = currentMainPos();
            if (!pos) return false;
            var clean = sanitizeText(text);
            if (!clean) return false;
            var d = D.doc;
            if (!paragraphStillValid(pos.p)) {
                blockHint();
                return false;
            }
            var wasTrack = !!(d.settings && d.settings.track);
            E.pending = null;
            allow = true;
            try {
                if (wasTrack) d.settings.track = false;
                return origEdit.call(E, label || L.N('Typing'), function () {
                    // 底纹区域输入时强制继承底纹格式，保证补充的文字落在有颜色的底纹上
                    return O.insertText(pos, clean, pos.rPr || null);
                }, { merge: 'type' });
            } catch (e) {
                return false;
            } finally {
                allow = false;
                if (wasTrack && d.settings) d.settings.track = true;
                E.pending = null;
            }
        }

        /* ------------------------------------------------------------ 接管编辑入口 */

        var origGuard = E.guard;
        var origTx = D.tx;
        var origEdit = E.edit;
        var origTypeText = E.typeText;
        var origBackspace = E.backspace;
        var origDel = E.del;
        var origEnter = E.enter;
        var origTab = E.tab;
        var origInsertItem = E.insertItem;
        var origInsertTextAt = E.insertTextAt;
        var origFormatRun = E.formatRun;
        var origFormatPara = E.formatPara;
        var origToggleRun = E.toggleRun;
        var origPasteData = E.pasteData;
        var origPasteText = E.pasteText;
        var origPasteBlocks = E.pasteBlocks;
        var origExec = L.ui && L.ui.exec;

        E.guard = function () {
            if (locked && !allow) {
                blockHint();
                return true;
            }
            return origGuard.apply(E, arguments);
        };

        D.tx = function () {
            if (locked && !allow) {
                blockHint();
                return false;
            }
            return origTx.apply(D, arguments);
        };

        E.typeText = function (text) {
            if (!locked) return origTypeText.apply(E, arguments);
            var clean = sanitizeText(text);
            if (!clean) return;
            insertPlainText(clean, L.N('Typing'));
        };

        E.backspace = function (word) {
            if (!locked) return origBackspace.apply(E, arguments);
            if (E.objSel || E.cellSel || E.rowSel) {
                blockHint();
                return;
            }
            if (!E.sel) return;
            if (word) {
                blockHint('范例已锁定：不能批量删除内容，只能逐字删除自己新增的文本。');
                return;
            }
            if (!E.collapsed()) {
                var rng = E.range();
                if (!rng || rng[0].p !== rng[1].p || !canDeleteOffsets(rng[0].p, rng[0].o, rng[1].o)) {
                    blockHint('范例已锁定：不能删除范例内容，只能删除自己新增的文本。');
                    return;
                }
                allow = true;
                try { return origBackspace.call(E, false); }
                finally { allow = false; }
            }
            var f = E.sel.f;
            if (f.o <= 0) {
                blockHint('范例已锁定：不能删除段落或表格框架，只能添加文本。');
                return;
            }
            var po = prevOffset(f.p, f.o);
            if (!canDeleteOffsets(f.p, po, f.o)) {
                blockHint('范例已锁定：不能删除范例内容，只能删除自己新增的文本。');
                return;
            }
            allow = true;
            try { return origBackspace.call(E, false); }
            finally { allow = false; }
        };

        E.del = function (word) {
            if (!locked) return origDel.apply(E, arguments);
            if (E.objSel || E.cellSel || E.rowSel) {
                blockHint();
                return;
            }
            if (!E.sel) return;
            if (word) {
                blockHint('范例已锁定：不能批量删除内容，只能逐字删除自己新增的文本。');
                return;
            }
            if (!E.collapsed()) {
                var rng = E.range();
                if (!rng || rng[0].p !== rng[1].p || !canDeleteOffsets(rng[0].p, rng[0].o, rng[1].o)) {
                    blockHint('范例已锁定：不能删除范例内容，只能删除自己新增的文本。');
                    return;
                }
                allow = true;
                try { return origDel.call(E, false); }
                finally { allow = false; }
            }
            var f = E.sel.f;
            var plen = D.plen(f.p);
            if (f.o >= plen) {
                blockHint('范例已锁定：不能删除段落或表格框架，只能添加文本。');
                return;
            }
            var no = nextOffset(f.p, f.o);
            if (!canDeleteOffsets(f.p, f.o, no)) {
                blockHint('范例已锁定：不能删除范例内容，只能删除自己新增的文本。');
                return;
            }
            allow = true;
            try { return origDel.call(E, false); }
            finally { allow = false; }
        };

        E.enter = function () {
            if (locked) {
                blockHint('范例已锁定：不能新增段落、换行或分页，只能添加文本。');
                return;
            }
            return origEnter.apply(E, arguments);
        };

        E.tab = function () {
            if (locked) {
                blockHint('范例已锁定：不能修改缩进或插入制表符，只能添加文本。');
                return;
            }
            return origTab.apply(E, arguments);
        };

        E.insertItem = function () {
            if (locked) {
                blockHint('范例已锁定：不能插入制表符、换行、图片等对象，只能添加文本。');
                return;
            }
            return origInsertItem.apply(E, arguments);
        };

        E.insertTextAt = function (text) {
            if (!locked) return origInsertTextAt.apply(E, arguments);
            insertPlainText(text, L.N('Insert'));
        };

        E.formatRun = function () {
            if (locked) {
                blockHint('范例已锁定：不能设置字体、加粗等格式，只能添加文本。');
                return;
            }
            return origFormatRun.apply(E, arguments);
        };

        E.formatPara = function () {
            if (locked) {
                blockHint('范例已锁定：不能修改段落格式，只能添加文本。');
                return;
            }
            return origFormatPara.apply(E, arguments);
        };

        E.toggleRun = function () {
            if (locked) {
                blockHint('范例已锁定：不能设置字体、加粗等格式，只能添加文本。');
                return;
            }
            return origToggleRun.apply(E, arguments);
        };

        E.pasteData = function (payload) {
            if (!locked) return origPasteData.apply(E, arguments);
            var text = payload && payload.text;
            if ((text == null || text === '') && payload && payload.html) {
                try {
                    var div = win.document.createElement('div');
                    div.innerHTML = payload.html;
                    text = div.textContent || '';
                } catch (e) { }
            }
            var clean = sanitizePaste(text);
            if (!clean) {
                blockHint('范例已锁定：只能粘贴纯文本内容。');
                return Promise.resolve();
            }
            insertPlainText(clean, L.N('Paste'));
            return Promise.resolve();
        };

        E.pasteText = function (text) {
            if (!locked) return origPasteText.apply(E, arguments);
            var clean = sanitizePaste(text);
            if (!clean) {
                blockHint('范例已锁定：只能粘贴纯文本内容。');
                return;
            }
            insertPlainText(clean, L.N('Paste'));
        };

        E.pasteBlocks = function () {
            if (locked) {
                blockHint('范例已锁定：不能粘贴图片、表格或带格式的内容，只能粘贴纯文本。');
                return;
            }
            return origPasteBlocks.apply(E, arguments);
        };

        if (origExec) {
            var BLOCK_CMDS = {
                'new': 1, 'newBlank': 1, 'open': 1, 'close': 1, 'exitApp': 1,
                'saveAs': 1, 'saveWeb': 1, 'sendMail': 1, 'pasteSpecial': 1, 'pasteHyperlink': 1,
                'insertFile': 1, 'insertPicture': 1, 'insertClipArt': 1, 'insertChart': 1,
                'insertDiagram': 1, 'insertWordArt': 1, 'textBox': 1, 'insertObject': 1,
                'insertTable': 1, 'drawTable': 1, 'formatObject': 1
            };
            L.ui.exec = function (id, arg, ev) {
                if (locked && BLOCK_CMDS[id]) {
                    blockHint('范例已锁定：不能新建、打开或替换文档，也不能插入对象，只能添加文本。');
                    return false;
                }
                return origExec.apply(L.ui, arguments);
            };
        }

        /* 选区变化后清掉可能残留的格式刷 / 待应用格式 */
        try {
            L.bus.on('sel', function () {
                if (locked) E.pending = null;
            });
        } catch (e) { }

        /* 输入法开始组合前先把选区折叠到末尾，避免组合输入覆盖范例 */
        try {
            win.document.addEventListener('compositionstart', function () {
                if (!locked || !E.sel || E.collapsed()) return;
                try {
                    var f = E.sel.f;
                    E.setSel(f, f);
                    E.pending = null;
                } catch (e) { }
            }, true);
            /* 禁止把文件或富内容拖进文档替换范例 */
            win.document.addEventListener('drop', function (event) {
                if (!locked) return;
                event.preventDefault();
                event.stopPropagation();
                blockHint('范例已锁定：不能拖入文件或内容，只能输入纯文本。');
            }, true);
            win.document.addEventListener('dragover', function (event) {
                if (!locked) return;
                event.preventDefault();
            }, true);
        } catch (e) { }

        /* 关闭可能改写内容的自动更正，避免输入字符被自动替换或触发自动格式 */
        try {
            if (A.opts) {
                A.opts.smartQuotes = false;
                A.opts.autoFormat = false;
                A.opts.autoUrl = false;
                A.opts.autocorrect = false;
                A.opts.autoBullets = false;
                A.opts.autoNumbers = false;
                A.opts.autoBorders = false;
                A.opts.autoHeadings = false;
                A.opts.capSentence = false;
            }
        } catch (e) { }

        L.bus.on('doc-loaded', function () {
            captureBaseline();
            if (!announced) {
                announced = true;
                setTimeout(function () {
                    if (!locked) return;
                    toast((baseline && baseline.shadedOnly)
                        ? '范例已锁定：只能在有颜色底纹（高亮/字符底纹）的位置补充文本，不能修改范例或其他内容与格式。'
                        : '范例已锁定：只能在正文和表格里补充文本，不能修改范例或格式。', false);
                }, 500);
            }
        });

        /* 初始文档（可能是空白页）先建立基线，随后范例载入时 doc-loaded 会重新建立 */
        captureBaseline();

        window.__voWordLock = {
            isLocked: function () { return !!locked; },
            isShadedOnly: function () { return !!(baseline && baseline.shadedOnly); },
            getBaselineParagraphs: function () { return baseline ? baseline.paras.size : 0; },
            paragraphStillValid: function (p) { return paragraphStillValid(p); },
            canDeleteOffsets: canDeleteOffsets
        };
    }

    document.addEventListener('vo:ready', function (event) {
        if (event && event.detail && event.detail.win) setup(event.detail.win);
    });

    /* vo:ready 可能在脚本加载前已经触发过：补一次轮询兜底 */
    (function poll() {
        if (installedWin) return;
        var win = null;
        try {
            if (window.__voShell && typeof window.__voShell.getWindow === 'function') win = window.__voShell.getWindow();
        } catch (e) { }
        if (win && win.L && win.L.ed && win.L.D) {
            setup(win);
            if (installedWin) return;
        }
        setTimeout(poll, 100);
    })();
})();
