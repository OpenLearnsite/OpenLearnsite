---
quick_id: 260417-gbz
title: 修复 teacher/aiconfig.aspx 导入 JSON 弹窗底部“导入”按钮文字不可见问题
status: ready
created: 2026-04-17
type: quick
files_expected:
  - teacher/aiconfig.aspx
  - App_Themes/Teacher/aiconfig.css
must_haves:
  - 明确记录根因：弹窗底部“导入”按钮主要依赖 `bg-green-600`、`text-white`、`hover:bg-green-700` 等 utility classes，但该页面并没有可保证生效的 Tailwind/utility 运行时，这些类名在当前页可能只是字符串而不是有效样式。
  - 修复必须保持最小范围，只作用于导入 JSON 弹窗底部“导入”按钮，不顺手重做其他头部按钮、卡片按钮或其他弹窗按钮体系。
  - 修复后按钮默认、hover、focus 状态下文字与图标均清晰可见，且不再依赖页面是否激活 utility classes。
  - 优先使用 `aiconfig.aspx` + `aiconfig.css` 的局部语义类收口，不改 `teacher/Teach.master`，也不引入新的全局样式依赖。
---

# Quick Task 260417-gbz Plan

## Task 1

检查 `teacher/aiconfig.aspx` 导入 JSON 弹窗底部“导入”按钮的实际样式来源：对照按钮当前仅使用的 utility 风格类（如 `bg-green-600`、`text-white`、`rounded-lg`、`flex` 等）与 `App_Themes/Teacher/aiconfig.css` 现有规则，确认这个按钮不像页头导入按钮那样拥有稳定的本地语义类样式。明确把问题归因为：该按钮依赖的 utility classes 在本页并不保证已启用，因此一旦这些类没有实际 CSS 映射，按钮就会退回母版/浏览器默认样式，造成文字不可见或对比度失衡。

**验证：** 能明确指出按钮当前依赖的是哪几组 utility classes、`aiconfig.css` 没有为该按钮提供哪类本地兜底样式，以及为什么这属于“页面局部样式契约缺失”而不是 JS 行为问题。

## Task 2

在 `teacher/aiconfig.aspx` 为导入 JSON 弹窗底部“导入”按钮增加一个仅服务于该按钮的语义类（例如 `ai-import-modal__submit`），并在 `App_Themes/Teacher/aiconfig.css` 中为这个语义类补齐默认、hover、focus、active 的背景色、文字色、边框、阴影与布局样式。保留现有结构与点击行为，不修改 `importJsonConfig()` 逻辑，不扩大影响到弹窗底部“取消”按钮或页头 `ai-btn--import` 按钮。

**验证：** diff 仅落在 `teacher/aiconfig.aspx` 与 `App_Themes/Teacher/aiconfig.css`；新增选择器命中范围清晰，只覆盖导入 JSON 弹窗底部“导入”按钮。

## Task 3

做最小回归检查：确认导入 JSON 弹窗打开后，底部“导入”按钮在默认、hover、focus 状态下均保持绿色主操作样式，文字和图标可读；同时确认本次修复没有依赖 utility classes 是否存在，且不会误伤页头导入按钮、弹窗“取消”按钮和其他 modal 主按钮。自动化验证以结构检查为主，优先使用 diff/grep 确认新增语义类与局部样式选择器已经建立稳定对应关系。

**验证：** 至少执行一次 `git diff -- teacher/aiconfig.aspx App_Themes/Teacher/aiconfig.css`，并附带联调清单：弹窗底部“导入”按钮可见、页头“导入 JSON 配置”按钮外观不变、其余 modal 按钮未被误伤。
