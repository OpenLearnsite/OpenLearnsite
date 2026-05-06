<%@ Page Language="C#" AutoEventWireup="true" CodeFile="analysisdel.aspx.cs" Inherits="webform_analysisdel" ResponseEncoding="utf-8" Culture="zh-CN" UICulture="zh-CN" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>删除答题记录</title>
    <link href="../js/css/tailwind-utilities-2.2.19.min.css" rel="stylesheet">
    <style type="text/css">
        .danger-page { background: #f8fafc; min-height: 100vh; }
        .danger-header { background: linear-gradient(135deg, #991b1b 0%, #dc2626 55%, #f97316 100%); color: white; padding: 2rem; }
        .danger-header h1 { margin: 0 0 0.5rem 0; font-size: 1.75rem; }
        .danger-header p { margin: 0; opacity: 0.9; }
        .danger-body { padding: 1.5rem; max-width: 600px; margin: 0 auto; }
        .danger-card { background: white; border-radius: 0.75rem; padding: 1.5rem; box-shadow: 0 1px 3px rgba(0,0,0,0.1); }
        .danger-card h3 { margin: 0 0 1rem 0; color: #1e293b; }
        .kv-item { display: flex; justify-content: space-between; margin-bottom: 1rem; padding-bottom: 0.75rem; border-bottom: 1px solid #e2e8f0; }
        .kv-label { font-weight: 600; color: #475569; }
        .kv-value { color: #1e293b; }
        .action-row { display: flex; gap: 1rem; justify-content: center; margin-top: 2rem; }
        .btn { padding: 0.75rem 1.5rem; border-radius: 0.5rem; font-weight: 600; cursor: pointer; text-decoration: none; display: inline-block; }
        .btn-primary { background: #dc2626; color: white; }
        .btn-primary:hover { background: #b91c1c; }
        .btn-secondary { background: #f1f5f9; color: #475569; border: 1px solid #e2e8f0; }
        .btn-secondary:hover { background: #e2e8f0; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="danger-page">
            <div class="danger-header">
                <h1>删除答题记录</h1>
                <p>请确认是否删除当前学生的答题记录，删除后将无法恢复。</p>
            </div>

            <div class="danger-body">
                <div class="danger-card">
                    <h3>删除确认</h3>
                    <div class="kv-item">
                        <span class="kv-label">学生姓名</span>
                        <span class="kv-value"><asp:Label ID="LabelSname" runat="server" BackColor="#D5ECDE" Font-Bold="True"></asp:Label></span>
                    </div>
                    <div class="kv-item">
                        <span class="kv-label">学号</span>
                        <span class="kv-value"><asp:Label ID="LabelSnum" runat="server" BackColor="#D5ECDE"></asp:Label></span>
                    </div>
                    <div class="kv-item">
                        <span class="kv-label">成绩</span>
                        <span class="kv-value"><asp:Label ID="LabelScore" runat="server" BackColor="#D5ECDE"></asp:Label></span>
                    </div>
                </div>

                <div class="action-row">
                    <asp:LinkButton ID="LinkBtnDel" runat="server" OnClick="LinkBtnDel_Click" CssClass="btn btn-primary">确定删除</asp:LinkButton>
                    <asp:LinkButton ID="LinkBtnCancel" runat="server" OnClick="LinkBtnCancel_Click" CssClass="btn btn-secondary">返回</asp:LinkButton>
                </div>
            </div>
        </div>
    </form>
</body>
</html>