---
name: quick-260507-ura
description: 修复ZIP导入时图片文件路径处理+Survey路径替换+导入进度提示
status: complete
---

# Quick Task 260507-ura: 修复ZIP导入图片定位+进度提示

## Summary

修复 `ImportCourse.PackageUpload` 中三个问题：
1. 图片文件未根据 Course.xml 中 img src 精确匹配→复制到正确 store 路径
2. Survey 导入时 Qtitle 中的 store 路径未替换
3. 导入过程无进度提示

### Changes

**ImportCourse.cs:**
- 新增 `_progressLog` 静态列表和 `GetProgressLog()` 方法
- `PackageUpload`: 各步骤记录进度；新增 `ExtractMediaFiles` 调用，解析 Course.xml 中 img src 引用，在 ZIP 中匹配图片文件并复制到 `/store/{newCid}/` 路径
- `ExtractMediaFiles`: 解析 Course.xml 中 img src（支持 `&lt;img` 编码和 `<img`），提取文件名→目标路径映射，遍历 ZIP 条目精确匹配并复制图片
- `CreateSurveyImport`: 提取 oldCid 并传递给 CreateSurveyQuestion
- `CreateSurveyQuestion`: 对 Qtitle 中的 `store/{oldCid}` 路径替换为 `store/{newCid}`

**courseimport.aspx.cs:**
- `Btnimport_Click`: 成功时追加 `GetProgressLog()` 到 Labelmsg

### 导入进度示例

```
✓ 学案包已上传到服务器
✓ 已从压缩包中提取 Course.xml
✓ 学案数据已导入数据库，新学案编号: 12345
✓ 已创建学案存储目录
  正在处理 2 个图片文件...
    ✓ 语音合成.jpg → /store/12345/语音合成.jpg
    ✓ banner.png → /store/12345/banner.png
✓ 已复制 2 个媒体文件到存储目录
✓ 导入完成！
```
