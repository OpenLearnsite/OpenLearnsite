# 版本发布说明 - 2026-04-19

## 概要

- 管理端顶端导航站点名称改为动态读取，默认值更新为 `OpenLearnsite`
- 修复多处教师端、学生端布局与兼容性问题
- 学生讨论页支持自动 30 秒轮询刷新
- 版本升级至 `v2.0.0.2.20260419125025`

## 重点更新

### 管理端
- **站点名称动态化**：`manager/Manage.master` 顶端导航站点名称由硬编码 `信息技术学习平台` 改为动态读取 `XmlHelp.SiteTitle()`，默认值为 `OpenLearnsite`。`manager/setting.aspx` 修改站点名称功能完整保留，修改后立即生效。

### 学生端
- **讨论页自动轮询**：每 30 秒自动刷新帖子列表，帖子记录限最近 30 天。
- **WebSocket 兼容性**：协议跟随页面 http/https，使用 `location.hostname` 避免端口重复，兼容 Windows/Linux 部署。
- **聊天布局修复**：发送按钮裁切、progress 布局错位问题修复，`chat.js` 加版本号强制刷新缓存。

### 教师端
- **header 布局修复**：移除 `overflow:hidden`，修复退出按钮被遮挡；修复折叠按钮颜色被父元素覆盖。
- **版本更新检测**：通过服务端代理绕过 Gitee raw CORS 限制，修复版本号超过 4 段时检测不触发的问题。
- **活动预览页样式**：修复选项区错误继承编辑页样式占满整行的问题。

### 考试模块
- **dashboard header 布局**：`exam/examlist.aspx` 链接超出右边界加 `flex-wrap`。

### 数据库
- **初始化重放修复**：收紧首次运行初始化逻辑，避免重复执行导致失败。

## 修复项

- `fix(student)`: WebSocket 协议兼容性、聊天布局、发送按钮裁切
- `fix(teacher)`: header overflow、退出按钮、折叠按钮颜色、out 参数兼容旧编译器
- `fix(exam)`: dashboard header flex-wrap
- `fix(teacher,manager)`: Gitee raw CORS 代理、版本号超 4 段检测修复
- `fix(upgrade)`: 数据库初始化重放防护

## 重点变更区域

- 管理端导航：`manager/Manage.master`、`manager/Manage.master.cs`、`website.xml`
- 学生端：`student/chat.js`、讨论相关页面
- 教师端：`teacher/Teach.master`、`teacher/missionshow.aspx`
- 考试模块：`exam/examlist.aspx`
- 发布治理：`release.log`、`update.json`
