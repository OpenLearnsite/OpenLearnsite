/*
 * 在线 Office 外壳：把 VibeOffice 的三个应用嵌进「嵌入网页」活动里使用。
 *
 * 设计前提（不改平台核心代码）：
 * 1. 学生/教师身份、班级、课程都仍由 student/iframe.aspx 校验，这里只做展示；
 * 2. 保存不再走浏览器的「下载」，而是把字节 POST 到 api/save.aspx，
 *    由它写入 vibeoffice/data 并同步一条 Works 作品记录，于是成绩自然进入「学习汇总」；
 * 3. 页面里所有 alert/confirm 都不能用（父页 iframe 的 sandbox 没有 allow-modals），
 *    所以提示一律用自己画的 toast。
 */
(function () {
    var cfg = window.__voConfig;
    if (!cfg || !cfg.lid) return;

    var DOC_EXTS = ['docx', 'docm', 'dotx', 'dotm', 'xlsx', 'xlsm', 'xltx', 'xltm', 'pptx', 'pptm', 'ppsx', 'ppsm', 'potx', 'potm', 'rtf', 'txt', 'md', 'html', 'htm', 'csv'];

    var frame = document.getElementById('voFrame');
    var saveBtn = document.getElementById('voSave');
    var reloadBtn = document.getElementById('voReload');
    var backBtn = document.getElementById('voBack');
    var downloadLink = document.getElementById('voDownload');
    var statusEl = document.getElementById('voStatus');
    var toastEl = document.getElementById('voToast');
    var conflictBox = document.getElementById('voConflict');
    var conflictMsg = document.getElementById('voConflictMsg');
    var conflictMerge = document.getElementById('voConflictMerge');
    var conflictPreferWrap = document.getElementById('voConflictPreferWrap');
    var conflictPreferMine = document.getElementById('voConflictPreferMine');
    var conflictPreferText = document.getElementById('voConflictPreferText');
    var conflictLoad = document.getElementById('voConflictLoad');
    var conflictOverwrite = document.getElementById('voConflictOverwrite');
    var conflictCancel = document.getElementById('voConflictCancel');
    var draftBar = document.getElementById('voDraftBar');
    var draftText = document.getElementById('voDraftText');
    var draftRestore = document.getElementById('voDraftRestore');
    var draftDiscard = document.getElementById('voDraftDiscard');
    var tabWarn = document.getElementById('voTabWarn');
    var tabWarnText = document.getElementById('voTabWarnText');
    var tabTakeover = document.getElementById('voTabTakeover');
    var offlineBar = document.getElementById('voOfflineBar');
    var offlineText = document.getElementById('voOfflineText');

    var app = null;          // 应用页面的 window
    var dirty = false;       // 有未保存修改
    var baseMtime = cfg.mtime || '';
    var needForce = false;   // 上一次保存因文件被别处改过而失败
    var confirmLeave = false;
    var saving = false;
    var coop = !!cfg.coop;               // 协作文档（小组共用一份）
    var baseVersion = cfg.version || 0;  // 协作版本基线：保存时带给服务端做冲突校验
    var pendingOverwrite = false;        // 用户已确认“仍然覆盖”，本次保存带 force=1
    var pendingMerge = false;            // 用户点了“合并我的改动”，本次保存带 merge=1
    var pendingPreferMine = false;       // 合并时重叠单元格用我的版本
    var conflictCurrent = null;
    var overwriteArmed = false;
    var captureMode = false;      // 正在导出字节做本地草稿（拦截 L.saveFile，不上传）
    var captureResolve = null;
    var captureTimer = null;
    var readOnlyTab = false;      // 另一个标签页持有编辑权，本页暂停保存
    var offline = false;          // 当前是否处于断线状态
    var offlineTimer = 0;
    // 只有学生协作编辑才需要本地草稿 / 多标签互锁；教师预览与普通活动不启用
    var studentCoop = coop && !!cfg.gid && cfg.mode !== 'preview' && !!cfg.snum;

    /* ---------------------------------------------------------------- 工具 */

    function setStatus(text) {
        if (statusEl) statusEl.textContent = text;
    }

    var toastTimer = 0;
    function toast(text, warn) {
        if (!toastEl) return;
        toastEl.textContent = text;
        toastEl.className = 'vo-toast is-show' + (warn ? ' is-warn' : '');
        toastEl.hidden = false;
        clearTimeout(toastTimer);
        toastTimer = setTimeout(function () {
            toastEl.className = 'vo-toast' + (warn ? ' is-warn' : '');
            toastEl.hidden = true;
        }, warn ? 6000 : 3000);
    }

    function extOf(name) {
        var m = /\.([^.]+)$/.exec(name || '');
        return m ? m[1].toLowerCase() : '';
    }

    function isDocExt(ext) {
        return DOC_EXTS.indexOf(ext) >= 0;
    }

    /* -------------------------------------------------- 调整外层「嵌入网页」页 */

    /* 外层 student/iframe.aspx 是「左说明 + 右 iframe」的双栏，还带一个与本功能无关的
       「提交作品」上传按钮。同源，所以这里用注入样式的方式收掉，只保留编辑区。
       只加样式、不删节点，外层脚本（plupload 初始化等）因此不会出错。 */
    function adaptParent() {
        try {
            var top = window.parent;
            if (!top || top === window || !top.document) return;
            var doc = top.document;
            if (!doc.querySelector('.iframe-layout')) return;
            if (doc.getElementById('voAdapted')) return;

            var style = doc.createElement('style');
            style.id = 'voAdapted';
            style.textContent =
                '.iframe-hero{display:none!important}' +
                '.iframe-layout{display:block!important;padding:0!important;margin:0!important;gap:0!important;' +
                'grid-template-columns:none!important}' +
                '.iframe-layout>.iframe-panel{display:none!important}' +
                '.iframe-layout>.iframe-panel:last-child{display:block!important;padding:0!important;margin:0!important;' +
                'border:0!important;border-radius:0!important;box-shadow:none!important;background:none!important}' +
                '.iframe-panel-head{display:none!important}' +
                '.iframe-frame-wrap{height:100vh!important;max-height:none!important;border:0!important;' +
                'border-radius:0!important;box-shadow:none!important}' +
                '.iframe-frame-wrap iframe{height:100%!important}';
            (doc.head || doc.documentElement).appendChild(style);

            var quickSave = doc.getElementById('savebtn');
            if (quickSave) quickSave.style.display = 'none';
        } catch (e) {
            /* 外层结构变了就放弃适配，功能不受影响 */
        }
    }

    /* --------------------------------------------------------- 应用页面接管 */

    function hookFrame() {
        var win = frame && frame.contentWindow;
        var tries = 0;
        (function wait() {
            if (win && win.L && win.L.app && win.L.app.openFile) {
                install(win);
                return;
            }
            if (++tries > 300) {
                setStatus('编辑器加载超时');
                toast('编辑器没能加载出来，请点「重新载入」再试。', true);
                return;
            }
            setTimeout(wait, 100);
        })();
    }

    function install(win) {
        var L = win.L;
        if (L.__voPatched) {
            app = win;
            return;
        }
        L.__voPatched = true;
        app = win;

        var originalSave = L.saveFile;
        L.saveFile = function (name, blob) {
            if (captureMode) {
                // 本地草稿导出：拿到字节即可，不提交、不下载
                finishCapture(blob);
                return Promise.resolve('cancelled');
            }
            if (!isDocExt(extOf(name))) {
                // PDF、图片等导出仍按原样下载（外层 sandbox 已允许下载）
                return originalSave.call(L, name, blob);
            }
            if (cfg.mode === 'preview') {
                toast('教师预览模式不能保存为作品。', true);
                return Promise.resolve('cancelled');
            }
            return upload(blob).then(function (ok) {
                return ok ? 'saved' : 'cancelled';
            });
        };

        try {
            win.document.addEventListener('input', markDirty, true);
            win.document.addEventListener('keydown', function (event) {
                if (event.key && event.key.length === 1 && !event.ctrlKey && !event.metaKey) markDirty();
            }, true);
        } catch (e) {
        }

        if (cfg.hasDoc) waitReady(win, function () { openSaved(win); });
        else if (cfg.tplUrl) waitReady(win, function () { loadTemplate(win); });
        else {
            dirty = false;
            setStatus(cfg.mode === 'preview' ? '教师预览模式（不能保存）'
                : (coop ? '小组协作文档 · 点「保存」提交' : '编辑器已就绪，点「保存」提交'));
        }

        try {
            document.dispatchEvent(new CustomEvent('vo:ready', { detail: { win: win } }));
        } catch (e) {
        }
    }

    /* 等应用首屏文档初始化完成再喂文件：
       过早调用 openFile 时应用里的“空白窗口”还没建立，会被判成需要新开窗口，
       结果文档开进第二个窗口，学生看到的仍是空白页。 */
    function waitReady(win, done) {
        var tries = 0;
        (function step() {
            var A = win.L && win.L.app;
            var ready = !!A && (!A.docs || (A.cur >= 0 && A.docs.length > 0));
            // 演示文稿（Lectern）没有 docs 列表，需等初始化挂载好 sorter/notesView 面板后再喂文件，
            // 否则慢电脑上 openFile 会抢在 init 前执行，出现 classList of undefined
            if (ready && A.ready === false) ready = false;
            if (ready && win.L.panes) {
                if (win.L.panes.sorter && !win.L.panes.sorter.el) ready = false;
                if (win.L.panes.notesView && !win.L.panes.notesView.el) ready = false;
            }
            if (ready || ++tries > 300) {
                setTimeout(done, 250);
                return;
            }
            setTimeout(step, 100);
        })();
    }

    function markDirty() {
        if (cfg.mode === 'preview') return;
        if (!dirty) setStatus(readOnlyTab ? '本页暂停保存：另一个标签页正在编辑' : '有未保存的修改');
        dirty = true;
        confirmLeave = false;
    }

    function openSaved(win) {
        feedFile(win, cfg.fileUrl, cfg.fileName, {
            loading: '正在打开上次保存的文档…',
            done: '已打开上次保存的文档',
            fail: '打开上次保存的文档失败'
        });
    }

    /* 老师的范例文件：学生还没有作品时作为初始内容，“重新载入”也回到这里 */
    function loadTemplate(win) {
        if (!cfg.tplUrl) return;
        feedFile(win, cfg.tplUrl, cfg.tplName || cfg.fileName, {
            loading: '正在打开老师的范例文件…',
            done: '已打开老师的范例文件，编辑后点「保存」提交',
            fail: '打开老师的范例文件失败'
        });
    }

    /* 把文件字节喂给编辑器：失败重试，成功后切到有内容的窗口并清掉脏标记 */
    function feedFile(win, url, fileName, words) {
        setStatus(words.loading);
        // 加时间戳绕过浏览器缓存：组员覆盖保存后，同一个 file.aspx 地址必须拿到新内容
        // blob: 草稿地址带查询参数会失效，原样使用
        var src = url.indexOf('blob:') === 0 ? url
            : url + (url.indexOf('?') >= 0 ? '&' : '?') + '_t=' + new Date().getTime();
        fetch(src, { credentials: 'same-origin', cache: 'no-store' })
            .then(function (response) {
                if (!response.ok) throw new Error('HTTP ' + response.status);
                return response.arrayBuffer();
            })
            .then(function (buffer) {
                if (!buffer || buffer.byteLength === 0) throw new Error('文件为空');
                var file = new File([new Uint8Array(buffer)], fileName, { type: 'application/octet-stream' });
                var tries = 0;

                (function attempt() {
                    tries++;
                    var before = win.L.app.docs ? win.L.app.docs.length : 0;
                    var task;
                    try {
                        task = win.L.app.openFile(file);
                    } catch (err) {
                        task = Promise.reject(err);
                    }
                    Promise.resolve(task).then(function () {
                        // 应用若把文档开进了新窗口，切过去，避免学生仍看着空白窗口
                        try {
                            var A = win.L.app;
                            if (A.docs && A.cur > 0 && typeof A.switchTo === 'function' && A.docs.length > before) {
                                A.switchTo(A.cur);
                            }
                        } catch (e) {
                        }
                        dirty = false;
                        setStatus(readOnlyTab ? '本页暂停保存：另一个标签页正在编辑' : words.done);
                        if (typeof words.after === 'function') {
                            try { words.after(); } catch (e) { }
                        }
                    }).catch(function (err) {
                        if (tries < 4) {
                            setTimeout(attempt, 500);
                            return;
                        }
                        dirty = false;
                        setStatus(words.fail);
                        toast(words.fail + '：' + (err && err.message ? err.message : err) + '。', true);
                    });
                })();
            })
            .catch(function (err) {
                dirty = false;
                setStatus(words.fail);
                toast(words.fail + '：' + (err && err.message ? err.message : err), true);
            });
    }

    /* ------------------------------------------------------------- 保存 */

    function upload(blob) {
        if (saving) return Promise.resolve(false);
        saving = true;
        setStatus('正在保存…');

        var url = cfg.saveUrl + '&name=' + encodeURIComponent(cfg.fileName);
        if (coop) {
            url += '&baseVersion=' + encodeURIComponent(baseVersion);
            try {
                if (window.__voCollab && typeof window.__voCollab.getPos === 'function') {
                    var curPos = window.__voCollab.getPos();
                    if (curPos && curPos.label) url += '&pos=' + encodeURIComponent(curPos.label);
                }
            } catch (e) {
            }
            if (pendingOverwrite) url += '&force=1';
            if (pendingMerge) {
                url += '&merge=1';
                if (pendingPreferMine) url += '&prefer=client';
            }
        } else {
            if (needForce) url += '&force=1';
            else if (baseMtime) url += '&base=' + encodeURIComponent(baseMtime);
        }

        return fetch(url, {
            method: 'POST',
            credentials: 'same-origin',
            headers: { 'Content-Type': 'application/octet-stream' },
            body: blob
        })
            .then(function (response) { return response.json(); })
            .then(function (result) {
                saving = false;
                if (result && result.ok) {
                    var preferUsed = pendingPreferMine;
                    dirty = false;
                    clearDraft();
                    needForce = false;
                    pendingOverwrite = false;
                    pendingMerge = false;
                    pendingPreferMine = false;
                    cfg.hasDoc = true;
                    syncDownload();
                    baseMtime = result.mtime || '';
                    if (coop && typeof result.version === 'number' && result.version > 0) {
                        baseVersion = result.version;
                    }
                    try {
                        document.dispatchEvent(new CustomEvent('vo:saved', {
                            detail: { version: baseVersion, size: result.size || 0, time: result.time || '', score: result.score || 0 }
                        }));
                    } catch (e) {
                    }
                    var kb = result.size > 0 ? Math.max(1, Math.round(result.size / 1024)) : 0;
                    if (coop && result.assigned) {
                        // 按组长分工保存：只接受本人区域内的改动
                        var aIgnored = result.ignored || 0;
                        var aLabels = result.ignoredLabels || [];
                        var aAllowed = result.allowed || [];
                        if (aIgnored > 0 || result.stale) {
                            try {
                                sessionStorage.setItem('voAssignNotice', JSON.stringify({
                                    version: baseVersion,
                                    applied: result.applied || 0,
                                    ignored: aIgnored,
                                    ignoredLabels: aLabels,
                                    allowed: aAllowed,
                                    stale: !!result.stale
                                }));
                            } catch (e) {
                            }
                            setStatus('已按分工保存（第 ' + baseVersion + ' 版），正在载入最新版本…');
                            loadLatest();
                            return true;
                        }
                        setStatus('已按分工保存（第 ' + baseVersion + ' 版）' + (result.applied ? '，写入 ' + result.applied + ' 处改动' : ''));
                        toast('已按分工保存（第 ' + baseVersion + ' 版）');
                        return true;
                    }
                    if (coop && result.merged) {
                        // 三方合并成功：记录提示信息后刷新页面，让编辑器直接打开合并结果
                        var overlaps = result.overlaps || [];
                        try {
                            sessionStorage.setItem('voMergeNotice', JSON.stringify({
                                version: baseVersion,
                                overlaps: overlaps,
                                preferClient: preferUsed
                            }));
                        } catch (e) {
                        }
                        setStatus('已合并并保存（第 ' + baseVersion + ' 版），正在刷新…');
                        loadLatest();
                    } else if (coop) {
                        setStatus('已保存 ' + (result.time || '') + (kb ? '　' + kb + 'KB' : '') + '　第 ' + baseVersion + ' 版');
                        if (!kb) {
                            toast('保存接口没有返回文件大小，请确认是否真的写入成功。', true);
                        } else {
                            toast('已保存（' + kb + 'KB），当前第 ' + baseVersion + ' 版');
                        }
                    } else {
                        setStatus('已保存 ' + (result.time || '') + (kb ? '　' + kb + 'KB' : '') + (result.score > 0 ? ('　得分 ' + result.score) : ''));
                        if (!kb) {
                            toast('保存接口没有返回文件大小，请确认是否真的写入成功。', true);
                        } else {
                            toast(result.score > 0 ? ('已保存（' + kb + 'KB），本次得分 ' + result.score) : ('已保存（' + kb + 'KB）'));
                        }
                    }
                    return true;
                }
                if (result && result.code === 'conflict') {
                    pendingMerge = false;
                    pendingPreferMine = false;
                    showConflict(result);
                    return false;
                }
                if (result && result.code === 'merge_unsupported') {
                    pendingMerge = false;
                    pendingPreferMine = false;
                    hideConflict();
                    setStatus('保存冲突：无法自动合并');
                    toast(result.message || '无法自动合并，请选择载入最新版或仍然覆盖。', true);
                    return false;
                }
                if (result && result.code === 'assigned_failed') {
                    pendingMerge = false;
                    pendingPreferMine = false;
                    hideConflict();
                    setStatus('按分工保存失败');
                    toast(result.message || '按分工保存失败，请载入最新版后重试。', true);
                    return false;
                }
                if (result && result.code === 'nogroup') {
                    setStatus('保存失败');
                    toast(result.message || '你还没有分组，请联系老师。', true);
                    return false;
                }
                if (result && result.conflict) {
                    needForce = true;
                    setStatus('文件已在别处更新');
                    toast('这个文件在别的窗口保存过。再次点「保存」会覆盖那一份。', true);
                    return false;
                }
                setStatus('保存失败');
                toast((result && result.message) || '保存失败，请重试。', true);
                return false;
            })
            .catch(function () {
                saving = false;
                pendingMerge = false;
                pendingPreferMine = false;
                setStatus('保存失败');
                toast('网络异常，保存失败，请重试。', true);
                return false;
            });
    }

    /* --------------------------------------------------- 协作保存冲突对话框 */

    function showConflict(result) {
        conflictCurrent = result.current || null;
        overwriteArmed = false;
        if (conflictOverwrite) conflictOverwrite.textContent = '仍然覆盖';
        // 三方合并支持表格（xlsx）、文字处理（docx）与演示（pptx）文档
        var canMerge = (cfg.app === 'ledger' || cfg.app === 'quire' || cfg.app === 'lectern');
        if (conflictMerge) conflictMerge.style.display = canMerge ? '' : 'none';
        if (conflictPreferWrap) conflictPreferWrap.style.display = canMerge ? '' : 'none';
        if (conflictPreferText) {
            conflictPreferText.textContent = cfg.app === 'quire' ? '两人都改过的段落用我的版本'
                : (cfg.app === 'lectern' ? '两人都改过的页面用我的版本' : '两人都改过的单元格用我的版本');
        }
        if (conflictPreferMine) conflictPreferMine.checked = false;
        pendingPreferMine = false;
        if (conflictMsg) {
            conflictMsg.textContent = result.message || '其他组员保存了更新的版本。';
        }
        if (conflictBox) conflictBox.hidden = false;
        setStatus('保存冲突：组员已保存新版本');
    }

    function hideConflict() {
        if (conflictBox) conflictBox.hidden = true;
        overwriteArmed = false;
        if (conflictOverwrite) conflictOverwrite.textContent = '仍然覆盖';
    }

    function loadLatest() {
        if (!app || !app.L || !app.L.app) {
            toast('编辑器还在加载，请稍后再试。', true);
            return;
        }
        if (cfg.app === 'ledger') {
            // Ledger 再次 openFile 会新建一个工作簿而不是替换当前工作簿，
            // 刷新页面让编辑器按服务器最新版本重新初始化，避免之后保存把旧内容合回去
            setStatus('正在载入最新版本，页面即将刷新…');
            window.location.reload();
            return;
        }
        feedFile(app, cfg.fileUrl, cfg.fileName, {
            loading: '正在载入组员最新版本…',
            done: '已载入最新版本（第 ' + baseVersion + ' 版）',
            fail: '载入组员最新版本失败',
            // 文字处理/演示是原地载入，载入完成后补上合并结果提示（表格会刷新页面，由启动时提示）
            after: showMergeNotice
        });
    }

    if (conflictLoad) {
        conflictLoad.addEventListener('click', function () {
            if (!conflictCurrent) { hideConflict(); return; }
            baseVersion = conflictCurrent.version || baseVersion;
            pendingOverwrite = false;
            cfg.hasDoc = true;
            syncDownload();
            hideConflict();
            loadLatest();
        });
    }

    if (conflictOverwrite) {
        conflictOverwrite.addEventListener('click', function () {
            if (!conflictCurrent) { hideConflict(); return; }
            if (!overwriteArmed) {
                overwriteArmed = true;
                conflictOverwrite.textContent = '再点一次确认覆盖';
                return;
            }
            baseVersion = conflictCurrent.version || baseVersion;
            pendingOverwrite = true;
            hideConflict();
            requestSave();
        });
    }

    if (conflictCancel) {
        conflictCancel.addEventListener('click', function () {
            hideConflict();
            dirty = true;
            setStatus('保存已取消，有未保存修改');
        });
    }

    if (conflictMerge) {
        conflictMerge.addEventListener('click', function () {
            if (!conflictCurrent) { hideConflict(); return; }
            pendingMerge = true;
            pendingPreferMine = !!(conflictPreferMine && conflictPreferMine.checked);
            hideConflict();
            setStatus(pendingPreferMine ? '正在合并我的改动（重叠处用我的版本）…' : '正在合并我的改动…');
            requestSave();
        });
    }

    /* 触发应用自己的保存流程，字节最终仍会经过上面接管过的 L.saveFile */
    function requestSave() {
        if (cfg.mode === 'preview') {
            // 教师预览：按钮不再置灰，否则点了毫无反馈
            toast('教师预览模式不能保存作品。请用学生账号，或在教师端用「模拟学生」进入本活动再保存。', true);
            return;
        }
        if (!app || !app.L || !app.L.app) {
            setStatus('编辑器还在加载');
            toast('编辑器还在加载，请等一两秒再点保存。', true);
            return;
        }
        if (readOnlyTab) {
            // 保存按钮不用 disabled（disabled 会吞掉点击，学生看不到原因），点了给明确提示
            if (tabWarn) tabWarn.hidden = false;
            toast('另一个标签页正在编辑本文档，本页暂停保存。请点「在此页接管编辑」，或到那个标签页保存。', true);
            return;
        }
        if (offline || navigator.onLine === false) {
            if (studentCoop && dirty) saveDraft();
            toast('网络已断开，暂时无法保存；当前修改已暂存在本页，恢复网络后再保存。', true);
            return;
        }
        var A = app.L.app;
        var ext = extOf(cfg.fileName) || 'docx';
        var base = cfg.fileName.replace(/\.[^.]+$/, '');

        try {
            var result;
            if (typeof A.exportAs === 'function') {
                // Quire / Lectern：导出函数自己补扩展名
                result = A.exportAs.call(A, ext, base);
            } else if (typeof A.saveAs === 'function') {
                // Ledger：保存函数直接使用传入的完整文件名
                result = A.saveAs.call(A, ext, cfg.fileName);
            } else if (typeof A.save === 'function') {
                result = A.save.call(A);
            } else {
                toast('这个编辑器不支持保存。', true);
                return;
            }
            setStatus('正在保存…');
            Promise.resolve(result).catch(function (err) {
                setStatus('保存失败');
                toast('保存出错：' + (err && err.message ? err.message : err), true);
            });
        } catch (err) {
            setStatus('保存失败');
            toast('保存出错：' + (err && err.message ? err.message : err), true);
        }
    }

    /* ----------------------------------------------------------- 离开页面 */

    function leave() {
        try {
            if (window.parent && window.parent !== window && typeof window.parent.returnurl === 'function') {
                window.parent.returnurl();
                return;
            }
        } catch (e) {
        }
        try {
            if (window.parent && window.parent !== window) {
                window.parent.location.href = cfg.returnUrl;
                return;
            }
            // 作为独立活动页打开时（program.aspx 整页跳转），直接回学案
            window.location.href = cfg.returnUrl;
            return;
        } catch (e) {
        }
        toast('请用页面上方的「返回学案」按钮离开。', true);
    }

    /* ------------------------------------------- 本地草稿 / 多标签 / 离开提醒 */

    function draftKey() {
        return 'voDraft:' + cfg.lid + ':' + cfg.gid + ':' + (cfg.snum || 'me');
    }

    function finishCapture(blob) {
        if (captureTimer) {
            clearTimeout(captureTimer);
            captureTimer = null;
        }
        var resolve = captureResolve;
        captureResolve = null;
        captureMode = false;
        if (resolve) resolve(blob || null);
    }

    /* 触发编辑器的导出逻辑拿当前字节：L.saveFile 会被 install 里的钩子拦截，不会提交 */
    function captureBlob() {
        return new Promise(function (resolve) {
            if (!app || !app.L || !app.L.app) { resolve(null); return; }
            var A = app.L.app;
            var ext = extOf(cfg.fileName) || 'docx';
            var base = cfg.fileName.replace(/\.[^.]+$/, '');
            captureMode = true;
            captureResolve = resolve;
            captureTimer = setTimeout(function () { finishCapture(null); }, 4000);
            try {
                var result;
                if (typeof A.exportAs === 'function') {
                    result = A.exportAs.call(A, ext, base);
                } else if (typeof A.saveAs === 'function') {
                    result = A.saveAs.call(A, ext, cfg.fileName);
                } else {
                    finishCapture(null);
                    return;
                }
                Promise.resolve(result).then(function (maybe) {
                    // 有的应用直接返回 blob，不经 L.saveFile
                    if (captureMode && maybe && typeof maybe.size === 'number' && maybe.size > 0) {
                        finishCapture(maybe);
                    }
                }).catch(function () { finishCapture(null); });
            } catch (e) {
                finishCapture(null);
            }
        });
    }

    function saveDraft() {
        // 暂停保存的标签页不再写草稿，避免把另一个标签页正在用的草稿覆盖掉
        if (!studentCoop || readOnlyTab || !dirty || saving || captureMode) return;
        if (!app || !app.L || !app.L.app) return;
        captureBlob().then(function (blob) {
            if (!blob || !blob.size) return;
            if (blob.size > 2500000) {
                setStatus('文档较大，暂不保存本地草稿');
                return;
            }
            var reader = new FileReader();
            reader.onload = function () {
                try {
                    localStorage.setItem(draftKey(), JSON.stringify({
                        v: baseVersion,
                        t: Date.now(),
                        name: cfg.fileName,
                        data: String(reader.result)
                    }));
                } catch (e) {
                }
            };
            try { reader.readAsDataURL(blob); } catch (e) { }
        });
    }

    function readDraft() {
        try { return JSON.parse(localStorage.getItem(draftKey()) || 'null'); } catch (e) { return null; }
    }

    function clearDraft() {
        try { localStorage.removeItem(draftKey()); } catch (e) { }
    }

    function hideDraftBar() {
        if (draftBar) draftBar.hidden = true;
    }

    function showDraftBar(draft) {
        if (!draftBar || !draft || !draft.data) return;
        var when = new Date(draft.t || Date.now());
        var pad = function (n) { return (n < 10 ? '0' : '') + n; };
        var timeText = pad(when.getMonth() + 1) + '-' + pad(when.getDate()) + ' '
            + pad(when.getHours()) + ':' + pad(when.getMinutes());
        var verText = draft.v > 0 ? '基于第 ' + draft.v + ' 版，' : '';
        if (draftText) {
            draftText.textContent = '检测到本地草稿（' + verText + timeText + ' 自动保存），是否恢复？';
        }
        draftBar.hidden = false;
    }

    function restoreDraft(draft) {
        if (!app || !draft || !draft.data) return;
        setStatus('正在恢复本地草稿…');
        fetch(draft.data).then(function (r) { return r.blob(); }).then(function (blob) {
            var url = URL.createObjectURL(blob);
            feedFile(app, url, draft.name || cfg.fileName, {
                loading: '正在恢复本地草稿…',
                done: '已恢复本地草稿，请检查后点「保存」提交',
                fail: '恢复本地草稿失败',
                after: function () {
                    hideDraftBar();
                    markDirty();
                    setStatus('已恢复本地草稿，请检查后点「保存」提交');
                    setTimeout(function () { try { URL.revokeObjectURL(url); } catch (e) { } }, 5000);
                }
            });
        }).catch(function () {
            toast('恢复本地草稿失败', true);
        });
    }

    if (draftRestore) {
        draftRestore.addEventListener('click', function () {
            var draft = readDraft();
            if (draft) restoreDraft(draft);
            else hideDraftBar();
        });
    }
    if (draftDiscard) {
        draftDiscard.addEventListener('click', function () {
            clearDraft();
            hideDraftBar();
            setStatus('已丢弃本地草稿');
        });
    }

    /* 多标签互锁：同一学生同一组在两个标签页打开时，先打开的那页持有编辑权，
       后打开的页暂停保存；点「在此页接管编辑」可把编辑权抢过来（原标签页 3 秒内降为暂停保存）。
       状态放在 localStorage：{ __o: 持有者 tabId, [tabId]: {t: 最后心跳, b: 打开时间} } */
    var tabsKey = 'voTabs:' + cfg.lid + ':' + cfg.gid + ':' + (cfg.snum || 'me');
    var tabId = 't' + Date.now().toString(36) + Math.random().toString(36).slice(2, 6);
    var tabBorn = Date.now();
    var TAB_TTL = 12000;

    function readTabs() {
        var raw = {};
        try { raw = JSON.parse(localStorage.getItem(tabsKey) || '{}') || {}; } catch (e) { raw = {}; }
        var map = {};
        var now = Date.now();
        Object.keys(raw).forEach(function (key) {
            if (key === '__o') return;
            var val = raw[key];
            var t = (val && typeof val === 'object') ? val.t : val;
            var b = (val && typeof val === 'object' && typeof val.b === 'number') ? val.b : t;
            if (typeof t === 'number' && now - t <= TAB_TTL) map[key] = { t: t, b: b };
        });
        return { map: map, owner: typeof raw.__o === 'string' ? raw.__o : '' };
    }

    function writeTabs(map, owner) {
        var out = { __o: owner || '' };
        Object.keys(map).forEach(function (key) { out[key] = map[key]; });
        try { localStorage.setItem(tabsKey, JSON.stringify(out)); } catch (e) { }
    }

    /* 持有者已退出时按“打开时间最早”选一个，保证多个标签页算出同一个结果 */
    function pickOwner(map) {
        var best = '';
        var bestBorn = 0;
        Object.keys(map).forEach(function (key) {
            var b = map[key].b || 0;
            if (!best || b < bestBorn || (b === bestBorn && key < best)) {
                best = key;
                bestBorn = b;
            }
        });
        return best;
    }

    /* 每 3 秒：登记自己、清理过期标签、确定编辑权归属 */
    function touchTab() {
        var st = readTabs();
        var map = st.map;
        map[tabId] = { t: Date.now(), b: tabBorn };
        var owner = st.owner;
        if (!owner || !map[owner]) owner = pickOwner(map);
        writeTabs(map, owner);
        var others = 0;
        Object.keys(map).forEach(function (key) { if (key !== tabId) others++; });
        applyTabState(owner, others);
        return others;
    }

    function releaseTab() {
        try {
            var st = readTabs();
            delete st.map[tabId];
            writeTabs(st.map, st.owner === tabId ? pickOwner(st.map) : st.owner);
        } catch (e) {
        }
    }

    function takeover() {
        var st = readTabs();
        st.map[tabId] = { t: Date.now(), b: tabBorn };
        writeTabs(st.map, tabId);
        applyTabState(tabId, 1);
        toast('已在本页接管编辑，另一个标签页会暂停保存。');
    }

    function applyTabState(owner, others) {
        if (others <= 0) {
            if (tabWarn) tabWarn.hidden = true;
            setReadOnly(false);
            return;
        }
        if (owner === tabId) {
            // 本页持有编辑权，收起互锁提示
            if (tabWarn) tabWarn.hidden = true;
            setReadOnly(false);
            return;
        }
        setReadOnly(true);
        if (tabWarnText) {
            tabWarnText.textContent = '另一个标签页正在编辑本文档，本页已暂停保存。要在这里继续编辑，请点「在此页接管编辑」。';
        }
        if (tabTakeover) tabTakeover.hidden = false;
        if (tabWarn) tabWarn.hidden = false;
    }

    function setReadOnly(on) {
        if (readOnlyTab === on) return;
        // 交出编辑权前，先把当前未保存的改动留一份本地草稿
        if (on) saveDraft();
        readOnlyTab = on;
        if (on) {
            if (saveBtn) saveBtn.classList.add('is-paused');
            hideDraftBar();
            setStatus('本页暂停保存：另一个标签页正在编辑');
            return;
        }
        if (saveBtn) saveBtn.classList.remove('is-paused');
        setStatus(dirty ? '有未保存的修改' : '已在本页编辑');
        maybeShowDraft();
    }

    /* 本页没有未保存改动时，若存在本地草稿就提示恢复 */
    function maybeShowDraft() {
        if (!studentCoop || readOnlyTab || saving || dirty) return;
        var draft = readDraft();
        if (draft && draft.data) showDraftBar(draft);
    }

    if (tabTakeover) {
        tabTakeover.addEventListener('click', function () {
            takeover();
        });
    }

    /* 断线：把修改留一份本地草稿并提示；恢复后提示可以继续保存 */
    function onOffline(isOffline) {
        var was = offline;
        offline = isOffline;
        clearTimeout(offlineTimer);
        if (isOffline) {
            saveDraft();
            if (offlineText) offlineText.textContent = '网络已断开，修改会暂存在本页，恢复网络后再点「保存」提交。';
            if (offlineBar) offlineBar.hidden = false;
            setStatus('网络已断开，修改暂存在本页');
            return;
        }
        if (!was) return;
        if (offlineText) offlineText.textContent = '网络已恢复，可以继续保存。';
        if (offlineBar) offlineBar.hidden = false;
        offlineTimer = setTimeout(function () { if (offlineBar) offlineBar.hidden = true; }, 4000);
    }

    if (studentCoop) {
        touchTab();
        setInterval(touchTab, 3000);

        // 每 8 秒在“有未保存修改”时留一份本地草稿；保存成功后自动清除
        setInterval(saveDraft, 8000);
        setTimeout(maybeShowDraft, 2500);

        window.addEventListener('beforeunload', function (event) {
            if (!dirty) return;
            saveDraft();
            event.preventDefault();
            event.returnValue = '';
        });
        window.addEventListener('pagehide', releaseTab);

        window.addEventListener('offline', function () { onOffline(true); });
        window.addEventListener('online', function () { onOffline(false); });
        if (navigator.onLine === false) onOffline(true);
    }

    /* ------------------------------------------------------------- 绑定 */

    if (saveBtn) {
        saveBtn.addEventListener('click', function () {
            requestSave();
        });
    }

    /* 「下载原件」只在已有文件时出现 */
    function syncDownload() {
        if (!downloadLink) return;
        downloadLink.style.display = (cfg.hasDoc && cfg.fileUrl) ? '' : 'none';
    }
    syncDownload();

    if (reloadBtn) {
        if (cfg.tplUrl) reloadBtn.title = '放弃当前修改，恢复老师的范例文件';
        reloadBtn.addEventListener('click', function () {
            if (!cfg.tplUrl) {
                window.location.reload();
                return;
            }
            if (!app || !app.L || !app.L.app) {
                toast('编辑器还在加载，请稍后再试。', true);
                return;
            }
            loadTemplate(app);
        });
    }

    if (backBtn) {
        backBtn.addEventListener('click', function () {
            if (dirty && !confirmLeave) {
                confirmLeave = true;
                toast('还有未保存的修改，请先点「保存」。再点一次「返回学案」将放弃这些修改。', true);
                return;
            }
            leave();
        });
    }

    /* 活动说明：外层「嵌入网页」页的双栏说明被收掉了，教师写的要求改在这里看 */
    var helpBtn = document.getElementById('voHelp');
    var helpPanel = document.getElementById('voHelpPanel');
    var helpBody = document.getElementById('voHelpBody');
    var helpClose = document.getElementById('voHelpClose');
    var helpText = cfg.help && cfg.help.replace(/\s|&nbsp;/g, '') ? cfg.help : '';

    if (helpBtn && !helpText) helpBtn.style.display = 'none';

    function showHelp(show) {
        if (!helpPanel) return;
        if (show && !helpText) {
            toast('本活动还没有填写活动说明。');
            return;
        }
        if (show && helpBody) helpBody.innerHTML = helpText;
        helpPanel.hidden = !show;
    }

    if (helpBtn) helpBtn.addEventListener('click', function () { showHelp(true); });
    if (helpClose) helpClose.addEventListener('click', function () { showHelp(false); });
    if (helpPanel) helpPanel.addEventListener('click', function (event) {
        if (event.target === helpPanel) showHelp(false);
    });

    if (frame) frame.addEventListener('load', hookFrame);

    /* 供 collab.js 读取外壳状态、切换版本、弹出提示；放在装配前暴露，保证 collab.js 能取到 */
    window.__voToast = toast;
    window.__voShell = {
        getDirty: function () { return dirty; },
        getVersion: function () { return baseVersion; },
        isCoop: function () { return coop; },
        getWindow: function () { return app; },
        getState: function () { return { dirty: dirty, version: baseVersion, coop: coop, mode: cfg.mode, gid: cfg.gid || 0 }; },
        loadVersion: function (version) {
            if (typeof version === 'number' && version >= 0) {
                baseVersion = version;
                cfg.hasDoc = true;
                syncDownload();
                loadLatest();
            }
        }
    };

    adaptParent();
    hookFrame();
    showMergeNotice();
    showAssignNotice();

    /* 按分工保存并刷新后，用 sessionStorage 带过来提示一次（区域外哪些改动没保存） */
    function showAssignNotice() {
        try {
            var raw = sessionStorage.getItem('voAssignNotice');
            if (!raw) return;
            sessionStorage.removeItem('voAssignNotice');
            var notice = JSON.parse(raw);
            var parts = [];
            if (notice.allowed && notice.allowed.length) {
                parts.push('你的分工区域：' + notice.allowed.join('、'));
            }
            if (notice.ignored > 0) {
                var labels = notice.ignoredLabels || [];
                var list = labels.slice(0, 6).join('、') + (notice.ignored > labels.length ? ' 等' : '');
                parts.push('区域外有 ' + notice.ignored + ' 处修改未保存' + (labels.length ? '（' + list + '）' : ''));
            }
            var text = '已按分工保存（第 ' + notice.version + ' 版）。' + (parts.length ? parts.join('；') : '');
            toast(text, notice.ignored > 0);
        } catch (e) {
        }
    }

    /* 合并后页面会刷新，合并结果（含重叠坐标）用 sessionStorage 带过来提示一次 */
    function showMergeNotice() {
        try {
            var raw = sessionStorage.getItem('voMergeNotice');
            if (!raw) return;
            sessionStorage.removeItem('voMergeNotice');
            var notice = JSON.parse(raw);
            var overlaps = notice.overlaps || [];
            var list = overlaps.slice(0, 6).join('、') + (overlaps.length > 6 ? ' 等' : '');
            toast('已合并保存（第 ' + notice.version + ' 版）。'
                + (overlaps.length
                    ? ('有 ' + overlaps.length + ' 处两人都改过，'
                        + (notice.preferClient ? '已用你的版本：' : '已保留组员版本：') + list)
                    : '你的改动已全部合并。'), overlaps.length > 0);
        } catch (e) {
        }
    }
})();
