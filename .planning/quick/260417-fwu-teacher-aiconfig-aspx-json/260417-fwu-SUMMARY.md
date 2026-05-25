---
quick_id: 260417-fwu
title: 修复 teacher/aiconfig.aspx 中“导入 JSON 配置”按钮文字与背景色冲突的问题
status: completed
created: 2026-04-17
completed: 2026-04-17
code_commits:
  - 3c39957
files_modified:
  - teacher/aiconfig.aspx
  - App_Themes/Teacher/aiconfig.css
---

# Quick Task 260417-fwu Summary

## Result

已在 `teacher/aiconfig.aspx` 页头的“导入 JSON 配置”按钮上增加局部语义类 `ai-btn--import`，并在 `App_Themes/Teacher/aiconfig.css` 中仅对该按钮补充更高优先级的默认、hover、focus、active 样式，避免继续被 `teacher/Teach.master` 里的 `:where(main ... button ...)` 全局按钮外观稀释。

## Root Cause

- `teacher/Teach.master` 提供了全局 `:where(main input[type="button"], main input[type="submit"], main button, main .button)` 按钮规则。
- `teacher/aiconfig.aspx` 的导入按钮原先只依赖 `.ai-btn.ai-btn--green`，在当前层叠下会被母版按钮规则继续带入浅色边框、背景与 focus 样式，导致绿色按钮的文字/背景对比不稳定。
- 问题是局部页面按钮样式收口不够，不需要改全站母版，只需在 aiconfig 页面针对导入按钮单点加固。

## Tasks

### Task 1 - 样式层叠排查

- 确认按钮节点为 `class="ai-btn ai-btn--green"`。
- 确认 `App_Themes/Teacher/aiconfig.css` 仅提供了绿色变体基础样式。
- 确认冲突源来自 `teacher/Teach.master` 的全局 `main button` 外观规则。

### Task 2 - 最小局部修复

- 在 `teacher/aiconfig.aspx` 为导入按钮补充 `ai-btn--import`。
- 在 `App_Themes/Teacher/aiconfig.css` 中仅为 `.ai-config .lesson-card__head .ai-btn--import` 增加局部覆盖。
- 未修改 `teacher/Teach.master`，未扩散到其他按钮体系。

### Task 3 - 回归检查

- 已执行 `git diff -- teacher/aiconfig.aspx App_Themes/Teacher/aiconfig.css`，确认 diff 仅落在计划范围文件。
- 已确认新增选择器只命中导入按钮语义类 `ai-btn--import`。
- 联调检查清单：
  - “导入 JSON 配置”按钮默认态保持绿色底 + 浅色文字。
  - hover 态保持绿色层级变化，不退回母版浅灰按钮观感。
  - focus 态使用绿色 focus ring，文字/图标仍清晰可读。
  - “添加 AI 提供商”按钮仍沿用原有 `ai-btn--primary` 外观。
  - 弹窗内“取消 / 保存 / 导入”按钮未被本次选择器误伤。

## Commits

- `3c39957` `fix(260417-fwu): scope aiconfig import button styles`

## Deviations from Plan

None - plan executed as written.

## Self-Check

PASSED

- Summary file created at `.planning/quick/260417-fwu-teacher-aiconfig-aspx-json/260417-fwu-SUMMARY.md`
- Code commit exists: `3c39957`
