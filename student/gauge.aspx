<%@ Page Title="" Language="C#" MasterPageFile="~/student/Scm.master" StylesheetTheme="Student"
    AutoEventWireup="true" CodeFile="gauge.aspx.cs" Inherits="Student_gauge" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cpcm" Runat="Server">

<style type="text/css">
    /* ============================================================
       整课评价填写页（ListMenu.Ltype=41）。
       视觉按「课程评价-页面预览图.html」实现：
         头部（标题 + 元信息 + 环形进度）+ 步骤条 + 左右两栏
         左：① 我的自评  ② 组内互评  底部一次提交
         右：进度卡 / 三档说明 / 匿名说明 / 评价说明

       所有类名统一加 cg- 前缀（course gauge）——
       预览稿里用的是 .card/.sec/.btn 这类通用名，直接搬进本系统
       会和母版、全局样式打架，故一律改名。
       ============================================================ */
    /* 2026-09-23 按反馈调整：① 页面限宽居中（原来铺满整屏太宽）
       ② 步骤条加重成页面最显眼的一处 ③ 五个区块各给一个不同的淡底色
       ④ 全局字号 +2px，各控件同步加大 */
    .cg-wrap { padding: 0 2px 36px; max-width: 1080px; margin: 0 auto; }
    .cg-wrap * { box-sizing: border-box; }

    /* ── 头部（淡蓝底） ── */
    .cg-head { display: flex; align-items: center; gap: 18px;
        background: linear-gradient(150deg, #f4f7ff 0%, #ffffff 78%);
        border: 1px solid #dbe4f7; border-radius: 16px; padding: 18px 20px; margin-bottom: 14px; }
    .cg-gh-l { flex: 1; min-width: 0; }
    .cg-gh-t { font-size: 21px; font-weight: 800; letter-spacing: -.3px; margin: 0 0 7px; color: #0f172a; }
    .cg-gh-m { font-size: 14px; color: #64748b; display: flex; gap: 15px; flex-wrap: wrap; }
    .cg-gh-m .k { color: #94a3b8; }
    .cg-ring { width: 78px; height: 78px; flex-shrink: 0; position: relative; }
    .cg-ring svg { width: 100%; height: 100%; transform: rotate(-90deg); }
    .cg-ring-v { position: absolute; top: 0; left: 0; right: 0; bottom: 0; display: flex;
        align-items: center; justify-content: center; font-size: 16px; font-weight: 800; color: #4f46e5; }

    /* ── 步骤条（不是选项卡：全部内容同屏展开，这里只做进度与定位）
       加大加色 + 左侧竖条 + 投影 —— 让它成为页面上最显眼的一处 ── */
    .cg-stepper { display: flex; align-items: center; gap: 16px; flex-wrap: wrap;
        background: linear-gradient(135deg, #eef2ff 0%, #e5ebff 100%);
        border: 1px solid #c7d2fe; border-left: 5px solid #4f46e5;
        border-radius: 14px; padding: 14px 20px; margin-bottom: 15px;
        box-shadow: 0 3px 12px rgba(79,70,229,.10); }
    .cg-step { display: flex; align-items: center; gap: 10px; font-size: 15px; font-weight: 800;
        color: #475569; cursor: pointer; }
    .cg-step:hover { color: #4338ca; }
    .cg-step .n { width: 27px; height: 27px; border-radius: 50%; background: #fff; color: #64748b;
        border: 1.5px solid #cbd5e1;
        display: flex; align-items: center; justify-content: center; font-size: 14px; font-weight: 800; flex-shrink: 0; }
    .cg-step .pg { font-size: 13px; color: #64748b; font-weight: 800;
        background: #fff; border-radius: 999px; padding: 3px 10px; }
    .cg-step.cur { color: #3730a3; }
    .cg-step.cur .n { background: #4f46e5; color: #fff; border-color: #4f46e5; box-shadow: 0 2px 8px rgba(79,70,229,.4); }
    .cg-step.cur .pg { color: #4338ca; }
    .cg-step.ok { color: #047857; }
    .cg-step.ok .n { background: #059669; color: #fff; border-color: #059669; }
    .cg-step.ok .pg { color: #047857; }
    .cg-sp { flex: 1; min-width: 10px; }
    .cg-sbtn { border: none; background: #4f46e5; color: #fff; border-radius: 11px; padding: 11px 22px;
        font-size: 15px; font-weight: 800; cursor: pointer; font-family: inherit;
        box-shadow: 0 4px 13px rgba(79,70,229,.30); }
    .cg-sbtn:disabled { background: #cbd5e1; color: #f8fafc; box-shadow: none; cursor: not-allowed; }
    /* 「提交后不能再修改」的两种提示：提交前是浅灰小字，提交后是绿色实标记 */
    .cg-lockhint { font-size: 13px; font-weight: 700; color: #94a3b8; }
    .cg-lockmark { font-size: 15px; font-weight: 800; color: #059669; }

    /* ── 两栏 ── */
    .cg-grid { display: grid; grid-template-columns: 1fr 322px; gap: 16px; align-items: start; }
    .cg-main { min-width: 0; }
    .cg-side { display: flex; flex-direction: column; gap: 13px; min-width: 0; }

    /* ── 区块（每块一个不同的淡底色，便于扫读时区分是哪一段） ── */
    .cg-sec { border: 1px solid #e6ecf5; border-radius: 16px; background: #fff; margin-bottom: 15px; overflow: hidden; }
    .cg-sec-h { display: flex; align-items: center; gap: 11px; padding: 14px 18px;
        border-bottom: 1px solid #eef2f8; background: #fcfdff; }
    .cg-sec-h .no { width: 26px; height: 26px; border-radius: 8px; background: #e0e7ff; color: #4338ca;
        font-size: 14px; font-weight: 800; display: flex; align-items: center; justify-content: center; flex-shrink: 0; }
    .cg-sec-h h3 { margin: 0; font-size: 16.5px; color: #0f172a; }
    .cg-sec-badge { margin-left: auto; font-size: 13px; font-weight: 800; padding: 3px 11px;
        border-radius: 999px; background: rgba(255,255,255,.88); color: #475569; white-space: nowrap; }
    .cg-sec-b { padding: 6px 18px 16px; }

    /* ① 我的自评 —— 淡蓝底 */
    #cg-sec-self { background: #f7f9ff; border-color: #dde5f8; }
    #cg-sec-self .cg-sec-h { background: #edf2ff; border-bottom-color: #dde5f8; }

    /* ② 组内互评 —— 淡青绿底 */
    #cg-sec-peer { background: #f5fcf9; border-color: #d5efe4; }
    #cg-sec-peer .cg-sec-h { background: #e6f8f1; border-bottom-color: #d5efe4; }
    #cg-sec-peer .cg-sec-h .no { background: #d1fae5; color: #047857; }

    /* 区块内说明条 */
    .cg-note { border-left: 4px solid #4f46e5; background: rgba(255,255,255,.82); border-radius: 0 10px 10px 0;
        padding: 11px 15px; font-size: 14px; color: #3730a3; line-height: 1.7; margin: 14px 0 2px; }
    #cg-sec-peer .cg-note { border-left-color: #059669; color: #065f46; }

    /* ② 区块里的「同学给我的平均」——白底压住青绿，一个人一行，不抢内容。
       刻意不用 .cg-note 的左侧竖条：两条长一样的条挨着会看不出是两件事。 ── */
    .cg-got { display: flex; align-items: center; gap: 12px; flex-wrap: wrap;
        background: rgba(255,255,255,.9); border: 1px solid #a7f3d0;
        border-radius: 11px; padding: 11px 15px; margin: 10px 0 2px; }
    .cg-got-t { font-size: 14px; font-weight: 800; color: #047857; }
    .cg-got-v { font-size: 17px; color: #059669; }
    .cg-got-d { margin-left: auto; font-size: 13.5px; color: #64748b; }

    /* ── 自评项 ── */
    .cg-si { padding: 14px 0; border-bottom: 1px dashed #dde5f8; }
    .cg-si:last-of-type { border-bottom: none; }
    .cg-qt { font-size: 15px; font-weight: 600; color: #334155; line-height: 1.55;
        margin-bottom: 11px; display: flex; gap: 9px; align-items: flex-start; }
    .cg-ix { font-size: 13px; font-weight: 800; color: #94a3b8; padding-top: 2px; min-width: 16px; flex-shrink: 0; }
    .cg-ladder { display: flex; gap: 8px; flex-wrap: wrap; padding-left: 25px; }
    .cg-lv { border: 1px solid #d7e0f0; background: #fff; border-radius: 10px; padding: 8px 15px;
        font-size: 14px; font-weight: 700; color: #64748b; cursor: pointer; font-family: inherit;
        display: flex; align-items: center; gap: 7px; }
    .cg-lv .s { color: #cbd5e1; letter-spacing: -1px; }
    .cg-lv:hover { border-color: #c7d2fe; color: #4f46e5; }
    .cg-lv.on { background: #4f46e5; border-color: #4f46e5; color: #fff; box-shadow: 0 3px 9px rgba(79,70,229,.26); }
    .cg-lv.on .s { color: #fde68a; }
    .cg-lv.ron { background: #fff; border-color: #d7e0f0; color: #475569; cursor: default; box-shadow: none; }
    .cg-lv.ron .s { color: #f59e0b; }
    .cg-lv[disabled] { cursor: default; }

    /* 自评反思输入 */
    .cg-ta-wrap { padding: 16px 0 4px; border-top: 1px dashed #dde5f8; margin-top: 8px; }
    .cg-ta-l { font-size: 14.5px; font-weight: 800; color: #334155; margin-bottom: 8px;
        display: flex; align-items: center; gap: 8px; }
    .cg-opt { font-size: 12px; font-weight: 700; color: #64748b; background: #eef2f8; border-radius: 6px; padding: 2px 9px; }
    .cg-textarea { width: 100%; border: 1px solid #d7e0f0; border-radius: 10px; padding: 11px 13px;
        font-size: 14.5px; resize: vertical; font-family: inherit; color: #334155; background: #fff;
        height: 76px; line-height: 1.65; }
    .cg-textarea:focus { outline: none; border-color: #a5b4fc; box-shadow: 0 0 0 3px rgba(79,70,229,.10); }
    .cg-readtext { font-size: 14.5px; color: #475569; line-height: 1.7; }
    .cg-none { color: #cbd5e1; }

    /* ── 组内互评：每位组员一块，纵向平铺 ──
       每块的背景由服务端按「组内序号」内联写出（PSN_BG，6 组"刚能分辨"的极淡色），
       所以这里**不能再写 background** —— 内联优先级更高，写了也没用，反而容易误读。
       边框统一用中性淡灰，这样 6 种底色配同一个框不会显得花。 ── */
    .cg-psn { border: 1px solid rgba(148,163,184,.22); border-radius: 13px;
        margin: 13px 0 0; overflow: hidden; background: #fff; }
    .cg-psn.done { border-color: #a7f3d0; }
    /* 块头用半透明白：既能和正文分开，又让底下的成员底色透出来一点 */
    .cg-psn-h { display: flex; align-items: center; gap: 10px; padding: 12px 15px;
        border-bottom: 1px solid rgba(148,163,184,.16); background: rgba(255,255,255,.62); }
    .cg-psn.done .cg-psn-h { border-bottom-color: #d1fae5; }
    .cg-av { width: 31px; height: 31px; border-radius: 9px; display: flex; align-items: center;
        justify-content: center; font-size: 14px; font-weight: 800; flex-shrink: 0; }
    .cg-nm { font-size: 15.5px; font-weight: 800; color: #0f172a; }
    .cg-stt { margin-left: auto; font-size: 13px; font-weight: 800; white-space: nowrap; }
    .cg-stt.no { color: #b45309; }
    .cg-stt.yes { color: #059669; }
    .cg-psn-b { padding: 9px 15px 14px; }
    /* 分隔虚线在极淡彩底上要稍深一点才看得见 */
    .cg-pr { display: flex; align-items: center; gap: 12px; padding: 8px 0;
        border-bottom: 1px dashed rgba(148,163,184,.24); }
    .cg-pr:last-of-type { border-bottom: none; }
    .cg-pr .t { flex: 1; font-size: 14px; color: #334155; line-height: 1.5; min-width: 0; }
    .cg-plv { display: flex; gap: 6px; flex-shrink: 0; }
    .cg-plv-b { width: 46px; height: 32px; border-radius: 8px; border: 1px solid #d7e0f0; background: #fff;
        color: #cbd5e1; font-size: 12.5px; font-weight: 800; cursor: pointer; font-family: inherit; letter-spacing: -1px; }
    .cg-plv-b:hover { border-color: #fcd34d; }
    .cg-plv-b.on { background: #f59e0b; border-color: #f59e0b; color: #fff; }
    .cg-plv-b.ron { background: #fff; border-color: #e2e8f0; color: #b45309; cursor: default; }
    .cg-plv-b[disabled] { cursor: default; }
    .cg-pnote { margin-top: 10px; }
    .cg-plab { font-size: 13.5px; font-weight: 800; color: #334155; margin-bottom: 6px;
        display: flex; align-items: center; gap: 8px; }
    .cg-req { font-size: 12px; font-weight: 700; color: #b91c1c; background: #fef2f2; border-radius: 6px; padding: 2px 8px; }
    .cg-pnote textarea { width: 100%; border: 1px solid #d7e0f0; border-radius: 9px; padding: 9px 12px;
        font-size: 14px; font-family: inherit; color: #334155; resize: vertical; height: 58px;
        line-height: 1.6; background: #fff; }
    .cg-pnote textarea:focus { outline: none; border-color: #a5b4fc; box-shadow: 0 0 0 3px rgba(79,70,229,.10); }
    .cg-cnt { font-size: 12.5px; color: #94a3b8; }
    .cg-cnt.req { color: #b91c1c; font-weight: 700; }
    .cg-cnt.ok { color: #059669; font-weight: 700; }
    .cg-pm { margin-top: 5px; display: flex; align-items: center; gap: 9px; }

    /* ── 提交区（淡暖底 —— 和上面三段明显分开，提示"该动手了"） ── */
    .cg-foot { display: flex; align-items: center; gap: 15px; flex-wrap: wrap;
        border: 1px solid #f2e3c8; border-radius: 16px;
        background: linear-gradient(155deg, #fffbf3, #fffdf9); padding: 17px 19px; margin-bottom: 15px; }
    .cg-fl { flex: 1; min-width: 220px; }
    .cg-ft { font-size: 15.5px; font-weight: 800; color: #7c2d12; margin-bottom: 4px; }
    .cg-fd { font-size: 13.5px; color: #a16207; line-height: 1.65; }
    .cg-btn { border: none; border-radius: 11px; padding: 12px 22px; font-size: 15px; font-weight: 800;
        cursor: pointer; font-family: inherit; white-space: nowrap; text-decoration: none; display: inline-block; }
    .cg-btn.primary { background: #4f46e5; color: #fff; box-shadow: 0 4px 12px rgba(79,70,229,.26); }
    .cg-btn.primary:disabled { background: #e2e8f0; color: #94a3b8; box-shadow: none; cursor: not-allowed; }
    .cg-btn.ghost { background: #fff; color: #334155; border: 1px solid #dbe6f5; }
    .cg-msg { display: none; font-size: 14.5px; line-height: 1.7; font-weight: 700; margin: -6px 0 15px; }
    .cg-msg.ok { display: block; color: #059669; }
    .cg-msg.err { display: block; color: #b91c1c; }

    /* ── 只读态横幅（淡绿底） ── */
    .cg-done { display: flex; align-items: center; gap: 14px; border: 1px solid #a7f3d0;
        background: linear-gradient(160deg, #ecfdf5, #f6fefb); border-radius: 16px; padding: 16px 19px; margin-bottom: 15px; }
    .cg-done .ic { width: 36px; height: 36px; border-radius: 11px; background: #059669; color: #fff;
        flex-shrink: 0; display: flex; align-items: center; justify-content: center; font-size: 18px; font-weight: 800; }
    .cg-done .db-t { font-size: 15.5px; font-weight: 800; color: #065f46; margin-bottom: 3px; }
    .cg-done .db-d { font-size: 13.5px; color: #047857; line-height: 1.65; }
    /* 两个等第方块（我的自评 / 同学评我）成组靠右 —— 靠外层统一 margin-left:auto，
       单个方块不能再各自 auto，否则两个都会被挤到最右、中间出现大空档 ── */
    .cg-done .cg-done-gs { margin-left: auto; display: flex; gap: 10px; flex-shrink: 0; }
    .cg-done .db-grade { text-align: center; background: #fff; border: 1px solid #a7f3d0;
        border-radius: 13px; padding: 9px 18px; white-space: nowrap; }
    .cg-done .db-grade b { display: block; font-size: 23px; line-height: 1.1; color: #059669; }
    .cg-done .db-grade span { font-size: 12.5px; color: #64748b; }

    /* ── 侧栏卡（四张各一个不同的淡底色） ── */
    .cg-pcard { border: 1px solid #dbe6f5; border-radius: 13px; background: #fff; overflow: hidden; }
    .cg-pcard-h { display: flex; align-items: center; gap: 9px; padding: 12px 14px; border-bottom: 1px solid #eef2f8; }
    .cg-pcard-i { width: 25px; height: 25px; border-radius: 7px; background: #e0e7ff; color: #4338ca;
        display: flex; align-items: center; justify-content: center; font-size: 13px; flex-shrink: 0; }
    .cg-pcard-t { font-size: 14.5px; font-weight: 800; margin: 0; color: #334155; }
    .cg-pcard-b { padding: 13px 14px; }
    .cg-side > .cg-pcard:nth-child(1) { background: #f7f9ff; border-color: #dde5f8; }
    .cg-side > .cg-pcard:nth-child(2) { background: #fdfaf4; border-color: #f0e5d0; }
    .cg-side > .cg-pcard:nth-child(3) { background: #f5fcf9; border-color: #d5efe4; }
    .cg-side > .cg-pcard:nth-child(4) { background: #faf8ff; border-color: #e5dffb; }
    .cg-pg-row { display: flex; align-items: center; font-size: 13.5px; font-weight: 700; color: #334155; margin-bottom: 6px; }
    .cg-pg-row .n { flex: 1; }
    .cg-pg-row .v { color: #4f46e5; font-weight: 800; }
    .cg-bar { height: 8px; border-radius: 999px; background: #e7edf8; overflow: hidden; margin-bottom: 12px; }
    .cg-bar i { display: block; height: 100%; width: 0; background: linear-gradient(90deg, #6366f1, #4f46e5); border-radius: 999px; }
    .cg-bar.g i { background: linear-gradient(90deg, #34d399, #059669); }
    .cg-pg-total { border-top: 1px dashed #e2e8f0; padding-top: 10px; margin-top: 2px;
        font-size: 13.5px; color: #64748b; display: flex; align-items: center; }
    .cg-pg-total b { margin-left: auto; font-size: 17px; color: #4f46e5; }
    .cg-list { margin: 0; padding: 0; list-style: none; }
    .cg-list li { display: flex; gap: 9px; font-size: 13.5px; color: #475569; line-height: 1.65;
        padding: 6px 0; border-bottom: 1px dashed rgba(148,163,184,.25); }
    .cg-list li:last-child { border-bottom: none; }
    .cg-list li .sk { color: #f59e0b; font-weight: 800; flex-shrink: 0; letter-spacing: -1px; }
    .cg-list li b { color: #334155; }
    .cg-list.tips li .sk { color: #94a3b8; }

    /* ── 空态（淡蓝底） ── */
    .cg-empty { border: 1px solid #e6ecf5; border-radius: 16px; background: #f9fbff; padding: 48px 26px; text-align: center; }
    .cg-empty h3 { margin: 0 0 8px; font-size: 17.5px; color: #0f172a; }
    .cg-empty p { margin: 0 auto; font-size: 14.5px; color: #94a3b8; max-width: 470px; line-height: 1.7; }

    @media (max-width: 1100px) {
        .cg-wrap { max-width: 100%; }
        .cg-grid { grid-template-columns: 1fr; }
        .cg-side { flex-direction: row; flex-wrap: wrap; }
        .cg-side .cg-pcard { flex: 1 1 250px; }
    }
    @media (max-width: 640px) {
        .cg-head { padding: 14px 15px; }
        .cg-gh-t { font-size: 18px; }
        .cg-sec-b { padding-left: 13px; padding-right: 13px; }
        .cg-ladder { padding-left: 0; }
        .cg-pr { flex-wrap: wrap; }
    }
</style>

<div class="cg-wrap">
    <asp:Literal ID="LitGauge" runat="server" />
</div>

<script type="text/javascript">
    /* ============================================================
       整课评价前端。
       服务端已把「已填内容」写进 DOM（.cg-lv.on / textarea 的初值），
       这里只负责：点选 → 实时算进度 → 本地校验 → POST → 成功刷新。

       注意：刷新进度时**只改文本/宽度，不重建 DOM**，
       否则正在输入的建议框会失焦（预览稿的 refreshLive 就是这个思路）。
       ============================================================ */
    (function () {
        var root = document.querySelector(".cg-form");
        if (!root) { return; }

        var postUrl = root.getAttribute("data-url");
        var NOTE_MIN = 10;
        var nPeerTotal = 0;

        var all = function (sel, sc) {
            var list = (sc || root).querySelectorAll(sel);
            var arr = [];
            for (var i = 0; i < list.length; i++) { arr.push(list[i]); }
            return arr;
        };
        var one = function (sel, sc) { return (sc || root).querySelector(sel); };

        /* ── 读取当前选择 ── */
        function pickSelf(box) {
            var b = box.querySelector(".cg-lv.on");
            return b ? parseInt(b.getAttribute("data-v"), 10) : 0;
        }
        function pickPeer(cell) {
            var b = cell.querySelector(".cg-plv-b.on");
            return b ? parseInt(b.getAttribute("data-v"), 10) : 0;
        }
        function selfBoxes() { return all(".cg-si"); }
        function peerBoxes() { return all(".cg-psn"); }
        function selfDone() {
            var n = 0, bs = selfBoxes();
            for (var i = 0; i < bs.length; i++) { if (pickSelf(bs[i]) > 0) { n++; } }
            return n;
        }
        function selfAvg() {
            var sum = 0, n = 0, bs = selfBoxes();
            for (var i = 0; i < bs.length; i++) {
                var v = pickSelf(bs[i]);
                if (v > 0) { sum += v; n++; }
            }
            return n > 0 ? sum / n : 0;
        }
        function peerCells(psn) { return all(".cg-pr", psn); }
        function peerNoteEl(psn) { return psn.querySelector(".cg-pnote textarea"); }
        function noteLen(psn) {
            var t = peerNoteEl(psn);
            return t ? t.value.replace(/\s/g, "").length : 0;
        }
        function peerPassed(psn) {
            var cs = peerCells(psn);
            for (var i = 0; i < cs.length; i++) {
                if (pickPeer(cs[i]) <= 0) { return false; }
            }
            return cs.length > 0 && noteLen(psn) >= NOTE_MIN;
        }
        function peerDone() {
            var n = 0, bs = peerBoxes();
            for (var i = 0; i < bs.length; i++) { if (peerPassed(bs[i])) { n++; } }
            return n;
        }
        function selfOk() { return selfBoxes().length === 0 || selfDone() >= selfBoxes().length; }
        function peerOk() { return peerBoxes().length === 0 || peerDone() >= peerBoxes().length; }
        function canSubmit() { return selfOk() && peerOk(); }

        function blockReason() {
            var bs = selfBoxes();
            if (bs.length > 0 && selfDone() < bs.length) {
                return "自评还有 " + (bs.length - selfDone()) + " 项没选";
            }
            var ps = peerBoxes();
            for (var i = 0; i < ps.length; i++) {
                var nm = ps[i].getAttribute("data-name") || ("第 " + (i + 1) + " 位组员");
                var cs = peerCells(ps[i]);
                for (var j = 0; j < cs.length; j++) {
                    if (pickPeer(cs[j]) <= 0) { return nm + " 的互评还有没选的项"; }
                }
                if (noteLen(ps[i]) < NOTE_MIN) {
                    return "给 " + nm + " 的建议还差 " + (NOTE_MIN - noteLen(ps[i])) + " 个字";
                }
            }
            return "";
        }

        function gradeOf(avg) {
            if (avg >= 2.6) { return { k: "A", n: "优秀", c: "#059669" }; }
            if (avg >= 2.0) { return { k: "B", n: "良好", c: "#4f46e5" }; }
            if (avg >= 1.3) { return { k: "C", n: "合格", c: "#b45309" }; }
            return { k: "D", n: "待努力", c: "#b91c1c" };
        }

        /* ── 实时刷新（只改文本，不重建 DOM） ── */
        /* ⚠ 步骤条标题（「我的自评」/「组内互评」）是服务端写在 .n 与 .pg 之间的**静态文本**，
           这里只该更新右边的进度胶囊 .pg。
           2026-09-23 修：原来写的是 pg.innerHTML = txt + " " + sub，把标题又写了一遍，
           页面上就显示成「我的自评 我的自评 0/6 项」。 */
        function setStep(id, done, cur, num, sub) {
            var el = document.getElementById(id);
            if (!el) { return; }
            var n = el.querySelector(".n");
            var pg = el.querySelector(".pg");
            el.className = "cg-step" + (done ? " ok" : (cur ? " cur" : ""));
            if (n) { n.innerHTML = done ? "&#10003;" : num; }
            if (pg) { pg.innerHTML = sub; }
        }

        function refresh() {
            var sb = selfBoxes(), ps = peerBoxes();
            var sd = selfDone(), pd = peerDone();
            var total = (sb.length > 0 ? 1 : 0) + ps.length;
            var got = (selfOk() && sb.length > 0 ? 1 : 0) + pd;
            var pct = total > 0 ? Math.round(got * 100 / total) : 0;

            // 环形进度
            var v = one(".cg-ring-v");
            if (v) { v.innerHTML = pct + "%"; }
            var arc = one(".cg-ring-arc");
            if (arc) {
                var c = parseFloat(arc.getAttribute("data-c"));
                arc.setAttribute("stroke-dashoffset", (c * (1 - pct / 100)).toFixed(1));
            }

            // 步骤条
            setStep("cg-step-self", sb.length > 0 && sd >= sb.length, sd > 0,
                "1", sd + "/" + sb.length + " 项");
            setStep("cg-step-peer", ps.length > 0 && pd >= ps.length, sd > 0,
                "2", pd + "/" + ps.length + " 人");

            // 侧栏进度（外层 div 切完成色，内层 i 设宽度，分开取）
            var t1 = document.getElementById("cg-tx-self");
            var w1 = document.getElementById("cg-bw-self");
            var b1 = document.getElementById("cg-bar-self");
            if (t1) { t1.innerHTML = sd + " / " + sb.length + " 项"; }
            if (b1) { b1.style.width = (sb.length > 0 ? Math.round(sd * 100 / sb.length) : 0) + "%"; }
            if (w1) { w1.className = (sb.length > 0 && sd >= sb.length) ? "cg-bar g" : "cg-bar"; }

            var t2 = document.getElementById("cg-tx-peer");
            var w2 = document.getElementById("cg-bw-peer");
            var b2 = document.getElementById("cg-bar-peer");
            if (t2) { t2.innerHTML = pd + " / " + ps.length + " 人"; }
            if (b2) { b2.style.width = (ps.length > 0 ? Math.round(pd * 100 / ps.length) : 0) + "%"; }
            if (w2) { w2.className = (ps.length > 0 && pd >= ps.length) ? "cg-bar g" : "cg-bar"; }
            var pt = document.getElementById("cg-pct-total");
            if (pt) { pt.innerHTML = pct + "%"; }
            var gr = document.getElementById("cg-side-grade");
            if (gr) {
                if (sd > 0) {
                    var g = gradeOf(selfAvg());
                    gr.innerHTML = g.k + " " + g.n;
                    gr.style.color = g.c;
                } else {
                    gr.innerHTML = "—";
                    gr.style.color = "#94a3b8";
                }
            }

            // 每个组员的「待评价 / ✓ 已评」
            for (var i = 0; i < ps.length; i++) {
                var ok = peerPassed(ps[i]);
                var st = ps[i].querySelector(".cg-stt");
                if (st) {
                    st.className = "cg-stt " + (ok ? "yes" : "no");
                    st.innerHTML = ok ? "&#10003; 已评" : "待评价";
                }
                ps[i].className = "cg-psn" + (ok ? " done" : "");
            }

            // 底部提交区
            var ok2 = canSubmit();
            var ft = document.getElementById("cg-foot-t");
            var fd = document.getElementById("cg-foot-d");
            if (ft) { ft.innerHTML = ok2 ? "都填好了，可以提交" : ("还差一点：" + blockReason()); }
            if (fd) {
                fd.innerHTML = ok2
                    ? "提交后这节课的评价就不能再改了。"
                    : ("自评 " + sd + "/" + sb.length + " 项 · 组内互评 " + pd + "/" + ps.length + " 人");
            }
            var btns = all(".cg-submit");
            for (var b = 0; b < btns.length; b++) { btns[b].disabled = !ok2; }
        }

        /* ── 点击：自评档位 / 组评档位 ── */
        function markOn(el, cls) {
            var sib = el.parentNode.childNodes;
            for (var i = 0; i < sib.length; i++) {
                var s = sib[i];
                if (s.nodeType === 1 && s.className && String(s.className).indexOf(cls) === 0) {
                    s.className = cls;
                }
            }
            el.className = cls + " on";
        }

        root.onclick = function (ev) {
            var el = ev.target || window.event.srcElement;
            while (el && el !== root) {
                var cn = el.className ? String(el.className) : "";
                if (cn.indexOf("cg-lv") === 0 && cn.indexOf("ron") < 0) {
                    markOn(el, "cg-lv");
                    refresh();
                    return;
                }
                if (cn.indexOf("cg-plv-b") === 0 && cn.indexOf("ron") < 0) {
                    markOn(el, "cg-plv-b");
                    refresh();
                    return;
                }
                el = el.parentNode;
            }
        };

        /* ── 建议字数计数（只改计数，不重建） ── */
        root.onkeyup = function (ev) {
            var el = ev.target || window.event.srcElement;
            if (!el || !el.tagName || el.tagName.toLowerCase() !== "textarea") { return; }
            var box = el.parentNode.querySelector(".cg-cnt");
            if (box) {
                var need = NOTE_MIN - el.value.replace(/\s/g, "").length;
                if (need > 0) {
                    box.className = "cg-cnt req";
                    box.innerHTML = "还差 " + need + " 个字";
                } else {
                    box.className = "cg-cnt ok";
                    box.innerHTML = "&#10003; 已够 " + NOTE_MIN + " 字";
                }
            }
            refresh();
        };

        /* ── 收集并提交 ── */
        function collect() {
            var fd = new FormData();
            fd.append("lid", root.getAttribute("data-lid"));
            fd.append("cid", root.getAttribute("data-cid"));

            var sb = selfBoxes();
            if (sb.length > 0) {
                var parts = [];
                for (var i = 0; i < sb.length; i++) {
                    var v = pickSelf(sb[i]);
                    if (v <= 0) { return { err: "自评第 " + (i + 1) + " 项还没有选。" }; }
                    parts.push(sb[i].getAttribute("data-idx") + ":" + v);
                }
                fd.append("selfSel", parts.join("|"));
                var st = one(".cg-selfnote");
                fd.append("selfNote", st ? st.value : "");
            }

            var ps = peerBoxes();
            fd.append("peerCount", ps.length);
            for (var j = 0; j < ps.length; j++) {
                var nm = ps[j].getAttribute("data-name") || ("第 " + (j + 1) + " 位组员");
                var cs = peerCells(ps[j]);
                var sel = [];
                for (var m = 0; m < cs.length; m++) {
                    var pv = pickPeer(cs[m]);
                    if (pv <= 0) { return { err: "给 " + nm + " 的互评第 " + (m + 1) + " 项还没有选。" }; }
                    sel.push(cs[m].querySelector(".cg-plv").getAttribute("data-idx") + ":" + pv);
                }
                var ta = peerNoteEl(ps[j]);
                var raw = ta ? ta.value : "";
                if (raw.replace(/\s/g, "").length < NOTE_MIN) {
                    return { err: "给 " + nm + " 的建议还差 " + (NOTE_MIN - raw.replace(/\s/g, "").length) + " 个字（要具体，不要只写「很好」「加油」）。" };
                }
                fd.append("p" + j + "num", ps[j].getAttribute("data-num"));
                fd.append("p" + j + "sel", sel.join("|"));
                fd.append("p" + j + "note", raw);
            }
            return { fd: fd };
        }

        /* 给每位组员都打了满星 → 提交前再确认一次（预览稿的硬约束之一） */
        function allFull() {
            var ps = peerBoxes();
            if (ps.length === 0) { return false; }
            for (var i = 0; i < ps.length; i++) {
                var cs = peerCells(ps[i]);
                for (var j = 0; j < cs.length; j++) {
                    if (pickPeer(cs[j]) !== 3) { return false; }
                }
            }
            return true;
        }

        var msg = one(".cg-msg");

        function say(ok, text) {
            if (!msg) { return; }
            msg.className = "cg-msg " + (ok ? "ok" : "err");
            msg.innerHTML = text;
        }

        root.onsubmit = function () { return false; };

        var btns = all(".cg-submit");
        for (var k = 0; k < btns.length; k++) {
            btns[k].onclick = function () {
                var box = collect();
                if (box.err) { say(false, box.err); return; }

                if (allFull() && !window.confirm("你给每位组员每一项都打了 ★★★。\n请再想一想，一定有可以更好的地方 —— 确定要这样提交吗？")) {
                    return;
                }

                var btn = this;
                btn.disabled = true;
                var old = btn.innerHTML;
                btn.innerHTML = "提交中…";
                say(true, "正在提交，请不要关闭页面…");

                var xhr = new XMLHttpRequest();
                xhr.open("POST", postUrl, true);
                xhr.onreadystatechange = function () {
                    if (xhr.readyState !== 4) { return; }
                    btn.disabled = false;
                    btn.innerHTML = old;
                    var res = null;
                    try { res = JSON.parse(xhr.responseText); } catch (e) { res = null; }
                    if (!res) { say(false, "提交失败：服务器没有返回有效结果，请刷新后重试。"); return; }
                    if (res.ok) {
                        say(true, "提交成功，正在刷新…");
                        window.location.reload();
                    } else {
                        say(false, res.msg || "提交失败，请重试。");
                    }
                };
                xhr.send(box.fd);
            };
        }

        /* 步骤条点击定位（inline onclick 需要全局函数） */
        window.cgJump = function (id) {
            var el = document.getElementById(id);
            if (el && el.scrollIntoView) { el.scrollIntoView(); }
        };

        refresh();
    })();
</script>

</asp:Content>
