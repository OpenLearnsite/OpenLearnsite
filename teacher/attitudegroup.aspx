<%@ Page Title="" Language="C#" StylesheetTheme="Teacher" ValidateRequest="false" AutoEventWireup="true" CodeFile="attitudegroup.aspx.cs" Inherits="Teacher_attitudegroup" ResponseEncoding="utf-8" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>小组评价</title>
    <style type="text/css">
        * { margin:0; padding:0; box-sizing:border-box; }
        body { font-family:-apple-system,BlinkMacSystemFont,"Segoe UI",Roboto,sans-serif; background:#f8fafc; }
        .att-page { display:flex; flex-direction:column; height:100vh; overflow:hidden; }
        .att-hero {
            padding:16px 20px;
            background:linear-gradient(135deg,#0f766e 0%,#0f9b8e 55%,#22c55e 100%);
            color:#fff;
        }
        .att-hero-eye { font-size:10px; font-weight:700; text-transform:uppercase; letter-spacing:.08em; opacity:.75; }
        .att-hero-title { font-size:18px; font-weight:800; margin:2px 0; }
        .att-hero-sub { font-size:13px; opacity:.88; }
        .att-hero-sub strong { font-weight:700; }
        .att-content { flex:1; padding:14px 18px; display:flex; flex-direction:column; gap:12px; overflow:hidden; }
        .att-row { display:flex; align-items:center; gap:10px; }
        .att-lbl { font-size:12px; font-weight:700; color:#475569; min-width:56px; flex-shrink:0; }
        .att-select {
            padding:5px 10px; border:1.5px solid #cbd5e1; border-radius:8px;
            font-size:14px; font-weight:700; color:#1e293b; background:#fff;
            outline:none; cursor:pointer;
        }
        .att-select:focus { border-color:#14b8a6; box-shadow:0 0 0 3px rgba(20,184,166,.12); }
        .att-textarea {
            width:100%; height:60px; padding:8px 10px;
            border:1.5px solid #e2e8f0; border-radius:8px;
            font-size:13px; color:#1e293b; background:#fffbf5;
            resize:none; outline:none; font-family:inherit;
        }
        .att-textarea:focus { border-color:#14b8a6; box-shadow:0 0 0 3px rgba(20,184,166,.12); }
        .att-footer {
            padding:10px 18px 14px;
            display:flex; align-items:center; justify-content:space-between; gap:10px;
            border-top:1px solid #f1f5f9;
        }
        .att-msg { font-size:12px; font-weight:600; color:#16a34a; flex:1; }
        .att-btn {
            height:34px; padding:0 24px; border:none; border-radius:10px;
            background:#0f766e; color:#fff; font-size:13px; font-weight:700;
            cursor:pointer; box-shadow:0 4px 12px rgba(15,118,110,.22);
            transition:background .15s;
        }
        .att-btn:hover { background:#0d675f; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="att-page">
        <div class="att-hero">
            <div class="att-hero-eye">Group Score</div>
            <div class="att-hero-title">小组评价</div>
            <div class="att-hero-sub">对 <strong><asp:Label ID="Labelname" runat="server"></asp:Label></strong> 同学填写小组评语与评分</div>
        </div>
        <div class="att-content">
            <div class="att-row">
                <span class="att-lbl">评分</span>
                <asp:DropDownList ID="DDLatt" runat="server" Font-Size="9pt" CssClass="att-select">
                    <asp:ListItem>10</asp:ListItem>
                    <asp:ListItem>9</asp:ListItem>
                    <asp:ListItem>8</asp:ListItem>
                    <asp:ListItem>7</asp:ListItem>
                    <asp:ListItem>6</asp:ListItem>
                    <asp:ListItem Selected="True">5</asp:ListItem>
                    <asp:ListItem>4</asp:ListItem>
                    <asp:ListItem>3</asp:ListItem>
                    <asp:ListItem>2</asp:ListItem>
                    <asp:ListItem>1</asp:ListItem>
                    <asp:ListItem>-1</asp:ListItem>
                    <asp:ListItem>-2</asp:ListItem>
                    <asp:ListItem>-3</asp:ListItem>
                    <asp:ListItem>-4</asp:ListItem>
                    <asp:ListItem>-5</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div>
                <div class="att-lbl" style="margin-bottom:4px;">小组评语</div>
                <asp:TextBox ID="TextBox2" runat="server" TextMode="MultiLine"
                    ToolTip="填写好评语后，请选择评分！"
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

