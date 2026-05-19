# `student/chat.aspx` Windows 异常排查结论

## 一句话结论

仓库现状下，最可疑的原因是：Windows 站点常跑在 IIS + HTTPS 下，
前端会把聊天连接自动切到 `wss://<hostname>:8188/`，但当前聊天服务
端只是裸 `TcpListener` + 明文 WebSocket 握手实现，没有任何 TLS/
certificate 处理代码；此时即使服务进程已经启动，浏览器也会把它当成
“没有连接到聊天服务器”或“聊天服务器没有正常启动”。

如果 Windows 站点本身仍是 HTTP，这一项优先级下降；此时更应先查
`Application_Start` 启动失败、8188 端口未监听或被 Windows 防火墙阻断。

## 源码链路事实

| 链路节点 | 仓库证据 | 结论 |
|---|---|---|
| 页面注入配置 | `student/chat.aspx` 把 `serverIp`、`history` 等注入到 `window.__chatConfig`；`student/chat.aspx.cs` 中 `serverIp = ""` | 客户端默认直连当前页面主机名，没有独立聊天服务器地址配置 |
| 前端发起连接 | `js/chat.js` 只是把 `window.__chatConfig.serverIp` 暴露为 `serverip`；`code/imgchat/chat.js` 使用 `location.protocol === 'https:' ? 'wss://' : 'ws://'`，然后拼 `hostip + ':8188/'` | 页面协议直接决定使用 `ws` 还是 `wss`，端口固定为 `8188` |
| 服务端监听 | `Global.asax` 在 `Application_Start` 中直接 `new LearnSite.ChatServer.ChatServer(8188, logDir)` 后 `server.Start()` | 聊天服务嵌在 ASP.NET 进程里，跟随 Web 应用生命周期 |
| 服务端实现 | `App_Code/ChatServer/ChatServer.cs` 使用 `TcpListener(IPAddress.Any, Port)`；`WsContext.cs` 直接读 HTTP Upgrade 头并返回 `101 Switching Protocols` | 这是明文 WebSocket 实现，不是 TLS/WSS 终结点 |
| 运行状态观察 | `teacher/chatmanage.aspx.cs` 通过 `ChatServerManager.Instance/IsRunning` 显示“运行中/已停止” | 教师管理页是判断“服务是否真启动”的第一检查点 |

## 高优先级候选原因

### 1. `https` 页面自动升级到 `wss://8188`，但服务端只支持明文 `ws://8188`

**源码证据**

- `code/imgchat/chat.js`：
  - `var wsProtocol = location.protocol === 'https:' ? 'wss://' : 'ws://';`
  - `var wsurl = wsProtocol + hostip + ':8188/';`
- `App_Code/ChatServer/ChatServer.cs`：
  - `new TcpListener(IPAddress.Any, Port)`
- `App_Code/ChatServer/WsContext.cs`：
  - 自己读取 Upgrade 请求头并返回 `HTTP/1.1 101 Switching Protocols`
  - 没有 `SslStream`、证书加载、TLS 握手等任何 `wss` 支持代码

**为什么更偏向 Windows**

- 仓库里的 Windows 部署方式是 IIS，生产/校内 Windows 站点更常启用 HTTPS。
- Linux 下本地 Mono/XSP、容器或内网调试更常直接走 HTTP，所以 `ws://` 能连通。
- `docs/releases/RELEASE_NOTES_2026-04-19.md` 虽写了“协议跟随页面 http/https，兼容 Windows/Linux 部署”，但从当前代码看，这个“兼容”只落实到了前端 URL 拼接，并没有补服务端 `wss` 能力。

**典型现象**

- 教师 `chatmanage.aspx` 里看见服务器“运行中”，但学生页仍提示连接失败。
- 浏览器控制台通常会出现 `wss://host:8188` 的 TLS/handshake/ERR_SSL_PROTOCOL_ERROR 类错误。

**最小验证办法**

1. 在 Windows 出问题的 `student/chat.aspx` 页面打开浏览器 Console/Network。
2. 确认实际连接地址是否为 `wss://<站点主机>:8188/`。
3. 如果教师 `chatmanage.aspx` 显示“运行中”，但前端仍连不上，优先按协议不匹配处理，而不是先判定“服务没启动”。

### 2. `Application_Start` 启动聊天服务失败，但异常被吞掉了

**源码证据**

- `Global.asax`：
  - 在 `Application_Start` 中启动 `ChatServer`
  - `catch (Exception ex)` 后仅 `System.Diagnostics.Debug.WriteLine("ChatServer start failed: " + ex.Message);`
  - 没有把异常写入持久日志，也不会把失败显式反馈到学生页
- `teacher/chatmanage.aspx.cs`：
  - `server == null || !server.IsRunning` 时直接显示“已停止”

**为什么更偏向 Windows**

- Windows/IIS 下更容易遇到端口占用、应用池身份权限、启动时机、回收后重启失败等问题。
- Linux 下如果一直用同一个 Mono/XSP 进程常驻，生命周期更简单，触发条件更少。

**典型现象**

- 学生页提示“聊天服务器没有正常启动”。
- 教师聊天管理页显示“已停止”。
- `log/chat/chat-event-当天.log` 中可能没有“ChatServer 已启动，监听端口 8188”。

