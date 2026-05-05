---
quick_id: 260417-d9e
title: 优化 teacher/missionedit.aspx 保存反馈显隐，并增加 Markdown 文档导入到 Vditor 的覆盖式导入能力
status: completed
completed: 2026-04-17
files_changed:
  - teacher/missionedit.aspx
  - teacher/missionedit.aspx.cs
  - js/missionedit.js
  - App_Themes/Teacher/missionedit.css
  - Tests/unit/missionedit-import.test.js
  - .planning/STATE.md
verification:
  - npx vitest run Tests/unit/missionedit-import.test.js
  - git diff --check -- teacher/missionedit.aspx teacher/missionedit.aspx.cs js/missionedit.js App_Themes/Teacher/missionedit.css Tests/unit/missionedit-import.test.js
---

# Quick Task 260417-d9e Summary

## Delivered

- 为 `teacher/missionedit.aspx` 增加了 Markdown 文档导入入口，导入前会明确确认“会整体覆盖当前活动说明内容”；只有确认后才继续读取文件、整体替换正文并自动切换到 `Vditor`。
- 在 `js/missionedit.js` 中补了 missionedit 专用的统一同步契约：导入后的 Markdown 会同时同步到 `mcontent`、`editorContentPayload`、KindEditor 隐藏宿主和 `Vditor` 当前状态，避免保存时再被旧 HTML / 旧缓存反写覆盖。
- 新增 `Tests/unit/missionedit-import.test.js`，锁定“取消不改内容”“确认后全量覆盖并切换到 Vditor”“导入后保存仍以 Markdown 为准”三条高风险回归链路。
- 把“保存反馈”改为服务端控制显隐：首次进入页面、正常加载已有活动和成功保存跳转前都不显示反馈卡片；只有真正设置了 `Labelmsg` 文本时才显示整块提示区域。

## Verification

- `npx vitest run Tests/unit/missionedit-import.test.js`
- `git diff --check -- teacher/missionedit.aspx teacher/missionedit.aspx.cs js/missionedit.js App_Themes/Teacher/missionedit.css Tests/unit/missionedit-import.test.js`

## Deviations / Notes

- 本次 quick task 按计划完成，没有额外架构性偏移。
- 执行时仓库中原本已存在一个被暂存的外部 `.docx` 文件，导致 TDD RED 提交时被 Git 一并带入提交 `37dde3d`；这不是本任务目标文件，但属于执行前遗留的索引状态副作用，本次未再额外改动该文件内容。
