<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master" StylesheetTheme="Student" AutoEventWireup="true" CodeFile="typing.aspx.cs" Inherits="Student_typing" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
    <link href="../images/fingering/finger.css" rel="stylesheet" type="text/css" />
    <link href="../js/css/tailwind-utilities-2.2.19.min.css" rel="stylesheet" />

    <style type="text/css">
        .typing-page { max-width: 1180px; margin: 0 auto; padding: 18px 16px 40px; }
        .typing-head { display: flex; flex-wrap: wrap; align-items: center; gap: 12px; margin-bottom: 14px; }
        .typing-title { font-size: 22px; font-weight: 700; color: #0f172a; margin: 0; }
        .typing-chip { display: inline-flex; align-items: center; padding: 4px 10px; border-radius: 999px; background: #e0f2fe; color: #0c4a6e; font-size: 13px; font-weight: 600; }
        .typing-chip--goal { background: #fef3c7; color: #92400e; }
        .typing-head-actions { margin-left: auto; display: flex; gap: 8px; }
        .typing-btn { display: inline-flex; align-items: center; justify-content: center; gap: 6px; padding: 8px 14px; border-radius: 10px; border: 1px solid #cbd5e1; background: #fff; color: #334155; font-size: 14px; cursor: pointer; }
        .typing-btn:hover { background: #f1f5f9; }
        .typing-btn--primary { border: 0; background: #2563eb; color: #fff; font-weight: 700; }
        .typing-btn--primary:hover { background: #1d4ed8; }
        .typing-btn--primary:disabled { opacity: .6; cursor: wait; }
        .typing-btn--primary.is-ready { background: #16a34a; animation: typingReadyPulse 1.2s ease-in-out infinite; }
        .typing-btn--primary.is-ready:hover { background: #15803d; }
        @keyframes typingReadyPulse {
            0%, 100% { box-shadow: 0 0 0 0 rgba(22, 163, 74, .55); }
            50% { box-shadow: 0 0 0 8px rgba(22, 163, 74, 0); }
        }
        .typing-body { display: grid; grid-template-columns: minmax(0, 1fr) 268px; gap: 16px; align-items: start; }
        .typing-card { background: #fff; border: 1px solid #e2e8f0; border-radius: 14px; padding: 18px; }
        .typing-stage { min-height: 320px; }
        .typing-hint { color: #64748b; font-size: 13px; line-height: 1.7; margin: 0 0 10px; }
        /* 输入法 / 大小写 快捷键提示条 */
        .typing-kbtip { display: flex; align-items: flex-start; gap: 10px; margin: 0 0 14px; padding: 11px 14px; border-radius: 12px; font-size: 14px; line-height: 1.85; }
        .typing-kbtip-icon { flex: 0 0 auto; width: 30px; height: 30px; border-radius: 9px; display: inline-flex; align-items: center; justify-content: center; font-size: 16px; font-weight: 800; background: #fff; border: 1px solid #94a3b8; border-bottom-width: 2px; }
        .typing-kbtip-body { min-width: 0; }
        .typing-kbtip-body strong { display: block; font-weight: 700; font-size: 15px; margin-bottom: 2px; }
        .typing-kbtip--en { background: #eef2ff; border: 1px solid #c7d2fe; border-left: 5px solid #4f46e5; color: #312e81; }
        .typing-kbtip--cn { background: #fff7ed; border: 1px solid #fed7aa; border-left: 5px solid #ea580c; color: #7c2d12; }
        .typing-kbtip--en .typing-kbtip-icon { border-color: #a5b4fc; color: #4338ca; }
        .typing-kbtip--cn .typing-kbtip-icon { border-color: #fdba74; color: #c2410c; }
        .typing-kbtip kbd { display: inline-block; padding: 1px 7px; margin: 0 1px; border-radius: 6px; background: #fff; border: 1px solid #94a3b8; border-bottom-width: 2px; font-family: Consolas, "Courier New", monospace; font-size: 13px; font-weight: 700; color: #334155; white-space: nowrap; }
        .typing-kbtip--en kbd { border-color: #a5b4fc; color: #4338ca; }
        .typing-kbtip--cn kbd { border-color: #fdba74; color: #c2410c; }
        #promptNote { min-height: 30px; text-align: center; font-size: 18px; line-height: 1.5; font-weight: 600; color: #0ea5e9; margin-bottom: 6px; }
        .typing-note-label { display: inline-block; margin-right: 8px; padding: 2px 8px; border-radius: 999px; background: #f1f5f9; color: #64748b; font-size: 12px; font-weight: 500; vertical-align: middle; }
        #promptText { min-height: 90px; padding: 14px 16px; border-radius: 12px; background: #f8fafc; border: 1px solid #e2e8f0; font-size: 26px; line-height: 1.7; letter-spacing: 1px; word-break: break-word; }
        /* 单词 / 词语题型：显示框内容居中，与上方"汉语意思 / 拼音提示"对齐；短文仍左对齐便于逐行跟读 */
        #promptText.is-centered { text-align: center; }
        .typing-ch { color: #94a3b8; }
        .typing-ch.is-current { color: #0f172a; background: #fde68a; border-radius: 3px; }
        .typing-ch.is-right { color: #16a34a; }
        .typing-ch.is-wrong { color: #dc2626; background: #fee2e2; border-radius: 3px; }
        .typing-all-done { color: #16a34a; font-size: 20px; }
        #typingInput { width: 100%; margin-top: 14px; padding: 12px 14px; border: 2px solid #cbd5e1; border-radius: 10px; font-size: 20px; line-height: 1.6; resize: vertical; outline: none; }
        #typingInput:focus { border-color: #2563eb; box-shadow: 0 0 0 4px rgba(37, 99, 235, .12); }
        .typing-msg { min-height: 22px; margin-top: 10px; font-size: 14px; color: #64748b; }
        .typing-msg.is-error { color: #dc2626; font-weight: 600; }
        .typing-input-tip { margin-top: 6px; font-size: 12px; color: #94a3b8; }
        .typing-stats { position: sticky; top: 12px; }
        .typing-stats-list { list-style: none; margin: 0 0 14px; padding: 0; }
        .typing-stats-list li { display: flex; justify-content: space-between; gap: 8px; padding: 7px 0; border-bottom: 1px dashed #e2e8f0; font-size: 14px; color: #475569; }
        .typing-stats-list li strong { color: #0f172a; }
        .typing-stats-title { font-size: 15px; font-weight: 700; color: #0f172a; margin: 0 0 8px; }
        .typing-keypad-wrap { margin-top: 16px; overflow-x: auto; }
        #typingKeyPad { width: 510px; overflow: hidden; margin: 0 auto; }
        .typing-mission { margin-top: 16px; }
        .typing-mission-head { display: flex; justify-content: space-between; align-items: center; margin-bottom: 8px; }
        .typing-mission-body { font-size: 15px; line-height: 1.85; color: #334155; max-height: 420px; overflow: auto; }
        .typing-result { margin-top: 16px; border: 1px solid #bbf7d0; background: #f0fdf4; }
        .typing-result-title { font-size: 17px; font-weight: 700; color: #166534; margin: 0 0 10px; }
        .typing-result-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(150px, 1fr)); gap: 10px; }
        .typing-result-item { background: #fff; border: 1px solid #dcfce7; border-radius: 10px; padding: 10px 12px; }
        .typing-result-item span { display: block; font-size: 12px; color: #64748b; margin-bottom: 4px; }
        .typing-result-item strong { font-size: 20px; color: #0f172a; }
        .typing-result-msg { margin: 12px 0 0; font-size: 14px; color: #166534; }
        .typing-result-actions { margin-top: 12px; display: flex; gap: 10px; }
        .typing-alert { margin-top: 12px; padding: 12px 14px; border-radius: 10px; background: #fef2f2; border: 1px solid #fecaca; color: #b91c1c; font-size: 15px; }
        /* 打字页专注模式：隐藏母版页顶部导航，避免切换页面打断打字 */
        .stud-topbar { display: none !important; }
        @media (max-width: 900px) {
            .typing-body { grid-template-columns: minmax(0, 1fr); }
            .typing-stats { position: static; }
            #promptText { font-size: 22px; }
        }
    </style>

    <div class="typing-page">
        <div class="typing-head">
            <h1 class="typing-title"><%= ActivityTitle %></h1>
            <span class="typing-chip"><%= ModeName %></span>
            <% if (LastScoreText != "") { %><span class="typing-chip typing-chip--goal"><%= LastScoreText %></span><% } %>
            <div class="typing-head-actions">
                <button type="button" id="btnMission" class="typing-btn">学案说明</button>
                <a class="typing-btn" href="program.aspx?lid=<%= Request.QueryString["lid"] %>">返回学案</a>
            </div>
        </div>

        <% if (TaskJson == "null") { %>
        <div class="typing-card">
            <div class="typing-alert"><%= ModeHint %></div>
        </div>
        <% } else { %>

        <div class="typing-body">
            <section class="typing-card typing-stage">
                <p class="typing-hint"><%= ModeHint %></p>
                <% if (NeedPinyin) { %>
                <div class="typing-kbtip typing-kbtip--cn">
                    <span class="typing-kbtip-icon" aria-hidden="true">中</span>
                    <div class="typing-kbtip-body">
                        <strong>怎么调出中文输入法？</strong>
                        按 <kbd>Ctrl</kbd> + <kbd>空格</kbd> 在中／英文输入之间切换（最常用）；
                        按 <kbd>Ctrl</kbd> + <kbd>Shift</kbd> 轮流切换电脑里安装的多个输入法；
                        很多输入法按一下 <kbd>Shift</kbd> 就能临时切换中英文。
                        打字前请先切到中文输入法，再看下方拼音提示选字。
                    </div>
                </div>
                <% } else { %>
                <div class="typing-kbtip typing-kbtip--en">
                    <span class="typing-kbtip-icon" aria-hidden="true">A</span>
                    <div class="typing-kbtip-body">
                        <strong>怎么切换英文大小写？</strong>
                        要连续打大写字母，按 <kbd>Caps Lock</kbd> 打开大写锁定（键盘右上角指示灯亮，再按一次关闭）；
                        只打一个大写字母时，按住 <kbd>Shift</kbd> 不放，再按对应的字母键即可。
                        输入前请确认已切到英文状态（<kbd>Ctrl</kbd> + <kbd>空格</kbd> 可切换）。
                    </div>
                </div>
                <% } %>
                <div id="promptNote"></div>
                <div id="promptText"></div>
                <textarea id="typingInput" rows="2" spellcheck="false" autocomplete="off"
                    onpaste="return false;" ondragenter="return false;" ondrop="return false;"
                    oncontextmenu="return false;"></textarea>
                <div class="typing-input-tip" id="typingInputTip">光标放入下方输入框后即可开始，禁止粘贴；打完请点右侧「完成并提交成绩」。</div>
                <div class="typing-msg" id="typingMsg"></div>
                <div class="typing-keypad-wrap" id="typingKeyPad">
                    <div id="keyboard">
                        <div class="keyCom" id="keyDHSY">~<br />`</div><div class="keyCom" id="key1">!<br />1</div>
                        <div class="keyCom" id="key2">@<br />2</div><div class="keyCom" id="key3">#<br />3</div>
                        <div class="keyCom" id="key4">$<br />4</div><div class="keyCom" id="key5">%<br />5</div>
                        <div class="keyCom" id="key6">^<br />6</div><div class="keyCom" id="key7">&amp;<br />7</div>
                        <div class="keyCom" id="key8">*<br />8</div><div class="keyCom" id="key9">(<br />9</div>
                        <div class="keyCom" id="key0">)<br />0</div><div class="keyCom" id="keyJHSX">_<br />-</div>
                        <div class="keyCom" id="keyDHJH">+<br />=</div><div class="keyCom" id="keyXXSX">|<br />\</div>
                        <div class="key2 keyText">←</div>
                        <div class="tab keyText">Tab</div><div class="keyCom" id="keyQ">Q</div>
                        <div class="keyCom" id="keyW">W</div><div class="keyCom" id="keyE">E</div>
                        <div class="keyCom" id="keyR">R</div><div class="keyCom" id="keyT">T</div>
                        <div class="keyCom" id="keyY">Y</div><div class="keyCom" id="keyU">U</div>
                        <div class="keyCom" id="keyI">I</div><div class="keyCom" id="keyO">O</div>
                        <div class="keyCom" id="keyP">P</div><div class="keyCom" id="keyZKH">{<br />[</div>
                        <div class="keyCom" id="keyYKH">}<br />]</div><div class="enterup1 keyText"></div>
                        <div class="cap keyText">Caps</div><div class="keyCom" id="keyA">A</div>
                        <div class="keyCom" id="keyS">S</div><div class="keyCom" id="keyD">D</div>
                        <div class="keyCom" id="keyF">F</div><div class="keyCom" id="keyG">G</div>
                        <div class="keyCom" id="keyH">H</div><div class="keyCom" id="keyJ">J</div>
                        <div class="keyCom" id="keyK">K</div><div class="keyCom" id="keyL">L</div>
                        <div class="keyCom" id="keyFHMH">:<br />;</div><div class="keyCom" id="keyDYSY">"<br />'</div>
                        <div class="enterup2 keyText">Enter</div>
                        <div class="shift keyText" id="shiftl">Shift</div><div class="keyCom" id="keyZ">Z</div>
                        <div class="keyCom" id="keyX">X</div><div class="keyCom" id="keyC">C</div>
                        <div class="keyCom" id="keyV">V</div><div class="keyCom" id="keyB">B</div>
                        <div class="keyCom" id="keyN">N</div><div class="keyCom" id="keyM">M</div>
                        <div class="keyCom" id="keyDHXY">&lt;<br />,</div><div class="keyCom" id="keyJHDY">&gt;<br />.</div>
                        <div class="keyCom" id="keyXXWH">?<br />/</div><div class="shift keyText" id="shiftr">Shift</div>
                        <div class="ctrl keyText">Ctrl</div><div class="keymic keyText"></div>
                        <div class="alt keyText">Alt</div><div class="space keyText" id="keyKG"></div>
                        <div class="alt keyText">Alt</div><div class="keymic keyText"></div><div class="ctrl keyText">Ctrl</div>
                    </div>
                </div>
            </section>

            <aside class="typing-card typing-stats">
                <h2 class="typing-stats-title">实时统计</h2>
                <ul class="typing-stats-list">
                    <li><span>进度（字）</span><strong id="statProgress">0 / 0</strong></li>
                    <li><span>完成率</span><strong id="statCompletion">0%</strong></li>
                    <li><span>正确率</span><strong id="statAccuracy">0%</strong></li>
                    <li><span>错误字数</span><strong id="statWrong">0 字</strong></li>
                    <li><span>速度</span><strong id="statSpeed">0 字/分</strong></li>
                    <li><span>用时</span><strong id="statTime">0 秒</strong></li>
                    <li><span>剩余时间</span><strong id="statCountdown">不限时</strong></li>
                    <li><span>目标速度</span><strong id="statGoal">未设置</strong></li>
                </ul>
                <button type="button" id="btnFinish" class="typing-btn typing-btn--primary" style="width:100%;">完成并提交成绩</button>
                <div class="typing-input-tip">打完（或限时结束）后请点击上方按钮提交，成绩不会自动上传；没打完也可以提交，成绩按完成率折算。</div>
            </aside>
        </div>

        <section id="typingResult" class="typing-card typing-result" hidden="hidden">
            <h2 class="typing-result-title">成绩已提交</h2>
            <div class="typing-result-grid">
                <div class="typing-result-item"><span>学分（0~10）</span><strong id="resScore">0</strong></div>
                <div class="typing-result-item"><span>速度</span><strong id="resSpeed">0</strong></div>
                <div class="typing-result-item"><span>正确率</span><strong id="resAccuracy">0 %</strong></div>
                <div class="typing-result-item"><span>完成率</span><strong id="resCompletion">0 %</strong></div>
                <div class="typing-result-item"><span>完成字数</span><strong id="resTyped">0 / 0</strong></div>
                <div class="typing-result-item"><span>用时</span><strong id="resTime">0 秒</strong></div>
                <div class="typing-result-item"><span>是否达标</span><strong id="resPass">—</strong></div>
            </div>
            <p class="typing-result-msg" id="resMessage"></p>
            <p class="typing-result-msg" id="resRank"></p>
            <div class="typing-result-actions">
                <button type="button" id="btnAgain" class="typing-btn" style="display:none;">换一篇再练</button>
                <a class="typing-btn typing-btn--primary" href="program.aspx?lid=<%= Request.QueryString["lid"] %>">返回学案</a>
            </div>
        </section>

        <% } %>

        <section id="typingMission" class="typing-card typing-mission" hidden="hidden">
            <div class="typing-mission-head">
                <h2 class="typing-stats-title">学案说明</h2>
            </div>
            <div class="typing-mission-body"><%= MissionContent %></div>
        </section>
    </div>

    <script type="text/javascript">
        window.__typingTask = <%= TaskJson %>;
    </script>
    <script src="../js/jquery-1.8.2.min.js" type="text/javascript"></script>
    <% if (NeedPinyin) { %><script src="../js/pydic.js" type="text/javascript"></script><% } %>
    <script src="../js/typing.js?v=20261126" type="text/javascript"></script>
</asp:Content>
