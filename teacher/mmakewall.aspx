<%@ Page Language="C#" AutoEventWireup="true" CodeFile="mmakewall.aspx.cs" Inherits="Teacher_mmakewall" ResponseEncoding="utf-8" %>
<!DOCTYPE html>
<html lang="zh-CN">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>硬件模拟 · 大屏展示</title>
    <style>
        :root { color-scheme: dark; }
        * { box-sizing: border-box; }
        body { margin: 0; font: 15px/1.6 "Microsoft YaHei", "PingFang SC", Arial, sans-serif; background: #0b1220; color: #e2e8f0; }
        .wall { min-height: 100vh; padding: 14px 18px 28px; }
        .wall-head { display: flex; align-items: center; gap: 12px; flex-wrap: wrap; margin-bottom: 14px; }
        .wall-head h1 { margin: 0; font-size: 22px; font-weight: 700; letter-spacing: .5px; }
        .wall-head .sub { color: #94a3b8; font-size: 13px; }
        .wall-head .spacer { flex: 1 1 auto; }
        .wall-btn { display: inline-flex; align-items: center; gap: 6px; padding: 6px 14px; border-radius: 999px; border: 1px solid #334155; background: #111c31; color: #cbd5e1; text-decoration: none; font-size: 13px; cursor: pointer; }
        .wall-btn:hover { background: #16243d; }
        .wall-btn.on { background: #0d9488; border-color: #0d9488; color: #fff; }
        .wall-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 18px; }
        .wall-card { background: #111c31; border: 1px solid #1e293b; border-radius: 14px; overflow: hidden; }
        .wall-card .shot { aspect-ratio: 16 / 10; background: #fff; display: flex; align-items: center; justify-content: center; overflow: hidden; }
        .wall-card .shot img { max-width: 100%; max-height: 100%; object-fit: contain; }
        .wall-card .name { display: flex; align-items: baseline; justify-content: space-between; gap: 8px; padding: 10px 14px; font-size: 15px; }
        .wall-card .name b { font-weight: 700; }
        .wall-card .name span { color: #64748b; font-size: 12px; }
        .wall-empty { padding: 70px 20px; text-align: center; color: #64748b; border: 1px dashed #334155; border-radius: 16px; }
    </style>
</head>
<body>
    <div class="wall">
        <div class="wall-head">
            <h1><asp:Label ID="LabelTitle" runat="server"></asp:Label></h1>
            <span class="sub"><asp:Label ID="LabelSub" runat="server"></asp:Label></span>
            <span class="spacer"></span>
            <button type="button" class="wall-btn on" id="AutoBtn" onclick="toggleAuto()">自动刷新：开</button>
            <button type="button" class="wall-btn" onclick="location.reload()">立即刷新</button>
            <a class="wall-btn" href="<%= BackUrl %>">← 返回</a>
        </div>

        <asp:Repeater ID="RptWorks" runat="server">
            <HeaderTemplate><div class="wall-grid"></HeaderTemplate>
            <ItemTemplate>
                <div class="wall-card">
                    <div class="shot"><img src='<%# Eval("ThumbUrl") %>' alt="" loading="lazy" /></div>
                    <div class="name"><b><%# Eval("Sname") %></b><span><%# Eval("Wnum") %></span></div>
                </div>
            </ItemTemplate>
            <FooterTemplate></div></FooterTemplate>
        </asp:Repeater>

        <div class="wall-empty" id="EmptyBox" runat="server" visible="false">
            本班还没有作品，等同学保存后会自动出现在这里。
        </div>
    </div>
    <script type="text/javascript">
        var autoOn = true, autoTimer = 0;
        function startAuto() {
            clearTimeout(autoTimer);
            if (!autoOn) return;
            autoTimer = setTimeout(function () { location.reload(); }, 15000);
        }
        function toggleAuto() {
            autoOn = !autoOn;
            var btn = document.getElementById('AutoBtn');
            btn.className = 'wall-btn' + (autoOn ? ' on' : '');
            btn.textContent = '自动刷新：' + (autoOn ? '开' : '关');
            if (autoOn) startAuto(); else clearTimeout(autoTimer);
        }
        startAuto();
    </script>
</body>
</html>
