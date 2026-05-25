---
quick_id: 260430-wrq
title: 按 CONTRIBUTING.md 创建 fix 分支，并用页面内 modal 替换 teacher/missionadd.aspx 的 KindEditor 插入文件与 web 视频弹窗
status: ready
created: 2026-04-30
type: quick
files_expected:
  - teacher/missionadd.aspx
  - App_Themes/Teacher/missionadd.css
  - js/missionadd.js
  - Tests/TeacherRegressionTests/TeacherRegressionTests.cs
must_haves:
  - 实现前按 CONTRIBUTING.md 从 `dev` 创建 `fix/missionadd-kindeditor-modal-IJE81R` 分支，后续提交信息需带 `(#IJE81R)`。
  - `teacher/missionadd.aspx` 不再依赖 KindEditor 挂到 `body` 下的默认 `.ke-dialog` 来完成“插入文件”和“web视频”；这两项能力都改为页面自身的 modal。
  - 新 modal 必须继续复用现有 KindEditor 上传后端 `upload_json.aspx`，并把文件链接或 web 视频嵌入结果写回当前 KindEditor 内容，不影响 WangEditor、Vditor 和现有保存链路。
  - 删除本页当前的 TreeWalker / MutationObserver / `setInterval(fixKeDialogStyles, 500)` / `body .ke-dialog` 热修，避免继续和 Teacher 全局样式冲突。
  - 回归测试要锁定 modal 替换契约与旧 ke-dialog 热修已移除，防止后续回退。
verification:
  - git diff --check -- teacher/missionadd.aspx App_Themes/Teacher/missionadd.css js/missionadd.js Tests/TeacherRegressionTests/TeacherRegressionTests.cs .planning/quick/260430-wrq-contributing-md-ije81r-issue-teacher-mis/260430-wrq-PLAN.md
  - node -e "const fs=require('fs'); new Function(fs.readFileSync('js/missionadd.js','utf8'));"
  - dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~MissionAdd"
---

# Quick Task 260430-wrq Plan

## Objective

不再继续给 KindEditor 默认 `.ke-dialog` 打补丁，而是把
`teacher/missionadd.aspx` 里最容易被 Teacher 全局样式污染的“插入文件”和
“web视频”弹窗，直接替换成页面自己掌控的 modal。这样既能解决按钮、输入框和
输出区域错乱，也能沿用仓库里已有的 teacher modal 模式，减少后续样式回归。

## Context

- @.planning/STATE.md
- @CONTRIBUTING.md
- @teacher/missionadd.aspx
- @App_Themes/Teacher/missionadd.css
- @js/missionadd.js
- @Tests/TeacherRegressionTests/TeacherRegressionTests.cs
- @.planning/quick/260430-vlx-teacher-missionadd-aspx-kindeditor-web-c/260430-vlx-SUMMARY.md
- @teacher/courseedit.aspx
- @js/course-banner-modal.js

- 上一轮 `260430-vlx` 已证明：继续围绕 `.ke-dialog` 做 CSS reset、内联样式、
  MutationObserver 和 TreeWalker 都不稳定，因为 KindEditor 对话框挂在 `body`
  下，天然会被教师端全局按钮和输入框样式污染。
- 当前 `missionadd.aspx` 里已经残留一整段对 `.ke-dialog` 的内联修复脚本，
  `missionadd.css` 末尾也有大块 `body .ke-dialog` 强制覆盖；这次要整体收口，
  不再保留“双轨方案”。
- 仓库里已有 `teacher/courseedit.aspx` / `js/course-banner-modal.js` 这类页面自管
  modal 模式，可直接借鉴遮罩、关闭、Esc、按钮分层和局部 CSS 作用域做法。

## Task 1

