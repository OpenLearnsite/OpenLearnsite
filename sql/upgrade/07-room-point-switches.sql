/* ============================================================
   07 结构 · Room 增加学生顶栏入口开关（按班级）
   ------------------------------------------------------------
   · Rpointgame / Rpointmine：1 显示，0 隐藏；默认 1
   ============================================================ */

IF COL_LENGTH('Room','Rpointgame') IS NULL
    ALTER TABLE Room ADD Rpointgame bit NOT NULL CONSTRAINT DF_Room_Rpointgame DEFAULT(1);

IF COL_LENGTH('Room','Rpointmine') IS NULL
    ALTER TABLE Room ADD Rpointmine bit NOT NULL CONSTRAINT DF_Room_Rpointmine DEFAULT(1);
