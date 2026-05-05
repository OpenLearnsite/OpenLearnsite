---
type: quick
id: 260504-vhb
name: student-program-aspx-css
phase: quick
completed_date: 2026-05-04
tasks:
  total: 2
  completed: 2
commits:
  - a10c7d6: "fix(student): 修复 program.aspx 教师模拟学生时开关指令按钮未显示 (#IJKUQE)"
duration: ~
key_files:
  created: []
  modified:
    - student/program.aspx
    - student/program.aspx.cs
---

# Quick Task 260504-vhb: 找回 student/program.aspx 开关指令按钮

修复教师模拟学生时，student/program.aspx 页面中"开关指令"(BtnBegin) 按钮不显示的问题。该按钮曾在 CSS 改版中丢失。

## Tasks Executed

### Task 1: 修复 code-behind 中 BtnBegin.Visible 逻辑

**文件:** `student/program.aspx.cs`

在 `ShowIpWorkDone()` 的教师模拟分支 (`Snum.StartsWith("s") && cook.Sid < 0`) 中：
- 将 `BtnBegin.Visible = false` 改为 `BtnBegin.Visible = true`
- 新增初始化逻辑：根据 `IsRscratch(Qgrade, Qclass)` 状态设置 `Labelscratch.Text` 初始值
- 正常学生分支 (`else`) 保持不变

### Task 2: 添加缺失的 program.css 引用

**文件:** `student/program.aspx`

在 kindeditor CSS 之后添加：
```html
<link href="../css/theme/student/program.css" rel="stylesheet" type="text/css" />
```

## Success Criteria

- [x] 教师模拟学生时 BtnBegin 开关按钮可见
- [x] 正常学生登录时 BtnBegin 按钮不可见
- [x] Labelscratch 初始显示正确的 Rscratch 状态
- [x] program.css 被页面正确加载
