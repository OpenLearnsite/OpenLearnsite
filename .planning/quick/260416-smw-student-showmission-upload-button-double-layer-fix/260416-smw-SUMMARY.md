---
quick_id: 260416-smw
title: 修复 student/showmission.aspx 上传按钮双层观感
status: completed
completed: 2026-04-16
files_changed:
  - App_Themes/Student/showmission.css
  - .planning/STATE.md
verification:
  - git diff --check -- App_Themes/Student/showmission.css .planning/STATE.md .planning/quick/260416-smw-student-showmission-upload-button-double-layer-fix/260416-smw-PLAN.md .planning/quick/260416-smw-student-showmission-upload-button-double-layer-fix/260416-smw-SUMMARY.md
---

# Quick Task 260416-smw Summary

## Delivered

- 通过检查 `kindeditor-min.js` 可确认 KindEditor 会隐藏原始
  `#uploadButton` / `#uploadgroupButton`，并在前面插入新的
  `.ke-upload-area > .ke-button-common > .ke-button` 结构，所以这次问题不
  是原生按钮与新按钮同时显示。
- 双层观感的直接根因是 `showmission.css` 把 `.ke-button-common` 同时当成
  外层包裹节点和内层实际按钮来样式化；由于 KindEditor 给内层 `input`
  也加了 `ke-button-common` 类，导致同一套容器阴影和尺寸规则叠到了两层
  元素上。
- 修复仅收窄 `showmission.css` 里的 KindEditor 上传按钮选择器，改为只命
  中 `.ke-upload-area > .ke-button-common` 外层包裹节点，保留现有文件选
  择、自动提交和成功后刷新流程不变。

## Verification

- `git diff --check -- App_Themes/Student/showmission.css .planning/STATE.md .planning/quick/260416-smw-student-showmission-upload-button-double-layer-fix/260416-smw-PLAN.md .planning/quick/260416-smw-student-showmission-upload-button-double-layer-fix/260416-smw-SUMMARY.md`

## Notes

- 本次是 KindEditor 动态生成 DOM 与现有 CSS 选择器过宽共同造成的视觉叠
  层问题，修复点应落在页面局部 CSS，而不是改上传 JS 或服务端流程。
