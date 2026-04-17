---
quick_id: 260416-smr
title: 修复 student/showmission.aspx 操作面板在 Student 主题下未固定到右侧的问题
status: completed
created: 2026-04-16
completed: 2026-04-16
type: quick
files_expected:
  - App_Themes/Student/showmission.css
  - .planning/STATE.md
must_haves:
  - 基于当前 `student/showmission.aspx` 与 Student 主题样式定位操作面板布局异常的根因。
  - 采用 brownfield 最小改动，仅修复 `showmission` 页双栏布局，不扩大到其它学生页。
  - 完成 quick 工作流计划、执行记录、STATE.md 更新与原子提交。
verification:
  - git diff --check -- App_Themes/Student/showmission.css .planning/STATE.md .planning/quick/260416-smr-student-showmission-right-sidebar/260416-smr-PLAN.md .planning/quick/260416-smr-student-showmission-right-sidebar/260416-smr-SUMMARY.md
---

# Quick Task 260416-smr Plan

## Task 1

检查 `student/showmission.aspx`、`App_Themes/Student/showmission.css` 与
`App_Themes/Student/StyleSheet.css` 的实际级联关系，确认“操作面板”
没有留在右侧的直接覆盖源。

## Task 2

在 `App_Themes/Student/showmission.css` 中对 `#showcontent.prog-grid`
补充局部高优先级覆盖，恢复主内容在左、操作面板在右的双栏布局，同时保留小屏单栏回落。

## Task 3

补充 quick 总结并更新 `.planning/STATE.md`，记录本次根因、修复策略与验证结果。
