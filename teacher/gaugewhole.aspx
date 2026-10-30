<%@ Page Title="整课评价配置" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher"
    AutoEventWireup="true" CodeFile="gaugewhole.aspx.cs" Inherits="Teacher_gaugewhole" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">

<style type="text/css">
    /* 整课评价配置页。配色与 gaugeterm.aspx / gauge-panel.css 同一套浅色蓝。 */
    .gwz-wrap { padding: 0 4px 40px; }
    .gwz-hero {
        background: linear-gradient(135deg, #1d4ed8 0%, #2563eb 55%, #38bdf8 100%);
        color: #fff; border-radius: 14px; padding: 18px 22px; margin-bottom: 14px;
    }
    .gwz-hero-eye { font-size: 11px; font-weight: 700; letter-spacing: .08em; text-transform: uppercase; opacity: .78; }
    .gwz-hero-title { font-size: 22px; font-weight: 800; margin: 2px 0 4px; }
    .gwz-hero-sub { font-size: 13px; opacity: .93; line-height: 1.75; }
    .gwz-card { background: #fff; border: 1px solid #e2e8f0; border-radius: 12px; padding: 14px 16px; margin-bottom: 14px; }
    .gwz-card-title { font-size: 14px; font-weight: 800; color: #1e293b; margin-bottom: 4px; }
    .gwz-card-sub { font-size: 12px; color: #64748b; line-height: 1.8; margin-bottom: 10px; }
    .gwz-switch { display: flex; align-items: center; gap: 10px; padding: 8px 0; border-bottom: 1px dashed #e2e8f0; margin-bottom: 10px; }
    .gwz-switch label { font-size: 13px; font-weight: 700; color: #334155; display: inline-flex; align-items: center; gap: 6px; cursor: pointer; }
    .gwz-row { display: flex; flex-wrap: wrap; gap: 8px; align-items: center; margin-bottom: 10px; }
    .gwz-lbl { font-size: 12px; font-weight: 700; color: #475569; min-width: 76px; }
    .gwz-sel { padding: 5px 8px; border: 1.5px solid #cbd5e1; border-radius: 8px; font-size: 13px; color: #1e293b; background: #fff; max-width: 340px; }
    .gwz-ta {
        width: 100%; box-sizing: border-box; min-height: 128px; padding: 9px 11px; font-size: 13px;
        line-height: 1.75; color: #1e293b; border: 1.5px solid #cbd5e1; border-radius: 9px;
        resize: vertical; font-family: inherit;
    }
    .gwz-ta:focus { outline: none; border-color: #93c5fd; box-shadow: 0 0 0 3px #eff6ff; }
    .gwz-hint { font-size: 11.5px; color: #94a3b8; margin-top: 5px; line-height: 1.7; }
    .gwz-btn {
        height: 34px; padding: 0 18px; border: none; border-radius: 9px; cursor: pointer;
        font-size: 13px; font-weight: 700; background: #2563eb; color: #fff;
    }
    .gwz-btn:hover { background: #1d4ed8; }
    .gwz-btn.ghost { background: #f1f5f9; color: #334155; }
    .gwz-btn.ghost:hover { background: #e2e8f0; }
    .gwz-btn.danger { background: #fee2e2; color: #b91c1c; }
    .gwz-btn.danger:hover { background: #fecaca; }
    .gwz-msg { font-size: 12.5px; font-weight: 700; margin-top: 10px; line-height: 1.7; }
    .gwz-msg.is-ok { color: #16a34a; }
    .gwz-msg.is-err { color: #b91c1c; }
    .gwz-msg.is-warn { color: #b45309; }
    .gwz-links { display: flex; flex-wrap: wrap; gap: 10px; margin-top: 6px; }
    .gwz-link {
        display: inline-flex; align-items: center; gap: 6px; padding: 7px 13px; border-radius: 9px;
        font-size: 13px; font-weight: 700; color: #1d4ed8; background: #eff6ff;
        border: 1px solid #bfdbfe; text-decoration: none;
    }
    .gwz-link:hover { background: #dbeafe; }
    .gwz-empty { padding: 30px 20px; text-align: center; color: #64748b; font-size: 13.5px; line-height: 1.9;
        background: #f8fafc; border: 1px dashed #dbe6f5; border-radius: 12px; }
    .gwz-empty b { color: #334155; }
    .gwz-note { font-size: 12px; color: #64748b; line-height: 1.9; }
    .gwz-note b { color: #334155; }
    /* ── 条目行编辑器（v22） ── */
    .gwz-list { border: 1px solid #e2e8f0; border-radius: 11px; overflow: hidden; }
    .gwz-item { display: flex; align-items: center; gap: 8px; padding: 6px 10px;
        border-bottom: 1px solid #f1f5f9; }
    .gwz-item:last-child { border-bottom: 0; }
    .gwz-no { width: 20px; font-size: 11.5px; color: #cbd5e1; font-weight: 700;
        text-align: center; flex-shrink: 0; }
    .gwz-msel { border: 1px solid #cbd5e1; border-radius: 8px; padding: 5px 7px;
        font-size: 12.5px; font-family: inherit; color: #1e293b; background: #fff;
        min-width: 152px; flex-shrink: 0; }
    .gwz-msel.no-dim { color: #b45309; background: #fffbeb; border-color: #fde68a; }
    .gwz-min { flex: 1; border: 1px solid #e2e8f0; border-radius: 8px; padding: 5px 9px;
        font-size: 13px; font-family: inherit; color: #1e293b; }
    .gwz-min:focus { outline: none; border-color: #93c5fd; box-shadow: 0 0 0 3px #eff6ff; }
    /* 行删除按钮 + 选用量规按钮（v23） */
    .gwz-del { flex-shrink: 0; width: 26px; height: 26px; line-height: 24px; text-align: center;
        border: 1px solid #e2e8f0; border-radius: 8px; background: #fff; color: #94a3b8;
        font-size: 15px; text-decoration: none; }
    .gwz-del:hover { border-color: #fecaca; background: #fef2f2; color: #dc2626; }
    .gwz-pick { display: inline-block; margin-left: 8px; padding: 2px 10px; border-radius: 999px;
        background: #eef2ff; border: 1px solid #c7d2fe; color: #4338ca; font-size: 11.5px;
        font-weight: 700; text-decoration: none; }
    .gwz-pick:hover { background: #e0e7ff; }
    .gwz-pv-note { font-size: 11.5px; color: #64748b; line-height: 1.7; margin-bottom: 6px; }
    /* 量规模板预览 */
    .gwz-pv { border: 1px solid #e2e8f0; border-radius: 11px; background: #f8fafc;
        padding: 10px 12px; margin-bottom: 10px; }
    .gwz-pv-head { font-size: 12px; font-weight: 800; color: #475569; margin-bottom: 7px; }
    .gwz-pv-row { display: flex; align-items: flex-start; gap: 8px; padding: 4px 0; }
    .gwz-pv-dim { font-size: 11.5px; font-weight: 700; border-radius: 20px;
        padding: 1px 9px; white-space: nowrap; flex-shrink: 0; }
    .gwz-pv-dim.ok { background: #eef2ff; color: #4338ca; }
    .gwz-pv-dim.no { background: #fef3c7; color: #b45309; }
    .gwz-pv-text { font-size: 12.5px; color: #334155; line-height: 1.7; }
    .gwz-pv-foot { font-size: 11.5px; color: #92400e; background: #fffbeb;
        border: 1px solid #fde68a; border-radius: 8px; padding: 6px 10px;
        margin-top: 8px; line-height: 1.7; }
    .gwz-pv-foot b { color: #78350f; }
</style>

<div class="gwz-wrap">
    <div class="gwz-hero">
        <div class="gwz-hero-eye">Whole Course Gauge</div>
        <div class="gwz-hero-title">整课评价配置</div>
        <div class="gwz-hero-sub">
            整课评价是学案导航里一条独立的栏目（<b>Ltype = 41</b>），学生在同一页完成
            <b>自评 + 组内互评</b>。它和环节评价是两条互不干扰的记录 ——
            环节评价绑环节的 Lid，整课评价绑这条整课 Lid，可以同时用。
        </div>
    </div>

    <asp:Literal ID="LitCourse" runat="server" />

    <asp:Panel ID="PnlCreate" runat="server" Visible="false">
        <div class="gwz-card">
            <div class="gwz-card-title">还没有整课评价</div>
            <div class="gwz-card-sub">
                点下面的按钮会做两件事：① 在学案导航里加一条「本课评价」栏目；② 建立它的评价配置，
                并预填一份默认条目（自评 6 条 + 组内互评 3 条），你可以随意改。
            </div>
            <asp:Button ID="BtnCreate" runat="server" Text="创建本课评价" CssClass="gwz-btn" OnClick="BtnCreate_Click" />
            <asp:Literal ID="LitCreateMsg" runat="server" />
        </div>
    </asp:Panel>

    <asp:Panel ID="PnlConfig" runat="server" Visible="false">

        <div class="gwz-card">
            <div class="gwz-card-title">① 我的自评（学生自评）</div>
            <div class="gwz-switch">
                <asp:CheckBox ID="CbSelf" runat="server" Text="开启学生自评" />
            </div>
            <div class="gwz-row">
                <span class="gwz-lbl">用量规模板</span>
                <asp:DropDownList ID="DDLSelfGid" runat="server" CssClass="gwz-sel"
                    AutoPostBack="true" OnSelectedIndexChanged="DDLGid_Changed" />
            </div>
            <asp:Panel ID="PnlSelfPv" runat="server" CssClass="gwz-pv" Visible="false">
                <div class="gwz-pv-head">
                    <asp:Literal ID="LitSelfPvHead" runat="server" />
                    <asp:LinkButton ID="LnkPickSelf" runat="server" CssClass="gwz-pick" Text="选用该条量规"
                        CausesValidation="false" OnClick="PickGauge_Click"
                        ToolTip="把这个量规里的全部条目复制到下面的自定义条目，并把「用量规模板」重置为「不用模板」" />
                </div>
                <asp:Literal ID="LitSelfPvRows" runat="server" />
                <asp:Literal ID="LitSelfPvFoot" runat="server" />
            </asp:Panel>
            <div class="gwz-row" style="display:block;">
                <div class="gwz-lbl" style="margin-bottom:5px;">自定义条目（左边选素养维度，右边写内容）</div>
                <div class="gwz-list">
                    <asp:Repeater ID="RepSelf" runat="server" OnItemDataBound="RepItem_ItemDataBound">
                        <ItemTemplate>
                            <div class="gwz-item">
                                <asp:Label ID="LblNo" runat="server" CssClass="gwz-no"></asp:Label>
                                <asp:DropDownList ID="DDLDim" runat="server" CssClass="gwz-msel"></asp:DropDownList>
                                <asp:TextBox ID="TxtItem" runat="server" CssClass="gwz-min" MaxLength="200"></asp:TextBox>
                                <asp:LinkButton ID="LnkDel" runat="server" CssClass="gwz-del" Text="×"
                                    CausesValidation="false" CommandName="delSelf" ToolTip="删除这一行"
                                    OnCommand="RepItem_Del" />
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <div style="margin-top:8px;">
                    <asp:Button ID="BtnAddSelf" runat="server" Text="+ 加一行" CssClass="gwz-btn ghost" OnClick="BtnAddSelf_Click" />
                    <asp:Literal ID="LitSelfPickMsg" runat="server" />
                </div>
                <div class="gwz-hint">
                    空行自动忽略；点行尾的 <b>×</b> 可以删掉一整行。
                    维度写在条目最前面（保存后形如 <b>【计算思维】我能说清…</b>），学生端看不到方括号。
                    改完记得点下面的「保存配置」。
                </div>
            </div>
        </div>

        <div class="gwz-card">
            <div class="gwz-card-title">② 组内互评</div>
            <div class="gwz-card-sub">
                学生给<b>同组其他同学</b>逐个打分（每人一组条目 + 一条必填建议）。学生未分组时这一块自动不显示。
            </div>
            <div class="gwz-switch">
                <asp:CheckBox ID="CbPeer" runat="server" Text="开启组内互评" />
            </div>
            <div class="gwz-row">
                <span class="gwz-lbl">用量规模板</span>
                <asp:DropDownList ID="DDLPeerGid" runat="server" CssClass="gwz-sel"
                    AutoPostBack="true" OnSelectedIndexChanged="DDLGid_Changed" />
            </div>
            <asp:Panel ID="PnlPeerPv" runat="server" CssClass="gwz-pv" Visible="false">
                <div class="gwz-pv-head">
                    <asp:Literal ID="LitPeerPvHead" runat="server" />
                    <asp:LinkButton ID="LnkPickPeer" runat="server" CssClass="gwz-pick" Text="选用该条量规"
                        CausesValidation="false" OnClick="PickGauge_Click"
                        ToolTip="把这个量规里的全部条目复制到下面的自定义条目，并把「用量规模板」重置为「不用模板」" />
                </div>
                <asp:Literal ID="LitPeerPvRows" runat="server" />
                <asp:Literal ID="LitPeerPvFoot" runat="server" />
            </asp:Panel>
            <div class="gwz-row" style="display:block;">
                <div class="gwz-lbl" style="margin-bottom:5px;">自定义条目（左边选素养维度，右边写内容）</div>
                <div class="gwz-list">
                    <asp:Repeater ID="RepPeer" runat="server" OnItemDataBound="RepItem_ItemDataBound">
                        <ItemTemplate>
                            <div class="gwz-item">
                                <asp:Label ID="LblNo" runat="server" CssClass="gwz-no"></asp:Label>
                                <asp:DropDownList ID="DDLDim" runat="server" CssClass="gwz-msel"></asp:DropDownList>
                                <asp:TextBox ID="TxtItem" runat="server" CssClass="gwz-min" MaxLength="200"></asp:TextBox>
                                <asp:LinkButton ID="LnkDel" runat="server" CssClass="gwz-del" Text="×"
                                    CausesValidation="false" CommandName="delPeer" ToolTip="删除这一行"
                                    OnCommand="RepItem_Del" />
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <div style="margin-top:8px;">
                    <asp:Button ID="BtnAddPeer" runat="server" Text="+ 加一行" CssClass="gwz-btn ghost" OnClick="BtnAddPeer_Click" />
                    <asp:Literal ID="LitPeerPickMsg" runat="server" />
                </div>
                <div class="gwz-hint">
                    空行自动忽略；点行尾的 <b>×</b> 可以删掉一整行。
                    全部留空时沿用自评条目（与汇总侧的折算满分口径一致）。
                </div>
            </div>
        </div>

        <div class="gwz-card">
            <div class="gwz-row">
                <asp:Button ID="BtnSave" runat="server" Text="保存配置" CssClass="gwz-btn" OnClick="BtnSave_Click" />
                <asp:Button ID="BtnDel" runat="server" Text="删除整课评价" CssClass="gwz-btn danger"
                    OnClick="BtnDel_Click" OnClientClick="return confirm('删除后这一条整课评价、它的评价配置以及学生已提交的评价记录都会被清除，不可恢复。确定继续吗？');" />
                <asp:Button ID="BtnBack" runat="server" Text="返回学案" CssClass="gwz-btn ghost" OnClick="BtnBack_Click" />
            </div>
            <asp:Literal ID="LitMsg" runat="server" />
        </div>

        <div class="gwz-card">
            <div class="gwz-card-title">入口与查看</div>
            <div class="gwz-links">
                <asp:HyperLink ID="HlStudent" runat="server" CssClass="gwz-link" Target="_blank">学生填写页（新窗口打开）</asp:HyperLink>
                <asp:HyperLink ID="HlSum" runat="server" CssClass="gwz-link" Target="_blank">本学案评价汇总</asp:HyperLink>
                <asp:HyperLink ID="HlShow" runat="server" CssClass="gwz-link" Target="_blank">学生自评查看</asp:HyperLink>
            </div>
        </div>

        <div class="gwz-card">
            <div class="gwz-card-title">口径说明</div>
            <div class="gwz-note">
                <b>1.</b> 学生提交后写入 <code>GaugeFeedback</code>：自评 <code>Frole=0</code>（Fnum = Fsid = 本人）；
                组内互评 <code>Frole=1</code>（Fnum = 被评组员，Fsid = 评价人）。两者 <code>Fwid</code> 都写 0 ——
                作品互评才是 Fwid &gt; 0，汇总侧靠这个区分。<br />
                <b>2.</b> 每条建议以 <code>N:…</code> 片段拼在 <code>Fselect</code> 尾部，不影响档位解析与计分。<br />
                <b>3.</b> 学生的重交按 (Flid, Frole, Fnum, Fsid) 先删后插，重复提交不会累计。<br />
                <b>4.</b> 关闭某个开关只是不在学生端开放，不会删掉已有数据；要连带清数据请用「删除整课评价」。
            </div>
        </div>
    </asp:Panel>
</div>

</asp:Content>
