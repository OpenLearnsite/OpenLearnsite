<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pyworkrun.aspx.cs" Inherits="Teacher_pyworkrun" ResponseEncoding="utf-8" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta charset="utf-8" />
    <title></title>
    <style type="text/css">
        html, body { margin: 0; padding: 0; height: 100%; background: #0f172a; color: #e2e8f0; font-family: "Microsoft YaHei", Arial, sans-serif; }
        .bar { display: flex; align-items: center; justify-content: space-between; gap: 12px; padding: 10px 14px; background: #1e293b; border-bottom: 1px solid #334155; }
        .bar .who { font-size: 13px; color: #cbd5e1; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
        .bar .who b { color: #7dd3fc; font-size: 15px; margin-right: 8px; }
        .bar button { border: 0; border-radius: 8px; padding: 8px 16px; background: #2563eb; color: #fff; font-size: 14px; font-weight: 700; cursor: pointer; }
        .bar button:disabled { background: #475569; cursor: default; }
        .bar .status { font-size: 12px; color: #94a3b8; margin-left: 10px; }
        #editor { height: 52vh; width: 100%; }
        #output { height: 32vh; margin: 0; padding: 10px 14px; overflow: auto; font-family: Consolas, "Courier New", monospace; font-size: 13px; line-height: 1.6; color: #e2e8f0; background: #111827; border-top: 1px solid #334155; white-space: pre-wrap; word-break: break-word; }
        #output .sys { color: #94a3b8; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="bar">
            <div class="who"><b><%=H(StudentName) %></b><%=H(Titles) %></div>
            <div>
                <button type="button" id="btnRun" onclick="runCode()">▶ 运行</button>
                <span class="status" id="status">准备中…</span>
            </div>
        </div>
        <div id="editor"></div>
        <pre id="output"></pre>
    </form>

    <script src="../code/build/src/ace.js" type="text/javascript"></script>
    <script src="../flowchart/pyodide-loader.js?v=20261202" type="text/javascript"></script>
    <script type="text/javascript">
        window.__PYRUN_CFG = {
            code: '<%= Js(StarterCode) %>',
            packages: <%= PackagesJson %>
        };
    </script>
    <script type="text/javascript">
        (function () {
            var CFG = window.__PYRUN_CFG || {};
            var outEl = document.getElementById('output');
            var statusEl = document.getElementById('status');
            var btn = document.getElementById('btnRun');
            var running = false;

            var editor = ace.edit('editor');
            editor.setTheme('ace/theme/monokai');
            editor.getSession().setMode('ace/mode/python');
            editor.setFontSize(16);
            editor.setOptions({ showPrintMargin: false, wrap: true });
            editor.setValue(CFG.code || '', -1);

            function out(text) {
                outEl.textContent += text;
                outEl.scrollTop = outEl.scrollHeight;
            }
            function outLine(text) { out((text == null ? '' : text) + '\n'); }
            function setStatus(text) { statusEl.textContent = text || ''; }

            var rt = null;
            function getRuntime() {
                if (rt) return rt;
                if (!window.FCPythonLoader) return null;
                rt = window.FCPythonLoader.createPythonRuntime({
                    base: '../pyodide/',
                    packages: CFG.packages || [],
                    log: function (m) { outLine(m); },
                    onStdout: function (t) { out(t); },
                    onStderr: function (t) { out(t); }
                });
                return rt;
            }

            window.runCode = async function () {
                if (running) return;
                var code = editor.getValue();
                if (!code || !code.trim()) { outEl.textContent = ''; outLine('✗ 作品代码是空的'); return; }
                var r = getRuntime();
                if (!r) { outLine('✗ 没有找到 Pyodide 加载器'); return; }

                running = true;
                btn.disabled = true;
                outEl.textContent = '';
                setStatus('加载引擎与库…');
                try {
                    var py = await r.ensure();
                    setStatus('运行中…');
                    var ns = py.globals.get('dict')();
                    ns.set('_fc_code', code);
                    try {
                        await py.runPythonAsync(window.FCPythonLoader.pyRunnerSrc(), { globals: ns });
                        outLine('—— 运行结束 ——');
                        setStatus('运行结束');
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
                    setStatus('运行出错');
                } finally {
                    running = false;
                    btn.disabled = false;
                }
            };

            // 打开即自动运行一次，教师直接看到效果
            setTimeout(function () {
                if (!window.FCPythonLoader) {
                    outLine('✗ 没有找到 Pyodide 加载器（flowchart/pyodide-loader.js）');
                    setStatus('加载器缺失');
                    return;
                }
                window.runCode();
            }, 300);
        })();
    </script>
</body>
</html>
