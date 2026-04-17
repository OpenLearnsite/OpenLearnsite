---
quick_id: 260416-smt
title: 排查并修复 student/showmission.aspx 页面样式不正常，确认 StylesheetTheme="Student" 与主题 CSS 自动注入的影响
status: ready
created: 2026-04-16
type: quick
files_expected:
  - student/showmission.aspx
  - App_Themes/Student/htmledit.css
  - App_Themes/Student/htmleditor.css
  - .planning/STATE.md
must_haves:
  - 先定位 showmission 页面样式异常的根因，并确认是否与过量 CSS 注入或 `StylesheetTheme="Student"` 有关。
  - 修复应保持 brownfield 最小改动，不破坏 `student/htmledit.aspx` 与 `student/htmleditor.aspx` 原有布局。
  - quick 工作流产物、STATE.md 更新与原子提交完整。
---

# Quick Task 260416-smt Plan

## Task 1

检查 `student/showmission.aspx`、`student/Scm.master` 与 `App_Themes/Student/*.css` 的实际样式来源，确认页面异常是否来自 `StylesheetTheme="Student"` 自动注入的无关 CSS。

## Task 2

对确认的污染样式做最小作用域收敛：优先修改产生全局副作用的主题 CSS，使其仅在 `student/htmledit.aspx` / `student/htmleditor.aspx` 对应页面结构下生效，而不是影响所有 Student 主题页面。

## Task 3

补充 quick 总结和 `.planning/STATE.md`，记录根因、修复方式与验证结果，并完成一次原子提交。
