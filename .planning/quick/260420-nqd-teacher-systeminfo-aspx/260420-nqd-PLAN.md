---
quick_id: 260420-nqd
title: 检查并修正 teacher/systeminfo.aspx 页面的网站平台版本来源
status: in_progress
created: 2026-04-20
type: quick
files_expected:
  - teacher/systeminfo.aspx.cs
  - Tests/TeacherRegressionTests/TeacherRegressionTests.cs
  - .planning/STATE.md
must_haves:
  - 必须确认 `teacher/systeminfo.aspx` 中“网站平台版本”当前是否读取了与项目版本治理一致的真值来源。
  - 若来源不正确，修复必须最小化，只让该字段显示来自 `release.log` 的平台版本，不再混入无关版本文案或硬编码值。
  - 保留 quick workflow 工件与原子提交，最终更新 `.planning/STATE.md` 的 Quick Tasks Completed 表。
verification:
  - git diff --check -- teacher/systeminfo.aspx.cs Tests/TeacherRegressionTests/TeacherRegressionTests.cs .planning/quick/260420-nqd-teacher-systeminfo-aspx/260420-nqd-PLAN.md .planning/quick/260420-nqd-teacher-systeminfo-aspx/260420-nqd-SUMMARY.md .planning/STATE.md
  - npm test -- --runInBand Tests/TeacherRegressionTests/TeacherRegressionTests.cs
  - grep -n "Label6.Text =\|SysVerUpdate\|release.log" teacher/systeminfo.aspx.cs Tests/TeacherRegressionTests/TeacherRegressionTests.cs
---

# Quick Task 260420-nqd Plan

## Objective

检查 `teacher/systeminfo.aspx` 页面“网站平台版本”的实际赋值来源，确认是否仍遵守
`release.log` 作为唯一版本真值的项目契约；若存在旧来源拼接，则收口为仅显示当前平台版本真值。

## Context

- @teacher/systeminfo.aspx
- @teacher/systeminfo.aspx.cs
- @App_Code/Common/WordProcess.cs
- @CONTRIBUTING.md
- @Tests/TeacherRegressionTests/TeacherRegressionTests.cs
- @.planning/STATE.md

- `CONTRIBUTING.md` 已明确约定：`release.log` 是系统当前版本号的唯一权威来源。
- `teacher/systeminfo.aspx.cs` 当前通过 `CurrentBuildInfo().Version` 读取 `release.log` 版本，但 `Label6` 仍额外拼接 `WordProcess.SysVerUpdate()`。
- `WordProcess.SysVerUpdate()` 返回的是硬编码日期字符串 `2026-1-27`，不是当前发布版本号，也不属于平台版本真值来源。

## Task 1

<task type="auto">
  <name>确认页面版本字段的实际来源与偏差</name>
  <files>teacher/systeminfo.aspx.cs, App_Code/Common/WordProcess.cs, CONTRIBUTING.md</files>
  <action>确认“网站平台版本”字段是否混用了 `release.log` 版本与旧的硬编码更新日期，判断其是否违背当前版本治理契约。</action>
  <verify>
    <automated>grep -n "Label6.Text =\|SysVerUpdate\|release.log" teacher/systeminfo.aspx.cs App_Code/Common/WordProcess.cs CONTRIBUTING.md</automated>
  </verify>
  <done>定位根因为 `Label6` 混入了 `SysVerUpdate()` 硬编码日期，导致展示值不再是纯粹的 `release.log` 版本真值。</done>
</task>

## Task 2

<task type="auto">
  <name>收口 systeminfo 页面的网站平台版本展示</name>
  <files>teacher/systeminfo.aspx.cs, Tests/TeacherRegressionTests/TeacherRegressionTests.cs</files>
  <action>把 `Label6` 的赋值改为仅展示平台名与 `buildInfo.Version`，不再拼接 `SysVerUpdate()`；同步更新源码级回归测试，锁定“systeminfo 页面网站平台版本必须只信任 release.log 版本真值”的契约。</action>
  <verify>
    <automated>git diff --check -- teacher/systeminfo.aspx.cs Tests/TeacherRegressionTests/TeacherRegressionTests.cs</automated>
    <automated>grep -n "Label6.Text =\|SysVerUpdate\|release.log" teacher/systeminfo.aspx.cs Tests/TeacherRegressionTests/TeacherRegressionTests.cs</automated>
  </verify>
  <done>`teacher/systeminfo.aspx` 中“网站平台版本”仅显示 `release.log` 版本真值，且相关回归测试同步更新。</done>
</task>

## Success Criteria

- `teacher/systeminfo.aspx` 的“网站平台版本”只显示当前平台版本真值，不混入硬编码更新日期。
- 修复仅改动必要代码与对应回归测试。
- quick 计划、验证、summary、`.planning/STATE.md` 更新与原子提交全部完成。
