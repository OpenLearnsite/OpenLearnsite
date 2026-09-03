---
quick_id: 260903-exs
title: 修复教师端学生名册数据管理中导出学生信息功能并支持仅导出当前选中班级
status: completed
created: 2026-09-03
type: quick
files_expected:
  - App_Code/Dal/Students.cs
  - App_Code/Bll/Students.cs
  - App_Code/Common/DataExcel.cs
  - teacher/teachermanage.aspx
  - teacher/teachermanage.aspx.cs
  - Tests/TeacherRegressionTests/TeacherRegressionTests.cs
  - .planning/STATE.md
must_haves:
  - 必须在 DAL/BLL 层实现 `StudentsToExcel(int Sgrade, int Sclass)`，仅导出当前选中年级和班级的学生信息。
  - 必须在 DAL/BLL 层保留/补齐原有的无参 `StudentsToExcel()` 和 `TermExcel(int hid)` 实现，避免回归历史调用。
  - 必须在 `teacher/teachermanage.aspx.cs` 的 `BtnExcel_Click` 中传入当前选中的 `DDLgrade` 与 `DDLclass`。
  - 必须在 `App_Code/Common/DataExcel.cs` 中确保在向 Response 输出前调用 `resp.Clear()` 并安全处理响应结束，避免前置缓冲污染或页面重刷回顶。
  - 增加自动化/回归测试，验证代码契约与调用链。
verification:
  - dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter TeacherManage
---

# Quick Task 260903-exs Plan

## Objective

修复教师端“课堂管理中心 - 学生名册与权限 - 数据管理”中“导出学生信息”按钮无下载且页面回滚到顶部的问题，补齐 DAL/BLL 层被误清空的导出实现，并按照用户选择的方案 2 支持仅导出当前选中的班级学生信息。

## Context

- `teacher/teachermanage.aspx`: 包含 `BtnExcel` 按钮，Tooltip 说明为导出学生信息。
- `teacher/teachermanage.aspx.cs`: `BtnExcel_Click` 原调用无参 `stu.StudentsToExcel()`。
- `App_Code/Bll/Students.cs`: 包含 `StudentsToExcel()` 委托调用，缺少 `(int Sgrade, int Sclass)` 重载。
- `App_Code/Dal/Students.cs`: `StudentsToExcel()` 与 `TermExcel(int hid)` 在历史重构中被误置空为桩方法，导致回发时未输出任何响应头和流，浏览器直接重新渲染 HTML 回滚到页面顶部。
- `App_Code/Common/DataExcel.cs`: `DataSetToExcel` 负责向 HTTP Response 写入 Excel 文件流，缺少 `resp.Clear()` 清理可能存在的前置缓冲区。

## Task 1: 补齐 DAL 与 BLL 导出实现与重载

<task type="auto">
  <name>补齐 DAL 与 BLL 导出实现</name>
  <files>App_Code/Dal/Students.cs, App_Code/Bll/Students.cs, App_Code/Common/DataExcel.cs</files>
  <action>
  1. 在 `App_Code/Dal/Students.cs` 中实现 `StudentsToExcel(int Sgrade, int Sclass)`（筛选年级班级，按学号升序）及无参 `StudentsToExcel()` 和 `TermExcel(int hid)`。
  2. 在 `App_Code/Bll/Students.cs` 中提供对应的 `StudentsToExcel(int Sgrade, int Sclass)` 方法。
  3. 在 `App_Code/Common/DataExcel.cs` 的 `DataSetToExcel` 开头加入 `resp.Clear()` 并捕获 `ThreadAbortException`。
  </action>
  <verify>代码语法编译无误</verify>
  <done>DAL与BLL具备导出当前班级及全校学生Excel的方法。</done>
</task>

## Task 2: 改造教师端页面与后台事件

<task type="auto">
  <name>改造教师端页面与后台事件</name>
  <files>teacher/teachermanage.aspx, teacher/teachermanage.aspx.cs</files>
  <action>
  1. 更新 `teacher/teachermanage.aspx.cs` 中 `BtnExcel_Click`，读取 `DDLgrade.SelectedValue` 与 `DDLclass.SelectedValue`，调用 `stu.StudentsToExcel(Sgrade, Sclass)`。
  2. 更新 `teacher/teachermanage.aspx` 中 `BtnExcel` 的 ToolTip 为“将本班学生的基本信息导出Excel”。
  </action>
  <verify>代码无语法错误，逻辑完整</verify>
  <done>点击按钮将导出当前选中班级学生信息。</done>
</task>

## Task 3: 增加回归测试并验证

<task type="auto">
  <name>增加回归测试并验证</name>
  <files>Tests/TeacherRegressionTests/TeacherRegressionTests.cs</files>
  <action>
  在 `Tests/TeacherRegressionTests/TeacherRegressionTests.cs` 中添加对 `teachermanage.aspx` / `teachermanage.aspx.cs` 导出按钮及 DAL 导出方法的源码级契约测试，并执行测试验证。
  </action>
  <verify>
  dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter TeacherManage
  </verify>
  <done>测试通过，代码逻辑完备且可验证。</done>
</task>
