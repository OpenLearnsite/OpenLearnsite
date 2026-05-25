---
name: quick-260507-ue3
description: 在ImportCourse.cs中添加Survey/SurveyQuestion/SurveyItem的ZIP包导入支持
status: complete
---

# Quick Task 260507-ue3: 将XML测验导入应用到course.aspx的导入学案流程

## Summary

在 `App_Code/Store/ImportCourse.cs` 的 `ImportXml()` 方法中添加了对 Course.xml 中 Survey/SurveyQuestion/SurveyItem 三个表的导入支持。

### Changes

**ImportCourse.cs:**
- `ImportXml()`: 新增 dtSurvey, dtSurveyQuestion, dtSurveyItem 三个 DataTable 变量，从 DataSet 读取对应表数据，调用 CreateSurveyImport 方法，并在 finally 块中 dispose
- `CreateSurveyImport()`: 遍历 Survey 表，仅处理 Vtype=1（测验类型），创建新 Survey 记录后调用 CreateSurveyQuestion 导入子题目
- `CreateSurveyQuestion()`: 遍历 SurveyQuestion 表，通过 DataView.RowFilter 按旧 Qvid 过滤，创建新题目后调用 CreateSurveyItem 导入选项
- `CreateSurveyItem()`: 遍历 SurveyItem 表，通过 DataView.RowFilter 按旧 Mqid 过滤，创建新选项

### 数据流

```
ZIP包 → 解压到temp → ImportXml() 读取 Course.xml
  → DataSet.ReadXml → dtSurvey/dtsurveyQuestion/dtsurveyItem
  → CreateSurveyImport (仅 Vtype=1)
    → CreateSurveyQuestion (按 Qvid 过滤)
      → CreateSurveyItem (按 Mqid 过滤)
```

### 与 exam.aspx 前端导入的关系

| 维度 | exam.aspx (260507-u18) | course.aspx (本任务) |
|---|---|---|
| 触发方式 | 前端 JS 选择 XML 文件 | 后端 ZIP 包导入 |
| 数据格式 | 直接读取原始 XML | DataSet.ReadXml 解析 |
| 导入目标 | 浏览器端 examData JSON | 数据库 Survey 表 |
| 题型处理 | 转为 fill_blank，___ 标记 | 原样保存到 Survey 表 |
