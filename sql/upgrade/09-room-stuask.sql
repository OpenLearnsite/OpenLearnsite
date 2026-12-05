/* ============================================================
   09 结构 · Room 增加学案页「我有问题」浮窗开关（按班级）
   ------------------------------------------------------------
   · Rstuask：1 显示，0 隐藏；默认 1
   ============================================================ */

IF COL_LENGTH('Room','Rstuask') IS NULL
    ALTER TABLE Room ADD Rstuask bit NOT NULL CONSTRAINT DF_Room_Rstuask DEFAULT(1);
