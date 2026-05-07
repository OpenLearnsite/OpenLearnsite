# Quick Task 260507-ura: 修复ZIP导入时图片定位+进度提示

## Description
修复学案ZIP导入时图片文件路径处理，解析Course.xml中的img src引用匹配ZIP中的图片文件，并添加导入进度提示。

## Analysis

Current flow in `PackageUpload`:
1. `UnpackFilesXml` - 从ZIP中仅提取Course.xml到临时目录
2. `ImportXml` - 解析XML导入DB，更新内容中的`store/{oldCid}`→`store/{newCid}`
3. `UnpackFiles` - 将ZIP中所有文件提取到新store目录

问题:
- 没有进度提示，导入过程是黑盒
- Survey/SurveyQuestion/SurveyItem 的导入方法未做路径替换
- 图片文件直接从ZIP条目名提取，未与Course.xml中的img src做交叉验证

## Tasks

### Task 1: 重写图片提取逻辑+添加进度日志
- **files**: `App_Code/Store/ImportCourse.cs`
- **action**: 添加静态ProgressLog列表；在PackageUpload各步骤记录进度；将UnpackFiles替换为UnpackMediaFiles，根据Course.xml中的img src引用精确匹配ZIP条目并复制到正确路径
- **verify**: 导入后新store目录中的图片文件路径与Course.xml中的img src一致

### Task 2: 修复Survey导入中的路径替换
- **files**: `App_Code/Store/ImportCourse.cs`
- **action**: 在CreateSurveyQuestion中对Qtitle做store路径替换
- **verify**: 导入后SurveyQuestion表的Qtitle中路径指向新Cid

### Task 3: 更新courseimport.aspx.cs显示进度
- **files**: `teacher/courseimport.aspx.cs`
- **action**: 读取ImportCourse.ProgressLog并追加到Labelmsg显示
- **verify**: 导入完成后页面显示详细的步骤进度
