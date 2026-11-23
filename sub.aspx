<%@ Page Language="C#" AutoEventWireup="true" CodeFile="sub.aspx.cs" Inherits="SubmitForm" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>信息科技教室课前检查表</title>
    <style>
        * { box-sizing: border-box; margin: 0; padding: 0; }
        html, body { height: 100%; }
        body {
            font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", "PingFang SC", "Microsoft YaHei", sans-serif;
            background: #eef2f7;
            color: #0f172a;
            padding: 12px;
            overflow: hidden;
        }
        .shell {
            height: calc(100vh - 24px);
            max-width: 1280px;
            margin: 0 auto;
            display: grid;
            grid-template-columns: 268px minmax(0, 1fr);
            gap: 12px;
        }
        @media (max-width: 900px) {
            body { overflow: auto; }
            .shell { height: auto; grid-template-columns: 1fr; }
            .side { min-height: 0; }
        }

        /* ============ 左栏：学生卡片 ============ */
        .side {
            background: linear-gradient(160deg, #0f172a 0%, #1e3a8a 60%, #0369a1 100%);
            border-radius: 18px;
            padding: 20px 18px 16px;
            color: #e0f2fe;
            display: flex;
            flex-direction: column;
            box-shadow: 0 16px 34px rgba(15,23,42,.16);
            overflow: hidden;
        }
        .avatar {
            width: 54px; height: 54px; border-radius: 16px;
            background: rgba(255,255,255,.16); border: 1px solid rgba(255,255,255,.28);
            display: flex; align-items: center; justify-content: center;
            font-size: 24px; font-weight: 800; color: #fff;
        }
        .me-name { margin-top: 12px; font-size: 19px; font-weight: 800; color: #fff; letter-spacing: .01em; }
        .me-class { margin-top: 3px; font-size: 12.5px; color: rgba(224,242,254,.86); }
        .me-snum { margin-top: 2px; font-size: 11.5px; color: rgba(224,242,254,.62); font-family: Consolas, monospace; }
        .me-tag {
            display: inline-flex; align-items: center; gap: 5px; margin-top: 9px;
            padding: 3px 9px; border-radius: 999px; font-size: 10.5px; font-weight: 800;
            background: rgba(255,255,255,.14); border: 1px solid rgba(255,255,255,.24);
        }

        .kvs { margin-top: 18px; display: flex; flex-direction: column; gap: 10px; }
        .kv { border-top: 1px solid rgba(255,255,255,.12); padding-top: 10px; }
        .kv .k { font-size: 10.5px; color: rgba(224,242,254,.6); font-weight: 700; letter-spacing: .04em; }
        .kv .v { font-size: 14px; font-weight: 800; margin-top: 3px; color: #fff; line-height: 1.35; }
        .kv .v.red { color: #fca5a5; }
        .kv .v.orange { color: #fdba74; }

        .side-foot { margin-top: auto; padding-top: 14px; }
        .relogin {
            width: 100%; border: 1px solid rgba(255,255,255,.3); background: rgba(255,255,255,.1);
            color: #fff; border-radius: 10px; padding: 9px 12px; font-size: 12px;
            font-weight: 700; cursor: pointer;
        }
        .relogin:hover { background: rgba(255,255,255,.2); }

        /* ============ 右栏 ============ */
        .main {
            background: #fff; border: 1px solid #e2e8f0; border-radius: 18px;
            box-shadow: 0 14px 34px rgba(15,23,42,.07);
            padding: 14px 18px 14px;
            display: flex; flex-direction: column; gap: 10px;
            overflow: auto;
        }
        .head { display: flex; align-items: center; justify-content: space-between; gap: 12px; flex-wrap: wrap; }
        .head h1 { font-size: 18px; font-weight: 800; }
        .head .sub { font-size: 11.5px; color: #64748b; margin-top: 2px; }
        .period {
            padding: 5px 10px; border-radius: 999px; background: #eff6ff;
            border: 1px solid #bfdbfe; color: #1d4ed8; font-size: 11.5px; font-weight: 800;
            white-space: nowrap;
        }

        /* 设备现状横条 */
        .device { border: 1px solid #e2e8f0; border-radius: 12px; overflow: hidden; }
        .device-head {
            display: flex; align-items: center; justify-content: space-between; gap: 8px;
            padding: 8px 12px; background: #f8fafc; border-bottom: 1px solid #eef2f7; flex-wrap: wrap;
        }
        .device-head h3 { font-size: 12.5px; font-weight: 800; }
        .device-head h3 span { font-weight: 600; font-size: 10.5px; color: #64748b; margin-left: 5px; }
        .ro {
            display: inline-flex; align-items: center; gap: 4px; padding: 2px 8px;
            border-radius: 999px; background: #e2e8f0; color: #475569; font-size: 9.5px; font-weight: 800;
        }
        .device-body { padding: 9px 12px; display: flex; flex-wrap: wrap; gap: 8px 12px; align-items: center; }
        .device-body .photos { display: flex; gap: 7px; margin: 0; flex: 0 0 auto; }
        .device-body .photo { width: 86px; height: 62px; border-radius: 8px; overflow: hidden; border: 1px solid #cbd5e1; background: #0b1220; display: block; }
        .device-body .photo img { width: 100%; height: 100%; object-fit: cover; display: block; }
        .device-body .tags { display: flex; flex-wrap: wrap; gap: 5px; flex: 1 1 240px; }
        .tag { display: inline-flex; align-items: center; gap: 4px; padding: 3px 8px; border-radius: 7px; font-size: 10.5px; font-weight: 700; border: 1px solid; }
        .tag-base { background: #eff6ff; border-color: #bfdbfe; color: #1d4ed8; }
        .tag-new { background: #fff7ed; border-color: #fed7aa; color: #c2410c; }
        .tag-none { background: #f0fdf4; border-color: #bbf7d0; color: #15803d; }
        .device-foot { flex: 1 1 100%; display: flex; gap: 12px; flex-wrap: wrap; font-size: 10.5px; color: #64748b; padding-top: 6px; border-top: 1px dashed #eef2f7; }
        .device-foot b { color: #334155; }

        .notice {
            background: #fff3cd; border: 1px solid #ffc107; border-radius: 9px;
            padding: 8px 12px; font-size: 11.5px; color: #7c2d12; line-height: 1.6;
        }
        .notice b { color: #b45309; }

        /* 检查项：两组并排 + 设备组跨列 */
        .groups { display: grid; grid-template-columns: 1fr 1fr; gap: 9px; }
        .groups .grp:last-child { grid-column: 1 / -1; }
        .grp { border: 1px solid #e2e8f0; border-radius: 12px; padding: 9px 11px; }
        .grp h3 { font-size: 12px; font-weight: 800; margin-bottom: 5px; color: #0f172a; }
        .checks { display: block; line-height: 2.5; }
        .checks > span {
            display: flex; align-items: center; gap: 7px; padding: 5px 6px;
            border-radius: 7px; font-size: 12px; color: #334155; cursor: pointer;
            margin: 0;
        }
        .checks > span:hover { background: #f8fafc; }
        .checks input { width: 15px; height: 15px; accent-color: #dc2626; cursor: pointer; vertical-align: middle; margin: 0 7px 0 0; }
        .checks label { cursor: pointer; vertical-align: middle; }

        .okrow {
            display: flex; align-items: center; gap: 9px; padding: 9px 12px;
            border-radius: 10px; background: #f0fdf4; border: 1px solid #bbf7d0;
        }
        .okrow input { width: 17px; height: 17px; accent-color: #16a34a; }
        .okrow label { font-size: 13px; font-weight: 800; color: #166534; cursor: pointer; }
        .okrow em { font-style: normal; font-size: 10.5px; color: #4d7c0f; font-weight: 400; margin-left: 6px; }

        .bottom { margin-top: 8px; display: flex; align-items: center; justify-content: space-between; gap: 14px; flex-wrap: wrap; padding-top: 2px; }
        .bottom .okrow { flex: 1 1 320px; }
        .actions { display: flex; align-items: center; gap: 12px; flex: 0 0 auto; }
        .submit {
            border: none; border-radius: 11px; padding: 11px 34px; font-size: 14.5px;
            font-weight: 800; color: #fff; cursor: pointer;
            background: linear-gradient(135deg,#16a34a,#15803d);
            box-shadow: 0 8px 18px rgba(22,163,74,.24);
        }
        .submit:disabled { background: #94a3b8; box-shadow: none; cursor: not-allowed; }
        .warn { font-size: 10.5px; color: #94a3b8; line-height: 1.5; }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="shell">

        <!-- 左：学生卡片 -->
        <aside class="side">
            <div class="avatar"><asp:Label ID="lblAvatar" runat="server" /></div>
            <div class="me-name"><asp:Label ID="sname" runat="server" /></div>
            <div class="me-class"><asp:Label ID="sclass" runat="server" /></div>
            <div class="me-snum"><asp:Label ID="lblSnumShow" runat="server" /></div>
            <span class="me-tag">● 当前登录（我）</span>

            <div class="kvs">
                <div class="kv">
                    <div class="k">机位</div>
                    <div class="v"><asp:Label ID="lblPcBox" runat="server" /></div>
                </div>
                <div class="kv">
                    <div class="k">上节课使用者</div>
                    <div class="v red"><asp:Label ID="lname" runat="server" /></div>
                </div>
                <div class="kv">
                    <div class="k">设备现状</div>
                    <div class="v orange"><asp:Label ID="lblDevCount" runat="server" /></div>
                </div>
            </div>

            <div class="side-foot">
                <asp:Button ID="BtnExit" runat="server" Text="⇄ 不是我？重新登录" OnClick="BtnExit_Click" CssClass="relogin" />
            </div>
        </aside>

        <!-- 右：检查区 -->
        <main class="main">

            <div class="head">
                <div>
                    <h1>信息科技教室 · 课前检查</h1>
                    <div class="sub">对照本机现状勾选，未勾选视为正常</div>
                </div>
                <div class="period">🕘 <asp:Label ID="lblPeriod" runat="server" Text="第 3 节" /></div>
            </div>

            <div class="device">
                <div class="device-head">
                    <h3>📷 设备现状 <span>教师原视台账 + 上一节检查记录</span></h3>
                    <span class="ro">🔒 只读 · 学生不能上传或删除</span>
                </div>
                <div class="device-body">
                    <asp:Literal ID="LitDevice" runat="server" />
                </div>
            </div>

            <div class="notice">
                ⚠️ <b>重要提示：</b>请如实填报检查项，避免遗漏或误填。故意乱填的，视为严重违规，将取消信息课资格并记入考评。
            </div>

            <div class="groups">
                <div class="grp">
                    <h3>🧹 环境卫生</h3>
                    <asp:CheckBoxList ID="cblHygiene" runat="server" RepeatLayout="Flow" CssClass="checks">
                        <asp:ListItem Text="包干区（桌面、地面、抽屉等）有垃圾" Value="HasRubbish"></asp:ListItem>
                        <asp:ListItem Text="地面有污渍" Value="DrawerClean"></asp:ListItem>
                    </asp:CheckBoxList>
                </div>

                <div class="grp">
                    <h3>🪑 行为习惯</h3>
                    <asp:CheckBoxList ID="cblEquipmentArrangement" runat="server" RepeatLayout="Flow" CssClass="checks">
                        <asp:ListItem Text="键盘鼠标未摆放整齐" Value="EquipmentArranged"></asp:ListItem>
                        <asp:ListItem Text="椅子未归位" Value="ChairAdjusted"></asp:ListItem>
                    </asp:CheckBoxList>
                </div>

                <div class="grp">
                    <h3>💻 设备异常</h3>
                    <asp:CheckBoxList ID="cblDeviceIssues" runat="server" RepeatLayout="Flow" CssClass="checks">
                        <asp:ListItem Text="键盘或鼠标损坏" Value="KeyboardMouseDamaged"></asp:ListItem>
                        <asp:ListItem Text="电源线或网线被拔掉" Value="CableUnplugged"></asp:ListItem>
                        <asp:ListItem Text="鼠标键盘被拔掉" Value="PeripheralUnplugged"></asp:ListItem>
                        <asp:ListItem Text="乱涂乱画屏幕、桌面、键盘、鼠标" Value="ScreenMarked"></asp:ListItem>
                    </asp:CheckBoxList>
                </div>
            </div>

            <div class="bottom">
                <div class="okrow">
                    <asp:RadioButton ID="rbNormal" runat="server" GroupName="StatusGroup" Checked="true" />
                    <label for="<%= rbNormal.ClientID %>">一切正常<em>勾选任一问题项会自动取消</em></label>
                </div>

                <div class="actions">
                    <asp:Button ID="btnSubmit" runat="server" Text="提交检查" OnClick="btnSubmit_Click" CssClass="submit" OnClientClick="return lockSubmit(this);" />
                </div>
            </div>

            <!-- 隐藏字段 -->
            <asp:Label ID="sid" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="snum" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblIpAddressValue" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblPcNameValue" runat="server" Visible="false"></asp:Label>
        </main>
    </div>

    <script type="text/javascript">
        function lockSubmit(btn) {
            // 不能 disabled：禁用的提交按钮不会把 name 带进 POST，ASP.NET 就收不到 btnSubmit 事件
            if (btn.getAttribute('data-busy') === '1') { return false; }
            btn.setAttribute('data-busy', '1');
            btn.value = '提交中…';
            return true;
        }
        (function () {
            var ok = document.getElementById('<%= rbNormal.ClientID %>');
            var boxes = document.querySelectorAll('.checks input[type=checkbox]');
            function sync() {
                var any = false;
                for (var i = 0; i < boxes.length; i++) { if (boxes[i].checked) { any = true; break; } }
                if (any) { ok.checked = false; }
            }
            for (var i = 0; i < boxes.length; i++) { boxes[i].onclick = sync; }
            ok.onclick = function () {
                if (ok.checked) {
                    for (var j = 0; j < boxes.length; j++) { boxes[j].checked = false; }
                }
            };
        })();
    </script>
</form>
</body>
</html>
