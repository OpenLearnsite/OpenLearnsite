/* ============================================================
   08 结构 · Room 增加学生修改密码权限（按班级）
   ------------------------------------------------------------
   · Rpwdedit：1 允许本班学生自行修改密码，0 禁止；默认 1
   ============================================================ */

IF COL_LENGTH('Room','Rpwdedit') IS NULL
    ALTER TABLE Room ADD Rpwdedit bit NOT NULL CONSTRAINT DF_Room_Rpwdedit DEFAULT(1);
