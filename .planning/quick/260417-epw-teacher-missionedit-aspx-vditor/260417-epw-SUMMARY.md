---
quick_id: 260417-epw
title: 修正 teacher/missionedit.aspx 中 Vditor 工具栏按钮圆角样式
status: completed
completed_at: 2026-04-17
code_commits:
  - cbea66c
files_modified:
  - App_Themes/Teacher/missionedit.css
verification:
  - 静态样式 diff
  - 浏览器联调
---

# Quick Task 260417-epw Summary

## 结果概述

已修复 `teacher/missionedit.aspx` 切换到 Vditor 后工具栏按钮被错误渲染为圆角卡片按钮的问题，修复仅作用于 `missionedit-page` 内的 Vditor 工具栏结构，不影响页面底部“修改活动 / 返回学案”按钮，也不影响粘贴控制按钮与其他编辑器页面。

## 任务执行

### Task 1 — 样式来源排查

- 确认 `missionedit.aspx` 页面显式引入的是：
  - `App_Themes/Teacher/course-content-add.css`
  - `App_Themes/Teacher/missionedit.css`
  - `js/vendors/vditor/index.css`
- 对照 `teacher/courseedit.aspx` 可见，同样接入 Vditor，但该页有独立作用域，不会把页面主按钮风格带入 Vditor 工具栏。
- 结论：问题不在 Vditor 原生样式本身，而在 `missionedit.aspx` 复用了 `mission-add-page` 这一旧页面语义后，当前页缺少对 Vditor 工具栏按钮形态的更窄作用域收口，导致工具栏按钮继续呈现页面按钮体系的圆角/交互动效语义。

### Task 2 — 最小范围修复

- 仅修改 `App_Themes/Teacher/missionedit.css`
- 新增 `missionedit-page .missionedit-editor-wrap` 下的 Vditor 工具栏样式收口：
  - `border-radius: 0;`
  - `box-shadow: none;`
  - `appearance: none;`
  - 恢复 Vditor 工具按钮原始 `padding` / `min-width` / `background`
  - 去掉 hover/focus 时可能继承的位移效果
- 未改动：
  - `.content-add-primary`
  - `.content-add-secondary`
  - `.mission-add-paste-btn`
  - `teacher/missionedit.aspx` 标记结构与编辑器同步逻辑

**代码提交：** `cbea66c` — `fix(260417-epw): scope missionedit vditor toolbar button styles`

### Task 3 — 回归验证

#### 自动化结构/样式检查

- `git diff -- App_Themes/Teacher/missionedit.css`
- 浏览器登录普通教师账号 `wuxf / 12345`
- 打开：`http://localhost:9191/teacher/missionedit.aspx?mcid=1&mid=1&lid=3`
- 切换编辑器到 `Markdown编辑器 (Vditor)`
- 通过浏览器计算样式确认：
  - Vditor 工具栏按钮 `borderRadius = 0px`
  - `minWidth = 0px`
  - `backgroundColor = transparent`
  - `boxShadow = none`
  - `transform = none`
- 同时确认：
  - 粘贴按钮仍为圆角按钮：`borderRadius = 11.2px`
  - 页面底部“修改活动 / 返回学案”仍保持卡片化圆角：`borderRadius = 15.2px`

#### 联调检查清单

- [x] `missionedit.aspx` 默认 KindEditor 正常显示
- [x] 切换到 Vditor 后工具栏按钮恢复为直角/原生形态
- [x] Vditor 粘贴控制区仍正常显示
- [x] 页面底部主操作按钮样式未被影响
- [x] KindEditor / WangEditor / 保存同步逻辑未改动

## 说明

- 验证过程中发现页面存在既有外部请求控制台报错：`gitee.com ... releases/latest 403`，与本次样式修复无关。
- 仓库自带 `scripts/start_web.sh` 将 `xsp4 --root` 指向 `scripts/` 目录，不适合本次直接联调；本次使用 `xsp4 --root /home/wuxf/Develop/learnsite-wz --port 9191` 完成页面验证。

## Deviations from Plan

None.
