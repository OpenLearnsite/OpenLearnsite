/*
 * Markdown 小组协作文本 OT（与服务端 App_Code/ChatServer/MarkdownOt.cs 对应）。
 * 操作格式：JSON 数组，正整数 = retain，负整数 = delete，字符串 = insert。
 * 例：[5,"abc",-2,3] 表示保留 5 个字符、插入 "abc"、删除 2 个字符、再保留 3 个字符。
 */
(function (root) {
    'use strict';

    function toParts(op) {
        var parts = [];
        if (!op || !op.length) return parts;
        for (var i = 0; i < op.length; i++) {
            var p = op[i];
            if (typeof p === 'string') {
                if (p.length) parts.push({ type: 'i', text: p, n: 0 });
            } else if (typeof p === 'number') {
                if (p > 0) parts.push({ type: 'r', text: '', n: p });
                else if (p < 0) parts.push({ type: 'd', text: '', n: -p });
            }
        }
        return parts;
    }

    function outInsert(arr, text) {
        if (!text) return;
        var last = arr.length ? arr[arr.length - 1] : null;
        if (typeof last === 'string') arr[arr.length - 1] = last + text;
        else arr.push(text);
    }

    function outRetain(arr, n) {
        if (!(n > 0)) return;
        var last = arr.length ? arr[arr.length - 1] : null;
        if (typeof last === 'number' && last > 0) arr[arr.length - 1] = last + n;
        else arr.push(n);
    }

    function outDelete(arr, n) {
        if (!(n > 0)) return;
        var last = arr.length ? arr[arr.length - 1] : null;
        if (typeof last === 'number' && last < 0) arr[arr.length - 1] = last - n;
        else arr.push(-n);
    }

    function apply(doc, op) {
        if (doc === null || doc === undefined) doc = '';
        doc = String(doc);
        var parts = toParts(op);
        var out = [];
        var pos = 0;
        var len = doc.length;
        for (var i = 0; i < parts.length; i++) {
            var p = parts[i];
            if (p.type === 'i') {
                out.push(p.text);
            } else if (p.type === 'r') {
                if (pos + p.n > len) p.n = Math.max(0, len - pos);
                if (p.n > 0) {
                    out.push(doc.slice(pos, pos + p.n));
                    pos += p.n;
                }
            } else if (p.type === 'd') {
                pos = Math.min(len, pos + p.n);
            }
        }
        if (pos < len) out.push(doc.slice(pos));
        return out.join('');
    }

    function transform(a, b) {
        var pa = toParts(a);
        var pb = toParts(b);
        var ia = 0;
        var ib = 0;
        var oa = [];
        var ob = [];
        var guard = 0;
        while ((ia < pa.length || ib < pb.length) && guard < 100000) {
            guard++;
            var ca = ia < pa.length ? pa[ia] : null;
            var cb = ib < pb.length ? pb[ib] : null;
            if (ca && ca.type === 'i') {
                outInsert(oa, ca.text);
                outRetain(ob, ca.text.length);
                ia++;
                continue;
            }
            if (cb && cb.type === 'i') {
                outRetain(oa, cb.text.length);
                outInsert(ob, cb.text);
                ib++;
                continue;
            }
            if (!ca || !cb) break;
            var m = Math.min(ca.n, cb.n);
            if (m <= 0) {
                if (ca.n <= 0) ia++;
                if (cb.n <= 0) ib++;
                continue;
            }
            var da = ca.type === 'd';
            var db = cb.type === 'd';
            if (da && db) {
                // 重叠删除互相抵消
            } else if (da && !db) {
                outDelete(oa, m);
            } else if (!da && db) {
                outDelete(ob, m);
            } else {
                outRetain(oa, m);
                outRetain(ob, m);
            }
            ca.n -= m;
            cb.n -= m;
            if (ca.n <= 0) ia++;
            if (cb.n <= 0) ib++;
        }
        return [oa, ob];
    }

    function diff(oldText, newText) {
        if (oldText === null || oldText === undefined) oldText = '';
        if (newText === null || newText === undefined) newText = '';
        oldText = String(oldText);
        newText = String(newText);
        if (oldText === newText) return oldText.length ? [oldText.length] : [];

        var oldLen = oldText.length;
        var newLen = newText.length;
        var prefix = 0;
        var maxPrefix = Math.min(oldLen, newLen);
        while (prefix < maxPrefix && oldText.charCodeAt(prefix) === newText.charCodeAt(prefix)) prefix++;

        var suffix = 0;
        while (suffix < oldLen - prefix && suffix < newLen - prefix &&
               oldText.charCodeAt(oldLen - 1 - suffix) === newText.charCodeAt(newLen - 1 - suffix)) {
            suffix++;
        }

        var oldMid = oldLen - prefix - suffix;
        var newMid = newLen - prefix - suffix;
        var op = [];
        if (prefix > 0) op.push(prefix);
        if (oldMid > 0) op.push(-oldMid);
        if (newMid > 0) op.push(newText.substr(prefix, newMid));
        if (suffix > 0) op.push(suffix);
        return op;
    }

    function normalize(op, baseLength) {
        var parts = toParts(op);
        var out = [];
        var covered = 0;
        for (var i = 0; i < parts.length; i++) {
            var p = parts[i];
            if (p.type === 'i') outInsert(out, p.text);
            else if (p.type === 'r') {
                covered += p.n;
                if (baseLength >= 0 && covered > baseLength) return null;
                outRetain(out, p.n);
            } else if (p.type === 'd') {
                covered += p.n;
                if (baseLength >= 0 && covered > baseLength) return null;
                outDelete(out, p.n);
            }
        }
        if (baseLength >= 0) {
            if (covered > baseLength) return null;
            if (covered < baseLength) outRetain(out, baseLength - covered);
        }
        return out;
    }

    function isNoop(op) {
        var parts = toParts(op);
        for (var i = 0; i < parts.length; i++) {
            if (parts[i].type !== 'r') return false;
        }
        return true;
    }

    var api = {
        diff: diff,
        apply: apply,
        transform: transform,
        normalize: normalize,
        isNoop: isNoop
    };

    if (typeof module !== 'undefined' && module.exports) module.exports = api;
    root.MdOt = api;
})(typeof window !== 'undefined' ? window : (typeof globalThis !== 'undefined' ? globalThis : this));
