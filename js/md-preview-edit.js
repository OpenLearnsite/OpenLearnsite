/*
 * Markdown 写作（个人 + 小组协作）：让右侧预览区可直接编辑，
 * 并把编辑后的 DOM 转回 Markdown 同步到左侧源码；工具栏按钮同样可作用于预览选区。
 */
(function (root) {
    'use strict';

    function isEl(node) {
        return !!(node && node.nodeType === 1);
    }

    function tagOf(node) {
        return isEl(node) ? node.tagName.toLowerCase() : '';
    }

    function hasClass(node, name) {
        if (!isEl(node)) return false;
        var c = node.getAttribute ? (node.getAttribute('class') || '') : '';
        return (' ' + c + ' ').indexOf(' ' + name + ' ') >= 0;
    }

    function repeat(s, n) {
        var out = '';
        for (var i = 0; i < n; i++) out += s;
        return out;
    }

    function escapeInline(text) {
        if (!text) return '';
        var s = String(text);
        s = s.replace(/\u00a0/g, ' ').replace(/[\r\n\t]+/g, ' ');
        // 转义会改变 Markdown 语义的字符，避免在预览里输入普通文本后再次渲染变样
        s = s.replace(/\\/g, '\\\\');
        s = s.replace(/([*_`\[\]~#|])/g, '\\$1');
        s = s.replace(/</g, '&lt;').replace(/>/g, '&gt;');
        return s;
    }

    function escapeLinkText(text) {
        return String(text || '').replace(/([\[\]\\])/g, '\\$1');
    }

    function escapeAttr(text) {
        return String(text == null ? '' : text).replace(/\\/g, '\\\\').replace(/"/g, '\\"');
    }

    function encodeUrl(url) {
        return String(url || '').trim().replace(/ /g, '%20').replace(/\(/g, '%28').replace(/\)/g, '%29');
    }

    function wrapInline(marker, inner) {
        if (!inner) return inner || '';
        var m = /^(\s*)([\s\S]*?)(\s*)$/.exec(inner);
        if (!m || !m[2]) return inner;
        return m[1] + marker + m[2] + marker + m[3];
    }

    function trimInline(text) {
        return String(text || '').replace(/^[ \t]+|[ \t]+$/g, '');
    }

    function convertInlineCode(raw) {
        var text = String(raw || '');
        var ticks = '`';
        while (text.indexOf(ticks) >= 0) ticks += '`';
        var pad = /^`|`$/.test(text) ? ' ' : '';
        return ticks + pad + text + pad + ticks;
    }

    function convertPre(preEl) {
        var codeEl = preEl.querySelector ? preEl.querySelector('code') : null;
        var raw = '';
        var lines = preEl.querySelectorAll ? preEl.querySelectorAll('ol.linenums > li') : [];
        if (lines && lines.length) {
            var arr = [];
            for (var i = 0; i < lines.length; i++) {
                var c = lines[i].querySelector ? lines[i].querySelector('code') : null;
                arr.push((c || lines[i]).textContent || '');
            }
            raw = arr.join('\n');
            if (!codeEl && lines[0].querySelector) codeEl = lines[0].querySelector('code');
        } else if (codeEl) {
            raw = codeEl.textContent || '';
        } else {
            raw = preEl.textContent || '';
        }
        raw = raw.replace(/\r\n/g, '\n').replace(/\n$/, '');
        var lang = '';
        if (codeEl) {
            var cls = codeEl.getAttribute('class') || '';
            var m = /(?:^|\s)(?:lang|language)-([^\s]+)/.exec(cls);
            if (m) lang = m[1];
        }
        var maxRun = 0;
        var re = /`+/g;
        var mm;
        while ((mm = re.exec(raw))) {
            if (mm[0].length > maxRun) maxRun = mm[0].length;
        }
        var fence = repeat('`', Math.max(3, maxRun + 1));
        return '\n\n' + fence + lang + '\n' + raw + '\n' + fence + '\n\n';
    }

    function convertList(listEl, ordered, depth) {
        var lines = [];
        var idx = 0;
        var kids = listEl.children || [];
        for (var i = 0; i < kids.length; i++) {
            var li = kids[i];
            if (tagOf(li) !== 'li') continue;
            idx++;
            var content = '';
            var sub = [];
            for (var j = 0; j < li.childNodes.length; j++) {
                var ch = li.childNodes[j];
                if (isEl(ch) && (tagOf(ch) === 'ul' || tagOf(ch) === 'ol')) {
                    sub.push(convertList(ch, tagOf(ch) === 'ol', depth + 1));
                } else {
                    content += convertNode(ch, { inline: true });
                }
            }
            content = trimInline(String(content).replace(/\r/g, '').replace(/\n+/g, ' '));
            var task = /^\[( |x|X)\]\s*(.*)$/.exec(content);
            var marker;
            if (task) {
                marker = '- [' + (task[1].toLowerCase() === 'x' ? 'x' : ' ') + '] ';
                content = task[2];
            } else {
                marker = ordered ? (idx + '. ') : '- ';
            }
            var indent = repeat('  ', depth);
            lines.push(indent + marker + content);
            for (var k = 0; k < sub.length; k++) {
                lines.push(sub[k].replace(/\n+$/, ''));
            }
        }
        return lines.join('\n') + '\n';
    }

    function convertTable(tableEl) {
        var rows = [];
        var aligns = [];
        var trs = tableEl.querySelectorAll ? tableEl.querySelectorAll('tr') : [];
        for (var i = 0; i < trs.length; i++) {
            var tr = trs[i];
            // 忽略嵌套表格里的行
            var parent = tr.parentNode;
            var inNested = false;
            while (parent && parent !== tableEl) {
                if (tagOf(parent) === 'table') { inNested = true; break; }
                parent = parent.parentNode;
            }
            if (inNested) continue;
            var cells = [];
            var children = tr.children || [];
            for (var j = 0; j < children.length; j++) {
                var cell = children[j];
                var t = tagOf(cell);
                if (t !== 'th' && t !== 'td') continue;
                var text = trimInline(convertChildren(cell, { block: false, inTable: true }));
                text = text.replace(/\n+/g, '<br>');
                cells.push(text);
                if (i === 0) {
                    var align = '';
                    var style = cell.getAttribute('style') || '';
                    if (/text-align\s*:\s*center/i.test(style)) align = ':---:';
                    else if (/text-align\s*:\s*right/i.test(style)) align = '---:';
                    else align = '---';
                    aligns.push(align);
                }
            }
            if (cells.length) rows.push(cells);
        }
        if (!rows.length) return '';
        var colCount = rows[0].length;
        var out = [];
        function lineOf(cells) {
            var arr = [];
            for (var c = 0; c < colCount; c++) arr.push(cells[c] != null ? cells[c] : '');
            return '| ' + arr.join(' | ') + ' |';
        }
        out.push(lineOf(rows[0]));
        var sep = [];
        for (var a = 0; a < colCount; a++) sep.push(aligns[a] || '---');
        out.push('| ' + sep.join(' | ') + ' |');
        for (var r = 1; r < rows.length; r++) out.push(lineOf(rows[r]));
        return out.join('\n');
    }

    function convertNode(node, ctx) {
        ctx = ctx || {};
        if (!node) return '';
        if (node.nodeType === 3) {
            return escapeInline(node.nodeValue || '');
        }
        if (node.nodeType !== 1) return '';
        var tag = node.tagName.toLowerCase();

        if (node.getAttribute && node.getAttribute('contenteditable') === 'false') return '';
        if (hasClass(node, 'reference-link') || hasClass(node, 'header-link') ||
            hasClass(node, 'markdown-toc') || hasClass(node, 'editormd-toc-menu') ||
            hasClass(node, 'editormd-preview-close-btn')) return '';
        if (tag === 'script' || tag === 'style' || tag === 'button') return '';

        if (tag === 'h1' || tag === 'h2' || tag === 'h3' || tag === 'h4' || tag === 'h5' || tag === 'h6') {
            var lvl = Number(tag.charAt(1));
            return '\n\n' + repeat('#', lvl) + ' ' + trimInline(convertChildren(node, { block: false, inTable: ctx.inTable })) + '\n\n';
        }
        if (tag === 'p') {
            if (hasClass(node, 'editormd-tex')) {
                return '\n\n```math\n' + (node.textContent || '') + '\n```\n\n';
            }
            return '\n\n' + trimInline(convertChildren(node, { block: false, inTable: ctx.inTable })) + '\n\n';
        }
        if (tag === 'br') {
            return ctx.inTable ? '<br>' : '\n';
        }
        if (tag === 'hr') return '\n\n---\n\n';
        if (tag === 'strong' || tag === 'b') return wrapInline('**', convertChildren(node, { block: false, inTable: ctx.inTable }));
        if (tag === 'em' || tag === 'i') return wrapInline('*', convertChildren(node, { block: false, inTable: ctx.inTable }));
        if (tag === 'del' || tag === 's' || tag === 'strike') return wrapInline('~~', convertChildren(node, { block: false, inTable: ctx.inTable }));
        if (tag === 'code') return convertInlineCode(node.textContent || '');
        if (tag === 'pre') return convertPre(node);
        if (tag === 'blockquote') {
            var inner = convertChildren(node, { block: true, inTable: ctx.inTable }).replace(/^\n+|\n+$/g, '');
            var parts = inner.split('\n');
            var quoted = [];
            for (var qi = 0; qi < parts.length; qi++) {
                quoted.push(parts[qi] ? ('> ' + parts[qi]) : '>');
            }
            return '\n\n' + quoted.join('\n') + '\n\n';
        }
        if (tag === 'ul' || tag === 'ol') {
            return '\n\n' + convertList(node, tag === 'ol', 0) + '\n\n';
        }
        if (tag === 'table') {
            return '\n\n' + convertTable(node) + '\n\n';
        }
        if (tag === 'a') {
            if (hasClass(node, 'reference-link')) return '';
            var href = node.getAttribute('href') || '';
            var label = trimInline(convertChildren(node, { block: false, inTable: ctx.inTable }));
            if (!href) return label;
            if (!label) label = escapeLinkText(href);
            var title = node.getAttribute('title');
            return '[' + label + '](' + encodeUrl(href) + (title ? ' "' + escapeAttr(title) + '"' : '') + ')';
        }
        if (tag === 'img') {
            var src = node.getAttribute('src') || '';
            if (!src) return '';
            var alt = node.getAttribute('alt') || '';
            var imgTitle = node.getAttribute('title');
            return '![' + escapeLinkText(alt) + '](' + encodeUrl(src) + (imgTitle ? ' "' + escapeAttr(imgTitle) + '"' : '') + ')';
        }
        if (tag === 'input') {
            if ((node.getAttribute('type') || '').toLowerCase() === 'checkbox') {
                return node.checked ? '[x] ' : '[ ] ';
            }
            return '';
        }
        if (tag === 'span') {
            if (hasClass(node, 'tex') || hasClass(node, 'editormd-tex')) {
                return '$' + (node.textContent || '') + '$';
            }
            return convertChildren(node, { block: false, inTable: ctx.inTable });
        }
        if (tag === 'div') {
            if (hasClass(node, 'sequence-diagram')) {
                return '\n\n```seq\n' + (node.textContent || '').replace(/\n$/, '') + '\n```\n\n';
            }
            if (hasClass(node, 'flowchart')) {
                return '\n\n```flow\n' + (node.textContent || '').replace(/\n$/, '') + '\n```\n\n';
            }
            // 浏览器在 contenteditable 中按回车可能生成 div
            var dv = trimInline(convertChildren(node, { block: true, inTable: ctx.inTable }));
            return dv ? '\n\n' + dv + '\n\n' : '\n\n';
        }
        return convertChildren(node, { block: false, inTable: ctx.inTable });
    }

    function convertChildren(el, ctx) {
        var out = '';
        var kids = el.childNodes || [];
        var skipBlank = !!(ctx && ctx.block);
        for (var i = 0; i < kids.length; i++) {
            var child = kids[i];
            if (skipBlank && child.nodeType === 3 && !/\S/.test(child.nodeValue || '')) continue;
            out += convertNode(child, ctx);
        }
        return out;
    }

    function htmlToMarkdown(rootEl) {
        if (!rootEl) return '';
        var md = convertChildren(rootEl, { block: true });
        md = md.replace(/\r\n?/g, '\n');
        md = md.replace(/\u00a0/g, ' ');
        md = md.replace(/[ \t]+\n/g, '\n');
        md = md.replace(/\n{3,}/g, '\n\n');
        md = md.replace(/^\n+|\n+$/g, '');
        if (md) md += '\n';
        return md;
    }

    var state = {
        editor: null,
        container: null,
        toolbarEl: null,
        enabled: false,
        editable: true,
        focused: false,
        composing: false,
        syncTimer: null,
        refreshTimer: null,
        origSave: null,
        domMd: '',
        localDirty: false,
        pendingRefresh: false,
        lastInputAt: 0,
        options: null,
        templateLocked: false,
        tplBaseline: null,
        tplLastValidHtml: null,
        tplCtxBeforeInput: null,
        tplReverting: false
    };

    function replaceSource(md) {
        var cm = state.editor && state.editor.cm;
        if (!cm) return;
        var old = cm.getValue();
        if (old === md) return;
        var prefix = 0;
        var maxPrefix = Math.min(old.length, md.length);
        while (prefix < maxPrefix && old.charCodeAt(prefix) === md.charCodeAt(prefix)) prefix++;
        var suffix = 0;
        while (suffix < old.length - prefix && suffix < md.length - prefix &&
               old.charCodeAt(old.length - 1 - suffix) === md.charCodeAt(md.length - 1 - suffix)) {
            suffix++;
        }
        var insert = md.substr(prefix, md.length - prefix - suffix);
        var from = cm.posFromIndex(prefix);
        var to = cm.posFromIndex(old.length - suffix);
        cm.replaceRange(insert, from, to, '+preview-edit');
    }

    function selectionOffsetInContainer(node, offset) {
        try {
            var r = document.createRange();
            r.selectNodeContents(state.container);
            r.setEnd(node, offset);
            return r.toString().length;
        } catch (e) {
            return null;
        }
    }

    function getPreviewSelectionOffsets() {
        var sel = root.getSelection ? root.getSelection() : null;
        if (!sel || !sel.rangeCount || !state.container) return null;
        var range = sel.getRangeAt(0);
        if (range.startContainer !== state.container && !state.container.contains(range.startContainer)) return null;
        var start = selectionOffsetInContainer(range.startContainer, range.startOffset);
        var end = selectionOffsetInContainer(range.endContainer, range.endOffset);
        if (start == null || end == null) return null;
        if (end < start) {
            var tmp = start;
            start = end;
            end = tmp;
        }
        return { start: start, end: end };
    }

    function locateTextOffset(target) {
        var walker = document.createTreeWalker(state.container, 4, null, false);
        var acc = 0;
        var last = null;
        var node;
        while ((node = walker.nextNode())) {
            var len = (node.nodeValue || '').length;
            if (target <= acc + len) {
                return { node: node, offset: Math.max(0, Math.min(len, target - acc)) };
            }
            acc += len;
            last = node;
        }
        if (last) return { node: last, offset: (last.nodeValue || '').length };
        return { node: state.container, offset: state.container.childNodes.length };
    }

    function restorePreviewSelectionOffsets(offs) {
        if (!offs || !state.container) return;
        var sel = root.getSelection ? root.getSelection() : null;
        if (!sel) return;
        try {
            var s = locateTextOffset(offs.start);
            var e = locateTextOffset(offs.end);
            var range = document.createRange();
            range.setStart(s.node, s.offset);
            range.setEnd(e.node, e.offset);
            sel.removeAllRanges();
            sel.addRange(range);
        } catch (err) { }
    }

    function getContainerText() {
        if (!state.container) return '';
        try {
            var r = document.createRange();
            r.selectNodeContents(state.container);
            return r.toString();
        } catch (e) {
            return state.container.textContent || '';
        }
    }

    // 记录预览选区及前后文本，远端刷新后按文本上下文恢复光标，避免远端插入导致光标错位
    function captureSelectionContext() {
        if (!state.focused || !state.container) return null;
        var offs = getPreviewSelectionOffsets();
        if (!offs) return null;
        var text = getContainerText();
        var s = Math.max(0, Math.min(offs.start, text.length));
        var e = Math.max(s, Math.min(offs.end, text.length));
        return {
            start: s,
            end: e,
            before: text.slice(Math.max(0, s - 32), s),
            selected: text.slice(s, e),
            after: text.slice(e, Math.min(text.length, e + 32))
        };
    }

    function findContextSelection(text, ctx) {
        if (ctx.selected) {
            var best = -1;
            var bestScore = -1;
            var idx = text.indexOf(ctx.selected);
            while (idx >= 0) {
                var score = 0;
                var bi = ctx.before.length - 1;
                var ti = idx - 1;
                while (bi >= 0 && ti >= 0 && ctx.before.charAt(bi) === text.charAt(ti)) {
                    score++;
                    bi--;
                    ti--;
                }
                var ai = 0;
                var tj = idx + ctx.selected.length;
                while (ai < ctx.after.length && tj < text.length && ctx.after.charAt(ai) === text.charAt(tj)) {
                    score++;
                    ai++;
                    tj++;
                }
                if (score > bestScore) {
                    bestScore = score;
                    best = idx;
                }
                idx = text.indexOf(ctx.selected, idx + 1);
            }
            if (best >= 0) return { start: best, end: best + ctx.selected.length };
        }
        var before = ctx.before || '';
        var after = ctx.after || '';
        for (var len = before.length; len >= 1; len--) {
            var suffix = before.slice(before.length - len);
            var from = 0;
            var cand;
            var fallback = -1;
            while ((cand = text.indexOf(suffix, from)) >= 0) {
                var pos = cand + suffix.length;
                fallback = pos;
                var max = Math.min(after.length, text.length - pos);
                var matched = 0;
                while (matched < max && text.charAt(pos + matched) === after.charAt(matched)) matched++;
                if (after.length === 0 || matched > 0) return { start: pos, end: pos };
                from = cand + 1;
            }
            if (len <= 8 && fallback >= 0) return { start: fallback, end: fallback };
        }
        var s = Math.max(0, Math.min(ctx.start, text.length));
        var e = Math.max(s, Math.min(ctx.end, text.length));
        return { start: s, end: e };
    }

    function restoreSelectionContext(ctx) {
        if (!ctx || !state.container) return;
        ensurePreviewFocus();
        var res = findContextSelection(getContainerText(), ctx);
        restorePreviewSelectionOffsets(res);
    }

    // 强制用当前源码刷新预览（绕过 editormd 内部 timer 守卫）
    function renderFromSourcePreservingSelection() {
        if (!state.editor || !state.origSave) return;
        var cm = state.editor.cm;
        if (!cm) return;
        if (cm.getValue() === state.domMd && !state.localDirty) return;
        var ed = state.editor;
        var settings = ed.settings || {};
        var st = ed.state || {};
        var oldWatch = settings.watch;
        var oldPreview = st.preview;
        var ctx = captureSelectionContext();
        try {
            settings.watch = false;
            st.preview = true;
            state.origSave.call(ed);
        } finally {
            settings.watch = oldWatch;
            st.preview = oldPreview;
        }
        state.domMd = cm.getValue();
        state.localDirty = false;
        state.pendingRefresh = false;
        if (state.templateLocked) updateTemplateSnapshot();
        if (ctx) restoreSelectionContext(ctx);
    }

    function schedulePendingRefresh() {
        if (state.refreshTimer) clearTimeout(state.refreshTimer);
        state.refreshTimer = setTimeout(function () {
            state.refreshTimer = null;
            if (!state.enabled || !state.focused || !state.editable || state.composing) return;
            var cm = state.editor && state.editor.cm;
            if (!cm) return;
            if (state.syncTimer || (Date.now() - state.lastInputAt) < 300) {
                schedulePendingRefresh();
                return;
            }
            if (state.localDirty) syncFromPreview();
            if (cm.getValue() === state.domMd) {
                state.pendingRefresh = false;
                return;
            }
            renderFromSourcePreservingSelection();
        }, 320);
    }

    // 将预览编辑同步回源码：若协同时源码已含远端更新，通过 OT 变换把本地增量合并进去
    function applyPreviewMarkdownToSource(previewMd) {
        var cm = state.editor && state.editor.cm;
        if (!cm) return;
        var baseline = (typeof state.domMd === 'string') ? state.domMd : '';
        var sourceText = cm.getValue();
        if (previewMd === baseline) return;
        var ot = root.MdOt;
        if (sourceText === baseline || !ot) {
            replaceSource(previewMd);
        } else {
            var localOp = ot.diff(baseline, previewMd);
            var sourceDiff = ot.diff(baseline, sourceText);
            if (ot.isNoop(localOp)) {
                // 仅源码有远端变化，保持源码
            } else if (ot.isNoop(sourceDiff)) {
                replaceSource(previewMd);
            } else {
                var pair = ot.transform(localOp, sourceDiff);
                var opOnSource = ot.normalize(pair[0], sourceText.length);
                if (opOnSource) {
                    var merged = ot.apply(sourceText, opOnSource);
                    replaceSource(merged);
                } else {
                    replaceSource(previewMd);
                }
            }
        }
        state.domMd = previewMd;
    }

    function syncFromPreview() {
        if (!state.enabled || !state.container) return;
        if (state.syncTimer) {
            clearTimeout(state.syncTimer);
            state.syncTimer = null;
        }
        if (state.composing) return;
        applyPreviewMarkdownToSource(htmlToMarkdown(state.container));
        state.localDirty = false;
    }

    function scheduleSync() {
        if (!state.enabled || !state.editable) return;
        if (state.composing) return;
        if (state.syncTimer) clearTimeout(state.syncTimer);
        state.syncTimer = setTimeout(function () {
            state.syncTimer = null;
            if (!state.enabled || state.composing) return;
            applyPreviewMarkdownToSource(htmlToMarkdown(state.container));
        }, 120);
    }

    function flush() {
        if (!state.enabled) return;
        if (state.composing) return;
        syncFromPreview();
    }

    function onFocusIn() {
        if (!state.editable) return;
        state.focused = true;
        if (state.container) state.container.classList.add('is-editing');
        if (state.templateLocked) ensureTemplateBaseline();
    }

    function onFocusOut(ev) {
        var to = ev && ev.relatedTarget;
        if (to && state.container && state.container.contains(to)) return;
        state.focused = false;
        if (state.editable) syncFromPreview();
        if (state.container) state.container.classList.remove('is-editing');
    }

    function onInput(ev) {
        if (!state.editable) return;
        if (state.templateLocked && !state.tplReverting && !(ev && ev.isComposing)) {
            if (!validateTemplateDom()) {
                revertTemplateDom();
                return;
            }
            updateTemplateSnapshot();
        }
        state.localDirty = true;
        state.lastInputAt = Date.now();
        if (ev && ev.isComposing) return;
        scheduleSync();
    }

    function isPreviewActive() {
        if (!state.enabled || !state.editable) return false;
        if (state.focused) return true;
        var sel = root.getSelection ? root.getSelection() : null;
        if (!sel || !sel.rangeCount || !state.container) return false;
        var r = sel.getRangeAt(0);
        return r.commonAncestorContainer === state.container || state.container.contains(r.commonAncestorContainer);
    }

    function activeRange() {
        var sel = root.getSelection ? root.getSelection() : null;
        if (!sel || !sel.rangeCount || !state.container) return null;
        var r = sel.getRangeAt(0);
        if (r.commonAncestorContainer !== state.container && !state.container.contains(r.commonAncestorContainer)) return null;
        return r;
    }

    function closestAncestor(node, matcher) {
        if (node && node.nodeType === 3) node = node.parentNode;
        while (node && node !== state.container) {
            if (node.nodeType === 1 && matcher(node)) return node;
            node = node.parentNode;
        }
        return null;
    }

    function ensurePreviewFocus() {
        if (!state.container) return;
        if (document.activeElement !== state.container) {
            try { state.container.focus(); } catch (e) { }
        }
    }

    // ============ 范例锁定：只允许向范例中补充纯文本内容 ============
    function notifyTemplateBlocked() {
        if (state.options && typeof state.options.onTemplateBlocked === 'function') {
            try { state.options.onTemplateBlocked(); } catch (e) { }
        }
    }

    function collectDirectText(el) {
        var s = '';
        var kids = el.childNodes || [];
        for (var i = 0; i < kids.length; i++) {
            if (kids[i].nodeType === 3) s += kids[i].nodeValue || '';
        }
        return s;
    }

    function elementChildren(el) {
        var out = [];
        var kids = el.childNodes || [];
        for (var i = 0; i < kids.length; i++) {
            if (kids[i].nodeType === 1) out.push(kids[i]);
        }
        return out;
    }

    function buildDomSkeleton(el) {
        var tags = ['class', 'href', 'src', 'alt', 'align', 'colspan', 'rowspan', 'start', 'type'];
        var attrs = {};
        for (var i = 0; i < tags.length; i++) {
            attrs[tags[i]] = el.getAttribute ? (el.getAttribute(tags[i]) || '') : '';
        }
        var node = {
            tag: tagOf(el),
            attrs: attrs,
            text: collectDirectText(el),
            children: []
        };
        var kids = elementChildren(el);
        for (var j = 0; j < kids.length; j++) {
            node.children.push(buildDomSkeleton(kids[j]));
        }
        return node;
    }

    function isSubsequence(needle, haystack) {
        var i = 0;
        var j = 0;
        while (i < needle.length && j < haystack.length) {
            if (needle.charAt(i) === haystack.charAt(j)) i++;
            j++;
        }
        return i === needle.length;
    }

    function domSkeletonMatches(base, el, isRoot) {
        if (!base || !el || el.nodeType !== 1) return false;
        if (base.tag !== tagOf(el)) return false;
        if (!isRoot) {
            for (var k in base.attrs) {
                if (Object.prototype.hasOwnProperty.call(base.attrs, k)) {
                    if ((el.getAttribute(k) || '') !== base.attrs[k]) return false;
                }
            }
        }
        if (!isSubsequence(base.text, collectDirectText(el))) return false;
        var kids = elementChildren(el);
        if (kids.length !== base.children.length) return false;
        for (var i = 0; i < kids.length; i++) {
            if (!domSkeletonMatches(base.children[i], kids[i], false)) return false;
        }
        return true;
    }

    function captureTemplateBaseline() {
        if (!state.templateLocked || !state.container) return;
        state.tplBaseline = buildDomSkeleton(state.container);
        state.tplLastValidHtml = state.container.innerHTML;
    }

    function ensureTemplateBaseline() {
        if (!state.templateLocked || !state.container) return;
        if (!state.tplBaseline) captureTemplateBaseline();
    }

    function updateTemplateSnapshot() {
        if (!state.templateLocked || !state.container) return;
        state.tplLastValidHtml = state.container.innerHTML;
    }

    function validateTemplateDom() {
        if (!state.templateLocked) return true;
        ensureTemplateBaseline();
        if (!state.tplBaseline || !state.container) return true;
        return domSkeletonMatches(state.tplBaseline, state.container, true);
    }

    function isProtectedTemplateNode(node) {
        if (!node) return true;
        var el = node.nodeType === 3 ? node.parentNode : node;
        return !!closestAncestor(el, function (e) {
            var t = tagOf(e);
            if (t === 'a' || t === 'code' || t === 'pre' || t === 'img' || t === 'button' || t === 'script' || t === 'style') return true;
            if (e.classList && (e.classList.contains('reference-link') || e.classList.contains('header-link'))) return true;
            return false;
        });
    }

    function revertTemplateDom() {
        if (state.tplReverting || !state.container || state.tplLastValidHtml == null) return;
        var ctx = state.tplCtxBeforeInput;
        state.tplReverting = true;
        try {
            if (state.syncTimer) {
                clearTimeout(state.syncTimer);
                state.syncTimer = null;
            }
            state.container.innerHTML = state.tplLastValidHtml;
        } catch (e) { }
        state.tplReverting = false;
        state.localDirty = false;
        ensurePreviewFocus();
        if (ctx) restoreSelectionContext(ctx);
        notifyTemplateBlocked();
    }

    function insertPlainTextAtCaret(rawText) {
        if (!state.container) return false;
        var text = String(rawText == null ? '' : rawText).replace(/\r\n?/g, '\n').replace(/[\r\n\t]+/g, ' ');
        if (!text) return false;
        var sel = root.getSelection ? root.getSelection() : null;
        if (!sel || !sel.rangeCount) return false;
        var range = sel.getRangeAt(0);
        if (range.startContainer !== state.container && !state.container.contains(range.startContainer)) return false;
        if (isProtectedTemplateNode(range.startContainer)) {
            notifyTemplateBlocked();
            return false;
        }
        if (!range.collapsed) {
            range.collapse(false);
            sel.removeAllRanges();
            sel.addRange(range);
        }
        var sc = range.startContainer;
        var so = range.startOffset;
        if (sc.nodeType === 3) {
            var val = sc.nodeValue || '';
            sc.nodeValue = val.slice(0, so) + text + val.slice(so);
            var nr = document.createRange();
            nr.setStart(sc, so + text.length);
            nr.collapse(true);
            sel.removeAllRanges();
            sel.addRange(nr);
        } else if (sc.nodeType === 1) {
            var tn = document.createTextNode(text);
            var ref = sc.childNodes[so] || null;
            sc.insertBefore(tn, ref);
            var nr2 = document.createRange();
            nr2.setStart(tn, text.length);
            nr2.collapse(true);
            sel.removeAllRanges();
            sel.addRange(nr2);
        } else {
            return false;
        }
        state.localDirty = true;
        state.lastInputAt = Date.now();
        updateTemplateSnapshot();
        scheduleSync();
        return true;
    }

    function onBeforeInput(ev) {
        if (!state.enabled || !state.editable || !state.templateLocked) return;
        ensureTemplateBaseline();
        state.tplCtxBeforeInput = captureSelectionContext();
        var type = (ev && ev.inputType) || '';
        if (!type) return;
        if (/^(insertParagraph|insertLineBreak|format|insertFromDrop|deleteByDrag|deleteByCut|history|insertOrderedList|insertUnorderedList|insertHorizontalRule|insertLink|insertImage)/i.test(type)) {
            if (ev.preventDefault) ev.preventDefault();
            notifyTemplateBlocked();
            return;
        }
        if (type === 'insertText' || type === 'insertReplacementText') {
            if (ev.preventDefault) ev.preventDefault();
            var txt = (ev.data != null ? String(ev.data) : '').replace(/[\r\n\t]+/g, ' ');
            if (txt) insertPlainTextAtCaret(txt);
            return;
        }
        if (/^insert/i.test(type)) {
            var sel = root.getSelection ? root.getSelection() : null;
            if (!sel || !sel.rangeCount) {
                if (ev.preventDefault) ev.preventDefault();
                return;
            }
            var range = sel.getRangeAt(0);
            if (range.startContainer !== state.container && !state.container.contains(range.startContainer)) {
                if (ev.preventDefault) ev.preventDefault();
                return;
            }
            if (isProtectedTemplateNode(range.startContainer)) {
                if (ev.preventDefault) ev.preventDefault();
                notifyTemplateBlocked();
                return;
            }
            if (!range.collapsed) {
                range.collapse(false);
                sel.removeAllRanges();
                sel.addRange(range);
                state.tplCtxBeforeInput = captureSelectionContext();
            }
        }
    }

    function execDocCommand(cmd, value) {
        if (!document.execCommand) return false;
        try {
            if (cmd !== 'styleWithCSS') {
                try { document.execCommand('styleWithCSS', false, false); } catch (e0) { }
            }
            return document.execCommand(cmd, false, value);
        } catch (e) {
            return false;
        }
    }

    function toggleInlineTag(tagName, placeholder) {
        var range = activeRange();
        if (!range) return false;
        ensurePreviewFocus();
        var existing = closestAncestor(range.commonAncestorContainer, function (el) {
            var t = tagOf(el);
            return t === tagName || (tagName === 'del' && t === 's');
        });
        if (existing && existing.parentNode) {
            var parent = existing.parentNode;
            var moved = [];
            while (existing.firstChild) {
                moved.push(existing.firstChild);
                parent.insertBefore(existing.firstChild, existing);
            }
            parent.removeChild(existing);
            if (moved.length) {
                var nr = document.createRange();
                nr.setStartBefore(moved[0]);
                nr.setEndAfter(moved[moved.length - 1]);
                var sel0 = root.getSelection ? root.getSelection() : null;
                if (sel0) {
                    sel0.removeAllRanges();
                    sel0.addRange(nr);
                }
            }
            return true;
        }
        var el = document.createElement(tagName);
        if (range.collapsed) {
            el.textContent = placeholder || '文本';
            range.insertNode(el);
        } else {
            var frag = range.extractContents();
            el.appendChild(frag);
            range.insertNode(el);
        }
        var r2 = document.createRange();
        r2.selectNodeContents(el);
        var sel = root.getSelection ? root.getSelection() : null;
        if (sel) {
            sel.removeAllRanges();
            sel.addRange(r2);
        }
        return true;
    }

    function toggleHeading(level) {
        var range = activeRange();
        if (!range) return false;
        ensurePreviewFocus();
        var offsets = getPreviewSelectionOffsets();
        var block = closestAncestor(range.startContainer, function (el) {
            return /^(p|div|h[1-6])$/.test(tagOf(el));
        });
        var target = 'h' + level;
        var want = (block && tagOf(block) === target) ? 'p' : target;
        var ok = execDocCommand('formatBlock', false, '<' + want + '>');
        if (!ok) ok = execDocCommand('formatBlock', false, want.toUpperCase());
        var afterRange = activeRange();
        var current = afterRange ? closestAncestor(afterRange.startContainer, function (el) {
            return /^(p|div|h[1-6])$/.test(tagOf(el));
        }) : null;
        if (!current || tagOf(current) !== want) {
            if (block && block.parentNode) {
                var el = document.createElement(want);
                while (block.firstChild) el.appendChild(block.firstChild);
                block.parentNode.replaceChild(el, block);
            }
        }
        restorePreviewSelectionOffsets(offsets);
        return true;
    }

    function toggleQuote() {
        var range = activeRange();
        if (!range) return false;
        ensurePreviewFocus();
        var offsets = getPreviewSelectionOffsets();
        var bq = closestAncestor(range.startContainer, function (el) { return tagOf(el) === 'blockquote'; });
        if (bq && bq.parentNode) {
            var parent = bq.parentNode;
            while (bq.firstChild) parent.insertBefore(bq.firstChild, bq);
            parent.removeChild(bq);
            restorePreviewSelectionOffsets(offsets);
            return true;
        }
        var block = closestAncestor(range.startContainer, function (el) {
            return /^(p|div|h[1-6])$/.test(tagOf(el));
        });
        execDocCommand('formatBlock', false, '<blockquote>');
        var afterRange = activeRange();
        var nowBq = afterRange ? closestAncestor(afterRange.startContainer, function (el) { return tagOf(el) === 'blockquote'; }) : null;
        if (!nowBq && block && block.parentNode) {
            var quote = document.createElement('blockquote');
            block.parentNode.replaceChild(quote, block);
            quote.appendChild(block);
        }
        restorePreviewSelectionOffsets(offsets);
        return true;
    }

    function toggleList(ordered) {
        var range = activeRange();
        if (!range) return false;
        ensurePreviewFocus();
        return execDocCommand(ordered ? 'insertOrderedList' : 'insertUnorderedList');
    }

    function insertHrAtSelection() {
        var range = activeRange();
        if (!range) return false;
        ensurePreviewFocus();
        if (execDocCommand('insertHorizontalRule')) return true;
        var hr = document.createElement('hr');
        var top = range.startContainer;
        while (top && top.parentNode !== state.container) top = top.parentNode;
        if (top && top.nodeType === 1 && top.parentNode === state.container) {
            state.container.insertBefore(hr, top.nextSibling);
        } else if (range.startContainer === state.container) {
            state.container.insertBefore(hr, state.container.childNodes[range.startOffset] || null);
        } else {
            state.container.appendChild(hr);
        }
        return true;
    }

    // 在当前预览选区内替换为一个行内元素（尽量只处理单个文本节点，避免拆分段落）
    function replaceSelectionWithInline(node) {
        var range = activeRange();
        if (!range) return false;
        if (range.startContainer === range.endContainer && range.startContainer.nodeType === 3) {
            var tn = range.startContainer;
            var sOff = range.startOffset;
            var eOff = range.endOffset;
            var startNode = sOff === 0 ? tn : tn.splitText(sOff);
            var afterNode = null;
            if (eOff > sOff) {
                afterNode = startNode.splitText(eOff - sOff);
            }
            var parent = startNode.parentNode;
            if (!parent) return false;
            if (afterNode) parent.replaceChild(node, startNode);
            else parent.insertBefore(node, startNode);
        } else {
            range.deleteContents();
            range.insertNode(node);
        }
        var after = document.createRange();
        after.setStartAfter(node);
        after.collapse(true);
        var sel = root.getSelection ? root.getSelection() : null;
        if (sel) {
            sel.removeAllRanges();
            sel.addRange(after);
        }
        return true;
    }

    function restoreRangeAfterPrompt(savedRange, offsets) {
        ensurePreviewFocus();
        var sel = root.getSelection ? root.getSelection() : null;
        if (!sel) return;
        if (savedRange && state.container &&
            state.container.contains(savedRange.startContainer) &&
            state.container.contains(savedRange.endContainer)) {
            try {
                sel.removeAllRanges();
                sel.addRange(savedRange.cloneRange());
                return;
            } catch (e) { }
        }
        restorePreviewSelectionOffsets(offsets);
    }

    function insertLinkFromPrompt() {
        if (!isPreviewActive()) return false;
        var curRange = activeRange();
        var savedRange = curRange ? curRange.cloneRange() : null;
        var offsets = getPreviewSelectionOffsets();
        var url = root.prompt ? root.prompt('请输入链接地址：', 'https://') : '';
        if (url == null) return false;
        url = String(url).trim();
        if (!url) return false;
        restoreRangeAfterPrompt(savedRange, offsets);
        var range = activeRange();
        if (!range) return false;
        var text = range.toString();
        var a = document.createElement('a');
        a.setAttribute('href', url);
        a.textContent = text || url;
        return replaceSelectionWithInline(a);
    }

    function insertImageFromPrompt() {
        if (!isPreviewActive()) return false;
        var curRange = activeRange();
        var savedRange = curRange ? curRange.cloneRange() : null;
        var offsets = getPreviewSelectionOffsets();
        var url = root.prompt ? root.prompt('请输入图片地址：', 'https://') : '';
        if (url == null) return false;
        url = String(url).trim();
        if (!url) return false;
        restoreRangeAfterPrompt(savedRange, offsets);
        var range = activeRange();
        if (!range) return false;
        var img = document.createElement('img');
        img.setAttribute('src', url);
        img.setAttribute('alt', '图片');
        return replaceSelectionWithInline(img);
    }

    function insertTableAtSelection() {
        var range = activeRange();
        if (!range) return false;
        ensurePreviewFocus();
        var table = document.createElement('table');
        table.innerHTML = '<thead><tr><th>列1</th><th>列2</th></tr></thead><tbody><tr><td>内容</td><td>内容</td></tr></tbody>';
        var node = range.startContainer;
        while (node && node.parentNode !== state.container) node = node.parentNode;
        if (node && node.nodeType === 1 && node.parentNode === state.container) {
            state.container.insertBefore(table, node.nextSibling);
        } else if (range.startContainer === state.container) {
            state.container.insertBefore(table, state.container.childNodes[range.startOffset] || null);
        } else {
            state.container.appendChild(table);
        }
        // 仅当表格位于文末时补一个空段落便于继续定位光标，避免表格中间多出空白行
        var tail = null;
        if (!table.nextSibling) {
            tail = document.createElement('p');
            tail.className = 'md-table-tail';
            tail.appendChild(document.createElement('br'));
            table.parentNode.insertBefore(tail, table.nextSibling);
        }
        var firstTh = table.querySelector ? table.querySelector('th') : null;
        var sel = root.getSelection ? root.getSelection() : null;
        if (sel) {
            var nr = document.createRange();
            if (firstTh) nr.selectNodeContents(firstTh);
            else if (tail) { nr.setStart(tail, 0); nr.collapse(true); }
            sel.removeAllRanges();
            sel.addRange(nr);
        }
        return true;
    }

    var TOOLBAR_ACTIONS = {
        bold: function () { ensurePreviewFocus(); return execDocCommand('bold'); },
        italic: function () { ensurePreviewFocus(); return execDocCommand('italic'); },
        del: function () { return toggleInlineTag('del', '删除文字'); },
        code: function () { return toggleInlineTag('code', '代码'); },
        h1: function () { return toggleHeading(1); },
        h2: function () { return toggleHeading(2); },
        h3: function () { return toggleHeading(3); },
        h4: function () { return toggleHeading(4); },
        h5: function () { return toggleHeading(5); },
        quote: function () { return toggleQuote(); },
        'list-ul': function () { return toggleList(false); },
        'list-ol': function () { return toggleList(true); },
        hr: function () { return insertHrAtSelection(); },
        link: function () { return insertLinkFromPrompt(); },
        image: function () { return insertImageFromPrompt(); },
        table: function () { return insertTableAtSelection(); }
    };

    function stopToolbarEvent(ev) {
        if (ev.preventDefault) ev.preventDefault();
        if (ev.stopPropagation) ev.stopPropagation();
        if (ev.stopImmediatePropagation) ev.stopImmediatePropagation();
    }

    function onToolbarMouseDown(ev) {
        if (!isPreviewActive()) return;
        // 保持预览区焦点和选区，避免点击工具栏时失焦
        if (ev.preventDefault) ev.preventDefault();
    }

    // 源码模式下也让列表按钮作用于整行（editormd 原生只在光标处插入 "- "）
    function toggleSourceList(ordered) {
        var cm = state.editor && state.editor.cm;
        if (!cm) return false;
        var from = cm.getCursor("start");
        var to = cm.getCursor("end");
        var startLine = from.line;
        var endLine = to.line;
        var lines = [];
        var nonEmpty = 0;
        var allSame = true;
        var bulletRe = /^(\s*)[-*+]\s+/;
        var orderedRe = /^(\s*)\d+\.\s+/;
        for (var l = startLine; l <= endLine; l++) {
            var line = cm.getLine(l) || '';
            lines.push(line);
            if (line.replace(/\s/g, '') !== '') {
                nonEmpty++;
                if (ordered ? !orderedRe.test(line) : !bulletRe.test(line)) allSame = false;
            }
        }
        if (!nonEmpty) return false;
        var counter = 1;
        var newLines = [];
        for (var i = 0; i < lines.length; i++) {
            var curLine = lines[i];
            var indent = (curLine.match(/^\s*/) || [''])[0];
            if (curLine.replace(/\s/g, '') === '') {
                newLines.push(curLine);
                continue;
            }
            if (allSame) {
                newLines.push(curLine.replace(ordered ? orderedRe : bulletRe, indent));
            } else {
                var content = curLine;
                if (bulletRe.test(curLine)) content = curLine.replace(bulletRe, indent);
                else if (orderedRe.test(curLine)) content = curLine.replace(orderedRe, indent);
                var marker = ordered ? (counter + '. ') : '- ';
                counter++;
                newLines.push(indent + marker + content.slice(indent.length));
            }
        }
        var changed = false;
        for (var j = 0; j < newLines.length; j++) {
            if (newLines[j] !== lines[j]) {
                cm.replaceRange(newLines[j], { line: startLine + j, ch: 0 }, { line: startLine + j, ch: lines[j].length });
                changed = true;
            }
        }
        if (changed) {
            var delta = newLines[0].length - lines[0].length;
            var lineIdx = to.line - startLine;
            var ch = to.ch + (lineIdx === 0 ? delta : 0);
            lineIdx = Math.max(0, Math.min(lineIdx, newLines.length - 1));
            ch = Math.max(0, Math.min(ch, newLines[lineIdx].length));
            try { cm.setCursor({ line: startLine + lineIdx, ch: ch }); } catch (e) { }
        }
        return changed;
    }

    function onToolbarClick(ev) {
        if (!state.enabled || !state.editable || !state.toolbarEl) return;
        var a = ev.target;
        while (a && a !== state.toolbarEl && tagOf(a) !== 'a') a = a.parentNode;
        if (!a || a === state.toolbarEl) return;
        var icon = a.querySelector ? a.querySelector('i.fa') : null;
        var name = icon ? (icon.getAttribute('name') || '') : '';
        if (!name) return;
        if (state.templateLocked && name !== 'undo' && name !== 'redo') {
            stopToolbarEvent(ev);
            notifyTemplateBlocked();
            return;
        }
        if (!isPreviewActive()) {
            if ((name === 'list-ul' || name === 'list-ol') && state.editor && state.editor.cm) {
                stopToolbarEvent(ev);
                toggleSourceList(name === 'list-ol');
            }
            return;
        }
        if (name === 'undo' || name === 'redo') {
            stopToolbarEvent(ev);
            flush();
            if (name === 'undo' && state.editor.cm.undo) state.editor.cm.undo();
            else if (name === 'redo' && state.editor.cm.redo) state.editor.cm.redo();
            renderFromSourcePreservingSelection();
            return;
        }
        var handler = TOOLBAR_ACTIONS[name];
        if (!handler) return;
        stopToolbarEvent(ev);
        var changed = false;
        try {
            changed = handler();
        } catch (e) {
            changed = false;
        }
        if (changed !== false) {
            state.localDirty = true;
            state.lastInputAt = Date.now();
            scheduleSync();
        }
    }

    function onPreviewKeyDown(ev) {
        if (!state.editable || !state.editor || !state.editor.cm) return;
        var mod = ev.ctrlKey || ev.metaKey;
        var key = (ev.key || '').toLowerCase();
        if (state.templateLocked) {
            if (!mod) {
                if (key === 'enter' && !(ev.isComposing || ev.keyCode === 229)) {
                    if (ev.preventDefault) ev.preventDefault();
                    notifyTemplateBlocked();
                }
                return;
            }
            if (key === 'b' || key === 'i' || key === 'u' || key === 'x') {
                if (ev.preventDefault) ev.preventDefault();
                notifyTemplateBlocked();
                return;
            }
        }
        if (!mod) return;
        if (key === 'z' && !ev.shiftKey) {
            if (ev.preventDefault) ev.preventDefault();
            flush();
            if (state.editor.cm.undo) state.editor.cm.undo();
            renderFromSourcePreservingSelection();
        } else if ((key === 'y' && !ev.shiftKey) || (key === 'z' && ev.shiftKey)) {
            if (ev.preventDefault) ev.preventDefault();
            flush();
            if (state.editor.cm.redo) state.editor.cm.redo();
            renderFromSourcePreservingSelection();
        }
    }

    function setEditable(on) {
        if (!state.enabled || !state.container) return;
        on = !!on;
        if (!on) {
            if (state.syncTimer) {
                clearTimeout(state.syncTimer);
                state.syncTimer = null;
            }
            if (state.refreshTimer) {
                clearTimeout(state.refreshTimer);
                state.refreshTimer = null;
            }
            state.pendingRefresh = false;
            if (state.focused && !state.composing) {
                applyPreviewMarkdownToSource(htmlToMarkdown(state.container));
                state.localDirty = false;
            }
        }
        state.editable = on;
        var c = state.container;
        if (on) {
            c.setAttribute('contenteditable', 'true');
            c.setAttribute('spellcheck', 'false');
            c.setAttribute('title', state.templateLocked ? '范例已锁定：只能补充纯文本内容，不能修改范例或新增 Markdown 语法' : '可直接编辑预览内容，修改会同步到左侧 Markdown 源码');
            c.classList.add('md-preview-editable');
        } else {
            state.focused = false;
            c.classList.remove('is-editing');
            c.classList.remove('md-preview-editable');
            c.setAttribute('contenteditable', 'false');
            if (document.activeElement === c) {
                try { c.blur(); } catch (e) { }
            }
        }
    }

    function init(editor, options) {
        options = options || {};
        var mode = options.mode || 'personal';
        if (!editor || (mode !== 'personal' && mode !== 'collab')) return { enabled: false };
        var container = editor.previewContainer && editor.previewContainer.jquery ? editor.previewContainer[0] : editor.previewContainer;
        if (!container) return { enabled: false };
        if (state.enabled && state.container === container) return { enabled: true };

        state.editor = editor;
        state.container = container;
        state.enabled = true;
        state.options = options;
        state.templateLocked = !!options.templateLock;
        state.tplBaseline = null;
        state.tplLastValidHtml = null;
        state.tplCtxBeforeInput = null;
        state.tplReverting = false;
        state.focused = false;
        state.composing = false;
        state.localDirty = false;
        state.pendingRefresh = false;
        state.lastInputAt = 0;
        state.domMd = editor.cm ? editor.cm.getValue() : '';

        // 接管 editormd 的自动预览刷新：本地预览编辑不回刷（保留光标），
        // 远端/源码变化时先合并尚未同步的本地预览编辑，再刷新预览并恢复光标。
        state.origSave = editor.save;
        editor.save = function () {
            if (state.focused) {
                var cm = state.editor && state.editor.cm;
                if (!cm) return state.origSave.apply(state.editor, arguments);
                if (state.composing) return state.editor;
                if (state.localDirty || state.syncTimer) {
                    // 把预览区尚未同步的本地修改先合并进源码，避免被远端刷新覆盖
                    syncFromPreview();
                }
                if (cm.getValue() === state.domMd) {
                    state.pendingRefresh = false;
                    return state.editor;
                }
                if ((Date.now() - state.lastInputAt) < 350) {
                    state.pendingRefresh = true;
                    schedulePendingRefresh();
                    return state.editor;
                }
                renderFromSourcePreservingSelection();
                return state.editor;
            }
            if (state.refreshTimer) {
                clearTimeout(state.refreshTimer);
                state.refreshTimer = null;
            }
            state.pendingRefresh = false;
            var res = state.origSave.apply(state.editor, arguments);
            var cm2 = state.editor && state.editor.cm;
            if (cm2) state.domMd = cm2.getValue();
            state.localDirty = false;
            if (state.templateLocked) updateTemplateSnapshot();
            return res;
        };

        var initialEditable = options.editable !== undefined ? !!options.editable
            : !(editor.cm && editor.cm.getOption && editor.cm.getOption('readOnly'));
        setEditable(initialEditable);

        container.addEventListener('focusin', onFocusIn);
        container.addEventListener('focusout', onFocusOut);
        container.addEventListener('beforeinput', onBeforeInput);
        container.addEventListener('input', onInput);
        container.addEventListener('keydown', onPreviewKeyDown);
        container.addEventListener('compositionstart', function () {
            state.composing = true;
            if (state.templateLocked) {
                ensureTemplateBaseline();
                state.tplCtxBeforeInput = captureSelectionContext();
            }
        });
        container.addEventListener('compositionend', function () {
            state.composing = false;
            if (state.templateLocked && !state.tplReverting) {
                if (!validateTemplateDom()) {
                    revertTemplateDom();
                    return;
                }
                updateTemplateSnapshot();
            }
            scheduleSync();
        });
        container.addEventListener('drop', function (ev) {
            if (state.templateLocked) {
                ev.preventDefault();
                notifyTemplateBlocked();
            }
        });
        container.addEventListener('click', function (ev) {
            var t = ev.target;
            while (t && t !== container) {
                if (tagOf(t) === 'a') {
                    if (!ev.ctrlKey && !ev.metaKey) ev.preventDefault();
                    break;
                }
                t = t.parentNode;
            }
        });
        // 粘贴为纯文本，避免带入外部复杂样式
        container.addEventListener('paste', function (ev) {
            if (!state.editable) return;
            var cd = ev.clipboardData || root.clipboardData;
            if (!cd || !cd.getData) return;
            var text = cd.getData('text/plain');
            if (text == null) return;
            ev.preventDefault();
            if (state.templateLocked) {
                ensureTemplateBaseline();
                state.tplCtxBeforeInput = captureSelectionContext();
                if (!insertPlainTextAtCaret(text)) {
                    // 选中了范例文本等情况：仅插入到选区末尾，不删除范例
                    notifyTemplateBlocked();
                }
                return;
            }
            var inserted = false;
            try {
                inserted = document.execCommand('insertText', false, text);
            } catch (e) {
                inserted = false;
            }
            if (!inserted) {
                var sel = root.getSelection ? root.getSelection() : null;
                if (sel && sel.rangeCount) {
                    var range = sel.getRangeAt(0);
                    range.deleteContents();
                    var lines = String(text).replace(/\r\n?/g, '\n').split('\n');
                    var frag = document.createDocumentFragment();
                    var lastNode = null;
                    for (var li = 0; li < lines.length; li++) {
                        if (li > 0) {
                            var br = document.createElement('br');
                            frag.appendChild(br);
                            lastNode = br;
                        }
                        if (lines[li]) {
                            lastNode = document.createTextNode(lines[li]);
                            frag.appendChild(lastNode);
                        }
                    }
                    range.insertNode(frag);
                    if (lastNode) {
                        range.setStartAfter(lastNode);
                        range.collapse(true);
                        sel.removeAllRanges();
                        sel.addRange(range);
                    }
                }
            }
            state.localDirty = true;
            state.lastInputAt = Date.now();
            scheduleSync();
        });

        var tb = editor.toolbar && editor.toolbar.jquery ? editor.toolbar[0] : editor.toolbar;
        if (tb && tb.addEventListener) {
            state.toolbarEl = tb;
            tb.addEventListener('mousedown', onToolbarMouseDown, true);
            tb.addEventListener('click', onToolbarClick, true);
        }
        return { enabled: true };
    }

    var api = {
        init: init,
        flush: flush,
        setEditable: setEditable,
        htmlToMarkdown: htmlToMarkdown,
        isEnabled: function () { return !!(state.enabled && state.editable); }
    };

    if (typeof module !== 'undefined' && module.exports) module.exports = api;
    root.MdPreviewEdit = api;
})(typeof window !== 'undefined' ? window : this);
