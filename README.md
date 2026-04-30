# LearnSite 信息技术学习平台

[![Latest稳定版](https://img.shields.io/badge/Latest-v2.0.0.3.202604282309-brightgreen?style=flat-square&logo=gitee)](https://gitee.com/nylon26/openlearnsite/releases)
[![Dev预览版](https://img.shields.io/badge/Dev-v2.0.0.2.20260419125025-blue?style=flat-square&logo=gitee)](https://gitee.com/nylon26/openlearnsite/releases)

## 目录

- [项目介绍](#项目介绍)
- [功能结构](#功能结构)
- [快速开始](#快速开始)
- [部署方式](#部署方式)
  - [Docker 部署](#docker-部署)
  - [Linux 部署](#linux-部署)
  - [Windows 部署](#windows-部署)
- [环境变量说明](#环境变量说明)
- [常见问题](#常见问题)
- [相关资源](#相关资源)
- [未来规划](#未来规划)
- [贡献者](#贡献者)

---

## 项目介绍

[LearnSite](https://www.openlearnsite.com) 是一个专为中小学信息技术课堂设计的**开源教学辅助平台**。它通过整合新课教学、作业提交、作品互评、课堂测验及资源管理等功能，将教师从繁重的批改与统计中解放出来，让教学更聚焦于课堂本身。

平台支持**高度定制**：教师可按需开关功能模块、调整界面，甚至绑定学生 IP 实现精细化管理。同时，活跃的社区持续推动其进化——2026 年初的更新已加入**网页课件活动、物联网/人工智能体验（如人脸识别、AI 绘画）及在线协作工具**，紧跟技术前沿。

## 功能结构

### 平台架构

- **学生平台**：网站首页、我的课程、我的作品、常识测验、打字练习、资源下载
- **教师平台**：上课、备课、作品、签到、学生、测验、打字、资源、信息、状态
- **系统后台**：系统设置、班级设置、教师管理、新生导入、空间生成、学年升班、系统退出

### 核心特色

- **多平台支持**：Docker、Linux、Windows 全平台部署
- **丰富的教学工具**：编程学习、AI 体验、Scratch 积木编程、在线协作表格等
- **完整的评价体系**：作业互评、课堂表现、测验排行
- **智能管理**：学生 IP 绑定、自动签到、成绩统计

---

## 快速开始

### Docker 一键部署（推荐）

```bash
# 克隆项目
git clone https://gitee.com/nylon26/openlearnsite.git
cd openlearnsite

# 启动服务
docker-compose up -d

# 访问系统
open http://localhost:8080
```

### 环境要求

| 组件 | 要求 |
|------|------|
| Docker | 20.10+ |
| Docker Compose | 2.0+ |
| 内存 | 4GB+ |
| 硬盘 | 20GB+ |

---

## 部署方式

### Docker 部署

[![dev 最后更新](https://img.shields.io/badge/dynamic/json?label=dev%20%E6%9C%80%E5%90%8E%E6%9B%B4%E6%96%B0&query=%24.last_updated&url=https%3A%2F%2Fhub.docker.com%2Fv2%2Frepositories%2Forzg%2Flearnsite-web%2Ftags%2Fdev&color=blue&logo=docker)](https://hub.docker.com/r/orzg/learnsite-web)

#### 部署步骤

1. **克隆项目**
   ```bash
   git clone https://gitee.com/nylon26/openlearnsite.git
   cd openlearnsite
   ```

2. **修改配置（可选）**
   
   编辑 `docker-compose.yml` 中的环境变量：
   - `MSSQL_SA_PASSWORD`：数据库密码（默认 `YourStrong@Passw0rd123`）
   - `DB_PASSWORD`：应用连接密码（必须与上面一致）

3. **启动服务**
   ```bash
   docker-compose up -d
   ```

4. **查看状态**
   ```bash
   docker-compose ps
   ```

5. **查看日志**
   ```bash
   docker-compose logs -f
   ```

6. **停止服务**
   ```bash
   docker-compose down
   ```

#### 访问地址

- LearnSite：http://localhost:8080

#### 数据持久化

- 应用数据：`./app` 目录
- 数据库数据：Docker 卷 `mssql_data`

### Linux 部署

**1. 安装依赖**
```bash
# Ubuntu/Debian
sudo apt-get update
sudo apt-get install -y mono-complete mono-xsp4

# CentOS/RHEL
sudo yum install -y mono-complete mono-xsp4
```

**2. 部署步骤**
1. **下载发布包**
   ```bash
   git clone https://gitee.com/nylon26/openlearnsite /var/www/openlearnsite
   ```

2. **配置权限**
   ```bash
   sudo chown -R www-data:www-data /var/www/openlearnsite
   sudo chmod +x /var/www/openlearnsite
   ```

3. **启动 XSP4 服务器**
   ```bash
   cd /var/www/openlearnsite
   xsp4 --port 8080 --address 0.0.0.0 --nonstop
   ```

4. **设置为系统服务** (可选)
   创建 `learnsite.service` 文件：
   ```ini
   [Unit]
   Description=LearnSite Web Application
   After=network.target

   [Service]
   WorkingDirectory=/var/www/openlearnsite
   ExecStart=/usr/bin/xsp4 --port 8080 --address 0.0.0.0 --nonstop
   Restart=always
   User=www-data

   [Install]
   WantedBy=multi-user.target
   ```

   ```bash
   sudo systemctl enable learnsite.service
   sudo systemctl start learnsite.service
   ```

### Windows 部署

**1. 安装依赖**
- **.NET Framework 4.8** (Windows 10/11 已内置)
- **IIS** (Internet Information Services)
- **SQL Server** (Express 版本即可)

**2. 部署步骤**
1. **下载发布包**
   从 Gitee Releases 下载最新的 `latest-v2.0.x_xxx.zip`

2. **解压到 IIS 目录**
   解压到 `C:\inetpub\wwwroot\openlearnsite`

3. **配置 IIS**
   - 打开 IIS 管理器
   - 创建新网站，指向 `C:\inetpub\wwwroot\openlearnsite`
   - 端口设置为 80 或其他可用端口
   - 应用池设置为 `.NET Framework v4.0`

4. **配置数据库**
   - 运行 `sql/learnsite.sql` 创建数据库
   - 修改 `web.config` 中的连接字符串

5. **启动网站**
   在 IIS 管理器中启动网站

---

## 环境变量说明

### Docker 环境变量

| 变量名 | 说明 | 默认值 | 是否必填 |
|--------|------|--------|----------|
| `DB_HOST` | 数据库主机地址 | `mssql` | 是 |
| `DB_NAME` | 数据库名称 | `learnsite` | 是 |
| `DB_USER` | 数据库用户名 | `sa` | 是 |
| `DB_PASSWORD` | 数据库密码 | `YourStrong@Passw0rd123` | 是 |
| `AUTO_UPDATE_SOURCE` | 是否自动更新源码 | `false` | 否 |
| `PRIMARY_REPO_URL` | 主源码仓库地址 | - | 否 |
| `BRANCH` | 源码分支 | `dev` | 否 |

### MSSQL 环境变量

| 变量名 | 说明 | 默认值 | 是否必填 |
|--------|------|--------|----------|
| `ACCEPT_EULA` | 接受 EULA 协议 | `Y` | 是 |
| `MSSQL_SA_PASSWORD` | SA 用户密码 | `YourStrong@Passw0rd123` | 是 |
| `MSSQL_PID` | SQL Server 版本 | `Express` | 否 |
| `TZ` | 时区 | `Asia/Shanghai` | 否 |
| `MSSQL_COLLATION` | 排序规则 | `Chinese_PRC_CI_AS` | 否 |

### web.config 数据库配置

```xml
<connectionStrings>
  <add name="LearnSiteConnectionString"
       connectionString="Data Source=localhost;Initial Catalog=learnsite;User ID=sa;Password=YourStrong!Passw0rd;Encrypt=false;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

---

## 常见问题

### 1. 端口被占用怎么办？

修改 `docker-compose.yml` 中的端口映射：
```yaml
ports:
  - "8081:8080"  # 将宿主机端口改为 8081
```

### 2. 数据库密码忘记了？

修改 `docker-compose.yml` 中的 `MSSQL_SA_PASSWORD` 和 `DB_PASSWORD`，然后重启服务：
```bash
docker-compose down
docker-compose up -d
```

### 3. 应用无法连接数据库？

检查以下几点：
- `DB_HOST` 是否正确（Docker 环境应为 `mssql`）
- `DB_PASSWORD` 是否与 `MSSQL_SA_PASSWORD` 一致
- 数据库容器是否健康运行：`docker ps`
- 防火墙是否允许容器间通信

### 4. 如何备份数据？

```bash
# 备份数据库数据
docker-compose exec mssql /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd123' -Q "BACKUP DATABASE learnsite TO DISK='/var/opt/mssql/backup/learnsite.bak'"

# 备份应用数据
tar -czf learnsite-backup.tar.gz ./app
```

### 5. 首次访问显示空白页？

1. 访问 `http://localhost:8080/upgrade.aspx` 进行初始化
2. 按照提示完成数据库配置
3. 初始化完成后重新访问主页

### 6. 如何更新应用？

```bash
# 停止服务
docker-compose down

# 拉取最新代码
git pull

# 重新启动
docker-compose up -d
```

---

## 相关资源

- **LearnSite 学习平台讨论 QQ 群**：5847120
- **官方网站**：[OpenLearnSite](https://www.openlearnsite.com/)
- **原作者**：[温州水乡 Github](https://github.com/WaterCountry/Learnsite)
- **代码仓库**：
  - [Gitee: LearnSite2.0](https://gitee.com/nylon26/openlearnsite)
  - [下一代LearnSite（规划中）](https://gitee.com/aymwoo/OpenLearn-Next)
  - [Gitee：LearnSite 1.x 主仓库源码](https://gitee.com/jnschool/learnsite-wz)
  - [Gitee：LearnSite 1.x 成都版分支源码](https://gitee.com/jnschool/game/tree/master/LearnSite_ChengDu)
  - [Github：learnsite-docker](https://github.com/RealKiro/learnsite-docker)
  - [Gitee：learnsite-docker (同步 Github 镜像)](https://gitee.com/realiy/learnsite-docker)
- **Docker 仓库**：
  - [learnsite-web](https://hub.docker.com/r/orzg/learnsite-web)
- **部署教程**：[LearnSite Docker 部署方案](https://gitee.com/realiy/learnsite-docker)
- **详细文档**：[LearnSite 部署指南](https://www.aino.fun/archives/learnsite-guide)

## 未来规划

- [ ] Github Actions/Gitee 流水线 自动化编译与发布测试流 (Release latest 稳定版/alpha 预览测试版)
- [ ] Github Actions/Gitee 流水线 自动化 Windows 运行环境测试流
- [ ] Github Actions/Gitee 流水线 自动化 Linux 运行环境测试流
- [x] Github Actions/Gitee 流水线 自动化 Docker 运行环境测试流
- [ ] 数据库备份增强与优化
- [ ] 适配 MySQL 数据库
- [ ] 适配 SQLite 数据库
- [ ] 适配 PostgreSQL 数据库
- [ ] 适配 Redis
- [ ] 适配插件中心（方便外挂自建服务如 easyvoice、peinture、飞象老师课件等）
- [ ] 代码精简与屎山优化（移除过时服务如 kindeditor）
- [ ] 使用现代化技术栈前后端重构

---

## 贡献者

感谢所有为 LearnSite 项目做出贡献的开发者！

| 项目 | 仓库 | 贡献者 |
|------|------|--------|
| 项目创始人 | [WaterCountry](https://github.com/WaterCountry) | 温州水乡 |
| 代码贡献 | [nylon26](https://gitee.com/nylon26) | nylon26 |
| Docker 部署 | [RealKiro](https://github.com/RealKiro) / [realiy](https://gitee.com/realiy) | realiy |
| 代码贡献 | [aymwoo](https://github.com/aymwoo) | aymwoo |
| 代码贡献 | [hylqb](https://github.com/hylqb) | hylqb |
| 代码贡献 | [jnschool](https://gitee.com/jnschool) | jnschool |
| 代码贡献 | [henggo](https://gitee.com/henggo) | henggo |
| 代码贡献 | [chinatianya](https://gitee.com/chinatianya) | chinatianya |

---

**LearnSite - 让信息技术教学更简单、更高效！**
