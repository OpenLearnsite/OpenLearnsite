---
quick_id: 260416-smi
title: 修复 student/showmission.aspx 交互式内容渲染开关图像状态不随文案同步的问题
status: completed
created: 2026-04-16
completed: 2026-04-16
type: quick
files_expected:
  - student/showmission.aspx
  - .planning/STATE.md
must_haves:
  - 先定位 student/showmission.aspx 中交互式内容渲染开关文案与图像状态不同步的前端根因。
  - 采用 brownfield 最小改动，仅修复当前开关视觉状态同步，不扩大到其它页面或重构现有渲染逻辑。
  - 完成 quick 工作流计划、执行记录、STATE.md 更新与原子提交。
verification:
  - git diff --check -- student/showmission.aspx .planning/STATE.md .planning/quick/260416-smi-student-showmission-interactive-toggle-sync/260416-smi-PLAN.md .planning/quick/260416-smi-student-showmission-interactive-toggle-sync/260416-smi-SUMMARY.md
---

# Quick Task 260416-smi Plan

## Task 1

检查 `student/showmission.aspx`、`App_Themes/Student/showmission.css` 与
`js/showmission.js` 中开关状态同步方式，确认“交互式内容渲染”开关
只更新了文案和 `aria-pressed`，但没有同步控制视觉状态的 `is-on` 类。

## Task 2

在 `student/showmission.aspx` 的页面内脚本中补充最小 UI 同步函数，确保
初始化和点击切换时都同步按钮类名、`aria-pressed` 和状态文案。

## Task 3

补充 quick 总结并更新 `.planning/STATE.md`，记录本次根因、修复策略、
验证结果与提交信息。