**最小验证办法**

1. 登录教师端打开 `teacher/chatmanage.aspx`，先看状态是否“已停止”。
2. 检查 `log/chat/chat-event-YYYY-MM-DD.log` 是否存在“ChatServer 已启动，监听端口 8188”。
3. 在 Windows 主机执行 `netstat -ano | findstr :8188`，确认是否有监听或是否被其他进程占用。

### 3. Windows 主机没有放通 8188，或外部根本访问不到 `hostname:8188`

**源码证据**

- `code/imgchat/chat.js` 固定拼接 `:8188`。
- `student/chat.aspx.cs` 把 `serverIp` 固定为空字符串，说明默认设计就是“当前站点主机名 + 8188”。
- `README.md` 的 Windows 部署步骤只要求 IIS 绑定网站端口 `80` 或其他网站端口，没有任何“开放 8188/TCP”说明。

**为什么更偏向 Windows**

- Windows Defender Firewall 默认更容易拦截新开的入站端口。
- IIS 站点正常并不代表 `8188` 也能被外部访问；学生访问的是 Web 站点端口，聊天走的是另一个原始 TCP 端口。

**典型现象**

- `chatmanage.aspx` 显示“运行中”，本机 `netstat` 也能看到 `8188` 监听，但学生浏览器仍连接失败。
- 同主机本地测试可连，其他终端或浏览器不可连。

**最小验证办法**

1. 在 Windows 服务器本机执行 `netstat -ano | findstr :8188`，确认监听存在。
2. 再执行 `powershell -Command "Test-NetConnection -ComputerName <站点主机名> -Port 8188"`。
3. 如果本机监听存在但远端测试失败，优先检查 Windows 防火墙、校园网 ACL、NAT 或反向代理未转发 8188。

### 4. 聊天服务绑在 ASP.NET 进程里，IIS 应用池回收/空闲停用会把它一起停掉

**源码证据**

- `Global.asax`：
  - `Application_Start` 启动聊天服务
  - `Application_End` 停止聊天服务
- `CHANGELOG.md` 也明确写了：聊天服务器“嵌入 ASP.NET 进程（Global.asax 生命周期管理）”。

**为什么更偏向 Windows**

- IIS 应用池默认存在 Idle Timeout、定时回收、站点停止等行为。
- Linux 下常见的 Mono/XSP 或 Docker 运行方式通常是单进程常驻，不会像 IIS AppPool 那样频繁回收。

**典型现象**

- 刚访问站点或刚重启应用池时能连，过一段时间后突然又提示服务器未启动。
- 教师管理页状态会随着应用池回收变成“已停止”，重新访问站点后才可能恢复。

**最小验证办法**

1. 在 IIS 中检查对应 AppPool 的 `Idle Time-out`、定时回收和站点自动停止策略。
2. 手动回收应用池后重新打开 `teacher/chatmanage.aspx`，看状态是否从“已停止”恢复。
3. 如果故障具有“间歇性、空闲一段时间后复现”的特征，这一项优先级会上升。

## 次级部署缺口

### 5. 没有独立 `serverIp` 配置，导致聊天端点无法指到另一个主机

**源码证据**

- `student/chat.aspx.cs` 最后固定 `serverIp = "";`
- `js/chat.js` 只是透传这个值
- `code/imgchat/chat.js` 只有在 `serverip != ""` 时才会改用指定主机

**影响**

- 如果 Windows 环境想把 Web 站点放在 IIS，而把聊天服务单独放到别的主机或代理后面，当前页面没有现成配置入口。
- 这不是你这次现象最像的首因，但它解释了为什么“站点能访问、聊天服务另有地址”这种部署方式现在会失败。

**最小验证办法**

- 确认 Windows 部署是否尝试把聊天端点放到不同主机、不同域名或反向代理后面；如果有，当前代码默认不支持这条路径。

## 建议的最小验证顺序

1. **先看页面是不是 HTTPS。**
   如果是，优先看浏览器里实际失败的是不是 `wss://<host>:8188/`。
2. **再看教师聊天管理页状态。**
   如果管理页显示“运行中”，但学生页连不上，最可疑的是协议/TLS 或端口暴露问题；如果管理页显示“已停止”，优先查启动失败。
3. **再查 Windows 主机 8188 监听和外部可达性。**
   先 `netstat -ano | findstr :8188`，再 `Test-NetConnection`。
4. **最后查 IIS 生命周期。**
   只有在问题表现为“有时正常、有时过一段时间失效”时，把 AppPool 回收/空闲停用提到更高优先级。

## 当前优先级排序

| 优先级 | 候选原因 | 触发条件 |
|---|---|---|
| P1 | `https -> wss://8188`，但服务端只有明文 `ws` | Windows IIS 站点启用 HTTPS |
| P2 | `Application_Start` 启动失败且异常被吞掉 | 教师管理页显示“已停止”或没有 8188 监听 |
| P3 | 8188 被防火墙/代理/网络策略阻断 | 服务运行中，但远端无法访问 8188 |
| P4 | IIS AppPool 生命周期导致聊天服务被回收 | 故障呈现间歇性、空闲后复发 |
| P5 | 需要独立聊天主机但 `serverIp` 无配置入口 | 部署拓扑不是“同主机同域名 + 8188” |
