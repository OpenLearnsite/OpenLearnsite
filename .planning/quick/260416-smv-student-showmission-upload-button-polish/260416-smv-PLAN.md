---
quick_id: 260416-smv
title: 美化 student/showmission.aspx 上传入口按钮观感
status: completed
created: 2026-04-16
completed: 2026-04-16
type: quick
files_expected:
  - student/showmission.aspx
  - App_Themes/Student/showmission.css
  - js/showmission.js
  - .planning/STATE.md
must_haves:
  - 保持 `student/showmission.aspx` 现有上传入口功能、触发方式与 KindEditor 上传链路不变。
  - 通过最小范围 HTML/CSS/JS 调整去掉原生旧式上传按钮观感，并与 `showmission` 右侧侧栏风格保持一致。
  - 完成基本静态校验、quick 计划与总结、`.planning/STATE.md` 更新以及原子提交。
verification:
  - git diff --check -- student/showmission.aspx App_Themes/Student/showmission.css js/showmission.js .planning/STATE.md .planning/quick/260416-smv-student-showmission-upload-button-polish/260416-smv-PLAN.md .planning/quick/260416-smv-student-showmission-upload-button-polish/260416-smv-SUMMARY.md
  - node --check js/showmission.js
---

# Quick Task 260416-smv Plan

## Task 1

检查 `student/showmission.aspx`、`App_Themes/Student/showmission.css` 与 `js/showmission.js` 中上传入口和 KindEditor 上传按钮的实际 DOM 契约，确认最小改动点。

## Task 2

在 `student/showmission.aspx` 与 `App_Themes/Student/showmission.css` 中收敛上传入口文案与按钮视觉样式，重点接管 KindEditor 生成按钮的外观，使其与当前右侧卡片风格保持一致。

## Task 3

在 `js/showmission.js` 中补齐上传中状态与生成按钮的局部增强，不改变选择文件后自动提交的既有触发方式；随后完成静态校验、总结、STATE 更新与原子提交。
