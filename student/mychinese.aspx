<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master" StylesheetTheme="Student"  AutoEventWireup="true" CodeFile="mychinese.aspx.cs" Inherits="Student_mychinese" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
 <link href="../images/fingering/finger.css" rel="stylesheet" type="text/css" />
 <link href="<%= ResolveUrl("~/student/typeraloud/vendor/vkeyboardhand/vkeyboardhand.css") %>" rel="stylesheet" type="text/css" />
 <script src="../js/jquery.cookie.js" type="text/javascript"></script>
 <style type="text/css">
    /* ===== 与 typeraloud.aspx 完全一致的 tro-* 外壳（单栏 tab 视图） ===== */
    /* 对齐 typeraloud/style.css 的 main{max-width:1280px;margin:0 auto}，避免整页铺满 */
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

    /* ===== 4 个 stat-chip 置顶 ===== */
    .ui-stats { display:grid; grid-template-columns:repeat(4,1fr); gap:10px; margin-bottom:12px; }
    .ui-stat { background:#fff; border:1px solid #e2e8f0; border-radius:12px; padding:10px 12px; min-width:0; }
    .ui-stat span { display:block; font-size:11.5px; color:#64748b; margin-bottom:3px; }
    .ui-stat b { font-size:19px; color:#0f172a; font-weight:800; line-height:1.3; display:block; }
    .ui-stat.acc b { color:#16a34a; } .ui-stat.spd b { color:#2563eb; }
    .ui-stat.py b { color:#ea580c; font-size:16px; } .ui-stat.tmr b { color:#d97706; }
    @media (max-width:760px){ .ui-stats { grid-template-columns:repeat(2,1fr); } }

    /* ===== 本课进度条（练习台顶部，跟着当前词库走） ===== */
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

    /* ===== 词语 / 拼音 / 输入区：只换外衣，镜像层与 0.2s 切词逻辑零改动 ===== */
    .ui-pick { display:flex; align-items:center; gap:10px; flex-wrap:wrap; margin-bottom:12px; }
    .ui-pick label { font-size:13px; color:#475569; font-weight:600; }
    .ui-pick select { padding:8px 12px; border:1px solid #cbd5e1; border-radius:8px; background:#fff; font-size:13px; min-width:260px; max-width:100%; }
    .ui-pick .tt { font-size:14px; font-weight:700; color:#0f172a; }
    .ui-word { text-align:center; font-size:34px; font-weight:800; color:#1e293b; letter-spacing:8px; margin:6px 0 12px; min-height:44px; }
    .ui-py { text-align:center; font-size:18px; font-weight:700; color:#2563eb; letter-spacing:4px; min-height:28px; }
    /* 固定高度：切词时输入框 / 镜像层内容变化不会让整块上下跳 */
    .ui-input-wrap { position:relative; max-width:460px; height:62px; box-sizing:border-box; margin:0 auto;
        background:#eff6ff; border:2px solid #bfdbfe; border-radius:12px; overflow:hidden; }
    #InputWord.ui-input { display:block; width:100%; height:100%; box-sizing:border-box; border:0 !important; background:transparent !important;
        color:transparent !important; caret-color:#1e293b; font-size:24px !important; font-weight:bold !important;
        padding:0 12px !important; outline:none; text-align:center; }
    #InputMirror.ui-mirror { position:absolute; left:0; right:0; top:0; bottom:0; pointer-events:none;
        display:flex; align-items:center; justify-content:center; padding:0.5rem 0;
        font-size:26px; font-weight:700; color:#64748b; overflow:hidden; white-space:nowrap; }
    .ui-hint { margin-top:10px; font-size:12.5px; color:#64748b; line-height:1.7; text-align:center; }
    .ui-hint .no { color:#dc2626; font-weight:700; }
    /* 暂停：当前词语（没打的字）与拼音提示隐藏，已打的镜像字照常可见；visibility 保留占位不抖 */
    .ui-btn-pause { padding:8px 14px; border:1px solid #fcd34d; background:#fffbeb; border-radius:8px;
                    font-size:12.5px; font-weight:700; color:#b45309; cursor:pointer; }
    .ui-btn-pause.on { background:#1d4ed8; border-color:#1d4ed8; color:#fff; }
    .py-paused .ui-word, .py-paused .ui-py { visibility:hidden !important; }
    .tro-score { background:#f8fafc; border:1px solid #e2e8f0; border-radius:11px; padding:12px; margin-bottom:10px; }

    /* ===== 键盘：裸行，不要边框分块 ===== */
    .ui-kb-block { margin-top:6px; }
    .ui-vk-head { display:flex; align-items:center; justify-content:space-between; gap:10px; flex-wrap:wrap; margin:0 0 8px; }
    .ui-vk-head b { font-size:13px; color:#0f172a; }
    .ui-vk { border:0 !important; background:transparent !important; padding:0 !important; overflow:hidden; }
    #vkContainer { width:100%; }
    .ui-vk-tip { margin-top:8px; font-size:12px; color:#64748b; line-height:1.7; }
    .tro-more { margin-top:14px; border-top:1px solid #e2e8f0; padding-top:12px; }
    .tro-more summary { cursor:pointer; font-size:13px; color:#475569; font-weight:600; }
 </style>

<div class="tro-shell">
  <!-- 右侧固定圆形入口：与 typeraloud.aspx 一致 -->
  <div class="tro-entries">
      <a class="tro-entry" href="typeraloud.aspx" title="入门">入门</a>
      <a class="tro-entry en" href="myfinger.aspx" title="英文">英文</a>
      <a class="tro-entry py active" href="mychinese.aspx" title="拼音">拼音</a>
      <a class="tro-entry cn" href="mytype.aspx" title="中文">中文</a>
  </div>

  <div class="tro-tabs">
      <button type="button" class="active" data-tab="practice">练习台</button>
      <button type="button" data-tab="progress">我的进度</button>
      <button type="button" data-tab="rank">排行榜</button>
  </div>

  <!-- ============ 视图 1：练习台 ============ -->
  <div class="tro-view active" data-view="practice">
      <div class="ui-stats">
          <div class="ui-stat acc"><span>✓ 正确（词）</span><b id="tbRightStat">0</b></div>
          <div class="ui-stat spd"><span>⚡ 速度</span><b id="tbSpeedStat">0</b></div>
          <div class="ui-stat py"><span>🔤 拼音提示</span><b id="tbPyStat">—</b></div>
          <div class="ui-stat tmr"><span>🍎 累计苹果</span><b id="tbAppleStat">0</b></div>
      </div>

      <div class="tro-card">
          <div class="ui-pick">
              <label for="NidPicker">选择词库</label>
              <select id="NidPicker"><asp:Literal ID="LiteralNidOptions" runat="server"></asp:Literal></select>
              <button type="button" class="ui-btn-pause" id="BtnPause">⏸ 暂停</button>
              <span class="tt" id="tbWordStat">—</span>
          </div>
          <asp:Label ID="Lbnid" runat="server" Text="0" CssClass="unsee"></asp:Label>

          <!-- 本课进度：本课词全部打对一遍 = 通过，通过后自动进入下一课 -->
          <div class="tc-lesson">
              <span id="TcLessonText">本课 0 / 0 词 · 0%</span>
              <div class="bar"><i id="TcLessonFill"></i></div>
          </div>

          <div id="Typepingyin" class="typepy ui-py"></div>
          <div id="Typechinese" class="typecn ui-word"></div>

          <div class="ui-input-wrap">
              <input id="InputWord" class="typewd ui-input" type="text"
                     onpaste="return false;" ondragenter="return false;" ondrop="return false;"
                     tabindex="0" autocomplete="off" />
              <!-- 输入镜像层：与输入框完全重叠（对=绿 / 错=红 / 拼音中=灰），文字透明只显示光标；0.2s 切词逻辑保留 -->
              <div id="InputMirror" class="ui-mirror"></div>
          </div>
          <div class="ui-hint">切换到中文输入法，按拼音提示打字；对=绿、<span class="no">错=红</span>，输对后 <b>0.2 秒</b> 再切下一个词。</div>

          <!-- Chinese.js 依赖的成绩元素：DOM 全部保留，收进折叠避免默认大块空白 -->
          <details class="tro-more" style="margin-top:14px;border:1px solid #e2e8f0;border-radius:11px;padding:10px 12px">
              <summary style="cursor:pointer;font-size:13px;color:#475569;font-weight:600">本次成绩 · 苹果</summary>
              <div class="tro-score" style="margin-top:10px;margin-bottom:0">
                  <div id="oldspd" class="letter"></div>
                  <div id="oldspd_apple" class="letter text-yellow-400" style="margin-top:10px;"></div>
                  <div id="apples" class="applecss bg-white border border-slate-200 rounded-xl p-3 w-full min-h-[80px] flex flex-wrap gap-2 justify-center items-center"></div>
                  <div id="totalapples" class="text-sm font-bold text-green-600 h-5 mt-2"></div>
                  <div id="msg" class="text-sm font-bold text-red-500 h-5 mt-3"></div>
                  <div id="debug" class="text-xs text-slate-400 mt-4 break-all"></div>
              </div>
          </details>
      </div>

      <div class="ui-kb-block">
          <div class="ui-vk-head">
              <b>🖐 键盘显示</b>
              <span class="tro-seg" id="KbSeg">
                  <button type="button" class="active" data-kb="vk">🖐 手势键盘</button>
                  <button type="button" data-kb="classic">⌨️ 经典键盘</button>
              </span>
          </div>
          <div id="KbPaneVk">
              <div class="ui-vk"><div id="vkContainer"></div></div>
              <div class="ui-vk-tip">按下哪个键就亮哪个键，伸出的手指 = 当前按下的那根手指；松开即复位。<b>不提前预告</b>下一个该打的键（入门页才有引导）。</div>
          </div>
          <div id="KbPaneClassic" style="display:none;overflow:auto">
              <div id="keyboard" style="width:510px;overflow:hidden;">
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
	<div class="tab keyText">Tab</div><div class="keyCom" id="keyQ">q</div>
	<div class="keyCom" id="keyW">w</div><div class="keyCom" id="keyE">e</div>
	<div class="keyCom" id="keyR">r</div><div class="keyCom" id="keyT">t</div>
	<div class="keyCom" id="keyY">y</div><div class="keyCom" id="keyU">u</div>
	<div class="keyCom" id="keyI">i</div><div class="keyCom" id="keyO">o</div>
	<div class="keyCom" id="keyP">p</div><div class="keyCom" id="keyZKH">{<br />[</div>
	<div class="keyCom" id="keyYKH">}<br />]</div><div class="enterup1 keyText"></div>
<!--第三行-->
	<div class="cap keyText">Caps</div><div class="keyCom" id="keyA">a</div>
	<div class="keyCom" id="keyS">s</div><div class="keyCom" id="keyD">d</div>
	<div class="keyCom" id="keyF">f</div><div class="keyCom" id="keyG">g</div>
	<div class="keyCom" id="keyH">h</div><div class="keyCom" id="keyJ">j</div>
	<div class="keyCom" id="keyK">k</div><div class="keyCom" id="keyL">l</div>
	<div class="keyCom" id="keyFHMH">:<br />;</div><div class="keyCom" id="keyDYSY">"<br />'</div>
	<div class="enterup2 keyText">Enter</div>
<!--第四行-->
	<div class="shift keyText" id="shiftl">Shift</div><div class="keyCom" id="keyZ">z</div>
	<div class="keyCom" id="keyX">x</div><div class="keyCom" id="keyC">c</div>
	<div class="keyCom" id="keyV">v</div><div class="keyCom" id="keyB">b</div>
	<div class="keyCom" id="keyN">n</div><div class="keyCom" id="keyM">m</div>
	<div class="keyCom" id="keyDHXY">&lt;<br/>,</div><div class="keyCom" id="keyJHDY">&gt;<br />.</div>
	<div class="keyCom" id="keyXXWH">?<br />/</div><div class="shift keyText" id="shiftr">Shift</div>
<!--第五行-->
	<div class="ctrl keyText">Ctrl</div><div class="keymic keyText"></div>
	<div class="alt keyText">Alt</div><div class="space keyText" id="keyKG"></div>
	<div class="alt keyText">Alt</div><div class="keymic keyText"></div><div class="ctrl keyText">Ctrl</div>
              </div>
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
              本课每个词打对一遍即算通过；通过后自动进入下一课，全年级通过后会回到自由复习。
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
                  <button type="button" class="active" data-mod="pinyin">拼音打字</button>
                  <button type="button" data-mod="type">中文文章</button>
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
                  <summary>原榜入口</summary>
                  <div style="margin-top:10px">
                      <asp:HyperLink ID="HLfinger" runat="server" NavigateUrl="~/student/allchinese.aspx" Target="_blank"
                          CssClass="w-full flex items-center justify-center gap-2 py-2.5 text-sm bg-white border-2 border-indigo-400 text-indigo-600 font-bold rounded-xl">👑 拼音输入英雄榜（原页）</asp:HyperLink>
                  </div>
              </details>
          </div>
      </div>
  </div>
</div>

    <div id="TcToast" class="tc-toast"></div>

    <script src="../js/pydic.js" type="text/javascript"></script>
    <script src="../js/Chinese.js?v=20261119" type="text/javascript"></script>
    <script src="<%= ResolveUrl("~/student/typeraloud/vendor/vkeyboardhand/vkeyboardhand.umd.js") %>?v=131" type="text/javascript"></script>
    <script src="../js/vkreal.js?v=136" type="text/javascript"></script>
    <asp:Literal ID="LiteralTcBoot" runat="server"></asp:Literal>
    <script src="../js/typecourse.js?v=2" type="text/javascript"></script>
    <script src="../js/typeboard.js?v=1" type="text/javascript"></script>
    <script type="text/javascript">
    (function ($) {
        // 续课/切课由 typecourse.js 在「服务端进度拉回来之后」自己判断，这里不再插手
        // 手势 / 经典键盘切换（经典 = 原来的 finger.css 键盘，DOM 与 Chinese.js 依赖零改动）
        $('#KbSeg button').on('click', function () {
            var m = $(this).attr('data-kb');
            $('#KbSeg button').removeClass('active'); $(this).addClass('active');
            $('#KbPaneVk').toggle(m === 'vk');
            $('#KbPaneClassic').toggle(m === 'classic');
        });
        // 词库下拉：整页跳转（?Nid=），保证「进度表 / 下一课」和地址栏永远一致
        var $sel = $('#NidPicker'), $opts = $sel.find('option');
        if ($opts.length) {
            var cur = $.trim($('[id$="Lbnid"]').text());
            if (cur) $sel.val(cur);
            $sel.on('change', function () {
                if (this.value) window.location.href = 'mychinese.aspx?Nid=' + encodeURIComponent(this.value);
            });
        } else { $sel.hide(); }
        // ===== 暂停：遮住「没打的字」= 当前词语 + 拼音提示（含顶部两个提示 chip），锁定输入 =====
        // 只用 visibility / readonly，不改 Chinese.js 的出词、判分、0.2s 切词逻辑
        var pyPaused = false;
        $('#BtnPause').on('click', function () {
            pyPaused = !pyPaused;
            $(this).toggleClass('on', pyPaused).text(pyPaused ? '▶ 继续' : '⏸ 暂停');
            $('#Typechinese').closest('.tro-card').toggleClass('py-paused', pyPaused);
            $('#tbPyStat, #tbWordStat').css('visibility', pyPaused ? 'hidden' : '');
            $('#InputWord').prop('readonly', pyPaused);
            if (pyPaused) { $('#InputWord').blur(); } else { $('#InputWord').focus(); }
        });

        // stat-chip 同步（只读现有成绩元素，不干预打字逻辑）
        function sync() {
            var py = $.trim($('#Typepingyin').text());
            if (py) $('#tbPyStat').text(py);
            var w = $.trim($('#Typechinese').text());
            if (w) $('#tbWordStat').text(w);
            var a = $.trim($('#totalapples').text());
            if (a) $('#tbAppleStat').text(a.replace(/[^0-9]/g, ''));
            var s = $.trim($('#oldspd').text());
            if (s) $('#tbSpeedStat').text(s);
        }

        // ===== 与 myfinger.aspx 一致的「先提示下一个键」=====
        // 中文按拼音逐字母提示：当前字已输入几个拼音字母，就提示下一个字母。
        var cnToneMap = {
            'ā': 'a', 'á': 'a', 'ǎ': 'a', 'à': 'a',
            'ē': 'e', 'é': 'e', 'ě': 'e', 'è': 'e',
            'ī': 'i', 'í': 'i', 'ǐ': 'i', 'ì': 'i',
            'ō': 'o', 'ó': 'o', 'ǒ': 'o', 'ò': 'o',
            'ū': 'u', 'ú': 'u', 'ǔ': 'u', 'ù': 'u',
            'ǖ': 'v', 'ǘ': 'v', 'ǚ': 'v', 'ǜ': 'v', 'ü': 'v',
            'ń': 'n', 'ň': 'n', 'ǹ': 'n', 'ḿ': 'm'
        };
        function cnLetters(s) {
            var out = '';
            for (var i = 0; i < s.length; i++) {
                var c = cnToneMap[s.charAt(i)] || s.charAt(i);
                if (c >= 'A' && c <= 'Z') c = c.toLowerCase();
                if (c >= 'a' && c <= 'z') out += c;
            }
            return out;
        }
        function cnGroups(word) {
            var groups = [];
            if (typeof trans !== 'function') return groups;
            var tip = $.trim(trans(word) || '');
            if (!tip) return groups;
            var parts = tip.split(' ');
            for (var i = 0; i < parts.length; i++) { groups.push(cnLetters(parts[i])); }
            return groups;
        }
        var cnLastLetter = '', cnLastVk = '', cnBuf = '';
        function cnSetLetter(letter) {
            // 每次都重设一次：Candidate 选字/按键会调用 Chinese.js 的 showKey 覆盖高亮，
            // 若只在字母变化时设置，第二个字的第一个字母被覆盖后就再也不回来。
            if (typeof showKey === 'function') {
                try { showKey(letter ? 'key' + letter.toUpperCase() : ''); } catch (e) { }
            }
            cnLastLetter = letter;
            var vk = window.__vkReal;
            if (!vk) return;
            if (letter !== cnLastVk) {
                if (cnLastVk && vk.release) { try { vk.release(cnLastVk); } catch (e) { } }
                cnLastVk = letter;
            }
            // 提示键被看门狗释放后，下一次刷新重新按住（保活期由 vkreal.js 统一维护）
            if (letter && vk.press && (!vk.held || !vk.held[letter])) {
                try { vk.press(letter); } catch (e) { }
            }
        }
        function cnUpdateHint() {
            if (pyPaused) { cnSetLetter(''); return; }
            var word = (typeof currentwords === 'string') ? currentwords : '';
            var typed = $('#InputWord').val() || '';
            if (!word) { cnSetLetter(''); return; }
            // 输入法组词时输入框里是拼音字母（如 "jing"），不能拿字母个数跟汉字个数比
            var idx = 0;
            while (idx < typed.length && idx < word.length && typed.charAt(idx) === word.charAt(idx)) { idx++; }
            if (idx >= word.length) { cnSetLetter(''); return; }
            var groups = cnGroups(word);
            if (idx >= groups.length) { cnSetLetter(''); return; }
            var buf = cnLetters(cnBuf);
            if (!buf) {
                // 没收到 compositionupdate 的浏览器：直接取输入框里当前字的拼音字母
                var tail = typed.substring(idx);
                var onlyLetters = tail.length > 0;
                for (var i = 0; i < tail.length; i++) {
                    var ch = tail.charAt(i);
                    if (!((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z'))) { onlyLetters = false; break; }
                }
                if (onlyLetters) { buf = cnLetters(tail); }
            }
            // 已输入的拼音可能跨过当前字（如 hui 打完还没选字）：逐字吃掉，
            // 吃完整字就把提示提前移到下一个字的第一个字母。
            var gi = idx;
            var remain = buf;
            while (gi < groups.length) {
                var gg = groups[gi] || '';
                if (!gg) { gi++; continue; }
                if (remain.length >= gg.length && remain.indexOf(gg) === 0) {
                    remain = remain.substring(gg.length);
                    gi++;
                    continue;
                }
                break;
            }
            if (gi >= groups.length) { cnSetLetter(''); return; }
            var cur = groups[gi] || '';
            var pos = (remain.length > 0 && cur.indexOf(remain) === 0) ? remain.length : 0;
            cnSetLetter(cur.charAt(pos));
        }
        $('#InputWord').on('compositionstart', function () { cnBuf = ''; });
        $('#InputWord').on('compositionupdate', function (e) {
            var oe = e.originalEvent || e;
            cnBuf = (oe && oe.data) ? oe.data : '';
            cnUpdateHint();
        });
        $('#InputWord').on('compositionend', function () { cnBuf = ''; window.setTimeout(cnUpdateHint, 0); });
        $(document).ready(function () {
            $('#InputWord').on('keyup input', function () { window.setTimeout(cnUpdateHint, 0); });
            var tw = document.getElementById('Typechinese');
            if (tw && window.MutationObserver) {
                new MutationObserver(function () { window.setTimeout(cnUpdateHint, 0); })
                    .observe(tw, { childList: true, characterData: true, subtree: true });
            }
            cnUpdateHint();
        });
        window.setInterval(function () { cnUpdateHint(); sync(); }, 600);
    })(jQuery);
    </script>
</asp:Content>
