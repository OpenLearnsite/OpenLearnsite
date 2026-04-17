---
quick_id: 260416-smi
title: 修复 student/showmission.aspx 交互式内容渲染开关图像状态不随文案同步的问题
status: completed
completed: 2026-04-16
files_changed:
  - student/showmission.aspx
  - .planning/STATE.md
verification:
  - git diff --check -- student/showmission.aspx .planning/STATE.md .planning/quick/260416-smi-student-showmission-interactive-toggle-sync/260416-smi-PLAN.md .planning/quick/260416-smi-student-showmission-interactive-toggle-sync/260416-smi-SUMMARY.md
---

# Quick Task 260416-smi Summary

## Delivered

- 确认根因不在样式文件本身，而在 `student/showmission.aspx` 的交互式开关脚本只更新了 `aria-pressed` 和“当前：开启/关闭”文案，没有同步 `showmission.css` 用来驱动滑块外观的 `is-on` 类。
- 在页面内联脚本中提取 `updateInteractiveToggleUI()`，统一处理按钮类名、`aria-pressed` 和状态文案，并在初始化与点击切换两条路径复用该逻辑。
- 保持现有渲染检测、内容切换和本地存储逻辑不变，避免扩大到 `js/showmission.js` 或其它开关行为。

## Verification

- `git diff --check -- student/showmission.aspx .planning/STATE.md .planning/quick/260416-smi-student-showmission-interactive-toggle-sync/260416-smi-PLAN.md .planning/quick/260416-smi-student-showmission-interactive-toggle-sync/260416-smi-SUMMARY.md`

## Notes

- 这次没有改 CSS，因为视觉样式已由 `.prog-toggle-switch.is-on` 正常定义；问题仅在交互脚本未把运行状态映射到该类名。
