<%@ Page Title="" Language="C#" StylesheetTheme="Teacher" ValidateRequest="false" AutoEventWireup="true" CodeFile="attitude.aspx.cs" Inherits="Teacher_attitude" ResponseEncoding="utf-8" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>课堂评分</title>
    <style type="text/css">
        * { margin:0; padding:0; box-sizing:border-box; }
        body { font-family:-apple-system,BlinkMacSystemFont,"Segoe UI",Roboto,sans-serif; background:#f8fafc; }
        .att-page { display:flex; flex-direction:column; height:100vh; overflow:hidden; }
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
        .att-content { flex:1; padding:12px 18px; display:flex; flex-direction:column; gap:10px; overflow:hidden; }
        .att-row { display:flex; align-items:center; gap:10px; }
        .att-lbl { font-size:12px; font-weight:700; color:#475569; min-width:56px; flex-shrink:0; }
        .att-select {
            padding:5px 10px; border:1.5px solid #cbd5e1; border-radius:8px;
            font-size:14px; font-weight:700; color:#1e293b; background:#fff;
            outline:none; cursor:pointer;
        }
        .att-select:focus { border-color:#3b82f6; box-shadow:0 0 0 3px rgba(59,130,246,.12); }
        /* 快捷评语 - 表格布局 */
        .att-tags { border-collapse:separate; border-spacing:5px; width:100%; }
        .att-tags td {
            padding:6px 10px; border-radius:8px; border:1.5px solid #e2e8f0;
            background:#fff; font-size:12px; font-weight:600; color:#475569;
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
            <div class="att-row">
                <span class="att-lbl">评分</span>
                <asp:DropDownList ID="DDLatt" runat="server" Font-Size="9pt" CssClass="att-select">
                    <asp:ListItem>5</asp:ListItem>
                    <asp:ListItem>4</asp:ListItem>
                    <asp:ListItem>3</asp:ListItem>
                    <asp:ListItem>2</asp:ListItem>
                    <asp:ListItem>1</asp:ListItem>
                    <asp:ListItem>0</asp:ListItem>
                    <asp:ListItem>-1</asp:ListItem>
                    <asp:ListItem>-2</asp:ListItem>
                    <asp:ListItem>-3</asp:ListItem>
                    <asp:ListItem>-4</asp:ListItem>
                    <asp:ListItem>-5</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div>
                <div class="att-lbl" style="margin-bottom:4px;">快捷评语</div>
                <asp:RadioButtonList ID="RBLattitude" runat="server"
                    onselectedindexchanged="RBLattitude_SelectedIndexChanged"
                    RepeatColumns="3" AutoPostBack="True" CssClass="att-tags">
                    <asp:ListItem Value="2">乐于助人</asp:ListItem>
                    <asp:ListItem Value="1">表现优秀</asp:ListItem>
                    <asp:ListItem Value="-1">有开小差</asp:ListItem>
                    <asp:ListItem Value="-2">乱扔垃圾</asp:ListItem>
                    <asp:ListItem Value="-3">上课迟到</asp:ListItem>
                    <asp:ListItem Value="-4">损坏公物</asp:ListItem>
                </asp:RadioButtonList>
            </div>
            <div>
                <div class="att-lbl" style="margin-bottom:4px;">自定义评语</div>
                <asp:TextBox ID="TextBox2" runat="server" TextMode="MultiLine"
                    ToolTip="填写好自定义评语后，请手动选择评分！"
                    CssClass="att-textarea"></asp:TextBox>
            </div>
        </div>
        <div class="att-footer">
            <span class="att-msg"><asp:Label ID="Labelmsg" runat="server"></asp:Label></span>
            <asp:Button ID="Btnattitude" runat="server" Text="确定"
                onclick="Btnattitude_Click" CssClass="att-btn" />
        </div>
    </div>
    </form>
</body>
</html>
