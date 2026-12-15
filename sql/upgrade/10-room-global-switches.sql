/* ============================================================
   10 结构 · Room 增加 8 个「全局类」开关（按班级落库）
   ------------------------------------------------------------
   · 这些开关原来只存在 website.xml（全站唯一），现在下沉到班级行：
     教师在任一班级切换，会同步写入他所有任教班级（按 Rhid）。
   · 列可空：NULL 表示本班从未设置过，读取时回落 website.xml 的原全局值，
     避免老数据行为突变。
   · Rpreclasscheck 课前检查
   · Rgames        游戏中心（打字指法页的游戏链接）
   · Rgroupchat    小组讨论（右下角在线聊天浮窗）
   · Raichat       学生端 AI 助手
   · Rstudentpanel 学生操作面板（学案页渲染开关）
   · Rtyping       打字宝典
   · Rsummary      学习汇总
   · Rhonors       荣誉榜
   ============================================================ */

IF COL_LENGTH('Room','Rpreclasscheck') IS NULL
    ALTER TABLE Room ADD Rpreclasscheck bit NULL;
GO
IF COL_LENGTH('Room','Rgames') IS NULL
    ALTER TABLE Room ADD Rgames bit NULL;
GO
IF COL_LENGTH('Room','Rgroupchat') IS NULL
    ALTER TABLE Room ADD Rgroupchat bit NULL;
GO
IF COL_LENGTH('Room','Raichat') IS NULL
    ALTER TABLE Room ADD Raichat bit NULL;
GO
IF COL_LENGTH('Room','Rstudentpanel') IS NULL
    ALTER TABLE Room ADD Rstudentpanel bit NULL;
GO
IF COL_LENGTH('Room','Rtyping') IS NULL
    ALTER TABLE Room ADD Rtyping bit NULL;
GO
IF COL_LENGTH('Room','Rsummary') IS NULL
    ALTER TABLE Room ADD Rsummary bit NULL;
GO
IF COL_LENGTH('Room','Rhonors') IS NULL
    ALTER TABLE Room ADD Rhonors bit NULL;
GO
