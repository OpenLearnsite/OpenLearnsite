---
phase: quick-260903-exs-export-students-excel-current-class
plan: 260903-exs
subsystem: teacher-manage
tags: [students, export, excel, teacher-manage, dal, bll]
requires: []
provides:
  - 教师端“课堂管理中心 - 学生名册与权限”数据管理中“导出学生信息”支持导出当前选中班级学生基本信息
  - DAL/BLL 补齐 `StudentsToExcel(int Sgrade, int Sclass)` 并恢复无参 `StudentsToExcel()` 和 `TermExcel(int hid)`
  - `DataExcel.DataSetToExcel` 增加前置缓冲清理与安全终止响应处理
affects: [teacher-teachermanage, students-dal, students-bll, data-excel]
tech-stack:
  added: []
  patterns: [scoped-export, clean-response-stream]
key-files:
  created:
    - .planning/quick/260903-exs-export-students-excel-current-class/260903-exs-PLAN.md
    - .planning/quick/260903-exs-export-students-excel-current-class/260903-exs-SUMMARY.md
  modified:
    - App_Code/Dal/Students.cs
    - App_Code/Bll/Students.cs
    - App_Code/Common/DataExcel.cs
    - teacher/teachermanage.aspx
    - teacher/teachermanage.aspx.cs
    - Tests/TeacherRegressionTests/TeacherRegressionTests.cs
key-decisions:
  - "按照方案 2 支持仅导出当前选中班级学生信息（年级与班级过滤，按学号升序），同时保留无参重载以维持向下兼容。"
  - "在 DataExcel.DataSetToExcel 中补充 resp.Clear()，防止响应流中残留 HTML 导致 Excel 文件损坏或浏览器解析失败。"
patterns-established:
  - "导出文件流处理应在设置 Header 前调用 Response.Clear()，并在 Response.End() 捕获 ThreadAbortException。"
requirements-completed:
  - "定位导出按钮无响应且页面回滚到顶部的根因"
  - "实现仅导出当前选中班级学生信息功能"
  - "补齐 DAL 与 BLL 历史遗留空桩方法"
  - "补充回归测试并验证通过"
duration: 0min
completed: 2026-09-03
---

# Quick task 260903-exs summary

**修复了教师页面“课堂管理中心 - 学生名册与权限 - 数据管理”中“导出学生信息”按钮点击后页面回滚顶部且无下载的问题，补齐了 DAL/BLL 曾被误清空的导出方法，并按照用户选择实现仅导出当前选中班级学生信息。**

## Accomplishments

- 确认根因：历史重构中 `App_Code/Dal/Students.cs` 的 `StudentsToExcel()` 被误置为空实现，导致 ASP.NET 仅完成页面回发（PostBack）重新渲染整页 HTML，表现为页面回滚顶部无任何文件下载。
- DAL 层补齐 `StudentsToExcel(int Sgrade, int Sclass)`，通过 `Sgrade` 和 `Sclass` 进行精确筛选并按学号排序；同时恢复全校 `StudentsToExcel()` 和 `TermExcel(int hid)` 历史导出方法。
- BLL 层补充对应方法重载 `StudentsToExcel(int Sgrade, int Sclass)`。
- 教师端页面 `teacher/teachermanage.aspx.cs` 更新 `BtnExcel_Click` 逻辑，读取当前选中的年级和班级并调用按班导出；更新 `teacher/teachermanage.aspx` 按钮 ToolTip 为“将本班学生的基本信息导出Excel”。
- `App_Code/Common/DataExcel.cs` 在向 Response 输出 Excel 前增加 `resp.Clear()`，对文件名进行 UTF-8 URL 编码并安全处理 `ThreadAbortException`。
- 在 `Tests/TeacherRegressionTests/TeacherRegressionTests.cs` 中增加回归测试并验证通过。

## Verification

- `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter TeacherManage_ExportStudents_ShouldCallExportWithSelectedGradeAndClass`
  结果：1 Passed, 0 Failed.
