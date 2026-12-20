<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master"  StylesheetTheme="Student" AutoEventWireup="true" CodeFile="mytype.aspx.cs" Inherits="Student_mytype" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
    <link href="../js/Typer.css" rel="stylesheet" type="text/css" />
    <link href="../images/fingering/finger.css" rel="stylesheet" type="text/css" />
    <link href="<%= ResolveUrl("~/student/typeraloud/vendor/vkeyboardhand/vkeyboardhand.css") %>" rel="stylesheet" type="text/css" />
    <style type="text/css">
    /* ===== 与 typeraloud.aspx 完全一致的 tro-* 外壳（单栏 tab 视图） ===== */
    /* typeraloud/style.css 里有 main{max-width:1280px;margin:0 auto}；本页不引整份样式表，
       只补这一条限宽，避免整页被拉成 1594px 全宽 */
    body.student-shell > form > div.min-h-screen > main.flex-1 { max-width:1280px !important; margin-left:auto !important; margin-right:auto !important; }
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

    .tro-tabs { display:inline-flex; gap:5px; background:#e2e8f0; padding:4px; border-radius:11px; margin-bottom:10px; }
    .tro-tabs button { border:none; background:transparent; padding:7px 18px; border-radius:8px; font-size:13px; font-weight:600; color:#475569; cursor:pointer; }
    .tro-tabs button.active { background:#fff; color:#0f172a; box-shadow:0 1px 3px rgba(15,23,42,.10); }
    .tro-view { display:none; } .tro-view.active { display:block; }
    .tro-card { background:#fff; border:1px solid #e2e8f0; border-radius:14px; padding:18px; margin-bottom:14px; }
    .tro-card h3 { margin:0 0 4px; font-size:15px; color:#0f172a; font-weight:700; }
    .tro-card p.sub { margin:0 0 14px; font-size:13px; color:#64748b; }
    .tro-seg { display:inline-flex; background:#e2e8f0; padding:4px; border-radius:10px; gap:4px; flex-wrap:wrap; }
    .tro-seg button { border:none; background:transparent; padding:7px 16px; border-radius:7px; font-size:13px; font-weight:600; color:#475569; cursor:pointer; }
    .tro-seg button.active { background:#fff; color:#0f172a; box-shadow:0 1px 3px rgba(15,23,42,.1); }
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

    /* ===== 正确 / 速度 / 拼音 / 倒计时：置顶 4 个白底 stat-chip ===== */
    .ui-stats { display:grid; grid-template-columns:repeat(4,1fr); gap:10px; margin-bottom:12px; }
    .ui-stat { background:#fff; border:1px solid #e2e8f0; border-radius:12px; padding:10px 12px; min-width:0; }
    .ui-stat span { display:block; font-size:11.5px; color:#64748b; margin-bottom:3px; }
    .ui-stat-val { width:100%; border:0 !important; background:transparent !important; padding:0 !important; margin:0 !important;
                   font-size:19px !important; font-weight:800 !important; line-height:1.3; outline:none; box-shadow:none !important; }
    .ui-stat.acc .ui-stat-val { color:#16a34a !important; }
    .ui-stat.spd .ui-stat-val { color:#2563eb !important; }
    .ui-stat.py  .ui-stat-val { color:#ea580c !important; font-size:16px !important; }
    .ui-stat.tmr .ui-stat-val { color:#d97706 !important; }
    @media (max-width:760px){ .ui-stats { grid-template-columns:repeat(2,1fr); } }

    /* ===== 本课进度条（练习台顶部，跟着当前范文走） ===== */
    .tc-lesson { display:flex; align-items:center; gap:10px; margin:-2px 0 12px; flex-wrap:wrap; }
    .tc-lesson .bar { flex:1; min-width:180px; max-width:420px; height:7px; background:#e2e8f0; border-radius:99px; overflow:hidden; }
    .tc-lesson .bar i { display:block; height:100%; width:0; background:#22c55e; border-radius:99px; transition:width .25s; }
    .tc-lesson span { font-size:12px; color:#64748b; font-weight:600; }

    /* ===== 我的进度：按「册」分组，每课一个色块（对齐 typeraloud 的进度页） ===== */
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

    /* ===== 底部轻提示（完成本课 / 进入下一课，不用 alert 打断） ===== */
    .tc-toast { position:fixed; left:50%; bottom:26px; transform:translateX(-50%); z-index:99;
        background:#0f172a; color:#fff; font-size:13.5px; font-weight:600; padding:11px 18px;
        border-radius:11px; box-shadow:0 8px 24px rgba(15,23,42,.25); opacity:0; transition:opacity .22s;
        pointer-events:none; max-width:86vw; text-align:center; }
    .tc-toast.on { opacity:1; }

    /* ===== 范文下拉 + 覆盖式蓝色输入区 ===== */
    .ui-pick { display:flex; align-items:center; gap:10px; flex-wrap:wrap; margin-bottom:12px; }
    .ui-pick label { font-size:13px; color:#475569; font-weight:600; }
    .ui-pick select { padding:8px 12px; border:1px solid #cbd5e1; border-radius:8px; background:#fff; font-size:13px; min-width:260px; max-width:100%; }
    .ui-pick .ghost { padding:8px 12px; border:1px solid #cbd5e1; background:#f8fafc; border-radius:8px; font-size:12.5px; color:#475569; cursor:pointer; }
    .ui-pick .tt { font-size:14px; font-weight:700; color:#0f172a; }
    .ui-cover-wrap { position:relative; }
    #Tcontent.ui-cover, #InputText.ui-cover-input {
        font-family:"PingFang SC","Microsoft YaHei",Arial,sans-serif !important;
        font-size:19px !important; line-height:1.75 !important; letter-spacing:2px !important;
        padding:14px 16px !important; white-space:pre-wrap !important; word-break:break-all !important;
        box-sizing:border-box !important; width:100% !important; text-align:left !important;
    }
    /* 主题 CSS 给 .typecontent 加了 max-width:800px + margin:0 auto（宽屏会压成 800px 居中，
       而透明输入框是全宽，覆盖式输入必然错位）→ 必须显式压掉 */
    #Tcontent.ui-cover { position:relative; background:#eff6ff !important; border:1px solid #bfdbfe !important;
                         border-radius:12px; min-height:150px; color:#0f172a !important; cursor:text;
                         max-width:none !important; margin:0 !important; float:none !important; }
    #InputText.ui-cover-input { position:absolute; left:0; top:0; height:100%; min-height:150px;
        background:transparent !important; border:1px solid transparent !important; color:transparent !important;
        caret-color:#2563eb; resize:none; outline:none; overflow:hidden; z-index:2; }
    /* placeholder 不受 color:transparent 影响，会与原文叠字，必须单独压掉 */
    #InputText.ui-cover-input::placeholder { color:transparent !important; opacity:0 !important; }
    #Tcontent .truechar  { color:#94a3b8; }
    #Tcontent .typechar  { border-bottom:2px solid #93c5fd; }
    #Tcontent .falsechar { background:#fee2e2 !important; color:#dc2626 !important; border-radius:3px; font-weight:700; }
    /* 当前该打的字：蓝块高亮（效果图 ui-cur） */
    #Tcontent .cur-char  { background:#3b82f6 !important; color:#fff !important; border-radius:3px; box-shadow:0 0 0 2px #93c5fd; }
    /* 正在输入的拼音字母回显：绝对定位小气泡，水平方向跟着当前待打的字（光标）走。
       绝对定位 → 不占文档流，内容变化/显隐都不会把下方蓝色区上下推，天然不抖。 */
    .ui-echo { position:absolute; top:-32px; left:0; z-index:6; display:inline-flex; align-items:center;
               height:28px; min-width:52px; box-sizing:border-box; max-width:100%;
               padding:3px 10px; background:#dbeafe; border:1px solid #93c5fd;
               color:#1d4ed8; border-radius:7px; font-size:13px; font-weight:700; letter-spacing:1px;
               overflow:hidden; white-space:nowrap; box-shadow:0 2px 6px rgba(30,64,175,.12); }
    .ui-echo.off { visibility:hidden; }   /* 只切可见性，绝不改 display / 高度 → 不抖 */
    #TypeEchoText { overflow:hidden; text-overflow:ellipsis; }
    /* 蓝色区高度固定 + 给上方气泡留 36px：重绘换行时整块不会跳 */
    .ui-cover-wrap { min-height:170px; margin-top:36px; }
    /* 暂停：未打的字（当前字蓝块 + 剩余原文）看不见，已打的字照常可见 */
    #Tcontent.paused .cur-char, #Tcontent.paused .rest { visibility:hidden !important; }
    #PauseMask { position:absolute; left:0; right:0; top:0; bottom:0; z-index:4; display:none;
                 align-items:center; justify-content:center; background:rgba(239,246,255,.92);
                 border-radius:12px; pointer-events:none; font-size:16px; font-weight:800;
                 color:#1d4ed8; letter-spacing:2px; }
    #PauseMask.on { display:flex; }
    .ui-btn-pause { padding:8px 14px; border:1px solid #fcd34d; background:#fffbeb; border-radius:8px;
                    font-size:12.5px; font-weight:700; color:#b45309; cursor:pointer; }
    .ui-btn-pause.on { background:#1d4ed8; border-color:#1d4ed8; color:#fff; }
    .ui-hint { margin-top:9px; font-size:12.5px; color:#64748b; line-height:1.7; }
    .ui-hint .no { color:#dc2626; font-weight:700; }

    /* ===== 键盘：裸行，不要边框分块（对齐 mychinese 截图样式） ===== */
    .ui-kb-block { margin-top:6px; }
    .ui-vk-head { display:flex; align-items:center; justify-content:space-between; gap:10px; flex-wrap:wrap; margin:10px 0 0; }
    /* 去掉打字句子/蓝色区域与键盘之间的空白 */
    .tro-view[data-view="practice"] .tro-card { margin-bottom:0; padding-bottom:8px; }
    #Labelmsg { height:auto !important; }
    #Labelmsg:empty { display:none; }
    .ui-kb-block { margin-top:0 !important; }
    .ui-vk-head b { font-size:13px; color:#0f172a; }
    .ui-vk { border:0 !important; background:transparent !important; padding:0 !important; overflow:hidden; }
    #vkContainer { width:100%; }
    .ui-vk-tip { margin-top:6px; font-size:12px; color:#64748b; line-height:1.7; }
    .tro-more { margin-top:14px; border-top:1px solid #e2e8f0; padding-top:12px; }
    .tro-more summary { cursor:pointer; font-size:13px; color:#475569; font-weight:600; }
    </style>

<div class="tro-shell">
  <!-- 右侧固定圆形入口：与 typeraloud.aspx 一致（入门 / 拼音 / 中文） -->
  <div class="tro-entries">
      <a class="tro-entry" href="typeraloud.aspx" title="入门">入门</a>
      <a class="tro-entry en" href="myfinger.aspx" title="英文">英文</a>
      <a class="tro-entry py" href="mychinese.aspx" title="拼音">拼音</a>
      <a class="tro-entry cn active" href="mytype.aspx" title="中文">中文</a>
  </div>

  <div class="tro-tabs">
      <button type="button" class="active" data-tab="practice">练习台</button>
      <button type="button" data-tab="progress">我的进度</button>
      <button type="button" data-tab="rank">排行榜</button>
  </div>

  <!-- ============ 视图 1：练习台 ============ -->
  <div class="tro-view active" data-view="practice">
      <div class="ui-stats">
          <div class="ui-stat acc"><span>✓ 正确（字）</span>
              <input id="Text4" class="ui-stat-val" type="text" readonly="readOnly" unselectable="on" value="0" name="TypeText4" /></div>
          <div class="ui-stat spd"><span>⚡ 速度</span>
              <input id="Text6" class="ui-stat-val" type="text" readonly="readOnly" unselectable="on" value="0" name="Typeresult" /></div>
          <div class="ui-stat py"><span>🔤 下一字拼音</span>
              <input id="Textpy" class="ui-stat-val" type="text" readonly="readOnly" unselectable="on" /></div>
          <div class="ui-stat tmr"><span>⏱ 倒计时</span>
              <input id="Textcount" class="ui-stat-val" type="text" readonly="readOnly" unselectable="on" value="--" name="TypeCount" /></div>
      </div>

      <div class="tro-card" onselectstart="return false" oncopy="return false" oncut="return false" onpaste="return false" oncontextmenu="return false">
          <div class="ui-pick">
              <label for="TidPicker">选择范文</label>
              <select id="TidPicker"><asp:Literal ID="LiteralTidOptions" runat="server"></asp:Literal></select>
              <button type="button" class="ghost" id="BtnRandom">🎲 随机一篇</button>
              <button type="button" class="ui-btn-pause" id="BtnPause">⏸ 暂停</button>
              <span class="tt"><asp:Label ID="LTid" runat="server" ClientIDMode="Static" CssClass="text-blue-600 mr-2"></asp:Label><asp:Label ID="Ttitle" runat="server"></asp:Label></span>
          </div>

          <!-- 本课进度：整篇打完一遍 = 通过，通过后自动进入下一课 -->
          <div class="tc-lesson">
              <span id="TcLessonText">本课 0 / 0 字 · 0%</span>
              <div class="bar"><i id="TcLessonFill"></i></div>
          </div>

          <div class="ui-cover-wrap">
              <!-- 拼音回显气泡：绝对定位在蓝色区上方，left 由 placeEcho() 跟着当前字移动 -->
              <div class="ui-echo" id="TypeEcho"><span id="TypeEchoText"></span></div>
              <div id="Tcontent" class="typecontent ui-cover"><asp:Literal ID="Literal1" runat="server"></asp:Literal></div>
              <textarea id="InputText" class="ui-cover-input" rows="6" placeholder="在此处开始打字..."
                        onpaste="return false;" ondragenter="return false;" ondrop="return false;"></textarea>
              <div id="PauseMask">⏸ 已暂停 · 未打的字已隐藏</div>
          </div>
          <label id="Labelmsg" class="text-red-500 font-bold font-sm block h-6"></label>
          <asp:Label ID="Labeltids" runat="server" Visible="False"></asp:Label>
      </div>

      <div class="ui-kb-block">
          <div id="KbPaneVk">
              <div class="ui-vk"><div id="vkContainer"></div></div>
              <div class="ui-vk-tip">按下哪个键就亮哪个键，伸出的手指 = 当前按下的那根手指；松开即复位。<b>不提前预告</b>下一个该打的键（入门页才有引导）。</div>
          </div>
          <div id="KbPaneClassic" style="display:none;overflow:auto">
              <div id="keyboard" style="width:510px;overflow:hidden;">
<div class="keyCom" id="keyDHSY">~<br />`</div><div class="keyCom" id="key1">!<br />1</div>
<div class="keyCom" id="key2">@<br />2</div><div class="keyCom" id="key3">#<br />3</div>
<div class="keyCom" id="key4">$<br />4</div><div class="keyCom" id="key5">%<br />5</div>
<div class="keyCom" id="key6">^<br />6</div><div class="keyCom" id="key7">&amp;<br />7</div>
<div class="keyCom" id="key8">*<br />8</div><div class="keyCom" id="key9">(<br />9</div>
<div class="keyCom" id="key0">)<br />0</div><div class="keyCom" id="keyJHSX">_<br />-</div>
<div class="keyCom" id="keyDHJH">+<br />=</div><div class="keyCom" id="keyXXSX">|<br />\</div>
<div class="key2 keyText">←</div>
<div class="tab keyText">Tab</div><div class="keyCom" id="keyQ">q</div><div class="keyCom" id="keyW">w</div>
<div class="keyCom" id="keyE">e</div><div class="keyCom" id="keyR">r</div><div class="keyCom" id="keyT">t</div>
<div class="keyCom" id="keyY">y</div><div class="keyCom" id="keyU">u</div><div class="keyCom" id="keyI">i</div>
<div class="keyCom" id="keyO">o</div><div class="keyCom" id="keyP">p</div><div class="keyCom" id="keyZKH">{<br />[</div>
<div class="keyCom" id="keyYKH">}<br />]</div><div class="enterup1 keyText"></div>
<div class="cap keyText">Caps</div><div class="keyCom" id="keyA">a</div><div class="keyCom" id="keyS">s</div>
<div class="keyCom" id="keyD">d</div><div class="keyCom" id="keyF">f</div><div class="keyCom" id="keyG">g</div>
<div class="keyCom" id="keyH">h</div><div class="keyCom" id="keyJ">j</div><div class="keyCom" id="keyK">k</div>
<div class="keyCom" id="keyL">l</div><div class="keyCom" id="keyFHMH">:<br />;</div><div class="keyCom" id="keyDYSY">"<br />'</div>
<div class="enterup2 keyText">Enter</div>
<div class="shift keyText" id="shiftl">Shift</div><div class="keyCom" id="keyZ">z</div>
<div class="keyCom" id="keyX">x</div><div class="keyCom" id="keyC">c</div><div class="keyCom" id="keyV">v</div>
<div class="keyCom" id="keyB">b</div><div class="keyCom" id="keyN">n</div><div class="keyCom" id="keyM">m</div>
<div class="keyCom" id="keyDHXY">&lt;<br/>,</div><div class="keyCom" id="keyJHDY">&gt;<br />.</div>
<div class="keyCom" id="keyXXWH">?<br />/</div><div class="shift keyText" id="shiftr">Shift</div>
<div class="ctrl keyText">Ctrl</div><div class="keymic keyText"></div>
<div class="alt keyText">Alt</div><div class="space keyText" id="keyKG"></div>
<div class="alt keyText">Alt</div><div class="keymic keyText"></div><div class="ctrl keyText">Ctrl</div>
              </div>
          </div>
          <div class="ui-vk-head">
              <b>⌨️ 键盘显示</b>
              <span class="tro-seg" id="KbSeg">
                  <button type="button" class="active" data-kb="vk">🖐 手势键盘</button>
                  <button type="button" data-kb="classic">⌨️ 经典键盘</button>
              </span>
          </div>
      </div>
  </div>

  <!-- ============ 视图 2：我的进度（按册分组，一课一个色块） ============ -->
  <div class="tro-view" data-view="progress">
      <div class="tro-card">
          <h3>课程进度 · 共 <span id="TroTotal">0</span> 课</h3>
          <p class="sub" id="TroProgressSummary">正在读取进度…</p>
          <div class="tro-grid" id="TroGrid"></div>
          <div class="tro-legend">
              <span><i style="background:#22c55e"></i>已通过</span>
              <span><i style="background:#f59e0b"></i>学习中</span>
              <span><i style="background:#e2e8f0"></i>未开始</span>
          </div>
          <div class="tro-note">
              整篇打完一遍即算通过；通过后自动进入下一课，全年级通过后会回到自由复习。
              点色块可直接跳到那一课。进度按学号记录在本机浏览器里。
          </div>
      </div>
  </div>

  <!-- ============ 视图 3：三合一排行榜（放一起） ============ -->
  <div class="tro-view" data-view="rank">
      <div class="tro-card">
          <h3>打字宝典 · 英雄榜</h3>
          <p class="sub">拼音打字与中文文章两个模块放一起，各自成绩表口径不同，分开展示、不做换算合并。</p>
          <div class="tro-rank-controls">
              <div class="tro-seg" id="tbModuleSeg">
                  <button type="button" class="active" data-mod="type">中文文章</button>
                  <button type="button" data-mod="pinyin">拼音打字</button>
              </div>
              <div class="tro-seg" id="tbScopeSeg">
                  <button type="button" data-scope="class">班级</button>
                  <button type="button" data-scope="grade">年级</button>
                  <button type="button" class="active" data-scope="school">校级</button>
              </div>
          </div>
          <div class="tro-rank-controls"><div class="tro-seg" id="tbMetricSeg"></div></div>
          <div class="tro-rank-list" id="tbList"><div class="tro-empty">加载中…</div></div>
          <div class="tro-note" id="tbNote"></div>

          <div class="tro-more">
              <details>
                  <summary>本班原榜 · 服务端明细（含分页）</summary>
                  <div style="overflow-x:auto;margin-top:10px">
                      <asp:GridView ID="GVTyper" runat="server" AllowPaging="True" CellPadding="2"
                          onpageindexchanging="GVTyper_PageIndexChanging" PageSize="20"
                          OnRowDataBound="GVTyper_RowDataBound" Width="100%" SkinID="GridViewInfo"
                          CssClass="w-full text-xs text-slate-700 bg-white border border-slate-200 rounded-lg overflow-hidden shadow-sm">
                          <Columns>
                              <asp:BoundField HeaderText="名次"><HeaderStyle CssClass="py-2.5 px-2 bg-slate-50 border-b border-slate-200 font-bold text-center" /><ItemStyle CssClass="py-2 border-b border-slate-100 text-center font-semibold text-slate-500" /></asp:BoundField>
                              <asp:BoundField DataField="Sname" HeaderText="英雄"><HeaderStyle HorizontalAlign="Left" CssClass="py-2.5 px-2 bg-slate-50 border-b border-slate-200 font-bold" /><ItemStyle HorizontalAlign="Left" CssClass="py-2 px-2 border-b border-slate-100 font-medium text-slate-800" /></asp:BoundField>
                              <asp:BoundField DataField="Pscore" HeaderText="神速"><HeaderStyle HorizontalAlign="Left" CssClass="py-2.5 px-2 bg-slate-50 border-b border-slate-200 font-bold" /><ItemStyle HorizontalAlign="Left" CssClass="py-2 px-2 border-b border-slate-100 text-blue-600 font-bold" /></asp:BoundField>
                              <asp:BoundField DataField="Ptype" HeaderText="次数"><HeaderStyle CssClass="py-2.5 px-2 bg-slate-50 border-b border-slate-200 font-bold text-center" /><ItemStyle CssClass="py-2 border-b border-slate-100 text-center text-slate-400" /></asp:BoundField>
                          </Columns>
                          <PagerTemplate>
                              <div class="flex items-center justify-center gap-1.5 py-2.5 bg-slate-50">
                                  <asp:LinkButton ID="btnFirst" runat="server" CausesValidation="False" CommandArgument="First" CommandName="Page" CssClass="px-2 py-1 text-[10px] bg-white border border-slate-300 rounded text-slate-600" Text="首页"></asp:LinkButton>
                                  <asp:LinkButton ID="btnPrev" runat="server" CausesValidation="False" CommandArgument="Prev" CommandName="Page" CssClass="px-2 py-1 text-[10px] bg-white border border-slate-300 rounded text-slate-600" Text="上页"></asp:LinkButton>
                                  <asp:LinkButton ID="btnNext" runat="server" CausesValidation="False" CommandArgument="Next" CommandName="Page" CssClass="px-2 py-1 text-[10px] bg-white border border-slate-300 rounded text-slate-600" Text="下页"></asp:LinkButton>
                                  <asp:LinkButton ID="btnLast" runat="server" CausesValidation="False" CommandArgument="Last" CommandName="Page" CssClass="px-2 py-1 text-[10px] bg-white border border-slate-300 rounded text-slate-600" Text="尾页"></asp:LinkButton>
                              </div>
                          </PagerTemplate>
                          <RowStyle CssClass="hover:bg-slate-50 transition" />
                      </asp:GridView>
                  </div>
                  <div class="w-full flex flex-col gap-3 mt-4">
                      <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/student/alltyper.aspx" Target="_self"
                          CssClass="w-full flex items-center justify-center gap-2 py-2.5 text-sm bg-gradient-to-r from-blue-500 to-indigo-600 text-white font-bold rounded-xl">👑 全校英雄榜（原页）</asp:HyperLink>
                      <asp:HyperLink ID="HyperLink2" runat="server" Target="_self"
                          CssClass="w-full flex items-center justify-center gap-2 py-2.5 text-sm bg-white border-2 border-indigo-400 text-indigo-600 font-bold rounded-xl">班级英雄榜（原页）</asp:HyperLink>
                  </div>
              </details>
          </div>
      </div>
  </div>
</div>

    <div id="TcToast" class="tc-toast"></div>

    <script src="../js/jquery-1.8.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        //文章打字计时（秒）：0 表示不限时，>0 表示到达该秒数自动结束并保存成绩
        var typeLimitSeconds = <%= GetTypeLimitSeconds() %>;
    </script>
    <script src="../js/pydic.js" type="text/javascript"></script>
    <script src="../js/Typer.js?v=20260606" type="text/javascript"></script>
    <script src="../js/wbdic.js" type="text/javascript"></script>
    <script src="<%= ResolveUrl("~/student/typeraloud/vendor/vkeyboardhand/vkeyboardhand.umd.js") %>?v=131" type="text/javascript"></script>
    <script src="../js/vkreal.js?v=136" type="text/javascript"></script>
    <asp:Literal ID="LiteralTcBoot" runat="server"></asp:Literal>
    <script src="../js/typecourse.js?v=2" type="text/javascript"></script>
<script src="../js/typeboard.js?v=1" type="text/javascript"></script>
    <script type="text/javascript">
    (function () {
        // 续课由 typecourse.js 在「服务端进度拉回来之后」自己判断
        // 本课进度条初始化（wln 由 Typer.js 算出）
        if (window.TC && TC.lesson && typeof wln !== 'undefined' && wln > 0) { TC.lesson(0, wln); }
    })();
    </script>
    <script type="text/javascript">
    /* ============================================================
       覆盖 Typer.js 的 checktype 渲染（Typer.js 文件本身零改动）
       原版把「原文字符」染色 → 用户输入了什么完全看不见；
       这里改为：已打对=浅灰原文、打错=红底显示【用户实际输入的字符】、
       当前待打的字=蓝块，未打部分保持原文。
       计分变量 rightsave/check/oldln/Text4 的口径完全沿用原版。
       ============================================================ */
    function tyEsc(s) {
        return String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;')
            .replace(/>/g, '&gt;').replace(/"/g, '&quot;');
    }
    function checktype(s, key) {
        var ln = s.length, right = 0, wrong = 0, html = '';
        for (var i = 0; i < ln; i++) {
            var inw = s.substr(i, 1), tpw = wenzhi.substr(i, 1);
            if (inw == tpw) {
                html += "<span class='truechar'>" + tyEsc(tpw) + "</span>";
                right++;
            } else if (key == 32) {
                // 空格确认：判错，红底显示用户真正打出来的那个字
                html += "<span class='falsechar'>" + tyEsc(inw) + "</span>";
                wrong++;
            } else {
                // 非空格（IME 上屏时 keyCode=0）：同样红底显示用户打出的字，
                // 只保留原版「非空格不计 wrong」的计分口径
                html += "<span class='falsechar'>" + tyEsc(inw) + "</span>";
            }
        }
        if (ln < wln) {
            html += "<span class='cur-char'>" + tyEsc(wenzhi.substr(ln, 1)) + "</span>";
            // 剩余未打的字单独包一层：暂停时只隐藏这一段（已打的字照常可见），
            // 用 visibility:hidden 保留占位，布局绝不重排/抖动
            html += "<span class='rest'>" + tyEsc(wenzhi.substr(ln + 1)) + "</span>";
        }
        oldln = ln;
        rightsave = right;
        check = right - wrong;
        $('#Text4').val(rightsave);
        $('#Tcontent').html(html);
        // 本课进度：已打到的位置 / 全文长度（typecourse.js 负责画条 + 标「学习中」）
        if (window.TC) {
            try { window.TC.lesson(right, wln); window.TC.partial(ln / (wln || 1)); } catch (e) { }
        }
        if (window.placeEcho) { window.placeEcho(); }
    }
    </script>
    <script type="text/javascript">
    /* ============================================================
       打完自动换下一课：覆盖 Typer.js 的 SaveMspd（Typer.js 文件零改动）
       - 只有「整篇打完」(oldln >= wln) 才记本课通过并跳下一课；
       - 计时到点 / 中途保存沿用原逻辑：保存后刷新本页。
       ============================================================ */
    window.SaveMspd = function () {
        if (isSavingScore == 1) { return; }
        isSavingScore = 1;
        typestart = 0;
        var Ptid = $.trim($('#LTid').text() || $('#LTid').html() || '');
        if (!Ptid || Ptid == 'undefined') {
            $('#Labelmsg').html('页面加载未完成，请稍后重试。');
            isSavingScore = 0;
            return;
        }
        if (check < -10) { alert('刷屏无效！'); window.location.reload(); return; }

        var Ts = myspeed;
        var docurl = window.location.href;
        var ipurl = docurl.substr(0, docurl.lastIndexOf('/'));
        var saveurl = ipurl + '/Savetype.ashx?Ptid=' + Ptid + '&Ts=' + Ts;
        var finished = (typeof wln === 'number' && wln > 0 && typeof oldln === 'number' && oldln >= wln);
        var msg = '你的打字速度为：' + getrecommend(Ts) + '自动保存成绩成功！';
        var formData = new FormData();
        formData.append('Ts', Ts);

        $.ajax({
            url: saveurl, type: 'POST', cache: false, data: formData,
            processData: false, contentType: false
        }).done(function (data) {
            var res = data.toString();
            if (res == '-1') { alert('保存失败！'); window.location.reload(); return; }
            if (res == '-2') { alert('同班只能使用一个账号在本电脑上打字，本次成绩无效！'); window.location.reload(); return; }
            $('#InputText').val('').prop('readonly', true);
            if (finished && window.TC) {
                TC.done(TC.curId());
                var nid = TC.nextId(TC.curId());
                if (nid) {
                    TC.toast('✅ 本课完成 · ' + msg + ' 正在进入下一课…');
                    setTimeout(function () { TC.go(nid); }, 1500);
                } else {
                    TC.toast('🎉 本年级课程全部通过！' + msg);
                }
            } else {
                if (window.TC && TC.toast) { TC.toast(msg); } else { alert(msg); }
                setTimeout(function () { window.location.reload(); }, 1400);
            }
        }).fail(function () { alert('保存失败！'); window.location.reload(); });
    };
    </script>
    <script type="text/javascript">
    (function ($) {
        // ===== 组合期拼音字母回显：输入框透明，必须显示「正在拼的完整拼音」 =====
        // 旧版 input 事件用 value.match(/[a-zA-Z]+$/) 覆盖了 composition 数据：
        // 输入法把前一音节预上屏成汉字后（value 变成「词yu」），尾部只剩 yu → 只显示 yu。
        // 改法：组合期按物理按键 e.code 累积（IME 组合期 code 仍是 KeyC/KeyY/...），
        // 与输入法是否预上屏无关，打「词语」就是 ciyu；compositionupdate 只在给出更完整串时校正。
        var $echo = $('#TypeEcho'), $echoText = $('#TypeEchoText'), $input = $('#InputText');
        var $content = $('#Tcontent'), $wrap = $('.ui-cover-wrap');
        var composing = false, echoBuf = '', backspaceGuard = false;
        function showEcho(txt) { $echoText.text(txt || ''); }

        // 气泡跟着当前待打的字（光标）走：水平左移 20px，垂直贴在当前文字的顶上，
        // 打到第几行就降到第几行；只改 left/top（绝对定位不占文档流）→ 不抖
        window.placeEcho = function () {
            var $cur = $content.find('.cur-char');
            if (!$cur.length || !$wrap.length) return;
            var p = $cur.position();
            var x = p.left - 20;
            var y = p.top - 30;                 // 气泡高 28px，底边正好贴住当前字顶部
            var maxX = $wrap[0].clientWidth - $echo.outerWidth() - 2;
            if (maxX < 0) { maxX = 0; }
            if (x > maxX) { x = maxX; }
            if (x < 0) { x = 0; }
            $echo.css('left', Math.round(x) + 'px');
            $echo.css('top', Math.round(y) + 'px');
        };

        $input.on('compositionstart', function () {
            composing = true; echoBuf = ''; backspaceGuard = false; showEcho('');
        });
        $input.on('keydown', function (e) {
            if (!composing) return;
            // jQuery 1.8 的 event.fix 不会复制原生 code/key 属性，必须取 originalEvent。
            // 中文输入法组合期按退格：keyCode 常是 229(Process)、key 也是 Process，
            // 只有 e.code 仍是 'Backspace' —— 必须用 code 判定，否则中文退格完全不生效
            // （英文状态走 input 事件所以能一个个退，这就是「英文行、中文不行」的根因）。
            var oe = e.originalEvent || e;
            var code = oe.code || '';
            var isBackspace = (code === 'Backspace') || (oe.key === 'Backspace') || (e.keyCode === 8);
            if (isBackspace) {
                echoBuf = echoBuf.slice(0, -1);   // 一次退格 = 一个字母，立即同步回显
                backspaceGuard = true;
                showEcho(echoBuf);
                return;
            }
            if (/^Key[A-Z]$/.test(code)) {
                echoBuf += code.slice(3).toLowerCase();
                backspaceGuard = false;
                showEcho(echoBuf);
            }
        });
        $input.on('compositionupdate', function (e) {
            var d = ((e.originalEvent && e.originalEvent.data) || '').replace(/[^a-zA-Z']/g, '').toLowerCase();
            // 输入法若补发「缩短且是已累积串前缀」的 data（ciyu→ciy），同步一次；
            // 「只报当前音节 yu」不是 ciyu 的前缀，不会被误判成退格。
            if (d && echoBuf.indexOf(d) === 0 && d.length < echoBuf.length) {
                echoBuf = d;
            } else if (!backspaceGuard && d.length > echoBuf.length) {
                // 输入法一次给出更完整的拼音串时以其为准；退格守卫期内绝不把删掉的字母加回来
                echoBuf = d;
            }
            showEcho(echoBuf);
        });
        $input.on('compositionend', function () {
            // 立即清空（原 80ms setTimeout 会把下一次输入的回显抹掉，产生「延迟」错觉）
            composing = false; backspaceGuard = false; echoBuf = ''; showEcho('');
        });
        $input.on('input', function () {
            if (composing) return;   // 组合期交给 composition，别用 value 尾部拉丁字母覆盖
            var v = $input.val() || '';
            var m = v.match(/[a-zA-Z']+$/);
            echoBuf = m ? m[0] : '';
            showEcho(echoBuf);
        });
        // Typer.js 的 processInput() 只有 ln>0 分支，退格删到最后一个字（ln=0）时
        // 完全不重绘 #Tcontent → 打错的第 1 个字红块一直留在屏幕上，看起来「退不到底」。
        // 这里补一刀：输入框清空时强制重绘回初始状态（蓝块回到第 1 字、拼音提示复位），
        // 不改 Typer.js 本体，计分口径 rightsave/check/oldln 仍走原版 checktype。
        $input.on('input.tyclear', function () {
            if (composing) return;
            var v = ($input.val() || '').replace(/[a-zA-Z\s]/g, '');
            if (v.length !== 0) return;
            if (typeof wenzhi === 'undefined' || typeof wln === 'undefined' || wln <= 0) return;
            try {
                checktype('', 0);
                if (typeof trans === 'function') { $('#Textpy').val(trans(wenzhi.substr(0, 1))); }
            } catch (e) {}
        });

        // ===== 暂停：遮住未打的字 + 锁定输入 =====
        var paused = false;
        $('#BtnPause').on('click', function () {
            paused = !paused;
            $(this).toggleClass('on', paused).text(paused ? '▶ 继续' : '⏸ 暂停');
            $content.toggleClass('paused', paused);
            $('#PauseMask').toggleClass('on', paused);
            $echo.toggleClass('off', paused);
            if (paused) { $input.prop('readonly', true).blur(); }
            else { $input.prop('readonly', false).focus(); }
            window.placeEcho();
        });

        // 初始就把「当前字」标成蓝块，剩余部分包 rest（暂停时才能只隐藏未打的字）
        if (typeof wenzhi !== 'undefined' && typeof wln !== 'undefined' && wln > 0) {
            $content.html("<span class='cur-char'>" + tyEsc(wenzhi.substr(0, 1)) + "</span>"
                + "<span class='rest'>" + tyEsc(wenzhi.substr(1)) + "</span>");
            window.placeEcho();
        }
        // 手势 / 经典键盘切换
        $('#KbSeg button').on('click', function () {
            var m = $(this).attr('data-kb');
            $('#KbSeg button').removeClass('active'); $(this).addClass('active');
            $('#KbPaneVk').toggle(m === 'vk');
            $('#KbPaneClassic').toggle(m === 'classic');
        });
        // 范文下拉：服务端已按「上/下册」分组渲染好，这里只负责跳转与随机
        var $sel = $('#TidPicker'), $opts = $sel.find('option');
        if ($opts.length) {
            $sel.on('change', function () { if (this.value) window.location.href = this.value; });
            $('#BtnRandom').on('click', function () {
                var o = $sel.find('option');
                if (o.length) window.location.href = o.eq(Math.floor(Math.random() * o.length)).val();
            });
        } else { $sel.hide(); $('#BtnRandom').hide(); }
    })(jQuery);
    </script>
</asp:Content>
