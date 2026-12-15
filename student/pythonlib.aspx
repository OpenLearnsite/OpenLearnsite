<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pythonlib.aspx.cs" Inherits="Student_pythonlib" ResponseEncoding="utf-8" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta charset="utf-8" />
    <title></title>
    <link href="../code/css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../code/turtle.css" rel="stylesheet" type="text/css" />
    <link href="../js/toolbar-buttons.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        /* 全屏编辑：收起说明与输出，只留编辑器 */
        body.py-full .description { display: none; }
        body.py-full .right { display: none; }
        body.py-full .left { width: 100%; }
        #output { white-space: pre-wrap; word-break: break-word; }
        #pylib-tip { padding: 8px 20px; color: #94a3b8; font-size: 13px; background: #252d30; }
        /* 运行出图后页面会向下滚动，工具栏固定在右上角，始终能看到并点击「返回学案」 */
        #sideby {
            position: fixed;
            top: 12px;
            right: 24px;
            z-index: 2147483000;
        }
        @media (max-width: 720px) {
            #sideby { right: 8px; }
        }
        /* 输出区改为正常分栏并内部滚动，避免运行后盖住右侧代码 */
        body.py-lib .main { overflow: hidden; }
        body.py-lib .description { width: 22%; min-width: 260px; }
        body.py-lib .left { width: auto; flex: 1 1 auto; min-width: 0; }
        body.py-lib .right { width: 38%; min-width: 320px; max-width: 480px; margin-left: 8px; height: 100%; }
        body.py-lib #result { position: static; width: auto; height: 100%; }
        body.py-lib #output {
            width: auto;
            height: 100%;
            box-sizing: border-box;
            overflow-y: auto;
            font-size: 14px;
            line-height: 1.6;
        }
        /* 窄屏隐藏左侧说明，优先保证代码区和输出区 */
        @media (max-width: 1100px) {
            body.py-lib .description { display: none; }
            body.py-lib .right { width: 40%; min-width: 240px; max-width: 400px; }
        }
    </style>
