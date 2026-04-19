---
quick_id: 260420-sdc
title: 修复开发环境启动时数据库密码与 compose 注入断链
status: ready
created: 2026-04-20
type: quick
files_expected:
  - docker-compose.yml
  - scripts/start_dev.sh
  - .planning/STATE.md
must_haves:
  - `scripts/start_dev.sh` 继续以根目录 `web.config` 的 `SqlServer` 连接串密码为真源，不能再让 compose 内部的硬编码密码覆盖脚本导出的 `DB_PASSWORD`。
  - 开发启动脚本必须在同一次执行中把数据库和 Web 服务都带起，避免脚本已把数据库切到新密码，但后续单独 `docker compose up` 又让 Web 容器沿用旧密码启动失败。
  - 保留现有 quick workflow gates：先记录计划，再做自动化验证，最后更新 `STATE.md` 与 quick summary 并形成原子提交。
verification:
  - bash scripts/start_dev.sh
  - docker exec "$(docker compose ps -q learnsite-db)" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$(python3 -c 'import pathlib,re; text=pathlib.Path("web.config").read_text(); print(re.search(r"pwd=([^;]+);", text).group(1))')" -C -Q "SELECT 1"
  - curl -fsS http://localhost:8080/index.aspx >/tmp/openlearnsite-start-dev-index.html
---

# Quick Task 260420-sdc Plan

## Objective

修复本地开发环境在 `web.config` 数据库密码被修改后仍无法稳定启动的问题。
当前断点在于 `scripts/start_dev.sh` 虽然会从 `web.config` 读取目标密码并导出
`DB_PASSWORD`，但 `docker-compose.yml` 里 `learnsite-db` 和 `learnsite-web`
仍写死默认密码，导致脚本带起数据库后，Web 容器并不会继承同一套凭据。

## Context

- @.planning/STATE.md
- @AGENTS.md
- @web.config
- @docker-compose.yml
- @scripts/start_dev.sh
- @entrypoint.sh

- `scripts/start_dev.sh` 已具备“读取 `web.config`、探测旧密码、必要时旋转或重建
  本地 SQL Server”的修复逻辑，但它只启动数据库服务，末尾只是打印一条需要
  再手工执行的 `docker compose up` 命令。
- `docker-compose.yml` 当前把 `DB_PASSWORD` 和 `MSSQL_SA_PASSWORD` 都写死为
  `YourStrong@Passw0rd123`，使脚本内导出的环境变量对 compose 服务定义不生效。
- `entrypoint.sh` 已支持把运行时 `DB_PASSWORD` 注入 `/app/web.config`，所以这次
  quick 的最小正确修复是让 compose 真正消费该环境变量，并让启动脚本在一次
  执行里完成整套开发栈启动。

## Task 1

<task type="auto">
  <name>收紧 compose 数据库密码注入契约</name>
  <files>docker-compose.yml</files>
  <action>把 `learnsite-web` 的 `DB_PASSWORD` 和 `learnsite-db` 的 `MSSQL_SA_PASSWORD` 都改为优先读取外部 `DB_PASSWORD`，保留当前默认值仅作为未通过脚本启动时的回退。这样 `scripts/start_dev.sh` 导出的目标密码才能被 compose 服务真正消费。</action>
  <verify>
    <automated>bash scripts/start_dev.sh</automated>
  </verify>
  <done>compose 中不再写死一套独立于 `web.config` 的运行时数据库密码。</done>
</task>

## Task 2

<task type="auto">
  <name>让开发启动脚本一次带起完整开发栈</name>
  <files>scripts/start_dev.sh</files>
  <action>在数据库准备完成后，由 `scripts/start_dev.sh` 直接启动并重建 `learnsite-web`，确保同一次脚本运行里的 `DB_PASSWORD` / `DB_HOST` 环境变量同时作用于数据库和 Web 容器，不再把最后一步留给用户手工执行。</action>
  <verify>
    <automated>bash scripts/start_dev.sh && curl -fsS http://localhost:8080/index.aspx >/tmp/openlearnsite-start-dev-index.html</automated>
  </verify>
  <done>执行 `bash scripts/start_dev.sh` 后，开发数据库和 Web 服务都已启动，首页可访问且不会因数据库密码漂移失败。</done>
</task>

## Success Criteria

- `scripts/start_dev.sh` 读取到的目标密码会同时传给 compose 的数据库和 Web 服务。
- 修改 `web.config` 密码后，只需重新执行 `bash scripts/start_dev.sh` 即可恢复开发环境。
- 数据库容器可用当前 `web.config` 密码执行 `SELECT 1`，并且 `http://localhost:8080/index.aspx` 可返回页面内容。
