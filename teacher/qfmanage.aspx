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
    .qf-red { color: #dc2626; }
    .qf-red code { color: inherit; }
    /* 班级筛选条（v39） */
    .qf-fbar { display: flex; align-items: center; gap: 10px; flex-wrap: wrap; margin: 0 0 12px; }
    .qf-fbar .lbl { font-size: 13px; font-weight: 600; color: #475569; }
    .qf-fsel { padding: 6px 10px; border: 1px solid #cbd5e1; border-radius: 8px; font-size: 13px; color: #0f172a; background: #fff; min-width: 200px; }
    .qf-fsel:focus { outline: none; border-color: #3b82f6; box-shadow: 0 0 0 3px rgba(59,130,246,0.12); }
    .qf-fhint { font-size: 12.5px; color: #64748b; }
    /* 横向滚动：字段多时整表可横向滚，不撑破卡片（v39） */
    .qf-scroll { overflow-x: auto; -webkit-overflow-scrolling: touch; }
    .qf-scroll > .qf-table { width: auto; min-width: 100%; }
    .qf-scroll .qf-table td { max-width: 380px; word-break: break-word; }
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
                <asp:Button ID="BtnNew" runat="server" Text="新建收集表" CssClass="qf-btn qf-btn--primary" OnClick="BtnNew_Click" />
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
                    <div class="qf-field">
                        <asp:CheckBox ID="ChkAsWork" runat="server" Text="计入课堂评价（本表算作本学案的一件作品）" />
                        <div class="qf-inline" style="margin-top:8px;">
                            <span style="font-size:13px;color:#475569;">标准满分</span>
                            <asp:TextBox ID="TBfull" runat="server" CssClass="qf-input" style="width:110px;" MaxLength="6" />
                            <span style="font-size:13px;color:#94a3b8;">分</span>
                            <asp:Literal ID="LitFullHint" runat="server" />
                        </div>
                        <div class="qf-state">
                            勾选后，本表按「一件作品」进入课堂评价：学生在这张表上的得分 ÷ 满分 = 这一件的得分率，
                            再与其它作品一起取平均。<b>没填的学生该件记 0 分</b>，所以请确认全班都填过之后再勾。<br />
                            满分填本表的卷面总分；留空或填 0 = 本表不参与计分（即使勾了上面这项）。<br />
                            支架提交的数据里只有得分、没有满分，所以满分只能在这里手工填一次，之后学生再提交会自动沿用。
                        </div>
                    </div>
                    <div class="qf-field">
                        <asp:CheckBox ID="ChkCollab" runat="server" Text="小组协作（同组学生共同编辑学生收集页中的填空框，全组共享一份提交）" onclick="toggleQfAllowEdit();" />
                        <div class="qf-state">
                            开启后，同一小组的学生打开学生收集页会进入同一个协作房间：可同时填写不同填空框，同一填空框同一时间由一名同学填写（失焦/超时自动释放），
                            草稿实时同步并在刷新后恢复；任意成员提交即作为全组共同提交，老师批阅一次全组同步。<br />
                            仅支持原生表单控件（input / textarea / select / contenteditable），未分组学生自动按个人模式填写。
                        </div>
                    </div>
                    <asp:Panel ID="PnlAllowEdit" runat="server" CssClass="qf-field">
                        <asp:CheckBox ID="ChkAllowEdit" runat="server" Text="允许他人编辑（勾选小组协作后生效）" />
                        <div class="qf-state">
                            勾选「小组协作」后才会出现本开关：<br />
                            · 不勾选：同组其他同学不能修改或删除自己先添加的内容，只能修改/删除自己添加的内容；<br />
                            · 勾选：允许同组其他同学修改或删除任意成员添加的内容；<br />
                            · 未勾选「小组协作」时本开关隐藏且效果无效（按个人模式填写）；<br />
                            · 仅针对页面中动态添加的字段/条目；模板原有固定填空框仍按字段暂时占用规则由同组共同填写。
                        </div>
                    </asp:Panel>
                    <div class="qf-field">
                        <label>学案</label>
                        <div class="qf-inline">
                            <asp:DropDownList ID="DDLcourse" runat="server" CssClass="qf-input" style="width:auto;min-width:220px;max-width:100%;" />
                            <asp:CheckBox ID="ChkInMenu" runat="server" Text="添加到学案的「导航栏目」" />
                        </div>
                        <div class="qf-state">
                            勾选后，该学案的导航栏目会出现本收集表的入口：教师端点击进入学生收集页，学生端导航也会出现（新窗口打开）。
                            取消勾选则从导航栏目移除（收集表本身和数据不受影响）。
                        </div>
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
                        <label>学生收集页（单文件 HTML，CSS/JS/图片需内联，≤10MB）</label>
                        <div class="qf-inline">
                            <asp:FileUpload ID="FUh5" runat="server" />
                            <asp:Button ID="BtnUpH5" runat="server" Text="上传/替换" CssClass="qf-btn" OnClick="BtnUpH5_Click" />
                            <asp:Button ID="BtnDelH5" runat="server" Text="删除" CssClass="qf-btn qf-btn--danger" OnClick="BtnDelH5_Click" />
                        </div>
                        <div class="qf-state"><asp:Literal ID="LitH5State" runat="server" /></div>
                    </div>

                    <p class="qf-note"><span class="qf-red">学生收集页生成提示词如下（同时上传交互式网页）：创建完页面后，不要写死提交地址：引入 <code>&lt;script src="/js/qf-client.js"&gt;&lt;/script&gt;</code>，提交调用 <code>QF.post(表单数据对象)</code>，打开时 <code>QF.load(function(e,r){ 用 r &amp;&amp; r.mine &amp;&amp; r.mine.data 回填表单 })</code>，学生信息用 <code>window.QF_ME</code>（含 sname/snum/grade/cls/group，不要让学生自己填姓名学号）。如开启「小组协作」，填空框请使用原生 <code>input/textarea/select/contenteditable</code> 并保留稳定的 <code>name</code> 或 <code>id</code>（也可加 <code>data-qf-field</code>），不要用 canvas 自绘输入框；协作同步会自动注入，无需在模板里额外写协作代码。</span></p>

                    <div class="qf-field">
                        <label>大屏模板（AI 生成的单页 HTML，≤10MB；可含 &lt;!--QF_DATA--&gt; 标记）</label>
                        <div class="qf-inline">
                            <asp:FileUpload ID="FUtpl" runat="server" />
                            <asp:Button ID="BtnUpTpl" runat="server" Text="上传/替换" CssClass="qf-btn" OnClick="BtnUpTpl_Click" />
                            <asp:Button ID="BtnDelTpl" runat="server" Text="删除" CssClass="qf-btn qf-btn--danger" OnClick="BtnDelTpl_Click" />
                        </div>
                        <div class="qf-state"><asp:Literal ID="LitTplState" runat="server" /></div>
                    </div>

                    <p class="qf-note"><span class="qf-red">大屏模板页面生成提示词如下（同时上传交互式网页）：单独做一个数据看板，大屏模板里读 <code>window.QF_DATA</code>：<code>{ qid, title, cid, publish, count, fields:[{key,label}], rows:[{snum,sname,grade,cls,group,time,data}] }</code>。模板可放 <code>&lt;!--QF_DATA--&gt;</code> 标记指定注入位置，不放就插到 <code>&lt;/head&gt;</code> 前。</span></p>

                    <p class="qf-note">
                        学生收集页里贴这一行就能提交和回填，不必写死 id：<br />
                        <span class="qf-code">&lt;script src="<asp:Literal ID="LitClientJs" runat="server" />" data-qf="<asp:Literal ID="LitQidAttr" runat="server" />"&gt;&lt;/script&gt;</span>
                    </p>
                </div>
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

        <div class="qf-card">
            <div class="qf-card-head">
                <span class="qf-card-title">接入信息</span>
            </div>
            <div class="qf-card-body">
                <asp:Literal ID="LitAccess" runat="server" />
            </div>
        </div>
    </asp:Panel>
</div>
<script type="text/javascript">
    function toggleQfAllowEdit() {
        var chkCollab = document.getElementById('<%= ChkCollab.ClientID %>');
        var pnl = document.getElementById('<%= PnlAllowEdit.ClientID %>');
        if (chkCollab && pnl) {
            pnl.style.display = chkCollab.checked ? '' : 'none';
        }
    }
</script>
</asp:Content>
