<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" Validaterequest="false" AutoEventWireup="true" CodeFile="newgraphadd.aspx.cs"  inherits="Teacher_newgraphadd" ResponseEncoding="utf-8" %>
<%@ Register TagPrefix="ucGauge" TagName="GaugeSetup" Src="~/teacher/controls/GaugeSetup.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../js/fileupload.css" rel="stylesheet" />
    <link href="../js/vendors/wangeditor/style.css" rel="stylesheet" />
    <link rel="stylesheet" href="../js/vendors/vditor/index.css" />
    

    <div class="content-add-page graph-add-page">
        <div class="content-add-shell is-medium">
            <section class="content-add-hero">
                <div class="content-add-hero-content">
                    <span class="content-add-eyebrow">Add New Flowchart Task</span>
                    <h1 class="content-add-title">添加新流程图主题</h1>
                    <p class="content-add-subtitle">新画板支持代码 ⇄ 流程图互转、代码实例和学案级开关；实例文件与正文说明照旧保存。</p>
                </div>
            </section>

            <section class="content-add-panel">
                <h2 class="content-add-section-title">基础设置</h2>
                <p class="content-add-section-desc">流程图实例文件与正文说明仍按当前后台处理方式保存。</p>
                <div class="content-add-grid">
                    <div class="content-add-field content-add-field-wide">
                        <label class="content-add-label" for="<%= Texttitle.ClientID %>">新流程图主题</label>
                        <asp:TextBox ID="Texttitle" runat="server" SkinID="TextBoxNormal" Width="300px" CssClass="content-add-input"></asp:TextBox>
                    </div>

                    <div class="content-add-field">
                        <span class="content-add-label">发布设置</span>
                        <div class="content-add-checks">
                            <asp:CheckBox ID="CheckPublish" runat="server" Text="是否发布" Checked="True" />
                        </div>
                    </div>

                    <div class="content-add-field">
                        <label class="content-add-label" for="<%= DDLMgid.ClientID %>">评价标准</label>
                        <asp:DropDownList ID="DDLMgid" runat="server" Font-Size="9pt" Width="160px" Font-Names="Arial" CssClass="content-add-select"></asp:DropDownList>
                    </div>

                    <div class="content-add-field content-add-field-wide">
                        <label class="content-add-label" for="<%= Fupload.ClientID %>">流程图实例文件</label>
                        <div class="ls-upload" data-accept=".xml" data-label="点击或拖拽上传实例文件" data-hint="支持 xml 格式">
                            <asp:FileUpload ID="Fupload" runat="server" />
                        </div>
                    </div>
                </div>

                <div class="content-add-grid" style="margin-top:14px;">
                    <div class="content-add-field content-add-field-wide">
                        <label class="content-add-label" for="<%= TextCode.ClientID %>">代码实例（可选）</label>
                        <asp:TextBox ID="TextCode" runat="server" TextMode="MultiLine" Rows="9"
                            CssClass="content-add-input"
                            Style="width:100%;font-family:Consolas,'Courier New',monospace;font-size:13px;line-height:1.7;"
                            ToolTip="教师关掉「代码生成流程图」时，学生端代码区会先装上这段代码，学生照着补全/填空。留空则不装。"></asp:TextBox>
                        <span class="content-add-section-desc">关掉「代码生成流程图」后，这段代码会作为学生端代码区的起点（学生自己补全）；留空就不装。</span>
                        <div style="margin-top:8px;">
                            <span class="content-add-label">或上传 .py 文件（优先用文件内容）</span>
                            <asp:FileUpload ID="FuploadPy" runat="server" />
                        </div>
                    </div>

                    <div class="content-add-field">
                        <span class="content-add-label">本课「代码 ⇄ 流程图」</span>
                        <asp:DropDownList ID="DDLFlowgen" runat="server" CssClass="content-add-select" Width="300px"
                            ToolTip="留空＝跟随「系统设置 → 流程图与代码」里的全局设置。除「通用步骤」外，其余选项都用标准画板。">
                            <asp:ListItem Value="">跟随全局设置（标准流程图）</asp:ListItem>
                            <asp:ListItem Value="2">双向：代码 ⇄ 流程图</asp:ListItem>
                            <asp:ListItem Value="3">加载库的流程图（双向 + numpy/pandas/matplotlib/opencv）</asp:ListItem>
                            <asp:ListItem Value="1">单向：只能用「流程图 → 代码」</asp:ListItem>
                            <asp:ListItem Value="0">都关闭：流程图、代码都自己写</asp:ListItem>
                            <asp:ListItem Value="cartoon">通用步骤</asp:ListItem>
                        </asp:DropDownList>
                        <span class="content-add-section-desc">学生端按这里的选择加载画板：只有「通用步骤」用卡通画板，其余都是标准画板；存档格式统一为 XML，切换样式不影响已有内容。</span>
                    </div>
                </div>

                <ucGauge:GaugeSetup ID="ctlGauge" runat="server" />
            </section>

            <section class="content-add-editor">
                <h2 class="content-add-section-title">流程说明</h2>
                <div class="graph-add-editor-wrap">
                    <p class="content-add-section-desc" style="margin:0;">支持 KindEditor、WangEditor 和 Vditor 三种编辑方式切换。</p>
                    <div>
                        <label class="content-add-label" for="editorSelector">编辑器选择</label><br />
                        <select id="editorSelector" onchange="switchEditor(this.value)" class="graph-add-editor-select">
                            <option value="kindeditor" selected>原生编辑器 (KindEditor)</option>
                            <option value="wangeditor">WangEditor</option>
                            <option value="vditor">Vditor</option>
                        </select>
                    </div>
                </div>
                <script charset="utf-8" src="../kindeditor/kindeditor-min.js"></script>
                <script charset="utf-8" src="../kindeditor/lang/zh_CN.js"></script>
                <script src="../js/vendors/vditor/index.min.js"></script>
                <script src="../js/vendors/wangeditor/index.js"></script>
                <script src="../teacher/editor-upload-helper.js" type="text/javascript"></script>
                <link rel="stylesheet" href="../css/theme/teacher/editor-upload-modal.css" />
                <script src="../teacher/editor-upload-modal.js" type="text/javascript"></script>
                
                <div class="content-add-editor-stage graph-add-editor-stage custom-scrollbar">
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
                <p class="content-add-section-desc">主题为空或内容不完整时，错误提示仍由原页面逻辑输出。</p>
                <asp:Label ID="Labelmsg" runat="server"></asp:Label>
            </section>

            <section class="content-add-actions">
                <asp:Button ID="Btnadd" runat="server" Text="添加主题" OnClick="Btnadd_Click" OnClientClick="return syncContent();" CssClass="content-add-primary" />
                <asp:Button ID="BtnCourse" runat="server" Text="返回学案" OnClick="BtnCourse_Click" CssClass="content-add-secondary" />
            </section>
        </div>
    </div>
    <script src="../js/fileupload.js"></script>
    <script type="text/javascript">
        window.__graphaddConfig = {
            myCid: '<%=myCid() %>'
        };
    </script>
    <script type="text/javascript" src="../js/graphadd.js"></script>
</asp:Content>
