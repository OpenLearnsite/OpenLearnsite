<%@ Page Language="C#" AutoEventWireup="true" CodeFile="leadercheck.aspx.cs" Inherits="Student_leadercheck" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>课后设备检查（组长）</title>
    <style>
        * { box-sizing: border-box; margin: 0; padding: 0; }
        body {
            font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", "PingFang SC", "Microsoft YaHei", sans-serif;
            background: #eef2f7; padding: 16px; color: #0f172a;
        }
        .wrap { max-width: 1180px; margin: 0 auto; }
        .card { background: #fff; border: 1px solid #e2e8f0; border-radius: 18px; box-shadow: 0 14px 34px rgba(15,23,42,.07); overflow: hidden; }

        .topbar {
            display: flex; align-items: center; justify-content: space-between; gap: 14px;
            padding: 15px 20px; flex-wrap: wrap;
            background: linear-gradient(135deg,#78350f,#b45309 56%,#d97706); color: #fff7ed;
        }
        .topbar .who { display: flex; align-items: center; gap: 12px; }
        .avatar {
            width: 42px; height: 42px; border-radius: 12px; background: rgba(255,255,255,.18);
            border: 1px solid rgba(255,255,255,.3); display: flex; align-items: center;
            justify-content: center; font-size: 18px; font-weight: 800; color: #fff;
        }
        .who-k { font-size: 11px; color: rgba(255,247,237,.75); font-weight: 700; }
        .who-v { font-size: 15.5px; font-weight: 800; color: #fff; }
        .who-s { font-size: 11.5px; color: rgba(255,247,237,.82); }
        .badge {
            display: inline-flex; align-items: center; gap: 6px; padding: 6px 11px;
            border-radius: 999px; background: rgba(255,255,255,.14);
            border: 1px solid rgba(255,255,255,.28); color: #fff7ed; font-size: 11.5px; font-weight: 700;
        }

        .head { padding: 16px 20px 12px; border-bottom: 1px solid #eef2f7; display: flex; align-items: flex-end; justify-content: space-between; gap: 12px; flex-wrap: wrap; }
        .head h1 { font-size: 20px; font-weight: 800; }
        .head p { margin-top: 4px; font-size: 12.5px; color: #64748b; }
        .period { padding: 6px 11px; border-radius: 999px; background: #fffbeb; border: 1px solid #fde68a; color: #b45309; font-size: 12.5px; font-weight: 800; }

        .body { padding: 14px 20px 20px; }
        .strip { display: grid; grid-template-columns: repeat(4, 1fr); gap: 9px; margin-bottom: 12px; }
        @media (max-width: 820px) { .strip { grid-template-columns: 1fr 1fr; } }
        .strip .cell { background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 12px; padding: 9px 11px; }
        .strip .k { font-size: 11px; color: #64748b; font-weight: 700; }
        .strip .v { font-size: 13.5px; font-weight: 800; margin-top: 2px; }

        .tip { display: flex; gap: 9px; padding: 10px 13px; border-radius: 12px; background: #eff6ff; border: 1px solid #bfdbfe; color: #1e3a8a; font-size: 12px; line-height: 1.65; margin-bottom: 12px; }
        .tip b { color: #1d4ed8; }

        .tbl-wrap { border: 1px solid #e2e8f0; border-radius: 14px; overflow: auto; }
        table { width: 100%; min-width: 1000px; border-collapse: separate; border-spacing: 0; }
        th { position: sticky; top: 0; z-index: 2; background: #f8fafc; color: #334155; font-size: 11px; font-weight: 800; padding: 8px 6px; border-bottom: 1px solid #e2e8f0; text-align: center; white-space: nowrap; }
        th.hyg { background: #fef2f2; color: #b91c1c; }
        th.arr { background: #fffbeb; color: #b45309; }
        th.dev { background: #eff6ff; color: #1d4ed8; }
        td { padding: 9px 6px; border-bottom: 1px solid #eef2f7; font-size: 12.5px; text-align: center; vertical-align: middle; }
        tr:last-child td { border-bottom: none; }
        .pc { font-family: Consolas, monospace; font-weight: 800; font-size: 13px; }
        .nm { font-weight: 700; font-size: 12.5px; }
        .sn { font-family: Consolas, monospace; font-size: 10.5px; color: #94a3b8; }
        .lead { display: inline-block; margin-left: 4px; padding: 1px 5px; border-radius: 999px; background: #fef3c7; color: #b45309; border: 1px solid #fcd34d; font-size: 9.5px; font-weight: 800; vertical-align: 1px; }

        .sw { width: 26px; height: 26px; border: 1.5px solid #e2e8f0; border-radius: 8px; background: #fff; cursor: pointer; accent-color: #dc2626; }
        .sw:checked { background: #fee2e2; }
        .note { width: 100%; min-width: 104px; height: 28px; border: 1px solid #e2e8f0; border-radius: 7px; padding: 0 7px; font-size: 11.5px; }
        .note:focus { outline: none; border-color: #93c5fd; }

        .vbtn { display: inline-flex; align-items: center; justify-content: center; height: 26px; min-width: 58px; padding: 0 8px; border-radius: 8px; border: 1px solid #bfdbfe; background: #eff6ff; color: #1d4ed8; font-size: 10.5px; font-weight: 800; text-decoration: none; }
        .vnone { display: inline-flex; align-items: center; justify-content: center; height: 26px; min-width: 58px; padding: 0 8px; border-radius: 8px; border: 1px solid #e2e8f0; background: #f8fafc; color: #94a3b8; font-size: 10.5px; font-weight: 800; }

        .foot { display: flex; align-items: center; justify-content: space-between; gap: 12px; flex-wrap: wrap; margin-top: 13px; }
        .prog { display: flex; align-items: center; gap: 9px; font-size: 11.5px; color: #475569; font-weight: 700; }
        .bar { width: 130px; height: 7px; border-radius: 99px; background: #e2e8f0; overflow: hidden; }
        .bar i { display: block; height: 100%; background: linear-gradient(90deg,#22c55e,#16a34a); }
        .btn-primary {
            border: none; border-radius: 11px; padding: 12px 26px; font-size: 13.5px; font-weight: 800;
            color: #fff; background: linear-gradient(135deg,#16a34a,#15803d);
            box-shadow: 0 8px 18px rgba(22,163,74,.24); cursor: pointer;
        }
        .btn-primary:disabled { background: #94a3b8; box-shadow: none; cursor: not-allowed; }

        .legend { display: flex; gap: 14px; flex-wrap: wrap; margin-top: 10px; font-size: 11px; color: #64748b; }
        .legend i { display: inline-block; width: 8px; height: 8px; border-radius: 3px; margin-right: 5px; }

        .msg-ok { background: #f0fdf4; border: 1px solid #bbf7d0; color: #166534; border-radius: 12px; padding: 12px 14px; font-size: 13px; font-weight: 700; margin-bottom: 12px; }
        .msg-warn { background: #fff7ed; border: 1px solid #fed7aa; color: #9a3412; border-radius: 12px; padding: 12px 14px; font-size: 13px; font-weight: 700; }
        .empty { padding: 30px; text-align: center; color: #64748b; font-size: 13px; }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="wrap">
        <div class="card">

            <div class="topbar">
                <div class="who">
                    <div class="avatar"><asp:Label ID="lblAvatar" runat="server" /></div>
                    <div>
                        <div class="who-k">本节课组长（当前登录）</div>
                        <div class="who-v"><asp:Label ID="lblMe" runat="server" /></div>
                        <div class="who-s"><asp:Label ID="lblMeSub" runat="server" /></div>
                    </div>
                </div>
                <span class="badge">✓ 用你自己的账号填写，无需登录组员账号</span>
            </div>

            <div class="head">
                <div>
                    <h1>课后设备检查（组长）</h1>
                    <p>勾选表示「有问题」，一个都不勾 = 全组正常，直接提交即可</p>
                </div>
                <div class="period">🕘 <asp:Label ID="lblSession" runat="server" /></div>
            </div>

            <div class="body">

                <asp:Literal ID="LitMsg" runat="server" />

                <div class="strip">
                    <div class="cell"><div class="k">检查机位</div><div class="v"><asp:Label ID="lblPcs" runat="server" /></div></div>
                    <div class="cell"><div class="k">组员</div><div class="v"><asp:Label ID="lblCount" runat="server" /></div></div>
                    <div class="cell"><div class="k">已勾问题</div><div class="v" style="color:#dc2626"><asp:Label ID="lblIssues" runat="server" /></div></div>
                    <div class="cell"><div class="k">已看</div><div class="v" style="color:#15803d"><asp:Label ID="lblSeen" runat="server" /></div></div>
                </div>

                <div class="tip">
                    <span style="font-size:15px">🔎</span>
                    <div>下一节课的班级会在课前看到你勾的问题；<b>两边一致的项目自动通过并扣该组员 1 分</b>，不一致的交给老师逐项审核。照片只看不改。</div>
                </div>

                <div class="tbl-wrap">
                    <asp:Repeater ID="rptMembers" runat="server">
                        <HeaderTemplate>
                            <table>
                                <thead>
                                    <tr>
                                        <th style="width:68px">机位</th>
                                        <th style="width:120px">组员</th>
                                        <th class="hyg" colspan="2">环境卫生</th>
                                        <th class="arr" colspan="2">行为习惯</th>
                                        <th class="dev" colspan="4">设备异常</th>
                                        <th style="width:76px">照片</th>
                                        <th style="width:120px">备注</th>
                                    </tr>
                                    <tr>
                                        <th></th><th></th>
                                        <th class="hyg" style="font-size:10px">垃圾</th>
                                        <th class="hyg" style="font-size:10px">污渍</th>
                                        <th class="arr" style="font-size:10px">键鼠乱</th>
                                        <th class="arr" style="font-size:10px">椅子</th>
                                        <th class="dev" style="font-size:10px">键鼠坏</th>
                                        <th class="dev" style="font-size:10px">线被拔</th>
                                        <th class="dev" style="font-size:10px">外设拔</th>
                                        <th class="dev" style="font-size:10px">涂画</th>
                                        <th></th><th></th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td class="pc"><%# Eval("PcLabel") %></td>
                                <td>
                                    <div class="nm"><%# Eval("Sname") %><%# Eval("LeadBadge") %></div>
                                    <div class="sn"><%# Eval("Snum") %></div>
                                </td>
                                <td><input type="checkbox" class="sw" name='k_<%# Eval("Sid") %>_HasRubbish' value="1" <%# Eval("Ck_HasRubbish") %> /></td>
                                <td><input type="checkbox" class="sw" name='k_<%# Eval("Sid") %>_DrawerClean' value="1" <%# Eval("Ck_DrawerClean") %> /></td>
                                <td><input type="checkbox" class="sw" name='k_<%# Eval("Sid") %>_EquipmentArranged' value="1" <%# Eval("Ck_EquipmentArranged") %> /></td>
                                <td><input type="checkbox" class="sw" name='k_<%# Eval("Sid") %>_ChairAdjusted' value="1" <%# Eval("Ck_ChairAdjusted") %> /></td>
                                <td><input type="checkbox" class="sw" name='k_<%# Eval("Sid") %>_KeyboardMouseDamaged' value="1" <%# Eval("Ck_KeyboardMouseDamaged") %> /></td>
                                <td><input type="checkbox" class="sw" name='k_<%# Eval("Sid") %>_CableUnplugged' value="1" <%# Eval("Ck_CableUnplugged") %> /></td>
                                <td><input type="checkbox" class="sw" name='k_<%# Eval("Sid") %>_PeripheralUnplugged' value="1" <%# Eval("Ck_PeripheralUnplugged") %> /></td>
                                <td><input type="checkbox" class="sw" name='k_<%# Eval("Sid") %>_ScreenMarked' value="1" <%# Eval("Ck_ScreenMarked") %> /></td>
                                <td><%# Eval("PhotoHtml") %></td>
                                <td><input class="note" type="text" name='n_<%# Eval("Sid") %>' maxlength="100" value='<%# Eval("Note") %>' placeholder="可留空" /></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                    <asp:Literal ID="LitEmpty" runat="server" />
                </div>

                <div class="legend">
                    <span><i style="background:#fecaca;border:1px solid #f87171"></i>环境卫生</span>
                    <span><i style="background:#fde68a;border:1px solid #fbbf24"></i>行为习惯</span>
                    <span><i style="background:#bfdbfe;border:1px solid #60a5fa"></i>设备异常</span>
                    <span style="color:#94a3b8">· 勾选 = 有问题，一项扣 1 分；未勾 = 正常</span>
                </div>

                <div class="foot">
                    <div class="prog"><span class="bar"><i id="barIn" runat="server" style="width:0%"></i></span><asp:Label ID="lblProg" runat="server" /></div>
                    <asp:Button ID="btnSubmit" runat="server" Text="提交本组检查" CssClass="btn-primary" OnClick="btnSubmit_Click" OnClientClick="return lockBtn(this);" />
                </div>

            </div>
        </div>
    </div>

    <script type="text/javascript">
        function lockBtn(b) {
            // 不能 disabled：禁用的提交按钮不会把 name 带进 POST
            if (b.getAttribute('data-busy') === '1') { return false; }
            b.setAttribute('data-busy', '1');
            b.value = '提交中…';
            return true;
        }
        (function () {
            var boxes = document.querySelectorAll('input.sw');
            var bar = document.getElementById('<%= barIn.ClientID %>');
            var prog = document.getElementById('<%= lblProg.ClientID %>');
            var total = <asp:Literal ID="LitTotal" runat="server" />;
            function sync() {
                var checked = 0, rows = 0, seen = 0;
                var trs = document.querySelectorAll('tbody tr');
                for (var i = 0; i < trs.length; i++) {
                    var bs = trs[i].querySelectorAll('input.sw');
                    var any = false;
                    for (var j = 0; j < bs.length; j++) { if (bs[j].checked) { any = true; checked++; } }
                    if (any) { seen++; }
                }
                if (bar) { bar.style.width = Math.round(seen / (total || 1) * 100) + '%'; }
                if (prog) { prog.textContent = '已看 ' + seen + ' / ' + total + ' 台'; }
            }
            for (var i = 0; i < boxes.length; i++) { boxes[i].onclick = sync; }
            sync();
        })();
    </script>
</form>
</body>
</html>