<task type="auto">
  <name>创建 issue 修复分支，并把 missionadd 页面切换到自管 modal 骨架</name>
  <files>teacher/missionadd.aspx, App_Themes/Teacher/missionadd.css, js/missionadd.js</files>
  <action>先按 CONTRIBUTING.md 从 `dev` 创建 `fix/missionadd-kindeditor-modal-IJE81R` 分支。随后删除 `missionadd.aspx` 中现有 `fixKeDialogStyles` 内联脚本，以及 `missionadd.css` 末尾整段 `body .ke-dialog` 热修规则；改为在页面底部新增由本页拥有的 modal 容器与遮罩，至少覆盖“插入文件”和“web视频”两种模式，包含标题、输入区、结果/预览区、确认/取消按钮和关闭按钮。modal 样式必须完整收口在 `missionadd` 页面自身作用域内，不改 `teacher/Teach.master`、KindEditor 主题文件或其它 teacher 页面。</action>
  <verify>
    <automated>bash -lc 'test "$(git branch --show-current)" = "fix/missionadd-kindeditor-modal-IJE81R"'</automated>
    <automated>git diff --check -- teacher/missionadd.aspx App_Themes/Teacher/missionadd.css js/missionadd.js</automated>
  </verify>
  <done>页面中已有可复用的本地 modal 骨架，旧 `.ke-dialog` 样式兜底和轮询修复已完全移除。</done>
</task>

## Task 2

<task type="auto">
  <name>把 KindEditor 的插入文件与 web 视频入口改接到新 modal</name>
  <files>teacher/missionadd.aspx, js/missionadd.js, App_Themes/Teacher/missionadd.css</files>
  <action>在 `missionadd.js` 的 KindEditor 初始化链路里，拦截“插入文件”和“web视频”对应入口，不再打开默认 `.ke-dialog`，而是打开本页 modal。文件模式必须继续复用现有 `upjs` 上传地址，上传成功后把生成的文件链接插回当前 KindEditor 光标位置；web 视频模式必须校验教师输入的 URL，并按当前页面既有富文本语义生成可插入的嵌入片段或链接片段后写回 KindEditor。保留现有 `syncContent()`、AI 助手、WangEditor、Vditor 和保存提交流程，不把这次修复扩大成编辑器重构，也不要保留任何“先尝试默认 dialog、失败再 fallback 到 modal”的双路径。</action>
  <verify>
    <automated>node -e "const fs=require('fs'); new Function(fs.readFileSync('js/missionadd.js','utf8'));"</automated>
    <automated>dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~MissionAdd"</automated>
  </verify>
  <done>教师点击 KindEditor 的“插入文件”和“web视频”时只会出现本页 modal，确认后内容能被插入编辑器，且其它编辑器和保存链路不受影响。</done>
</task>

## Task 3

<task type="auto">
  <name>补源码级回归断言，锁定 modal 替换契约</name>
  <files>Tests/TeacherRegressionTests/TeacherRegressionTests.cs</files>
  <action>在 `TeacherRegressionTests` 中新增或更新 `MissionAdd` 相关断言：验证 `missionadd.aspx` 存在新的文件/视频 modal 标记与触发钩子；验证 `missionadd.js` 存在打开、关闭、提交文件/视频 modal 的脚本入口，并继续复用 `upjs` 上传后端；同时明确断言页面源码与样式中不再出现 `fixKeDialogStyles`、`MutationObserver` 对 `.ke-dialog` 的监听、`setInterval(fixKeDialogStyles, 500)` 或 `body .ke-dialog` 这类旧热修。断言要能直接防止未来再次回退到“给 KindEditor body dialog 打补丁”的方案。</action>
  <verify>
    <automated>dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~MissionAdd"</automated>
  </verify>
  <done>测试能同时证明新 modal 契约存在、旧 ke-dialog 热修已移除，后续回归时会直接失败。</done>
</task>

## Success Criteria

- 当前工作分支符合 CONTRIBUTING.md 的 `fix/*` 约定，并专门用于 `#IJE81R`。
- `teacher/missionadd.aspx` 中 KindEditor 的“插入文件”和“web视频”都改为页面内 modal，按钮、输入框和输出区不再依赖 `.ke-dialog` 主题样式。
- `missionadd` 页面不再包含旧的 `.ke-dialog` 强制修复脚本和 CSS。
- 自动化源码回归通过，能锁定 modal 替换方案与上传后端复用契约。
