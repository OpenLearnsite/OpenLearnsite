<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" Validaterequest="false" AutoEventWireup="true" CodeFile="typingadd.aspx.cs" Inherits="Teacher_typingadd" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/course-content-add.css" rel="stylesheet" />
    <link href="../css/theme/teacher/typing-admin.css" rel="stylesheet" />
    <link href="../js/vendors/wangeditor/style.css" rel="stylesheet" />
    <link rel="stylesheet" href="../js/vendors/vditor/index.css" />
    <link rel="stylesheet" href="../css/theme/teacher/editor-upload-modal.css" />
    <script src="../teacher/editor-upload-modal.js" type="text/javascript"></script>

    <style type="text/css">
        .typing-add-bank { border: 1px solid #e2e8f0; border-radius: 12px; padding: 12px 14px; background: #f8fafc; }
        .typing-add-bank-toolbar { display: flex; flex-wrap: wrap; gap: 10px; align-items: flex-end; margin-bottom: 10px; }
        .typing-add-bank-scroll { max-height: 320px; overflow: auto; background: #fff; border: 1px solid #e2e8f0; border-radius: 10px; padding: 10px 12px; }
        /* CssClass 实际落在 <table> 自身（非内层 table）。强制两列等宽 + 允许换行，
           单条释义再长（如 call 有 84 字）也不会把第二列顶出去。
           注意 <table> 自己不支持 overflow，滚动交给外层 .typing-add-bank-scroll。 */
        .typing-add-bank-list { width: 100%; table-layout: fixed; border-collapse: collapse; font-size: 14px; }
        .typing-add-bank-list td { padding: 5px 14px 5px 0; color: #334155; white-space: normal; word-break: break-word; overflow-wrap: anywhere; vertical-align: top; }
        /* 复选框左悬挂：换行后的文字与首行对齐，不会回顶到行首被误认成新条目 */
        .typing-add-bank-list td input { float: left; margin: 3px 6px 0 0; }
        .typing-add-bank-list td label { display: block; overflow: hidden; }
        .typing-add-bank-empty { color: #b45309; font-size: 14px; padding: 8px 0; }
        .typing-add-note { color: #64748b; font-size: 13px; line-height: 1.8; margin: 0; }
        .typing-add-warn { color: #b45309; font-size: 13px; font-weight: 600; line-height: 1.8; margin: 0; }
        .typing-add-editor textarea { width: 100%; min-height: 260px; padding: 1rem 1.1rem; resize: vertical; line-height: 1.8; }
        .typing-add-editor-picker { display: flex; align-items: center; gap: 8px; margin-bottom: 10px; }
        .typing-add-editor-picker .content-add-select { min-height: 36px; }
        .typing-add-editor-stage { width: 100%; }
        .typing-add-custom textarea { width: 100%; min-height: 160px; padding: 12px 14px; line-height: 1.8; resize: vertical; }
        .typing-add-inline { display: inline-flex; align-items: center; gap: 8px; }
    </style>

    <div class="content-add-page typing-admin-page">
        <div class="content-add-shell is-medium">
            <section class="content-add-hero">
                <div class="content-add-hero-content">
                    <div class="content-add-eyebrow">Typing Activity</div>
                    <h1 class="content-add-title">添加打字活动</h1>
                    <p class="content-add-subtitle">内容可复用平台已有的英文词库、中文词语库和打字文章库，也可本课自拟；学生打完点完成即自动上传成绩。</p>
                </div>
            </section>

            <section class="content-add-panel">
                <h2 class="content-add-section-title">基本信息</h2>
                <p class="content-add-section-desc">活动名称会显示在学生导航栏目里，建议写清练习内容。</p>
                <div class="content-add-grid">
                    <div class="content-add-field content-add-field-wide">
                        <label class="content-add-label" for="<%= Texttitle.ClientID %>">活动名称</label>
                        <asp:TextBox ID="Texttitle" runat="server" SkinID="TextBoxNormal" Width="300px" CssClass="content-add-input"></asp:TextBox>
                    </div>

                    <div class="content-add-field">
                        <label class="content-add-label" for="<%= DDLMode.ClientID %>">打字类型</label>
                        <asp:DropDownList ID="DDLMode" runat="server" AutoPostBack="True" CssClass="content-add-select"
                            onselectedindexchanged="DDLMode_SelectedIndexChanged">
                            <asp:ListItem Value="en-word">英文单词（带汉语意思）</asp:ListItem>
                            <asp:ListItem Value="en-text">英文短文</asp:ListItem>
                            <asp:ListItem Value="cn-word">中文词语（带拼音）</asp:ListItem>
                            <asp:ListItem Value="cn-text">中文短文</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="content-add-field">
                        <label class="content-add-label" for="<%= DDLSource.ClientID %>">内容来源</label>
                        <asp:DropDownList ID="DDLSource" runat="server" AutoPostBack="True" CssClass="content-add-select"
                            onselectedindexchanged="DDLSource_SelectedIndexChanged">
                            <asp:ListItem Value="bank">从题库挑选</asp:ListItem>
                            <asp:ListItem Value="wordbank">词库跟打</asp:ListItem>
                            <asp:ListItem Value="custom">本课自拟</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="content-add-field">
                        <span class="content-add-label">发布设置</span>
                        <div class="content-add-checks">
                            <asp:CheckBox ID="CheckPublish" runat="server" Text="是否发布" Checked="True" />
                        </div>
                    </div>

                    <div class="content-add-field">
                        <label class="content-add-label" for="<%= DDLMgid.ClientID %>">评价标准</label>
                        <asp:DropDownList ID="DDLMgid" runat="server" CssClass="content-add-select"></asp:DropDownList>
                    </div>
                </div>
            </section>

            <section class="content-add-panel">
                <h2 class="content-add-section-title">练习内容</h2>
                <p class="content-add-section-desc" id="pModeHint" runat="server">按打字类型自动切换可用的题库。</p>
                <asp:Label ID="LabelBankInfo" runat="server" CssClass="typing-add-note"></asp:Label>

                <asp:Panel ID="PanelBank" runat="server">
                    <div class="typing-add-bank">
                        <div class="typing-add-bank-toolbar">
                            <asp:Panel ID="PanelLevel" runat="server">
                                <label class="content-add-label" for="<%= DDLlevel.ClientID %>">词库级别</label>
                                <asp:DropDownList ID="DDLlevel" runat="server" AutoPostBack="True" CssClass="content-add-select"
                                    onselectedindexchanged="DDLlevel_SelectedIndexChanged">
                                    <asp:ListItem Value="-1">全部级别</asp:ListItem>
                                    <asp:ListItem Value="0" Selected="True">小学英语</asp:ListItem>
                                    <asp:ListItem Value="1">中考英语</asp:ListItem>
                                    <asp:ListItem Value="2">高考英语</asp:ListItem>
                                    <asp:ListItem Value="3">编程英语</asp:ListItem>
                                </asp:DropDownList>
                            </asp:Panel>

                            <div>
                                <label class="content-add-label" for="<%= TxtKeyword.ClientID %>">关键词筛选</label>
                                <asp:TextBox ID="TxtKeyword" runat="server" SkinID="TextBoxNormal" Width="150px" CssClass="content-add-input"></asp:TextBox>
                            </div>

                            <asp:Button ID="BtnSearchBank" runat="server" Text="筛选题库" CssClass="content-add-secondary" OnClick="BtnSearchBank_Click" />

                            <div>
                                <label class="content-add-label" for="<%= TxtRandom.ClientID %>">随机抽取条数</label>
                                <asp:TextBox ID="TxtRandom" runat="server" SkinID="TextBoxNormal" Width="70px" Text="0" CssClass="content-add-input"></asp:TextBox>
                            </div>
                        </div>

                        <p class="typing-add-note">勾选要练的内容；也可以在“随机抽取条数”里填数量（如 10），系统会从当前筛选结果里随机抽，填了随机数则忽略勾选。</p>

                        <div class="typing-add-bank-scroll">
                            <asp:CheckBoxList ID="CBLBank" runat="server" RepeatColumns="2" RepeatLayout="Table" CssClass="typing-add-bank-list"></asp:CheckBoxList>
                        </div>
                        <asp:Label ID="bankEmpty" runat="server" Visible="false" CssClass="typing-add-bank-empty">当前筛选条件下没有内容，请调整级别或关键词。</asp:Label>
                    </div>
                </asp:Panel>

                <asp:Panel ID="PanelWordBank" runat="server" Visible="False">
                    <div class="typing-add-bank">
                        <div class="typing-add-bank-toolbar">
                            <div class="typing-add-inline">
                                <label class="content-add-label" for="<%= DDLWordBank.ClientID %>">选择英文词表</label>
                                <asp:DropDownList ID="DDLWordBank" runat="server" AutoPostBack="True" CssClass="content-add-select"
                                    onselectedindexchanged="DDLWordBank_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                            <a href="typeenglish.aspx" target="_blank" class="content-add-secondary" style="text-decoration:none;display:inline-flex;align-items:center;justify-content:center;">管理英文单词</a>
                        </div>
                        <p class="typing-add-note">词库跟打：直接选用 teacher/typeenglish.aspx「英文单词」里的词表，学生按词表顺序逐个跟打单词（带汉语意思）。如果想让学生自行按级别随机练习，请用 student/myfinger.aspx 的「词库跟打」模式。</p>
                        <asp:Label ID="LabelWordBankInfo" runat="server" CssClass="typing-add-note"></asp:Label>
                    </div>
                </asp:Panel>

                <asp:Panel ID="PanelCustom" runat="server" Visible="False">
                    <div class="typing-add-custom">
                        <label class="content-add-label" for="<%= TextCustom.ClientID %>">自拟内容</label>
                        <asp:TextBox ID="TextCustom" runat="server" TextMode="MultiLine" CssClass="content-add-input"></asp:TextBox>
                        <asp:Label ID="LabelCustomHint" runat="server" CssClass="typing-add-note"></asp:Label>
                    </div>
                </asp:Panel>
            </section>

            <section class="content-add-panel">
                <h2 class="content-add-section-title">练习参数</h2>
                <p class="content-add-section-desc">限时与目标速度只影响判定，学生没打完也可以点完成，成绩按完成率折算。</p>
                <div class="content-add-grid">
                    <div class="content-add-field">
                        <label class="content-add-label" for="<%= TxtSeconds.ClientID %>">限时（秒）</label>
                        <asp:TextBox ID="TxtSeconds" runat="server" SkinID="TextBoxNormal" Width="80px" Text="0" CssClass="content-add-input"></asp:TextBox>
                        <span class="typing-add-note"> 0 表示不限时</span>
                    </div>

                    <div class="content-add-field">
                        <label class="content-add-label" for="<%= TxtGoalSpd.ClientID %>">目标速度（字/分）</label>
                        <asp:TextBox ID="TxtGoalSpd" runat="server" SkinID="TextBoxNormal" Width="80px" Text="0" CssClass="content-add-input"></asp:TextBox>
                        <span class="typing-add-note"> 0 表示不作要求</span>
                    </div>

                    <div class="content-add-field">
                        <span class="content-add-label">成绩处理</span>
                        <div class="content-add-checks">
                            <span class="typing-add-note">学生点「完成」后按 完成率×正确率 折算为 0~10 学分写入作品成绩（与教师评分 A=10 同一量纲）；教师批阅后成绩锁定，学生再打字不会覆盖。</span>
                            <asp:CheckBox ID="CheckSyncRank" runat="server" Text="同步到打字排行榜" Checked="True"
                                ToolTip="同时写入原有打字排行榜（英文指法榜 / 拼音累计 / 文章打字榜）" />
                        </div>
                    </div>
                </div>
                <p class="typing-add-warn">说明：正确率低于 50% 按不合格记录且不计分；用时不足 10 秒且字数不足 10 字时不上报。</p>
            </section>

            <section class="content-add-editor typing-add-editor">
                <h2 class="content-add-section-title">活动说明（选填）</h2>
                <p class="content-add-section-desc">学生进入打字页后可以点“学案说明”查看，建议写清指法要求与选字方法；留空也可以正常添加活动。</p>
                <div class="typing-add-editor-picker">
                    <label class="content-add-label" for="editorSelector">编辑器</label>
                    <select id="editorSelector" onchange="switchEditor(this.value)" class="content-add-select">
                        <option value="kindeditor" selected>KindEditor</option>
                        <option value="wangeditor">WangEditor</option>
                        <option value="vditor">Vditor</option>
                    </select>
                </div>
                <script charset="utf-8" src="../kindeditor/kindeditor-min.js"></script>
                <script charset="utf-8" src="../kindeditor/lang/zh_CN.js"></script>
                <script src="../js/vendors/vditor/index.min.js"></script>
                <script src="../js/vendors/wangeditor/index.js"></script>
                <script src="../teacher/editor-upload-helper.js" type="text/javascript"></script>

                <div class="content-add-editor-stage typing-add-editor-stage custom-scrollbar">
                    <div id="wangeditor-wrap" style="display:none; width:100%; position:relative; border:1px solid #ccc; z-index:100;">
                        <div id="wangeditor-toolbar" style="border-bottom:1px solid #ccc;"></div>
                        <div id="wangeditor-text" style="height:350px;"></div>
                    </div>
                    <div id="vditor-wrap" style="display:none; width:100%; position:relative; margin-bottom:10px;">
                        <div id="vditor-container"></div>
                    </div>
                    <textarea name="textareaItem"></textarea>
                </div>
            </section>

            <section class="content-add-feedback">
                <h2 class="content-add-section-title">处理反馈</h2>
                <asp:Label ID="Labelmsg" runat="server" CssClass="typing-add-warn"></asp:Label>
            </section>

            <section class="content-add-actions">
                <asp:Button ID="Btnadd" runat="server" Text="添加打字活动" OnClick="Btnadd_Click"
                    OnClientClick="return syncContent();" CssClass="content-add-primary" />
                <asp:Button ID="BtnCourse" runat="server" Text="返回学案" OnClick="BtnCourse_Click" CssClass="content-add-secondary" />
            </section>
        </div>
    </div>

    <script type="text/javascript">
        window.__typingaddConfig = {
            myCid: '<%=myCid() %>'
        };
    </script>
    <script type="text/javascript" src="../js/typingadd.js"></script>
</asp:Content>
