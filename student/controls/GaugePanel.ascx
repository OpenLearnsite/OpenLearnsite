<%@ Control Language="C#" AutoEventWireup="true" CodeFile="GaugePanel.ascx.cs" Inherits="student_controls_GaugePanel" %>
<%-- 环节评价 · 学生自评卡片
     放在学生环节页面的右边栏（.prog-sidebar 内）。
     默认不渲染任何内容；由宿主页面在 Page_Load 里调用
        ctlGauge.Bind(lid, cid, mid, 是否需要交作业);
     只有在「该环节在教师端开启了自评」且「本环节不需要交作业 或 学生已提交」时才会出现。
     不提交作业的环节直接显示；需要交作业的环节提交后才显示。
     本控件不用 runat=server 的容器 div，避免 ClientID 被加前缀后内联脚本取不到元素；
     全部 HTML 由后台拼成一个 Literal 输出，前端脚本按 class 选择器工作。 --%>
<asp:Literal ID="LitPanel" runat="server" EnableViewState="false"></asp:Literal>
