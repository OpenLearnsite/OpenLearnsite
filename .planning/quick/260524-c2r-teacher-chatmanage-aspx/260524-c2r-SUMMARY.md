---
phase: quick-260524-c2r
plan: 01
status: complete
subsystem: teacher-chat-management
tags: [quick-task, teacher-chat, chat-history, webforms, security]
requires: []
provides:
  - 教师端结构化聊天日志查询服务
  - 仅教师可访问的 history JSON 接口
  - chatmanage 页面全班聊天记录筛选管理区
affects:
  - App_Code/ChatServer/ChatLogger.cs
  - App_Code/ChatServer/ChatLogQueryService.cs
  - Tests/CommonLogicTests/CommonLogicTests.csproj
  - Tests/CommonLogicTests/ChatServer/ChatLogQueryServiceTests.cs
  - teacher/ChatLogProxy.ashx
  - teacher/chatmanage.aspx
  - teacher/chatmanage.aspx.cs
tech-stack:
  added: []
  patterns:
    - reuse existing chat-yyyy-MM-dd.log files without schema changes
    - keep events/messages/alerts behavior unchanged while adding history JSON
    - html encode student chat content before teacher page rendering
key-files:
  created:
    - App_Code/ChatServer/ChatLogQueryService.cs
    - Tests/CommonLogicTests/ChatServer/ChatLogQueryServiceTests.cs
    - .planning/quick/260524-c2r-teacher-chatmanage-aspx/260524-c2r-SUMMARY.md
  modified:
    - App_Code/ChatServer/ChatLogger.cs
    - Tests/CommonLogicTests/CommonLogicTests.csproj
    - teacher/ChatLogProxy.ashx
    - teacher/chatmanage.aspx
    - teacher/chatmanage.aspx.cs
key-decisions:
  - 聊天历史继续直接读取现有按日日志文件，不扩成数据库或新存储。
  - `history` 接口单独做教师 cookie 校验，避免匿名访问聊天记录。
  - 页面保留原始 events/messages 诊断视图，新历史区仅作补充管理面。
requirements-completed: [quick-260524-c2r]
completed: 2026-05-24
commits:
  - 493ba7ff
  - 533f1d5e
  - 0d68c9f4
  - e4c9b640
---

# Phase quick-260524-c2r Plan 01: 教师聊天记录管理增强

**教师现在可以在 `teacher/chatmanage.aspx` 按日期、学生关键字和小组查看全班聊天记录，同时继续保留原有聊天服务状态、事件日志、原始消息尾部日志和敏感词管理能力。**

## 本次改动

- 新增 `App_Code/ChatServer/ChatLogQueryService.cs`，按 `chat-yyyy-MM-dd.log`
  解析结构化聊天记录，并支持关键字、小组、条数上限过滤。
- 在 `ChatLogger.cs` 提炼日志文件命名常量，避免历史查询与现有写日志
  命名漂移。
- 新增 `ChatLogQueryServiceTests`，覆盖标准日志行解析、敏感词附加段
  截断、关键字/小组筛选和坏行跳过。
- 在 `teacher/ChatLogProxy.ashx` 新增 `action=history`，返回包含
  `time/group/sname/snum/message` 的 JSON，并对 `date`、`keyword`、
  `group`、`n` 做边界收口。
- `history` 接口仅允许教师访问：要求 `teaCookie` 存在且 `TeaCook`
  校验有效，未授权时返回 `401 Unauthorized`。
- 在 `teacher/chatmanage.aspx` 增加“全班聊天记录管理”区，提供日期、
  学生关键字、小组、条数筛选和刷新按钮。
- 新增 `refreshHistory()` 前端逻辑，通过 `ChatLogProxy.ashx?action=history`
  拉取 JSON 并渲染表格。
- 聊天内容在浏览器端统一走 `encodeHtml(...)` 后再写入 DOM，避免学生消息
  注入教师后台。

## 验证结果

### 自动化/命令验证

1. `dotnet test Tests/CommonLogicTests/CommonLogicTests.csproj --filter FullyQualifiedName~ChatLogQueryServiceTests`
   - `net8.0`：**通过**，3 个测试全部通过。
   - `net48`：**环境受限**，本机缺少 `testhost.net48.exe`，命令整体退出码为 1。
     这不是本次代码逻辑失败，而是当前 .NET Framework 测试宿主缺失。
2. `rg -n "case \"history\"|application/json|date|keyword|group|teaCookie|TeaCook" teacher/ChatLogProxy.ashx`
   - **通过**，确认 `history` 分支、JSON 响应、参数收口和教师鉴权代码均已落地。
3. `rg -n "action=history|type=\"date\"|keyword|group|refreshHistory|history" teacher/chatmanage.aspx teacher/chatmanage.aspx.cs`
   - **通过**，确认页面日期输入、筛选控件、`refreshHistory()` 和后端默认日期已接入。

## Deviations from Plan

None - plan executed exactly as written.

## Known Stubs

None.

## Threat Flags

None.

## Self-check: PASSED

- 已确认 `App_Code/ChatServer/ChatLogQueryService.cs` 文件存在。
- 已确认 `Tests/CommonLogicTests/ChatServer/ChatLogQueryServiceTests.cs` 文件存在。
- 已确认提交 `493ba7ff`、`533f1d5e`、`0d68c9f4`、`e4c9b640` 均存在于 git 历史中。
