---
quick_id: 260418-llo
title: 收紧 teacher/aiconfig.aspx 中 AI Provider 编辑弹窗测试连接与保存按钮的背景色样式覆盖
status: ready
created: 2026-04-18
type: quick
files_expected:
  - teacher/aiconfig.aspx
  - App_Themes/Teacher/aiconfig.css
  - Tests/TeacherRegressionTests/TeacherRegressionTests.cs
must_haves:
  - AI Provider 编辑弹窗中的“测试连接”和“保存”按钮在默认、hover、focus、disabled 状态下都继续显示各自预期的绿色/蓝色背景，不再被 `teacher/Teach.master` 或其他通用按钮样式改写成浅色按钮。
  - 修复必须继续局限在 `.ai-config` 的 provider modal 范围内，不能回归页头“导入 JSON 配置”按钮、导入 JSON 弹窗按钮或其它 teacher modal 的按钮样式。
  - 回归测试必须锁定 provider modal 按钮样式的作用域与关键背景色契约，避免后续再被全局 `main button` 规则覆盖。
---

# Quick Task 260418-llo Plan

## Task 1

重新梳理 `teacher/aiconfig.aspx` 与 `App_Themes/Teacher/aiconfig.css` 中 provider modal 按钮的样式来源，重点处理“测试连接”和“保存”按钮仍残留 Tailwind/通用 button class 导致背景色继续被其它 CSS 覆盖的问题。优先把这两个按钮的视觉契约收敛到 provider modal 自己的语义类（保留 `ai-provider-modal__action--test`、`ai-provider-modal__action--primary`，必要时补更稳定的容器或状态类），并在 `aiconfig.css` 中用 `.ai-config #providerModal ...` 下更具体的默认 / hover / focus / active / disabled 选择器完整声明背景、文字、边框与阴影。不要改 `teacher/Teach.master` 的全局按钮体系，也不要继续依赖行内工具类去“碰运气”压过全局规则。

**验证：** `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~AIProviderPage"` 通过，并且 `git diff -- teacher/aiconfig.aspx App_Themes/Teacher/aiconfig.css` 只显示 provider modal 范围内的样式收口改动。

## Task 2

在 `Tests/TeacherRegressionTests/TeacherRegressionTests.cs` 补一组源码级回归断言，明确锁定 provider modal 按钮样式不能只停留在基础 `.ai-provider-modal__action` 层，而要对 `--test` 和 `--primary` 变体声明可识别的背景色/边框色契约，同时继续要求所有选择器都以 `.ai-config #providerModal` 为前缀。断言要覆盖页面标记里仍保留语义按钮类，以及样式文件里存在对应变体的 scoped 规则，避免未来有人删掉变体样式后又回退成被全局 `main button` 接管的浅色按钮。

**验证：** `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~AIProviderPage"` 通过，且新增断言能直接反映“测试连接/保存按钮背景色规则仍在 provider modal 局部定义”。
