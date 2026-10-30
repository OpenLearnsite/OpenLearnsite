<%@ Page Title="学案评价汇总" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="gaugesum.aspx.cs" Inherits="Teacher_gaugesum" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <style type="text/css">
        .gs-wrap { max-width: 1440px; margin: 0 auto; padding: 0 4px 40px; }
        .gs-wrap * { box-sizing: border-box; }

        /* ── 头部 ──
           布局与文案保持原样（eyebrow → 标题 → 一句说明 → 信息行，右侧按钮），
           **只把底色换成蓝色渐变** —— 与 teacher/gaugeterm.aspx「课堂评价 · 学期汇总」
           同一套，两页来回看（学期汇总点学案名 → 跳到这里）不会跳戏。 */
        .gs-hero { display: flex; align-items: flex-start; justify-content: space-between; gap: 16px;
            background: linear-gradient(135deg, #1d4ed8 0%, #2563eb 55%, #38bdf8 100%);
            color: #fff; border-radius: 14px; padding: 18px 22px; margin-bottom: 14px; }
        .gs-hero-eye { font-size: 12px; font-weight: 700; letter-spacing: .08em;
            text-transform: uppercase; opacity: .78; }
        .gs-hero .hl { min-width: 0; }
        .gs-hero h2 { margin: 3px 0 6px; font-size: 24px; font-weight: 800; color: #fff; }
        .gs-hero-sub { font-size: 14px; line-height: 1.75; opacity: .94; max-width: 1000px; }
        .gs-hero .meta { font-size: 13.5px; margin-top: 11px; display: flex; gap: 16px; flex-wrap: wrap; }
        .gs-hero .meta .k { color: rgba(255,255,255,.72); }
        .gs-hero .meta b { color: #fff; }
        .gs-hero .acts { display: flex; gap: 9px; flex-wrap: wrap; flex-shrink: 0; }

        /* 蓝底上的按钮（导出） */
        .gs-hbtn { border: 1px solid rgba(255,255,255,.6); background: rgba(255,255,255,.16); color: #fff;
            border-radius: 9px; padding: 8px 16px; font-size: 13.5px; font-weight: 700;
            cursor: pointer; font-family: inherit; }
        .gs-hbtn:hover { background: rgba(255,255,255,.3); border-color: #fff; }
        /* 同款按钮样式给 <a> 用（去下划线、行内块、垂直居中对齐按钮） */
        .gs-hlink { display: inline-block; text-decoration: none; }

        /* 白底上的按钮（工具条里的刷新） */
        .gs-pbtn { border: 1px solid #dbe3ee; background: #fff; color: #475569; border-radius: 9px;
            padding: 7px 15px; font-size: 13px; font-weight: 700; cursor: pointer; font-family: inherit; }
        .gs-pbtn:hover { border-color: #2563eb; color: #2563eb; background: #f8fbff; }

        /* ── 工具条 ── */
        .gs-tbar { display: flex; align-items: center; gap: 13px; flex-wrap: wrap; background: #fff;
            border: 1px solid #e6ecf5; border-radius: 12px; padding: 11px 15px; margin-bottom: 13px; }
        .gs-tbar .gs-fl { display: flex; align-items: center; gap: 7px; }
        .gs-tbar .gs-fl label { font-size: 12.5px; font-weight: 700; color: #64748b; }
        .gs-tbar .gs-sp { flex: 1; min-width: 8px; }
        .gs-sel { border: 1px solid #dbe3ee; background: #fff; border-radius: 8px; padding: 6px 10px;
            font-size: 13px; color: #334155; font-family: inherit; font-weight: 600; max-width: 320px; }
        .gs-sel:focus { outline: none; border-color: #a5b4fc; box-shadow: 0 0 0 3px rgba(79,70,229,.08); }
        .gs-msg { font-size: 12.5px; font-weight: 700; color: #16a34a; }

        /* ── 统计卡 ── */
        .gs-stats { display: grid; grid-template-columns: repeat(4, 1fr); gap: 12px; margin-bottom: 14px; }
        .gs-stat { background: #fff; border: 1px solid #e6ecf5; border-radius: 13px; padding: 13px 15px; }
        .gs-stat .k { font-size: 12px; color: #94a3b8; font-weight: 700; margin-bottom: 5px; }
        .gs-stat .v { font-size: 25px; font-weight: 800; letter-spacing: -.5px; line-height: 1.15; color: #0f172a; }
        .gs-stat .v small { font-size: 12.5px; font-weight: 700; color: #94a3b8; margin-left: 3px; }
        .gs-stat .s { font-size: 12px; color: #64748b; margin-top: 4px; line-height: 1.55; }
        .gs-v-ok { color: #059669; } .gs-v-pri { color: #4f46e5; }
        .gs-v-warn { color: #b45309; } .gs-v-gray { color: #475569; }

        /* 等第分布条 */
        .gs-gdist { display: flex; height: 10px; border-radius: 999px; overflow: hidden; margin-top: 8px; background: #f1f5f9; }
        .gs-gdist i { display: block; height: 100%; }
        .gs-gd1 { background: #059669; } .gs-gd2 { background: #22c55e; }
        .gs-gd3 { background: #f59e0b; } .gs-gd4 { background: #cbd5e1; }
        .gs-glegend { display: flex; gap: 11px; flex-wrap: wrap; font-size: 11.5px; color: #64748b;
            margin-top: 7px; font-weight: 600; }
        .gs-glegend span i { display: inline-block; width: 8px; height: 8px; border-radius: 2px; margin-right: 4px; }

        /* ── 表格块 ── */
        .gs-tblwrap { background: #fff; border: 1px solid #e6ecf5; border-radius: 13px; overflow: hidden; margin-bottom: 14px; }
        .gs-tblh { display: flex; align-items: center; gap: 11px; padding: 13px 16px;
            border-bottom: 1px solid #eef2f8; background: #fcfdff; }
        .gs-tblh h3 { margin: 0; font-size: 16px; color: #0f172a; font-weight: 800; }
        .gs-tblh .sub { font-size: 12.5px; color: #94a3b8; margin-left: auto; line-height: 1.6; }
        .gs-sectbtn { border: 1px solid #dbe3ee; background: #fff; color: #475569; border-radius: 9px;
            padding: 6px 13px; font-size: 12.5px; font-weight: 700; cursor: pointer;
            font-family: inherit; white-space: nowrap; flex-shrink: 0; }
        .gs-sectbtn:hover { border-color: #a5b4fc; color: #4f46e5; }

        table.gs-tb { width: 100%; border-collapse: collapse; font-size: 13.5px; }
        table.gs-tb th { background: #f8fafc; color: #475569; font-weight: 800; text-align: left;
            padding: 10px 12px; border-bottom: 1px solid #e6ecf5; white-space: nowrap; font-size: 12.5px; }
        table.gs-tb th.c { text-align: center; }
        table.gs-tb td { padding: 9px 12px; border-bottom: 1px solid #eef2f8; color: #334155; vertical-align: middle; }
        table.gs-tb td.c { text-align: center; }
        table.gs-tb tr.gs-last td { border-bottom: none; }
        table.gs-tb tr.gs-xr { cursor: pointer; }
        table.gs-tb tr.gs-xr:hover td { background: #fbfdff; }
        table.gs-tb tr.gs-open td { background: #f5f7ff; }
        table.gs-tb td.gs-name { font-weight: 700; color: #0f172a; }
        table.gs-tb td.gs-snum { color: #94a3b8; font-size: 12.5px; font-weight: 600; }
        table.gs-tb tr.gs-sum td { background: #f8fafc; font-weight: 800; }

        /* 角色色标 */
        .gs-role { display: inline-flex; align-items: center; gap: 5px; font-size: 12.5px; font-weight: 700; color: #475569; }
        .gs-role i { width: 9px; height: 9px; border-radius: 50%; display: block; flex-shrink: 0; }
        .gs-r-self i { background: #6366f1; } .gs-r-peer i { background: #0ea5e9; } .gs-r-teach i { background: #f59e0b; }

        /* 环节类型标签 */
        .gs-mtag { display: inline-block; font-size: 11.5px; font-weight: 800; padding: 2px 9px;
            border-radius: 6px; background: #f1f5f9; color: #64748b; white-space: nowrap; }
        .gs-mtag.whole { background: #eef2ff; color: #4338ca; }
        /* 收集表（v36）：它不是 ListMenu 环节，用青色标签与环节/整课区分开 */
        .gs-mtag.qf { background: #ecfeff; color: #0e7490; }

        /* 色阶格 */
        .gs-cv { display: inline-flex; align-items: center; justify-content: center; min-width: 46px;
            padding: 3px 7px; border-radius: 7px; font-weight: 800; font-size: 12.5px; }
        .gs-cv.h1 { background: #d1fae5; color: #047857; }
        .gs-cv.h2 { background: #dcfce7; color: #15803d; }
        .gs-cv.h3 { background: #fef3c7; color: #b45309; }
        .gs-cv.h4 { background: #fee2e2; color: #b91c1c; }
        .gs-cv.h0 { background: #f8fafc; color: #cbd5e1; border: 1px dashed #e2e8f0; }

        /* 迷你档位块（学生明细的每环节）—— v14 起块内显示档位分（1/2/3），不再只是纯色块 */
        .gs-mini { display: inline-flex; align-items: center; justify-content: center;
            width: 28px; height: 20px; border-radius: 6px; vertical-align: middle;
            font-style: normal; font-size: 12px; font-weight: 800; line-height: 1; }
        .gs-mini.h1 { background: #6ee7b7; color: #065f46; }
        .gs-mini.h2 { background: #a7f3d0; color: #047857; }
        .gs-mini.h3 { background: #fde68a; color: #92400e; }
        .gs-mini.h4 { background: #fecaca; color: #991b1b; }
        .gs-mini.h0 { background: #f8fafc; color: #cbd5e1; border: 1px dashed #e2e8f0; }

        /* 等第标签 */
        .gs-gr { display: inline-block; font-size: 12px; font-weight: 800; padding: 2px 10px;
            border-radius: 999px; white-space: nowrap; }
        .gs-gr1 { background: #ecfdf5; color: #047857; border: 1px solid #a7f3d0; }
        .gs-gr2 { background: #f0fdf4; color: #15803d; border: 1px solid #bbf7d0; }
        .gs-gr3 { background: #fffbeb; color: #b45309; border: 1px solid #fde68a; }
        .gs-gr4 { background: #f1f5f9; color: #64748b; border: 1px solid #e2e8f0; }

        /* v49：「8/12 67%」作品分写法 + 已交未评提示。
           0 分用红（0/12 0% 也要看得见，不能和「未评」混在一起）。 */
        .gs-sc12 { display: inline-block; font-size: 12px; font-weight: 700; white-space: nowrap; }
        .gs-sc12 b { font-size: 13px; }
        .gs-sc12.gs-gr1 { color: #047857; }
        .gs-sc12.gs-gr2 { color: #15803d; }
        .gs-sc12.gs-gr3 { color: #b45309; }
        .gs-sc12.gs-gr4 { color: #b91c1c; }
        .gs-pend { display: inline-block; font-size: 11.5px; font-weight: 700; white-space: nowrap;
            padding: 1px 8px; border-radius: 999px; background: #fef3c7; color: #92400e;
            border: 1px solid #fde68a; }

        /* ── 展开区（环节 → 量规与均分） ── */
        table.gs-tb tr.gs-xd td { padding: 0; background: #fbfcff; border-bottom: 1px solid #eef2f8; }
        .gs-xin { padding: 14px 18px 16px; }
        .gs-rule-ttl { display: flex; align-items: center; gap: 9px; flex-wrap: wrap;
            font-size: 13px; font-weight: 800; color: #334155; margin-bottom: 11px; }
        .gs-rule-ttl .hint { font-size: 12px; font-weight: 600; color: #94a3b8; }
        .gs-badge2 { font-size: 11px; font-weight: 800; padding: 1px 8px; border-radius: 999px;
            background: #eef2ff; color: #4338ca; }
        .gs-ritem { display: flex; align-items: center; gap: 10px; padding: 6px 0; font-size: 13px; }
        .gs-ritem .ix { width: 20px; color: #94a3b8; font-weight: 800; flex-shrink: 0; }
        .gs-ritem .txt { flex: 1; min-width: 0; color: #334155; line-height: 1.5; }
        .gs-mbar { flex: 0 0 230px; height: 9px; background: #eef2f8; border-radius: 999px; overflow: hidden; }
        .gs-mbar i { display: block; height: 100%; border-radius: 999px;
            background: linear-gradient(90deg, #818cf8, #6366f1); }
        .gs-mbar i.low { background: linear-gradient(90deg, #fcd34d, #f59e0b); }
        .gs-ritem .avg { width: 50px; text-align: right; font-weight: 800; color: #4f46e5; }
        .gs-worksum { display: flex; align-items: center; gap: 18px; flex-wrap: wrap;
            border-top: 1px dashed #eef2f8; margin-top: 12px; padding-top: 11px;
            font-size: 12.5px; color: #475569; }
        .gs-worksum b { color: #0f172a; }
        .gs-gchip { display: inline-block; margin-left: 5px; padding: 1px 8px; border-radius: 6px;
            font-size: 11.5px; font-weight: 800; background: #dcfce7; color: #15803d; }
        .gs-warnline { color: #b45309; font-weight: 800; }
        .gs-exbtn { display: inline-block; border: 1px solid #dbe3ee; background: #fff; color: #4f46e5;
            border-radius: 8px; padding: 5px 12px; font-size: 12px; font-weight: 800;
            text-decoration: none; white-space: nowrap; }
        .gs-exbtn:hover { border-color: #a5b4fc; background: #f8faff; }

        /* ── 明细表（学生 → 每环节逐项） ── */
        .gs-dwrap { padding: 13px 18px 15px; }
        .gs-dwrap .dh { font-size: 13px; font-weight: 800; color: #4338ca; margin-bottom: 9px; }
        table.gs-dtbl { width: 100%; border-collapse: collapse; font-size: 13px; }
        table.gs-dtbl th { background: #f1f5f9; color: #475569; font-weight: 800; text-align: left;
            padding: 8px 10px; font-size: 12px; white-space: nowrap; }
        table.gs-dtbl td { padding: 9px 10px; border-bottom: 1px dashed #eef2f8; vertical-align: top; color: #334155; }
        table.gs-dtbl tr:last-child td { border-bottom: none; }
        table.gs-dtbl td.ai { color: #94a3b8; font-weight: 700; font-size: 12.5px; }
        .gs-actname { font-weight: 800; color: #0f172a; }
        .gs-actsub { display: block; font-size: 12px; color: #94a3b8; margin-top: 2px; }
        .gs-lvrow { display: inline-flex; align-items: center; gap: 5px; flex-wrap: wrap; }
        .gs-lv { display: inline-flex; align-items: center; justify-content: center; width: 25px; height: 25px;
            border-radius: 6px; font-size: 13px; font-weight: 800; font-style: normal; flex-shrink: 0; }
        .gs-lv.x3 { background: #d1fae5; color: #047857; }
        .gs-lv.x2 { background: #dbeafe; color: #1d4ed8; }
        .gs-lv.x1 { background: #ffedd5; color: #c2410c; }
        .gs-lv.xn { background: #f8fafc; color: #cbd5e1; border: 1px dashed #e2e8f0; }
        .gs-lvsum { margin-left: 8px; font-weight: 800; color: #0f172a; font-size: 13px; }
        .gs-lvraw { margin-left: 5px; font-weight: 600; color: #94a3b8; font-size: 11.5px; }
        .gs-dtq { font-size: 12.5px; color: #475569; line-height: 1.65; }
        .gs-empty { font-size: 12.5px; color: #b6c2d4; }
        .gs-lvlegend { font-size: 12px; color: #64748b; line-height: 1.9; margin-top: 11px;
            border-top: 1px dashed #eef2f8; padding-top: 10px; }
        .gs-lvlegend b.x3 { color: #047857; } .gs-lvlegend b.x2 { color: #1d4ed8; }
        .gs-lvlegend b.x1 { color: #c2410c; }

        /* ── 附加分细目（学生展开区底部） ── */
        .gs-bonus { margin-top: 12px; border: 1px solid #e6ecf5; border-radius: 11px;
            background: #fcfdff; padding: 11px 14px; }
        .gs-bonus-h { font-size: 13px; font-weight: 800; color: #334155; margin-bottom: 9px; }
        .gs-bonus-h b { font-size: 16px; }
        .gs-bonus-h b.up, .gs-bchip.up, .gs-att1 b.up { color: #047857; }
        .gs-bonus-h b.dn, .gs-bchip.dn, .gs-att1 b.dn { color: #b91c1c; }
        .gs-bonus-row { display: flex; gap: 8px; flex-wrap: wrap; margin-bottom: 9px; }
        .gs-bchip { display: inline-block; font-size: 12.5px; font-weight: 700; color: #64748b;
            background: #f1f5f9; border-radius: 7px; padding: 3px 10px; }
        .gs-bchip.up { background: #ecfdf5; }
        .gs-bchip.dn { background: #fef2f2; }
        .gs-bonus-att { font-size: 12.5px; color: #475569; line-height: 2; }
        .gs-bonus-att .lbl { font-weight: 800; color: #334155; margin-right: 4px; }
        .gs-att1 { display: inline-block; margin-right: 10px; background: #fff;
            border: 1px solid #eef2f8; border-radius: 6px; padding: 1px 8px; }
        .gs-bonus-note { font-size: 12px; color: #94a3b8; line-height: 1.7; margin-top: 8px;
            border-top: 1px dashed #eef2f8; padding-top: 7px; }

        /* 明细格里的小字补充（作品投票那行） */
        .gs-dtsub { font-size: 11.5px; color: #94a3b8; margin-top: 4px; line-height: 1.6; }
        /* 口径说明里的代码词 */
        .gs-card code { background: #f1f5f9; border-radius: 4px; padding: 0 4px;
            font-size: 12px; color: #4338ca; }

        /* 提示条 */
        .gs-note { border-left: 3px solid #4f46e5; background: #eef2ff; border-radius: 0 9px 9px 0;
            padding: 10px 14px; font-size: 12.5px; color: #3730a3; line-height: 1.7; margin: 12px 0 2px; }
        .gs-note.ghost { border-left-color: #cbd5e1; background: #f8fafc; color: #475569; }
        .gs-card { background: #fff; border: 1px solid #e6ecf5; border-radius: 13px; padding: 14px 16px; margin-bottom: 14px; }
        .gs-card h3 { margin: 0 0 10px; font-size: 15px; color: #0f172a; font-weight: 800; }
        .gs-note-in { font-size: 12.5px; color: #64748b; line-height: 2; }
        .gs-note-in b { color: #334155; }
        .gs-empty-box { padding: 30px; text-align: center; color: #94a3b8; font-size: 13.5px; line-height: 1.9; }

        @media (max-width: 1180px) {
            .gs-stats { grid-template-columns: repeat(2, 1fr); }
            .gs-mbar { flex: 0 0 140px; }
        }
        @media (max-width: 760px) {
            .gs-hero { flex-wrap: wrap; }
            .gs-stats { grid-template-columns: 1fr; }
            .gs-ritem { flex-wrap: wrap; }
            .gs-tblh .sub { display: none; }
        }
            /* ── 页签（v22） ── */
        .gs-tabs { display: flex; gap: 6px; flex-wrap: wrap; border-bottom: 2px solid #eef2f8;
            margin: 0 0 13px; }
        .gs-tab { padding: 9px 16px; font-size: 13.5px; font-weight: 700; color: #94a3b8;
            background: none; border: 0; border-bottom: 2.5px solid transparent; margin-bottom: -2px;
            cursor: pointer; font-family: inherit; }
        .gs-tab:hover { color: #2563eb; }
        .gs-tab.on { color: #2563eb; border-bottom-color: #2563eb; }
        /* ── 素养分布面板 ── */
        .gs-dim { display: grid; grid-template-columns: 1fr 430px; gap: 18px;
            align-items: start; padding: 14px 16px; }
        @media (max-width: 980px) { .gs-dim { grid-template-columns: 1fr; } }
        .gs-dimh { font-size: 13px; font-weight: 800; color: #334155; margin-bottom: 9px; }
        .gs-dimt { width: 100%; border-collapse: collapse; font-size: 13px; }
        .gs-dimt th { background: #f8fafc; border-bottom: 1px solid #e6ecf5; padding: 8px 11px;
            text-align: left; font-size: 12px; font-weight: 800; color: #64748b; white-space: nowrap; }
        .gs-dimt td { border-bottom: 1px solid #f1f5f9; padding: 8px 11px; color: #334155; }
        .gs-dimt tr:last-child td { border-bottom: 0; }
        .gs-dimt .n { text-align: right; font-weight: 700; font-variant-numeric: tabular-nums; }
        .gs-dimt .none { color: #cbd5e1; font-weight: 600; }
        .gs-rbox { background: #fff; border: 1px solid #e6ecf5; border-radius: 12px; padding: 12px 14px; }
        .gr-empty { font-size: 12.5px; color: #94a3b8; text-align: center; padding: 50px 12px; line-height: 1.9; }
        .gs-uni { background: #fffbeb; border: 1px solid #fde68a; border-radius: 9px;
            padding: 10px 13px; font-size: 12.5px; color: #92400e; line-height: 1.8; margin-top: 12px; }
        .gs-uni b { color: #78350f; }
        .gs-uni code { background: #fff; border: 1px solid #fde68a; border-radius: 4px;
            padding: 0 4px; font-family: Consolas, "Courier New", monospace; font-size: 12px; }
        .gs-uni.ok { background: #f0fdf4; border-color: #bbf7d0; color: #166534; }
        .gs-uni.ok b { color: #166534; }
        .gs-dimnote { background: #f8fafc; border-left: 3px solid #cbd5e1; border-radius: 0 8px 8px 0;
            padding: 9px 13px; font-size: 12.5px; color: #64748b; line-height: 1.75; margin-top: 12px; }
        .gs-dimnote b { color: #0f172a; }
</style>

    <div class="gs-wrap">
        <div class="gs-hero">
            <div class="hl">
                <div class="gs-hero-eye">Gauge Lesson Report</div>
                <h2>课堂评价 · 学案汇总</h2>
                <div class="gs-hero-sub">
                    一个学案里每个环节的评价参与情况，以及全班每个学生的本课总评。
                    环节与整课（若已配）在同一张表里列出，互不重复计权。
                </div>
                <div class="meta"><asp:Literal ID="LitMeta" runat="server" /></div>
            </div>
            <div class="acts">
                <%-- 跳到「学期汇总中心」，把当前年级/班级/学期一起带过去 ——
                     否则那边会落到「正在上课」或第一个班，老师得再点一次班级。
                     用普通 <a> 而非 asp:HyperLink，就是为了能用 <%= %> 取当前下拉值。 --%>
                <a class="gs-hbtn gs-hlink"
                   href="gaugeterm.aspx?grade=<%= DDLgrade.SelectedValue %>&amp;class=<%= DDLclass.SelectedValue %>&amp;term=<%= DDLterm.SelectedValue %>"
                   title="看这个学期所有学案的累计（学期汇总）">学期汇总</a>
                <asp:Button ID="BtnExport" runat="server" Text="导出 Excel" CssClass="gs-hbtn" OnClick="BtnExport_Click" />
            </div>
        </div>

        <div class="gs-tbar">
            <div class="gs-fl">
                <label>年级</label>
                <asp:DropDownList ID="DDLgrade" runat="server" CssClass="gs-sel" AutoPostBack="true" OnSelectedIndexChanged="DDLgrade_SelectedIndexChanged" />
            </div>
            <div class="gs-fl">
                <label>班级</label>
                <asp:DropDownList ID="DDLclass" runat="server" CssClass="gs-sel" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
            </div>
            <div class="gs-fl">
                <label>学期</label>
                <asp:DropDownList ID="DDLterm" runat="server" CssClass="gs-sel" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Value="1">第一学期</asp:ListItem>
                    <asp:ListItem Value="2">第二学期</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="gs-fl">
                <label>学案</label>
                <asp:DropDownList ID="DDLcid" runat="server" CssClass="gs-sel" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
                <asp:Button ID="BtnRefresh" runat="server" Text="刷新" CssClass="gs-pbtn" OnClick="BtnRefresh_Click" />
            </div>
            <div class="gs-sp"></div>
            <asp:Label ID="LblMsg" runat="server" CssClass="gs-msg" />
        </div>

        <div class="gs-tabs">
            <button type="button" class="gs-tab on" data-p="all">学案总览</button>
            <button type="button" class="gs-tab" data-p="dim">素养分布</button>
        </div>

        <div class="gs-stats"><asp:Literal ID="LitStats" runat="server" /></div>

        <div class="gs-tblwrap">
            <div class="gs-tblh">
                <h3>① 环节一览（三类评价横向对比）</h3>
                <span class="sub">整行可点 → 展开该环节的量规与班级均分 · 色阶：≥90 / 80–89 / 70–79 / &lt;70 / 未参与 · 青标签行是「计入作品」的收集表，<b>按学案顺序</b>排在它本来的位置（不是环节，不进合计）</span>
                <button type="button" class="gs-sectbtn" id="gsExpU">展开全部 ▾</button>
            </div>
            <asp:Literal ID="LitUnits" runat="server" />
        </div>

        <div class="gs-tblwrap">
            <div class="gs-tblh">
                <h3>② 学生明细（每生一行）</h3>
                <span class="sub">点任意一行 → 原地展开该生「每一环节的打分 + 组内互评 + 收集表得分 + 附加分细目」</span>
                <button type="button" class="gs-sectbtn" id="gsExpS">展开全部 ▾</button>
            </div>
            <asp:Literal ID="LitStudents" runat="server" />
        </div>

        <div class="gs-tblwrap gs-dimpanel" id="gsDims" style="display:none">
            <div class="gs-tblh">
                <h3>素养维度分布（本学案 · 全班）</h3>
                <span class="sub">自评与组内互评各自先按维度取条目档位均值，再对两个来源取平均</span>
            </div>
            <asp:Literal ID="LitDims" runat="server" />
        </div>

        <div class="gs-card">
            <h3>口径说明</h3>
            <div class="gs-note-in">
                <b>自评</b>：率 = 该生自评档位之和 ÷（条目数 × 3），只算已开启自评的环节。<br />
                <b>互评（组内互评）</b>：率 = 同组同学给该生打的档位之和 ÷（条目数 × 3）。取数是 <code>GaugeFeedback</code> 里
                <b>Frole=1 且 Fwid 为空/0</b> 的行。<b>作品投票不算互评</b> —— 它由 <code>Fwid = 作品ID</code> 的行承载
                （<code>Works.Wvote / Wfscore</code>），只作作品广场热度，不进任何计分，本页仅作展示。<br />
                <b>师评</b>：本系统目前由「作品等级」承载 —— 率 = 该环节已评作品折算率的平均（A=10 分记 100%，B=80% / C=60% / D=40% / E=20%，G=12 溢出 2 分进附加分；未评的作品不计入分母）。没有作品的环节显示「—」。<br />
                <b>环节得分率</b>：该环节「自评 / 互评 / 作品师评」三项的等权平均。<br />
                <b>环节一览「参与」列</b>（v50）：<b>有自评 ∪ 有组评 ∪ 交过作品</b>的人数（三拨人并集去重）。纯作品环节（没开自评/互评、只有师评等级）不再恒显示 <code>0/47</code> —— 它实际交了 26 份。0 分的作品也算「交过」。<br />
                <b>测评</b>：ΣVscore ÷ 该学案的题目满分（取不到题目分值时退化为全班最高得分）。<br />
                <b>本课总评</b>：先按四主体加权 —— 自评×(3/W) + 组评×(1/W) + 作品×(3/W) + 测评×(3/W)，缺作品→测评加倍、缺测验→作品加倍、缺组评与缺自评按剩余归一化，W = 10；<b>再加附加分</b>，上限 100。<br />
                <b>学生明细的表头颗粒度</b>（v14 起，v49 调整）：<code># · 学号 · 姓名 · [每个真环节 + 每张计入作品的收集表，按学案顺序混排] · 整课(自评) · 整课(组评) · 作品 · 测评 · 附加分 · 本课总评 · 等第 · 师评差</code>。<br />
                &nbsp;&nbsp;· <b>环节列</b>：色块里的数字 = <b>该生在这个环节的平均档位</b>（1 / 2 / 3），颜色仍是得分率色阶。取自评；该环节没自评但有组评时退回组评；<b>既没自评又有作品的环节显示作品折算率</b>（<code>100%</code>，v50 起不再带 <code>10/12</code> 前缀 —— 用户要的就是「这一件算多少分进总评」）。<br />
                &nbsp;&nbsp;· <b>整课(自评) / 整课(组评)</b>：<b>只认「本课评价」那一次</b>（学生端 <code>student/gauge.aspx</code>，导航里的独立一页），不退回环节合计。「整课」那行<b>不再混在环节列里</b>。这两列<b>纯展示</b>，不参与上面的四主体加权。<br />
                &nbsp;&nbsp;· <b>作品</b>：<b>学案一旦配了可提交作品的环节，作品就是一个「全班共有」的主体，权重人人相同</b>（不会因为某人没交就变成 0）：<br />
                &nbsp;&nbsp;&nbsp;&nbsp;– 有已评作品 → 已评作品折算率的<b>平均</b>（如流程图 8 分 + 另一项作业 10 分 → 作品 90%）。<br />
                &nbsp;&nbsp;&nbsp;&nbsp;– <b>交了但老师还没评 → 按默认 7 分计（70%）</b>（默认分在「学期汇总 → 计分设置」的 <code>GaugeWorkPendingScore</code>，与 <code>GaugeWorkBase</code>=10 同一把尺）。<br />
                &nbsp;&nbsp;&nbsp;&nbsp;– <b>没交 → 0%</b>。<br />
                &nbsp;&nbsp;&nbsp;&nbsp;– 学案<b>完全没有作业</b>时，作品不参与计分，整列显示「—」（此时权重才为 0）。<br />
                &nbsp;&nbsp;&nbsp;&nbsp;⚠️ 第一条规则是为修「<b>没交作业的反而比交了作业的分高</b>」—— 旧版遇到「该生作品无数据」会把作品的份额转移/归一化掉，于是不交作业的人分母更小、分数更高。<br />
                &nbsp;&nbsp;· <b>收集表</b>（v36 起计入作品；v49 起<b>不再单独占一列</b>）：勾了「计入课堂评价」的<b>数据收集表</b>，<b>一张表 = 一件作品</b>，折算率 = 该生得分 ÷ 该表标准满分（满分由老师在「收集表管理」里填）。<br />
                &nbsp;&nbsp;&nbsp;&nbsp;– 它现在<b>按学案顺序</b>（ListMenu 的课次）插在环节列中间，位置就是它在本课里的位置；点开该生那一行也按同一顺序占一行。<br />
                &nbsp;&nbsp;&nbsp;&nbsp;– 一旦有收集表计入，本学案的作品就改走<b>逐件结算</b>：分母 = <b>应交件数</b>（作品环节数 + 收集表数，<b>全班一致</b>），没交的件按 0 参与 —— 这样"少交一件"不再占便宜。<br />
                &nbsp;&nbsp;&nbsp;&nbsp;– 支架<b>没判分</b>的提交显示「已交 · 未判分」，同样按 0 分参与，但不会假装成「0 分」。<br />
                &nbsp;&nbsp;&nbsp;&nbsp;– <b>本学案没有这类表时，整列不存在</b>，作品率与改造前逐位一致（老学案完全不受影响）。<br />
                &nbsp;&nbsp;· <b>作品分写法</b>（v50）：<b>作品只写折算率</b> <code>80%</code>（该学案 10 分 = 100%，与「作品」列同一把尺；原始等级分在鼠标悬停里看）；<b>收集表写</b> <code>8/12 67%</code>（得分 / 该表满分，两个数同一把尺）。<b>老师明确评过 0 分的照样显示</b>（作品 <code>0%</code>、收集表 <code>0/12 0%</code>，都不等于「未评」）；<b>已交但还没评</b>显示「未评 · 70%」标签；<b>没交</b>显示「未交」。<br />
                &nbsp;&nbsp;· <b>测评</b>：该生在本学案测验的得分率。<b>本学案没设测验时整列显示「—」</b>（<code>Problems</code> 里没有该学案的题目），其 3 份份额转给作品（作品按 6 份计，W 仍为 10）。<br />
                &nbsp;&nbsp;· 四列之后仍是 <b>附加分 / 本课总评 / 等第 / 师评差</b>；附加分列是「学案级 + 学期级」的合计。<br />
                <b>班级口径</b>：本页所有统计（自评 / 互评 / 师评 / 作品提交 / 参与）都<b>只算当前选中的年级班级</b>。学案可以同时挂在多个班上，
                不按班收口的话，46 人的班会显示出好几个班合计的作品数。环节是否列出仍看学案本身（该学案发布给学生的那几个环节）。<br />
                <b>打开时自动定位</b>：如果本班正在上课（<code>Room.Rset=1</code>），本页会<b>直接落到上课的那个班</b>，不用再手动切。只有进入页面（非回发）时定位一次。<br />
                <b>附加分（两层，别弄混）</b>：<b>学案级</b> = 作品 G 溢出（Wscore−10）+ 教师手填加分 Wdscore，随学案走；
                <b>学期级</b> = 表单 + 讨论 + 行为习惯，学期累计，只在教师端「计分设置」里开启的项才计入。
                三项都<b>直接从明细表按本学期现算</b>（表单 <code>TxtFormBack</code> / 讨论 <code>TopicReply</code> / 行为习惯 <code>Signin</code>），
                不读 <code>Students</code> 上那三个「要等学期成绩计算跑过才有值」的汇总字段 —— 否则学生会遇到「明明讨论过了，附加分里一分不加」。
                每位学生的展开区里可逐项看到，行为习惯还会列出逐条来源（与「签到 · 表现评价」同源）。<br />
                <b>师生差</b>：该生自评率 − 作品师评率。正数偏大（如 +9）说明自评偏高，是本页最有教学价值的一列。
            </div>
            <div class="gs-note ghost">
                <b>「展开全部」</b>：一次展开本板块所有行；再点一次收起。明细随页面一次渲染好，展开只是切显示，38 人也不会再多查一次库。
            </div>
        </div>
    </div>

    <script type="text/javascript">
        (function () {
            function all(sel, root) {
                var r = root || document;
                var out = [], list = r.querySelectorAll(sel), i;
                for (i = 0; i < list.length; i++) { out.push(list[i]); }
                return out;
            }
            // data-t = 明细行的 id；点击行切换显示，并给行加 gs-open 高亮。
            // ⚠️ 明细行是 <tr>，展开时必须把 display 置回空串（恢复表格默认的 table-row）。
            //    写 display:block 会让它脱离表格布局，列宽全乱。
            function toggle(tr, force) {
                var id = tr.getAttribute("data-t");
                if (!id) { return; }
                var d = document.getElementById(id);
                if (!d) { return; }
                var open = d.style.display !== "none";
                var want = typeof force === "boolean" ? force : !open;
                d.style.display = want ? "" : "none";
                if (want) { tr.className = tr.className.replace(/\s*gs-open/, "") + " gs-open"; }
                else { tr.className = tr.className.replace(/\s*gs-open/, ""); }
            }
            function bind(rows) {
                var i;
                for (i = 0; i < rows.length; i++) {
                    rows[i].onclick = function () { toggle(this); };
                }
            }
            function bindBtn(btnId, scope) {
                var b = document.getElementById(btnId);
                if (!b) { return; }
                b.onclick = function () {
                    var rows = all("tr.gs-xr", document.getElementById(scope));
                    var i, anyClosed = false;
                    for (i = 0; i < rows.length; i++) {
                        var d = document.getElementById(rows[i].getAttribute("data-t"));
                        if (d && d.style.display === "none") { anyClosed = true; break; }
                    }
                    for (i = 0; i < rows.length; i++) { toggle(rows[i], anyClosed); }
                    b.innerHTML = anyClosed ? "收起全部 ▴" : "展开全部 ▾";
                };
            }
            bind(all("tr.gs-xr"));
            bindBtn("gsExpU", "gsUnits");
            bindBtn("gsExpS", "gsStudents");
        })();

        // 页签：学案总览 / 素养分布（纯前端切换，不回发）
        (function () {
            var tabs = document.querySelectorAll(".gs-tab");
            if (!tabs.length) { return; }
            function apply(which) {
                var els = document.querySelectorAll(".gs-stats, .gs-tblwrap");
                var i;
                for (i = 0; i < els.length; i++) {
                    var isDim = els[i].className.indexOf("gs-dimpanel") >= 0;
                    els[i].style.display = ((which === "dim") === isDim) ? "" : "none";
                }
                for (i = 0; i < tabs.length; i++) {
                    tabs[i].className = "gs-tab" + (tabs[i].getAttribute("data-p") === which ? " on" : "");
                }
            }
            var k;
            for (k = 0; k < tabs.length; k++) {
                (function (tb) { tb.onclick = function () { apply(tb.getAttribute("data-p")); }; })(tabs[k]);
            }
        })();
    </script>
</asp:Content>
