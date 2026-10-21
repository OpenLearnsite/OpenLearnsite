<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" AutoEventWireup="true" CodeFile="qfmanage.aspx.cs" Inherits="Teacher_qfmanage" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
<style>
    .qf-page { padding: 22px; }
    .qf-head { display: flex; align-items: flex-start; justify-content: space-between; gap: 12px; margin-bottom: 18px; }
    .qf-head h1 { margin: 0 0 8px; font-size: 24px; color: #0f172a; }
    .qf-sub { margin: 0; color: #64748b; font-size: 14px; line-height: 1.7; }
    .qf-help { flex: 0 0 auto; white-space: nowrap; background: #C8A200; border-color: #B08E00; color: #fff; }
    .qf-help:hover { background: #B08E00; color: #fff; }
    .qf-card { background: #fff; border: 1px solid #e2e8f0; border-radius: 14px; margin-bottom: 18px; }
    .qf-card-head { display: flex; align-items: center; justify-content: space-between; gap: 12px; padding: 14px 18px; border-bottom: 1px solid #f1f5f9; }
    .qf-card-title { font-size: 15px; font-weight: 700; color: #0f172a; }
    .qf-card-body { padding: 16px 18px; }
    .qf-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(420px, 1fr)); gap: 18px; }
    .qf-field { margin-bottom: 14px; }
    .qf-field > label { display: block; font-size: 13px; font-weight: 600; color: #475569; margin-bottom: 6px; }
    .qf-input { width: 100%; box-sizing: border-box; padding: 8px 11px; border: 1px solid #cbd5e1; border-radius: 8px; font-size: 14px; color: #0f172a; background: #fff; }
    .qf-input:focus { outline: none; border-color: #3b82f6; box-shadow: 0 0 0 3px rgba(59,130,246,0.12); }
    textarea.qf-input { line-height: 1.7; resize: vertical; font-family: Consolas, 'Courier New', monospace; }
    .qf-btn { display: inline-block; padding: 8px 16px; border-radius: 8px; font-size: 14px; font-weight: 600; cursor: pointer; border: 1px solid #dbe3ef; background: #fff; color: #334155; text-decoration: none; }
    .qf-btn:hover { background: #f8fafc; }
    .qf-btn--primary { background: #2563eb; border-color: #2563eb; color: #fff; }
    .qf-btn--primary:hover { background: #1d4ed8; }
    .qf-btn--danger { color: #dc2626; border-color: #fecaca; }
    .qf-btn--danger:hover { background: #fef2f2; }
    .qf-inline { display: flex; align-items: center; gap: 10px; flex-wrap: wrap; }
    .qf-chip { display: inline-block; padding: 3px 10px; border-radius: 999px; background: #eff6ff; color: #1d4ed8; font-size: 12px; font-weight: 700; }
    .qf-chip--off { background: #fef2f2; color: #dc2626; }
    .qf-state { font-size: 13px; color: #64748b; margin-top: 8px; line-height: 1.7; }
    .qf-note { color: #64748b; font-size: 13px; line-height: 1.8; margin: 10px 0 0; }
    .qf-code { background: #0f172a; color: #e2e8f0; border-radius: 8px; padding: 10px 12px; font-family: Consolas, 'Courier New', monospace; font-size: 12px; overflow-x: auto; white-space: pre; margin: 8px 0 0; }
    .qf-msg { padding: 10px 14px; border-radius: 8px; font-size: 13px; font-weight: 600; margin-bottom: 16px; }
    .qf-msg--info { background: #eff6ff; color: #1d4ed8; border: 1px solid #bfdbfe; }
    .qf-msg--error { background: #fef2f2; color: #dc2626; border: 1px solid #fecaca; }
    .qf-table { width: 100%; border-collapse: collapse; }
    .qf-table th, .qf-table td { padding: 10px 12px; border-bottom: 1px solid #eef2f7; font-size: 13px; text-align: left; }
    .qf-table th { background: #f8fafc; color: #334155; font-weight: 700; white-space: nowrap; }
    .qf-table td.nowrap { white-space: nowrap; }
    .qf-table a { color: #2563eb; text-decoration: none; margin-right: 10px; }
    .qf-table a:hover { text-decoration: underline; }
    .qf-empty { padding: 26px; text-align: center; color: #94a3b8; font-size: 13px; }
    .qf-json { display: inline-block; max-width: 460px; max-height: 168px; overflow: auto; vertical-align: top; text-align: left; background: #f8fafc; border: 1px solid #eef2f7; border-radius: 6px; padding: 6px 8px; font-family: Consolas, 'Courier New', monospace; font-size: 12px; line-height: 1.6; color: #0f172a; white-space: pre; }
    .qf-editrow td { background: #f8fafc; }
    .qf-editrow .qf-field { margin-bottom: 10px; }
    .qf-filter { display: inline-flex; align-items: center; gap: 8px; }
    .qf-filter-label { font-size: 13px; color: #475569; }
    .qf-select { padding: 6px 10px; border: 1px solid #cbd5e1; border-radius: 8px; font-size: 13px; color: #0f172a; background: #fff; }
    .qf-term { margin-left: 6px; color: #94a3b8; font-size: 12px; }
    .qf-red { color: #dc2626; }
    .qf-red code { color: inherit; }
</style>

<div class="qf-page">
    <div class="qf-head">
        <div>
            <h1>数据收集表</h1>
            <p class="qf-sub">给 H5 学案建一个收集表，学生提交的数据整包入库；同一学生重复提交为修改，不会新增记录。大屏可用 AI 生成的 HTML 模板展示。</p>
        </div>
        <asp:HyperLink ID="HLHelp" runat="server" NavigateUrl="~/help/qfmanage.html" Target="_blank" CssClass="qf-btn qf-help" Text="使用帮助" ToolTip="打开数据收集表操作说明" />
    </div>

    <asp:Literal ID="LitFeedback" runat="server" />

    <asp:Panel ID="PanelList" runat="server" Visible="false">
        <div class="qf-card">
            <div class="qf-card-head">
                <span class="qf-card-title">收集表列表</span>
                <span class="qf-filter" id="FilterRow" runat="server">
                    <span class="qf-filter-label">年级</span>
                    <asp:DropDownList ID="DDLgrade" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DDLgrade_SelectedIndexChanged" CssClass="qf-select" ToolTip="按学案的年级筛选收集表" />
                    <span class="qf-filter-label">学期</span>
                    <asp:DropDownList ID="DDLterm" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DDLterm_SelectedIndexChanged" CssClass="qf-select" ToolTip="按学案的学期筛选收集表">
                        <asp:ListItem Value="1">第一学期</asp:ListItem>
                        <asp:ListItem Value="2">第二学期</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="BtnNew" runat="server" Text="新建收集表" CssClass="qf-btn qf-btn--primary" OnClick="BtnNew_Click" />
                </span>
            </div>
            <div class="qf-card-body">
                <asp:Literal ID="LitList" runat="server" />
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="PanelEdit" runat="server" Visible="false">
        <div class="qf-grid">
            <div class="qf-card">
                <div class="qf-card-head">
                    <span class="qf-card-title">基本信息</span>
                    <span class="qf-chip">qid：<asp:Literal ID="LitQid" runat="server" /></span>
                </div>
                <div class="qf-card-body">
                    <div class="qf-field">
                        <label>标题</label>
                        <asp:TextBox ID="TBtitle" runat="server" CssClass="qf-input" MaxLength="100" />
                    </div>
                    <div class="qf-field">
                        <label>字段（每行一个，格式：键|显示名；留空则按提交数据自动推断）</label>
                        <asp:TextBox ID="TBschema" runat="server" CssClass="qf-input" TextMode="MultiLine" Rows="6"></asp:TextBox>
                    </div>
                    <div class="qf-field">
                        <asp:CheckBox ID="ChkClosed" runat="server" Text="停止收集（学生提交将被拒绝，已有数据保留）" />
                    </div>
                    <asp:Button ID="BtnSave" runat="server" Text="保存设置" CssClass="qf-btn qf-btn--primary" OnClick="BtnSave_Click" />
                </div>
            </div>

            <div class="qf-card">
                <div class="qf-card-head">
                    <span class="qf-card-title">学生收集页与大屏模板</span>
                </div>
                <div class="qf-card-body">
                    <div class="qf-field">
                        <label>学生收集页（单文件 HTML，CSS/JS/图片需内联，≤2MB）</label>
                        <div class="qf-inline">
                            <asp:FileUpload ID="FUh5" runat="server" />
                            <asp:Button ID="BtnUpH5" runat="server" Text="上传/替换" CssClass="qf-btn" OnClick="BtnUpH5_Click" />
                            <asp:Button ID="BtnDelH5" runat="server" Text="删除" CssClass="qf-btn qf-btn--danger" OnClick="BtnDelH5_Click" />
                        </div>
                        <div class="qf-state"><asp:Literal ID="LitH5State" runat="server" /></div>
                    </div>

                    <div class="qf-field">
                        <label>大屏模板（AI 生成的单页 HTML，≤2MB；可含 &lt;!--QF_DATA--&gt; 标记）</label>
                        <div class="qf-inline">
                            <asp:FileUpload ID="FUtpl" runat="server" />
                            <asp:Button ID="BtnUpTpl" runat="server" Text="上传/替换" CssClass="qf-btn" OnClick="BtnUpTpl_Click" />
                            <asp:Button ID="BtnDelTpl" runat="server" Text="删除" CssClass="qf-btn qf-btn--danger" OnClick="BtnDelTpl_Click" />
                        </div>
                        <div class="qf-state"><asp:Literal ID="LitTplState" runat="server" /></div>
                    </div>

                    <p class="qf-note">
                        学生收集页里贴这一行就能提交和回填，不必写死 id：<br />
                        <span class="qf-code">&lt;script src="<asp:Literal ID="LitClientJs" runat="server" />" data-qf="<asp:Literal ID="LitQidAttr" runat="server" />"&gt;&lt;/script&gt;</span>
                    </p>
                </div>
            </div>
        </div>

        <div class="qf-card">
            <div class="qf-card-head">
                <span class="qf-card-title">接入信息</span>
            </div>
            <div class="qf-card-body">
                <asp:Literal ID="LitAccess" runat="server" />
            </div>
        </div>

        <div class="qf-card">
            <div class="qf-card-head">
                <span class="qf-card-title">最新提交（3 条）</span>
            </div>
            <div class="qf-card-body">
                <asp:Literal ID="LitRecentSubmits" runat="server" />
            </div>
        </div>
    </asp:Panel>
</div>
</asp:Content>