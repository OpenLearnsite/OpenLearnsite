---
quick_id: 260417-epw
title: 修正 teacher/missionedit.aspx 中 Vditor 工具栏按钮被意外套用圆角样式的问题
status: ready
created: 2026-04-17
type: quick
files_expected:
  - teacher/missionedit.aspx
  - App_Themes/Teacher/missionedit.css
must_haves:
  - 明确定位 `teacher/missionedit.aspx` 中 Vditor 按钮异常圆角的真实样式来源，而不是只做盲目覆盖。
  - 修复仅作用于 `missionedit` 页面的 Vditor 工具栏/按钮，不影响页面自己的主操作按钮与其他编辑器页面。
  - 保持 Vditor 现有切换、粘贴控制和保存同步逻辑不变。
  - quick 工作流产物完整，执行时可通过样式检查与页面联调验证修复结果。
---

# Quick Task 260417-epw Plan

## Task 1

排查 `teacher/missionedit.aspx` 的样式层叠来源：检查页面引入的 `course-content-add.css`、`missionedit.css`、Vditor 自带样式以及母版/主题中的通用 `button` 或圆角规则，确认究竟是哪一组选择器把本页 Vditor 工具栏按钮错误地拉成圆角；同时对照同样接入 Vditor 的其他教师页（优先 `teacher/courseedit.aspx`）确认是否是 `missionedit` 独有问题。

**验证：** 能给出明确结论：异常来自哪条规则、为什么只在当前页面触发、哪些选择器/层级需要收口。

## Task 2

在 `App_Themes/Teacher/missionedit.css` 中做最小范围修复：基于 Task 1 的结论，为 `missionedit-page` 下的 Vditor 工具栏按钮、分隔项和相关交互态补充精确作用域样式，去掉不该继承的圆角/外观，恢复与 Vditor 原生工具栏一致的按钮形态；不要改动 `.content-add-primary`、`.content-add-secondary` 和页面自有操作按钮视觉。

**验证：** 样式改动只落在 `missionedit.css`（除非 Task 1 证明必须调整页面标记）；通过选择器检查可看出修复仅命中 `missionedit` 页内的 Vditor 结构。

## Task 3

执行回归验证：确认 `teacher/missionedit.aspx` 切换到 Vditor 后工具栏按钮圆角恢复正常，KindEditor/WangEditor 显示不受影响，页面底部“修改活动 / 返回学案”按钮仍保持当前卡片化样式；如需辅助定位，可在浏览器 DevTools 或自动化截图中记录修复前后差异。

**验证：** 至少完成一次自动化样式/结构检查（例如针对 `missionedit.css` 与 `teacher/missionedit.aspx` 的 diff/grep）并给出页面联调检查清单。
