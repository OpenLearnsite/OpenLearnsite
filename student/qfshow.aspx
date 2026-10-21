<%@ Page Title="" Language="C#" MasterPageFile="~/student/Scm.master" StylesheetTheme="Student"
    AutoEventWireup="true" CodeFile="qfshow.aspx.cs" Inherits="Student_qfshow" ResponseEncoding="utf-8" %>
<%@ Register TagPrefix="ucGaugePanel" TagName="GaugePanel" Src="~/student/controls/GaugePanel.ascx" %>

<%-- 本页专用样式：清掉母版给正文加的两层内边距（.scm-main 2rem、.scm-content-card 2rem），
     让收集表尽量往屏幕上方排。带 !important 是因为母版的 <style> 排在本块之后。
     只作用于本页文档，其它学生页不受影响。 --%>
<asp:Content ID="ContentHead" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .scm-main { padding: 0 !important; }
        .scm-content-card {
            padding: 0 !important;
            min-height: 0 !important;
            background: transparent !important;
            border: none !important;
            box-shadow: none !important;
            border-radius: 0 !important;
        }
        /* 「本次得分」浮点胶囊（v40 起标题栏已删，得分改浮在收集表右上角）：
           absolute 定位 ⇒ 不占布局高度，表格可见面积不缩小；
           pointer-events:none ⇒ 点击穿透，不挡住下面表单自己的按钮。 */
        #previewArea { position: relative; }
        .qf-score-float {
            position: absolute;
            top: 10px;
            right: 10px;
            z-index: 20;
            display: inline-flex;
            align-items: baseline;
            gap: 5px;
            padding: 6px 12px;
            border-radius: 999px;
            background: rgba(79, 70, 229, 0.95);
            border: 1px solid rgba(255, 255, 255, 0.4);
            box-shadow: 0 4px 14px rgba(30, 41, 59, 0.25);
            color: #ffffff;
            font-size: 13px;
            font-weight: 700;
            line-height: 1;
            white-space: nowrap;
            pointer-events: none;
        }
        .qf-score-float .k { font-size: 11px; font-weight: 600; color: #e0e7ff; }
        .qf-score-float b { font-size: 17px; font-weight: 800; }
        .qf-score-float i { font-style: normal; font-size: 11px; font-weight: 600; color: #c7d2fe; }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="Cpcm" runat="Server">
<div class="grid grid-cols-1 lg:grid-cols-5 gap-6 lg:gap-8 w-full max-w-full">
    <!-- Main Content (收集页 iframe)
         PanelMain 的栅格跨度由后台切换：右侧边栏不存在时占满整宽（lg:col-span-5）。 -->
    <asp:Panel ID="PanelMain" runat="server" CssClass="lg:col-span-5 flex flex-col gap-6">
        <div id="previewArea">
            <%-- iframe 由后台拼进 LitFrame —— 不写成内联模板里的 <%= %>：
                 本块位于 asp:Panel 内部，服务器控件内部的 <%= %> 不会被求值。 --%>
            <asp:PlaceHolder ID="PhFrame" runat="server" Visible="false">
                <asp:Literal ID="LitFrame" runat="server" EnableViewState="false"></asp:Literal>
            </asp:PlaceHolder>

            <%-- 「本次得分」浮点胶囊：绝对定位浮在收集表右上角，不占布局高度。
                 由后台在「本人已提交 且 支架判过分」时填充，否则整块不输出。 --%>
            <asp:Literal ID="LitScore" runat="server" EnableViewState="false"></asp:Literal>
        </div>

        <asp:PlaceHolder ID="PhNotice" runat="server" Visible="false">
            <div class="bg-white rounded-2xl shadow-sm border border-slate-200" style="padding:56px 24px;text-align:center;color:#64748b;font-size:14px;line-height:1.9;">
                <div style="font-size:38px;line-height:1;margin-bottom:12px;">&#128203;</div>
                <asp:Label ID="LabelNotice" runat="server"></asp:Label>
            </div>
        </asp:PlaceHolder>
    </asp:Panel>

    <!-- Right Sidebar：环节自评
         只有「老师在本环节开启了自评」且「本人已提交本收集表」时才渲染；
         条件不满足时整块不输出（正文随之占满整宽），页面上看不到任何说明文字。 -->
    <asp:Panel ID="PanelSide" runat="server" Visible="false" CssClass="lg:col-span-1 flex flex-col gap-6">
        <ucGaugePanel:GaugePanel ID="ctlGauge" runat="server" />
    </asp:Panel>
</div>

<%-- 未提交时的自动刷新脚本（仅「开了自评但还没交」时由后台填充） --%>
<asp:Literal ID="LitPoll" runat="server" EnableViewState="false"></asp:Literal>

<%-- iframe 高度自适应：顶栏与学案导航条都是 sticky，高度还会随导航条下方那条教学摘要变化，
     所以按 iframe 的实测纵向位置算出「剩余视口高度」填满，让收集表一屏尽量多显示；
     窗口缩放时同步。JS 未生效时用后台写死的 calc 兜底值。 --%>
<script type="text/javascript">
    (function () {
        function fit() {
            var f = document.getElementById("qfframe");
            if (!f) { return; }
            var top = f.getBoundingClientRect().top + (window.pageYOffset || 0);
            var h = window.innerHeight - top;
            if (h < 420) { h = 420; }
            f.style.height = h + "px";
        }
        if (window.addEventListener) { window.addEventListener("resize", fit); }
        fit();
    })();
</script>
</asp:Content>
