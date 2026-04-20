# 版本发布说明 - 2026-04-18

## 概要

- 移除教师端和管理端版本号标签的 `title` tooltip（原值 `2026-1-27`）
- 修复版本号文字撑出侧边栏宽度的显示问题
- 新增缺失的管理端数据清理页面 `manager/clearold.aspx`，修复访问时 404

## 重点更新

### 管理端（manager）

- **新增数据清理页面**：补充缺失的 `manager/clearold.aspx`，包含清理过期学年记录、清除打字成绩、清空班级学生三个功能区，修复导航点击后 HTTP 404 的问题。

### 教师端侧边栏（teacher）

- **移除版本号 tooltip**：删除 `LabelVer.ToolTip` 赋值，版本号 span 不再渲染 `title="2026-1-27"`。
- **修复版本号溢出**：为版本号容器添加 `min-w-0 overflow-hidden`，版本号 label 添加 `break-all leading-tight`，长版本字符串在侧边栏内自动换行，不再撑宽 `li`。

### 管理端侧边栏（manager）

- **移除版本号 tooltip**：同教师端，删除 `LabelVer.ToolTip` 赋值。
- **修复版本号溢出**：`.mgr-version` 补充 `word-break: break-all; line-height: 1.4`，版本号在 7rem 宽侧边栏内正常换行显示。

## 重点变更区域

- 管理端：`manager/clearold.aspx`（新增）、`manager/Manage.master`、`manager/Manage.master.cs`
- 教师端：`teacher/Teach.master`、`teacher/Teach.master.cs`
