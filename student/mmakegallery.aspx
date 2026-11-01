<%@ Page Language="C#" AutoEventWireup="true" CodeFile="mmakegallery.aspx.cs" Inherits="Student_mmakegallery" ResponseEncoding="utf-8" %>
<!DOCTYPE html>
<html lang="zh-CN">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>同学作品 · 硬件模拟</title>
    <style>
        :root { color-scheme: light; }
        * { box-sizing: border-box; }
        body { margin: 0; font: 14px/1.6 "Microsoft YaHei", "PingFang SC", Arial, sans-serif; background: #f1f5f9; color: #0f172a; }
        .hw-gallery { max-width: 1200px; margin: 0 auto; padding: 20px 18px 40px; }
        .hw-gallery-head { display: flex; align-items: center; gap: 12px; flex-wrap: wrap; margin-bottom: 18px; }
        .hw-gallery-head h1 { margin: 0; font-size: 20px; font-weight: 700; }
        .hw-gallery-head .count { color: #64748b; font-size: 13px; }
        .hw-gallery-head .spacer { flex: 1 1 auto; }
        .hw-btn { display: inline-flex; align-items: center; gap: 6px; padding: 6px 14px; border-radius: 8px; border: 1px solid #cbd5e1; background: #fff; color: #334155; text-decoration: none; font-size: 13px; cursor: pointer; }
        .hw-btn:hover { background: #f8fafc; }
        .hw-btn.primary { background: #0d9488; border-color: #0d9488; color: #fff; }
        .hw-btn.primary:hover { background: #0f766e; }
        .hw-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(240px, 1fr)); gap: 16px; }
        .hw-card { display: block; background: #fff; border: 1px solid #e2e8f0; border-radius: 12px; overflow: hidden; text-decoration: none; color: inherit; box-shadow: 0 10px 24px -18px rgba(15, 23, 42, .45); transition: transform .15s, box-shadow .15s; }
        .hw-card:hover { transform: translateY(-2px); box-shadow: 0 16px 30px -20px rgba(15, 23, 42, .55); }
        .hw-card .thumb { aspect-ratio: 16 / 10; background: #f8fafc; display: flex; align-items: center; justify-content: center; overflow: hidden; }
        .hw-card .thumb img { width: 100%; height: 100%; object-fit: contain; background: #fff; }
        .hw-card .meta { display: flex; align-items: baseline; justify-content: space-between; gap: 8px; padding: 10px 12px; border-top: 1px solid #f1f5f9; }
        .hw-card .name { font-weight: 600; font-size: 14px; }
        .hw-card .num { color: #94a3b8; font-size: 12px; }
        .hw-empty { padding: 60px 20px; text-align: center; color: #64748b; background: #fff; border: 1px dashed #cbd5e1; border-radius: 14px; }
    </style>
</head>
<body>
    <div class="hw-gallery">
        <div class="hw-gallery-head">
            <a class="hw-btn" href="<%= BackUrl %>">← 返回硬件模拟</a>
            <h1><asp:Label ID="LabelTitle" runat="server"></asp:Label></h1>
            <span class="count"><asp:Label ID="LabelCount" runat="server"></asp:Label></span>
            <span class="spacer"></span>
            <button type="button" class="hw-btn primary" onclick="location.reload()">刷新</button>
        </div>

        <asp:Repeater ID="RptWorks" runat="server">
            <HeaderTemplate><div class="hw-grid"></HeaderTemplate>
            <ItemTemplate>
                <a class="hw-card" href='<%# Eval("ViewUrl") %>' target="_blank" rel="noopener">
                    <div class="thumb"><img src='<%# Eval("ThumbUrl") %>' alt="" loading="lazy" /></div>
                    <div class="meta">
                        <span class="name"><%# Eval("Sname") %></span>
                        <span class="num"><%# Eval("Wnum") %></span>
                    </div>
                </a>
            </ItemTemplate>
            <FooterTemplate></div></FooterTemplate>
        </asp:Repeater>

        <div class="hw-empty" id="EmptyBox" runat="server" visible="false">
            还没有同学保存作品，过一会儿点「刷新」再看看。
        </div>
    </div>
</body>
</html>
