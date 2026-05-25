---
quick_id: 260416-smu
title: 重构 student/showmission.aspx 作品提交区的样式与交互层级
status: completed
created: 2026-04-16
completed: 2026-04-16
type: quick
files_expected:
  - student/showmission.aspx
  - student/showmission.aspx.cs
  - App_Themes/Student/showmission.css
  - js/showmission.js
  - .planning/STATE.md
must_haves:
  - 保留 `student/showmission.aspx` 现有作品提交与小组提交链路，不改上传地址、业务判断与服务端入口。
  - 以最小但成体系的前端重构优化右侧“作品提交区”的信息层级、按钮样式、状态提示、上传入口和已提交提示。
  - 如有必要，可做小范围 HTML/CSS/JS 调整，但不扩大到其它学生页。
  - 完成 quick 工作流计划、执行记录、STATE.md 更新与原子提交。
verification:
  - git diff --check -- student/showmission.aspx student/showmission.aspx.cs App_Themes/Student/showmission.css js/showmission.js .planning/STATE.md .planning/quick/260416-smu-student-showmission-upload-panel-refresh/260416-smu-PLAN.md .planning/quick/260416-smu-student-showmission-upload-panel-refresh/260416-smu-SUMMARY.md
  - node --check js/showmission.js
---

# Quick Task 260416-smu Plan

## Task 1

阅读 `student/showmission.aspx`、`student/showmission.aspx.cs`、
`App_Themes/Student/showmission.css` 与 `js/showmission.js`，确认作品提交区
当前结构、服务端状态来源与上传脚本契约。

## Task 2

在 `student/showmission.aspx` 与 `student/showmission.aspx.cs` 中对作品提交区做小范围
结构整理，拆出说明文案、状态提示、已交作品展示和上传动作区域，同时保持原有提交入口与状态判断。

## Task 3

在 `App_Themes/Student/showmission.css` 与 `js/showmission.js` 中补齐现代化样式与上传中交互，
并完成结构检查、quick 总结、`.planning/STATE.md` 更新与原子提交。
