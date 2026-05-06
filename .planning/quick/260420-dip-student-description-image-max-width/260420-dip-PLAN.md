---
quick_id: 260420-dip
title: 修复 student/description.aspx 页面正文图片被全局样式与本页反向覆盖干扰的问题
status: completed
created: 2026-04-20
type: quick
files_expected:
  - student/description.aspx
  - .planning/STATE.md
must_haves:
  - 必须先确认 `student/description.aspx` 的图片尺寸异常到底来自 Student 主题全局 `img` 规则、母版页样式，还是本页自己的内联 CSS/JS 反向覆盖。
  - 修复必须只影响 `student/description.aspx`，确保正文上传图片最大宽度为 `500px`，不修改其它学生页面的图片行为。
  - 保留 quick workflow gates：先记录计划，再做实现与验证，最后更新 `STATE.md` 与 summary；若工作流要求且用户未禁止，则可形成原子提交。
verification:
  - git diff --check -- student/description.aspx .planning/quick/260420-dip-student-description-image-max-width/260420-dip-PLAN.md .planning/quick/260420-dip-student-description-image-max-width/260420-dip-SUMMARY.md .planning/STATE.md
  - grep -n "max-width: 500px\|max-width:500px\|fixImages\|img.style.cssText" student/description.aspx
---

# Quick Task 260420-dip Plan

## Objective

定位 `student/description.aspx` 页面正文图片样式被覆盖的具体来源，并用仅限该页的最小覆盖，
把正文上传图片限制为最大宽度 `500px`，同时不影响其它学生页面与 Student 主题的既有行为。

## Context

- @student/description.aspx
- @student/description.aspx.cs
- @student/Scm.master
- @App_Themes/Student/StyleSheet.css
- @App_Themes/Student/chat.css
- @.planning/STATE.md

- `student/description.aspx` 使用 `~/student/Scm.master` 和 `StylesheetTheme="Student"`，因此会自动带入 Student 主题样式。
- `App_Themes/Student/StyleSheet.css` 与 `App_Themes/Student/chat.css` 都包含全局 `img` 规则，确实会参与该页图片样式计算。
- 但 `student/description.aspx` 本页又额外包含 `#Mcontent.mission-show-content img { max-width:none !important; }` 与 `fixImages()` 脚本，持续把图片写回原始尺寸，说明真正压过目标限制的高优先级覆盖就在本页内部。

## Task 1

<task type="auto">
  <name>锁定图片尺寸异常的最终覆盖来源</name>
  <files>student/description.aspx, student/Scm.master, App_Themes/Student/StyleSheet.css, App_Themes/Student/chat.css</files>
  <action>检查 description 页面自身样式、母版页引入链与 Student 主题中的全局 `img` 规则，确认哪个选择器和脚本最终把正文图片强制改成了非 500px 的尺寸策略。</action>
  <verify>
    <automated>grep -n "max-width: 500px\|max-width:500px\|fixImages\|img.style.cssText" student/description.aspx</automated>
  </verify>
  <done>确认根因既包含主题全局图片规则参与样式竞争，也包含 description 页面自身更高优先级的 CSS/JS 反向覆盖。</done>
</task>

## Task 2

<task type="auto">
  <name>以页面局部覆盖方式把正文图片限制为 500px</name>
  <files>student/description.aspx</files>
  <action>移除或改写本页中把图片恢复为原始尺寸的内联 CSS/JS，仅保留 `#Mcontent` 作用域内的图片规则，统一设置 `max-width: 500px`、`width: auto`、`height: auto`，不改动 Student 主题或其它页面。</action>
  <verify>
    <automated>git diff --check -- student/description.aspx</automated>
    <automated>grep -n "max-width: 500px\|max-width:500px\|fixImages\|img.style.cssText" student/description.aspx</automated>
  </verify>
  <done>`student/description.aspx` 页面正文图片最大宽度被局部限制到 500px，且修复范围只在当前页面。</done>
</task>

## Success Criteria

- `student/description.aspx` 的正文上传图片最大宽度为 `500px`。
- 修复仅改动 `student/description.aspx` 的页面局部逻辑，不影响其它学生页面。
- quick 计划、验证、summary 与 `.planning/STATE.md` 更新完整保留；若未创建提交，需在 summary 中明确记录。
