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

    var app = null;          // 应用页面的 window
    var dirty = false;       // 有未保存修改
    var baseMtime = cfg.mtime || '';
    var needForce = false;   // 上一次保存因文件被别处改过而失败
    var confirmLeave = false;
    var saving = false;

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
            setStatus(cfg.mode === 'preview' ? '教师预览模式（不能保存）' : '编辑器已就绪，点「保存」提交');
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
            if (ready || ++tries > 60) {
                setTimeout(done, 250);
                return;
            }
            setTimeout(step, 100);
        })();
    }

    function markDirty() {
        if (cfg.mode === 'preview') return;
        if (!dirty) setStatus('有未保存的修改');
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
        fetch(url, { credentials: 'same-origin' })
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
                        setStatus(words.done);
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
        if (needForce) url += '&force=1';
        else if (baseMtime) url += '&base=' + encodeURIComponent(baseMtime);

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
                    dirty = false;
                    needForce = false;
                    cfg.hasDoc = true;
                    syncDownload();
                    baseMtime = result.mtime || '';
                    var kb = result.size > 0 ? Math.max(1, Math.round(result.size / 1024)) : 0;
                    setStatus('已保存 ' + (result.time || '') + (kb ? '　' + kb + 'KB' : '') + (result.score > 0 ? ('　得分 ' + result.score) : ''));
                    if (!kb) {
                        toast('保存接口没有返回文件大小，请确认是否真的写入成功。', true);
                    } else {
                        toast(result.score > 0 ? ('已保存（' + kb + 'KB），本次得分 ' + result.score) : ('已保存（' + kb + 'KB）'));
                    }
                    return true;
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
                setStatus('保存失败');
                toast('网络异常，保存失败，请重试。', true);
                return false;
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

    adaptParent();
    hookFrame();
})();
