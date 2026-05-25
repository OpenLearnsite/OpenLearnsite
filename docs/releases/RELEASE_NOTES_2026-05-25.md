# 版本发布说明 - 2026-05-25

## 概要
- **v2.0.0.5**：课程总评页空值保护与分组页面 DataBinding 异常修复
- **v2.0.0.4**：上传库重用与可见视频插入；思维导图本地下载；系统 UI 基准升级

## 重点更新

### 资源与编辑器
- **上传库重用**：重构教师端编辑器上传弹窗，支持从已上传资源库选择文件，减少重复上传
- **可见视频插入**：编辑器插入视频时可选择可见区域，精确控制视频展示范围
- **KindEditor 参数兼容**：修复上传 handler 中参数大小写不兼容问题

### 学生工具
- **思维导图下载按钮**：新增本地下载入口，配合同步防抖机制避免误触发
- **打字模块优化**：中文打字页左对齐排版、拼音首字提示、IME 输入法兼容性修复
- **作品与资源页**：修复下载学分问题、作品列表滚动问题

### 管理系统
- **数据库备份分页**：备份日志支持分页浏览，每页10条，上限200条
- **聊天历史查询**：教师端聊天管理面板支持历史记录查询与多条件过滤
- **课程表修复**：修复时间段列表未初始化错误

## 修复项
- **v2.0.0.5**：课程总评页 groupscores 空值保护；分组页面 ClassGroup DataBinding 异常修复
- **v2.0.0.4**：Docker 混合部署备份路径不匹配问题
- Excel 导入支持 xlsx 格式
- Seat 目录大小写导致 404 错误
- 课堂评价年级班级选择联动异常
- 课堂测验多题添加问题
- 学生加分边界条件处理
- 打字成绩未计入学期总评

## 重点变更区域
- v2.0.0.4 模块：`teacher/editor-upload-modal.js`、`student/kitymind.aspx`、`manager/backup.aspx`
- v2.0.0.4 样式：`css/theme/teacher/editor-upload-modal.css`、`code/idleturtle.css`
- v2.0.0.4 聊天：`App_Code/ChatServer/ChatLogQueryService.cs`、`teacher/chatmanage.aspx`
- v2.0.0.5 修复：`teacher/coursetotal.aspx.cs`、`App_Code/Dal/Students.cs`