<%@ Page Title="" Language="C#" StylesheetTheme="Teacher" ValidateRequest="false" AutoEventWireup="true" CodeFile="attitude.aspx.cs" Inherits="Teacher_attitude" ResponseEncoding="utf-8" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>课堂评分</title>
    <style type="text/css">
        * { margin:0; padding:0; box-sizing:border-box; }
        body { font-family:-apple-system,BlinkMacSystemFont,"Segoe UI",Roboto,sans-serif; background:#f8fafc; }
        .att-page { display:flex; flex-direction:column; min-height:100vh; }
        /* 头部 */
        .att-hero {
            padding:16px 20px;
            background:linear-gradient(135deg,#1d4ed8 0%,#2563eb 55%,#38bdf8 100%);
            color:#fff;
        }
        .att-hero-eye { font-size:10px; font-weight:700; text-transform:uppercase; letter-spacing:.08em; opacity:.75; }
        .att-hero-title { font-size:18px; font-weight:800; margin:2px 0; }
        .att-hero-sub { font-size:13px; opacity:.88; }
        .att-hero-sub strong { font-weight:700; }
        /* 内容 */
        .att-content { flex:1; padding:12px 18px; display:flex; flex-direction:column; gap:10px; overflow:visible; }
        .att-row { display:flex; align-items:center; gap:10px; }
        .att-lbl { font-size:12px; font-weight:700; color:#475569; min-width:56px; flex-shrink:0; }
        .att-select {
            padding:5px 10px; border:1.5px solid #cbd5e1; border-radius:8px;
            font-size:14px; font-weight:700; color:#1e293b; background:#fff;
            outline:none; cursor:pointer;
        }
        .att-select:focus { border-color:#3b82f6; box-shadow:0 0 0 3px rgba(59,130,246,.12); }
        /* 快捷评语 - 表格布局（3 列）。fixed 布局 = 三列平分，400 宽时第 3 列不会被挤出屏幕 */
        .att-tags { border-collapse:separate; border-spacing:4px; width:100%; table-layout:fixed; }
        .att-tags td {
            padding:4px 6px; border-radius:8px; border:1.5px solid #e2e8f0;
            background:#fff; font-size:11.5px; font-weight:600; color:#475569;
            cursor:pointer; transition:all .12s; white-space:nowrap;
        }
        .att-tags td:hover { border-color:#93c5fd; background:#eff6ff; }
        .att-tags input[type="radio"] { width:14px; height:14px; accent-color:#2563eb; vertical-align:middle; margin-right:3px; }
        .att-tags label { cursor:pointer; vertical-align:middle; font-weight:600; }
        /* 文本框 */
        .att-textarea {
            width:100%; height:48px; padding:8px 10px;
            border:1.5px solid #e2e8f0; border-radius:8px;
            font-size:13px; color:#1e293b; background:#fffbf5;
            resize:none; outline:none; font-family:inherit;
        }
        .att-textarea:focus { border-color:#3b82f6; box-shadow:0 0 0 3px rgba(59,130,246,.12); }
        /* 底部 */
        .att-footer {
            padding:10px 18px 14px;
            display:flex; align-items:center; justify-content:space-between; gap:10px;
            border-top:1px solid #f1f5f9;
        }
        .att-msg { font-size:12px; font-weight:600; color:#16a34a; flex:1; }
        .att-btn {
            height:34px; padding:0 24px; border:none; border-radius:10px;
            background:#2563eb; color:#fff; font-size:13px; font-weight:700;
            cursor:pointer; box-shadow:0 4px 12px rgba(37,99,235,.22);
            transition:background .15s;
        }
        .att-btn:hover { background:#1d4ed8; }
        /* v65：本课表现分明细（逐条可删；不限高、不出现内部滚动条） */
        .att-hist { border:1px solid #e2e8f0; border-radius:10px; background:#fff; }
        .att-hist-h {
            display:flex; align-items:center; justify-content:space-between;
            padding:5px 10px; background:#f8fafc; border-bottom:1px solid #eef2f7;
            font-size:11.5px; font-weight:800; color:#475569;
        }
        .att-hist-h b { color:#2563eb; font-size:13px; }
        .att-hist-item {
            display:flex; align-items:center; gap:7px;
            padding:5px 10px; border-bottom:1px dashed #eef2f7; font-size:12px;
        }
        .att-hist-item:last-of-type { border-bottom:0; }
        .att-hist-item .h-score { flex:0 0 32px; font-weight:800; color:#64748b; }
        .att-hist-item .h-score.p { color:#15803d; }
        .att-hist-item .h-score.n { color:#b91c1c; }
        .att-hist-item .h-note { flex:1 1 auto; color:#334155; overflow:hidden; text-overflow:ellipsis; white-space:nowrap; }
        .att-hist-item .h-time { flex:0 0 auto; font-size:10.5px; color:#94a3b8; }
        .att-hist-item .h-del {
            flex:0 0 auto; width:18px; height:18px; line-height:15px; text-align:center;
            border-radius:50%; background:#fee2e2; color:#b91c1c; font-size:13px; font-weight:800;
            text-decoration:none; display:inline-block;
        }
        .att-hist-item .h-del:hover { background:#fecaca; }
        .att-hist-empty { display:block; padding:10px; text-align:center; font-size:11.5px; color:#94a3b8; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="att-page">
        <div class="att-hero">
            <div class="att-hero-eye">Attitude Score</div>
            <div class="att-hero-title">课堂评分</div>
            <div class="att-hero-sub">对 <strong><asp:Label ID="Labelname" runat="server"></asp:Label></strong> 同学进行评价</div>
        </div>
        <div class="att-content">
            <%-- v64：本课表现分明细（最新的在最上面，× 可单条删除） --%>
            <div class="att-hist">
                <div class="att-hist-h">
                    <span>本课表现分</span>
                    <span>合计 <b><asp:Label ID="LabelhistTotal" runat="server" Text="0"></asp:Label></b></span>
                </div>
                <asp:Repeater ID="RptScore" runat="server" OnItemCommand="RptScore_ItemCommand">
                    <ItemTemplate>
                        <div class="att-hist-item">
                            <span class='h-score <%# Convert.ToInt32(Eval("Sscore")) > 0 ? "p" : (Convert.ToInt32(Eval("Sscore")) < 0 ? "n" : "") %>'><%# Convert.ToInt32(Eval("Sscore")) > 0 ? "+" : "" %><%# Eval("Sscore") %></span>
                            <span class="h-note" title='<%# Eval("Snote") %>'><%# Eval("Snote") %></span>
                            <span class="h-time"><%# Eval("Scdate", "{0:HH:mm}") %></span>
                            <asp:LinkButton ID="BtnDelHist" runat="server" CssClass="h-del" CommandName="Del"
                                CommandArgument='<%# Eval("Scid") %>' ToolTip="删除这一条（分值一起退回）"
                                OnClientClick="return confirm('删除这条评价？分值和评语会一起退回。');">×</asp:LinkButton>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="LabelNoHist" runat="server" Text="本课还没有加减分记录" CssClass="att-hist-empty"></asp:Label>
            </div>
            <div class="att-row">
                <span class="att-lbl">评分</span>
                <asp:DropDownList ID="DDLatt" runat="server" CssClass="att-select" style="font-size:9pt;">
                    <asp:ListItem Value="5">5</asp:ListItem>
                    <asp:ListItem Value="4">4</asp:ListItem>
                    <asp:ListItem Value="3">3</asp:ListItem>
                    <asp:ListItem Value="2">2</asp:ListItem>
                    <asp:ListItem Value="1">1</asp:ListItem>
                    <asp:ListItem Value="0" Selected="True">0</asp:ListItem>
                    <asp:ListItem Value="-1">-1</asp:ListItem>
                    <asp:ListItem Value="-2">-2</asp:ListItem>
                    <asp:ListItem Value="-3">-3</asp:ListItem>
                    <asp:ListItem Value="-4">-4</asp:ListItem>
                    <asp:ListItem Value="-5">-5</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div>
                <div class="att-lbl" style="margin-bottom:4px;">快捷评语<span style="font-weight:400;color:#94a3b8;">（计分设置）</span></div>
                <asp:RadioButtonList ID="RBLattitude" runat="server" CssClass="att-tags" RepeatColumns="4" RepeatDirection="Horizontal"
                    AutoPostBack="True" OnSelectedIndexChanged="RBLattitude_SelectedIndexChanged"></asp:RadioButtonList>
            </div>
            <div>
                <div class="att-lbl" style="margin-bottom:4px;">自定义评语</div>
                <asp:TextBox ID="TextBox2" runat="server" TextMode="MultiLine" Rows="2" CssClass="att-textarea"
                    ToolTip="填写好自定义评语后，请手动选择评分！"></asp:TextBox>
            </div>
        </div>
        <div class="att-footer">
            <span class="att-msg"><asp:Label ID="Labelmsg" runat="server"></asp:Label></span>
            <asp:Button ID="Btnattitude" runat="server" Text="确定" CssClass="att-btn" onclick="Btnattitude_Click" />
        </div>
    </div>
    </form>
</body>
</html>
