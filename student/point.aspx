<%@ Page Title="我的积分" Language="C#" MasterPageFile="~/student/Stud.master" AutoEventWireup="true" CodeFile="point.aspx.cs" Inherits="Student_point" ResponseEncoding="utf-8" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style>
        /* ===== 严格对齐交接包效果图「积分首页-明细-商店」 ===== */
        .pts{--bg:#f4f6fb;--surface:#ffffff;--surface-muted:#f8fafc;--fg:#1e293b;--muted:#64748b;--sub:#94a3b8;--border:#e6eaf1;
            --primary:#4f46e5;--primary-soft:#eef2ff;--sky:#0ea5e9;--sky-soft:#e0f2fe;--gold:#f59e0b;--gold-soft:#fef3c7;
            --green:#10b981;--green-soft:#d1fae5;--rose:#f43f5e;--rose-soft:#ffe4e6;--violet:#8b5cf6;--violet-soft:#ede9fe;
            --radius:14px;--shadow:0 1px 2px rgba(16,24,40,.04),0 8px 24px rgba(16,24,40,.05);
            background:var(--bg);border-radius:16px;padding:18px 18px 34px;color:var(--fg);
            font-size:14px;line-height:1.55;font-family:"Microsoft YaHei","PingFang SC",system-ui,-apple-system,sans-serif;}
        .pts *{box-sizing:border-box;}
        .pts .wrap{max-width:1240px;margin:0 auto;}

        .pts .msg{border-radius:12px;padding:11px 14px;font-size:13px;font-weight:700;margin-bottom:14px;}
        .pts .msg.ok{background:#ecfdf5;border:1px solid #a7f3d0;color:#047857;}
        .pts .msg.err{background:#fef2f2;border:1px solid #fecaca;color:#b91c1c;}

        /* tabs */
        .pts .tabs{display:flex;gap:6px;background:var(--surface);border:1px solid var(--border);border-radius:var(--radius);
            padding:6px;box-shadow:var(--shadow);overflow-x:auto;}
        .pts .tab{flex:1;white-space:nowrap;border:0;background:transparent;color:var(--muted)!important;font-size:13.5px;font-weight:700;
            padding:12px 16px;border-radius:10px;cursor:pointer;transition:.18s;display:flex;align-items:center;justify-content:center;
            gap:7px;text-decoration:none!important;}
        .pts .tab:hover{background:var(--surface-muted);color:var(--fg)!important;}
        .pts .tab.active{background:var(--primary);color:#fff!important;box-shadow:0 6px 16px rgba(79,70,229,.28);}
        .pts .tab .ico{font-size:15px;}

        /* pages / grid */
        .pts .page{display:none;margin-top:22px;}
        .pts .page.active{display:block;animation:ptsFade .3s ease;}
        @keyframes ptsFade{from{opacity:0;transform:translateY(8px)}to{opacity:1;transform:none}}
        .pts .grid{display:grid;gap:16px;}
        .pts .g4{grid-template-columns:repeat(4,1fr);}
        .pts .g2{grid-template-columns:repeat(2,1fr);}
        .pts .g6{grid-template-columns:repeat(6,minmax(0,1fr));gap:12px;}
        .pts .g5{grid-template-columns:repeat(5,minmax(0,1fr));gap:12px;}
        .pts .g6 .card{padding:15px 14px;}
        .pts .g5 .card{padding:15px 14px;}
        .pts .g6 .stat .v{font-size:22px;}
        .pts .g5 .stat .v{font-size:22px;}
        .pts .g6 .stat .k{font-size:11.5px;white-space:nowrap;}
        .pts .g5 .stat .k{font-size:11.5px;white-space:nowrap;}
        .pts .g6 .stat .trend{font-size:10.5px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;}
        .pts .g5 .stat .trend{font-size:10.5px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;}
        .pts .g6 .ico-box{width:28px;height:28px;font-size:14px;border-radius:8px;}
        .pts .g5 .ico-box{width:28px;height:28px;font-size:14px;border-radius:8px;}

        /* 顶部账户头 */
        .pts .acct{background:linear-gradient(115deg,#0a1733 0%,#12294f 55%,#0d2d55 100%);border-radius:16px;padding:18px 22px 16px;
            color:#dbeafe;position:relative;overflow:hidden;box-shadow:0 12px 28px rgba(10,23,51,.22);margin-bottom:16px;}
        .pts .acct::after{content:"";position:absolute;right:-40px;bottom:-70px;width:260px;height:200px;border-radius:50%;
            background:radial-gradient(circle,rgba(56,189,248,.22),transparent 70%);}
        .pts .acct-top{display:flex;align-items:center;gap:8px;font-size:13px;font-weight:700;color:#e2e8f0;position:relative;z-index:1;}
        .pts .acct-top .d{width:8px;height:8px;border-radius:50%;background:#fbbf24;box-shadow:0 0 0 3px rgba(251,191,36,.18);}
        .pts .acct-back{margin-left:auto;display:inline-flex;align-items:center;gap:4px;font-size:11.5px;font-weight:700;
            color:#cbd5e1!important;text-decoration:none!important;border:1px solid rgba(255,255,255,.22);
            background:rgba(255,255,255,.08);padding:5px 11px;border-radius:999px;transition:.18s;}
        .pts .acct-back:hover{background:rgba(255,255,255,.16);color:#fff!important;}
        .pts .acct-main{display:flex;justify-content:space-between;align-items:flex-end;gap:18px;flex-wrap:wrap;margin-top:10px;position:relative;z-index:1;}
        .pts .acct-left{display:flex;align-items:flex-end;gap:12px;}
        .pts .acct-num{display:flex;align-items:baseline;gap:8px;font-size:44px;font-weight:900;line-height:1;color:#fff;letter-spacing:-1px;}
        .pts .acct-num small{font-size:12px;font-weight:600;color:#9fb6d4;letter-spacing:0;}
        .pts .acct-lv{display:inline-flex;align-items:center;gap:5px;font-size:11px;font-weight:800;color:#fbbf24;
            border:1px solid rgba(251,191,36,.5);background:rgba(251,191,36,.12);border-radius:999px;padding:4px 10px;margin-bottom:6px;white-space:nowrap;}
        .pts .acct-stats{display:flex;gap:34px;}
        .pts .acct-stats div{text-align:right;font-size:11px;color:#8fa8c8;font-weight:600;}
        .pts .acct-stats b{display:block;font-size:19px;font-weight:900;color:#fff;margin-top:3px;letter-spacing:-.3px;}
        .pts .acct-bar{height:6px;border-radius:99px;background:rgba(148,163,184,.25);margin-top:14px;overflow:hidden;position:relative;z-index:1;}
        .pts .acct-bar i{display:block;height:100%;border-radius:99px;background:linear-gradient(90deg,#fbbf24,#fde68a);min-width:4px;}
        .pts .acct-foot{display:flex;justify-content:space-between;gap:10px;font-size:10.5px;color:#8fa8c8;margin-top:7px;position:relative;z-index:1;}
        .pts .card{background:var(--surface);border:1px solid var(--border);border-radius:var(--radius);box-shadow:var(--shadow);padding:20px;}
        .pts .card h3{font-size:15px;font-weight:800;display:flex;align-items:center;gap:8px;margin:0 0 16px;}
        .pts .card h3 .dot{width:8px;height:8px;border-radius:50%;background:var(--primary);}
        .pts .muted{color:var(--muted);}
        .pts .sub{color:var(--sub);font-size:12px;}
        .pts .tiny{font-size:11px;color:var(--sub);}
        .pts .tb-r{margin-left:auto;}
        .pts .badge{display:inline-flex;align-items:center;gap:4px;font-size:11px;font-weight:700;padding:3px 9px;border-radius:999px;}
        .pts .b-green{background:var(--green-soft);color:#047857;}
        .pts .b-gold{background:var(--gold-soft);color:#b45309;}
        .pts .b-sky{background:var(--sky-soft);color:#0369a1;}
        .pts .b-violet{background:var(--violet-soft);color:#6d28d9;}
        .pts .b-rose{background:var(--rose-soft);color:#be123c;}
        .pts .b-gray{background:#f1f5f9;color:#475569;}

        /* overview */
        .pts .hero-card{background:linear-gradient(120deg,#312e81 0%,#4f46e5 55%,#6366f1 100%);color:#fff;border:0;position:relative;overflow:hidden;}
        .pts .hero-card::after{content:"";position:absolute;right:-30px;top:-40px;width:180px;height:180px;border-radius:50%;background:rgba(255,255,255,.08);}
        .pts .hero-card .lv{display:inline-flex;align-items:center;gap:6px;background:rgba(255,255,255,.16);border:1px solid rgba(255,255,255,.25);
            padding:5px 12px;border-radius:999px;font-size:12px;font-weight:700;position:relative;z-index:1;}
        .pts .big-num{font-size:52px;font-weight:900;line-height:1;margin:14px 0 4px;letter-spacing:-1px;position:relative;z-index:1;}
        .pts .big-num small{display:inline;font-size:15px;font-weight:600;opacity:.8;margin-left:6px;}
        .pts .progress{height:9px;background:rgba(255,255,255,.2);border-radius:99px;overflow:hidden;margin-top:16px;position:relative;z-index:1;}
        .pts .progress > i{display:block;height:100%;background:linear-gradient(90deg,#fbbf24,#f59e0b);border-radius:99px;}
        .pts .stat{display:flex;flex-direction:column;gap:6px;}
        .pts .stat .k{font-size:12px;color:var(--muted);font-weight:600;display:flex;align-items:center;gap:6px;}
        .pts .stat .v{font-size:26px;font-weight:900;letter-spacing:-.5px;}
        .pts .stat .v small{font-size:12px;font-weight:600;color:var(--muted);}
        .pts .stat .trend{font-size:11px;font-weight:700;}
        .pts .up{color:var(--green);} .pts .down{color:var(--rose);}
        .pts .ico-box{width:34px;height:34px;border-radius:10px;display:grid;place-items:center;font-size:17px;}
        .pts .ib-gold{background:var(--gold-soft);} .pts .ib-sky{background:var(--sky-soft);}
        .pts .ib-green{background:var(--green-soft);} .pts .ib-violet{background:var(--violet-soft);}

        /* bar chart */
        .pts .bar-row{display:grid;grid-template-columns:120px 1fr 46px;align-items:center;gap:12px;margin-bottom:11px;font-size:12.5px;}
        .pts .bar-track{height:10px;background:var(--surface-muted);border-radius:99px;overflow:hidden;}
        .pts .bar-fill{height:100%;border-radius:99px;display:block;}
        .pts .bar-val{text-align:right;font-weight:800;font-variant-numeric:tabular-nums;}

        /* timeline */
        .pts .tl{list-style:none;position:relative;padding-left:4px;margin:0;}
        .pts .tl::before{content:"";position:absolute;left:9px;top:6px;bottom:6px;width:2px;background:var(--border);}
        .pts .tl li{position:relative;padding:0 0 16px 30px;list-style:none;}
        .pts .tl li:last-child{padding-bottom:0;}
        .pts .tl li::before{content:"";position:absolute;left:4px;top:5px;width:12px;height:12px;border-radius:50%;background:var(--primary);border:3px solid var(--primary-soft);}
        .pts .tl .t-title{font-weight:700;font-size:13px;padding-right:46px;}
        .pts .tl .t-meta{font-size:11.5px;color:var(--sub);margin-top:2px;}
        .pts .tl .t-delta{position:absolute;right:0;top:2px;font-weight:900;color:var(--green);}

        /* ladder */
        .pts .ladder{display:flex;align-items:flex-end;gap:8px;height:170px;padding-top:8px;}
        .pts .step{flex:1;border-radius:10px 10px 4px 4px;display:flex;flex-direction:column;align-items:center;justify-content:flex-end;
            padding-bottom:10px;position:relative;border:1px solid var(--border);font-size:11px;color:var(--muted);font-weight:700;}
        .pts .step .em{font-size:22px;margin-bottom:6px;}
        .pts .step.cur{outline:2px solid var(--primary);outline-offset:2px;color:var(--primary);}
        .pts .step .need{position:absolute;top:8px;font-size:10px;color:var(--sub);}

        /* table */
        .pts .toolbar{display:flex;gap:10px;flex-wrap:wrap;align-items:center;margin-bottom:14px;}
        .pts .filter{display:inline-block;border:1px solid var(--border);background:var(--surface);color:var(--muted)!important;font-size:12.5px;
            padding:8px 12px;border-radius:9px;cursor:pointer;font-weight:600;text-decoration:none!important;line-height:1.3;}
        .pts .filter:hover{background:var(--surface-muted);color:var(--fg)!important;}
        .pts .filter.active{background:var(--primary-soft);color:var(--primary)!important;border-color:#c7d2fe;}
        .pts table{width:100%;border-collapse:collapse;font-size:13px;}
        .pts th{text-align:left;color:var(--muted);font-weight:700;font-size:12px;padding:10px 12px;border-bottom:1px solid var(--border);background:var(--surface-muted);}
        .pts td{padding:11px 12px;border-bottom:1px solid #f1f5f9;}
        .pts tr:last-child td{border-bottom:0;}
        .pts tbody tr:hover{background:var(--surface-muted);}
        .pts .num{text-align:right;font-variant-numeric:tabular-nums;font-weight:800;}
        .pts .plus{color:var(--green);} .pts .minus{color:var(--rose);}
        .pts .foot-note{text-align:center;color:var(--sub);font-size:11.5px;margin-top:14px;line-height:1.9;}
        .pts .pager{display:flex;justify-content:center;gap:8px;margin-top:14px;}
        .pts .pager a,.pts .pager span{font-size:12px;font-weight:800;padding:6px 11px;border-radius:9px;border:1px solid var(--border);
            color:#475569!important;text-decoration:none!important;background:#fff;}
        .pts .pager a:hover{border-color:#c7d2fe;color:var(--primary)!important;}
        .pts .pager span.on{background:var(--primary-soft);border-color:#c7d2fe;color:var(--primary)!important;}
        .pts .empty{padding:26px 16px;text-align:center;color:var(--sub);font-size:12.5px;font-weight:600;}

        /* shop */
        .pts .shop-top{display:flex;justify-content:space-between;align-items:center;gap:16px;flex-wrap:wrap;}
        .pts .wallet{display:flex;align-items:center;gap:12px;background:linear-gradient(120deg,#fff7ed,#fef3c7);border:1px solid #fde68a;
            border-radius:12px;padding:12px 18px;}
        .pts .wallet .coin{width:42px;height:42px;border-radius:50%;background:linear-gradient(145deg,#fbbf24,#f59e0b);
            display:grid;place-items:center;font-size:22px;box-shadow:inset 0 -3px 6px rgba(180,83,9,.3);}
        .pts .wallet .n{font-size:24px;font-weight:900;color:#92400e;line-height:1.2;}
        .pts .wallet .l{font-size:11px;color:#b45309;font-weight:700;}
        .pts .wallet .tk{display:inline-block;margin-top:3px;font-size:10.5px;font-weight:800;color:#0369a1!important;text-decoration:none!important;}
        .pts .goods{display:grid;grid-template-columns:repeat(4,1fr);gap:14px;}
        .pts .item{background:var(--surface);border:1px solid var(--border);border-radius:var(--radius);padding:0;overflow:hidden;
            box-shadow:var(--shadow);transition:.2s;display:flex;flex-direction:column;}
        .pts .item:hover{transform:translateY(-3px);box-shadow:0 12px 28px rgba(16,24,40,.1);}
        .pts .item.off{opacity:.6;filter:grayscale(.45);}
        .pts .item .thumb{height:104px;display:grid;place-items:center;font-size:44px;position:relative;}
        .pts .item .tag{position:absolute;left:10px;top:10px;font-size:10px;font-weight:800;padding:3px 8px;border-radius:999px;background:rgba(255,255,255,.85);}
        .pts .item .body{padding:13px 14px 14px;flex:1;display:flex;flex-direction:column;}
        .pts .item .name{font-weight:800;font-size:14px;color:var(--fg);}
        .pts .item .desc{font-size:11.5px;color:var(--muted);margin:5px 0 12px;flex:1;min-height:32px;}
        .pts .item .foot{display:flex;justify-content:space-between;align-items:center;gap:8px;}
        .pts .item .price{font-weight:900;color:#b45309;font-size:15px;display:flex;align-items:center;gap:4px;}
        .pts .btn{border:0;border-radius:9px;padding:8px 14px;font-size:12.5px;font-weight:800;cursor:pointer;transition:.18s;
            text-decoration:none!important;display:inline-block;line-height:1.35;}
        .pts .btn-primary{background:var(--primary);color:#fff!important;}
        .pts .btn-primary:hover{background:#4338ca;}
        .pts .btn-off{background:#eef2f7;color:#94a3b8!important;box-shadow:none;cursor:not-allowed;pointer-events:none;}
        .pts .btn.aspNetDisabled,.pts .btn[disabled]{opacity:1;cursor:not-allowed;pointer-events:none;}
        .pts .record{font-size:12.5px;}
        .pts .record .r{display:flex;justify-content:space-between;align-items:center;gap:10px;padding:9px 0;border-bottom:1px solid #f1f5f9;}
        .pts .record .r:last-child{border:0;}
        .pts .record .nm{flex:1;font-weight:700;color:var(--fg);}

        /* 我的卡券 */
        .pts .coupon-head{display:flex;align-items:center;justify-content:space-between;margin-bottom:10px;}
        .pts .coupon-head b{font-size:15px;font-weight:800;display:flex;align-items:center;gap:8px;}
        .pts .coupon-head b .dot{width:8px;height:8px;border-radius:50%;background:var(--primary);}
        .pts .coupon-head > span{font-size:11.5px;color:var(--sub);font-weight:700;}
        .pts .coupon{display:flex;align-items:center;gap:12px;padding:12px 4px;border-bottom:1px dashed #eef2f7;}
        .pts .coupon:last-child{border-bottom:0;padding-bottom:2px;}
        .pts .coupon .ic{width:40px;height:40px;border-radius:11px;background:var(--sky-soft);display:grid;place-items:center;font-size:20px;flex:0 0 auto;}
        .pts .coupon .info{flex:1;min-width:0;}
        .pts .coupon .tt{font-size:13.5px;font-weight:800;color:var(--fg);}
        .pts .coupon .ss{font-size:11.5px;color:var(--muted);margin-top:2px;}
        .pts .coupon .ss b{color:#b45309;font-weight:900;font-variant-numeric:tabular-nums;}
        .pts .coupon .use{flex:0 0 auto;background:#2563eb;color:#fff!important;text-decoration:none!important;font-size:12px;font-weight:800;
            padding:7px 16px;border-radius:9px;box-shadow:0 4px 12px rgba(37,99,235,.25);}
        .pts .coupon .use:hover{background:#1d4ed8;}
        .pts .coupon-empty{padding:18px 10px;text-align:center;color:var(--sub);font-size:12.5px;font-weight:600;}

        @media(max-width:1100px){.pts .g6,.pts .g5{grid-template-columns:repeat(3,minmax(0,1fr));}}
        @media(max-width:960px){.pts .g4{grid-template-columns:repeat(2,1fr)}.pts .goods{grid-template-columns:repeat(2,1fr);}.pts .g2{grid-template-columns:1fr;}}
        @media(max-width:700px){.pts .acct-stats{gap:18px}.pts .acct-num{font-size:36px}}
        @media(max-width:560px){.pts .g6,.pts .g5{grid-template-columns:repeat(2,minmax(0,1fr));}.pts .g4,.pts .goods{grid-template-columns:1fr}.pts .tab{font-size:12px;padding:10px}.pts .bar-row{grid-template-columns:86px 1fr 42px}}
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
    <div class="pts">
        <div class="wrap">
            <asp:Literal ID="LitMsg" runat="server" />
            <asp:Literal ID="LitHead" runat="server" />

            <div class="tabs">
                <asp:HyperLink ID="TabMain" runat="server" NavigateUrl="point.aspx?page=main" CssClass="tab"><span class="ico">🏠</span>我的积分</asp:HyperLink>
                <asp:HyperLink ID="TabDetail" runat="server" NavigateUrl="point.aspx?page=detail" CssClass="tab"><span class="ico">📋</span>积分明细</asp:HyperLink>
                <asp:HyperLink ID="TabShop" runat="server" NavigateUrl="point.aspx?page=shop" CssClass="tab"><span class="ico">🛍️</span>积分商店</asp:HyperLink>
            </div>

            <asp:Panel ID="PanelMain" runat="server" CssClass="page active">
                <asp:Literal ID="LitMain" runat="server" />
            </asp:Panel>

            <asp:Panel ID="PanelDetail" runat="server" CssClass="page">
                <div class="card">
                    <h3><span class="dot"></span>积分流水 <span class="sub" style="font-weight:500">每一笔都可追溯 · 含幂等键防重复</span></h3>
                    <asp:Literal ID="LitDetail" runat="server" />
                </div>
            </asp:Panel>

            <asp:Panel ID="PanelShop" runat="server" CssClass="page">
                <div class="card shop-top" style="margin-bottom:16px;">
                    <div class="wallet">
                        <div class="coin">💰</div>
                        <div>
                            <div class="l">我的可用积分</div>
                            <div class="n"><asp:Literal ID="LitWallet" runat="server" /></div>
                            <asp:Literal ID="LitTicketHint" runat="server" />
                        </div>
                    </div>
                    <div class="toolbar" style="margin:0;">
                        <asp:Literal ID="LitChips" runat="server" />
                    </div>
                </div>

                <div class="card" style="margin-bottom:16px;">
                    <asp:Literal ID="LitCoupons" runat="server" />
                </div>

                <div class="goods">
                    <asp:Repeater ID="RptItems" runat="server" OnItemCommand="RptItems_ItemCommand" OnItemDataBound="RptItems_ItemDataBound">
                        <ItemTemplate>
                            <div class='item<%# Eval("OffClass") %>'>
                                <div class="thumb" style='background:<%# Eval("ThumbBg") %>'>
                                    <span class='tag <%# Eval("TagClass") %>'><%# Eval("Tag") %></span><%# Eval("Icon") %>
                                </div>
                                <div class="body">
                                    <div class="name"><%# Eval("ItemName") %></div>
                                    <div class="desc"><%# Eval("Descr") %></div>
                                    <div class="foot">
                                        <span class="price">💰 <%# Eval("Price") %></span>
                                        <asp:LinkButton ID="BtnBuy" runat="server" CssClass="btn btn-primary" CommandName="buy"
                                            CommandArgument='<%# Eval("ItemId") %>' Text='<%# Eval("BtnText") %>'
                                            OnClientClick="return confirm('确定用积分兑换该商品吗？');" />
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Literal ID="LitNoItem" runat="server" />
                </div>

                <div class="card" style="margin-top:16px;">
                    <h3><span class="dot"></span>兑换记录</h3>
                    <div class="record"><asp:Literal ID="LitShopFoot" runat="server" /></div>
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
