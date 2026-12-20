<%@ Page Title="" Language="C#" MasterPageFile="~/manager/Manage.master" AutoEventWireup="true" CodeFile="login_log.aspx.cs" Inherits="Manager_login_log" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
<style type="text/css">
    .mgr-log-scroll {
        overflow-x: auto;
        border: 1px solid #e2e8f0;
        border-radius: 0.75rem;
    }
    .mgr-log-table {
        width: 100%;
        border-collapse: collapse;
        font-size: 13px;
        white-space: nowrap;
    }
    .mgr-log-table th {
        text-align: left;
        padding: 10px 12px;
        background: #f1f5f9;
        color: #475569;
        font-weight: 700;
        border-bottom: 1px solid #e2e8f0;
    }
    .mgr-log-table td {
        padding: 10px 12px;
        color: #1e293b;
        border-bottom: 1px solid #eef2f7;
        vertical-align: middle;
    }
    .mgr-log-table tbody tr:last-child td { border-bottom: 0; }
    .mgr-log-table tbody tr:hover td { background: #f8fbff; }
    .mgr-log-row--current td { background: #eff6ff; }
    .mgr-log-current-tag {
        margin-left: 6px;
        font-size: 12px;
        font-weight: 700;
        color: #1d4ed8;
    }
    .mgr-log-current-tag:empty { display: none; }
    .mgr-log-result {
        display: inline-flex;
        align-items: center;
        padding: 2px 8px;
        border-radius: 999px;
        font-size: 12px;
        font-weight: 700;
    }
    .mgr-log-result--success { background: #dcfce7; color: #15803d; }
    .mgr-log-result--fail { background: #fee2e2; color: #b91c1c; }
    .mgr-log-fail {
        display: block;
        margin-top: 4px;
        font-size: 12px;
        color: #b91c1c;
        white-space: normal;
    }
    .mgr-log-fail:empty { display: none; }
    .mgr-log-device { white-space: normal; min-width: 160px; }
    .mgr-log-empty {
        padding: 26px 12px;
        text-align: center;
        color: #64748b;
        font-size: 14px;
    }
    .mgr-log-pager {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 12px;
        flex-wrap: wrap;
        margin-top: 16px;
        font-size: 13px;
        color: #475569;
    }
    .mgr-log-pager__links {
        display: flex;
        align-items: center;
        gap: 6px;
        flex-wrap: wrap;
    }
    .mgr-log-page-link,
    .mgr-log-page-current {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        min-width: 32px;
        height: 32px;
        padding: 0 10px;
        border-radius: 6px;
        border: 1px solid #cbd5e1;
        background: #fff;
        color: #334155;
        text-decoration: none;
        font-weight: 600;
    }
    .mgr-log-page-link:hover {
        border-color: #2563eb;
        color: #1d4ed8;
        background: #eff6ff;
    }
    .mgr-log-page-current {
        background: #2563eb;
        border-color: #2563eb;
        color: #fff;
    }
</style>

<div class="mgr-page">
    <div class="mgr-shell">
        <div class="mgr-hero">
            <div class="mgr-hero__eyebrow">Account Login Log</div>
            <h1 class="mgr-hero__title">登录日志</h1>
            <p class="mgr-hero__subtitle">仅显示当前管理员账号的登录记录，按登录时间倒序排列，可查看登录 IP、设备与退出时长。</p>
        </div>

        <div class="mgr-card">
            <div class="mgr-card__head">
                <h2 class="mgr-card__title">我的登录日志</h2>
                <p class="mgr-card__desc">只读展示当前管理员账号的登录记录，不包含其他教师账号；不保存密码与登录令牌。</p>
            </div>
            <div class="mgr-card__body">
                <asp:Panel ID="PnlNoLogs" runat="server" Visible="false">
                    <div class="mgr-log-empty"><asp:Label ID="LblNoLogs" runat="server" Text="暂无登录日志"></asp:Label></div>
                </asp:Panel>
                <asp:Panel ID="PnlLogTable" runat="server" Visible="false">
                    <div class="mgr-log-scroll">
                        <asp:Repeater ID="RptLoginLogs" runat="server">
                            <HeaderTemplate>
                                <table class="mgr-log-table">
                                    <thead>
                                        <tr>
                                            <th>日期</th>
                                            <th>时间</th>
                                            <th>IP 地址</th>
                                            <th>登录结果</th>
                                            <th>设备/浏览器</th>
                                            <th>退出时间</th>
                                            <th>时长</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr class='<%# Eval("RowCssClass") %>'>
                                    <td><%#: Eval("LoginDateText") %><span class="mgr-log-current-tag"><%#: Eval("CurrentTag") %></span></td>
                                    <td><%#: Eval("LoginTimeText") %></td>
                                    <td><%#: Eval("LoginIpText") %></td>
                                    <td>
                                        <span class='<%# Eval("ResultCssClass") %>'><%#: Eval("ResultText") %></span>
                                        <span class="mgr-log-fail"><%#: Eval("FailReasonText") %></span>
                                    </td>
                                    <td class="mgr-log-device"><%#: Eval("DeviceInfo") %></td>
                                    <td><%#: Eval("LogoutTimeText") %></td>
                                    <td><%#: Eval("DurationText") %></td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                    </tbody>
                                </table>
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>
                    <div class="mgr-log-pager">
                        <span>共 <strong><asp:Label ID="LblTotal" runat="server"></asp:Label></strong> 条，第 <strong><asp:Label ID="LblPageInfo" runat="server"></asp:Label></strong> 页</span>
                        <div class="mgr-log-pager__links"><asp:Literal ID="LtlPager" runat="server"></asp:Literal></div>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>
</div>
</asp:Content>
