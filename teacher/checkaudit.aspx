<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="checkaudit.aspx.cs" Inherits="Teacher_CheckAudit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">

<style>
    .ck-page { padding: 20px; }
    .ck-hero {
        border-radius: 20px; padding: 22px 26px; margin-bottom: 14px; color: #eff6ff;
        background: linear-gradient(135deg,#0f172a 0%,#1e3a8a 54%,#0e7490 100%);
        box-shadow: 0 18px 40px rgba(15,23,42,.16);
    }
    .ck-hero h1 { margin: 0; font-size: 25px; font-weight: 800; }
    .ck-hero p { margin: 7px 0 0; font-size: 12.5px; line-height: 1.75; color: rgba(239,246,255,.9); }

    .ck-tabs { display: inline-flex; gap: 4px; background: #e2e8f0; padding: 4px; border-radius: 11px; }
    .ck-tabs button { border: none; background: transparent; padding: 8px 16px; border-radius: 8px; font-size: 13px; font-weight: 700; color: #475569; cursor: pointer; }
    .ck-tabs button.on { background: #fff; color: #0f172a; box-shadow: 0 1px 3px rgba(15,23,42,.10); }

    .ck-card { background: #fff; border: 1px solid #e2e8f0; border-radius: 18px; box-shadow: 0 12px 28px rgba(15,23,42,.05); margin-bottom: 13px; overflow: hidden; }
    .ck-card-head { padding: 16px 20px 0; display: flex; align-items: flex-end; justify-content: space-between; gap: 12px; flex-wrap: wrap; }
    .ck-card-head h2 { margin: 0; font-size: 16.5px; font-weight: 800; color: #0f172a; }
    .ck-card-head p { margin: 4px 0 0; font-size: 12px; color: #64748b; }
    .ck-card-body { padding: 14px 20px 18px; }

    .ck-filters { display: flex; gap: 9px; flex-wrap: wrap; align-items: center; }
    .ck-filters span.lab { font-size: 11.5px; color: #64748b; font-weight: 700; }
    .ck-filters select, .ck-filters input { height: 36px; border: 1px solid #cbd5e1; border-radius: 9px; padding: 0 10px; font-size: 12.5px; background: #fff; font-weight: 600; }
    .ck-btn { border: none; border-radius: 9px; padding: 9px 14px; font-size: 12.5px; font-weight: 800; cursor: pointer; }
    .ck-btn.primary { background: #2563eb; color: #fff; }
    .ck-btn.green { background: #16a34a; color: #fff; }
    .ck-btn.ghost { background: #fff; color: #475569; border: 1px solid #cbd5e1; }
    .ck-btn.sm { padding: 5px 8px; font-size: 11px; }

    .ck-stats { display: grid; grid-template-columns: repeat(6,1fr); gap: 8px; margin: 12px 0; }
    @media (max-width: 1100px) { .ck-stats { grid-template-columns: repeat(3,1fr); } }
    .ck-stats .s { background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 11px; padding: 8px 10px; }
    .ck-stats .k { font-size: 10.5px; color: #64748b; font-weight: 700; }
    .ck-stats .v { font-size: 17px; font-weight: 800; margin-top: 1px; }

    .ck-tbl-wrap { border: 1px solid #e2e8f0; border-radius: 13px; overflow: auto; }
    table.ck { width: 100%; min-width: 1080px; border-collapse: separate; border-spacing: 0; }
    table.ck th { position: sticky; top: 0; z-index: 2; background: #f1f5f9; color: #334155; font-size: 11px; font-weight: 800; padding: 9px 8px; border-bottom: 1px solid #e2e8f0; text-align: center; white-space: nowrap; }
    table.ck td { padding: 9px 8px; border-bottom: 1px solid #eef2f7; font-size: 12.5px; text-align: center; vertical-align: middle; }
    table.ck tr.miss td { background: #fff5f5; }
    .ck-snum { font-family: Consolas, monospace; font-size: 11.5px; color: #475569; }
    .ck-nm { font-weight: 700; font-size: 12.5px; }
    .ck-pc { font-family: Consolas, monospace; font-weight: 800; font-size: 12px; }
    .ck-prev { font-size: 12px; color: #b91c1c; font-weight: 700; }
    .ck-prev i { display: block; color: #94a3b8; font-weight: 600; font-size: 10.5px; font-style: normal; }

    .tag { display: inline-block; padding: 1.5px 6px; border-radius: 6px; font-size: 10px; font-weight: 800; margin: 1px 2px 1px 0; white-space: nowrap; }
    .tag.red { background: #fee2e2; color: #b91c1c; }
    .tag.amber { background: #fef3c7; color: #b45309; }
    .tag.blue { background: #dbeafe; color: #1d4ed8; }
    .tag.gray { background: #e2e8f0; color: #475569; }
    .tag.green { background: #dcfce7; color: #15803d; }

    .st { display: inline-flex; align-items: center; gap: 4px; padding: 3px 8px; border-radius: 999px; font-size: 10.5px; font-weight: 800; white-space: nowrap; }
    .st.wait { background: #fff7ed; color: #c2410c; }
    .st.auto { background: #dcfce7; color: #15803d; }
    .st.ok { background: #dbeafe; color: #1d4ed8; }
    .st.rej { background: #fee2e2; color: #b91c1c; }

    /* 审核面板 */
    .au { margin-top: 13px; border: 1px solid #bfdbfe; border-radius: 14px; background: #f8fbff; padding: 14px 16px; }
    .au-head { display: flex; align-items: flex-start; justify-content: space-between; gap: 12px; flex-wrap: wrap; margin-bottom: 10px; }
    .au-title { font-size: 13.5px; font-weight: 800; color: #0f172a; }
    .au-sub { font-size: 11.5px; color: #64748b; margin-top: 3px; }
    .au-sub b { color: #b91c1c; }
    table.au-tbl { width: 100%; border-collapse: separate; border-spacing: 0; background: #fff; border: 1px solid #e2e8f0; border-radius: 11px; overflow: hidden; }
    table.au-tbl th { background: #f1f5f9; color: #334155; font-size: 10.5px; font-weight: 800; padding: 7px 8px; border-bottom: 1px solid #e2e8f0; text-align: center; }
    table.au-tbl td { padding: 7px 8px; border-bottom: 1px solid #f1f5f9; font-size: 12px; text-align: center; }
    table.au-tbl td.item { text-align: left; font-weight: 600; }
    table.au-tbl tr:last-child td { border-bottom: none; }
    .mk { display: inline-flex; width: 18px; height: 18px; border-radius: 5px; align-items: center; justify-content: center; font-size: 11px; font-weight: 900; }
    .mk.y { background: #dcfce7; color: #15803d; }
    .mk.n { background: #f1f5f9; color: #94a3b8; }
    .vd { font-size: 10.5px; font-weight: 800; }
    .vd.same { color: #15803d; }
    .vd.diff { color: #c2410c; }
    .ckb { width: 18px; height: 18px; accent-color: #16a34a; cursor: pointer; }
    .au-foot { display: flex; align-items: center; justify-content: space-between; gap: 12px; flex-wrap: wrap; margin-top: 11px; }
    .au-sum { font-size: 12px; color: #475569; }
    .au-sum b { color: #b91c1c; font-size: 14px; }
    .au-btns { display: flex; gap: 8px; flex-wrap: wrap; }

    .ck-pager { margin-top: 12px; display: flex; gap: 8px; align-items: center; font-size: 12px; color: #64748b; }
</style>

<div class="ck-page">

    <div class="ck-hero">
        <h1>课前检查 · 审核台</h1>
        <p>本节提交：同时看「提交人」和「上节课使用者」；组长课后检查与学生课前检查两列并排，一致的自动通过，差异的逐项裁定。</p>
    </div>

    <div style="display:flex;align-items:center;justify-content:space-between;gap:12px;flex-wrap:wrap;margin-bottom:13px">
        <div class="ck-tabs">
            <button type="button" class="on" onclick="ckTab(1,this)">本节提交 <asp:Label ID="lblTab1" runat="server" /></button>
            <button type="button" onclick="ckTab(2,this)">上节完成</button>
            <button type="button" onclick="ckTab(3,this)">设备台账</button>
        </div>
        <div style="font-size:11.5px;color:#64748b">
            <a href="check.aspx" class="ck-btn ghost sm" style="text-decoration:none;margin-right:10px">检查记录管理</a>
            当前：<b><asp:Label ID="lblCtx" runat="server" /></b>
        </div>
    </div>

    <!-- ================= Tab 1 本节提交 ================= -->
    <div id="ckv1">
        <div class="ck-card">
            <div class="ck-card-body" style="padding-bottom:0">
                <div class="ck-filters">
                    <span class="lab">日期</span>
                    <asp:DropDownList ID="ddlDate" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDate_Changed"></asp:DropDownList>
                    <span class="lab">班级</span>
                    <asp:DropDownList ID="ddlClass" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlClass_Changed"></asp:DropDownList>
                    <asp:DropDownList ID="ddlSession" runat="server" Visible="false"></asp:DropDownList>
                    <span class="lab">状态</span>
                    <asp:DropDownList ID="ddlState" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlState_Changed">
                        <asp:ListItem Text="全部" Value=""></asp:ListItem>
                        <asp:ListItem Text="待审（有差异）" Value="0"></asp:ListItem>
                        <asp:ListItem Text="自动通过" Value="1"></asp:ListItem>
                        <asp:ListItem Text="已通过" Value="2"></asp:ListItem>
                        <asp:ListItem Text="已驳回" Value="3"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btnRefresh" runat="server" Text="刷新" CssClass="ck-btn primary" OnClick="btnRefresh_Click" />
                    <asp:Button ID="btnPassAll" runat="server" Text="批量通过「完全一致」" CssClass="ck-btn ghost" OnClick="btnPassAll_Click" />
                </div>

                <div class="ck-stats">
                    <div class="s"><div class="k">应提交</div><div class="v"><asp:Label ID="lblShould" runat="server" /></div></div>
                    <div class="s"><div class="k">已提交</div><div class="v" style="color:#15803d"><asp:Label ID="lblDone" runat="server" /></div></div>
                    <div class="s"><div class="k">未提交</div><div class="v" style="color:#dc2626"><asp:Label ID="lblMiss" runat="server" /></div></div>
                    <div class="s"><div class="k">自动通过</div><div class="v" style="color:#1d4ed8"><asp:Label ID="lblAuto" runat="server" /></div></div>
                    <div class="s"><div class="k">待教师裁定</div><div class="v" style="color:#c2410c"><asp:Label ID="lblWait" runat="server" /></div></div>
                    <div class="s"><div class="k">已裁定</div><div class="v"><asp:Label ID="lblAudited" runat="server" /></div></div>
                </div>
            </div>

            <div class="ck-card-body" style="padding-top:4px">
                <div class="ck-tbl-wrap">
                    <asp:Repeater ID="rptRows" runat="server" OnItemCommand="rptRows_ItemCommand">
                        <HeaderTemplate>
                            <table class="ck">
                                <thead>
                                    <tr>
                                        <th style="width:90px">日期</th>
                                        <th style="width:164px">班级 / 学案</th>
                                        <th style="width:140px">学号 / 姓名</th>
                                        <th style="width:60px">机位</th>
                                        <th style="width:126px">上节课使用者</th>
                                        <th style="width:150px">学生上报</th>
                                        <th style="width:150px">组长课后检查</th>
                                        <th style="width:100px">比对</th>
                                        <th style="width:86px">状态</th>
                                        <th style="width:136px">操作</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr class='<%# Eval("RowClass") %>'>
                                <td style="font-size:11.5px;color:#475569;white-space:nowrap"><%# Eval("DateText") %></td>
                                <td style="text-align:left">
                                    <div style="font-weight:700"><%# Eval("ClassName") %></div>
                                    <div style="font-size:10.5px;color:#94a3b8"><%# Eval("Course") %></div>
                                </td>
                                <td>
                                    <div class="ck-nm"><%# Eval("Sname") %><%# Eval("LeadBadge") %></div>
                                    <div class="ck-snum"><%# Eval("Xuehao") %></div>
                                </td>
                                <td class="ck-pc"><%# Eval("PcLabel") %></td>
                                <td><span class="ck-prev"><%# Eval("PrevName") %><i><%# Eval("PrevMeta") %></i></span></td>
                                <td><%# Eval("StudentTags") %></td>
                                <td><%# Eval("LeaderTags") %></td>
                                <td><%# Eval("MatchTags") %></td>
                                <td><%# Eval("StateTag") %></td>
                                <td>
                                    <div style="display:flex;gap:5px;justify-content:center;align-items:center;white-space:nowrap">
                                        <asp:LinkButton runat="server" CssClass="ck-btn sm ghost" CommandName="audit"
                                            CommandArgument='<%# Eval("Id") %>' Text="审核" Visible='<%# Convert.ToBoolean(Eval("CanAudit")) %>' />
                                        <span style="color:#94a3b8;font-size:11px" runat="server" visible='<%# !Convert.ToBoolean(Eval("CanAudit")) %>'>—</span>
                                        <asp:LinkButton runat="server" CssClass="ck-btn sm ghost" CommandName="del"
                                            CommandArgument='<%# Eval("Id") %>' Text="删除"
                                            OnClientClick="return confirm('确定删除这条检查记录？');" />
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                    <asp:Literal ID="LitEmptyRows" runat="server" />
                </div>

                <!-- 逐项审核面板 -->
                <asp:HiddenField ID="hidAuditId" runat="server" />
                <asp:Panel ID="pnlAudit" runat="server" Visible="false">
                    <div class="au">
                        <div class="au-head">
                            <div>
                                <div class="au-title">逐项审核 · <asp:Label ID="lblAuWho" runat="server" /></div>
                                <div class="au-sub">责任学生：<b><asp:Label ID="lblAuSubject" runat="server" /></b> ｜ 勾选「认可」= 该项成立，按 1 分记到责任学生；不勾 = 该项不成立。</div>
                            </div>
                        </div>

                        <table class="au-tbl">
                            <thead>
                                <tr>
                                    <th style="width:40%">检查项</th>
                                    <th style="width:11%">组长课后</th>
                                    <th style="width:11%">学生课前</th>
                                    <th style="width:18%">比对</th>
                                    <th style="width:20%">教师判定</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptAudit" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td class="item"><%# Eval("Label") %></td>
                                            <td><span class='<%# Eval("LeaderCls") %>'><%# Eval("LeaderMark") %></span></td>
                                            <td><span class='<%# Eval("StudentCls") %>'><%# Eval("StudentMark") %></span></td>
                                            <td><span class='<%# Eval("VerdictCls") %>'><%# Eval("Verdict") %></span></td>
                                            <td>
                                                <asp:HiddenField ID="hidKey" runat="server" Value='<%# Eval("Key") %>' />
                                                <asp:CheckBox ID="ckApprove" runat="server" CssClass="ckb" Checked='<%# Eval("Approved").ToString() == "1" %>' />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>

                        <div class="au-foot">
                            <div class="au-sum">已认可 <b><asp:Label ID="lblAuCount" runat="server" Text="0" /></b> 项 → 向「<asp:Label ID="lblAuSubject2" runat="server" />」记 <b>−<asp:Label ID="lblAuScore" runat="server" Text="0" /></b> 分</div>
                            <div class="au-btns">
                                <asp:Button ID="btnAllPass" runat="server" Text="全部认可" CssClass="ck-btn ghost sm" OnClick="btnAllPass_Click" />
                                <asp:Button ID="btnAllReject" runat="server" Text="全部不认可" CssClass="ck-btn ghost sm" OnClick="btnAllReject_Click" />
                                <asp:Button ID="btnSaveAudit" runat="server" Text="保存审核并扣分" CssClass="ck-btn green sm" OnClick="btnSaveAudit_Click" />
                            </div>
                        </div>
                    </div>
                </asp:Panel>

            </div>
        </div>
    </div>

    <!-- ================= Tab 2 上节完成 ================= -->
    <div id="ckv2" style="display:none">
        <div class="ck-card">
            <div class="ck-card-head">
                <div>
                    <h2>上节完成 · <asp:Label ID="lblPrevClass" runat="server" /></h2>
                    <p><asp:Label ID="lblPrevDesc" runat="server" /></p>
                </div>
            </div>
            <div class="ck-card-body">
                <div class="ck-stats">
                    <div class="s"><div class="k">上节已提交</div><div class="v" style="color:#15803d"><asp:Label ID="lblPrevDone" runat="server" /></div></div>
                    <div class="s"><div class="k">上节发现问题</div><div class="v" style="color:#c2410c"><asp:Label ID="lblPrevIssues" runat="server" /></div></div>
                    <div class="s"><div class="k">上节自动通过</div><div class="v" style="color:#1d4ed8"><asp:Label ID="lblPrevAuto" runat="server" /></div></div>
                    <div class="s"><div class="k">上节待裁定</div><div class="v" style="color:#c2410c"><asp:Label ID="lblPrevWait" runat="server" /></div></div>
                </div>

                <div class="ck-tbl-wrap">
                    <asp:Repeater ID="rptPrev" runat="server">
                        <HeaderTemplate>
                            <table class="ck">
                                <thead>
                                    <tr>
                                        <th style="width:150px">学号 / 姓名</th>
                                        <th style="width:62px">机位</th>
                                        <th style="width:96px">提交时间</th>
                                        <th style="width:200px">学生上报</th>
                                        <th style="width:200px">组长课后检查</th>
                                        <th style="width:100px">比对</th>
                                        <th style="width:96px">状态</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td><div class="ck-nm"><%# Eval("Sname") %></div><div class="ck-snum"><%# Eval("Xuehao") %></div></td>
                                <td class="ck-pc"><%# Eval("PcLabel") %></td>
                                <td><%# Eval("TimeText") %></td>
                                <td><%# Eval("StudentTags") %></td>
                                <td><%# Eval("LeaderTags") %></td>
                                <td><%# Eval("MatchTags") %></td>
                                <td><%# Eval("StateTag") %></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                    <asp:Literal ID="LitEmptyPrev" runat="server" />
                </div>
            </div>
        </div>
    </div>

    <!-- ================= Tab 3 设备台账 ================= -->
    <div id="ckv3" style="display:none">
        <div class="ck-card">
            <div class="ck-card-head">
                <div>
                    <h2>设备原始台账</h2>
                    <p>全站唯一的上传入口；组长和学生只能看。记录「本来就花/本来就坏」的基线，避免每节课重复扣分。</p>
                </div>
            </div>
            <div class="ck-card-body">
                <div class="ck-tbl-wrap" style="margin-bottom:13px">
                    <asp:Repeater ID="rptLedger" runat="server" OnItemCommand="rptLedger_ItemCommand">
                        <HeaderTemplate>
                            <table class="ck">
                                <thead>
                                    <tr>
                                        <th style="width:80px">机位</th>
                                        <th style="width:80px">照片</th>
                                        <th style="width:380px">固有缺陷（原视台账）</th>
                                        <th style="width:96px">状态</th>
                                        <th style="width:160px">操作</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td class="ck-pc"><%# Eval("PcLabel") %></td>
                                <td><%# Eval("PhotoText") %></td>
                                <td style="text-align:left"><%# Eval("Issue") %></td>
                                <td><%# Eval("StatusTag") %></td>
                                <td>
                                    <asp:LinkButton runat="server" CssClass="ck-btn sm ghost" CommandName="edit"
                                        CommandArgument='<%# Eval("PcLabel") %>' Text="编辑 / 上传" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>

                <asp:Panel ID="pnlLedger" runat="server" Visible="false">
                    <div class="au">
                        <div class="au-title" style="margin-bottom:9px">编辑台账 · <asp:Label ID="lblLgPc" runat="server" /></div>
                        <asp:HiddenField ID="hidLgIp" runat="server" />
                        <div style="display:grid;grid-template-columns:1fr 180px;gap:12px;margin-bottom:11px">
                            <div>
                                <div style="font-size:11.5px;color:#64748b;font-weight:700;margin-bottom:5px">固有缺陷</div>
                                <asp:TextBox ID="txtIssue" runat="server" TextMode="MultiLine" Rows="2" style="width:100%;border:1px solid #cbd5e1;border-radius:9px;padding:8px 10px;font-size:12.5px"></asp:TextBox>
                            </div>
                            <div>
                                <div style="font-size:11.5px;color:#64748b;font-weight:700;margin-bottom:5px">状态</div>
                                <asp:DropDownList ID="ddlLgStatus" runat="server" style="width:100%;height:38px;border:1px solid #cbd5e1;border-radius:9px;padding:0 8px">
                                    <asp:ListItem Text="正常" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="待修" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="已修" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div style="display:flex;gap:10px;align-items:center;flex-wrap:wrap;margin-bottom:11px">
                            <asp:FileUpload ID="fuPhoto" runat="server" />
                            <asp:Button ID="btnUpload" runat="server" Text="上传照片" CssClass="ck-btn ghost sm" OnClick="btnUpload_Click" />
                            <span style="font-size:11px;color:#94a3b8">仅 jpg/png，≤3MB</span>
                        </div>
                        <div class="au-btns">
                            <asp:Button ID="btnSaveLedger" runat="server" Text="保存台账" CssClass="ck-btn green sm" OnClick="btnSaveLedger_Click" />
                            <asp:Button ID="btnCancelLedger" runat="server" Text="取消" CssClass="ck-btn ghost sm" OnClick="btnCancelLedger_Click" />
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>

</div>

<script type="text/javascript">
    function ckTab(n, btn) {
        var ids = ['ckv1', 'ckv2', 'ckv3'];
        for (var i = 0; i < ids.length; i++) {
            var el = document.getElementById(ids[i]);
            if (el) el.style.display = (i === n - 1) ? 'block' : 'none';
        }
        var bs = document.querySelectorAll('.ck-tabs button');
        for (var j = 0; j < bs.length; j++) { bs[j].className = ''; }
        if (btn) btn.className = 'on';
        try { sessionStorage.setItem('ckTab', n); } catch (e) { }
    }
    (function () {
        try {
            var n = sessionStorage.getItem('ckTab');
            if (n) {
                var bs = document.querySelectorAll('.ck-tabs button');
                ckTab(parseInt(n, 10), bs[parseInt(n, 10) - 1]);
            }
        } catch (e) { }
    })();
</script>

</asp:Content>
