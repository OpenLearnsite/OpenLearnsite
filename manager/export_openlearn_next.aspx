<%@ Page Title="" Language="C#" MasterPageFile="~/manager/Manage.master" AutoEventWireup="true" CodeFile="export_openlearn_next.aspx.cs" Inherits="Manager_export_openlearn_next" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <style type="text/css">
        .mgr-page { --ls-bg: linear-gradient(180deg,#f8fbff 0%,#f3f7ff 100%); --ls-border: #dbe6f5; --ls-text: #0f172a; padding: 28px; background: var(--ls-bg); min-height: calc(100vh - 8rem); box-sizing: border-box; width: 100%; }
        .mgr-page * { box-sizing: border-box; }
        .mgr-shell { display: flex; flex-direction: column; gap: 20px; }
        .mgr-hero { border: 1px solid #bfdbfe; border-radius: 1rem; padding: 24px 28px; background: linear-gradient(135deg,#eff6ff 0%,#dbeafe 100%); color: #1e3a8a; box-shadow: 0 4px 16px rgba(37,99,235,.08); }
        .mgr-hero__title { margin: 0; font-size: 22px; font-weight: 800; display: flex; align-items: center; gap: 10px; }
        .mgr-hero__subtitle { margin: 6px 0 0; font-size: 14px; color: rgba(30,58,138,.75); }
        .mgr-card { border: 1px solid var(--ls-border); border-radius: 1rem; background: rgba(255,255,255,.96); box-shadow: 0 12px 30px rgba(15,23,42,.05); overflow: hidden; }
        .mgr-card__head { padding: 20px 24px; border-bottom: 1px solid #f1f5f9; }
        .mgr-card__title { margin: 0; font-size: 16px; font-weight: 800; color: var(--ls-text); }
        .mgr-card__body { padding: 20px 24px; display: flex; flex-direction: column; gap: 16px; }
        .mgr-note { font-size: 13px; color: #475569; line-height: 1.9; }
        .mgr-note b { color: #0f172a; }
        .mgr-actions { display: flex; gap: 10px; align-items: center; flex-wrap: wrap; }
        .mgr-btn { display: inline-flex; align-items: center; justify-content: center; min-height: 40px; padding: 0 20px; border-radius: 1rem; border: none; font-size: 14px; font-weight: 700; cursor: pointer; transition: transform .18s, box-shadow .18s; }
        .mgr-btn--primary { background: linear-gradient(135deg,#2563eb 0%,#1d4ed8 100%); color: #fff; box-shadow: 0 8px 16px rgba(37,99,235,.2); }
        .mgr-btn--primary:hover { transform: translateY(-1px); }
        .mgr-btn--outline { background: #fff; color: #475569; border: 1px solid #e2e8f0; }
        .mgr-btn--outline:hover { background: #f8fafc; }
        .mgr-report { font-size: 13px; color: #334155; line-height: 1.9; }
        .mgr-report h3 { margin: 12px 0 4px; font-size: 14px; color: #0f172a; }
        .mgr-report table { border-collapse: collapse; width: 100%; margin: 6px 0; }
        .mgr-report th, .mgr-report td { border: 1px solid #e2e8f0; padding: 4px 10px; text-align: left; font-size: 12px; }
        .mgr-report th { background: #f8fafc; }
        .mgr-report .warn { color: #b45309; }
        .mgr-report .ok { color: #15803d; }
    </style>
    <div class="mgr-page">
        <div class="mgr-shell">
            <div class="mgr-hero">
                <h1 class="mgr-hero__title">&#128230; 导出到 OpenLearn-Next</h1>
                <p class="mgr-hero__subtitle">打包学生、班级与课程数据，供新平台"旧版数据迁移"插件一键导入</p>
            </div>

            <div class="mgr-card">
                <div class="mgr-card__head"><h2 class="mgr-card__title">导出设置</h2></div>
                <div class="mgr-card__body">
                    <div class="mgr-note">
                        导出内容包括：<b>班级（Room）</b>、<b>学生（Students，含登录密码）</b>、<b>课程（Courses，仅未删除）</b>。
                        课程 HTML 内引用的本站图片/文档等资源会自动收集进压缩包，并把链接改写为新平台可访问的相对路径；
                        指向旧站 .aspx 页面的内部链接无法迁移，只做统计提示。
                        生成的 <b>.zip</b> 文件请在新平台的「旧版数据迁移」插件页面上传导入。
                    </div>
                    <div class="mgr-actions">
                        <asp:Button ID="BtnPreview" runat="server" Text="① 统计预览" OnClick="BtnPreview_Click" CssClass="mgr-btn mgr-btn--outline" />
                        <asp:Button ID="BtnExport" runat="server" Text="② 导出 ZIP 包" OnClick="BtnExport_Click" CssClass="mgr-btn mgr-btn--primary" />
                        <asp:CheckBox ID="CheckPublishedOnly" runat="server" Text="仅导出已发布课程" Checked="true" />
                    </div>
                    <asp:Literal ID="LiteralReport" runat="server" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>
