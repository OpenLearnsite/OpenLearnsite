# 版本发布说明 - 2026-04-18

本次发布聚焦版本发布链路收口、教师端配置体验修复，以及学生端导航与系统初始化稳定性增强。你可以用这份说明快速了解 `v2.0.1.20260418111118` 的主要变化与影响范围。

## 概要
- 统一 `release.log`、`update.json` 与发布包版本号，减少页面显示版本、在线更新检测和发布产物之间的漂移。
- 修复 AI Provider 编辑弹窗的 API Key 保存、按钮样式覆盖和 Windows 测试请求兼容问题。
- 修复数据库初始化与升级时可能重复生成 `admin` 用户的问题，并优化学生学案导航长标题截断体验。
- 为源码工作区补充分支与短提交识别，帮助区分发布包与开发分支构建。

## 重点更新

### 发布与版本治理
- 系统当前版本继续只信任 `release.log`，并要求 `update.json.version` 与之完全一致。
- 教师端与管理端在线更新检测改为读取仓库 raw `release.log` 与 raw `update.json`，避免继续依赖不稳定的 release API 返回结构。
- 发布脚本在打包前会显式写入本次版本号，并校验发布元数据完整性。

### 教师端 AI Provider 配置
- 编辑已有 Provider 时不再把掩码误写回 API Key，降低教师端保存后配置失效的风险。
- 弹窗中的测试连接、保存、导入等关键操作按钮改为局部样式约束，避免被母版页或通用按钮规则污染。
- 收紧测试连接请求处理，降低 Windows 场景下异常提示与请求失败率。

### 学生端与系统稳定性
- 学生学案导航标题截断改为按显示宽度折算，更适合中英文混合标题。
- 数据库初始化和升级入口统一走单管理员种子契约，避免重复生成 `admin` 用户。
- 教师端和管理端在源码工作区中会显示当前分支与短提交号，并在开发分支场景明确提醒远端比较只代表发布线版本。

## 修复项
- 修复后台在线更新检测在 403、空响应或非 JSON 响应时的控制台报错。
- 修复 AI Provider 编辑弹窗保存掩码 API Key 的问题。
- 修复 AI Provider 弹窗按钮颜色和文字可读性被全局样式覆盖的问题。
- 修复数据库初始化与升级流程可能重复插入 `admin` 用户的问题。
- 修复学生端学案导航在长标题场景下的可读性与布局稳定性问题。

## 重点变更区域
- 发布版本元数据：`release.log`、`update.json`、`scripts/build_release.sh`
- 发布与协作文档：`CONTRIBUTING.md`、`CHANGELOG.md`、`docs/releases/RELEASE_NOTES_2026-04-18.md`
- 教师端与管理端母版页：`teacher/Teach.master`、`manager/Manage.master`
- AI Provider 教师配置：`teacher/aiconfig.aspx`
- 学生学案导航：`student/Scm.master`
- 数据库初始化与回归测试：相关初始化代码、`Tests/CommonLogicTests`、`Tests/TeacherRegressionTests`
