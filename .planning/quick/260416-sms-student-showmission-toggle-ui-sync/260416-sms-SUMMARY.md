---
quick_id: 260416-sms
title: 检查并修复 student/showmission.aspx 其余开关控件的 UI 状态同步问题
status: completed
completed: 2026-04-16
files_changed:
  - student/showmission.aspx
  - js/showmission.js
  - .planning/STATE.md
verification:
  - git diff --check -- student/showmission.aspx js/showmission.js .planning/STATE.md .planning/quick/260416-sms-student-showmission-toggle-ui-sync/260416-sms-PLAN.md .planning/quick/260416-sms-student-showmission-toggle-ui-sync/260416-sms-SUMMARY.md
---

# Quick Task 260416-sms Summary

## Delivered

- 审查 `student/showmission.aspx` 页三个相关开关后，确认样式契约统一依赖 `showmission.css` 中的 `.prog-toggle-switch.is-on`；此前“交互式内容渲染”已修复，但其余开关仍存在初始标记与真实状态不一致、以及 Reveal 开关未绑定点击行为的问题。
- 在 `js/showmission.js` 中提取共享的 `syncToggleState(...)`，让 Markdown 与 Reveal 两个开关都通过同一逻辑同步按钮 `is-on` 类、`aria-pressed` 与状态文案，降低再次出现“文字变了但图像没变”的回归风险。
- 在 `student/showmission.aspx` 中补上 `Reveal 演示文稿` 开关的 `onclick="toggleMissionReveal()"`，并把页面初始标记调整为与默认运行态一致，确保首屏和点击切换都能正确反映 UI 状态。

## Verification

- `git diff --check -- student/showmission.aspx js/showmission.js .planning/STATE.md .planning/quick/260416-sms-student-showmission-toggle-ui-sync/260416-sms-PLAN.md .planning/quick/260416-sms-student-showmission-toggle-ui-sync/260416-sms-SUMMARY.md`

## Notes

- 本次没有改 `showmission.css`，因为问题不在样式定义缺失，而在部分开关没有稳定把运行状态映射到该样式契约。
