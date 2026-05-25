---
quick_id: 260417-fwu
title: 修复 teacher/aiconfig.aspx 中“导入 JSON 配置”按钮文字与背景色冲突的问题
status: ready
created: 2026-04-17
type: quick
files_expected:
  - teacher/aiconfig.aspx
  - App_Themes/Teacher/aiconfig.css
must_haves:
  - 明确确认“导入 JSON 配置”按钮颜色异常的样式来源，优先检查 `teacher/Teach.master` 的全局 `main button` 规则与 `aiconfig.css` 的 `.ai-btn--green` 变体之间的层叠关系。
  - 修复保持最小范围，只影响 `teacher/aiconfig.aspx` 页头导入按钮，不扩大到全站按钮体系。
  - 导入按钮在默认、hover、focus 状态下都保持可读对比度，文字与图标不会再与背景混色。
  - 页面其余按钮（添加 AI 提供商、添加提示词、添加技能、弹窗内按钮）视觉不被意外回归。
---

# Quick Task 260417-fwu Plan

## Task 1

排查 `teacher/aiconfig.aspx` 的按钮样式层叠：核对页头“导入 JSON 配置”按钮使用的 `ai-btn ai-btn--green` 类、`App_Themes/Teacher/aiconfig.css` 中对应的绿色按钮定义，以及 `teacher/Teach.master` 里对 `main button` 的全局按钮样式。重点确认该按钮为何会出现“文字和背景色一致”的观感，当前最可能根因是教师母版的通用按钮底色/文字色规则仍在命中该按钮，而本页绿色变体没有做足够明确的局部收口。

**验证：** 能明确写出冲突来自哪组选择器、谁覆盖了谁、为什么问题只需要在 `aiconfig` 页面局部修复。

## Task 2

在 `App_Themes/Teacher/aiconfig.css` 中做最小修复：仅针对 `teacher/aiconfig.aspx` 页头导入按钮补充更明确的局部样式作用域（必要时可在 `teacher/aiconfig.aspx` 为按钮补一个更稳定的语义类名），把默认/hover/focus 的背景色、文字色、边框和阴影固定为与页面蓝绿系卡片一致的可读按钮样式；不要改动全局 `Teach.master` 按钮规则，也不要顺手重做其他按钮体系。

**验证：** 变更只落在 `teacher/aiconfig.aspx` 与/或 `App_Themes/Teacher/aiconfig.css`；通过 diff 可看出修复目标仅限导入按钮局部选择器。

## Task 3

执行回归检查：确认“导入 JSON 配置”按钮在列表卡片头部恢复为清晰可见的独立底色，文字和图标在默认、hover、focus 状态下均有足够对比；同时检查“添加 AI 提供商”和弹窗内按钮没有被同一修复误伤。自动化验证以样式结构检查为主，可结合 grep/diff 确认新增选择器准确命中导入按钮。

**验证：** 至少完成一次自动化检查（例如 `git diff -- teacher/aiconfig.aspx App_Themes/Teacher/aiconfig.css` 或针对新增选择器的 grep），并附带页面联调检查清单。
