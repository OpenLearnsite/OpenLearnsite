---
phase: quick-260420-sdc-dev-startup-password-sync
plan: 260420-sdc
subsystem: infra
tags: [docker, sqlserver, web-config, dev-environment]
requires: []
provides:
  - Compose services now inherit the runtime database password exported by `scripts/start_dev.sh`
  - `bash scripts/start_dev.sh` now starts the database and web services in one pass
  - `web.config` password extraction now reads the real `SqlServer` connection string instead of comment text
affects: [docker-compose, local-development, startup-script]
tech-stack:
  added: []
  patterns: [XML-based SqlServer password extraction, one-command dev stack startup]
key-files:
  created: [.planning/quick/260420-sdc-dev-startup-password-sync/260420-sdc-PLAN.md]
  modified: [docker-compose.yml, scripts/start_dev.sh, .planning/STATE.md]
key-decisions:
  - "Keep `web.config` as the single password source for local Docker startup instead of adding a new env file or second config authority."
  - "Fix the startup breakage at the compose/script boundary: compose must consume exported `DB_PASSWORD`, and `start_dev.sh` must finish the full stack startup itself."
patterns-established:
  - "When local startup scripts export runtime database credentials, compose service definitions must reference those env vars instead of hard-coded literals."
  - "Password extraction from `web.config` must parse the `SqlServer` connection string node, not regex-match arbitrary `pwd=` text in comments."
requirements-completed:
  - "修复开发环境启动配置，确保修改 `web.config` 数据库密码后仍可正确启动开发环境"
  - "执行完整 quick workflow，保留 workflow gates、STATE.md 更新和原子提交"
duration: 40min
completed: 2026-04-20
---

# Quick task 260420-sdc summary

**开发环境启动链路现在会从 `web.config` 的真实 `SqlServer` 连接串提取密码，
并在同一次 `bash scripts/start_dev.sh` 执行里把数据库和 Web 服务一起带起，
避免 compose 硬编码旧密码导致的启动失败。**

## Performance

- **Duration:** 40 min
- **Started:** 2026-04-19T22:25:00Z
- **Completed:** 2026-04-19T23:05:51Z
- **Tasks:** 2
- **Files modified:** 4

## Accomplishments

- Root-caused the startup failure to two linked issues: compose still hard-coded the SQL password, and `start_dev.sh` only prepared the database instead of launching the whole stack.
- Found and fixed a second blocker during verification: the script's old regex was reading `pwd=` from the instructional comment in `web.config`, which produced an invalid overlong SQL password.
- Verified the repaired flow end-to-end with `bash scripts/start_dev.sh`, direct SQL login, and a successful `curl` to `http://localhost:8080/index.aspx`.

## Files created/modified

- `docker-compose.yml` - Makes `learnsite-db` and `learnsite-web` consume `${DB_PASSWORD}` at runtime instead of a fixed literal.
- `scripts/start_dev.sh` - Parses the `SqlServer` connection string via XML and starts the web service after database initialization.
- `.planning/quick/260420-sdc-dev-startup-password-sync/260420-sdc-PLAN.md` - Captures the quick plan and required workflow gates.
- `.planning/STATE.md` - Records the new quick-task decision and completion entry.

## Decisions made

- Keep the fix in the existing `scripts/start_dev.sh` and compose flow rather than adding a separate startup helper.
- Treat comment text in `web.config` as untrusted for credential parsing; only the actual `connectionStrings/add[name="SqlServer"]` node is authoritative.

## Verification

- `bash scripts/start_dev.sh`
- `docker exec "$(docker compose ps -q learnsite-db)" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$(python3 - <<'PY'
import xml.etree.ElementTree as ET
root = ET.parse('web.config').getroot()
for element in root.find('connectionStrings').findall('add'):
    if element.get('name') == 'SqlServer':
        for part in element.get('connectionString', '').split(';'):
            key, sep, value = part.partition('=')
            if sep and key.strip().lower() == 'pwd':
                print(value.strip())
                raise SystemExit(0)
print('')
PY
)" -C -Q "SELECT 1"`
- `curl -fsS http://localhost:8080/index.aspx >/tmp/openlearnsite-start-dev-index.html`

## Self-check: PASSED

- Summary file created at `.planning/quick/260420-sdc-dev-startup-password-sync/260420-sdc-SUMMARY.md`.
- Startup verification passed with the current `web.config` password.
