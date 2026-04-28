---
quick_id: 260416-smw
title: 修复 student/showmission.aspx 上传按钮双层观感
status: completed
created: 2026-04-16
completed: 2026-04-16
type: quick
files_expected:
  - App_Themes/Student/showmission.css
  - .planning/STATE.md
must_haves:
  - 先确认 `student/showmission.aspx` 上传按钮的双层观感来自 KindEditor 动态 DOM、本地原生按钮叠加，还是页面 CSS 对 KindEditor 结构的覆盖冲突。
  - 以最小改动修复右侧上传按钮，只保留一层清晰按钮视觉，不改变现有选择文件后自动提交的上传链路。
  - 完成基本静态校验、quick 计划与总结、`.planning/STATE.md` 更新以及原子提交。
verification:
  - git diff --check -- App_Themes/Student/showmission.css .planning/STATE.md .planning/quick/260416-smw-student-showmission-upload-button-double-layer-fix/260416-smw-PLAN.md .planning/quick/260416-smw-student-showmission-upload-button-double-layer-fix/260416-smw-SUMMARY.md
---

# Quick Task 260416-smw Plan

## Task 1

检查 `student/showmission.aspx`、`js/showmission.js`、`App_Themes/Student/showmission.css`
与 `kindeditor-min.js` 的上传按钮生成和样式契约，确认“双重按钮”是
KindEditor 结构本身、原生节点叠加，还是 CSS 对生成结构的误伤。

## Task 2

在 `App_Themes/Student/showmission.css` 中用最小范围选择器修正上传入口
按钮样式，只让外层 KindEditor 包裹节点承担容器阴影，让实际可见按钮保
持单层视觉，不改上传地址、提交时机与交互流程。

## Task 3

完成 `git diff --check` 静态校验，补充 quick 总结和 `.planning/STATE.md`，
并创建一次原子提交。
