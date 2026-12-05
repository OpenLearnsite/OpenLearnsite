<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="start.aspx.cs" Inherits="Teacher_start" %>

<%@ Register Assembly="Anthem" Namespace="Anthem" TagPrefix="anthem" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <style>
        .placehold { font-size: 16px; color: #334155; }
        .startdiv {
            background: #ffffff;
            border-radius: 10px;
            box-shadow: 0 1px 3px rgba(0,0,0,0.1);
            padding: 20px;
            margin-bottom: 20px;
            line-height: 1.8;
        }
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
        /* 未签到名单：等宽列 Grid，自动换行、每行撑满、不溢出 */
        .unlinegrid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(84px, 1fr));
            gap: 8px;
            width: 100%;
            box-sizing: border-box;
        }
        .unlinegrid > * {
            min-width: 0;
        }
        /* DataList 在 RepeatLayout=Flow 下每 RepeatColumns(20) 项会插入一个 <br> 分隔符；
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
        .starthelpbar { text-align: right; margin-bottom: 8px; }
    </style>
    <%-- 必须放在上面的 <style> 之后：同权重时后加载者生效，
         否则本页旧的 .divonline/.labelname 规则会盖掉新卡片样式 --%>
    <link rel="stylesheet" type="text/css" href="../css/theme/teacher/start-card.css" />
    <div  class="placehold" >
    <div class="starthelpbar">
        <asp:HyperLink ID="HLHelp" runat="server" NavigateUrl="~/help/teacher-start.html"
            Target="_blank" CssClass="qf-help" Text="使用帮助"
            ToolTip="打开上课开始页操作说明" />
    </div>
    <div  class="startdiv">
        <div style="margin-bottom: 10px; display: flex; align-items: center; justify-content: space-between; gap: 10px;">
            <asp:Label ID="lblScheduleInfo" runat="server" ForeColor="Blue"></asp:Label>
            <asp:HyperLink ID="HLOverview" runat="server" NavigateUrl="~/help/05-overview.html"
                Target="_blank" ForeColor="Blue" Text="平台简要说明"
                ToolTip="打开平台简要说明" />
        </div>
        <div id="weekendSelector" style="margin-bottom: 10px; display: none;">
            周末上课，请选择按哪天的课表：
            <asp:DropDownList ID="DDLWeekendDay" runat="server" Width="100px">
                <asp:ListItem Value="1" Text="星期一"></asp:ListItem>
                <asp:ListItem Value="2" Text="星期二"></asp:ListItem>
                <asp:ListItem Value="3" Text="星期三"></asp:ListItem>
                <asp:ListItem Value="4" Text="星期四"></asp:ListItem>
                <asp:ListItem Value="5" Text="星期五" Selected="True"></asp:ListItem>
            </asp:DropDownList>
            <asp:Button ID="BtnWeekendSelect" runat="server" Text="确定" SkinID="BtnNormal"
                onclick="BtnWeekendSelect_Click" BackColor="#9BCBFF" />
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
    <div class="startdiv" style="margin-top:10px;">
        <asp:Panel ID="PanelStuAsk" runat="server" Visible="false">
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
    </div>
    <div  class="startdiv">
        <br />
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
        <br />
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
         &nbsp;<asp:Label ID="Labelcount" runat="server" Width="290px" 
             Font-Names="Arial" EnableViewState="False"></asp:Label>
         今天已签到情况：<asp:Label ID="Labelsigin" runat="server" Width="60px"></asp:Label>位
</div>
        <br />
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
                            </div>
                            <asp:Label ID="Labelwork" runat="server" Text='<%# Eval("Qwork") %>' Visible="false" ></asp:Label>
                            <asp:Label ID="Labelnote" runat="server" Text='<%# Eval("Qnote") %>' Visible="false"></asp:Label>
                            <asp:Label ID="LabelSleader" runat="server" Text='<%# Eval("Sleader") %>' Visible="false" ></asp:Label>
                            <asp:Label ID="LabelSgroup" runat="server" Text='<%# Eval("Sgroup") %>' Visible="false" ></asp:Label>
                            <asp:Label ID="LabelSgtitle" runat="server" Text='<%# Eval("Sgtitle") %>' Visible="false" ></asp:Label>
                            <asp:LinkButton ID="Lunlock" runat="server" CommandArgument="Qid" CommandName="UnLock" ToolTip="单击执行：让该学生重新登录！" CssClass="lockbtn"></asp:LinkButton>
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
            <span class="scc-mini-n">已签到 <b><asp:Label ID="LabelminiOn" runat="server" Text="0"></asp:Label></b> 人 / 未签到 <b><asp:Label ID="LabelminiOff" runat="server" Text="0"></asp:Label></b> 人</span>
            <asp:CheckBox ID="ChkShowAbsent" runat="server" CssClass="scc-mini-chk"
                Text="未签到也排入名单" AutoPostBack="True"
                oncheckedchanged="ChkShowAbsent_CheckedChanged"
                ToolTip="勾选后未签到学生灰显并入同一名单，方便选人扣分；对未签到学生扣分时会先自动补一条签到记录（学生迟到登录后标记自动消失、分数保留）" />
        </div>
        <br />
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
            ToolTip="组长课后设备检查（需用组长账号登录）" CssClass="textcenter20" Font-Underline="False">组长检查</asp:HyperLink>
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


     </div>
        <div  class="startdiv">
            <br />
            <asp:Label ID="Label2" runat="server" Width="450px" Height="16px"
                ForeColor="White" ></asp:Label>
            今天未签到情况：<asp:Label ID="Labelsigno" runat="server" Width="60px"></asp:Label>位
            <br />
            <br />
        <div class="unlineflex">
        <asp:DataList ID="DLnotline" runat="server" RepeatColumns="20" 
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
            ToolTip="提示：选中表示网盘启用，未选表示网盘禁用！" />
       <asp:CheckBox ID="CheckBoxGroupShare" runat="server"
            Text="小组网盘" AutoPostBack="True"
            oncheckedchanged="CheckBoxGroupShare_CheckedChanged"
            ToolTip="提示：选中表示小组网盘启用（前提为前面的网盘开关启用），未选表示小组网盘禁用！" />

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
                window.open(urlsg, '_blank', 'width=400,height=300');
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
</asp:Content>

