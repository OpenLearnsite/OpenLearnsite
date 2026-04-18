---
phase: quick-260417-vb4-webconfig-sqlserver-docker-webconfig
plan: 260417-vb4
subsystem: infra
tags: [docker, sqlserver, web-config, mono, xsp4]
requires: []
provides:
  - Docker 开发链路统一使用 `web.config` 中的 SQL Server 密码真源
  - 本地开发 SQL Server 可在旧卷场景下旋转或重建到目标密码
  - Web 容器启动时会把运行态数据库主机和密码注入 `/app/web.config`
affects: [docker-compose, local-development, sqlserver]
tech-stack:
  added: []
  patterns: [runtime web.config injection via entrypoint, compose-driven local SQL password sync]
key-files:
  created: []
  modified: [docker-compose.yml, scripts/start_dev.sh, web.config.docker, entrypoint.sh, Dockerfile]
key-decisions:
  - "把 Docker 开发数据库密码继续锚定到根目录 web.config，而不是引入第二个配置真源。"
  - "当旧本地 SQL 容器密码未知或无效时，脚本直接执行受控重建，避免形成配置已改但数据库实际未同步的假状态。"
patterns-established:
  - "Docker Web 容器必须经由 entrypoint.sh 启动，确保运行态连接串占位符被实际替换。"
  - "本地开发数据库修复脚本优先尝试目标密码、再尝试发现旧密码旋转、最后回退到 compose 重建。"
requirements-completed: []
duration: 2h 34m
completed: 2026-04-18
---

# Quick task 260417-vb4 summary

**Docker 开发 SQL Server 密码、主机名和 Web 配置注入链路已统一，并通过容器鉴权与应用启动验证。**

## Performance

- **Duration:** 2h 34m
- **Started:** 2026-04-17T22:45:00Z
- **Completed:** 2026-04-18T01:19:08Z
- **Tasks:** 3
- **Files modified:** 5

## Accomplishments

- 收口 `docker-compose.yml`、`web.config.docker`、`entrypoint.sh`、`Dockerfile` 与 `scripts/start_dev.sh`，移除旧密码硬编码和失效注入路径。
- 让本地开发数据库启动脚本可识别旧本地容器、尝试旧密码旋转，并在无法确认时执行受控卷重建。
- 完成自动化验证：数据库可用 `learnsite@1234` 登录，Web 容器内 `/app/web.config` 已替换为 `learnsite-db` + 新密码，`index.aspx` 可返回页面内容。

## Task commits

Each task was committed atomically:

1. **Task 1: 统一开发环境密码与主机名契约，清掉旧密码硬编码** - `fa367fd` (chore)
2. **Task 2: 让已有本地 SQL Server 容器和数据卷真正切换到新 sa 密码** - `5aedb1c` (fix)
3. **Task 3: 重建开发容器并验证数据库鉴权与应用启动链路** - verification only, no code changes

## Files created/modified

- `docker-compose.yml` - 统一 DB 主机/密码环境变量，移除过时 `version` 字段，并切回本地已使用的 SQL Server 镜像源。
- `scripts/start_dev.sh` - 改为从 `web.config` 提取目标密码，按 compose 驱动数据库启动、旧密码探测/旋转和受控重建。
- `web.config.docker` - 用运行时占位符表达数据库主机和密码，保证容器内替换契约可执行。
- `entrypoint.sh` - 在启动 XSP4 前注入 `DB_HOST` 与 `DB_PASSWORD` 到 `/app/web.config`。
- `Dockerfile` - 改为使用 `entrypoint.sh` 作为容器入口。

## Decisions made

- 保持 `web.config` 为开发数据库密码唯一真源，避免 Docker 专属密码配置再次漂移。
- 把未知旧密码场景视为本地开发修复流程，直接走 compose 卷重建，比保留隐式旧密码回退更安全可靠。
- 使用仓库现有本地 SQL Server 镜像源 `mcr.azure.cn/mssql/server:2022-latest`，解决验证期间远端拉取过慢导致的阻塞问题。

## Deviations from plan

### Auto-fixed issues

**1. [Rule 3 - Blocking] Switched compose SQL image to the already-available mirror source**
- **Found during:** Task 2 / Task 3 verification
- **Issue:** `mcr.microsoft.com/mssql/server:2022-latest` pull repeatedly timed out in this environment, blocking required automated verification.
- **Fix:** Updated `docker-compose.yml` to use the repository's already-used `mcr.azure.cn/mssql/server:2022-latest` image source.
- **Files modified:** `docker-compose.yml`
- **Verification:** `bash scripts/start_dev.sh` succeeded and `docker compose up -d --build learnsite-db learnsite-web` completed.
- **Committed in:** `5aedb1c`

---

**Total deviations:** 1 auto-fixed (1 blocking)
**Impact on plan:** The deviation only removed an environment blocker and preserved the intended local SQL Server runtime behavior.

## Issues encountered

- Docker image pulls for SQL Server and Mono were slow; verification eventually succeeded after reusing the local SQL mirror source and allowing long build time.

## User setup required

None - no external service configuration required.

## Next phase readiness

- Local Docker development now starts against the same SQL password used by `web.config`.
- The stack is running with `openlearnsite-learnsite-db-1` and `openlearnsite-learnsite-web-1` active for follow-up checks.

## Self-check: PASSED

- Summary file created at `.planning/quick/260417-vb4-webconfig-sqlserver-docker-webconfig/260417-vb4-SUMMARY.md`.
- Verified commits exist: `fa367fd`, `5aedb1c`.
