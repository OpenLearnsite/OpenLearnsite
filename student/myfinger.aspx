<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master" StylesheetTheme="Student"  AutoEventWireup="true" CodeFile="myfinger.aspx.cs" Inherits="Student_myfinger" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
    <link href="../images/fingering/finger.css" rel="stylesheet" type="text/css" />
    <link href="<%= ResolveUrl("~/student/typeraloud/vendor/vkeyboardhand/vkeyboardhand.css") %>" rel="stylesheet" type="text/css" />
    <style type="text/css">
        /* 允许整页滚动，避免小屏下内容被母版外层 overflow-hidden 裁切 */
        body.student-shell > form > div.min-h-screen { overflow: visible !important; }
        /* 与 mychinese.aspx 一样限制内容宽度并居中 */
        body.student-shell > form > div.min-h-screen > main.flex-1 { max-width:1280px !important; margin-left:auto !important; margin-right:auto !important; }

        /* ===== 与 typeraloud.aspx 一致的 tro-* 外壳 ===== */
        .tro-shell { width:100%; max-width:100%; padding:6px 0 8px; }
        .tro-entries {
            position:fixed; right:10px; top:132px; z-index:60;
            display:flex; flex-direction:column; gap:8px;
            background:rgba(255,255,255,.92); border:1px solid #e2e8f0;
            border-radius:16px; padding:8px; box-shadow:0 6px 18px rgba(15,23,42,.08);
        }
        .tro-entry { display:inline-flex !important; align-items:center; justify-content:center;
            width:48px; height:48px; border-radius:50%; border:1px solid #cbd5e1; background:#fff;
            font-size:12px; font-weight:700; color:#334155; text-decoration:none; }
        .tro-entry.active { background:#fff7ed; border-color:#fdba74; color:#c2410c; box-shadow:0 2px 8px rgba(249,115,22,.16); }
        .tro-entry.en { background:#eff6ff; border-color:#93c5fd; color:#1d4ed8; }
        .tro-entry.py { background:#f0fdf4; border-color:#86efac; color:#15803d; }
        .tro-entry.cn { background:#faf5ff; border-color:#d8b4fe; color:#7e22ce; }
        @media (max-width:1100px){ .tro-entries { position:static; flex-direction:row; padding:6px; margin-bottom:8px; } .tro-entry { width:42px; height:42px; } }

        /* ===== 顶部选项卡：练习台 / 我的进度 / 排行榜（与拼音、中文页一致） ===== */
        .tro-tabs { display:inline-flex; gap:5px; background:#e2e8f0; padding:4px; border-radius:11px; margin-bottom:10px; }
        .tro-tabs button { border:none; background:transparent; padding:7px 18px; border-radius:8px; font-size:13px; font-weight:600; color:#475569; cursor:pointer; }
        .tro-tabs button.active { background:#fff; color:#0f172a; box-shadow:0 1px 3px rgba(15,23,42,.10); }
        .tro-view { display:none; } .tro-view.active { display:block; }

        .tro-card { background:#fff; border:1px solid #e2e8f0; border-radius:14px; padding:18px; margin-bottom:14px; }
        .tro-card h3 { margin:0 0 4px; font-size:15px; color:#0f172a; font-weight:700; }
        .tro-card p.sub { margin:0 0 14px; font-size:13px; color:#64748b; }
        .tro-rank-controls { display:flex; justify-content:space-between; gap:12px; flex-wrap:wrap; margin:14px 0; }
        .tro-rank-list { display:flex; flex-direction:column; gap:8px; }
        .tro-rank-item { display:grid; grid-template-columns:42px 34px minmax(0,1fr) 120px 96px; align-items:center; gap:12px;
            padding:10px 12px; border:1px solid #e2e8f0; border-radius:11px; }
        .tro-rank-item.me { border-color:#93c5fd; background:#f0f9ff; }
        .tro-rank-no { text-align:center; font-weight:700; color:#94a3b8; font-size:15px; }
        .tro-rank-no.t1 { color:#d97706; } .tro-rank-no.t2 { color:#64748b; } .tro-rank-no.t3 { color:#b45309; }
        .tro-avatar { width:32px; height:32px; border-radius:50%; background:#e0e7ff; display:flex; align-items:center; justify-content:center; font-size:13px; font-weight:700; color:#4338ca; }
        .tro-rank-name { font-size:14px; font-weight:600; color:#0f172a; }
        .tro-rank-name small { display:block; font-size:11.5px; color:#94a3b8; font-weight:400; margin-top:2px; }
        .tro-bar-wrap { height:6px; background:#e2e8f0; border-radius:99px; overflow:hidden; }
        .tro-bar { height:100%; background:#22c55e; border-radius:99px; }
        .tro-rank-val { text-align:right; font-size:14px; font-weight:700; color:#0f172a; }
        .tro-rank-val small { font-size:11px; color:#94a3b8; font-weight:400; margin-left:3px; }
        .tro-empty { text-align:center; color:#94a3b8; font-size:13px; padding:26px 0; }
        .tro-note { margin-top:12px; font-size:12.5px; color:#64748b; line-height:1.7; }

        /* ===== 我的进度：按级别分组，每个词表一个色块 ===== */
        .tro-grid { display:grid; grid-template-columns:repeat(2,1fr); gap:12px; }
        @media (max-width:900px){ .tro-grid { grid-template-columns:1fr; } }
        .tro-level { border:1px solid #e2e8f0; border-radius:12px; padding:12px 14px; }
        .tro-level.cur { border-color:#fdba74; background:#fffbf5; }
        .tro-level .hd { display:flex; justify-content:space-between; margin-bottom:8px; }
        .tro-level .hd b { font-size:13.5px; color:#0f172a; }
        .tro-level .hd span { font-size:12px; color:#64748b; }
        .tro-dots { display:grid; grid-template-columns:repeat(12, 1fr); gap:4px; }
        .tro-dot { display:block; height:12px; border-radius:3px; background:#e2e8f0; text-decoration:none; }
        .tro-dot.done { background:#22c55e; }
        .tro-dot.part { background:#f59e0b; }
        .tro-dot.cur { box-shadow:0 0 0 2px #fdba74; }
        .tro-dot:hover { outline:2px solid #93c5fd; }
        .tro-level .ft { margin-top:7px; font-size:11.5px; color:#94a3b8; }
        .tro-legend { display:flex; gap:16px; margin-top:12px; font-size:12px; color:#64748b; flex-wrap:wrap; }
        .tro-legend i { display:inline-block; width:10px; height:10px; border-radius:2px; margin-right:5px; vertical-align:-1px; }
        .tro-more { margin-top:14px; border-top:1px solid #e2e8f0; padding-top:12px; }
        .tro-more summary { cursor:pointer; font-size:13px; color:#475569; font-weight:600; }
        .tro-score { background:#f8fafc; border:1px solid #e2e8f0; border-radius:11px; padding:12px; margin-bottom:10px; }

        /* ===== 4 个 stat-chip 置顶 ===== */
        .ui-stats { display:grid; grid-template-columns:repeat(5,1fr); gap:10px; margin-bottom:8px; }
        .ui-stat { background:#fff; border:1px solid #e2e8f0; border-radius:12px; padding:10px 12px; min-width:0; }
        .ui-stat span { display:block; font-size:11.5px; color:#64748b; margin-bottom:3px; }
        .ui-stat b { font-size:19px; color:#0f172a; font-weight:800; line-height:1.3; display:block; }
        .ui-stat.acc b { color:#16a34a; } .ui-stat.spd b { color:#2563eb; }
        .ui-stat.py b { color:#ea580c; font-size:16px; } .ui-stat.tmr b { color:#d97706; }
        .ui-stat.cd b { color:#7c3aed; }
        .ui-record-tip { margin:0 0 12px; padding:7px 11px; border:1px solid #fde68a; border-radius:10px; background:#fffbeb; font-size:12.5px; color:#92400e; line-height:1.6; }
        .ui-record-tip b { color:#b45309; }
        @media (max-width:900px){ .ui-stats { grid-template-columns:repeat(3,1fr); } }
        @media (max-width:760px){ .ui-stats { grid-template-columns:repeat(2,1fr); } }

        /* ===== 级别选择 / 单词 / 输入区 ===== */
        .ui-pick { display:flex; align-items:center; gap:10px; flex-wrap:wrap; margin-bottom:12px; }
        .ui-pick label { font-size:13px; color:#475569; font-weight:600; }
        .ui-pick select { padding:8px 12px; border:1px solid #cbd5e1; border-radius:8px; background:#fff; font-size:13px; min-width:200px; max-width:100%; }
        .ui-pick-group { display:inline-flex; align-items:center; gap:10px; }
        .ui-btn-link { padding:8px 14px; border:1px solid #fcd34d; background:#fffbeb; border-radius:8px;
                       font-size:12.5px; font-weight:700; color:#b45309; text-decoration:none; cursor:pointer; }
        .wb-progress { display:inline-flex; align-items:center; padding:5px 11px; border-radius:999px; background:#eff6ff;
                       border:1px solid #bfdbfe; color:#1d4ed8; font-size:12.5px; font-weight:700; }
        .wb-done { display:flex; align-items:center; justify-content:center; gap:10px; flex-wrap:wrap; margin-top:8px;
                   padding:10px 12px; border-radius:12px; background:#f0fdf4; border:1px solid #86efac; color:#166534;
                   font-size:13px; font-weight:700; }
        .ui-word { text-align:center; font-size:34px; font-weight:800; color:#1e293b; letter-spacing:4px; margin:6px 0 12px; min-height:44px; word-break:break-word; }
        .ui-py { text-align:center; font-size:18px; font-weight:700; color:#2563eb; min-height:28px; }
        /* 与 mychinese.aspx 一致的紧凑排版：先中文释义提示、再英文单词、再输入框 */
        #inputdiv { width:auto; margin:0; padding:0; }
        #Meanword.meandiv { width:auto; height:auto; margin:0; padding:0; min-height:28px; line-height:28px; font-family:inherit; font-size:18px; font-weight:700; color:#2563eb; letter-spacing:4px; }
        #TextWord.showtxt { height:auto; font-family:inherit; }
        /* 去掉输入框与键盘之间的空白（仅练习台内卡片） */
        .tro-view[data-view="practice"] .tro-card { margin-bottom:0; padding-bottom:8px; }
        #msg { height:auto !important; margin-top:6px !important; }
        #msg:empty { display:none; }
        .ui-kb-block { margin-top:0 !important; }
        /* 固定高度：切词时输入框内容变化不会让整块上下跳 */
        .ui-input-wrap { position:relative; max-width:460px; height:62px; box-sizing:border-box; margin:0 auto;
            background:#eff6ff; border:2px solid #bfdbfe; border-radius:12px; overflow:hidden; }
        #InputWord.ui-input { display:block; width:100%; height:100%; box-sizing:border-box; border:0 !important; background:transparent !important;
            color:#1e293b !important; caret-color:#1e293b; font-size:24px !important; font-weight:bold !important;
            padding:0 12px !important; outline:none; text-align:center; }
        /* 单词着色：颜色与 typing.aspx 完全一致 */
        .typing-ch { color:#94a3b8; }
        .typing-ch.is-current { color:#0f172a; background:#fde68a; border-radius:3px; }
        .typing-ch.is-right { color:#16a34a; }
        .typing-ch.is-wrong { color:#dc2626; background:#fee2e2; border-radius:3px; }
        .ui-hint { margin-top:10px; font-size:12.5px; color:#64748b; line-height:1.7; text-align:center; }
        .ui-hint .no { color:#dc2626; font-weight:700; }

        /* ===== 键盘：裸行，不要边框分块 ===== */
        .ui-kb-block { margin-top:6px; }
        .ui-vk-head { display:flex; align-items:center; justify-content:space-between; gap:10px; flex-wrap:wrap; margin:10px 0 0; }
        .ui-vk-head b { font-size:13px; color:#0f172a; }
        .tro-seg { display:inline-flex; background:#e2e8f0; padding:4px; border-radius:10px; gap:4px; flex-wrap:wrap; }
        .tro-seg button { border:none; background:transparent; padding:7px 16px; border-radius:7px; font-size:13px; font-weight:600; color:#475569; cursor:pointer; }
        .tro-seg button.active { background:#fff; color:#0f172a; box-shadow:0 1px 3px rgba(15,23,42,.1); }
        .ui-vk { border:0 !important; background:transparent !important; padding:0 !important; overflow:hidden; }
        #vkContainer { width:100%; }
        .ui-vk-tip { margin-top:8px; font-size:12px; color:#64748b; line-height:1.7; text-align:center; }
    </style>

<div class="tro-shell">
  <!-- 右侧固定圆形入口：与 typeraloud.aspx 一致 -->
  <div class="tro-entries">
      <a class="tro-entry" href="typeraloud.aspx" title="入门">入门</a>
      <a class="tro-entry en active" href="myfinger.aspx" title="英文">英文</a>
      <a class="tro-entry py" href="mychinese.aspx" title="拼音">拼音</a>
      <a class="tro-entry cn" href="mytype.aspx" title="中文">中文</a>
  </div>

  <div class="tro-tabs">
      <button type="button" class="active" data-tab="practice">练习台</button>
      <button type="button" data-tab="progress">我的进度</button>
      <button type="button" data-tab="rank">排行榜</button>
  </div>

  <!-- ============ 视图 1：练习台 ============ -->
  <div class="tro-view active" data-view="practice">
  <div class="tro-card">
      <div class="ui-pick">
          <label for="modeSelect">练习模式</label>
          <select id="modeSelect" onchange="changeMode(this.value)">
              <option value="random" selected="selected">随机单词</option>
              <option value="bank" id="modeBankOption" disabled="disabled">词库跟打</option>
          </select>
          <span id="randomPick" class="ui-pick-group">
              <label for="levelselect">选择级别</label>
              <select name="ls" id="levelselect" onchange="changelevel()">
                  <option value="0">小学英语</option>
                  <option value="1">中考英语</option>
                  <option value="2">高考英语</option>
                  <option value="3" selected="selected">编程英语</option>
              </select>
          </span>
          <span id="bankPick" class="ui-pick-group" style="display:none">
              <label for="bankselect">选择词库</label>
              <select id="bankselect" onchange="changeBank()"></select>
          </span>
          <span id="wbProgress" class="wb-progress" style="display:none">第 0 / 0 个</span>
      </div>

      <!-- Finger.js 依赖的成绩元素：DOM 全部保留，收进折叠避免默认大块空白 -->
      <details class="tro-more" style="border:1px solid #e2e8f0;border-radius:11px;padding:10px 12px;margin:0 0 12px">
          <summary>本次成绩 · 详细</summary>
          <div class="tro-score" style="margin-top:10px;margin-bottom:0">
              <div id="snum" style="display:none"><%=this.mysnum%></div>
              <div class="letter"></div>
              <div id="lrpe" class="letter"></div>
              <div id="lnum" class="letter"></div>
              <div id="lrig" class="letter text-emerald-400 font-bold"></div>
              <div id="lwrg" class="letter text-red-400 font-bold"></div>
              <div id="wnum" class="letter"></div>
              <div id="lspd" class="letter text-blue-300"></div>
              <div id="wspd" class="letter text-blue-300"></div>
              <div id="lsec" class="letter"></div>
              <div id="weid" class="letter"></div>
              <div class="letter"></div>
              <div id="oldspd" runat="server" class="letter text-yellow-400"></div>
              <div id="timemsg" class="letter text-amber-400"></div>
          </div>
      </details>

      <div class="ui-stats">
          <div class="ui-stat acc"><span>✓ 正确（字母）</span><b id="tbRightStat">0</b></div>
          <div class="ui-stat spd"><span>⚡ 字母速度</span><b id="tbSpeedStat">0</b></div>
          <div class="ui-stat py"><span>🎯 正确率</span><b id="tbAccStat">—</b></div>
          <div class="ui-stat tmr"><span>📚 单词数</span><b id="tbWordStat">0</b></div>
          <div class="ui-stat cd"><span>⏱ 距记录倒计时</span><b id="tbCountdown">60 秒</b></div>
      </div>
      <div class="ui-record-tip" id="tbRecordTip">记录规则：满 1 分钟或累计 50 个字母、正确率 ≥80% 才会记录成绩（每满 1 分钟结算一次）；当前已打 <b>0</b> 个字母。</div>

      <div id="inputdiv" class="text-center">
          <div id="Meanword" class="meandiv ui-py"></div>
          <div id="TextWord" class="showtxt ui-word"></div>
          <div class="ui-input-wrap">
              <input id="InputWord" type="text" class="inputtxt ui-input"
                     onpaste="return false;" ondragenter="return false;" ondrop="return false;"
                     tabindex="0" autocomplete="off" />
          </div>
          <div id="msg" class="text-sm font-bold text-red-500 h-5 mt-3"></div>
          <div id="wbDone" class="wb-done" style="display:none">
              <span id="wbDoneText">本轮词库跟打完成！</span>
              <button type="button" class="ui-btn-link" onclick="restartWordBankRound()">再来一轮</button>
          </div>
      </div>
  </div>

  <div class="ui-kb-block">
      <div id="KbPaneVk">
          <div class="ui-vk"><div id="vkContainer"></div></div>
          <div class="ui-vk-tip">按下哪个键就亮哪个键，伸出的手指 = 当前按下的那根手指；松开即复位。</div>
      </div>
      <div id="KbPaneClassic" style="display:none;overflow:auto">
              <div id="keyboard" style="width:510px;overflow:hidden;margin:0 auto">
<!--第一行-->
	<div class="keyCom" id="keyDHSY">~<br />`</div><div class="keyCom" id="key1">!<br />1</div>
	<div class="keyCom" id="key2">@<br />2</div><div class="keyCom" id="key3">#<br />3</div>
	<div class="keyCom" id="key4">$<br />4</div><div class="keyCom" id="key5">%<br />5</div>
	<div class="keyCom" id="key6">^<br />6</div><div class="keyCom" id="key7">&amp;<br />7</div>
	<div class="keyCom" id="key8">*<br />8</div><div class="keyCom" id="key9">(<br />9</div>
	<div class="keyCom" id="key0">)<br />0</div><div class="keyCom" id="keyJHSX">_<br />-</div>
	<div class="keyCom" id="keyDHJH">+<br />=</div><div class="keyCom" id="keyXXSX">|<br />\</div>
	<div class="key2 keyText">←</div>
<!--第二行-->
	<div class="tab keyText">Tab</div><div class="keyCom" id="keyQ">Q</div>
	<div class="keyCom" id="keyW">W</div><div class="keyCom" id="keyE">E</div>
	<div class="keyCom" id="keyR">R</div><div class="keyCom" id="keyT">T</div>
	<div class="keyCom" id="keyY">Y</div><div class="keyCom" id="keyU">U</div>
	<div class="keyCom" id="keyI">I</div><div class="keyCom" id="keyO">O</div>
	<div class="keyCom" id="keyP">P</div><div class="keyCom" id="keyZKH">{<br />[</div>
	<div class="keyCom" id="keyYKH">}<br />]</div><div class="enterup1 keyText"></div>
<!--第三行-->
	<div class="cap keyText">Caps</div><div class="keyCom" id="keyA">A</div>
	<div class="keyCom" id="keyS">S</div><div class="keyCom" id="keyD">D</div>
	<div class="keyCom" id="keyF">F</div><div class="keyCom" id="keyG">G</div>
	<div class="keyCom" id="keyH">H</div><div class="keyCom" id="keyJ">J</div>
	<div class="keyCom" id="keyK">K</div><div class="keyCom" id="keyL">L</div>
	<div class="keyCom" id="keyFHMH">:<br />;</div><div class="keyCom" id="keyDYSY">"<br />'</div>
	<div class="enterup2 keyText">Enter</div>
<!--第四行-->
	<div class="shift keyText" id="shiftl">Shift</div><div class="keyCom" id="keyZ">Z</div>
	<div class="keyCom" id="keyX">X</div><div class="keyCom" id="keyC">C</div>
	<div class="keyCom" id="keyV">V</div><div class="keyCom" id="keyB">B</div>
	<div class="keyCom" id="keyN">N</div><div class="keyCom" id="keyM">M</div>
	<div class="keyCom" id="keyDHXY">&lt;<br/>,</div><div class="keyCom" id="keyJHDY">&gt;<br />.</div>
	<div class="keyCom" id="keyXXWH">?<br />/</div><div class="shift keyText" id="shiftr">Shift</div>
<!--第五行-->
	<div class="ctrl keyText">Ctrl</div><div class="keymic keyText"></div>
	<div class="alt keyText">Alt</div><div class="space keyText" id="keyKG"></div>
	<div class="alt keyText">Alt</div><div class="keymic keyText"></div><div class="ctrl keyText">Ctrl</div>
              </div>
      </div>
      <div class="ui-vk-head"><b>⌨️ 键盘显示</b>
          <span class="tro-seg" id="KbSeg">
              <button type="button" class="active" data-kb="vk">🖐 手势键盘</button>
              <button type="button" data-kb="classic">⌨️ 经典键盘</button>
          </span>
      </div>
  </div>

  <div class="tro-card" style="margin-top:12px">
      <details class="tro-more" style="border-top:0;margin-top:0;padding-top:0">
          <summary>休闲益智区</summary>
          <div id="gamesDiv" runat="server" class="flex flex-col gap-2 mt-3">
              <asp:HyperLink ID="Hlztype" runat="server" NavigateUrl="~/ztype/index.html" Target="_blank"
                  CssClass="w-full flex justify-center py-2 text-sm bg-white border border-indigo-300 text-indigo-600 font-medium rounded-lg hover:bg-indigo-50 transition duration-300 shadow-sm">🚀 太空打字游戏</asp:HyperLink>
              <asp:HyperLink ID="Hlbox" runat="server" NavigateUrl="~/sokoban/index.aspx" Target="_blank"
                  CssClass="w-full flex justify-center py-2 text-sm bg-white border border-indigo-300 text-indigo-600 font-medium rounded-lg hover:bg-indigo-50 transition duration-300 shadow-sm">📦 推箱子游戏</asp:HyperLink>
              <asp:HyperLink ID="Hlwuziqi" runat="server" NavigateUrl="~/wuziqi/index.aspx" Target="_blank"
                  CssClass="w-full flex justify-center py-2 text-sm bg-white border border-indigo-300 text-indigo-600 font-medium rounded-lg hover:bg-indigo-50 transition duration-300 shadow-sm">🤖 AI 五子棋</asp:HyperLink>
          </div>
      </details>
  </div>

  <div id="victory" style="display:none" class="w-full mt-4 flex justify-center">
      <img src="../js/images/v.gif" class="w-24 h-auto drop-shadow-md" alt="Victory"/>
  </div>
  </div><!-- /视图 1：练习台 -->

  <!-- ============ 视图 2：我的进度（按级别分组，一个词表一个色块） ============ -->
  <div class="tro-view" data-view="progress">
      <div class="tro-card">
          <h3>词库进度 · 共 <span id="TroTotal">0</span> 个词表</h3>
          <p class="sub" id="TroProgressSummary">正在读取进度…</p>
          <div class="tro-grid" id="TroGrid"></div>
          <div class="tro-legend">
              <span><i style="background:#22c55e"></i>已通过</span>
              <span><i style="background:#f59e0b"></i>学习中</span>
              <span><i style="background:#e2e8f0"></i>未开始</span>
          </div>
          <div class="tro-note">
              词库跟打中，本词表所有单词打完一轮即算通过；点色块可直接跳到该词表继续练习。
              进度按学号记录，换电脑也能接上。
          </div>
      </div>
  </div>

  <!-- ============ 视图 3：排行榜 ============ -->
  <div class="tro-view" data-view="rank" data-rank-mod="english">
      <div class="tro-card">
          <h3>英文打字 · 英雄榜</h3>
          <p class="sub">速度取自英文打字成绩表 Pfinger，按字母/分统计，同一学生取最好成绩；与其他模块口径不同，单独展示。</p>
          <div class="tro-rank-controls">
              <div class="tro-seg" id="tbScopeSeg">
                  <button type="button" class="active" data-scope="class">班级</button>
                  <button type="button" data-scope="grade">年级</button>
              </div>
          </div>
          <div class="tro-rank-controls"><div class="tro-seg" id="tbMetricSeg"></div></div>
          <div class="tro-rank-list" id="tbList"><div class="tro-empty">加载中…</div></div>
          <div class="tro-note" id="tbNote"></div>
          <div class="tro-more">
              <details>
                  <summary>原榜入口</summary>
                  <div style="margin-top:10px">
                      <asp:HyperLink ID="HLfinger" runat="server" NavigateUrl="~/student/allfinger.aspx" Target="_blank"
                          CssClass="ui-btn-link">👑 英文输入英雄榜（原页）</asp:HyperLink>
                  </div>
              </details>
          </div>
      </div>
  </div>
</div>

    <div id="tempdiv" style="display:none"></div>

    <script src="../js/jquery-1.8.2.min.js" type="text/javascript"></script>
    <script src="../js/Finger.js?v=20261219" type="text/javascript"></script>
    <script src="<%= ResolveUrl("~/student/typeraloud/vendor/vkeyboardhand/vkeyboardhand.umd.js") %>?v=131" type="text/javascript"></script>
    <script src="../js/vkreal.js?v=136" type="text/javascript"></script>
    <script src="../js/typeboard.js?v=2" type="text/javascript"></script>
    <script type="text/javascript">
    (function ($) {
        // 手势键盘 / 经典键盘切换（与 mychinese.aspx 一致）
        $('#KbSeg button').on('click', function () {
            var m = $(this).attr('data-kb');
            $('#KbSeg button').removeClass('active'); $(this).addClass('active');
            $('#KbPaneVk').toggle(m === 'vk');
            $('#KbPaneClassic').toggle(m === 'classic');
            if (m === 'classic') $('#keyboard').show();
        });

        // ===== 经典键盘：与 js/typing.js 同一口径（keyIdOf / highlightKey / clearKey） =====
        // 停用 Finger.js 自带的 showKey，避免两套高亮互相覆盖
        if (typeof window.showKey === 'function') window.showKey = function () { };
        var lastKeyId = '';

        function isSpaceChar(c) {
            return c === ' ' || c === '\t' || c === '\r' || c === '\n' || c === '\u3000';
        }
        function normText(s) {
            if (!s) return '';
            var src = String(s), out = '';
            for (var i = 0; i < src.length; i++) {
                if (!isSpaceChar(src.charAt(i))) out += src.charAt(i);
            }
            return out;
        }
        function keyIdOf(ch) {
            if (!ch) return '';
            return /^[a-zA-Z0-9]$/.test(ch) ? ('key' + ch.toUpperCase()) : '';
        }
        function highlightKey(ch) {
            var id = keyIdOf(ch);
            if (!id) return;
            if (lastKeyId) {
                var old = document.getElementById(lastKeyId);
                if (old) old.style.backgroundImage = 'url(../images/fingering/keycom.gif)';
            }
            var el = document.getElementById(id);
            if (el) {
                el.style.backgroundImage = 'url(../images/fingering/keycom2.gif)';
                lastKeyId = id;
            }
        }
        function clearKey() {
            if (!lastKeyId) return;
            var el = document.getElementById(lastKeyId);
            if (el) el.style.backgroundImage = 'url(../images/fingering/keycom.gif)';
            lastKeyId = '';
        }

        // ===== 下一个待输入字母：词中高亮 + 手势键盘提前亮键 =====
        var hintChar = null;

        function charToVkKey(ch) {
            if (ch === undefined || ch === null || ch === '') return null;
            if (ch === ' ') return 'space';
            var map = {
                ';': 'semicolon', "'": 'quote', ',': 'comma', '.': 'dot', '/': 'slash',
                '-': 'minus', '=': 'equal', '[': 'left-center-bracket', ']': 'right-center-bracket',
                '\\': 'backslash', '`': 'tilda'
            };
            var lower = ch.toLowerCase();
            return map[lower] || lower;
        }
        function clearVkHint() {
            hintChar = null;
            if (window.__vkReal && window.__vkReal.reset) {
                try { window.__vkReal.reset(); } catch (e) { }
            }
        }
        // 单词整体重绘：未打=淡灰，待打=黄底黑字，打对=绿，打错=红字粉底
        var lastWordSig = null;
        function renderWord() {
            var word = window.TypeWord || '';
            var typed = $('#InputWord').val() || '';
            var sig = word + '\u0001' + typed;
            if (sig === lastWordSig) return;
            lastWordSig = sig;
            var tw = document.getElementById('TextWord');
            if (!tw) return;
            var frag = document.createDocumentFragment();
            for (var i = 0; i < word.length; i++) {
                var ch = word.charAt(i);
                var cls = 'typing-ch';
                if (i < typed.length) cls += (typed.charAt(i) === ch) ? ' is-right' : ' is-wrong';
                else if (i === typed.length) cls += ' is-current';
                var span = document.createElement('span');
                span.className = cls;
                span.textContent = (ch === ' ') ? '\u00A0' : ch;
                frag.appendChild(span);
            }
            tw.innerHTML = '';
            tw.appendChild(frag);
        }

        function updateHint() {
            // 先按 typing.aspx 的四态重绘单词
            renderWord();
            var word = window.TypeWord || '';
            var raw = $('#InputWord').val() || '';
            var target = normText(word);
            var typed = normText(raw);
            if (!target || typed.length >= target.length) {
                clearKey();
                if (hintChar) clearVkHint();
                return;
            }
            var next = target.charAt(typed.length);
            // 经典键盘：与 typing.aspx 一样，只对字母/数字提前亮键
            highlightKey(next);
            // 手势键盘：点亮下一个键并显示手指
            if (next !== hintChar) {
                clearVkHint();
                hintChar = next;
                var key = charToVkKey(next);
                if (key && window.__vkReal && window.__vkReal.press) {
                    try { window.__vkReal.press(key); } catch (e) { }
                }
            }
        }
        $('#InputWord').on('keyup', function () { window.setTimeout(updateHint, 0); });
        // 渲染即刷新：词库加载完、换级别、Finger.js 重绘后立刻跟上（对齐 typing.js 的 updateKeyHint）
        (function () {
            var tw = document.getElementById('TextWord');
            if (tw && window.MutationObserver) {
                new MutationObserver(function () { window.setTimeout(updateHint, 0); })
                    .observe(tw, { childList: true, characterData: true, subtree: true });
            }
        })();

        // 顶部 stat-chip 只读现有成绩元素，不干预 Finger.js 的出词与判分
        function num(sel, keep) {
            var t = $.trim($(sel).text());
            if (!t) return '';
            var m = t.match(keep ? /[0-9.]+%?/ : /[0-9]+/);
            return m ? m[0] : '';
        }
        function sync() {
            var r = num('#lrig'); if (r) $('#tbRightStat').text(r);
            var s = num('#lspd', true); if (s) $('#tbSpeedStat').text(s);
            var a = num('#lrpe', true); if (a) $('#tbAccStat').text(a);
            var w = num('#wnum'); if (w) $('#tbWordStat').text(w);
            updateHint();
        }
        setInterval(sync, 600); sync();
    })(jQuery);
    </script>
    <script type="text/javascript">
    (function () {
        var BANK_API = 'FingerBankHandler.ashx';
        var COURSE_API = 'typecourse.ashx';
        var EnBank = {
            mode: 'random', lists: [], byId: {}, currentId: null,
            title: '', words: [], meanings: [], index: 0, total: 0,
            progress: {}, listsLoaded: false
        };
        var progressLoaded = false;
        var progressDirty = {};
        var progressSaveTimer = null;
        window.__enBankMode = 'random';

        function el(id) { return document.getElementById(id); }
        function escHtml(s) {
            return String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;')
                .replace(/>/g, '&gt;').replace(/"/g, '&quot;');
        }
        function pad2(n) { n = parseInt(n, 10); return (n > 0 && n < 10) ? ('0' + n) : (n > 0 ? String(n) : ''); }

        /* ---------- 词库进度：服务端 TypeCourseProgress（mod=en） ---------- */
        function recProgress(id) {
            id = String(id);
            if (!EnBank.progress[id] || typeof EnBank.progress[id] !== 'object') {
                EnBank.progress[id] = { done: 0, best: 0 };
            }
            return EnBank.progress[id];
        }
        function loadServerProgress(cb) {
            if (progressLoaded) { if (cb) cb(); return; }
            var finished = false;
            function fin(txt) {
                if (finished) return;
                finished = true;
                try {
                    var d = JSON.parse(txt || '');
                    if (d && d.ok && d.items) {
                        for (var i = 0; i < d.items.length; i++) {
                            var it = d.items[i];
                            if (!it || !it.cid) continue;
                            if (it.mod && it.mod !== 'en') continue;
                            var r = recProgress(it.cid);
                            if (it.done && !r.done) r.done = 1;
                            if ((it.best || 0) > (r.best || 0)) r.best = it.best || 0;
                        }
                    }
                } catch (e) { }
                progressLoaded = true;
                renderEnProgress();
                if (cb) cb();
            }
            fetch(COURSE_API + '?action=get&mod=en&t=' + Date.now(), { credentials: 'same-origin' })
                .then(function (r) { return r.text(); })
                .then(fin)
                .catch(function () { fin(''); });
        }
        function saveProgress(useBeacon) {
            if (progressSaveTimer) { clearTimeout(progressSaveTimer); progressSaveTimer = null; }
            var items = [];
            for (var id in progressDirty) {
                if (!progressDirty.hasOwnProperty(id)) continue;
                var p = EnBank.progress[id];
                if (!p) continue;
                items.push({ cid: parseInt(id, 10), done: p.done ? 1 : 0, pos: 0, best: p.best || 0 });
            }
            progressDirty = {};
            if (!items.length) return;
            var body = JSON.stringify({ mod: 'en', items: items });
            if (useBeacon && navigator.sendBeacon) {
                try {
                    if (navigator.sendBeacon(COURSE_API + '?action=save',
                        new Blob([body], { type: 'application/json' }))) return;
                } catch (e) { }
            }
            try {
                fetch(COURSE_API + '?action=save', {
                    method: 'POST', credentials: 'same-origin',
                    headers: { 'Content-Type': 'application/json' }, body: body
                }).catch(function () { });
            } catch (e2) { }
        }
        function markProgressDirty(id) {
            if (id === undefined || id === null) return;
            progressDirty[String(id)] = true;
            if (progressSaveTimer) clearTimeout(progressSaveTimer);
            progressSaveTimer = setTimeout(function () { progressSaveTimer = null; saveProgress(false); }, 1000);
        }
        function touchBankProgress(id, index, total, completed) {
            if (!id || !(total > 0)) return;
            var p = recProgress(id);
            var changed = false;
            if (completed) {
                if (!p.done) { p.done = 1; changed = true; }
                if (p.best !== 100) { p.best = 100; changed = true; }
            } else {
                var pct = Math.floor((index || 0) * 100 / total);
                if (pct < 0) pct = 0;
                if (pct > 100) pct = 100;
                if (pct > (p.best || 0)) { p.best = pct; changed = true; }
            }
            if (changed) {
                markProgressDirty(id);
                renderEnProgress();
                if (completed) saveProgress(false);
            }
        }
        function renderEnProgress() {
            var grid = el('TroGrid');
            if (!grid) return;
            var lists = EnBank.lists || [];
            var totalEl = el('TroTotal');
            if (totalEl) totalEl.textContent = String(lists.length);
            var sumEl = el('TroProgressSummary');
            if (!EnBank.listsLoaded) {
                grid.innerHTML = '<div class="tro-empty">正在读取词库…</div>';
                if (sumEl) sumEl.textContent = '正在读取进度…';
                return;
            }
            if (!lists.length) {
                grid.innerHTML = '<div class="tro-empty">当前没有可跟打的英文词库，老师可能尚未开放词库。</div>';
                if (sumEl) sumEl.textContent = '暂无可练习的词表';
                return;
            }
            var groups = [], map = {}, i, j;
            for (i = 0; i < lists.length; i++) {
                var b = lists[i], k = String(b.level);
                if (!map[k]) {
                    map[k] = { title: b.levelTitle || ('第' + b.level + '级'), items: [] };
                    groups.push(map[k]);
                }
                map[k].items.push(b);
            }
            var total = 0, allDone = 0, allPart = 0, html = '';
            for (i = 0; i < groups.length; i++) {
                var gr = groups[i], dn = 0, pt = 0, dots = '', isCur = false;
                for (j = 0; j < gr.items.length; j++) {
                    var it = gr.items[j], st = EnBank.progress[String(it.id)];
                    var d1 = !!(st && st.done), p1 = (!d1 && st && (st.best || 0) > 0);
                    if (d1) dn++; else if (p1) pt++;
                    var cur = (EnBank.currentId && String(EnBank.currentId) === String(it.id));
                    if (cur) isCur = true;
                    var cls = 'tro-dot' + (d1 ? ' done' : (p1 ? ' part' : '')) + (cur ? ' cur' : '');
                    var tip = pad2(it.lesson) + ' ' + it.title + ' · '
                        + (d1 ? '已通过' : (p1 ? ('学习中 ' + (st.best || 0) + '%') : '未开始'));
                    dots += '<a class="' + cls + '" href="myfinger.aspx?bank=' + encodeURIComponent(it.id)
                        + '" title="' + escHtml(tip) + '"></a>';
                }
                total += gr.items.length; allDone += dn; allPart += pt;
                html += '<div class="tro-level' + (isCur ? ' cur' : '') + '">'
                    + '<div class="hd"><b>' + escHtml(gr.title) + '</b><span>已通过 ' + dn + ' / ' + gr.items.length + '</span></div>'
                    + '<div class="tro-dots">' + dots + '</div>'
                    + '<div class="ft">' + (pt > 0 ? ('学习中 ' + pt + ' 个词表') : (isCur ? '当前练习的词表' : '点色块可直接跳到该词表'))
                    + '</div></div>';
            }
            grid.innerHTML = html;
            if (sumEl) {
                var pct = total > 0 ? Math.round(allDone * 100 / total) : 0;
                var s = '共 ' + total + ' 个词表，已通过 ' + allDone + ' 个（' + pct + '%）';
                if (allPart > 0) s += ' · 学习中 ' + allPart + ' 个';
                var curList = EnBank.currentId ? EnBank.byId[EnBank.currentId] : null;
                if (curList) s += '　｜　当前：' + pad2(curList.lesson) + ' ' + (curList.title || '');
                sumEl.textContent = s;
            }
        }
        function queryBankId() {
            var m = /[?&]bank=([^&]+)/i.exec(window.location.search || '');
            if (!m) return 0;
            var v = parseInt(decodeURIComponent(m[1]), 10);
            return v > 0 ? v : 0;
        }
        function setModeUi() {
            var bank = EnBank.mode === 'bank';
            el('randomPick').style.display = bank ? 'none' : 'inline-flex';
            el('bankPick').style.display = bank ? 'inline-flex' : 'none';
            el('wbProgress').style.display = bank ? 'inline-flex' : 'none';
            if (!bank) el('wbDone').style.display = 'none';
        }
        function updateProgress() {
            var box = el('wbProgress');
            if (!box) return;
            if (!EnBank.total) { box.textContent = '第 0 / 0 个'; return; }
            if (EnBank.finished) box.textContent = '已完成 ' + EnBank.total + ' / ' + EnBank.total + ' 个';
            else box.textContent = '第 ' + (EnBank.index + 1) + ' / ' + EnBank.total + ' 个';
        }

        function buildBankOptions() {
            var sel = el('bankselect');
            sel.innerHTML = '';
            var lastLevel = null, group = null;
            for (var i = 0; i < EnBank.lists.length; i++) {
                var b = EnBank.lists[i];
                if (b.level !== lastLevel) {
                    group = document.createElement('optgroup');
                    group.label = b.levelTitle || ('第' + b.level + '级');
                    sel.appendChild(group);
                    lastLevel = b.level;
                }
                var opt = document.createElement('option');
                opt.value = b.id;
                var label = b.title || ('词表' + b.lesson);
                opt.textContent = label + '（' + (b.count || 0) + ' 个单词）';
                group.appendChild(opt);
            }
        }

        function loadBankLists() {
            fetch(BANK_API + '?action=lists&t=' + Date.now(), { credentials: 'same-origin' })
                .then(function (r) { return r.json(); })
                .then(function (d) {
                    if (!d || !d.ok) throw new Error(d && d.msg ? d.msg : '词库读取失败');
                    EnBank.lists = d.lists || [];
                    EnBank.byId = {};
                    for (var i = 0; i < EnBank.lists.length; i++) EnBank.byId[EnBank.lists[i].id] = EnBank.lists[i];
                    var opt = el('modeBankOption');
                    if (opt) {
                        opt.disabled = EnBank.lists.length === 0;
                        opt.textContent = EnBank.lists.length ? '词库跟打' : '词库跟打（暂无可用词库）';
                    }
                    if (EnBank.lists.length) buildBankOptions();
                    EnBank.listsLoaded = true;
                    renderEnProgress();
                    // 支持从「我的进度」色块跳转：myfinger.aspx?bank=词表ID 直接进入词库跟打
                    var initialId = queryBankId();
                    if (initialId && EnBank.byId[initialId]) {
                        var modeSel = el('modeSelect');
                        if (modeSel) modeSel.value = 'bank';
                        EnBank.mode = 'bank';
                        window.__enBankMode = 'bank';
                        EnBank.currentId = initialId;
                        setModeUi();
                        var bs = el('bankselect');
                        if (bs) bs.value = String(initialId);
                        renderEnProgress();
                        loadBank(initialId);
                    }
                })
                .catch(function (e) {
                    var opt = el('modeBankOption');
                    if (opt) { opt.disabled = true; opt.textContent = '词库跟打（暂无可用词库）'; }
                    EnBank.listsLoaded = true;
                    renderEnProgress();
                });
        }

        function loadBank(id) {
            id = Number(id) || 0;
            if (!id) return;
            EnBank.currentId = id;
            EnBank.finished = false;
            EnBank.index = 0;
            EnBank.total = 0;
            EnBank.words = [];
            EnBank.meanings = [];
            el('wbDone').style.display = 'none';
            renderEnProgress();
            var msg = el('msg');
            if (msg) msg.textContent = '正在加载词库…';
            var input = document.getElementById('InputWord');
            if (input) { input.disabled = true; input.value = ''; }
            fetch(BANK_API + '?action=words&id=' + id + '&t=' + Date.now(), { credentials: 'same-origin' })
                .then(function (r) { return r.json(); })
                .then(function (d) {
                    if (EnBank.mode !== 'bank' || EnBank.currentId !== id) return;
                    if (!d || !d.ok) throw new Error(d && d.msg ? d.msg : '词表读取失败');
                    var ws = d.words || [];
                    if (!ws.length) throw new Error('这个词表还没有单词');
                    for (var i = 0; i < ws.length; i++) {
                        EnBank.words.push(ws[i].w);
                        EnBank.meanings.push(ws[i].m || '');
                    }
                    EnBank.title = d.title || '';
                    EnBank.total = EnBank.words.length;
                    EnBank.index = 0;
                    if (msg) msg.textContent = '';
                    if (input) { input.disabled = false; input.value = ''; }
                    updateProgress();
                    if (typeof window.startWordBankRound === 'function') {
                        window.startWordBankRound(EnBank.words, EnBank.meanings);
                    }
                })
                .catch(function (e) {
                    if (msg) msg.textContent = (e && e.message) ? e.message : '词表读取失败';
                    if (input) input.disabled = true;
                });
        }

        window.changeMode = function (val) {
            var modeSel = el('modeSelect');
            if (val === 'bank') {
                if (!EnBank.lists.length) {
                    var msg = el('msg');
                    if (msg) msg.textContent = '老师暂未开放英文词库，请先用随机单词练习。';
                    if (modeSel) modeSel.value = 'random';
                    return;
                }
                EnBank.mode = 'bank';
                window.__enBankMode = 'bank';
                setModeUi();
                if (!EnBank.currentId) EnBank.currentId = EnBank.lists[0].id;
                if (el('bankselect').options.length) el('bankselect').value = EnBank.currentId;
                loadBank(EnBank.currentId);
            } else {
                EnBank.mode = 'random';
                window.__enBankMode = 'random';
                if (typeof window.stopWordBankRound === 'function') window.stopWordBankRound();
                var finished = el('wbDone'); if (finished) finished.style.display = 'none';
                var input = document.getElementById('InputWord');
                if (input) { input.disabled = false; input.value = ''; }
                var m = el('msg'); if (m) m.textContent = '';
                setModeUi();
                if (typeof window.NewWords === 'function') window.NewWords();
            }
        };

        window.changeBank = function () {
            if (EnBank.mode !== 'bank') return;
            var id = Number(el('bankselect').value) || 0;
            if (id) loadBank(id);
        };

        window.restartWordBankRound = function () {
            if (EnBank.mode !== 'bank' || !EnBank.words.length) return;
            EnBank.finished = false;
            EnBank.index = 0;
            enHideDone();
            var input = document.getElementById('InputWord');
            if (input) { input.disabled = false; input.value = ''; input.focus(); }
            var m = el('msg'); if (m) m.textContent = '';
            updateProgress();
            if (typeof window.startWordBankRound === 'function') {
                window.startWordBankRound(EnBank.words, EnBank.meanings);
            }
        };

        function enHideDone() {
            var d = el('wbDone'); if (d) d.style.display = 'none';
        }

        window.onWordBankProgress = function (index, total) {
            EnBank.index = index || 0;
            EnBank.total = total || 0;
            EnBank.finished = false;
            updateProgress();
            if (EnBank.mode === 'bank' && EnBank.currentId && EnBank.total > 0) {
                touchBankProgress(EnBank.currentId, EnBank.index, EnBank.total, false);
            }
        };

        window.onWordBankRoundComplete = function () {
            EnBank.finished = true;
            EnBank.index = EnBank.total;
            updateProgress();
            if (EnBank.currentId && EnBank.total > 0) {
                touchBankProgress(EnBank.currentId, EnBank.total, EnBank.total, true);
            }
            var done = el('wbDone');
            var text = el('wbDoneText');
            if (text) text.textContent = (EnBank.title ? '本轮「' + EnBank.title + '」完成！' : '本轮词库跟打完成！');
            if (done) done.style.display = 'flex';
            var input = document.getElementById('InputWord');
            if (input) { input.value = ''; input.disabled = true; }
        };

        // 「我的进度」选项卡：切过去时拉取服务端进度并重绘
        var ptab = document.querySelector ? document.querySelector('.tro-tabs button[data-tab="progress"]') : null;
        if (ptab && ptab.addEventListener) {
            ptab.addEventListener('click', function () { renderEnProgress(); loadServerProgress(); }, false);
        }
        window.addEventListener('beforeunload', function () {
            for (var k in progressDirty) {
                if (progressDirty.hasOwnProperty(k)) { saveProgress(true); return; }
            }
        }, false);

        setModeUi();
        renderEnProgress();
        loadServerProgress();
        loadBankLists();
    })();
    </script>
</asp:Content>
