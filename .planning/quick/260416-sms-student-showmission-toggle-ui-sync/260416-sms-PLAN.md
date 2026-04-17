---
quick_id: 260416-sms
title: 检查并修复 student/showmission.aspx 其余开关控件的 UI 状态同步问题
status: completed
created: 2026-04-16
completed: 2026-04-16
type: quick
files_expected:
  - student/showmission.aspx
  - js/showmission.js
  - .planning/STATE.md
must_haves:
  - 审查 `student/showmission.aspx` 页所有开关控件的前端逻辑与样式契约，确认哪些控件仍存在文案、`aria-pressed` 与图像状态不同步风险。
  - 采用 brownfield 最小改动，修复仍有问题的开关，不扩大到其它学生页或重构整套渲染逻辑。
  - 完成 quick 工作流计划、执行记录、STATE.md 更新与原子提交。
verification:
  - git diff --check -- student/showmission.aspx js/showmission.js .planning/STATE.md .planning/quick/260416-sms-student-showmission-toggle-ui-sync/260416-sms-PLAN.md .planning/quick/260416-sms-student-showmission-toggle-ui-sync/260416-sms-SUMMARY.md
---

# Quick Task 260416-sms Plan

## Task 1

检查 `student/showmission.aspx`、`App_Themes/Student/showmission.css` 与
`js/showmission.js` 的开关状态契约，确认页面视觉状态依赖
`.prog-toggle-switch.is-on`，并逐一核对“交互式内容渲染”、“Markdown 渲染”、
“Reveal 演示文稿”三处开关是否都同步更新按钮样式、`aria-pressed` 和状态文案。

## Task 2

在不改变既有渲染链路的前提下，对 `student/showmission.aspx` 与
`js/showmission.js` 做最小修复：统一按钮 UI 状态同步方式，补齐缺失的
Reveal 切换入口，并修正初始标记与运行状态不一致的开关默认态。

## Task 3

补充 quick 总结并更新 `.planning/STATE.md`，记录本次审查范围、根因、
修复策略、验证结果与提交信息。
