<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="start.aspx.cs" Inherits="Teacher_start" %>

<%@ Register Assembly="Anthem" Namespace="Anthem" TagPrefix="anthem" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <style>
        .placehold { font-size: 16px; color: #334155; }
        .startdiv {
            background: #ffffff;
            border-radius: 10px;
            box-shadow: 0 1px 3px rgba(0,0,0,0.1);
            padding: 12px 16px;
            margin-bottom: 10px;
            line-height: 1.5;
        }
        /* 活动推送等紧凑卡片：进一步压缩上下留白 */
        .startdiv-tight {
            padding: 8px 14px;
            margin-bottom: 8px;
        }
        /* 顶部一行：课表提示 + 周末课表选择 + 平台说明 + 使用帮助 */
        .start-topline {
            display: flex;
            align-items: center;
            gap: 8px;
            flex-wrap: nowrap;
            margin-bottom: 8px;
        }
        .start-topline .start-topline-spacer { flex: 1 1 0; min-width: 0; }
        .start-topline .start-schedule { font-size: 14px; white-space: nowrap; }
        .start-topline > a { font-size: 13px; white-space: nowrap; }
        .start-topline select { width: 90px !important; }
        .start-topline input[type="submit"] { padding: 4px 8px; font-size: 13px; }
        .start-weekend {
            display: none;
            align-items: center;
            gap: 6px;
            white-space: nowrap;
        }
        .start-topline .qf-help { padding: 3px 8px; font-size: 12px; white-space: nowrap; }
        /* 学案列表用 float 排列，清除浮动让白色卡片高度包含复选框和图标 */
        .startdiv::after {
            content: "";
            display: block;
            clear: both;
        }
        .startdiv select, .startdiv input[type="text"] {
            padding: 6px 12px;
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            font-size: 15px;
            color: #1e293b;
            background-color: #f8fafc;
            outline: none;
            transition: all 0.2s ease-in-out;
            vertical-align: middle;
        }
        .startdiv select:focus, .startdiv input[type="text"]:focus {
            border-color: #3b82f6;
            background-color: #ffffff;
            box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.15);
        }
        .startdiv input[type="submit"], .startdiv input[type="button"] {
            padding: 6px 16px;
            border-radius: 6px;
            font-size: 15px;
            font-weight: 500;
            cursor: pointer;
            border: 1px solid transparent;
            transition: all 0.2s;
            vertical-align: middle;
        }
        .startdiv input[type="submit"]:hover, .startdiv input[type="button"]:hover {
            filter: brightness(0.95);
        }
        .divonline, .divunline {
            padding: 10px 15px;
            background: #f8fafc;
            border: 1px solid #e2e8f0;
            border-radius: 8px;
            text-align: center;
            transition: transform 0.2s, box-shadow 0.2s;
        }
        .divonline:hover, .divunline:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06);
            border-color: #cbd5e1;
        }
        .unlineflex {
            display: block;
            width: 100%;
            box-sizing: border-box;
        }
        /* 未签到名单：固定每行 10 列，单元格按可用宽度拉宽 */
        .unlinegrid {
            display: grid;
            grid-template-columns: repeat(10, minmax(0, 1fr));
            gap: 8px;
            width: 100%;
            box-sizing: border-box;
        }
        .unlinegrid > * {
            min-width: 0;
        }
        /* DataList 在 RepeatLayout=Flow 下每 RepeatColumns(10) 项会插入一个 <br> 分隔符；
           在 grid 容器中它会变成一个占位子项（空位），这里隐藏掉 */
        .unlinegrid br {
            display: none;
        }
        .unlinegrid .divunline {
            display: block;
            width: 100%;
            min-width: 0;
            max-width: 100%;
            max-height: none;
            margin: 0;
            box-sizing: border-box;
            text-align: center;
        }
        .unlinegrid .divunline .labelname {
            display: inline-block;
            max-width: 100%;
            vertical-align: bottom;
            overflow-wrap: break-word;
            word-wrap: break-word;
        }
        /* 未签到卡片学号：10 位学号在窄卡片里会溢出，缩小字号并保持单行、水平居中 */
        .unlinenum {
            display: block;
            width: 100%;
            max-width: 100%;
            text-align: center;
            font-size: 13px;
            line-height: 1.2;
            letter-spacing: -0.2px;
            white-space: nowrap;
        }
        /* 未签到卡片姓名：类名直接命中元素并加 !important，
           不依赖 .unlinegrid/.divunline 祖先链，避免被主题 .divunline .labelname(9px) 覆盖 */
        .unlinename {
            font-size: 16px !important;
        }
        .labelname {
            font-size: 16px;
            font-weight: 600;
            color: #0f172a;
        }
        .groupscore {
            font-size: 13px !important;
            color: #64748b;
        }
        .qf-help {
            display: inline-block;
            padding: 6px 16px;
            border-radius: 6px;
            font-size: 14px;
            font-weight: 600;
            text-decoration: none;
            background: #C8A200;
            border: 1px solid #B08E00;
            color: #fff;
        }
        .qf-help:hover { background: #B08E00; color: #fff; }
    </style>
    <%-- 必须放在上面的 <style> 之后：同权重时后加载者生效，
         否则本页旧的 .divonline/.labelname 规则会盖掉新卡片样式 --%>
    <link rel="stylesheet" type="text/css" href="../css/theme/teacher/start-card.css" />
    <div  class="placehold" >
    <div  class="startdiv">
        <div class="start-topline">
            <asp:Label ID="lblScheduleInfo" runat="server" ForeColor="Blue" CssClass="start-schedule"></asp:Label>
            <span id="weekendSelector" class="start-weekend">
                <asp:DropDownList ID="DDLWeekendDay" runat="server" Width="100px">
                    <asp:ListItem Value="1" Text="星期一"></asp:ListItem>
                    <asp:ListItem Value="2" Text="星期二"></asp:ListItem>
                    <asp:ListItem Value="3" Text="星期三"></asp:ListItem>
                    <asp:ListItem Value="4" Text="星期四"></asp:ListItem>
                    <asp:ListItem Value="5" Text="星期五" Selected="True"></asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="BtnWeekendSelect" runat="server" Text="确定" SkinID="BtnNormal"
                    onclick="BtnWeekendSelect_Click" BackColor="#9BCBFF" />
            </span>
            <span class="start-topline-spacer"></span>
            <asp:HyperLink ID="HLOverview" runat="server" NavigateUrl="~/help/05-overview.html"
                Target="_blank" ForeColor="Blue" Text="平台简要说明"
                ToolTip="打开平台简要说明" />
            <asp:HyperLink ID="HLHelp" runat="server" NavigateUrl="~/help/teacher-start.html"
                Target="_blank" CssClass="qf-help" Text="使用帮助"
                ToolTip="打开上课开始页操作说明" />
        </div>
        上课选择<asp:DropDownList ID="DDLgrade"
            runat="server"
            Width="120px" EnableTheming="True" AutoPostBack="True"
            onselectedindexchanged="DDLgrade_SelectedIndexChanged">
        </asp:DropDownList>
        年级<asp:DropDownList ID="DDLclass" runat="server" Width="120px"
            AutoPostBack="True" onselectedindexchanged="DDLclass_SelectedIndexChanged">
        </asp:DropDownList>
        班 <asp:DropDownList ID="DDLCid" runat="server" Width="180px"
            AutoPostBack="True" onselectedindexchanged="DDLCid_SelectedIndexChanged">
        </asp:DropDownList>
        &nbsp; <asp:Button ID="Btnset" runat="server" Text="上课"  SkinID="BtnNormal"
            onclick="Btnset_Click" ToolTip="设置上课班级登录密码" BackColor="#9BCBFF"  />
            &nbsp;&nbsp; <asp:Button ID="Btnstudent" runat="server" Text="模拟学生"  
            SkinID="BtnNormal" ToolTip="模拟本班级学生角色登录学生平台" 
            onclick="Btnstudent_Click" Enabled="False" BackColor="#9BCBFF" />&nbsp;&nbsp; <asp:Button OnClientClick="return SuiJiChouWen();"  ID="BtnChouWen" runat="server"  SkinID="BtnNormal"  BackColor="#9BCBFF" Text="随机抽问" />
                    &nbsp;&nbsp; <asp:Button ID="BtnClearChat" runat="server" Text="清空本课聊天记录" SkinID="BtnNormal" BackColor="#FFD9D9"
                        ToolTip="清空当前班级本次课（当前学案）的小组聊天记录，其他班级和其他学案不受影响"
                        onclick="BtnClearChat_Click" OnClientClick="return confirm('确定清空本班本次课的小组聊天记录吗？\n只影响当前班级当前学案，清空后不可恢复。');" />
                    &nbsp;&nbsp;
                    <asp:TextBox ID="TBpwd" runat="server"  ReadOnly="True" Width="60px" 
             SkinID="TextBoxNum"  BackColor="#E1FCE0" Height="20px" ></asp:TextBox>
        &nbsp;&nbsp;<asp:HyperLink ID="HLStuAsk" runat="server" BorderStyle="None" CssClass="textcenter20" Font-Underline="False" Target="_blank" Height="20px">学生提问</asp:HyperLink>
        &nbsp;&nbsp;<asp:HyperLink ID="HLrate" runat="server" BorderStyle="None" 
            CssClass="textcenter20" Font-Underline="False" Target="_blank" 
            Height="20px">学习进度</asp:HyperLink>
        &nbsp;&nbsp;<asp:HyperLink ID="HLworkshow" runat="server" BorderStyle="None" 
            CssClass="textcenter20" Font-Underline="False" Target="_blank" 
            Height="20px">作品展示</asp:HyperLink>
                    &nbsp;
                    &nbsp;<asp:HyperLink ID="HLtotal" runat="server" BorderStyle="None" 
            CssClass="textcenter20" Font-Underline="False" Target="_blank" 
            Height="20px">学习汇总</asp:HyperLink>
                    &nbsp;<asp:HyperLink ID="HLgauge" runat="server" BorderStyle="None" 
            CssClass="textcenter20" Font-Underline="False" Target="_blank" 
            Height="20px">课堂评价</asp:HyperLink>
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" style="display:none;" />
    </div>     
    <asp:Panel ID="PanelStuAsk" runat="server" Visible="false" CssClass="startdiv startdiv-tight">
            <div style="display:flex;align-items:center;gap:12px;margin-bottom:8px;">
                <b style="font-size:14px;">本节课学生提问</b>
                <asp:Label ID="LabelStuAskCount" runat="server" ForeColor="#2563eb"></asp:Label>
                <asp:LinkButton ID="LnkStuAskRefresh" runat="server" Text="刷新列表" OnClick="LnkStuAskRefresh_Click"></asp:LinkButton>
            </div>
            <asp:Label ID="LabelStuAskEmpty" runat="server" Text="本节课还没有学生提问。" ForeColor="#94a3b8" Visible="false"></asp:Label>
            <asp:Repeater ID="RptStuAsk" runat="server" OnItemCommand="RptStuAsk_ItemCommand">
                <ItemTemplate>
                    <div style="margin-bottom:10px;padding:10px 12px;background:#ffffff;border:1px solid #e2e8f0;border-radius:8px;">
                        <div style="margin-bottom:4px;">
                            <b><%# Server.HtmlEncode(Server.UrlDecode(Convert.ToString(Eval("Sqsname")))) %></b>
                            <span style="color:#94a3b8;font-size:12px;">&nbsp;<%# Server.HtmlEncode(Convert.ToString(Eval("Sqsnum"))) %></span>
                            <span style="color:#64748b;font-size:12px;">&nbsp;<%# Eval("Sqtime", "{0:MM-dd HH:mm}") %></span>
                            <span style="font-size:12px;">&nbsp;<%# Convert.ToString(Eval("Sqreply")).Length == 0 ? "<span style='color:#dc2626;'>未回复</span>" : "<span style='color:#059669;'>已回复</span>" %></span>
                        </div>
                        <div style="margin-bottom:6px;color:#0f172a;white-space:pre-wrap;"><%# Server.HtmlEncode(Convert.ToString(Eval("Sqcontent"))) %></div>
                        <asp:TextBox ID="TBReply" runat="server" TextMode="MultiLine" Rows="2" MaxLength="1000"
                            style="width:100%;box-sizing:border-box;" Text='<%# Eval("Sqreply") %>'></asp:TextBox>
                        <div style="margin-top:4px;">
                            <asp:LinkButton ID="LnkReply" runat="server" CommandName="Reply" CommandArgument='<%# Eval("Sqid") %>' Text="保存回复"></asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:Label ID="LabelStuAskMsg" runat="server" ForeColor="#dc2626"></asp:Label>
        </asp:Panel>
    <div class="startdiv startdiv-tight">
        <asp:DataList ID="DataListMenu" runat="server" RepeatLayout="Flow" 
            RepeatDirection="Horizontal"  onitemdatabound="DataListMenu_ItemDataBound" 
            DataKeyField="Lid" onitemcommand="DataListMenu_ItemCommand">
            <ItemTemplate>
                <asp:ImageButton ID="imgBtn" runat="server"  ImageUrl='<%# Eval("Limgurl") %>'  CommandArgument="Lid"   CommandName="H" />
                <asp:Label ID="lableTitle" runat="server" Text='<%# Eval("Ltitle") %>'></asp:Label>
                <asp:LinkButton ID="lnkPush" runat="server" CommandName="P" CommandArgument='<%# Eval("Lid") %>'
                    Text='<%# Convert.ToBoolean(Eval("Lpushed")) ? "推送中" : "推送" %>'
                    style="margin-right:14px;font-size:12px;text-decoration:underline;"
                    ToolTip="点击后让本班学生统一跳转到该栏目（仅上课中生效，可再次点击重新推送）"></asp:LinkButton>
                <asp:CheckBox ID="CheckBoxHide" Checked='<%# Eval("Lhide") %>' runat="server" Visible="false" />
            </ItemTemplate>
        </asp:DataList>
    </div>   
    <div  class="startdiv">
     <div  >
        &nbsp;<asp:Label ID="Labelnocolor" runat="server" 
             BackColor="#E8E8E8" Width="12px" 
             Height="12px" EnableViewState="False" ToolTip="没有作品"></asp:Label>
         &nbsp; 
         <asp:Label ID="Labelone" runat="server" BackColor="#B1D2FE" Width="12px" 
             Height="12px" EnableViewState="False" ToolTip="单个作品"></asp:Label>
&nbsp;
        <asp:Label ID="Labeltwo" runat="server" BackColor="#4F98FB" Width="12px" 
             Height="12px" EnableViewState="False" ToolTip="两个作品"></asp:Label>
&nbsp;
        <asp:Label ID="Labelthree" runat="server" BackColor="#CDE7CF" Width="12px" 
             Height="12px" EnableViewState="False" ToolTip="三个作品"></asp:Label>
             &nbsp;
        <asp:Label ID="Labelfour" runat="server" BackColor="#9BC47D" Width="12px" 
             Height="12px" EnableViewState="False" ToolTip="四个作品"></asp:Label>
             &nbsp;
        <asp:Label ID="Labelmore" runat="server" BackColor="#BCADE4" Width="12px" 
             Height="12px" EnableViewState="False" ToolTip="多个作品"></asp:Label>
         &nbsp;<asp:DropDownList ID="DDLWorkActivity" runat="server" AutoPostBack="True"
             Width="150px" ToolTip="选择活动后，签到名单只显示该活动的学生作品完成情况"
             onselectedindexchanged="DDLWorkActivity_SelectedIndexChanged">
         </asp:DropDownList>
         &nbsp;<asp:Label ID="Labelcount" runat="server" 
             Font-Names="Arial" EnableViewState="False"></asp:Label>
         今天已签到情况：<asp:Label ID="Labelsigin" runat="server" Width="60px"></asp:Label>位
</div>
        <%-- ═══ v62 / T5+T7：批量评价工具条（勾选卡片 → 选评语 → 调分值 → 应用累加） ═══ --%>
        <div class="scc-bar">
            <span class="scc-bar-tip">已选 <b><asp:Label ID="LabelpickCount" runat="server" Text="0"></asp:Label></b> 人</span>
            <asp:DropDownList ID="DDLquick" runat="server" CssClass="scc-bar-sel" onchange="sccQuickChanged(this)" ToolTip="快捷评语（取自「签到评价 → 计分设置」的加减分项）"></asp:DropDownList>
            <asp:HyperLink ID="HLscoreSettings" runat="server" NavigateUrl="~/teacher/scoresettings.aspx" Target="_blank"
                CssClass="scc-bar-btn scc-bar-ghost" style="display:inline-block;line-height:26px;text-decoration:none;"
                ToolTip="新增 / 修改 / 删除快捷评语（直接修改数据库）">管理快捷评语</asp:HyperLink>
            <span class="scc-numgroup" title="本次要加减的分值（默认 1，可填 2、3、-1…），会累加到原有表现分上">
                <button type="button" class="scc-step" onclick="sccStep(-1);return false;">&minus;</button>
                <asp:TextBox ID="TBquickScore" runat="server" Text="1" TextMode="Number" CssClass="scc-bar-num"
                    ToolTip="本次要加减的分值（默认 1，可填 2、3、-1…），会累加到原有表现分上"></asp:TextBox>
                <button type="button" class="scc-step" onclick="sccStep(1);return false;">+</button>
            </span>
            <asp:HiddenField ID="HFbatchToken" runat="server" />
            <asp:Button ID="BtnBatchApply" runat="server" Text="应用（累加）" CssClass="scc-bar-btn"
                onclick="BtnBatchApply_Click" />
            <asp:Button ID="BtnBatchUndo" runat="server" Text="撤销上次" CssClass="scc-bar-btn scc-bar-ghost"
                onclick="BtnBatchUndo_Click" ToolTip="把上一次「应用」的分值与评语原样退回去" />
            <asp:Button ID="BtnBatchClear" runat="server" Text="清空选择" CssClass="scc-bar-btn scc-bar-ghost"
                onclick="BtnBatchClear_Click" />
            <%-- v65：全选（所有学生卡；空位卡不选）。点卡片本身也能勾选 --%>
            <button type="button" class="scc-bar-btn scc-bar-ghost" onclick="sccPickAll(true);return false;"
                title="勾上当前名单里的全部学生（不含空机位）">全选</button>
            <%-- v70：自定义座位入口，样式与「列间距」一致 --%>
            <asp:HyperLink ID="HLzuowei" runat="server" Target="_blank"
                CssClass="scc-bar-btn scc-bar-ghost" style="display:inline-block;line-height:26px;text-decoration:none;"
                Text="自定义座位" ToolTip="按行×列自定义本班座位并拖拽排版，保存后在「环境视图」中按此排布显示" />
            <%-- v69：列间距（仅机房视图 / 环境视图可见） --%>
            <span runat="server" id="gapBtnBox" Visible="false">
                <button type="button" class="scc-bar-btn scc-bar-ghost" onclick="sccToggleGaps();return false;"
                    title="按数字调整某些列之间的留白，方便快速找到学生">列间距</button>
            </span>
            <%-- 学习通知：给已勾选的学生发布通知，并可查看已读 / 撤回 --%>
            <button type="button" class="scc-bar-btn" onclick="ntcOpenCompose();return false;"
                title="给已勾选的学生发布一条学习通知">发布通知</button>
            <button type="button" class="scc-bar-btn scc-bar-ghost" onclick="ntcOpenHistory();return false;"
                title="查看本班已发布通知的已读情况，可撤回">通知记录</button>
            <button type="button" class="scc-bar-btn" onclick="timerOpen();return false;"
                title="发起活动计时，学生端任意页面显示倒计时">活动计时</button>
            <asp:Label ID="LabelbatchMsg" runat="server" CssClass="scc-bar-msg"></asp:Label>
        </div>
        <%-- ═══ v69：列间距设置（数字输入，按班级 + 视图保存到 SeatColGap） ═══ --%>
        <div runat="server" id="gapPanelBox" class="scc-gappanel" Visible="false" style="display:none;">
            <div class="scc-gaphead">
                <span class="scc-gaphead-t">列间距：在默认间距之外再额外留白（0–60 px，0 = 不加宽）</span>
                <button type="button" class="scc-bar-btn scc-bar-ghost" onclick="sccResetGaps();return false;">全部归零</button>
                <asp:Button ID="BtnSaveGaps" runat="server" Text="保存列间距" CssClass="scc-bar-btn"
                    OnClientClick="sccCollectGaps();" onclick="BtnSaveGaps_Click" />
                <asp:Label ID="LabelgapMsg" runat="server" CssClass="scc-bar-msg"></asp:Label>
            </div>
            <div class="scc-gapwrap"><asp:Literal ID="LitGapInputs" runat="server"></asp:Literal></div>
            <asp:HiddenField ID="HFcolGaps" runat="server" />
        </div>

        <%-- v64：机房视图「每列全选」（列数由 sctm.Column 服务端给；非机房视图隐藏） --%>
        <div runat="server" id="colPickBar" class="scc-colbar" Visible="false">
            <asp:Literal ID="LitColPick" runat="server"></asp:Literal>
        </div>
        <%-- v69：列间距样式（服务端按保存值生成对应列 td 的 padding-right） --%>
        <asp:Literal ID="LitGapCss" runat="server"></asp:Literal>
        <%-- v62：外层包一层，便于给「学号排序·简洁视图」加 .mini 切换样式 --%>
        <div runat="server" id="gridWrap" class="scc-wrap">
        <asp:DataList ID="DLonline" runat="server" RepeatColumns="20" onitemdatabound="DLonline_ItemDataBound" 
            DataKeyField="Qid" onitemcommand="DLonline_ItemCommand" 
            HorizontalAlign="Center" CellSpacing="5">
                    <ItemTemplate>
                        <div runat="server" id="cardBox" class="divonline">
                            <div class="scc-r1">
                                <%-- v62 / T5：批量评价用勾选框（放在人名前，避免与右侧表现分胶囊重叠） --%>
                                <asp:CheckBox ID="CbPick" runat="server" CssClass="pick" />
                                <%-- 姓名前的作品数量色块：颜色由 DLonline_ItemDataBound 按 Qwork 写入 --%>
                                <asp:Label ID="Labelwk" runat="server" CssClass="wkdot" ToolTip="作品数量"></asp:Label>
                                <asp:Label ID="HyperSname" runat="server" Text='<%# Eval("Qname") %>' CssClass="labelname"></asp:Label>
                                <asp:HyperLink ID="Groupflag" runat="server" CssClass="grp">g</asp:HyperLink>
                                <asp:Label ID="Labelattitude" runat="server" Text='<%# Eval("Qattitude") %>' ToolTip="表现分" CssClass="att"></asp:Label>
                            </div>
                            <div class="scc-r2">
                                <span class="num-wrap"><asp:Label ID="Labelqnum" runat="server" Text='<%# Eval("Qnum") %>'></asp:Label></span>
                                <asp:Label ID="LabelQmachine" runat="server" Text='<%# Eval("QmachineShort") %>' ToolTip="座位号" CssClass="st"></asp:Label>
                            </div>
                            <div class="scc-r3">
                                <asp:Label ID="Labelcolor" runat="server" Text='<%# Eval("Qgscore") %>' ToolTip='<%# "组评语："+Eval("Qgroup") %>' CssClass="gs"></asp:Label>
                                <asp:Label ID="LabelWscore" runat="server" Text="" ToolTip="作业得分" CssClass="ws"></asp:Label>
                                <%-- v71：重新登录按钮放到「查看作品」得分右侧，避免与得分重叠 --%>
                                <asp:LinkButton ID="Lunlock" runat="server" CommandArgument="Qid" CommandName="UnLock" ToolTip="单击执行：让该学生重新登录！" CssClass="lockbtn"></asp:LinkButton>
                            </div>
                            <asp:Label ID="Labelwork" runat="server" Text='<%# Eval("Qwork") %>' Visible="false" ></asp:Label>
                            <asp:Label ID="Labelnote" runat="server" Text='<%# Eval("Qnote") %>' Visible="false"></asp:Label>
                            <asp:Label ID="LabelSleader" runat="server" Text='<%# Eval("Sleader") %>' Visible="false" ></asp:Label>
                            <asp:Label ID="LabelSgroup" runat="server" Text='<%# Eval("Sgroup") %>' Visible="false" ></asp:Label>
                            <asp:Label ID="LabelSgtitle" runat="server" Text='<%# Eval("Sgtitle") %>' Visible="false" ></asp:Label>
                        </div>
                    </ItemTemplate>

                </asp:DataList>
                <asp:Label ID="lblNoData" runat="server" Text="暂无学生登录,不能排序" Visible="false" style="color:Red"></asp:Label>   
        </div>
        <%-- ═══ v62 / T11：疑似换位置（只提示，不改任何数据） ═══ --%>
        <asp:Panel ID="PanelSeatWarn" runat="server" CssClass="scc-warn" Visible="false">
            <div class="scc-warn-h"><asp:Label ID="LabelwarnTitle" runat="server"></asp:Label></div>
            <div class="scc-warn-list"><asp:Literal ID="Litwarn" runat="server"></asp:Literal></div>
        </asp:Panel>
        <%-- ═══ v62 / T9：学号简洁视图说明行 + 未签到并入开关（按 v58 决定放在网格后面） ═══ --%>
        <div class="scc-mini-line">
            <span class="scc-mini-t">按学号排 · 简洁视图</span>
            <span class="scc-mini-hint">提示：学生框姓名上点击可以添加表现分，学生框右下评分区域点击可以跳转学生作品展示</span>
            <span class="scc-mini-n">已签到 <b><asp:Label ID="LabelminiOn" runat="server" Text="0"></asp:Label></b> 人 / 未签到 <b><asp:Label ID="LabelminiOff" runat="server" Text="0"></asp:Label></b> 人</span>
            <asp:CheckBox ID="ChkShowAbsent" runat="server" CssClass="scc-mini-chk"
                Text="未签到也排入名单" AutoPostBack="True"
                oncheckedchanged="ChkShowAbsent_CheckedChanged"
                ToolTip="勾选后未签到学生灰显并入同一名单，方便选人扣分；对未签到学生扣分时会先自动补一条签到记录（学生迟到登录后标记自动消失、分数保留）" />
        </div>
        <anthem:RadioButtonList ID="RBsort" runat="server" AutoPostBack="True" onselectedindexchanged="RBsort_SelectedIndexChanged" 
            RepeatDirection="Horizontal" RepeatLayout="Flow">
            <Items>
            <asp:ListItem Value="4">环境视图</asp:ListItem>
            <asp:ListItem Value="3" Selected="True">机房视图</asp:ListItem>
            <asp:ListItem Value="0">主机排序</asp:ListItem>
            <asp:ListItem Value="1">学号排序</asp:ListItem>
            <asp:ListItem Value="2">小组排序</asp:ListItem>
            </Items>
        </anthem:RadioButtonList>&nbsp;
        &nbsp;&nbsp; <asp:ImageButton ID="Btnrefresh" runat="server" onclick="Btnrefresh_Click" Enabled="True"
            ImageUrl="~/images/refresh.gif" />
     <br />
     <anthem:CheckBox ID="CheckBoxScratch" runat="server" 
            Text="编程控制" AutoPostBack="True" 
            ToolTip="提示：编程开关控制，选中表示可以进入编程页面" 
            oncheckedchanged="CheckBoxScratch_CheckedChanged" />
     <anthem:CheckBox ID="CheckBoxRgauge" runat="server" 
            Text="作品互评" AutoPostBack="True" 
            oncheckedchanged="CheckBoxRgauge_CheckedChanged" 
            ToolTip="提示：作品互评控制，选中表示开启" />
     <anthem:CheckBox ID="CheckBoxRlevel" runat="server" 
            Text="分数/等级" AutoPostBack="True" 
            oncheckedchanged="CheckBoxRlevel_CheckedChanged" 
            ToolTip="提示：学生页面的学分分值和学分等级的切换，选中显示ABCD等第" />
        <anthem:CheckBox ID="CheckBoxip" runat="server" 
            Text="固定IP登录" AutoPostBack="True" 
            oncheckedchanged="CheckBoxip_CheckedChanged" 
            ToolTip="提示：学生首次登录后锁定当前IP，后续只能从该IP登录。可通过座位管理功能调整固定IP。" />
     <anthem:CheckBox ID="CheckBoxPass" runat="server" 
            Text="闯关模式" AutoPostBack="True" 
            oncheckedchanged="CheckBoxPass_CheckedChanged" 
            ToolTip="提示：当前学案活动依次完成后解锁下一个活动！" />
     <anthem:CheckBox ID="CheckBoxOpen" runat="server" 
            Text="快速模式" AutoPostBack="True" 
            oncheckedchanged="CheckBoxOpen_CheckedChanged" 
            ToolTip="提示：本班学生登录后，直接进入当前学案学案导航！" />
        <anthem:CheckBox ID="CheckBoxNavPos" runat="server" 
            Text="导航栏目" AutoPostBack="True" 
            oncheckedchanged="CheckBoxNavPos_CheckedChanged" 
            ToolTip="提示：选中表示学生导航活动栏目固定在活动内容左侧（悬浮跟随，不随滚动消失）；未选表示导航栏目在顶部！" />
        <anthem:CheckBox ID="CheckBoxPwd" runat="server" 
            Text="班级密码" AutoPostBack="True" 
            oncheckedchanged="CheckBoxPwd_CheckedChanged" 
            ToolTip="提示：选中表示公开显示班级密码，未选表示隐藏班级密码！" />
        <anthem:CheckBox ID="CheckBoxLogin" runat="server" 
            Text="个人模式" AutoPostBack="True" 
            ToolTip="提示：选中表示允许本班单独个人模式登录，未选表示使用后台统一模式登录！" 
            oncheckedchanged="CheckBoxLogin_CheckedChanged" />
        <anthem:CheckBox ID="CheckBoxPreClassCheck" runat="server" 
            Text="课前检查" AutoPostBack="True" 
            oncheckedchanged="CheckBoxPreClassCheck_CheckedChanged" 
            ToolTip="提示：选中表示启用课前检查模式，学生登录后直接进入sub.aspx页面，不跳转到课程页面！" />
        &nbsp;<asp:HyperLink ID="HLCheck" runat="server" NavigateUrl="~/teacher/checkaudit.aspx" Target="_blank"
            ToolTip="查看本节提交、逐项审核、设备台账" CssClass="textcenter20" Font-Underline="False">课前检查审核</asp:HyperLink>
        &nbsp;<asp:HyperLink ID="HLLeader" runat="server" NavigateUrl="~/student/leadercheck.aspx" Target="_blank"
            ToolTip="组长课后设备检查（需用组长账号登录）" CssClass="textcenter20" Font-Underline="False">组长检查页</asp:HyperLink>
        <anthem:CheckBox ID="CheckBoxLeaderCheck" runat="server" 
            Text="组长检查" AutoPostBack="True" 
            oncheckedchanged="CheckBoxLeaderCheck_CheckedChanged" 
            ToolTip="提示：选中表示学生导航中显示「组长检查」入口（仅组长可见并可填写），未选表示关闭组长检查；设置同步到本人所有任教班级。" />
        <anthem:CheckBox ID="chkTypingEnabled" runat="server" Text="打字宝典" 
            AutoPostBack="true" OnCheckedChanged="chkTypingEnabled_CheckedChanged" 
            ToolTip="提示：选中表示学生导航中显示打字宝典链接，未选表示隐藏打字宝典链接！" />
        <anthem:CheckBox ID="CheckBoxGames" runat="server" 
            Text="游戏开关" AutoPostBack="True" 
            oncheckedchanged="CheckBoxGames_CheckedChanged" 
            ToolTip="提示：选中表示启用游戏功能，未选表示禁用游戏功能！" />
        <anthem:CheckBox ID="CheckBoxStuAsk" runat="server" 
            Text="问题提问" AutoPostBack="True" 
            oncheckedchanged="CheckBoxStuAsk_CheckedChanged" 
            ToolTip="提示：选中表示学生学案页右下角显示「我有问题」浮窗，未选表示隐藏该浮窗！" />
        <anthem:CheckBox ID="CheckBoxGroupChat" runat="server" 
            Text="小组讨论" AutoPostBack="True" 
            oncheckedchanged="CheckBoxGroupChat_CheckedChanged" 
            ToolTip="提示：选中表示启用小组讨论功能，未选表示禁用小组讨论功能！" />
        &nbsp;<asp:HyperLink ID="HLChatManage" runat="server" Target="_blank"
            NavigateUrl="~/teacher/chatmanage.aspx" ToolTip="管理小组讨论聊天室"
            CssClass="textcenter20" Font-Underline="False">聊天管理</asp:HyperLink>
        <anthem:CheckBox ID="CheckBoxAIChat" runat="server" 
            Text="AI助手" AutoPostBack="True" 
            oncheckedchanged="CheckBoxAIChat_CheckedChanged" 
            ToolTip="提示：选中表示学生页面显示右下角 AI 助手机器人，未选表示隐藏该机器人！" />
        <anthem:CheckBox ID="chkSummaryEnabled" runat="server" Text="学习汇总"
            AutoPostBack="true" OnCheckedChanged="chkSummaryEnabled_CheckedChanged" 
            ToolTip="提示：选中表示学生导航中显示学习汇总链接，未选表示隐藏该链接！" />
        <anthem:CheckBox ID="chkHonorsEnabled" runat="server" Text="荣誉榜" 
            AutoPostBack="true" OnCheckedChanged="chkHonorsEnabled_CheckedChanged" 
            ToolTip="提示：选中表示学生导航中显示荣誉榜链接，未选表示隐藏该链接！" />
        <anthem:CheckBox ID="CheckBoxStudentPanel" runat="server" Text="学生面板" 
            AutoPostBack="True" 
            oncheckedchanged="CheckBoxStudentPanel_CheckedChanged" 
            ToolTip="提示：此功能还在开发中，学生上交作用中的操作面板功能暂未开发完成，建议不要勾选" />
        <anthem:CheckBox ID="CheckBoxPointGame" runat="server" Text="游戏中心"
            AutoPostBack="True"
            oncheckedchanged="CheckBoxPointGame_CheckedChanged"
            ToolTip="提示：选中表示学生顶栏显示「游戏中心」入口，未选表示隐藏该入口！" />
        <anthem:CheckBox ID="CheckBoxPointMine" runat="server" Text="我的积分"
            AutoPostBack="True"
            oncheckedchanged="CheckBoxPointMine_CheckedChanged"
            ToolTip="提示：选中表示学生顶栏显示「我的积分」入口，未选表示隐藏该入口！" />
        <anthem:CheckBox ID="CheckBoxShowScore" runat="server" Text="已学显分"
            AutoPostBack="True"
            oncheckedchanged="CheckBoxShowScore_CheckedChanged"
            ToolTip="提示：选中表示学生「我的信息」页「已学学案」的学习进度显示作品分值，未选表示显示彩色进度块！" />


     </div>
        <div class="startdiv startdiv-tight">
            今天未签到情况：<asp:Label ID="Labelsigno" runat="server" Width="60px"></asp:Label>位
        <div class="unlineflex" style="margin-top:6px;">
        <asp:DataList ID="DLnotline" runat="server" RepeatColumns="10" 
            RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="unlinegrid" onitemdatabound="DLnotline_ItemDataBound" 
                HorizontalAlign="Center" CellSpacing="1">
                    <ItemTemplate>
                        <div class="divunline"> 
                            <div><asp:Label ID="LabelNnum" runat="server" Text='<%# Eval("Snum") %>' CssClass="unlinenum"></asp:Label></div>                                                  
                            <div><asp:Label ID="lbQname" runat="server" Text='<%# Eval("Sname") %>' CssClass="labelname unlinename"></asp:Label>                            
                             </div>  
                            <div>
                            <asp:Label ID="LabelSscore" runat="server" Text='<%# Eval("Sscore") %>' Width="30px" ToolTip="总学分"></asp:Label>

                            </div>
                        </div>
                    </ItemTemplate>
                </asp:DataList>
        </div>
        </div>
        <asp:Label ID="Labelfresh" runat="server" Font-Names="Arial"></asp:Label> 
        <br />
        <asp:DropDownList ID="DDLhouse" runat="server" style="min-width:150px; width:auto;"
            AutoPostBack="True" onselectedindexchanged="DDLhouse_SelectedIndexChanged">
        </asp:DropDownList>
        <asp:HyperLink ID="HyperLinkSeat" runat="server" Target="_blank" >座位表</asp:HyperLink>
        &nbsp;

        &nbsp;&nbsp;<asp:CheckBox ID="CheckBoxShare" runat="server"
            Text="网盘开关" AutoPostBack="True" 
            oncheckedchanged="CheckBoxShare_CheckedChanged" 
            ToolTip="提示：选中表示网盘启用，未选表示网盘禁用！设置同步到本人所有任教班级。" />
       <asp:CheckBox ID="CheckBoxGroupShare" runat="server"
            Text="小组网盘" AutoPostBack="True"
            oncheckedchanged="CheckBoxGroupShare_CheckedChanged"
            ToolTip="提示：选中表示小组网盘启用（前提为前面的网盘开关启用），未选表示小组网盘禁用！设置同步到本人所有任教班级。" />

        <anthem:CheckBox ID="CheckBoxRegister" runat="server"
            Text="登记确认" Checked="false" AutoPostBack="True"
            oncheckedchanged="CheckBoxRegister_CheckedChanged"
            ToolTip="提示：选中表示弹出登记确认窗口，未选表示不弹出确认窗口但仍记录上课内容！" />

        &nbsp;&nbsp; <asp:HyperLink ID="HylkDiskstu" runat="server" 
            ImageUrl="~/images/disksmallstu.gif" Target="_blank" 
            ToolTip="查看学生网盘存档情况"></asp:HyperLink>
        &nbsp;&nbsp; <asp:HyperLink ID="HylkDiskGroup" runat="server" 
            ImageUrl="~/images/disksmall.gif" Target="_blank" ToolTip="查看小组网盘存档情况"></asp:HyperLink>
        <br />     
        <div  class="startdiv">
        <div style="margin:auto; text-align:left; position: relative;">           
            已学学案：<br />
            <asp:DataList ID="DLdonekc" runat="server" ForeColor="Black"
                    RepeatDirection="Horizontal" RepeatLayout="Flow" CellPadding="0"  
                CellSpacing="0" DataKeyField="Cid" 
                onitemdatabound="DLdonekc_ItemDataBound" >
                    <ItemTemplate>
                    <div class="doneksdiv"> 
                        <div><asp:HyperLink ID="ks" runat="server"  Text='<%# Eval("Cks") %>' 
                         ToolTip='<%# Eval("Ctitle") %>' CssClass="donekc"></asp:HyperLink></div>
                        <div><asp:Label ID="wk" runat="server" ToolTip="作品总数"></asp:Label></div>
                        </div>
                    </ItemTemplate>
                </asp:DataList>
            <br /><br />未学学案：<br />
            <asp:DataList ID="DLnewkc" runat="server" ForeColor="Black" 
                    RepeatDirection="Horizontal" RepeatLayout="Flow" CellPadding="0"  
                CellSpacing="0" onitemdatabound="DLnewkc_ItemDataBound" 
                onitemcommand="DLnewkc_ItemCommand" DataKeyField="Cid" >
                    <ItemTemplate>
                    <div class="doneksdiv">
                        <div><asp:HyperLink ID="ks" runat="server" Text='<%# Eval("Cks") %>' 
                         ToolTip='<%# Eval("Ctitle") %>' CssClass="newkc"></asp:HyperLink></div>
                        <div><asp:CheckBox ID="Ck" runat="server" Checked='<%# Eval("Cpublish") %>' Enabled="False" /></div>
                            <div> <asp:ImageButton runat="server"  ID="PubSet" 
                             CommandArgument="Cid" CommandName="P" ImageUrl="~/images/cardsmall.gif" /><br />
                            </div>
                            </div>
                    </ItemTemplate>
                </asp:DataList>
        </div>
        </div>       
        <br />
        <br />
        <div class="startdiv">
         <br />
        <asp:Button ID="BtnaAllQuit" runat="server" Text="全班下线"  SkinID="BtnSmall"
            onclick="BtnaAllQuit_Click" Visible="True" EnableViewState="False" />
        <%-- v66：下课 = 取消上课状态（机房释放）+ 全班下线 --%>
        <asp:Button ID="BtnEndClass" runat="server" Text="下课" SkinID="BtnSmall"
            onclick="BtnEndClass_Click" Visible="True" EnableViewState="False"
            ToolTip="结束本节课：取消「正在上课」状态（机房可重新选班）+ 全班下线" />
        <br />
        <asp:Label ID="LabelToday" runat="server" 
            ToolTip="*服务器日期校准：作品、签到日期以此为准*" Font-Bold="False"  ></asp:Label>
        <br />
        </div>
        <%-- ═══ 学习通知：发布 / 已读统计 / 撤回 / 通知记录 ═══ --%>
        <style type="text/css">
            .ntc-mask {
                position: fixed; inset: 0; z-index: 3000; display: none;
                align-items: center; justify-content: center; padding: 18px;
                background: rgba(15, 23, 42, 0.5); backdrop-filter: blur(3px);
            }
            .ntc-mask.show { display: flex; }
            .ntc-card {
                width: 100%; max-width: 520px; max-height: 88vh; overflow: hidden;
                background: #fff; border-radius: 18px;
                box-shadow: 0 30px 60px -20px rgba(15, 23, 42, 0.5);
                display: flex; flex-direction: column; animation: ntcPop 0.18s ease-out;
            }
            .ntc-card-wide { max-width: 720px; }
            @keyframes ntcPop { from { opacity: 0; transform: translateY(10px) scale(0.98); } to { opacity: 1; transform: none; } }
            .ntc-head {
                display: flex; align-items: center; gap: 12px; padding: 16px 18px;
                background: linear-gradient(120deg, #4f46e5, #6366f1); color: #fff;
            }
            .ntc-head-main { display: flex; align-items: center; gap: 12px; min-width: 0; }
            .ntc-bell {
                width: 38px; height: 38px; border-radius: 12px; flex-shrink: 0;
                background: rgba(255, 255, 255, 0.18);
                display: flex; align-items: center; justify-content: center;
            }
            .ntc-bell svg { width: 20px; height: 20px; }
            .ntc-title { font-size: 16px; font-weight: 800; }
            .ntc-sub { font-size: 12px; color: rgba(255, 255, 255, 0.85); margin-top: 2px; }
            .ntc-sub b { color: #fff; }
            .ntc-x {
                margin-left: auto; width: 32px; height: 32px; border-radius: 10px; border: 0;
                background: rgba(255, 255, 255, 0.16); color: #fff; font-size: 20px; line-height: 1;
                cursor: pointer;
            }
            .ntc-x:hover { background: rgba(255, 255, 255, 0.3); }
            #ntcCompose, #ntcResult { padding: 18px; }
            .ntc-textarea {
                width: 100%; box-sizing: border-box; min-height: 120px; resize: vertical;
                padding: 12px 14px; font-size: 14px; line-height: 1.7; color: #1e293b;
                background: #f8fafc; border: 1px solid #cbd5e1; border-radius: 12px;
                outline: none; font-family: inherit;
                transition: border-color 0.18s, box-shadow 0.18s, background 0.18s;
            }
            .ntc-textarea:focus {
                border-color: #6366f1; background: #fff;
                box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.15);
            }
            .ntc-count { text-align: right; font-size: 12px; color: #94a3b8; margin-top: 6px; }
            .ntc-input {
                width: 100%; box-sizing: border-box; margin-bottom: 10px; padding: 10px 14px;
                font-size: 14px; color: #1e293b; background: #f8fafc; border: 1px solid #cbd5e1;
                border-radius: 12px; outline: none; font-family: inherit;
                transition: border-color 0.18s, box-shadow 0.18s, background 0.18s;
            }
            .ntc-input:focus {
                border-color: #6366f1; background: #fff;
                box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.15);
            }
            .ntc-float-row {
                display: flex; align-items: center; gap: 8px; margin-top: 10px;
                font-size: 13px; font-weight: 700; color: #334155; cursor: pointer; user-select: none;
            }
            .ntc-float-row input { width: 16px; height: 16px; accent-color: #4f46e5; cursor: pointer; }
            .ntc-float-pos { display: flex; align-items: center; gap: 8px; margin-top: 8px; font-size: 13px; color: #475569; }
            .ntc-pos-btn {
                padding: 4px 12px; border-radius: 8px; border: 1px solid #cbd5e1;
                background: #f8fafc; color: #475569; font-size: 12px; font-weight: 700; cursor: pointer;
            }
            .ntc-pos-btn.active { background: #eef2ff; border-color: #818cf8; color: #4338ca; }
            .ntc-level { display: flex; align-items: center; gap: 8px; flex-wrap: wrap; margin-bottom: 10px; font-size: 13px; color: #475569; }
            .ntc-level-label { font-weight: 700; color: #334155; }
            .ntc-level-label b { color: #ef4444; }
            .ntc-lv {
                display: inline-flex; align-items: center; gap: 6px; padding: 5px 12px; border-radius: 999px;
                border: 1px solid #e2e8f0; background: #f8fafc; cursor: pointer;
                font-size: 13px; font-weight: 700; color: #475569; user-select: none;
            }
            .ntc-lv input { display: none; }
            .ntc-lv::before { content: ''; width: 8px; height: 8px; border-radius: 50%; background: #cbd5e1; }
            .ntc-lv.lv1::before { background: #22c55e; }
            .ntc-lv.lv2::before { background: #f59e0b; }
            .ntc-lv.lv3::before { background: #ef4444; }
            .ntc-lv.lv1.active { background: #ecfdf5; border-color: #34d399; color: #15803d; }
            .ntc-lv.lv2.active { background: #fffbeb; border-color: #fbbf24; color: #b45309; }
            .ntc-lv.lv3.active { background: #fef2f2; border-color: #f87171; color: #b91c1c; }
            .ntc-err { color: #dc2626; font-size: 13px; margin-top: 8px; min-height: 18px; }
            .ntc-actions { display: flex; justify-content: flex-end; gap: 10px; margin-top: 14px; }
            .ntc-btn {
                padding: 8px 20px; border-radius: 10px; border: 0; cursor: pointer;
                font-size: 14px; font-weight: 700;
                transition: filter 0.18s, background 0.18s;
            }
            .ntc-btn.primary {
                color: #fff; background: linear-gradient(135deg, #4f46e5, #6366f1);
                box-shadow: 0 8px 18px -8px rgba(79, 70, 229, 0.7);
            }
            .ntc-btn.primary:hover { filter: brightness(1.06); }
            .ntc-btn.ghost { color: #475569; background: #f1f5f9; border: 1px solid #e2e8f0; }
            .ntc-btn.ghost:hover { background: #e2e8f0; }
            .ntc-btn.danger { color: #fff; background: #ef4444; }
            .ntc-btn.danger:hover { filter: brightness(1.05); }
            .ntc-btn:disabled { opacity: 0.6; cursor: not-allowed; }
            .ntc-result-top {
                display: flex; align-items: center; justify-content: space-between; gap: 12px;
                padding: 12px 14px; background: #f0fdf4; border: 1px solid #bbf7d0; border-radius: 12px;
            }
            .ntc-ok { display: flex; align-items: center; gap: 8px; color: #15803d; font-weight: 800; font-size: 14px; }
            .ntc-ok svg { width: 18px; height: 18px; }
            .ntc-stat { font-size: 13px; color: #475569; }
            .ntc-stat b { font-size: 20px; color: #4f46e5; }
            .ntc-unread-label { margin-top: 14px; font-size: 13px; font-weight: 700; color: #334155; }
            .ntc-unread-label span { color: #94a3b8; font-weight: 600; }
            .ntc-unread { margin-top: 6px; max-height: 120px; overflow-y: auto; display: flex; flex-wrap: wrap; gap: 6px; }
            .ntc-chip {
                font-size: 12px; color: #475569; background: #f1f5f9;
                border: 1px solid #e2e8f0; padding: 2px 8px; border-radius: 999px;
            }
            .ntc-muted { font-size: 13px; color: #94a3b8; }
            .ntc-his-body { padding: 8px 18px 18px; overflow-y: auto; }
            .ntc-his-item { display: flex; gap: 12px; align-items: flex-start; padding: 12px 0; border-bottom: 1px dashed #e2e8f0; }
            .ntc-his-item:last-child { border-bottom: 0; }
            .ntc-his-main { min-width: 0; flex: 1; cursor: pointer; }
            .ntc-his-main:hover .ntc-his-content { color: #4338ca; }
            .ntc-his-hint { font-size: 12px; font-weight: 600; color: #4f46e5; margin-top: 4px; }
            .ntc-his-content { font-size: 14px; color: #1e293b; line-height: 1.6; white-space: pre-wrap; word-break: break-word; }
            .ntc-his-meta { font-size: 12px; color: #94a3b8; margin-top: 4px; }
            .ntc-revoked { color: #ef4444; font-weight: 700; }
            .ntc-mini {
                padding: 4px 12px; border-radius: 8px; border: 1px solid #fecaca;
                background: #fef2f2; color: #dc2626; font-size: 12px; font-weight: 700; cursor: pointer;
            }
            .ntc-mini:hover { background: #fee2e2; }
            .ntc-mini:disabled { opacity: 0.6; cursor: not-allowed; }
            .ntc-empty { padding: 30px 0; text-align: center; color: #94a3b8; font-size: 13px; }
        </style>

        <div id="ntcMask" class="ntc-mask" onclick="ntcMaskClick(event, 'ntcMask')">
            <div class="ntc-card" role="dialog" aria-modal="true">
                <div class="ntc-head">
                    <div class="ntc-head-main">
                        <div class="ntc-bell">
                            <svg fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                                    d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9" />
                            </svg>
                        </div>
                        <div>
                            <div class="ntc-title" id="ntcTitle">发布学习通知</div>
                            <div class="ntc-sub" id="ntcSub">将发送给已勾选的学生</div>
                        </div>
                    </div>
                    <button type="button" class="ntc-x" onclick="ntcClose()" aria-label="关闭">&times;</button>
                </div>
                <div id="ntcCompose">
                    <div class="ntc-level" id="ntcLevelBox">
                        <span class="ntc-level-label">通知级别 <b>*</b></span>
                        <label class="ntc-lv lv1" data-level="1">
                            <input type="radio" name="ntcLevel" value="1" onchange="ntcSetLevel(1)" />绿色任务
                        </label>
                        <label class="ntc-lv lv2" data-level="2">
                            <input type="radio" name="ntcLevel" value="2" onchange="ntcSetLevel(2)" />黄色提醒
                        </label>
                        <label class="ntc-lv lv3" data-level="3">
                            <input type="radio" name="ntcLevel" value="3" onchange="ntcSetLevel(3)" />红色警告
                        </label>
                    </div>
                    <asp:TextBox ID="TBNoticeTitle" runat="server" MaxLength="100" CssClass="ntc-input"
                        placeholder="通知标题（选填），例如：今日作品提交提醒"></asp:TextBox>
                    <asp:TextBox ID="TBNoticeContent" runat="server" TextMode="MultiLine" Rows="5" MaxLength="500"
                        CssClass="ntc-textarea" placeholder="输入通知内容，例如：请在放学前提交作品，并完成小组互评。"></asp:TextBox>
                    <div class="ntc-count"><span id="ntcLen">0</span> / 500</div>
                    <label class="ntc-float-row">
                        <input type="checkbox" id="ntcFloatChk" onchange="ntcToggleFloat()" />
                        <span>是否悬浮学生页面</span>
                    </label>
                    <div class="ntc-float-pos" id="ntcFloatPos" style="display:none;">
                        <span>悬浮位置：</span>
                        <button type="button" class="ntc-pos-btn" id="ntcPosTop" onclick="ntcSetPos('top');return false;">顶部中间</button>
                        <button type="button" class="ntc-pos-btn active" id="ntcPosBottom" onclick="ntcSetPos('bottom');return false;">底部中间</button>
                    </div>
                    <div class="ntc-err" id="ntcErr"></div>
                    <div class="ntc-actions">
                        <button type="button" class="ntc-btn ghost" onclick="ntcClose()">取消</button>
                        <button type="button" class="ntc-btn primary" id="ntcSendBtn" onclick="ntcSend()">发布通知</button>
                        <button type="button" class="ntc-btn danger" id="ntcStopBtn" style="display:none;" onclick="ntcStopFloat()">停止</button>
                    </div>
                </div>
                <div id="ntcResult" style="display:none;">
                    <div class="ntc-result-top">
                        <div class="ntc-ok">
                            <svg fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.4" d="M5 13l4 4L19 7" />
                            </svg>
                            通知已发布
                        </div>
                        <div class="ntc-stat"><b id="ntcRead">0</b> / <span id="ntcTotal">0</span> 人已读</div>
                    </div>
                    <div class="ntc-unread-label">未读名单 <span id="ntcUnreadCount"></span></div>
                    <div class="ntc-unread" id="ntcUnread"></div>
                    <div class="ntc-err" id="ntcResultMsg"></div>
                    <div class="ntc-actions">
                        <button type="button" class="ntc-btn ghost" onclick="ntcClose()">关闭</button>
                        <button type="button" class="ntc-btn danger" id="ntcRevokeBtn" onclick="ntcRevoke()">撤回通知</button>
                    </div>
                </div>
            </div>
        </div>

        <div id="ntcHistoryMask" class="ntc-mask" onclick="ntcMaskClick(event, 'ntcHistoryMask')">
            <div class="ntc-card ntc-card-wide" role="dialog" aria-modal="true">
                <div class="ntc-head">
                    <div class="ntc-head-main">
                        <div class="ntc-bell">
                            <svg fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                                    d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-6 8h6m-6 4h4" />
                            </svg>
                        </div>
                        <div>
                            <div class="ntc-title">通知记录</div>
                            <div class="ntc-sub">本班最近发布的学习通知，可查看已读并撤回</div>
                        </div>
                    </div>
                    <button type="button" class="ntc-x" onclick="ntcCloseHistory()" aria-label="关闭">&times;</button>
                </div>
                <div id="ntcHisBody" class="ntc-his-body">加载中…</div>
            </div>
        </div>
        <asp:HiddenField ID="HFnoticeToken" runat="server" />

        <%-- ═══ 活动计时：发起、暂停、继续、停止 ═══ --%>
        <style type="text/css">
            .tm-mask {
                position: fixed; inset: 0; z-index: 3100; display: none;
                align-items: center; justify-content: center; padding: 18px;
                background: rgba(15, 23, 42, 0.5); backdrop-filter: blur(3px);
            }
            .tm-mask.show { display: flex; }
            .tm-card {
                width: 100%; max-width: 480px; max-height: 90vh; overflow: hidden;
                background: #fff; border-radius: 18px;
                box-shadow: 0 30px 60px -20px rgba(15, 23, 42, 0.5);
                display: flex; flex-direction: column; animation: ntcPop 0.18s ease-out;
            }
            .tm-head {
                display: flex; align-items: center; gap: 12px; padding: 16px 18px;
                background: linear-gradient(120deg, #0ea5e9, #4f46e5); color: #fff;
            }
            .tm-icon {
                width: 38px; height: 38px; border-radius: 12px; flex-shrink: 0;
                background: rgba(255, 255, 255, 0.18);
                display: flex; align-items: center; justify-content: center;
            }
            .tm-icon svg { width: 20px; height: 20px; }
            .tm-title { font-size: 16px; font-weight: 800; }
            .tm-sub { font-size: 12px; color: rgba(255, 255, 255, 0.86); margin-top: 2px; }
            .tm-x {
                margin-left: auto; width: 32px; height: 32px; border-radius: 10px; border: 0;
                background: rgba(255, 255, 255, 0.16); color: #fff; font-size: 20px; line-height: 1;
                cursor: pointer;
            }
            .tm-x:hover { background: rgba(255, 255, 255, 0.3); }
            .tm-body { padding: 18px; overflow-y: auto; }
            .tm-label { display: block; font-size: 13px; font-weight: 700; color: #334155; margin: 0 0 8px; }
            .tm-label + .tm-input { margin-bottom: 16px; }
            .tm-input {
                width: 100%; box-sizing: border-box; padding: 10px 12px; font-size: 14px;
                color: #1e293b; background: #f8fafc; border: 1px solid #cbd5e1; border-radius: 10px;
                outline: none; font-family: inherit; transition: border-color 0.18s, box-shadow 0.18s, background 0.18s;
            }
            .tm-input:focus {
                border-color: #6366f1; background: #fff;
                box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.15);
            }
            .tm-presets { display: flex; gap: 8px; flex-wrap: wrap; margin-bottom: 14px; }
            .tm-preset {
                flex: 1; min-width: 74px; padding: 9px 8px; border-radius: 10px; cursor: pointer;
                font-size: 13px; font-weight: 700; color: #475569;
                background: #f1f5f9; border: 1px solid #e2e8f0;
                transition: all 0.18s ease;
            }
            .tm-preset:hover { background: #e2e8f0; }
            .tm-preset.active {
                color: #fff; border-color: transparent;
                background: linear-gradient(135deg, #4f46e5, #6366f1);
                box-shadow: 0 8px 18px -8px rgba(79, 70, 229, 0.7);
            }
            .tm-custom {
                display: flex; align-items: center; gap: 6px; flex-wrap: wrap;
                font-size: 13px; color: #475569; margin-bottom: 6px;
            }
            .tm-custom input {
                width: 64px; padding: 7px 8px; text-align: center; font-size: 14px;
                color: #1e293b; background: #f8fafc; border: 1px solid #cbd5e1;
                border-radius: 8px; outline: none;
            }
            .tm-custom input:focus { border-color: #6366f1; background: #fff; }
            .tm-err { color: #dc2626; font-size: 13px; margin-top: 10px; min-height: 18px; }
            .tm-actions { display: flex; justify-content: flex-end; gap: 10px; margin-top: 14px; flex-wrap: wrap; }
            .tm-btn {
                padding: 8px 20px; border-radius: 10px; border: 0; cursor: pointer;
                font-size: 14px; font-weight: 700; transition: filter 0.18s, background 0.18s;
            }
            .tm-btn.primary {
                color: #fff; background: linear-gradient(135deg, #4f46e5, #6366f1);
                box-shadow: 0 8px 18px -8px rgba(79, 70, 229, 0.7);
            }
            .tm-btn.primary:hover { filter: brightness(1.06); }
            .tm-btn.ghost { color: #475569; background: #f1f5f9; border: 1px solid #e2e8f0; }
            .tm-btn.ghost:hover { background: #e2e8f0; }
            .tm-btn.warning { color: #fff; background: #f59e0b; }
            .tm-btn.warning:hover { filter: brightness(1.05); }
            .tm-btn.danger { color: #fff; background: #ef4444; }
            .tm-btn.danger:hover { filter: brightness(1.05); }
            .tm-btn:disabled { opacity: 0.6; cursor: not-allowed; }
            .tm-run-title { font-size: 14px; font-weight: 700; color: #475569; text-align: center; }
            .tm-run-time {
                font-size: 52px; font-weight: 800; color: #1e293b; text-align: center;
                letter-spacing: 2px; margin: 6px 0 2px; font-variant-numeric: tabular-nums;
            }
            .tm-run-status { text-align: center; font-size: 13px; font-weight: 700; color: #4f46e5; }
            .tm-run-bar {
                height: 6px; border-radius: 999px; background: #e2e8f0;
                overflow: hidden; margin: 14px 0 4px;
            }
            .tm-run-fill {
                height: 100%; width: 100%; border-radius: 999px;
                background: linear-gradient(90deg, #3b82f6, #6366f1);
                transition: width 0.4s linear;
            }
            .tm-running.ended .tm-run-time { color: #dc2626; animation: tmPulse 1s ease-in-out infinite; }
            .tm-running.ended .tm-run-status { color: #dc2626; }
            .tm-running.ended .tm-run-fill { background: #ef4444; }
            @keyframes tmPulse { 0%, 100% { opacity: 1; } 50% { opacity: 0.55; } }
            .tm-running.paused .tm-run-status { color: #f59e0b; }
            .tm-running.paused .tm-run-fill { background: #f59e0b; }
        </style>

        <div id="timerMask" class="tm-mask" onclick="timerMaskClick(event)">
            <div class="tm-card" role="dialog" aria-modal="true">
                <div class="tm-head">
                    <div class="tm-icon">
                        <svg fill="none" stroke="currentColor" viewBox="0 0 24 24">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                                d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
                        </svg>
                    </div>
                    <div>
                        <div class="tm-title">活动计时</div>
                        <div class="tm-sub">学生端任意页面同步显示倒计时</div>
                    </div>
                    <button type="button" class="tm-x" onclick="timerClose()" aria-label="关闭">&times;</button>
                </div>

                <div id="tmCompose" class="tm-body">
                    <label class="tm-label" for="tmTitleInput">计时标题</label>
                    <input type="text" id="tmTitleInput" class="tm-input" maxlength="50" value="活动计时" placeholder="例如：作品制作" />

                    <label class="tm-label">选择时长</label>
                    <div class="tm-presets">
                        <button type="button" class="tm-preset" onclick="timerPick(1,0,this)">1 分钟</button>
                        <button type="button" class="tm-preset" onclick="timerPick(2,0,this)">2 分钟</button>
                        <button type="button" class="tm-preset" onclick="timerPick(3,0,this)">3 分钟</button>
                        <button type="button" class="tm-preset" onclick="timerPick(5,0,this)">5 分钟</button>
                    </div>
                    <div class="tm-custom">
                        <span>自定义</span>
                        <input type="number" id="tmMin" min="0" max="120" value="0" oninput="timerClearPreset()" />
                        <span>分</span>
                        <input type="number" id="tmSec" min="0" max="59" value="0" oninput="timerClearPreset()" />
                        <span>秒</span>
                    </div>
                    <div class="tm-err" id="tmErr"></div>
                    <div class="tm-actions">
                        <button type="button" class="tm-btn ghost" onclick="timerClose()">取消</button>
                        <button type="button" class="tm-btn primary" id="tmStartBtn" onclick="timerStart()">开始计时</button>
                    </div>
                </div>

                <div id="tmRunning" class="tm-body" style="display:none;">
                    <div class="tm-running" id="tmRunBox" style="border-radius:14px;background:#f8fafc;border:1px solid #e8eef7;padding:16px;">
                        <div class="tm-run-title" id="tmRunTitle">活动计时</div>
                        <div class="tm-run-time" id="tmRunTime">00:00</div>
                        <div class="tm-run-status" id="tmRunStatus">进行中</div>
                        <div class="tm-run-bar"><div class="tm-run-fill" id="tmRunFill"></div></div>
                    </div>
                    <div class="tm-actions">
                        <button type="button" class="tm-btn ghost" onclick="timerRestart()">重新计时</button>
                        <button type="button" class="tm-btn warning" id="tmPauseBtn" onclick="timerPause()">暂停</button>
                        <button type="button" class="tm-btn primary" id="tmResumeBtn" onclick="timerResume()" style="display:none;">继续</button>
                        <button type="button" class="tm-btn danger" id="tmStopBtn" onclick="timerStop()">停止</button>
                    </div>
                    <div class="tm-err" id="tmRunMsg"></div>
                </div>
            </div>
        </div>

        <script type="text/javascript">
            // ═══ 活动计时：教师端控制面板 ═══
            var timerState = null;
            var timerTickTimer = null;
            var timerPollTimer = null;
            var timerLastKey = '';

            function timerOpen() {
                document.getElementById('tmCompose').style.display = 'block';
                document.getElementById('tmRunning').style.display = 'none';
                document.getElementById('tmErr').innerHTML = '';
                document.getElementById('tmRunMsg').innerHTML = '';
                document.getElementById('timerMask').className = 'tm-mask show';
                timerFetch();
            }

            function timerClose() {
                document.getElementById('timerMask').className = 'tm-mask';
                timerStopLocal();
            }

            function timerMaskClick(ev) {
                if (ev && ev.target && ev.target.id === 'timerMask') { timerClose(); }
            }

            function timerPick(min, sec, btn) {
                document.getElementById('tmMin').value = min;
                document.getElementById('tmSec').value = sec;
                var btns = document.querySelectorAll('.tm-preset');
                for (var i = 0; i < btns.length; i++) { btns[i].className = 'tm-preset'; }
                if (btn) { btn.className = 'tm-preset active'; }
            }

            function timerClearPreset() {
                var btns = document.querySelectorAll('.tm-preset');
                for (var i = 0; i < btns.length; i++) { btns[i].className = 'tm-preset'; }
            }

            function timerStopLocal() {
                if (timerTickTimer) { clearInterval(timerTickTimer); timerTickTimer = null; }
                if (timerPollTimer) { clearInterval(timerPollTimer); timerPollTimer = null; }
                timerLastKey = '';
            }

            function timerStartLocal() {
                timerStopLocal();
                timerTickTimer = setInterval(timerRender, 500);
                timerPollTimer = setInterval(timerFetch, 30000);
                timerRender();
            }

            function timerFetch() {
                var gradeEl = document.getElementById('<%= DDLgrade.ClientID %>');
                var classEl = document.getElementById('<%= DDLclass.ClientID %>');
                if (!gradeEl || !classEl) { return; }
                var t0 = new Date().getTime();
                var xhr = new XMLHttpRequest();
                xhr.open('GET', 'TimerHandler.ashx?action=state&grade=' + encodeURIComponent(gradeEl.value)
                    + '&class=' + encodeURIComponent(classEl.value) + '&t=' + t0, true);
                xhr.onreadystatechange = function () {
                    if (xhr.readyState !== 4 || xhr.status !== 200) { return; }
                    var data = null;
                    try { data = JSON.parse(xhr.responseText); } catch (e) { return; }
                    if (!data || data.code !== 1) {
                        document.getElementById('tmErr').innerHTML = (data && data.msg) ? data.msg : '读取计时状态失败';
                        return;
                    }
                    if (data.active) {
                        var t1 = new Date().getTime();
                        data.offset = data.serverNowMs - Math.round((t0 + t1) / 2);
                        timerApply(data);
                    } else {
                        timerShowCompose();
                    }
                };
                xhr.send();
            }

            function timerApply(data) {
                timerState = data;
                document.getElementById('tmCompose').style.display = 'none';
                document.getElementById('tmRunning').style.display = 'block';
                document.getElementById('tmRunMsg').innerHTML = '';
                timerStartLocal();
            }

            function timerShowCompose() {
                timerState = null;
                timerStopLocal();
                document.getElementById('tmCompose').style.display = 'block';
                document.getElementById('tmRunning').style.display = 'none';
            }

            function timerRemainMs() {
                if (!timerState || !timerState.active) { return 0; }
                if (timerState.status === 2) { return Math.max(0, timerState.remainMs || 0); }
                if (timerState.status === 1) {
                    return Math.max(0, (timerState.endTimeMs || 0) - (Date.now() + (timerState.offset || 0)));
                }
                return 0;
            }

            function timerFormat(seconds) {
                if (seconds < 0) { seconds = 0; }
                var h = Math.floor(seconds / 3600);
                var m = Math.floor((seconds % 3600) / 60);
                var s = seconds % 60;
                if (h > 0) {
                    return h + ':' + (m < 10 ? '0' : '') + m + ':' + (s < 10 ? '0' : '') + s;
                }
                return (m < 10 ? '0' : '') + m + ':' + (s < 10 ? '0' : '') + s;
            }

            function timerRender() {
                if (!timerState || !timerState.active) { return; }
                var remain = timerRemainMs();
                var totalSec = Math.ceil(remain / 1000);
                var ended = totalSec <= 0;
                var paused = timerState.status === 2 && !ended;
                var timeText = timerFormat(totalSec);
                var statusText = ended ? '时间到' : (paused ? '已暂停' : '进行中');
                var durationMs = (timerState.duration || 0) * 1000;
                var barPct = durationMs > 0 ? Math.max(0, Math.min(100, remain / durationMs * 100)) : 0;

                var key = timeText + '|' + statusText + '|' + Math.round(barPct);
                if (key === timerLastKey) { return; }
                timerLastKey = key;

                document.getElementById('tmRunTitle').innerHTML = timerEsc(timerState.title || '活动计时');
                document.getElementById('tmRunTime').innerHTML = timeText;
                document.getElementById('tmRunStatus').innerHTML = statusText;
                document.getElementById('tmRunFill').style.width = barPct.toFixed(2) + '%';

                var box = document.getElementById('tmRunBox');
                box.className = 'tm-running' + (paused ? ' paused' : '') + (ended ? ' ended' : '');

                var pauseBtn = document.getElementById('tmPauseBtn');
                var resumeBtn = document.getElementById('tmResumeBtn');
                var stopBtn = document.getElementById('tmStopBtn');
                if (paused) {
                    pauseBtn.style.display = 'none';
                    resumeBtn.style.display = 'inline-block';
                } else if (ended) {
                    pauseBtn.style.display = 'none';
                    resumeBtn.style.display = 'none';
                } else {
                    pauseBtn.style.display = 'inline-block';
                    pauseBtn.disabled = false;
                    resumeBtn.style.display = 'none';
                }
                stopBtn.style.display = 'inline-block';
            }

            function timerEsc(s) {
                return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
                    return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
                });
            }

            function timerStart() {
                var title = (document.getElementById('tmTitleInput').value || '').trim();
                var min = parseInt(document.getElementById('tmMin').value, 10);
                var sec = parseInt(document.getElementById('tmSec').value, 10);
                if (isNaN(min)) { min = 0; }
                if (isNaN(sec)) { sec = 0; }
                var duration = min * 60 + sec;
                var err = document.getElementById('tmErr');
                if (duration < 5) { err.innerHTML = '计时时长至少 5 秒'; return; }
                if (duration > 7200) { err.innerHTML = '计时时长不能超过 2 小时'; return; }

                var gradeEl = document.getElementById('<%= DDLgrade.ClientID %>');
                var classEl = document.getElementById('<%= DDLclass.ClientID %>');
                var btn = document.getElementById('tmStartBtn');
                btn.disabled = true;
                btn.innerHTML = '开始中…';
                err.innerHTML = '';

                var body = 'title=' + encodeURIComponent(title)
                    + '&duration=' + duration
                    + '&grade=' + encodeURIComponent(gradeEl ? gradeEl.value : '')
                    + '&class=' + encodeURIComponent(classEl ? classEl.value : '');

                var t0 = new Date().getTime();
                var xhr = new XMLHttpRequest();
                xhr.open('POST', 'TimerHandler.ashx?action=start&t=' + t0, true);
                xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded; charset=UTF-8');
                xhr.onreadystatechange = function () {
                    if (xhr.readyState !== 4) { return; }
                    btn.disabled = false;
                    btn.innerHTML = '开始计时';
                    var data = null;
                    try { data = JSON.parse(xhr.responseText); } catch (e) { data = null; }
                    if (xhr.status !== 200 || !data) { err.innerHTML = '开始失败，请检查网络后重试'; return; }
                    if (data.code !== 1) { err.innerHTML = data.msg || '开始失败'; return; }
                    if (data.active) {
                        var t1 = new Date().getTime();
                        data.offset = data.serverNowMs - Math.round((t0 + t1) / 2);
                        timerApply(data);
                    }
                };
                xhr.send(body);
            }

            function timerControl(action) {
                if (!timerState || !timerState.tid) { return; }
                var gradeEl = document.getElementById('<%= DDLgrade.ClientID %>');
                var classEl = document.getElementById('<%= DDLclass.ClientID %>');
                var msg = document.getElementById('tmRunMsg');
                msg.innerHTML = '';
                var t0 = new Date().getTime();
                var xhr = new XMLHttpRequest();
                xhr.open('POST', 'TimerHandler.ashx?action=' + action + '&t=' + t0, true);
                xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded; charset=UTF-8');
                xhr.onreadystatechange = function () {
                    if (xhr.readyState !== 4) { return; }
                    var data = null;
                    try { data = JSON.parse(xhr.responseText); } catch (e) { data = null; }
                    if (xhr.status !== 200 || !data || data.code !== 1) {
                        msg.innerHTML = (data && data.msg) ? data.msg : '操作失败，请稍后重试';
                        return;
                    }
                    if (data.active) {
                        var t1 = new Date().getTime();
                        data.offset = data.serverNowMs - Math.round((t0 + t1) / 2);
                        timerApply(data);
                    } else {
                        timerShowCompose();
                    }
                };
                xhr.send('tid=' + timerState.tid
                    + '&grade=' + encodeURIComponent(gradeEl ? gradeEl.value : '')
                    + '&class=' + encodeURIComponent(classEl ? classEl.value : ''));
            }

            function timerPause() { timerControl('pause'); }
            function timerResume() { timerControl('resume'); }

            function timerStop() {
                if (!timerState || !timerState.tid) { return; }
                if (!confirm('确定停止活动计时吗？学生端倒计时将消失。')) { return; }
                timerControl('stop');
            }

            function timerRestart() {
                timerState = null;
                timerStopLocal();
                document.getElementById('tmRunning').style.display = 'none';
                document.getElementById('tmCompose').style.display = 'block';
                document.getElementById('tmRunMsg').innerHTML = '';
            }
        </script>

        <script src="../js/jquery-1.8.2.min.js" type="text/javascript"></script>
        <link href="../js/tooltip.css" rel="stylesheet" type="text/css" />
        <script src="../js/spanToolTip.js" type="text/javascript"></script>
        <link href="../css/attitude-modal.css" rel="stylesheet" type="text/css" />
        <script src="../js/attitude-modal.js?v=65" type="text/javascript"></script>
        
        <script type ="text/javascript" >
            function myrefresh() {
                document.getElementById("<%= Btnrefresh.ClientID %>").click();
            }
            setTimeout("myrefresh()", 120000); //指定120秒刷新一次            

             function notsg(n, g, m) {
                var urlsg ="../teacher/notsign.aspx?nnum=" +n + "&ngrade=" +g + "&qname=" + m;
                var w = 460, h = 640;
                var l = Math.max(0, Math.round((screen.width - w) / 2));
                var t = Math.max(0, Math.round((screen.height - h) / 2));
                window.open(urlsg, 'notsignwin', 'width=' + w + ',height=' + h + ',left=' + l + ',top=' + t + ',resizable=yes,scrollbars=yes');
            }
            // attitude() 和 attitudegroup() 由 attitude-modal.js 提供
            //随机抽问
            function SuiJiChouWen() {
           
                // 获取所有在线学生的div元素
                var studentDivs = Array.from(document.getElementsByClassName('divonline')).filter(container => container.querySelector(`.labelname`))
                if (studentDivs.length > 0) {
                    
                    // 随机选择一个学生
                    var randomIndex = Math.floor(Math.random() * studentDivs.length);
                    var selectedStudent = studentDivs[randomIndex];
                    
                    // 移除之前的选中样式
                    for (var i = 0; i < studentDivs.length; i++) {
                        studentDivs[i].style.backgroundColor = '';
                    }
                   
                    // 高亮显示选中的学生
                    selectedStudent.style.backgroundColor = '#FFFF99';

                    // 获取学生姓名
                    var labelName=selectedStudent.querySelector('.labelname');
                    if(labelName){
                        alert(labelName.innerText)
                    }                 
   
                } else {
                    alert('当前没有在线学生可以抽问！');
                }
                return false;
            }
        </script>
</div>
    <script type="text/javascript">
        // v63：选中快捷评语 → 数字框自动填成这条评语的分值；两侧按钮可一步步调
        function sccQuickChanged(sel) {
            // 选项值为「分值|名称」，取竖线前的分值
            var v = parseInt(String(sel.value).split('|')[0], 10);
            if (!isNaN(v) && v !== 0) { sccSetScore(v); }
        }
        function sccSetScore(v) {
            var el = document.getElementById('<%= TBquickScore.ClientID %>');
            if (el) { el.value = v; }
        }
        function sccStep(d) {
            var el = document.getElementById('<%= TBquickScore.ClientID %>');
            if (!el) { return; }
            var v = parseInt(el.value, 10);
            if (isNaN(v)) { v = 0; }
            v += d;
            if (v < -99) { v = -99; }
            if (v > 99) { v = 99; }
            el.value = v;
        }

        // ═══ v64/v65：机房视图「每列全选」+ 点卡片选中 ═══
        // 卡片按行优先渲染，第 n 张卡的列号 = n % 列数（id 末尾就是 n）
        // 空位卡（.empty）不参与勾选，学生卡才勾。
        function sccFindCard(el) {
            while (el && el.className !== undefined && ('' + el.className).indexOf('divonline') < 0) {
                el = el.parentNode;
            }
            return el;
        }
        function sccIsEmptyCard(card) {
            return !!card && ('' + card.className).indexOf('empty') >= 0;
        }
        function sccCols() {
            var bar = document.getElementById('<%= colPickBar.ClientID %>');
            if (!bar || !bar.getAttribute('data-cols')) { return 0; }
            return parseInt(bar.getAttribute('data-cols'), 10) || 0;
        }
        function sccItems() {
            var out = [];
            var boxes = document.querySelectorAll('input[id*="CbPick"]');
            for (var i = 0; i < boxes.length; i++) {
                var card = sccFindCard(boxes[i]);
                if (!card || sccIsEmptyCard(card)) { continue; }
                var id = boxes[i].id || '';
                var pos = id.lastIndexOf('_');
                var idx = pos < 0 ? -1 : parseInt(id.substring(pos + 1), 10);
                out.push({ box: boxes[i], card: card, idx: isNaN(idx) ? -1 : idx });
            }
            return out;
        }
        function sccSetPicked(card, on) {
            if (!card) { return; }
            if (on) {
                if (('' + card.className).indexOf('picked') < 0) { card.className = card.className + ' picked'; }
            } else {
                card.className = ('' + card.className).replace(/\s*picked/g, '');
            }
        }
        function sccPickCol(col, cols, cb) {
            var on = cb ? cb.checked : true;
            var items = sccItems();
            for (var i = 0; i < items.length; i++) {
                if (items[i].idx < 0 || (items[i].idx % cols) !== col) { continue; }
                items[i].box.checked = on;
                sccSetPicked(items[i].card, on);
            }
            sccSyncColBar();
            sccSyncPickCount();
        }
        function sccPickAll(on) {
            var items = sccItems();
            for (var i = 0; i < items.length; i++) {
                items[i].box.checked = on;
                sccSetPicked(items[i].card, on);
            }
            sccSyncColBar();
            sccSyncPickCount();
        }
        // 点卡片 = 选中/取消（姓名、组图标、踢下线按钮各自处理，不触发选中）
        function sccToggleCard(card, ev) {
            var cb = card.querySelector ? card.querySelector('input[id*="CbPick"]') : null;
            if (!cb) { return; }
            var t = (ev && ev.target) ? ev.target : null;
            var tag = t && t.tagName ? ('' + t.tagName).toUpperCase() : '';
            if (tag === 'INPUT') {                 // 直接点了小方框：浏览器已经切换，这里只同步样式
                sccSetPicked(card, cb.checked);
                sccSyncColBar();
                sccSyncPickCount();
                return;
            }
            cb.checked = !cb.checked;
            sccSetPicked(card, cb.checked);
            sccSyncColBar();
            sccSyncPickCount();
        }
        // 列头复选框：全选/全不选切换后，列内若还有人没勾 → 半选状态
        function sccSyncColBar() {
            var cols = sccCols();
            if (cols <= 0) { return; }
            var bar = document.getElementById('<%= colPickBar.ClientID %>');
            var total = [], hit = [];
            for (var c = 0; c < cols; c++) { total[c] = 0; hit[c] = 0; }
            var items = sccItems();
            for (var i = 0; i < items.length; i++) {
                if (items[i].idx < 0) { continue; }
                var col = items[i].idx % cols;
                total[col]++;
                if (items[i].box.checked) { hit[col]++; }
            }
            var cbs = bar.querySelectorAll('input[type="checkbox"]');
            for (var k = 0; k < cbs.length; k++) {
                if (k >= cols) { break; }
                cbs[k].checked = total[k] > 0 && hit[k] === total[k];
                cbs[k].indeterminate = hit[k] > 0 && hit[k] < total[k];
                var lab = cbs[k].parentNode;
                if (lab) { lab.className = (hit[k] > 0) ? 'colpick on' : 'colpick'; }
            }
        }
        // 勾选变化后本地同步「已选 N 人」（不麻烦服务器）
        function sccSyncPickCount() {
            var items = sccItems();
            var n = 0;
            for (var i = 0; i < items.length; i++) {
                if (items[i].box.checked) { n++; }
            }
            var lab = document.getElementById('<%= LabelpickCount.ClientID %>');
            if (lab) { lab.innerHTML = n; }
        }

        // ═══ v69：列间距（机房 / 环境视图）——纯数字输入，保存时交给服务端 ═══
        function sccToggleGaps() {
            var p = document.getElementById('<%= gapPanelBox.ClientID %>');
            if (!p) { return false; }
            p.style.display = (p.style.display === 'none' ? 'block' : 'none');
            return false;
        }
        function sccGapInputs() {
            var p = document.getElementById('<%= gapPanelBox.ClientID %>');
            if (!p) { return []; }
            return p.getElementsByTagName('input');
        }
        // 把每个数字框的值按顺序拼成 CSV 写进 HFcolGaps（点击保存前执行）
        function sccCollectGaps() {
            var hf = document.getElementById('<%= HFcolGaps.ClientID %>');
            if (!hf) { return; }
            var ins = sccGapInputs();
            var out = [];
            for (var i = 0; i < ins.length; i++) {
                if (('' + ins[i].type).toLowerCase() !== 'number') { continue; }
                var v = parseInt(ins[i].value, 10);
                if (isNaN(v) || v < 0) { v = 0; }
                if (v > 60) { v = 60; }
                out.push(v);
            }
            hf.value = out.join(',');
        }
        function sccResetGaps() {
            var ins = sccGapInputs();
            for (var i = 0; i < ins.length; i++) {
                if (('' + ins[i].type).toLowerCase() === 'number') { ins[i].value = 0; }
            }
            sccCollectGaps();
            return false;
        }
    </script>

    <script type="text/javascript">
        // ═══ 学习通知：发布给已勾选学生 / 已读统计 / 撤回 / 通知记录 ═══
        var ntcNid = 0;
        var ntcFloatOn = false;
        var ntcFloatPos = 'bottom';
        var ntcLevel = 0;

        function ntcEsc(s) {
            return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
                return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
            });
        }

        function ntcCheckedNums() {
            var out = [];
            var items = sccItems();
            for (var i = 0; i < items.length; i++) {
                if (!items[i].box || !items[i].box.checked) { continue; }
                var lab = items[i].card ? items[i].card.querySelector('[id*="Labelqnum"]') : null;
                var num = lab ? (lab.innerText || lab.textContent || '') : '';
                num = String(num).replace(/\s/g, '');
                if (num) { out.push(num); }
            }
            return out;
        }

        function ntcUpdateLen() {
            var ta = document.getElementById('<%= TBNoticeContent.ClientID %>');
            var len = document.getElementById('ntcLen');
            if (ta && len) { len.innerHTML = (ta.value || '').length; }
        }

        // 是否悬浮学生页面：勾选后显示顶部 / 底部位置选择（默认底部中间）
        function ntcToggleFloat() {
            var chk = document.getElementById('ntcFloatChk');
            ntcFloatOn = !!(chk && chk.checked);
            document.getElementById('ntcFloatPos').style.display = ntcFloatOn ? 'flex' : 'none';
            var stopBtn = document.getElementById('ntcStopBtn');
            if (stopBtn) { stopBtn.style.display = ntcFloatOn ? 'inline-block' : 'none'; }
        }

        function ntcSetPos(p) {
            ntcFloatPos = p === 'top' ? 'top' : 'bottom';
            document.getElementById('ntcPosTop').className = 'ntc-pos-btn' + (ntcFloatPos === 'top' ? ' active' : '');
            document.getElementById('ntcPosBottom').className = 'ntc-pos-btn' + (ntcFloatPos === 'bottom' ? ' active' : '');
        }

        // 通知级别（必选）：1=绿色任务、2=黄色提醒、3=红色警告
        function ntcSetLevel(v) {
            ntcLevel = (v === 2 || v === 3) ? v : 1;
            var box = document.getElementById('ntcLevelBox');
            if (!box) { return; }
            var labels = box.getElementsByTagName('label');
            for (var i = 0; i < labels.length; i++) {
                var lv = parseInt(labels[i].getAttribute('data-level'), 10);
                labels[i].className = 'ntc-lv lv' + lv + (lv === ntcLevel ? ' active' : '');
            }
            var radios = box.getElementsByTagName('input');
            for (var j = 0; j < radios.length; j++) {
                radios[j].checked = parseInt(radios[j].value, 10) === ntcLevel;
            }
        }

        function ntcClearLevel() {
            ntcLevel = 0;
            var box = document.getElementById('ntcLevelBox');
            if (!box) { return; }
            var labels = box.getElementsByTagName('label');
            for (var i = 0; i < labels.length; i++) {
                var lv = parseInt(labels[i].getAttribute('data-level'), 10);
                labels[i].className = 'ntc-lv lv' + lv;
            }
            var radios = box.getElementsByTagName('input');
            for (var j = 0; j < radios.length; j++) { radios[j].checked = false; }
        }

        function ntcResetFloat() {
            ntcFloatOn = false;
            ntcFloatPos = 'bottom';
            var chk = document.getElementById('ntcFloatChk');
            if (chk) { chk.checked = false; }
            var box = document.getElementById('ntcFloatPos');
            if (box) { box.style.display = 'none'; }
            var stopBtn = document.getElementById('ntcStopBtn');
            if (stopBtn) { stopBtn.style.display = 'none'; }
            ntcSetPos('bottom');
        }

        // 回显本班正在悬浮的通知：有则填回标题、内容、悬浮位置，并显示红色「停止」
        function ntcLoadActiveFloat() {
            var gradeEl = document.getElementById('<%= DDLgrade.ClientID %>');
            var classEl = document.getElementById('<%= DDLclass.ClientID %>');
            var xhr = new XMLHttpRequest();
            xhr.open('GET', 'NoticeHandler.ashx?action=currentfloat&grade=' + encodeURIComponent(gradeEl ? gradeEl.value : '')
                + '&class=' + encodeURIComponent(classEl ? classEl.value : '') + '&t=' + new Date().getTime(), true);
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4 || xhr.status !== 200) { return; }
                var data = null;
                try { data = JSON.parse(xhr.responseText); } catch (e) { return; }
                if (!data || data.code !== 1 || !data.has) { return; }

                var ta = document.getElementById('<%= TBNoticeContent.ClientID %>');
                var tb = document.getElementById('<%= TBNoticeTitle.ClientID %>');
                if (ta) { ta.value = data.content || ''; }
                if (tb) { tb.value = data.title || ''; }
                ntcUpdateLen();
                var chk = document.getElementById('ntcFloatChk');
                if (chk) { chk.checked = true; }
                ntcFloatOn = true;
                document.getElementById('ntcFloatPos').style.display = 'flex';
                ntcSetPos(data.pos === 'top' ? 'top' : 'bottom');
                ntcSetLevel(parseInt(data.level, 10) || 1);
                var stopBtn = document.getElementById('ntcStopBtn');
                if (stopBtn) { stopBtn.style.display = 'inline-block'; }
            };
            xhr.send();
        }

        // 停止本班学生页面上正在悬浮的通知
        function ntcStopFloat() {
            if (!confirm('停止后学生页面上的悬浮通知会立即消失，确定停止吗？')) { return; }
            var gradeEl = document.getElementById('<%= DDLgrade.ClientID %>');
            var classEl = document.getElementById('<%= DDLclass.ClientID %>');
            var body = 'grade=' + encodeURIComponent(gradeEl ? gradeEl.value : '')
                + '&class=' + encodeURIComponent(classEl ? classEl.value : '');
            var xhr = new XMLHttpRequest();
            xhr.open('POST', 'NoticeHandler.ashx?action=stopfloat&t=' + new Date().getTime(), true);
            xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded; charset=UTF-8');
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4) { return; }
                var data = null;
                try { data = JSON.parse(xhr.responseText); } catch (e) { data = null; }
                if (xhr.status === 200 && data && data.code === 1) {
                    alert('已停止悬浮通知');
                    var taStop = document.getElementById('<%= TBNoticeContent.ClientID %>');
                    var tbStop = document.getElementById('<%= TBNoticeTitle.ClientID %>');
                    if (taStop) { taStop.value = ''; }
                    if (tbStop) { tbStop.value = ''; }
                    ntcUpdateLen();
                    ntcResetFloat();
                    ntcClearLevel();
                } else {
                    alert((data && data.msg) ? data.msg : '停止失败，请稍后重试');
                }
            };
            xhr.send(body);
        }

        function ntcOpenCompose() {
            var nums = ntcCheckedNums();
            if (nums.length === 0) {
                alert('请先勾选要接收通知的学生');
                return;
            }
            document.getElementById('ntcTitle').innerHTML = '发布学习通知';
            document.getElementById('ntcSub').innerHTML = '将发送给已勾选的 <b>' + nums.length + '</b> 名学生';
            document.getElementById('ntcCompose').style.display = 'block';
            document.getElementById('ntcResult').style.display = 'none';
            document.getElementById('ntcErr').innerHTML = '';
            document.getElementById('ntcResultMsg').innerHTML = '';
            var ta = document.getElementById('<%= TBNoticeContent.ClientID %>');
            if (ta) { ta.value = ''; }
            var tb = document.getElementById('<%= TBNoticeTitle.ClientID %>');
            if (tb) { tb.value = ''; }
            ntcResetFloat();
            ntcClearLevel();
            ntcUpdateLen();
            document.getElementById('ntcMask').className = 'ntc-mask show';
            // 若本班已有正在悬浮的通知，回显其内容并显示「停止」
            ntcLoadActiveFloat();
            if (ta) { setTimeout(function () { try { ta.focus(); } catch (e) { } }, 50); }
        }

        function ntcClose() {
            document.getElementById('ntcMask').className = 'ntc-mask';
        }

        function ntcCloseHistory() {
            document.getElementById('ntcHistoryMask').className = 'ntc-mask';
        }

        function ntcMaskClick(ev, id) {
            if (ev && ev.target && ev.target.id === id) {
                if (id === 'ntcMask') { ntcClose(); } else { ntcCloseHistory(); }
            }
        }

        function ntcSend() {
            var ta = document.getElementById('<%= TBNoticeContent.ClientID %>');
            var content = ta ? (ta.value || '').replace(/^\s+|\s+$/g, '') : '';
            var err = document.getElementById('ntcErr');
            if (!content) {
                err.innerHTML = '请输入通知内容';
                return;
            }
            if (!ntcLevel) {
                err.innerHTML = '请选择通知级别（绿色任务 / 黄色提醒 / 红色警告）';
                return;
            }
            var nums = ntcCheckedNums();
            if (nums.length === 0) {
                err.innerHTML = '请先勾选要接收通知的学生';
                return;
            }

            var gradeEl = document.getElementById('<%= DDLgrade.ClientID %>');
            var classEl = document.getElementById('<%= DDLclass.ClientID %>');
            var tokenEl = document.getElementById('<%= HFnoticeToken.ClientID %>');
            var btn = document.getElementById('ntcSendBtn');
            btn.disabled = true;
            btn.innerHTML = '发布中…';
            err.innerHTML = '';

            var body = 'content=' + encodeURIComponent(content)
                + '&title=' + encodeURIComponent((function () {
                    var tb = document.getElementById('<%= TBNoticeTitle.ClientID %>');
                    return tb ? String(tb.value || '').replace(/^\s+|\s+$/g, '') : '';
                })())
                + '&float=' + (ntcFloatOn ? '1' : '0')
                + '&pos=' + encodeURIComponent(ntcFloatPos)
                + '&level=' + ntcLevel
                + '&grade=' + encodeURIComponent(gradeEl ? gradeEl.value : '')
                + '&class=' + encodeURIComponent(classEl ? classEl.value : '')
                + '&snums=' + encodeURIComponent(nums.join(','))
                + '&token=' + encodeURIComponent(tokenEl ? tokenEl.value : '');

            var xhr = new XMLHttpRequest();
            xhr.open('POST', 'NoticeHandler.ashx?action=send&t=' + new Date().getTime(), true);
            xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded; charset=UTF-8');
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4) { return; }
                btn.disabled = false;
                btn.innerHTML = '发布通知';
                var data = null;
                try { data = JSON.parse(xhr.responseText); } catch (e) { data = null; }
                if (xhr.status !== 200 || !data) {
                    err.innerHTML = '发布失败，请检查网络后重试';
                    return;
                }
                if (data.code !== 1) {
                    err.innerHTML = data.msg || '发布失败';
                    return;
                }
                if (tokenEl && data.token) { tokenEl.value = data.token; }
                ntcNid = data.nid;
                document.getElementById('ntcCompose').style.display = 'none';
                document.getElementById('ntcResult').style.display = 'block';
                document.getElementById('ntcTitle').innerHTML = '通知已发布';
                document.getElementById('ntcSub').innerHTML = ntcFloatOn
                    ? '学生页面已显示悬浮通知（' + (ntcFloatPos === 'top' ? '顶部中间' : '底部中间') + '），再次点「发布通知」可看到本条内容，点红色「停止」才会消失'
                    : '学生打开「学习通知」后即可看到';
                document.getElementById('ntcRevokeBtn').disabled = false;
                document.getElementById('ntcRevokeBtn').innerHTML = '撤回通知';
                document.getElementById('ntcResultMsg').innerHTML = '';
                if (ntcFloatOn) {
                    // 悬浮通知：保留标题 / 内容 / 勾选状态，重新打开弹窗仍显示这条内容，直到点「停止」
                    var chkKeep = document.getElementById('ntcFloatChk');
                    if (chkKeep) { chkKeep.checked = true; }
                    document.getElementById('ntcFloatPos').style.display = 'flex';
                    var stopKeep = document.getElementById('ntcStopBtn');
                    if (stopKeep) { stopKeep.style.display = 'inline-block'; }
                } else {
                    if (ta) { ta.value = ''; }
                    var tbSend = document.getElementById('<%= TBNoticeTitle.ClientID %>');
                    if (tbSend) { tbSend.value = ''; }
                    ntcResetFloat();
                    ntcClearLevel();
                }
                ntcLoadStats();
                if (data.skipped > 0) {
                    document.getElementById('ntcResultMsg').innerHTML = '有 ' + data.skipped + ' 名勾选学生未匹配到账号，已跳过';
                }
            };
            xhr.send(body);
        }

        function ntcLoadStats() {
            if (!ntcNid) { return; }
            var xhr = new XMLHttpRequest();
            xhr.open('GET', 'NoticeHandler.ashx?action=stats&nid=' + ntcNid + '&t=' + new Date().getTime(), true);
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4 || xhr.status !== 200) { return; }
                var data = null;
                try { data = JSON.parse(xhr.responseText); } catch (e) { return; }
                if (!data || data.code !== 1) {
                    document.getElementById('ntcResultMsg').innerHTML = (data && data.msg) ? data.msg : '加载通知详情失败';
                    return;
                }

                document.getElementById('ntcSub').innerHTML = ntcEsc(data.date) + ' ' + ntcEsc(data.time) + ' 发布';
                document.getElementById('ntcRead').innerHTML = data.read;
                document.getElementById('ntcTotal').innerHTML = data.total;
                var unread = data.unread || [];
                document.getElementById('ntcUnreadCount').innerHTML = unread.length > 0 ? '（' + unread.length + ' 人）' : '';
                var box = document.getElementById('ntcUnread');
                if (unread.length === 0) {
                    box.innerHTML = '<span class="ntc-muted">全部学生已读</span>';
                } else {
                    var html = '';
                    for (var i = 0; i < unread.length; i++) {
                        var label = unread[i].sname || unread[i].snum || '';
                        html += '<span class="ntc-chip">' + ntcEsc(label) + '</span>';
                    }
                    box.innerHTML = html;
                }

                var revokeBtn = document.getElementById('ntcRevokeBtn');
                if (data.revoked) {
                    revokeBtn.disabled = true;
                    revokeBtn.innerHTML = '已撤回';
                    document.getElementById('ntcResultMsg').innerHTML = '该通知已撤回，学生端不再显示';
                }
            };
            xhr.send();
        }

        function ntcRevoke() {
            if (!ntcNid) { return; }
            if (!confirm('撤回后学生将不再看到这条通知（已读的也会一并撤回），确定撤回吗？')) { return; }
            var btn = document.getElementById('ntcRevokeBtn');
            btn.disabled = true;
            var xhr = new XMLHttpRequest();
            xhr.open('POST', 'NoticeHandler.ashx?action=revoke&nid=' + ntcNid + '&t=' + new Date().getTime(), true);
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4) { return; }
                var data = null;
                try { data = JSON.parse(xhr.responseText); } catch (e) { data = null; }
                if (xhr.status === 200 && data && data.code === 1) {
                    ntcLoadStats();
                } else {
                    btn.disabled = false;
                    alert((data && data.msg) ? data.msg : '撤回失败，请稍后重试');
                }
            };
            xhr.send();
        }

        function ntcOpenStats(nid) {
            ntcNid = nid;
            ntcCloseHistory();
            document.getElementById('ntcTitle').innerHTML = '通知详情';
            document.getElementById('ntcSub').innerHTML = '正在加载…';
            document.getElementById('ntcCompose').style.display = 'none';
            document.getElementById('ntcResult').style.display = 'block';
            document.getElementById('ntcResultMsg').innerHTML = '';
            document.getElementById('ntcRead').innerHTML = '0';
            document.getElementById('ntcTotal').innerHTML = '0';
            document.getElementById('ntcUnreadCount').innerHTML = '';
            document.getElementById('ntcUnread').innerHTML = '';
            var revokeBtn = document.getElementById('ntcRevokeBtn');
            revokeBtn.disabled = false;
            revokeBtn.innerHTML = '撤回通知';
            document.getElementById('ntcMask').className = 'ntc-mask show';
            ntcLoadStats();
        }

        function ntcOpenHistory() {
            document.getElementById('ntcHistoryMask').className = 'ntc-mask show';
            var body = document.getElementById('ntcHisBody');
            body.innerHTML = '加载中…';
            var gradeEl = document.getElementById('<%= DDLgrade.ClientID %>');
            var classEl = document.getElementById('<%= DDLclass.ClientID %>');
            var xhr = new XMLHttpRequest();
            xhr.open('GET', 'NoticeHandler.ashx?action=listTeacher&grade=' + encodeURIComponent(gradeEl ? gradeEl.value : '')
                + '&class=' + encodeURIComponent(classEl ? classEl.value : '') + '&t=' + new Date().getTime(), true);
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4) { return; }
                var data = null;
                try { data = JSON.parse(xhr.responseText); } catch (e) { data = null; }
                if (xhr.status !== 200 || !data || data.code !== 1) {
                    body.innerHTML = '<div class="ntc-empty">加载失败，请稍后重试</div>';
                    return;
                }
                var list = data.list || [];
                if (list.length === 0) {
                    body.innerHTML = '<div class="ntc-empty">本班还没有发布过学习通知</div>';
                    return;
                }
                var html = '';
                for (var i = 0; i < list.length; i++) {
                    var n = list[i];
                    html += '<div class="ntc-his-item">'
                        + '<div class="ntc-his-main" onclick="ntcOpenStats(' + n.nid + ')" title="点击查看已读详情">'
                        + '<div class="ntc-his-content">' + ntcEsc(n.content) + '</div>'
                        + '<div class="ntc-his-meta">' + ntcEsc(n.date) + ' ' + ntcEsc(n.time)
                        + ' · 已读 ' + n.read + '/' + n.total
                        + (n.revoked ? ' · <span class="ntc-revoked">已撤回</span>' : '')
                        + '</div>'
                        + '<div class="ntc-his-hint">点击查看已读详情</div>'
                        + '</div>'
                        + '<div>' + (n.revoked ? '' : '<button type="button" class="ntc-mini" onclick="ntcHisRevoke(' + n.nid + ',this)">撤回</button>') + '</div>'
                        + '</div>';
                }
                body.innerHTML = html;
            };
            xhr.send();
        }

        function ntcHisRevoke(nid, btn) {
            if (!confirm('撤回后学生将不再看到这条通知（已读的也会一并撤回），确定撤回吗？')) { return; }
            btn.disabled = true;
            var xhr = new XMLHttpRequest();
            xhr.open('POST', 'NoticeHandler.ashx?action=revoke&nid=' + nid + '&t=' + new Date().getTime(), true);
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4) { return; }
                var data = null;
                try { data = JSON.parse(xhr.responseText); } catch (e) { data = null; }
                if (xhr.status === 200 && data && data.code === 1) {
                    ntcOpenHistory();
                } else {
                    btn.disabled = false;
                    alert((data && data.msg) ? data.msg : '撤回失败，请稍后重试');
                }
            };
            xhr.send();
        }

        (function () {
            var ta = document.getElementById('<%= TBNoticeContent.ClientID %>');
            if (ta) {
                ta.oninput = ntcUpdateLen;
                ta.onkeyup = ntcUpdateLen;
                ntcUpdateLen();
            }
        })();
    </script>
</asp:Content>

