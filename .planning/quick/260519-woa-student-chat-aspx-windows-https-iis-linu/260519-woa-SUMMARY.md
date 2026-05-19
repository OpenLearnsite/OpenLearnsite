---
phase: quick-260519-woa
plan: 01
status: complete
subsystem: student-chat-fallback
tags: [quick-task, websocket, polling-fallback, windows, https, iis]
requires:
  - phase: quick-260519-w99
    provides: Windows/Linux 聊天异常排查结论
provides:
  - HTTPS 下聊天页自动降级到 polling fallback
  - 聊天历史增量读取接口 `student/chatpoll.ashx`
  - 教师侧最小协议诊断提示
affects:
  - student/chat.aspx.cs
  - student/chat.aspx
  - js/chat.js
  - code/imgchat/chat.js
  - student/savechat.ashx
  - student/chatpoll.ashx
  - App_Code/Common/chathistory.cs
  - teacher/chatmanage.aspx.cs
tech-stack:
  added: []
  patterns:
    - keep existing ws runtime for HTTP/Linux
    - add page-level HTTPS polling fallback instead of adding WSS server support
key-files:
  created:
    - .planning/quick/260519-woa-student-chat-aspx-windows-https-iis-linu/260519-woa-PLAN.md
    - .planning/quick/260519-woa-student-chat-aspx-windows-https-iis-linu/260519-woa-SUMMARY.md
    - student/chatpoll.ashx
  modified:
    - student/chat.aspx.cs
    - student/chat.aspx
    - js/chat.js
    - code/imgchat/chat.js
    - student/savechat.ashx
    - App_Code/Common/chathistory.cs
    - teacher/chatmanage.aspx.cs
    - css/theme/student/chat.css
    - .planning/STATE.md
key-decisions:
  - 不在本 quick 中给内嵌 ChatServer 增加 TLS/WSS 支持。
  - HTTP/Linux 继续优先走现有 `ws://host:8188`。
  - HTTPS 页面直接切到同源 polling fallback，避免继续盲试 `wss://host:8188`。
requirements-completed: [QUICK-260519-WOA-STUDENT-CHAT-HTTPS-FALLBACK]
completed: 2026-05-19
---

# Phase quick-260519-woa Plan 01: 修复 `student/chat.aspx` Windows HTTPS 异常总结

**`student/chat.aspx` 现在会在 HTTPS 页面下自动进入兼容模式：不再停在“未连接聊天服务器”，而是改用同源 `chatpoll.ashx` 轮询新消息；HTTP/Linux 场景仍保持现有 WebSocket 实时链路。**

## 本次改动

- 在 `student/chat.aspx.cs` / `student/chat.aspx` 中补充页面级聊天运行配置，显式区分 `websocket` 与 `polling`。
- 在 `code/imgchat/chat.js` 中保留原生 WebSocket 优先链路，并增加 fallback 状态机。
- 新增 `student/chatpoll.ashx`，从内存聊天历史中按增量序号返回当前学生组的新消息。
- 扩展 `App_Code/Common/chathistory.cs`，为聊天历史增加线程安全的序号、增量切片和轮询返回模型。
- 将 `student/savechat.ashx` 返回值改成 JSON，前端可拿到写入后的消息索引，避免 fallback 模式重复渲染。
- 在 `teacher/chatmanage.aspx.cs` 中补一段最小协议诊断提示，明确 8188 是明文端口，HTTPS 学生页会切兼容模式。

## 为什么这样修

- 当前根因不是聊天服务“完全不可用”，而是 HTTPS 页面会把连接切到 `wss://`，但服务端只有明文 `ws://8188`。
- 直接补 WSS/TLS 会牵涉证书、IIS/Mono 终止策略和更大范围的服务端改造，不是这次 quick 的最小正确方案。
- 现有系统已经有 `savechat.ashx` + 内存 `chathistory`，足够支撑一个轻量 polling fallback。

## 结果

### HTTP / Linux

- 仍优先使用原有 WebSocket。
- 现有 `ws://host:8188` 行为保持不变。

### HTTPS / Windows IIS

- 页面不再盲目依赖 `wss://host:8188`。
- 学生页直接进入“兼容模式”，通过轮询继续拉取本组新消息。
- 发送消息仍走原有 `savechat.ashx`，消息会被增量轮询拿回，不需要刷新整页。

## 手动验证建议

1. 在 HTTP 页面打开 `student/chat.aspx`，确认状态栏为“已连接 — 小组讨论中”。
2. 在 HTTPS 页面打开 `student/chat.aspx`，确认状态栏为“兼容模式”提示，而不是未连接错误。
3. 在两个学生端同时发送消息，确认 fallback 模式下另一端能在轮询间隔内看到新消息。
4. 打开教师 `chatmanage.aspx`，确认能看到关于明文 `8188` 和 HTTPS 兼容模式的提示。

## 验证说明

- 本次没有现成自动化测试覆盖 Web Forms 聊天页运行时。
- 已做源码级静态核对，确认配置、handler、增量读取和前端 fallback 状态机已串通。

## Deviations from Plan

None - plan executed exactly as written.

## Self-check: PASSED

- `student/chatpoll.ashx` 已创建。
- `student/chat.aspx` 已注入 transport / poll 配置。
- `code/imgchat/chat.js` 已具备 websocket + polling fallback 状态机。
- `teacher/chatmanage.aspx.cs` 已补最小协议诊断提示。
