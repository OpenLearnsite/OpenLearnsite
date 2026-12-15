/* ============================================================
   06 数据 · 积分商店默认商品（7 件）
   ------------------------------------------------------------
   · 类型：game_time 游戏时长 / privilege 特权卡 /
           cosmetic 荣誉装扮 / physical 实物奖励
   · 逐条按名称判重，重复执行安全；老师可在积分后台再改价或下架
   ============================================================ */

IF NOT EXISTS (SELECT 1 FROM PointShopItem WHERE ItemName = N'游戏时长券')
INSERT PointShopItem(ItemName,ItemType,Icon,Descr,Price,Stock,LimitPerSession,Status,Sort,Meta,Updated)
VALUES(N'游戏时长券',N'game_time',N'🎮',N'兑换后获得 15 分钟游戏时间，可在游戏中心任选游戏',50,999,1,1,1,N'{"minutes":15}',GETDATE());

IF NOT EXISTS (SELECT 1 FROM PointShopItem WHERE ItemName = N'免作业卡')
INSERT PointShopItem(ItemName,ItemType,Icon,Descr,Price,Stock,LimitPerSession,Status,Sort,Meta,Updated)
VALUES(N'免作业卡',N'privilege',N'📝',N'可向任课老师申请免除一次书面作业，每科每周限用一次',150,999,1,1,2,NULL,GETDATE());

IF NOT EXISTS (SELECT 1 FROM PointShopItem WHERE ItemName = N'换座位卡')
INSERT PointShopItem(ItemName,ItemType,Icon,Descr,Price,Stock,LimitPerSession,Status,Sort,Meta,Updated)
VALUES(N'换座位卡',N'privilege',N'💺',N'可申请在下次上机课时更换一次座位',80,999,1,1,3,NULL,GETDATE());

IF NOT EXISTS (SELECT 1 FROM PointShopItem WHERE ItemName = N'优先选课卡')
INSERT PointShopItem(ItemName,ItemType,Icon,Descr,Price,Stock,LimitPerSession,Status,Sort,Meta,Updated)
VALUES(N'优先选课卡',N'privilege',N'🌟',N'社团或拓展课选课时优先选择一次',100,999,1,1,4,NULL,GETDATE());

IF NOT EXISTS (SELECT 1 FROM PointShopItem WHERE ItemName = N'荣誉徽章')
INSERT PointShopItem(ItemName,ItemType,Icon,Descr,Price,Stock,LimitPerSession,Status,Sort,Meta,Updated)
VALUES(N'荣誉徽章',N'cosmetic',N'🏅',N'个人主页展示荣誉徽章，积分英雄榜可见',120,999,0,1,5,NULL,GETDATE());

IF NOT EXISTS (SELECT 1 FROM PointShopItem WHERE ItemName = N'个性头像框')
INSERT PointShopItem(ItemName,ItemType,Icon,Descr,Price,Stock,LimitPerSession,Status,Sort,Meta,Updated)
VALUES(N'个性头像框',N'cosmetic',N'🖼️',N'个人主页头像装饰边框，有效期为一学期',200,999,0,1,6,NULL,GETDATE());

IF NOT EXISTS (SELECT 1 FROM PointShopItem WHERE ItemName = N'精美文具礼包')
INSERT PointShopItem(ItemName,ItemType,Icon,Descr,Price,Stock,LimitPerSession,Status,Sort,Meta,Updated)
VALUES(N'精美文具礼包',N'physical',N'✏️',N'笔记本、中性笔等文具礼包一份，兑换后由老师发放',300,50,0,1,7,NULL,GETDATE());
