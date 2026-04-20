---
phase: quick-260420-dip-student-description-image-max-width
plan: 260420-dip
subsystem: student-ui
tags: [webforms, student, css-scope, images]
requires: []
provides:
  - `student/description.aspx` 正文图片最大宽度限制为 500px
  - 页面内图片样式不再被 description 自身的原始尺寸修复脚本反向拉回
affects: [student-description]
tech-stack:
  added: []
  patterns: [page-scoped-image-override]
key-files:
  created:
    - .planning/quick/260420-dip-student-description-image-max-width/260420-dip-PLAN.md
    - .planning/quick/260420-dip-student-description-image-max-width/260420-dip-SUMMARY.md
  modified:
    - student/description.aspx
    - .planning/STATE.md
key-decisions:
  - "不做 Student 主题全局清理，本次只在 `student/description.aspx` 页面作用域内覆盖图片规则。"
  - "根因不只是一层全局 CSS，`description.aspx` 本页还存在把图片恢复成原始尺寸的高优先级 CSS/JS，因此必须一并收口。"
patterns-established:
  - "当某个 Student 页面需要与主题全局 `img` 规则不同的尺寸策略时，优先在页面局部作用域下覆盖，并避免再用脚本写死像素宽高与之对抗。"
requirements-completed:
  - "确认 `student/description.aspx` 图片异常同时受 Student 主题全局 `img` 规则参与和本页原始尺寸覆盖脚本影响"
  - "仅在 `student/description.aspx` 页面局部把正文图片最大宽度限制为 500px，不影响其它学生页面"
  - "完成 quick workflow 计划、验证与状态产物更新"
duration: 0min
completed: 2026-04-20
---

# Quick task 260420-dip summary

**`student/description.aspx` 的正文图片现在只在当前页面内被限制为最大宽度 `500px`；
根因不仅是 Student 主题会注入全局 `img` 规则，更关键的是该页自己原本用内联 CSS 和 `fixImages()`
脚本把图片重新拉回原始尺寸，导致任何更温和的限制都被反向覆盖。**

## Accomplishments

- 确认 `student/description.aspx` 通过 `Scm.master` + `StylesheetTheme="Student"` 会加载 Student 主题，`StyleSheet.css` 与 `chat.css` 的全局 `img` 规则确实会参与该页图片样式计算。
- 进一步确认真正压过目标行为的是 `student/description.aspx` 本页的高优先级覆盖：页面顶部 `#Mcontent.mission-show-content img { max-width:none !important; }` 与 `fixImages()` 中写入 `naturalWidth/naturalHeight` 的脚本会把正文图片恢复成原始尺寸。
- 将修复收口到 `student/description.aspx`：统一把 `#Mcontent` 图片规则改为 `max-width: 500px`、`width: auto`、`height: auto`，并把 `fixImages()` 简化为只清理旧 `width/height` 属性，不再写死原始像素尺寸。

## Verification

- `git diff --check -- student/description.aspx .planning/quick/260420-dip-student-description-image-max-width/260420-dip-PLAN.md .planning/quick/260420-dip-student-description-image-max-width/260420-dip-SUMMARY.md .planning/STATE.md`
- `grep -n "max-width: 500px\|max-width:500px\|fixImages\|img.style.cssText" student/description.aspx`
- `git diff -- student/description.aspx`

## Commit

- 未创建提交。本次 quick workflow 已完成计划、实现、验证与状态产物更新；当前请求未明确要求必须落单独 git commit。

## Self-check: PASSED

- Summary file created at `.planning/quick/260420-dip-student-description-image-max-width/260420-dip-SUMMARY.md`.
- Required workflow gates were preserved: plan -> implementation -> verification -> state update.