</head>
<body class="py-lib">
    <div class="banner">
        <i class="fa fa-codepen"></i> <a id="title"><%=Titles %></a>
    </div>
    <div class="main">
        <div class="description">
            <div id="content">
                <%=Mcontents %>
            </div>
        </div>
        <div class="left" id="editor"></div>
        <div class="right">
            <div id="result">
                <pre id="output"></pre>
            </div>
        </div>
    </div>

    <div id="sideby" class="py-toolbar">
        <button type="button" onclick="runCode()" class="py-toolbar__btn">
            <i class="fa fa-play-circle" aria-hidden="true"></i><span>运行代码</span></button>
        <button type="button" onclick="saveWork()" class="py-toolbar__btn py-toolbar__btn--secondary">
            <i class="fa fa-save" aria-hidden="true"></i><span>保存作品</span></button>
        <button type="button" onclick="toggleFull()" class="py-toolbar__btn py-toolbar__btn--neutral">
            <i class="fa fa-expand" aria-hidden="true"></i><span>全屏编辑</span></button>
        <button type="button" id="btnCloseFig" onclick="closeFigures()" class="py-toolbar__btn py-toolbar__btn--neutral" style="display:none">
            <i class="fa fa-times-circle" aria-hidden="true"></i><span>关闭图表</span></button>
        <button type="button" onclick="backToCourse()" class="py-toolbar__btn py-toolbar__btn--neutral">
            <i class="fa fa-reply" aria-hidden="true"></i><span>返回学案</span></button>
    </div>

    <script src="../code/build/src/ace.js" type="text/javascript"></script>
    <script src="../flowchart/pyodide-loader.js?v=20261202" type="text/javascript"></script>
    <script type="text/javascript">
        window.__PYLIB_CFG = {
            id: '<%= Id %>',
            title: '<%= Js(Titles) %>',
            packages: <%= PackagesJson %>,
            code: '<%= Js(StarterCode) %>',
            saveUrl: '<%= SaveUrl %>',
            backUrl: '<%= BackUrl %>'
        };
    </script>
    <script type="text/javascript">
        (function () {
            var CFG = window.__PYLIB_CFG || {};
            var outEl = document.getElementById('output');
            var running = false;

            var editor = ace.edit('editor');
            editor.setTheme('ace/theme/monokai');
            editor.getSession().setMode('ace/mode/python');
            editor.setFontSize(17);
            editor.setOptions({ showPrintMargin: false, wrap: true });
            editor.setValue(CFG.code || '', -1);

            function out(text) {
                outEl.textContent += text;
                outEl.scrollTop = outEl.scrollHeight;
            }
            function outLine(text) { out((text == null ? '' : text) + '\n'); }
            function outReset() { outEl.textContent = ''; }
            function tick(ms) { return new Promise(function (r) { setTimeout(r, ms || 0); }); }

            // matplotlib 图窗由 Pyodide 后端直接追加到 body，这里记录并支持关闭
            var figRoots = [];
            function collectFigures(before) {
                var added = [];
                var kids = document.body.children;
                for (var i = 0; i < kids.length; i++) {
                    var el = kids[i];
                    if (before.indexOf(el) < 0 && el.querySelector && el.querySelector('.mpl-toolbar')) added.push(el);
                }
                return added;
            }
            function showFigButton() {
                var btn = document.getElementById('btnCloseFig');
                if (btn) btn.style.display = figRoots.length ? '' : 'none';
            }
            function clearFigures() {
                figRoots.forEach(function (el) { if (el && el.parentNode) el.parentNode.removeChild(el); });
                figRoots = [];
                showFigButton();
            }
            window.closeFigures = function () {
                clearFigures();
                window.scrollTo({ top: 0, behavior: 'smooth' });
                try { editor.focus(); } catch (e) { }
            };

            var pyRT = null;
            function getRuntime() {
                if (pyRT) return pyRT;
                if (!window.FCPythonLoader) return null;
                pyRT = window.FCPythonLoader.createPythonRuntime({
                    base: '../pyodide/',
                    packages: CFG.packages || [],
                    log: function (m) { outLine(m); },
                    onStdout: function (t) { out(t); },
                    onStderr: function (t) { out(t); }
                });
                return pyRT;
            }

            // 打开页面就静默预加载，学生第一次运行时不用再等
            setTimeout(function () {
                var rt = getRuntime();
                if (!rt) { outLine('✗ 没有找到 Pyodide 加载器（flowchart/pyodide-loader.js）'); return; }
                rt.ensure().catch(function (e) {
                    outLine('✗ 扩展库预加载失败：' + ((e && e.message) || e));
                });
            }, 300);

            window.runCode = async function () {
                if (running) return;
                var code = editor.getValue();
                if (!code || !code.trim()) { outReset(); outLine('✗ 代码是空的'); return; }
                var rt = getRuntime();
                if (!rt) { outLine('✗ 没有找到 Pyodide 加载器'); return; }

                running = true;
                outReset();
                clearFigures();
                outLine('⏳ 正在准备运行环境…');
                await tick(30);
                var before = Array.prototype.slice.call(document.body.children);
                try {
                    var py = await rt.ensure();
                    outLine('▶ 正在运行，请稍候…');
                    await tick(0);
                    var ns = py.globals.get('dict')();
                    ns.set('_fc_code', code);
                    try {
                        await py.runPythonAsync(window.FCPythonLoader.pyRunnerSrc(), { globals: ns });
                        outLine('—— 运行结束 ——');
                    } finally {
                        try { ns.destroy(); } catch (e2) { }
                    }
                } catch (e) {
                    var msg = String((e && e.message) || e);
                    if (window.FCPythonLoader) {
                        msg = window.FCPythonLoader.cleanTrace(window.FCPythonLoader.pruneTrace(msg));
                    }
                    outLine('✗ ' + msg);
                    outLine('—— 程序出错，已停止 ——');
                } finally {
                    figRoots = collectFigures(before);
                    showFigButton();
                    running = false;
                }
            };

            function makeCover(title) {
                var c = document.createElement('canvas');
                c.width = 800; c.height = 450;
                var g = c.getContext('2d');
                g.fillStyle = '#0f172a'; g.fillRect(0, 0, 800, 450);
                g.fillStyle = '#38bdf8'; g.font = 'bold 40px sans-serif';
                g.fillText(title || 'Python', 60, 130);
                g.fillStyle = '#94a3b8'; g.font = '22px monospace';
                g.fillText('Python · Pyodide', 60, 190);
                return new Promise(function (resolve) { c.toBlob(resolve, 'image/png'); });
            }

            window.saveWork = async function () {
                if (running) return;
                var code = editor.getValue();
                if (!code || !code.trim()) { alert('代码是空的，先写点内容再保存'); return; }
                try {
                    var blob = await makeCover(CFG.title);
                    var fd = new FormData();
                    fd.append('cover', blob, 'cover.png');
                    fd.append('codefile', window.btoa(encodeURIComponent(code)));
                    fd.append('codedict', '');
                    fd.append('pass', '0');
                    var res = await fetch(CFG.saveUrl, { method: 'POST', body: fd });
                    var text = await res.text();
                    alert(text || '保存完成');
                } catch (e) {
                    alert('保存失败：' + ((e && e.message) || e));
                }
            };

            window.toggleFull = function () {
                document.body.classList.toggle('py-full');
                editor.resize();
            };

            window.backToCourse = function () {
                location.href = CFG.backUrl || 'program.aspx';
            };
        })();
    </script>
</body>
</html>
