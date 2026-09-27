<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="kbmanage.aspx.cs" Inherits="Teacher_kbmanage" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../js/fileupload.css" rel="stylesheet" />
    <style type="text/css">
        .kb-page { padding: 1.25rem; max-width: 1100px; margin: 0 auto; }
        .kb-shell { display: grid; gap: 1rem; }
        .kb-hero { padding: 1.5rem; border-radius: 1rem; background: linear-gradient(135deg, #2563eb, #4f46e5); color: #fff; }
        .kb-hero h1 { margin: 0 0 0.35rem; font-size: 1.4rem; }
        .kb-hero p { margin: 0; font-size: 0.85rem; opacity: .9; line-height: 1.6; }
        .kb-panel { background: #fff; border: 1px solid #e2e8f0; border-radius: 1rem; padding: 1.15rem 1.25rem; }
        .kb-panel-title { margin: 0 0 0.6rem; font-size: 1.02rem; font-weight: 700; color: #1e293b; }
        .kb-panel-desc { margin: 0 0 1rem; font-size: 0.8rem; color: #64748b; line-height: 1.6; }
        .kb-grid { display: grid; gap: 0.85rem; }
        .kb-field { display: grid; gap: 0.3rem; }
        .kb-label { font-size: 0.82rem; font-weight: 700; color: #334155; }
        .kb-select, .kb-input {
            padding: 0.5rem 0.65rem; border: 1px solid #cbd5e1; border-radius: 0.55rem;
            font-size: 0.85rem; background: #fff; color: #0f172a; outline: none;
        }
        .kb-input { width: 220px; }
        .kb-btn {
            padding: 0.5rem 1rem; border: none; border-radius: 0.55rem; cursor: pointer;
            font-size: 0.85rem; font-weight: 700;
        }
        .kb-btn-primary { background: #2563eb; color: #fff; }
        .kb-btn-secondary { background: #eef2ff; color: #3730a3; }
        .kb-btn-danger { background: #fef2f2; color: #b91c1c; }
        .kb-upload-row { display: flex; flex-wrap: wrap; gap: 0.85rem; align-items: flex-end; }
        .kb-note { font-size: 0.78rem; color: #64748b; line-height: 1.6; }
        .kb-gridview { width: 100%; border-collapse: collapse; font-size: 0.82rem; }
        .kb-gridview th { background: #f8fafc; color: #475569; text-align: left; padding: 0.55rem 0.6rem; border-bottom: 1px solid #e2e8f0; }
        .kb-gridview td { padding: 0.5rem 0.6rem; border-bottom: 1px solid #f1f5f9; color: #334155; }
        .kb-gridview tr:hover td { background: #f8faff; }
        .kb-feedback { padding: 0.6rem 0.85rem; border-radius: 0.6rem; font-size: 0.82rem; }
        .kb-feedback.is-success { background: #ecfdf5; color: #047857; }
        .kb-feedback.is-error { background: #fef2f2; color: #b91c1c; }
        .kb-badge { display: inline-block; padding: 0.15rem 0.5rem; border-radius: 999px; font-size: 0.72rem; background: #eef2ff; color: #3730a3; }
        .kb-empty { padding: 1.2rem; text-align: center; color: #94a3b8; font-size: 0.85rem; }
    </style>

    <div class="kb-page">
        <div class="kb-shell">
            <section class="kb-hero">
                <h1>教材知识库管理</h1>
                <p>按册分目录存放教材 Markdown 文件（每课一个 md）。支持 zip 整包批量上传、多选上传、注入方式切换。学生端 AI 助手按课加载知识库，<b>整本教材不会被喂给模型</b>。</p>
            </section>

            <% if (!string.IsNullOrEmpty(FeedbackMessage)) { %>
            <div class="kb-feedback <%= FeedbackType == "error" ? "is-error" : "is-success" %>"><%= FeedbackMessage %></div>
            <% } %>

            <section class="kb-panel">
                <h2 class="kb-panel-title">批量上传</h2>
                <p class="kb-panel-desc">上传 <b>.zip</b> 时按压缩包内目录自动识别册（如 三上/、三下/…），只保留 .md 文件；上传单个 .md 文件时放入下方选择的目标册。</p>
                <div class="kb-grid">
                    <div class="kb-field">
                        <span class="kb-label">目标册（仅单文件上传时需要）</span>
                        <asp:DropDownList ID="DDLvolume" runat="server" CssClass="kb-select"></asp:DropDownList>
                        <span class="kb-note">zip 上传会忽略该选择，直接按压缩包目录展开。</span>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">选择文件</span>
                        <div class="ls-upload" data-accept=".zip,.md" data-label="点击或拖拽上传知识库文件" data-hint="支持多选 .md 或 .zip，8 册书可打成 zip 一次传完">
                            <asp:FileUpload ID="FudFiles" runat="server" AllowMultiple="true" />
                        </div>
                    </div>
                    <div class="kb-upload-row">
                        <asp:Button ID="BtnUpload" runat="server" Text="开始上传" OnClick="BtnUpload_Click" CssClass="kb-btn kb-btn-primary" />
                    </div>
                </div>
            </section>

            <section class="kb-panel">
                <h2 class="kb-panel-title">注入方式设置</h2>
                <p class="kb-panel-desc">rag = 分块关键词检索（省 token，默认）；whole = 整课注入（效果更全但消耗更多）。可在下方按课单独覆盖。</p>
                <div class="kb-grid">
                    <div class="kb-field">
                        <span class="kb-label">全局默认注入方式</span>
                        <div class="kb-upload-row">
                            <asp:DropDownList ID="DDLdefaultMode" runat="server" CssClass="kb-select">
                                <asp:ListItem Value="rag" Text="rag（分块检索）"></asp:ListItem>
                                <asp:ListItem Value="whole" Text="whole（整课注入）"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="BtnSaveMode" runat="server" Text="保存默认方式" OnClick="BtnSaveMode_Click" CssClass="kb-btn kb-btn-secondary" />
                        </div>
                    </div>
                </div>
            </section>

            <section class="kb-panel">
                <h2 class="kb-panel-title">册目录与课程文件</h2>
                <div class="kb-upload-row" style="margin-bottom: 0.85rem;">
                    <asp:TextBox ID="TxtNewVolume" runat="server" CssClass="kb-input" placeholder="新建册目录，如：四上"></asp:TextBox>
                    <asp:Button ID="BtnNewVolume" runat="server" Text="新建册" OnClick="BtnNewVolume_Click" CssClass="kb-btn kb-btn-secondary" />
                </div>
                <asp:GridView ID="GVFiles" runat="server"
                    AutoGenerateColumns="False" DataKeyNames="RelPath"
                    Width="100%" CellPadding="3" GridLines="None"
                    CssClass="kb-gridview"
                    OnRowDataBound="GVFiles_RowDataBound"
                    OnRowCommand="GVFiles_RowCommand"
                    EmptyDataText="暂无知识库文件，请先上传。">
                    <Columns>
                        <asp:BoundField DataField="Volume" HeaderText="册" />
                        <asp:BoundField DataField="Name" HeaderText="课程文件" />
                        <asp:TemplateField HeaderText="注入方式">
                            <ItemTemplate>
                                <asp:DropDownList ID="DDLrowMode" runat="server" CssClass="kb-select" AutoPostBack="true" OnSelectedIndexChanged="DDLrowMode_Changed">
                                    <asp:ListItem Value="" Text="跟随默认"></asp:ListItem>
                                    <asp:ListItem Value="rag" Text="rag（分块检索）"></asp:ListItem>
                                    <asp:ListItem Value="whole" Text="whole（整课注入）"></asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="操作">
                            <ItemTemplate>
                                <asp:LinkButton ID="LbtnDel" runat="server" CommandName="Del" CommandArgument='<%# Eval("RelPath") %>'
                                    Text="删除" CssClass="kb-btn kb-btn-danger"
                                    OnClientClick="return confirm('确定删除该知识库文件？');"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </section>
        </div>
    </div>

    <script src="../js/fileupload.js"></script>
</asp:Content>
