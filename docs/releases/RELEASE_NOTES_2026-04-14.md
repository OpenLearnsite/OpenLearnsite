# 版本发布说明 - 2026-04-14

## 概要
- 在线版本更新检测：后台增加基于 Gitee Release 的版本自动比对与一键下载提示
- 界面布局自适应修复：解决多处老旧管理页面的宽度无法铺满及排版样式相互干扰问题
- 更新本地打包版本基线为 v1.6.1 测试版

## 重点更新
### 管理与教师后台
- **左侧导航栏热更新**：现在底部实时显示当前读取的本地 `release.log` 版本，如果 Gitee 上发布了高于当前版本的新版压缩包，会高亮提醒并指引快速下载。

## 修复项
- **页面错位由于多余 CSS（StylesheetTheme）引起**：移除了 `manager/clearold.aspx` 等几个页面对于老式 Theme 的错误依赖，并单独引入自己的样式，让老页面终于也能清爽且响应式全屏了。

## 重点变更区域
- 模块：`App_Code/Common/WordProcess.cs`、`manager/Manage.master`、`teacher/Teach.master`
- 文件：`release.log`、`manager/clearold.aspx` 等后台页面
