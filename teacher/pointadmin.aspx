<%@ Page Title="积分与商店" Language="C#" MasterPageFile="~/teacher/Teach.master" AutoEventWireup="true" CodeFile="pointadmin.aspx.cs" Inherits="Teacher_pointadmin" ResponseEncoding="utf-8" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" Runat="Server">
    <style>
        .pa-wrap { max-width: 1180px; margin: 0 auto; }
        .pa-head { display: flex; align-items: flex-start; justify-content: space-between; gap: 14px; flex-wrap: wrap; margin-bottom: 14px; }
        .pa-head h1 { margin: 0; font-size: 22px; font-weight: 900; color: #0f172a; letter-spacing: -.3px; }
        .pa-head p { margin: 5px 0 0; font-size: 12px; color: #94a3b8; font-weight: 600; }
        .pa-head .r { display: flex; gap: 8px; flex-wrap: wrap; }
        .pa-btn { display: inline-block; border: 0; cursor: pointer; padding: 9px 15px; border-radius: 10px; font-size: 12.5px; font-weight: 900;
            background: linear-gradient(135deg,#fbbf24,#f59e0b); color: #422006 !important; box-shadow: 0 4px 12px rgba(245,158,11,.28); text-decoration: none !important; }
        .pa-btn.blue { background: linear-gradient(135deg,#3b82f6,#2563eb); color: #fff !important; box-shadow: 0 4px 12px rgba(37,99,235,.28); }
        .pa-btn.gray { background: #eef2f7; color: #475569 !important; box-shadow: none; }
        .pa-btn.red { background: #fee2e2; color: #b91c1c !important; box-shadow: none; }
        .pa-btn.green { background: #dcfce7; color: #15803d !important; box-shadow: none; }
        .pa-btn.sm { padding: 5px 10px; font-size: 11.5px; border-radius: 8px; }
        .pa-msg { border-radius: 12px; padding: 11px 14px; font-size: 13px; font-weight: 700; margin-bottom: 14px; }
        .pa-msg.ok { background: #ecfdf5; border: 1px solid #a7f3d0; color: #047857; }
        .pa-msg.err { background: #fef2f2; border: 1px solid #fecaca; color: #b91c1c; }

        /* KPI */
        .pa-grid4 { display: grid; grid-template-columns: repeat(4, minmax(0,1fr)); gap: 12px; margin-bottom: 14px; }
        .pa-kpi { background: #fff; border: 1px solid #e8edf5; border-radius: 16px; box-shadow: 0 8px 22px rgba(15,23,42,.05); padding: 14px 16px; }
        .pa-kpi span { display: block; font-size: 11.5px; color: #94a3b8; font-weight: 800; }
        .pa-kpi b { display: block; font-size: 24px; font-weight: 900; color: #0f172a; margin-top: 3px; line-height: 1.15; }
        .pa-kpi b small { font-size: 12px; font-weight: 800; color: #94a3b8; }
        .pa-kpi em { display: block; font-style: normal; font-size: 11px; color: #94a3b8; font-weight: 700; margin-top: 3px; }

        /* 子页切换 */
        .pa-tabs { display: flex; gap: 8px; flex-wrap: wrap; margin-bottom: 14px; }
        .pa-tabs a { padding: 9px 16px; border-radius: 10px; font-size: 12.5px; font-weight: 800; color: #475569 !important;
            text-decoration: none !important; background: #fff; border: 1px solid #e2e8f0; }
        .pa-tabs a.on { background: #2563eb; border-color: #2563eb; color: #fff !important; box-shadow: 0 6px 14px rgba(37,99,235,.22); }

        /* 卡片 */
        .pa-card { background: #fff; border: 1px solid #e8edf5; border-radius: 16px; box-shadow: 0 8px 22px rgba(15,23,42,.05); padding: 16px; margin-bottom: 14px; }
        .pa-card h2, .pa-card h3 { margin: 0 0 12px; font-size: 14.5px; font-weight: 900; color: #0f172a; display: flex; align-items: center; gap: 8px; }
        .pa-card h2 i, .pa-card h3 i { width: 8px; height: 8px; border-radius: 50%; background: #2563eb; display: inline-block; }
        .pa-card h2 .r, .pa-card h3 .r { margin-left: auto; display: flex; gap: 8px; align-items: center; }

        /* 表格 */
        .pa-table { width: 100%; border-collapse: collapse; }
        .pa-table th { text-align: left; font-size: 11px; color: #94a3b8; font-weight: 800; padding: 8px; border-bottom: 1px solid #eef2f7; white-space: nowrap; }
        .pa-table td { font-size: 12.5px; color: #334155; padding: 10px 8px; border-bottom: 1px dashed #eef2f7; vertical-align: middle; }
        .pa-table tr:last-child td { border-bottom: none; }
        .pa-table .grp { color: #64748b; font-weight: 800; font-size: 11.5px; white-space: nowrap; }
        .pa-table .beh { color: #475569; font-weight: 700; white-space: nowrap; }
        .pa-table .vals { white-space: nowrap; }
        .pa-sep { color: #cbd5e1; font-weight: 900; margin: 0 4px; }
        .pa-table .muted, .muted { color: #94a3b8; font-size: 11.5px; font-weight: 600; }
        .pa-table .num { font-weight: 900; color: #b45309; }
        .pa-list { display: block; }
        .pa-empty { padding: 24px 10px; text-align: center; color: #94a3b8; font-size: 12.5px; font-weight: 600; }

        /* 参数控件 */
        .pa-in { height: 34px; border: 1px solid #cbd5e1; border-radius: 9px; padding: 0 10px; font-size: 13px; font-weight: 700; outline: none; background: #fff; }
        .pa-in:focus { border-color: #3b82f6; box-shadow: 0 0 0 3px rgba(59,130,246,.13); }
        .pa-in.num { width: 66px; text-align: center; }
        .pa-in.wide { width: 100%; }
        .pa-sw { display: inline-flex; width: 38px; height: 20px; border-radius: 99px; background: #cbd5e1; position: relative; cursor: pointer; transition: .15s; vertical-align: middle; }
        .pa-sw.on { background: #16a34a; }
        .pa-sw input { display: none; }
        .pa-sw i { position: absolute; top: 2px; left: 2px; width: 16px; height: 16px; border-radius: 50%; background: #fff; transition: .15s; }
        .pa-sw.on i { left: 20px; }
        .pa-unit { font-size: 11.5px; color: #94a3b8; font-weight: 700; margin-left: 5px; }

        /* 概览 */
        .pa-grid3 { display: grid; grid-template-columns: repeat(3, minmax(0,1fr)); gap: 14px; }
        .pa-rank { display: flex; align-items: center; gap: 10px; padding: 9px 0; border-bottom: 1px dashed #eef2f7; }
        .pa-rank:last-child { border-bottom: 0; }
        .pa-rank .no { width: 22px; height: 22px; border-radius: 7px; background: #f1f5f9; color: #64748b; font-size: 11px; font-weight: 900; display: grid; place-items: center; }
        .pa-rank .no.g1 { background: #fef3c7; color: #b45309; }
        .pa-rank .no.g2 { background: #e2e8f0; color: #475569; }
        .pa-rank .no.g3 { background: #ffedd5; color: #c2410c; }
        .pa-rank .nm { flex: 1; font-size: 12.5px; font-weight: 700; color: #334155; }
        .pa-rank .nm small { display: block; color: #94a3b8; font-weight: 600; font-size: 10.5px; }
        .pa-rank b { font-size: 13px; color: #0f172a; }
        .pa-mini { display: flex; align-items: center; justify-content: space-between; padding: 9px 0; border-bottom: 1px dashed #eef2f7; font-size: 12.5px; font-weight: 700; color: #334155; }
        .pa-mini:last-child { border-bottom: 0; }
        .pa-badge { display: inline-block; font-size: 10.5px; font-weight: 800; padding: 2px 8px; border-radius: 999px; background: #dcfce7; color: #15803d; }
        .pa-badge.off { background: #f1f5f9; color: #94a3b8; }
        .pa-badge.warn { background: #fef3c7; color: #b45309; }
        .pa-badge.sky { background: #e0f2fe; color: #0369a1; }
        .pa-badge.violet { background: #ede9fe; color: #6d28d9; }
        .pa-audit { display: flex; align-items: center; gap: 10px; padding: 10px 0; border-bottom: 1px dashed #eef2f7; }
        .pa-audit:last-child { border-bottom: 0; }
        .pa-audit .ic { font-size: 20px; }
        .pa-audit .info { flex: 1; min-width: 0; }
        .pa-audit .info b { display: block; font-size: 12.5px; color: #0f172a; }
        .pa-audit .info small { display: block; color: #94a3b8; font-size: 10.5px; font-weight: 600; margin-top: 1px; }

        /* 商品编辑表单 */
        .pa-form { display: grid; grid-template-columns: repeat(2, minmax(0,1fr)); gap: 10px; }
        .pa-form label { display: block; font-size: 11.5px; font-weight: 800; color: #64748b; margin-bottom: 4px; }
        .pa-form .full { grid-column: span 2; }
        .pa-form .pa-in { width: 100%; }
        textarea.pa-in { height: 70px; padding: 8px 10px; resize: vertical; }

        /* 游戏库 */
        .mode-box { display: flex; gap: 10px; flex-wrap: wrap; align-items: center; }
        .mode-box label { border: 1px solid #e2e8f0; border-radius: 10px; padding: 8px 14px; font-size: 12.5px; font-weight: 800; color: #475569; cursor: pointer; margin: 0; }
        .mode-box label.on { background: #eff6ff; border-color: #bfdbfe; color: #1d4ed8; }
        .mode-box input { display: none; }
        .mode-box.cosy { margin-top: 10px; gap: 6px; }
        .mode-box.cosy label { padding: 5px 10px; font-size: 11.5px; border-radius: 8px; }
        .pa-game { display: flex; align-items: center; gap: 10px; margin-bottom: 10px; }
        .pa-game .ic { font-size: 24px; }
        .pa-game .info { flex: 1; min-width: 0; }
        .pa-game .info b { display: block; font-size: 13px; color: #0f172a; }
        .pa-game .info small { display: block; color: #94a3b8; font-size: 10.5px; font-weight: 600; }

        /* 游戏类型 */
        .pa-typebar { display: flex; flex-wrap: wrap; gap: 8px; margin-bottom: 12px; }
        .pa-typebar button { padding: 6px 14px; border-radius: 999px; border: 1px solid #e2e8f0; background: #fff; font-size: 12.5px; font-weight: 800; color: #475569; cursor: pointer; }
        .pa-typebar button.on { background: #ecfeff; border-color: #67e8f9; color: #0e7490; }
        .pa-type-row { display: flex; align-items: center; gap: 8px; flex-wrap: wrap; margin-top: 10px; }
        .pa-type-tag { display: inline-flex; align-items: center; padding: 5px 10px; border-radius: 8px; background: #f0fdfa; border: 1px solid #99f6e4; color: #0f766e; font-size: 11.5px; font-weight: 800; white-space: nowrap; }
        .pa-type-tag.none { background: #f8fafc; border-color: #e2e8f0; color: #94a3b8; }

        /* 编辑弹窗 */
        .pa-modal-mask { position: fixed; inset: 0; background: rgba(15,23,42,.45); z-index: 1200; display: none; align-items: center; justify-content: center; padding: 16px; }
        .pa-modal-mask.show { display: flex; }
        .pa-modal { background: #fff; border-radius: 16px; width: min(560px, 96vw); max-height: 88vh; overflow: auto; padding: 18px; box-shadow: 0 30px 70px -20px rgba(15,23,42,.5); }
        .pa-modal h3 { margin-top: 0; }

        .pa-crumb { font-size: 12px; font-weight: 800; color: #475569; display: flex; flex-wrap: wrap; gap: 4px; align-items: center; margin-bottom: 10px; }
        .pa-crumb a { color: #2563eb; text-decoration: none; }
        .pa-browse { display: flex; flex-wrap: wrap; gap: 8px; }
        .pa-dir { display: inline-flex; align-items: center; gap: 6px; padding: 8px 12px; border: 1px solid #e2e8f0; border-radius: 10px; font-size: 12.5px; font-weight: 800; color: #475569; text-decoration: none; background: #fff; }
        .pa-dir:hover { border-color: #bfdbfe; background: #f8fbff; }
        .pa-dir.ok { border-color: #bbf7d0; background: #f0fdf4; color: #15803d; }
        .pa-dir.up { background: #f8fafc; }
        .pa-dir .tag { font-size: 10px; background: #dcfce7; color: #15803d; padding: 1px 6px; border-radius: 999px; }
        .pa-okline { font-size: 12.5px; font-weight: 800; color: #15803d; background: #f0fdf4; border: 1px solid #bbf7d0; border-radius: 10px; padding: 10px 12px; margin: 6px 0; }
        .pa-okline code { background: #fff; padding: 1px 6px; border-radius: 6px; }

        .pa-actions { display: flex; gap: 10px; justify-content: flex-end; margin-top: 4px; }
        .foot-note { font-size: 11px; color: #94a3b8; font-weight: 600; margin-top: 10px; line-height: 1.7; }

        @media (max-width: 900px) {
            .pa-grid4 { grid-template-columns: repeat(2,minmax(0,1fr)); }
            .pa-grid3 { grid-template-columns: 1fr; }
            .pa-form { grid-template-columns: 1fr; }
            .pa-form .full { grid-column: span 1; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <div class="pa-wrap">
        <div class="pa-head">
            <div>
                <h1>🪙 积分与商店</h1>
                <p>分值、上限、开关、商品、游戏都可配置；保存后只影响之后产生的流水，不回算历史。</p>
            </div>
            <div class="r">
                <a class="pa-btn blue" href="../student/pointgame.aspx?mode=teacher" target="_blank">🎮 游戏券核销</a>
                <a class="pa-btn gray" href="../student/point.aspx" target="_blank">预览学生积分页</a>
            </div>
        </div>

        <asp:Literal ID="LitMsg" runat="server" />

        <div class="pa-grid4">
            <div class="pa-kpi"><span>当前规则版本</span><b><asp:Literal ID="LitKpiVer" runat="server" /></b><em><asp:Literal ID="LitKpiVerTime" runat="server" /></em></div>
            <div class="pa-kpi"><span>今日发放</span><b><asp:Literal ID="LitKpiEarn" runat="server" /></b><em><asp:Literal ID="LitKpiRows" runat="server" /></em></div>
            <div class="pa-kpi"><span>商店在架商品</span><b><asp:Literal ID="LitKpiItems" runat="server" /></b><em><asp:Literal ID="LitKpiItemsNote" runat="server" /></em></div>
            <div class="pa-kpi"><span>游戏时长兑换</span><b><asp:Literal ID="LitKpiTickets" runat="server" /></b><em><asp:Literal ID="LitKpiTicketNote" runat="server" /></em></div>
        </div>

        <div class="pa-tabs">
            <asp:HyperLink ID="TabOverview" runat="server" NavigateUrl="pointadmin.aspx?tab=overview" Text="概览" />
            <asp:HyperLink ID="TabConfig" runat="server" NavigateUrl="pointadmin.aspx?tab=config" Text="规则参数" />
            <asp:HyperLink ID="TabGoods" runat="server" NavigateUrl="pointadmin.aspx?tab=goods" Text="商品管理" />
            <asp:HyperLink ID="TabGame" runat="server" NavigateUrl="pointadmin.aspx?tab=game" Text="游戏库" />
            <asp:HyperLink ID="TabTickets" runat="server" NavigateUrl="pointadmin.aspx?tab=tickets" Text="游戏券" />
        </div>

        <!-- ================= 概览（教师管理） ================= -->
        <asp:Panel ID="PanelOverview" runat="server">
            <div class="pa-grid3">
                <div class="pa-card">
                    <h3><i></i>班级积分榜</h3>
                    <asp:Literal ID="LitBoard" runat="server" />
                    <div class="foot-note">按可用积分排序 · 每 5 分钟刷新</div>
                </div>
                <div class="pa-card">
                    <h3><i style="background:#f59e0b"></i>规则开关</h3>
                    <asp:Literal ID="LitSwitchSummary" runat="server" />
                </div>
                <div class="pa-card">
                    <h3><i style="background:#ef4444"></i>兑换审核</h3>
                    <asp:Literal ID="LitAuditMini" runat="server" />
                    <div class="foot-note">实物奖励线下发放后点「通过」，虚拟商品自动到账。</div>
                </div>
            </div>
        </asp:Panel>

        <!-- ================= 规则参数 ================= -->
        <asp:Panel ID="PanelConfig" runat="server">
            <div class="pa-card">
                <h3><i></i>总开关与上限</h3>
                <table class="pa-table">
                    <thead><tr><th style="width:100px">分组</th><th style="width:240px">参数</th><th style="width:170px">当前值</th><th>说明</th></tr></thead>
                    <tbody><asp:Literal ID="LitCfgTop" runat="server" /></tbody>
                </table>
                <div class="pa-actions">
                    <asp:Button ID="BtnSaveConfigTop" runat="server" Text="保存参数" CssClass="pa-btn" OnClick="BtnSaveConfig_Click" />
                </div>
                <div class="foot-note">改完总开关点这里保存即可，无需滚到页面底部。</div>
            </div>

            <div class="pa-card">
                <h3><i style="background:#22c55e"></i>获得规则分值</h3>
                <table class="pa-table">
                    <thead><tr><th style="width:100px">来源</th><th style="width:300px">行为</th><th style="width:250px">分值</th><th>上限 / 说明</th></tr></thead>
                    <tbody><asp:Literal ID="LitCfgEarn" runat="server" /></tbody>
                </table>
            </div>

            <div class="pa-card">
                <h3><i style="background:#8b5cf6"></i>打字优秀线</h3>
                <table class="pa-table">
                    <thead><tr><th style="width:100px">分组</th><th style="width:240px">参数</th><th style="width:170px">当前值</th><th>说明</th></tr></thead>
                    <tbody><asp:Literal ID="LitCfgType" runat="server" /></tbody>
                </table>
            </div>

            <div class="pa-card">
                <h3><i style="background:#f59e0b"></i>商店与游戏</h3>
                <table class="pa-table">
                    <thead><tr><th style="width:100px">分组</th><th style="width:240px">参数</th><th style="width:170px">当前值</th><th>说明</th></tr></thead>
                    <tbody><asp:Literal ID="LitCfgShop" runat="server" /></tbody>
                </table>
                <div class="pa-actions">
                    <asp:Button ID="BtnSaveConfig" runat="server" Text="保存参数" CssClass="pa-btn" OnClick="BtnSaveConfig_Click" />
                </div>
                <div class="foot-note">所有分值都按「分/次」计；保存后新请求立即生效，已产生的流水不回溯。</div>
            </div>
        </asp:Panel>

        <!-- ================= 商品管理 ================= -->
        <asp:Panel ID="PanelGoods" runat="server">
            <asp:Panel ID="PanelEdit" runat="server" Visible="false">
                <div class="pa-card">
                    <h3><i style="background:#f59e0b"></i><asp:Literal ID="LitEditTitle" runat="server" /></h3>
                    <asp:HiddenField ID="HfItemId" runat="server" Value="0" />
                    <div class="pa-form">
                        <div><label>商品名称</label><asp:TextBox ID="TxtItemName" runat="server" CssClass="pa-in" /></div>
                        <div><label>类型</label>
                            <asp:DropDownList ID="DdlItemType" runat="server" CssClass="pa-in">
                                <asp:ListItem Value="game_time" Text="游戏时长" />
                                <asp:ListItem Value="privilege" Text="特权卡" />
                                <asp:ListItem Value="cosmetic" Text="荣誉装扮" />
                                <asp:ListItem Value="physical" Text="实物奖励" />
                            </asp:DropDownList>
                        </div>
                        <div><label>图标（emoji）</label><asp:TextBox ID="TxtIcon" runat="server" CssClass="pa-in" MaxLength="8" /></div>
                        <div><label>价格（积分）</label><asp:TextBox ID="TxtPrice" runat="server" CssClass="pa-in" /></div>
                        <div><label>库存（-1 = 不限）</label><asp:TextBox ID="TxtStock" runat="server" CssClass="pa-in" /></div>
                        <div><label>每节限兑（0 = 不限）</label><asp:TextBox ID="TxtLimit" runat="server" CssClass="pa-in" /></div>
                        <div><label>排序（小的在前）</label><asp:TextBox ID="TxtSort" runat="server" CssClass="pa-in" /></div>
                        <div><label>状态</label>
                            <asp:DropDownList ID="DdlStatus" runat="server" CssClass="pa-in">
                                <asp:ListItem Value="1" Text="上架" />
                                <asp:ListItem Value="0" Text="下架" />
                            </asp:DropDownList>
                        </div>
                        <div class="full"><label>描述</label><asp:TextBox ID="TxtDescr" runat="server" CssClass="pa-in" TextMode="MultiLine" /></div>
                        <div class="full"><label>扩展（游戏分钟，如 {"minutes":10}）</label><asp:TextBox ID="TxtMeta" runat="server" CssClass="pa-in" /></div>
                    </div>
                    <div style="margin-top:12px;display:flex;gap:8px;">
                        <asp:Button ID="BtnSaveItem" runat="server" Text="保存商品" CssClass="pa-btn" OnClick="BtnSaveItem_Click" />
                        <a class="pa-btn gray" href="pointadmin.aspx?tab=goods">取消</a>
                    </div>
                </div>
            </asp:Panel>

            <div class="pa-card">
                <h3><i></i>商品管理
                    <span class="r"><a class="pa-btn sm" href="pointadmin.aspx?tab=goods&edit=0">+ 上架新商品</a></span>
                </h3>
                <asp:Repeater ID="RptGoods" runat="server">
                    <HeaderTemplate>
                        <table class="pa-table"><tr><th>商品</th><th>类型</th><th>价格</th><th>库存</th><th>限兑</th><th>状态</th><th>操作</th></tr></HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><span style="font-size:15px;"><%# Eval("Icon") %></span> <b><%# Eval("ItemName") %></b><div class="muted"><%# Eval("Descr") %></div></td>
                            <td><span class="pa-badge sky"><%# Eval("TypeName") %></span></td>
                            <td><b class="num"><%# Eval("Price") %></b> 分</td>
                            <td><%# Eval("StockText") %></td>
                            <td class="muted"><%# Eval("LimitText") %></td>
                            <td><span class='pa-badge<%# Eval("StatusClass") %>'><%# Eval("StatusText") %></span></td>
                            <td>
                                <a class="pa-btn sm gray" href='pointadmin.aspx?tab=goods&edit=<%# Eval("ItemId") %>'>编辑</a>
                                <a class="pa-btn sm gray" href='pointadmin.aspx?tab=goods&toggle=<%# Eval("ItemId") %>&to=<%# Eval("ToStatus") %>'><%# Eval("ToggleText") %></a>
                                <a class="pa-btn sm red" href='pointadmin.aspx?tab=goods&del=<%# Eval("ItemId") %>' onclick="return confirm('确定删除该商品吗？已产生兑换记录的商品不会被删除。');">删除</a>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></table></FooterTemplate>
                </asp:Repeater>
                <asp:Literal ID="LitNoGoods" runat="server" />
                <div class="foot-note">下架不影响已兑换的券；虚拟商品兑换后立即到账，实物进「兑换审核」队列。</div>
            </div>
        </asp:Panel>

        <!-- ================= 游戏库 ================= -->
        <asp:Panel ID="PanelGame" runat="server">
            <div class="pa-card">
                <h3><i style="background:#f59e0b"></i>运行模式</h3>
                <div class="mode-box" id="modeBox">
                    <asp:Literal ID="LitModeBox" runat="server" />
                </div>
                <div class="foot-note">
                    <b>这里选的是全局默认模式，只对下方「跟随全局」的游戏生效。</b><br />
                    积分兑换模式：学生花积分买一张时长券，每节课最多 <asp:Literal ID="LitModePer" runat="server" /> 次，兑换后直接进游戏，无需老师审核。<br />
                    免积分模式：学生不需要券就能玩，不扣分、不占次数；已兑换的券不受影响。<br />
                    每个游戏都可以在下方单独选择「跟随全局 / 积分兑换 / 免积分 / 关闭」，单独设置优先于全局。<br />
                    学生入口：学生登录后顶部导航「<b>游戏中心</b>」，或从积分商店进入。
                </div>
                <div style="margin-top:8px;font-size:12px;font-weight:800;color:#dc2626;line-height:1.7;">
                    游戏添加：将某个网页游戏文件夹复制到 game 文件夹，首页修改为 index.html，点击下方的添加游戏手动加入。
                </div>
                <div class="pa-actions" style="margin-top:12px;">
                    <asp:Button ID="BtnSaveGameMode" runat="server" Text="模式保存" CssClass="pa-btn blue" OnClick="BtnSaveGameMode_Click" />
                </div>
            </div>

            <div class="pa-card">
                <h3><i style="background:#14b8a6"></i>游戏类型</h3>
                <div class="pa-typebar" id="typeBar"><asp:Literal ID="LitTypeBar" runat="server" /></div>
                <asp:TextBox ID="TxtGameTypes" runat="server" CssClass="pa-in wide" />
                <div class="foot-note">多个类型用英文分号 <b>;</b> 分隔；可直接修改名称或追加新类型（如：<code>动作类;益智类;射击类;休闲类;体育类;冒险类;音乐类</code>）。点击上方类型筛选下方游戏，「全部」显示所有游戏。</div>
                <div class="pa-actions">
                    <asp:Button ID="BtnSaveGameTypes" runat="server" Text="保存游戏类型" CssClass="pa-btn blue" OnClick="BtnSaveGameTypes_Click" />
                    <button type="button" class="pa-btn" onclick="openGameAdd();return false;">添加游戏</button>
                </div>
            </div>

            <div class="pa-grid3" id="gameGrid">
                <asp:Literal ID="LitGameCards" runat="server" />
            </div>

            <div class="pa-card">
                <h3><i style="background:#8b5cf6"></i>游戏列表
                    <span class="r"><a class="pa-btn sm blue" href="pointadmin.aspx?tab=game&add=1">+ 添加游戏</a></span>
                </h3>
                <asp:TextBox ID="TxtGameList" runat="server" CssClass="pa-in wide" TextMode="MultiLine" />
                <div class="foot-note">格式：<b>路径键|名称</b>，分号分隔，例如 <code>sokoban|推箱子;wuziqi|五子棋;ztype|打字游戏;fruitninja|键盘水果忍者;typing|打字PK;chess|象棋</code>。内置键：sokoban / wuziqi / ztype / fruitninja / typing / chess。<br />要修改某个游戏的名称、路径、模式或排序，点上方卡片里的「编辑各项信息」。</div>
                <div class="pa-actions">
                    <asp:Button ID="BtnSaveGame" runat="server" Text="保存游戏设置" CssClass="pa-btn" OnClick="BtnSaveGame_Click" />
                </div>
            </div>

            <asp:Panel ID="PanelEditGame" runat="server" CssClass="pa-modal-mask">
                <div class="pa-modal">
                    <h3><i style="background:#3b82f6"></i>编辑各项信息
                        <span class="r"><a class="pa-btn sm gray" href="javascript:;" onclick="closeGameEdit();return false;">关闭</a></span>
                    </h3>
                    <asp:Literal ID="LitEditHead" runat="server" />
                    <asp:HiddenField ID="HfEditKey" runat="server" />
                    <div class="pa-form" style="margin-top:12px;">
                        <div><label>游戏名称</label><asp:TextBox ID="TxtEditName" runat="server" CssClass="pa-in" /></div>
                        <div><label>显示模式</label>
                            <asp:DropDownList ID="DdlEditMode" runat="server" CssClass="pa-in">
                                <asp:ListItem Value="auto" Text="跟随全局" />
                                <asp:ListItem Value="points" Text="积分兑换" />
                                <asp:ListItem Value="free" Text="免积分" />
                                <asp:ListItem Value="off" Text="关闭" />
                            </asp:DropDownList>
                        </div>
                        <div><label>游戏类型</label><asp:DropDownList ID="DdlEditType" runat="server" CssClass="pa-in" /></div>
                        <div class="full"><label>游戏路径 / 路径键</label><asp:TextBox ID="TxtEditPath" runat="server" CssClass="pa-in wide" /></div>
                        <div><label>排序位置</label><asp:TextBox ID="TxtEditSort" runat="server" CssClass="pa-in" /></div>
                    </div>
                    <div class="foot-note">路径可以是内置键（如 chess）、站内文件（如 game/chess/index.html），或包含入口文件的目录（如 game/chess）。单次时长与每节限次是全局设置，可在「规则参数」里修改。</div>
                    <div class="pa-actions" style="justify-content:flex-start;margin-top:12px;">
                        <asp:Button ID="BtnEditGame" runat="server" Text="保存修改" CssClass="pa-btn blue" OnClick="BtnEditGame_Click" />
                        <asp:Button ID="BtnDeleteGame" runat="server" Text="删除游戏" CssClass="pa-btn red" OnClick="BtnDeleteGame_Click" OnClientClick="return confirm('确定从游戏列表删除该游戏吗？');" />
                        <a class="pa-btn gray" href="javascript:;" onclick="closeGameEdit();return false;">取消</a>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="PanelAddGameModal" runat="server" CssClass="pa-modal-mask">
                <div class="pa-modal">
                    <h3><i style="background:#22c55e"></i>添加游戏
                        <span class="r"><a class="pa-btn sm gray" href="javascript:;" onclick="closeGameAdd();return false;">关闭</a></span>
                    </h3>
                    <asp:HiddenField ID="HfAddDirModal" runat="server" />
                    <asp:HiddenField ID="HfAddNameDir" runat="server" />
                    <asp:Button ID="BtnAddDirPost" runat="server" OnClick="BtnAddDirPost_Click" style="display:none;" />
                    <asp:Literal ID="LitBrowseModal" runat="server" />
                    <asp:Panel ID="PanelAddFormModal" runat="server" Visible="false">
                        <div class="pa-form" style="margin-top:12px;">
                            <div><label>游戏名称</label><asp:TextBox ID="TxtAddName" runat="server" CssClass="pa-in" /></div>
                            <div><label>选择类型</label><asp:DropDownList ID="DdlAddType" runat="server" CssClass="pa-in" /></div>
                        </div>
                        <div class="pa-actions" style="justify-content:flex-start;margin-top:12px;">
                            <asp:Button ID="BtnAddGameByModal" runat="server" Text="添加到游戏列表" CssClass="pa-btn blue" OnClick="BtnAddGameByModal_Click" />
                            <a class="pa-btn gray" href="javascript:;" onclick="closeGameAdd();return false;">取消</a>
                        </div>
                    </asp:Panel>
                </div>
            </asp:Panel>

            <asp:Panel ID="PanelAddGame" runat="server" Visible="false">
                <div class="pa-card">
                    <h3><i style="background:#22c55e"></i>选择游戏目录</h3>
                    <asp:Literal ID="LitBrowse" runat="server" />
                    <asp:Panel ID="PanelAddForm" runat="server" Visible="false">
                        <asp:HiddenField ID="HfGameDir" runat="server" />
                        <div class="pa-form" style="margin-top:12px;">
                            <div><label>游戏名称</label><asp:TextBox ID="TxtNewGameName" runat="server" CssClass="pa-in" /></div>
                        </div>
                        <div class="pa-actions" style="justify-content:flex-start;margin-top:12px;">
                            <asp:Button ID="BtnAddGame" runat="server" Text="添加到游戏列表" CssClass="pa-btn blue" OnClick="BtnAddGame_Click" />
                            <a class="pa-btn gray" href="pointadmin.aspx?tab=game">取消</a>
                        </div>
                    </asp:Panel>
                </div>
            </asp:Panel>
        </asp:Panel>

        <!-- ================= 游戏券 ================= -->
        <asp:Panel ID="PanelTickets" runat="server">
            <div class="pa-card">
                <h3><i style="background:#22c55e"></i>补发游戏券</h3>
                <div style="display:flex;gap:10px;flex-wrap:wrap;align-items:flex-end;">
                    <div style="flex:1;min-width:160px;"><label style="display:block;font-size:11.5px;font-weight:800;color:#64748b;margin-bottom:4px;">学生学号</label>
                        <asp:TextBox ID="TxtSnum" runat="server" CssClass="pa-in wide" placeholder="如 50501" /></div>
                    <div style="width:100px;"><label style="display:block;font-size:11.5px;font-weight:800;color:#64748b;margin-bottom:4px;">分钟</label>
                        <asp:TextBox ID="TxtMinutes" runat="server" CssClass="pa-in wide" Text="10" /></div>
                    <asp:Button ID="BtnGrant" runat="server" Text="补发一张券" CssClass="pa-btn" OnClick="BtnGrant_Click" />
                </div>
                <div class="foot-note">补发不扣积分，用于免积分模式或临时奖励。</div>
            </div>
            <div class="pa-card">
                <h3><i style="background:#f59e0b"></i>今日游戏券</h3>
                <asp:Literal ID="LitTickets" runat="server" />
            </div>
        </asp:Panel>
    </div>

    <script>
        (function () {
            var box = document.getElementById('modeBox');
            if (!box) return;
            var labels = box.getElementsByTagName('label');
            function sync() {
                for (var i = 0; i < labels.length; i++) {
                    var inp = labels[i].getElementsByTagName('input')[0];
                    if (inp && inp.checked) { labels[i].className = 'on'; } else { labels[i].className = ''; }
                }
            }
            for (var i = 0; i < labels.length; i++) {
                labels[i].onclick = function () { var inp = this.getElementsByTagName('input')[0]; if (inp) { inp.checked = true; } sync(); };
            }
            sync();
        })();

        // 游戏类型筛选：点击类型只显示同类型游戏，「全部」恢复所有
        (function () {
            var bar = document.getElementById('typeBar');
            var grid = document.getElementById('gameGrid');
            if (!bar || !grid) return;
            var btns = bar.getElementsByTagName('button');
            function apply(t) {
                for (var i = 0; i < btns.length; i++) {
                    btns[i].className = btns[i].getAttribute('data-type') === t ? 'on' : '';
                }
                var cards = grid.children;
                for (var j = 0; j < cards.length; j++) {
                    var c = cards[j];
                    if (!c.getAttribute || c.getAttribute('data-gtype') === null) continue;
                    c.style.display = (t === '' || c.getAttribute('data-gtype') === t) ? '' : 'none';
                }
            }
            for (var i = 0; i < btns.length; i++) {
                btns[i].onclick = function () { apply(this.getAttribute('data-type') || ''); return false; };
            }
        })();

        // 「编辑各项信息」弹窗
        function paCardOf(el) {
            while (el && el !== document.body) {
                if (el.className && (' ' + el.className + ' ').indexOf(' pa-card ') >= 0) { return el; }
                el = el.parentNode;
            }
            return null;
        }
        function paSetVal(id, v) {
            var el = document.getElementById(id);
            if (el) { el.value = v || ''; }
        }
        function openGameEdit(btn) {
            var card = paCardOf(btn);
            if (!card) { return false; }
            paSetVal('<%= HfEditKey.ClientID %>', card.getAttribute('data-key'));
            paSetVal('<%= TxtEditName.ClientID %>', card.getAttribute('data-name'));
            paSetVal('<%= TxtEditPath.ClientID %>', card.getAttribute('data-key'));
            paSetVal('<%= TxtEditSort.ClientID %>', card.getAttribute('data-sort'));
            var mode = document.getElementById('<%= DdlEditMode.ClientID %>');
            if (mode) { mode.value = card.getAttribute('data-mode') || 'auto'; }
            var type = document.getElementById('<%= DdlEditType.ClientID %>');
            if (type) { type.value = card.getAttribute('data-type') || ''; }
            var mask = document.getElementById('<%= PanelEditGame.ClientID %>');
            if (mask) { mask.className = 'pa-modal-mask show'; }
            return false;
        }
        function closeGameEdit() {
            var mask = document.getElementById('<%= PanelEditGame.ClientID %>');
            if (mask) { mask.className = 'pa-modal-mask'; }
        }
        // 弹窗内浏览目录：写入隐藏字段后回发，弹窗保持打开
        function paAddGotoDir(dir) {
            var hf = document.getElementById('<%= HfAddDirModal.ClientID %>');
            if (hf) { hf.value = dir || ''; }
            var btn = document.getElementById('<%= BtnAddDirPost.ClientID %>');
            if (btn) { btn.click(); }
            return false;
        }
        function openGameAdd() {
            var mask = document.getElementById('<%= PanelAddGameModal.ClientID %>');
            if (mask) { mask.className = 'pa-modal-mask show'; }
            return false;
        }
        function closeGameAdd() {
            var mask = document.getElementById('<%= PanelAddGameModal.ClientID %>');
            if (mask) { mask.className = 'pa-modal-mask'; }
        }
        (function () {
            var masks = [document.getElementById('<%= PanelEditGame.ClientID %>'),
                         document.getElementById('<%= PanelAddGameModal.ClientID %>')];
            for (var i = 0; i < masks.length; i++) {
                (function (mask) {
                    if (!mask) { return; }
                    mask.onclick = function (e) {
                        if ((e.target || e.srcElement) === mask) { mask.className = 'pa-modal-mask'; }
                    };
                })(masks[i]);
            }
        })();
    </script>
</asp:Content>
