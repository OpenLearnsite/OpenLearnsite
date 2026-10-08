# 修复报告：版本更新检查永久误报（release.log 含构建时间戳）

## 1. 用户选择与方案实施
按照用户选择的**选项 A（完整保留与展示版本号）**进行实施：
1. **服务端放开版本段数限制**：
   - 修改 [`App_Code/Common/ReleaseLogHelper.cs`](file:///home/wuxf/Develop/openlearnsite/App_Code/Common/ReleaseLogHelper.cs#L11-L12)：
     将 `VersionLineRegex` 与 `VersionTokenRegex` 的 `{0,3}` 改为 `*`，支持任意段数版本。
   - 读取 `release.log` 中的 `v2.0.0.7.20260928163932` 时完整保留时间戳，`buildInfo.Version` 与母版页 `data-current-version` 输出完整的 5 段版本，与远端拉取的版本完全一致，更新比对返回 0，不再误报。
2. **侧边栏文字与元数据统一展示（选项 A）**：
   - [`App_Code/Common/GitBuildInfoHelper.cs`](file:///home/wuxf/Develop/openlearnsite/App_Code/Common/GitBuildInfoHelper.cs)：保持原有逻辑不变，`GetVersionLabel()` 完整呈现版本号（如 `版本v2.0.0.7.20260928163932`）。
3. **补充单元测试锁定契约**：
   - 修改 [`Tests/CommonLogicTests/CommonLogicTests.cs`](file:///home/wuxf/Develop/openlearnsite/Tests/CommonLogicTests/CommonLogicTests.cs#L1041-L1080)，补充 4 组单元测试：
     - `ReleaseLogHelper_ReadCurrentVersion_KeepsTimestampedFivePartVersion`
     - `ReleaseLogHelper_ReadCurrentVersion_ParsesTimestampedNamedVersionLine`
     - `ReleaseLogHelper_NormalizeVersion_PreservesFivePartVersionAndAddsLeadingV`
     - `SiteBuildInfo_GetVersionLabel_ShowsFullVersion`

## 2. 测试证据
- 运行测试命令：
  ```bash
  dotnet test Tests/CommonLogicTests/CommonLogicTests.csproj -f net8.0 --filter "ReleaseLogHelper|SiteBuildInfo" --no-restore
  ```
- 测试结果：`Passed! - Failed: 0, Passed: 9, Skipped: 0, Total: 9`
- 日志文件：[`artifacts/logs/test_version_check.log`](file:///home/wuxf/Develop/openlearnsite/artifacts/logs/test_version_check.log)
