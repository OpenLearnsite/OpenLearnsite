<%@ Page Language="C#" AutoEventWireup="true" CodeFile="surveyanalysis.aspx.cs" Inherits="webform_surveyanalysis" ResponseEncoding="utf-8" Culture="zh-CN" UICulture="zh-CN" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>调查统计</title>
    <link href="../js/css/tailwind-utilities-2.2.19.min.css" rel="stylesheet">
    <link rel="stylesheet" type="text/css" href="../css/theme/teacher/Analysis.css" />
    <style type="text/css">
        .analysis-page { background: #f8fafc; min-height: 100vh; }
        .analysis-header { background: linear-gradient(135deg, #312e81 0%, #4338ca 100%); color: white; padding: 2rem; }
        .analysis-header h1 { margin: 0 0 0.5rem 0; font-size: 1.75rem; }
        .analysis-header p { margin: 0; opacity: 0.9; }
        .analysis-body { padding: 1.5rem; max-width: 1400px; margin: 0 auto; }
        .section { background: white; border-radius: 0.75rem; padding: 1.25rem; margin-bottom: 1.25rem; box-shadow: 0 1px 3px rgba(0,0,0,0.1); }
        .section-title { font-size: 1.125rem; font-weight: 600; margin: 0 0 1rem 0; color: #1e293b; border-bottom: 1px solid #e2e8f0; padding-bottom: 0.75rem; }
        .stats-row { display: flex; gap: 0.75rem; flex-wrap: wrap; margin-bottom: 1rem; }
        .stat-card { background: white; border-radius: 0.5rem; padding: 0.75rem 1rem; flex: 1; min-width: 120px; box-shadow: 0 1px 3px rgba(0,0,0,0.1); }
        .stat-card h3 { margin: 0; font-size: 1.25rem; color: #1e40af; }
        .stat-card p { margin: 0.25rem 0 0 0; color: #64748b; font-size: 0.75rem; }
        .score-table { width: 100%; border-collapse: collapse; }
        .score-table th, .score-table td { padding: 0.6rem 0.75rem; text-align: left; border-bottom: 1px solid #e2e8f0; }
        .score-table th { background: #f8fafc; font-weight: 600; color: #475569; }
        .score-table tr:hover { background: #f8fafc; }
        .q-block { border: 1px solid #e2e8f0; border-radius: 8px; padding: 14px; margin-bottom: 14px; }
        .q-title { font-weight: 700; color: #0f172a; margin-bottom: 10px; }
        .q-type { font-size: 12px; color: #6366f1; font-weight: 600; margin-left: 6px; }
        .survey-bar { display: flex; align-items: center; gap: 8px; margin: 5px 0; }
        .survey-bar .label { width: 320px; font-size: 13px; color: #334155; }
        .survey-bar .track { flex: 1; height: 16px; background: #eef2ff; border-radius: 8px; overflow: hidden; min-width: 80px; }
        .survey-bar .fill { height: 100%; background: #6366f1; }
        .survey-bar .count { width: 110px; text-align: right; color: #475569; font-size: 12px; }
        .answer-details { margin: 6px 0; }
        .answer-details summary { cursor: pointer; color: #4338ca; font-weight: 600; font-size: 13px; }
        .answer-details summary:hover { text-decoration: underline; }
        .answer-list { margin: 6px 0; padding-left: 1.2em; }
        .answer-list li { margin: 3px 0; color: #334155; font-size: 13px; }
        .answer-name { color: #6366f1; font-weight: 600; margin-right: 6px; }
        .no-data { color: #94a3b8; font-style: italic; }
        .error-list { display: flex; flex-wrap: wrap; gap: 0.5rem; }
        .error-tag { background: #fee2e2; color: #991b1b; padding: 0.25rem 0.75rem; border-radius: 0.5rem; font-size: 0.75rem; }
        .error-tag.not-signed { background: #f1f5f9; color: #94a3b8; }
        .no-student { color: #94a3b8; font-style: italic; }
        .stu-name-link { color: #4338ca; font-weight: 600; text-decoration: none; cursor: pointer; }
        .stu-name-link:hover { text-decoration: underline; }
        .stu-detail-body { margin: 8px 0 8px 8px; }
        .q-a { margin: 6px 0; }
        .q-a-q { color: #475569; font-weight: 600; font-size: 13px; }
        .q-a-a { color: #0f172a; font-size: 13px; margin-top: 2px; }
        .filter-bar { display: flex; flex-wrap: wrap; gap: 14px; align-items: center; }
        .filter-bar select { padding: 4px 8px; border-radius: 6px; border: 1px solid #cbd5e1; font-size: 14px; }
        .del-link { color: #dc2626; text-decoration: none; font-size: 13px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="analysis-page">
        <div class="analysis-header">
            <h1>调查统计</h1>
            <p>按班级查看问卷填写情况，并统计每题回答分布</p>
        </div>
        <div class="analysis-body">
            <div class="section">
                <div class="filter-bar">
                    <div><label>年级：</label><select id="ddlGrade" name="ddlGrade" onchange="this.form.submit();"><asp:Literal ID="LitGradeOptions" runat="server" /></select></div>
                    <div><label>班级：</label><select id="ddlClass" name="ddlClass" onchange="this.form.submit();"><asp:Literal ID="LitClassOptions" runat="server" /></select></div>
                    <div><label>调查：</label><select id="ddlSid" name="ddlSid" onchange="this.form.submit();"><asp:Literal ID="LitSurveyOptions" runat="server" /></select></div>
                </div>
            </div>
            <asp:Literal ID="LitContent" runat="server" />
        </div>
    </div>
    </form>
</body>
</html>
