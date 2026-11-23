/* ============================================================
   最终版字库（从运行站点导出）  2026-11-19 21:30
   说明：只含 INSERT，不含任何 DELETE / 备份 / 清空动作。
        每条前面带存在性判断，重复执行不会产生重复行。
 ============================================================ */

-- ---------- TypeTyperLevel（11 行） ----------
IF NOT EXISTS(select 1 from TypeTyperLevel where Tllevel=3) INSERT INTO TypeTyperLevel(Tllevel,Tltitle,Tlcustom,Tlupdated) VALUES(3,N'二年级上册',0,'2026-11-18 23:28:43')
IF NOT EXISTS(select 1 from TypeTyperLevel where Tllevel=4) INSERT INTO TypeTyperLevel(Tllevel,Tltitle,Tlcustom,Tlupdated) VALUES(4,N'二年级下册',0,'2026-11-18 23:28:43')
IF NOT EXISTS(select 1 from TypeTyperLevel where Tllevel=5) INSERT INTO TypeTyperLevel(Tllevel,Tltitle,Tlcustom,Tlupdated) VALUES(5,N'三年级上册',0,'2026-11-18 23:28:43')
IF NOT EXISTS(select 1 from TypeTyperLevel where Tllevel=6) INSERT INTO TypeTyperLevel(Tllevel,Tltitle,Tlcustom,Tlupdated) VALUES(6,N'三年级下册',0,'2026-11-18 23:28:44')
IF NOT EXISTS(select 1 from TypeTyperLevel where Tllevel=7) INSERT INTO TypeTyperLevel(Tllevel,Tltitle,Tlcustom,Tlupdated) VALUES(7,N'四年级上册',0,'2026-11-18 23:28:44')
IF NOT EXISTS(select 1 from TypeTyperLevel where Tllevel=8) INSERT INTO TypeTyperLevel(Tllevel,Tltitle,Tlcustom,Tlupdated) VALUES(8,N'四年级下册',0,'2026-11-18 23:28:44')
IF NOT EXISTS(select 1 from TypeTyperLevel where Tllevel=9) INSERT INTO TypeTyperLevel(Tllevel,Tltitle,Tlcustom,Tlupdated) VALUES(9,N'五年级上册',0,'2026-11-18 23:28:44')
IF NOT EXISTS(select 1 from TypeTyperLevel where Tllevel=10) INSERT INTO TypeTyperLevel(Tllevel,Tltitle,Tlcustom,Tlupdated) VALUES(10,N'五年级下册',0,'2026-11-18 23:28:44')
IF NOT EXISTS(select 1 from TypeTyperLevel where Tllevel=11) INSERT INTO TypeTyperLevel(Tllevel,Tltitle,Tlcustom,Tlupdated) VALUES(11,N'六年级上册',0,'2026-11-18 23:28:44')
IF NOT EXISTS(select 1 from TypeTyperLevel where Tllevel=12) INSERT INTO TypeTyperLevel(Tllevel,Tltitle,Tlcustom,Tlupdated) VALUES(12,N'六年级下册',0,'2026-11-18 23:28:44')
IF NOT EXISTS(select 1 from TypeTyperLevel where Tllevel=13) INSERT INTO TypeTyperLevel(Tllevel,Tltitle,Tlcustom,Tlupdated) VALUES(13,N'经典短文',0,'2026-11-18 23:28:44')

-- ---------- TypeChineseLevel（9 行） ----------
IF NOT EXISTS(select 1 from TypeChineseLevel where Nllevel=5) INSERT INTO TypeChineseLevel(Nllevel,Nltitle,Nlcustom,Nlupdated) VALUES(5,N'三年级上册',0,'2026-11-19 00:38:13')
IF NOT EXISTS(select 1 from TypeChineseLevel where Nllevel=6) INSERT INTO TypeChineseLevel(Nllevel,Nltitle,Nlcustom,Nlupdated) VALUES(6,N'三年级下册',0,'2026-11-19 00:38:13')
IF NOT EXISTS(select 1 from TypeChineseLevel where Nllevel=7) INSERT INTO TypeChineseLevel(Nllevel,Nltitle,Nlcustom,Nlupdated) VALUES(7,N'四年级上册',0,'2026-11-19 08:50:32')
IF NOT EXISTS(select 1 from TypeChineseLevel where Nllevel=8) INSERT INTO TypeChineseLevel(Nllevel,Nltitle,Nlcustom,Nlupdated) VALUES(8,N'四年级下册',0,'2026-11-19 08:50:32')
IF NOT EXISTS(select 1 from TypeChineseLevel where Nllevel=9) INSERT INTO TypeChineseLevel(Nllevel,Nltitle,Nlcustom,Nlupdated) VALUES(9,N'五年级上册',0,'2026-11-19 09:00:46')
IF NOT EXISTS(select 1 from TypeChineseLevel where Nllevel=10) INSERT INTO TypeChineseLevel(Nllevel,Nltitle,Nlcustom,Nlupdated) VALUES(10,N'五年级下册',0,'2026-11-19 09:00:46')
IF NOT EXISTS(select 1 from TypeChineseLevel where Nllevel=11) INSERT INTO TypeChineseLevel(Nllevel,Nltitle,Nlcustom,Nlupdated) VALUES(11,N'六年级上册',0,'2026-11-19 09:19:57')
IF NOT EXISTS(select 1 from TypeChineseLevel where Nllevel=12) INSERT INTO TypeChineseLevel(Nllevel,Nltitle,Nlcustom,Nlupdated) VALUES(12,N'六年级下册',0,'2026-11-19 09:19:57')
IF NOT EXISTS(select 1 from TypeChineseLevel where Nllevel=13) INSERT INTO TypeChineseLevel(Nllevel,Nltitle,Nlcustom,Nlupdated) VALUES(13,N'拓展词语',0,'2026-11-19 00:38:13')

-- ---------- TypeGradeLevel（0 行） ----------

-- ---------- Typer（312 行） ----------
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=1) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'小蝌蚪找妈妈',N'池塘里有一群小蝌蚪，大大的脑袋，黑灰色的身子，甩着长长的尾巴，快活地游来游去。
小蝌蚪游哇游，过了几天，尾巴变短了。他们游到荷花旁边，看见荷叶上蹲着一只大青蛙，披着碧绿的衣裳，露着雪白的肚皮，鼓着一对大眼睛。
不知什么时候，小青蛙的尾巴已经不见了。他们跟着妈妈，天天去捉害虫。',3,1,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=2) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'我是什么',N'我会变。太阳一晒，我就变成汽。升到天空，我又变成无数极小极小的点儿，连成一片，在空中飘浮。有时候我穿着白衣服，有时候我穿着黑衣服，早晨和傍晚我又把红袍披在身上。人们叫我“云”。
平常我在池子里睡觉，在小溪里散步，在江河里奔跑，在海洋里跳舞、唱歌、开大会。',3,2,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=3) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'植物妈妈有办法',N'孩子如果已经长大，就得告别妈妈，四海为家。牛马有脚，鸟有翅膀，植物旅行又用什么办法？
蒲公英妈妈准备了降落伞，把它送给自己的娃娃。只要有风轻轻吹过，孩子们就乘着风纷纷出发。
苍耳妈妈有个好办法，她给孩子穿上带刺的铠甲。只要挂住动物的皮毛，孩子们就能去田野、山洼。
豌豆妈妈更有办法，她让豆荚晒在太阳底下。啪的一声，豆荚炸开，孩子们就蹦着跳着离开妈妈。',3,3,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=4) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地一·日积月累（梅花）',N'《梅花》 [宋] 王安石
墙角数枝梅，凌寒独自开。
遥知不是雪，为有暗香来。',3,4,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=5) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'场景歌',N'一只海鸥，一片沙滩。一艘军舰，一条帆船。
一方鱼塘，一块稻田。一行垂柳，一座花园。
一道小溪，一孔石桥。一丛翠竹，一群飞鸟。
一面队旗，一把铜号。一群“红领巾”，一片欢笑。',3,5,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=6) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'树之歌',N'杨树高，榕树壮，梧桐树叶像手掌。枫树秋天叶儿红，松柏四季披绿装。
木棉喜暖在南方，桦树耐寒守北疆。银杏水杉活化石，金桂开花满院香。',3,6,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=7) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'拍手歌',N'你拍一，我拍一，动物世界很新奇。你拍二，我拍二，孔雀锦鸡是伙伴。
你拍三，我拍三，雄鹰飞翔云彩间。你拍四，我拍四，天空雁群会写字。
你拍五，我拍五，丛林深处有猛虎。你拍六，我拍六，黄鹂百灵唱不休。
你拍七，我拍七，竹林熊猫在嬉戏。你拍八，我拍八，大小动物都有家。
你拍九，我拍九，人和动物是朋友。你拍十，我拍十，保护动物是大事。',3,7,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=8) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'田家四季歌',N'春季里，春风吹，花开草长蝴蝶飞。麦苗儿多嫩，桑叶儿正肥。
夏季里，农事忙，采了蚕桑又插秧。早起勤耕作，归来戴月光。
秋季里，稻上场，谷像黄金粒粒香。身体虽辛苦，心里喜洋洋。
冬季里，雪初晴，新制棉衣暖又轻。一年农事了，大家笑盈盈。',3,8,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=9) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地二·日积月累（数九歌）',N'一九二九不出手，三九四九冰上走，五九六九，沿河看柳，七九河开，八九雁来，九九加一九，耕牛遍地走。',3,9,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=10) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'曹冲称象',N'曹操的儿子曹冲才七岁，他站出来，说：“我有个办法。把大象赶到一艘大船上，看船身下沉多少，就沿着水面，在船舷上画一条线。再把大象赶上岸，往船上装石头，装到船下沉到画线的地方为止。然后称一称船上的石头。石头有多重，大象就有多重。”
曹操微笑着点一点头。他叫人照曹冲说的办法去做，果然称出了大象的重量。',3,10,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=11) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'玲玲的画',N'玲玲想了想，拿起笔，在弄脏的地方画了一只小花狗。小花狗眯着眼睛，懒洋洋地趴在楼梯上，整张画看上去更好了。玲玲满意地笑了。
爸爸看了，高兴地说：“看到了吧，孩子。好多事情并不像我们想象的那么糟。只要肯动脑筋，坏事有时也能变成好事。”',3,11,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=12) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'一封信',N'露西边说边写：“亲爱的爸爸，我们过得挺好。太阳闪闪发光。阳光下，我们的希比希又蹦又跳。请爸爸告诉我们，螺丝刀放在哪儿了。这样，我们就能自己修台灯了。”
妈妈说：“请爸爸别忘了我们。”露西笑了，她记下妈妈的话，接着写道：“还有，爸爸，我们天天想你。”
在信的结尾，露西画了一大束鲜花。',3,12,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=13) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'妈妈睡了',N'睡梦中的妈妈真美丽。明亮的眼睛闭上了，紧紧地闭着；弯弯的眉毛，也在睡觉，睡在妈妈红润的脸上。
睡梦中的妈妈好累。妈妈的呼吸那么沉。她乌黑的头发粘在微微渗出汗珠的额头上。窗外，小鸟在唱着歌，风儿在树叶间散步，可是妈妈全听不到。',3,13,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=14) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地三·日积月累（小儿垂钓）',N'《小儿垂钓》 [唐] 胡令能
蓬头稚子学垂纶，侧坐莓苔草映身。
路人借问遥招手，怕得鱼惊不应人。',3,14,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=15) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗二首（登鹳雀楼·望庐山瀑布）',N'登鹳雀楼 [唐] 王之涣
白日依山尽，黄河入海流。欲穷千里目，更上一层楼。
望庐山瀑布 [唐] 李白
日照香炉生紫烟，遥看瀑布挂前川。飞流直下三千尺，疑是银河落九天。',3,15,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=16) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'黄山奇石',N'在一座陡峭的山峰上，有一只“猴子”。它两只胳膊抱着腿，一动不动地蹲在山头，望着翻滚的云海。这就是有趣的“猴子观海”。
“仙人指路”就更有趣了！远远望去，那巨石真像一位仙人站在高高的山峰上，伸着手臂指向前方。
每当太阳升起，有座山峰上的几块巨石，就变成了一只金光闪闪的雄鸡。它伸着脖子，对着天都峰不住地啼叫。',3,16,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=17) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'日月潭',N'日月潭很深，湖水碧绿。湖中央有个美丽的小岛，叫光华岛。小岛把湖水分成两半，北边像圆圆的太阳，叫日潭；南边像弯弯的月亮，叫月潭。
清晨，湖面上飘着薄薄的雾。天边的晨星和山上的点点灯光，隐隐约约地倒映在湖水中。
中午，太阳高照，整个日月潭的美景和周围的建筑，都清晰地展现在眼前。',3,17,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=18) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'葡萄沟',N'葡萄种在山坡的梯田上。茂密的枝叶向四面展开，就像搭起了一个个绿色的凉棚。到了秋季，葡萄一大串一大串挂在绿叶底下，有红的、白的、紫的、暗红的、淡绿的，五光十色，美丽极了。
葡萄沟真是个好地方。',3,18,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=19) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地四·日积月累',N'有山皆图画，无水不文章。
白马西风塞上，杏花烟雨江南。
清风明月本无价，近水远山皆有情。
雾锁山头山锁雾，天连水尾水连天。',3,19,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=20) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'坐井观天',N'青蛙问小鸟：“你从哪儿来呀？”
小鸟回答说：“我从天上来，飞了一百多里，口渴了，下来找点儿水喝。”
青蛙说：“朋友，别说大话了！天不过井口那么大，还用飞那么远吗？”
小鸟说：“你弄错了。天无边无际，大得很哪！”',3,20,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=21) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'寒号鸟',N'冬天说到就到，寒风呼呼地刮着。喜鹊住在温暖的窝里。寒号鸟在崖缝里冻得直打哆嗦，不停地叫着：“哆啰啰，哆啰啰，寒风冻死我，明天就做窝。”
天亮了，太阳出来了，喜鹊在枝头呼唤寒号鸟。可是，寒号鸟已经在夜里冻死了。',3,21,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=22) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'我要的是葫芦',N'一个邻居看见了，对他说：“你别光盯着葫芦了，叶子上生了蚜虫，快治一治吧！”那个人感到很奇怪，他说：“什么？叶子上的虫还用治？我要的是葫芦。”
没过几天，叶子上的蚜虫更多了。小葫芦慢慢地变黄了，一个一个都落了。',3,22,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=23) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地五·日积月累',N'少年不知勤学苦，老来方知读书迟。
一日读书一日功，一日不读十日空。
书山有路勤为径，学海无涯苦作舟。',3,23,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=24) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'大禹治水',N'禹吸取了鲧治水失败的教训，采取疏导的办法治水。他和千千万万的人一起，疏通了很多河道，让洪水通过河道，最后流到大海里去。
洪水终于退了，毒蛇猛兽被驱赶走了，人们把家搬了回来。大家在被水淹过的土地上耕种，农业生产渐渐恢复了，百姓重新过上了安居乐业的生活。',3,24,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=25) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'朱德的扁担',N'朱德同志也跟战士们一块儿去挑粮。他穿着草鞋，戴着斗笠，挑起粮食，跟大家一块儿爬山。白天挑粮爬山，晚上还常常整夜整夜地研究怎样跟敌人打仗。
大家看了心疼，就把他那根扁担藏了起来。不料，朱德同志又找来一根扁担，写上“朱德的扁担”五个字。',3,25,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=26) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'难忘的泼水节',N'开始泼水了。周总理一手端着盛满清水的银碗，一手拿着柏树枝蘸了水，向人们泼洒，为人们祝福。傣族人民一边欢呼，一边向周总理泼水，祝福他健康长寿。
清清的水，泼呀，洒呀！周总理和傣族人民笑哇，跳哇，是那么开心。',3,26,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=27) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地六·日积月累',N'有志者事竟成。——《后汉书》
志当存高远。——诸葛亮
穷且益坚，不坠青云之志。——王勃',3,27,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=28) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗二首（夜宿山寺·敕勒歌）',N'夜宿山寺 [唐] 李白
危楼高百尺，手可摘星辰。不敢高声语，恐惊天上人。
敕勒歌 北朝民歌
敕勒川，阴山下。天似穹庐，笼盖四野。天苍苍，野茫茫，风吹草低见牛羊。',3,28,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=29) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'雾在哪里',N'“我要把大海藏起来。”于是，他把大海藏了起来。无论是海水、船只，还是蓝色的远方，都看不见了。
“我要把自己藏起来。”
不久，大海连同船只和远方，天空连同太阳，海岸连同城市，街道连同房屋和桥梁，都露出来了。路上走着行人。小黑猫也出现了，它摇着黑尾巴，悠闲地散步。
雾呢？消失了，不知到哪里去了。',3,29,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=30) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地七·日积月累（江雪）',N'《江雪》 [唐] 柳宗元
千山鸟飞绝，万径人踪灭。
孤舟蓑笠翁，独钓寒江雪。',3,30,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=31) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'狐假虎威',N'狐狸眼珠子骨碌碌一转，扯着嗓子问老虎：“你敢吃我？”
“老天爷派我来管你们百兽，你吃了我，就是违抗了老天爷的命令。我看你有多大的胆子！”
森林里的野猪啦，小鹿啦，兔子啦，看见狐狸大摇大摆地走过来，跟往常很不一样，都很纳闷。再往狐狸身后一看，呀，一只大老虎！大大小小的野兽吓得撒腿就跑。
老虎信以为真。其实他受骗了。',3,31,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=32) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'纸船和风筝',N'纸船和风筝让他们俩成了好朋友。
可是有一天，他们俩为了一点小事吵了一架。山顶上再也看不到飘荡的风筝，小溪里再也看不到漂流的纸船了。
过了几天，松鼠再也受不了啦。他在一只折好的纸船上写了一句话：“如果你愿意和好，就放一只风筝吧！”
傍晚，松鼠看见一只美丽的风筝朝他飞来，高兴得哭了。',3,32,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=3 and Tlesson=33) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地八·日积月累',N'己所不欲，勿施于人。——《论语》
与朋友交，言而有信。——《论语》
不以规矩，不能成方圆。——《孟子》',3,33,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=1) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗二首（村居·咏柳）',N'村居 [清] 高鼎
草长莺飞二月天，拂堤杨柳醉春烟。儿童散学归来早，忙趁东风放纸鸢。
咏柳 [唐] 贺知章
碧玉妆成一树高，万条垂下绿丝绦。不知细叶谁裁出，二月春风似剪刀。',4,1,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=2) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'找春天',N'春天像个害羞的小姑娘，遮遮掩掩，躲躲藏藏。我们仔细地找哇，找哇。
小草从地下探出头来，那是春天的眉毛吧？
早开的野花一朵两朵，那是春天的眼睛吧？
树木吐出点点嫩芽，那是春天的音符吧？
解冻的小溪叮叮咚咚，那是春天的琴声吧？
春天来了！我们看到了她，我们听到了她，我们闻到了她，我们触到了她。',4,2,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=3) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'开满鲜花的小路',N'春天来了，鼹鼠先生要去松鼠太太家做客。啊，通往松鼠太太家的路，成了一条开满鲜花的小路。
鼹鼠先生来到松鼠太太门前。松鼠太太走出门，看见门前的小路上花朵簇簇，小松鼠、小刺猬和小狐狸在那里快活地蹦啊跳啊。
松鼠太太对鼹鼠先生说：“我知道了，去年长颈鹿大叔寄给你的是花籽。这是多么美好的礼物啊！”',4,3,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=4) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'邓小平爷爷植树',N'这一天，碧空如洗，万里无云。在北京天坛公园植树的人群里，83岁高龄的邓小平爷爷格外引人注目。只见他手握铁锹，兴致勃勃地挖着树坑，额头已经满是汗珠，仍不肯休息。
一棵绿油油的小柏树栽好了，就像战士一样笔直地站在那里。邓爷爷的脸上露出了满意的笑容。',4,4,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=5) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地一·日积月累（赋得古原草送别）',N'《赋得古原草送别》（节选） [唐] 白居易
离离原上草，一岁一枯荣。
野火烧不尽，春风吹又生。',4,5,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=6) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'雷锋叔叔，你在哪里',N'沿着长长的小溪，寻找雷锋的足迹。雷锋叔叔，你在哪里，你在哪里？
小溪说：昨天，他曾路过这里，抱着迷路的孩子，冒着蒙蒙的细雨。瞧，那泥泞路上的脚窝，就是他留下的足迹。
乘着温暖的春风，我们四处寻觅。啊，终于找到了——哪里需要献出爱心，雷锋叔叔就出现在哪里。',4,6,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=7) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'千人糕',N'爸爸拿起面前的糕，说：“你看，一块平平常常的糕，经过很多很多人的劳动，才能摆在我们面前。”
孩子听了爸爸的话，仔细想了想，说：“爸爸，这糕的确应该叫‘千人糕’啊！”',4,7,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=8) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'一匹出色的马',N'当我们往回走的时候，妹妹求妈妈抱她：“我很累了，走不动了，抱抱我。”
爸爸不作声，他松开我的手，从路旁一株柳树下，拾起一根又长又细的枝条，把它递给了妹妹，说：“这是一匹出色的马，你走不动了，就骑着它回家吧。”
妹妹高兴地跨上“马”，蹦蹦跳跳地奔向前去。',4,8,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=9) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地二·日积月累',N'予人玫瑰，手有余香。
平时肯帮人，急时有人帮。
与其锦上添花，不如雪中送炭。',4,9,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=10) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'神州谣',N'我神州，称中华，山川美，可入画。黄河奔，长江涌，长城长，珠峰耸。
台湾岛，隔海峡，与大陆，是一家。各民族，情谊浓，齐奋发，共繁荣。',4,10,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=11) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'传统节日',N'春节到，人欢笑，贴窗花，放鞭炮。元宵节，看花灯，大街小巷人如潮。
清明节，雨纷纷，先人墓前去祭扫。过端午，赛龙舟，粽子艾香满堂飘。
七月七，来乞巧，牛郎织女会鹊桥。过中秋，吃月饼，十五圆月当空照。
重阳节，要敬老，踏秋赏菊去登高。转眼又是新春到，全家团圆真热闹。',4,11,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=12) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'“贝”的故事',N'古时候，人们觉得贝壳很漂亮，很珍贵，喜欢把它们当作饰品戴在身上。而且贝壳可以随身携带，不容易损坏，于是古人还把贝壳当作钱币。所以，用“贝”作偏旁的字大多与钱财有关，比如，“赚、赔、购、贫、货”。',4,12,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=13) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'中国美食',N'凉拌菠菜　香煎豆腐　红烧茄子　烤鸭
水煮鱼　葱爆羊肉　小鸡炖蘑菇
蒸饺　炸酱面　小米粥　蛋炒饭',4,13,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=14) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地三·日积月累（十二生肖）',N'子鼠　丑牛　寅虎　卯兔　辰龙　巳蛇
午马　未羊　申猴　酉鸡　戌狗　亥猪',4,14,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=15) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'彩色的梦',N'脚尖滑过的地方，大块的草坪，绿了；大朵的野花，红了；大片的天空，蓝了，蓝——得——透——明！
在葱郁的森林里，雪松们拉着手，请小鸟留下歌声。小屋的烟囱上，结一个苹果般的太阳，又大——又红！
我的彩色铅笔，是大森林的精灵。我的彩色梦境，有水果香，有季节风，还有紫葡萄的叮咛，在溪水里流动……',4,15,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=16) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'枫树上的喜鹊',N'从那天起，我一有空，便来到渡口边，站在枫树下看望我的喜鹊弟弟。喜鹊弟弟长得真快，好极了。我看见喜鹊阿姨站在窝边，一会儿教喜鹊弟弟唱歌，一会儿教他们做游戏，一会儿教他们学自己发明的拼音字母……
“鹊！鹊！鹊！”喜鹊阿姨教道。我知道，这便是a、o、e。
喜鹊弟弟也跟着学：“鹊，鹊，鹊……”',4,16,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=17) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'沙滩上的童话',N'我说：“挖地道，从地下装上火药，把城堡炸平。”
我的办法得到了大家的赞赏。于是我们趴在沙滩上，从四面八方挖着地道。挖呀，挖呀，我们终于挖到了城堡下面，然后用手往上一抬，就把城堡给轰塌了。
我们欢呼着胜利，欢呼着炸死了魔王，欢呼着救出了公主。',4,17,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=18) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'我是一只小虫子',N'早上醒来，我在摇摇晃晃的草叶上伸懒腰，用一颗露珠把脸洗干净，把细长的触须擦得亮亮的。如果能小心地跳到狗的身上，我们就可以到很远的地方去旅行。这可是免费的特快列车呀！
我喜欢当一只小虫子。当我很快乐的时候，会使劲叫哇叫，所以，如果你在夜晚听见草地里的歌声——你就一定能找到我！',4,18,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=19) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地四·日积月累',N'失信不立。——《左传》
诚信者，天下之结也。——《管子》
小信成则大信立。——《韩非子》',4,19,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=20) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'寓言二则（亡羊补牢·揠苗助长）',N'他很后悔，不该不接受街坊的劝告，心想，现在修还不晚。他赶紧堵上那个窟窿，把羊圈修得结结实实的。从此，他的羊再也没丢过。
古时候有个人，他巴望自己田里的禾苗长得快些，就把禾苗一棵一棵往高里拔。他的儿子不明白是怎么回事，第二天跑到田里一看，禾苗都枯死了。',4,20,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=21) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'画杨桃',N'老师让这几个同学回到自己的座位上，然后和颜悦色地说：“大家发现了吗？看的角度不同，杨桃的样子也就不一样。当我们看见别人把杨桃画成五角星的时候，不要忙着发笑，要看看人家是从什么角度看的。”
老师的教诲让我终生难忘。',4,21,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=22) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'小马过河',N'妈妈亲切地对小马说：“孩子，光听别人说，自己不动脑筋，不去试试，是不行的。河水是深是浅，你去试一试就知道了。”
小马跑到河边，刚刚抬起前蹄，松鼠又大叫起来：“怎么？你不要命啦！”小马说：“让我试试吧！”他下了河，小心地蹚到了对岸。原来河水既不像老牛说的那样浅，也不像松鼠说的那样深。',4,22,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=23) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地五·日积月累（弟子规）',N'冠必正，纽必结，袜与履，俱紧切。
置冠服，有定位，勿乱顿，致污秽。
唯德学，唯才艺，不如人，当自砺。
若衣服，若饮食，不如人，勿生戚。——《弟子规》',4,23,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=24) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗二首（晓出净慈寺送林子方·绝句）',N'晓出净慈寺送林子方 [宋] 杨万里
毕竟西湖六月中，风光不与四时同。接天莲叶无穷碧，映日荷花别样红。
绝句 [唐] 杜甫
两个黄鹂鸣翠柳，一行白鹭上青天。窗含西岭千秋雪，门泊东吴万里船。',4,24,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=25) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'雷雨',N'满天的乌云，黑沉沉地压下来。树上的叶子一动不动，蝉一声也不出。
忽然一阵大风，吹得树枝乱摆。一只蜘蛛从网上垂下来，逃走了。
闪电越来越亮，雷声越来越响。哗，哗，哗，雨下起来了。
雨越下越大。往窗外望去，树哇，房子啊，都看不清了。
渐渐地，渐渐地，雷声小了，雨声也小了。',4,25,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=26) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'要是你在野外迷了路',N'太阳是个忠实的向导，它在天空给你指点方向。中午的时候它在南边，地上的树影正指着北方。
北极星是盏指路灯，它永远高挂在北方。要是你能认出它，就不会在黑夜里乱闯。
要是碰上阴雨天，大树也会来帮忙。枝叶稠的一面是南方，枝叶稀的一面是北方。',4,26,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=27) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'太空生活趣事多',N'在宇宙飞船里，站着睡觉和躺着睡觉一样舒服。不过，要想睡上一个安稳觉，航天员必须把自己绑在睡袋里。不然，翻一个身，就会飘到别处去了。
喝水的时候，如果用普通的杯子，即使把杯子倒过来，水也不会往下流。因为在宇宙飞船里，水失去了重量。',4,27,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=28) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地六·日积月累（二十四节气歌）',N'春雨惊春清谷天，夏满芒夏暑相连。
秋处露秋寒霜降，冬雪雪冬小大寒。',4,28,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=29) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'大象的耳朵',N'每天，大象站着睡觉的时候，就用两根竹竿把耳朵撑起来。
可是，大象的耳朵眼儿里，经常有小虫子飞进去，还在里面跳舞，吵得他又头痛，又心烦。
最后，大象还是把他的耳朵放了下来。这样，虫子飞不进去了。有虫子来的话，大象只要把他的大耳朵一扇，就能把他们赶跑。
大象说：“我还是让耳朵耷拉着吧。人家是人家，我是我。”',4,29,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=30) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'蜘蛛开店',N'顾客来了，只见身子不见头。蜘蛛向上一看，原来是一只长颈鹿，他的脖子和大树一样高，脑袋从树叶间露出来，正对着蜘蛛笑呢。
蜘蛛织啊织，足足忙了一个星期，才织完那条长长的围巾。
第二天，蜘蛛的招牌又换了，上面写着：“袜子编织店，每位顾客只需付一元钱。”
可是，蜘蛛看到顾客后，却吓得匆忙跑回网上。原来那位顾客竟是一条四十二只脚的蜈蚣！',4,30,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=31) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'青蛙卖泥塘',N'“卖泥塘喽，卖泥塘！”有一天，青蛙又站在牌子旁边吆喝起来，“多好的地方！有树，有花，有草，有水塘。你可以看蝴蝶在花丛中飞舞，听小鸟在树上唱歌。你可以在水里尽情游泳，躺在草地上晒太阳。这儿还有道路通到城里……”
青蛙说到这里，突然愣住了，他想：这么好的地方，自己住挺好的，为什么要卖掉呢？',4,31,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=32) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'小毛虫',N'时辰到了，它清醒了过来，再也不是以前那条笨手笨脚的小毛虫。它灵巧地从茧子里挣脱出来，惊奇地发现自己身上生出了一对轻盈的翅膀，上面布满色彩斑斓的花纹。它愉快地舞动了一下双翅，如绒毛一般，从叶子上飘然而起。它飞啊飞，渐渐地消失在蓝色的雾霭之中。',4,32,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=33) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地七·日积月累（舟夜书所见）',N'《舟夜书所见》 [清] 查慎行
月黑见渔灯，孤光一点萤。
微微风簇浪，散作满河星。',4,33,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=34) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'祖先的摇篮',N'爷爷说：那原始森林是我们祖先的摇篮。真有意思，这是多大的摇篮啊！那浓绿的树荫一望无边，遮住了蓝天。
我想——我们的祖先，可曾在这些大树上摘野果，掏鹊蛋？可曾在那片草地上和野兔赛跑，看蘑菇打伞？
啊！苍苍茫茫的原始森林，我们祖先的摇篮！',4,34,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=35) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'当世界年纪还小的时候',N'当世界年纪还小的时候，每样东西都必须学习怎么生活。
太阳开始学发光，学着怎么上山下山。它也试过做别的事，但是都没有成功。譬如说唱歌，它粗糙的声音，把这个敏感的新世界吓坏了。
月亮不知道自己该学些什么。学发光吗？白天它觉得这主意不好，晚上它又觉得这主意不错。它一直无法决定，只好反反复复，一阵子这样，一阵子那样，所以看起来有时圆有时缺。',4,35,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=36) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'羿射九日',N'神箭手羿决心帮助人们脱离苦海。他翻过九十九座高山，蹚过九十九条大河，来到东海边。他登上一座大山，搭上神箭，拉开神弓，对准天上的一个太阳，嗖地就是一箭。那个太阳一下子爆裂开，一团团火球到处乱窜，接着，噗噗地掉在地上。
羿一口气射下了九个太阳，炎热渐渐退去。',4,36,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=4 and Tlesson=37) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地八·日积月累（江上渔者）',N'《江上渔者》 [宋] 范仲淹
江上往来人，但爱鲈鱼美。
君看一叶舟，出没风波里。',4,37,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=1) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'大青树下的小学',N'早晨，从山坡上，从坪坝里，从一条条开着绒球花和太阳花的小路上，走来了许多小学生，有汉族的，有傣族的，有景颇族的，还有阿昌族和德昂族的。大家穿戴不同，来到学校，都成了好朋友。那鲜艳的服装，把学校打扮得绚丽多彩。同学们向在校园里欢唱的小鸟打招呼，向敬爱的老师问好，向高高飘扬的国旗敬礼。',5,1,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=2) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'花的学校',N'当雷云在天上轰响，六月的阵雨落下的时候，湿润的东风走过荒野，在竹林中吹着口笛。于是，一群一群的花从无人知道的地方突然跑出来，在绿草上跳舞、狂欢。树枝在林中互相碰触着，绿叶在狂风里簌簌地响，雷云拍着大手。这时，花孩子们便穿了紫的、黄的、白的衣裳，冲了出来。',5,2,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=3) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'不懂就要问',N'孙中山小时候在私塾读书。那时候上课，先生念，学生跟着念，咿咿呀呀，像唱歌一样。学生读熟了，先生就让他们一个一个地背诵。至于书里的意思，先生从来不讲。后来，有个同学问孙中山：“你向先生提出问题，不怕挨打吗？”孙中山笑了笑，说：“学问学问，不懂就要问。为了弄清楚道理，就是挨打也值得。”',5,3,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=4) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'山行　[唐]杜牧
远上寒山石径斜，白云生处有人家。
停车坐爱枫林晚，霜叶红于二月花。

赠刘景文　[宋]苏轼
荷尽已无擎雨盖，菊残犹有傲霜枝。
一年好景君须记，最是橙黄橘绿时。

夜书所见　[宋]叶绍翁
萧萧梧叶送寒声，江上秋风动客情。
知有儿童挑促织，夜深篱落一灯明。',5,4,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=5) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'铺满金色巴掌的水泥道',N'一夜秋风，一夜秋雨。我背着书包去上学时，天开始放晴了。啊！多么明朗的天空。道路两旁的法国梧桐树，掉下了一片片金黄金黄的叶子。这一片片闪着雨珠的叶子，一掉下来，便紧紧地粘在湿漉漉的水泥道上了。每一片法国梧桐树的落叶，都像一个金色的小巴掌，熨帖地、平展地粘在水泥道上。',5,5,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=6) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'秋天的雨',N'秋天的雨，是一把钥匙。它带着清凉和温柔，轻轻地，轻轻地，趁你没留意，把秋天的大门打开了。秋天的雨，有一盒五彩缤纷的颜料。你看，它把黄色给了银杏树，黄黄的叶子像一把把小扇子，扇哪扇哪，扇走了夏天的炎热。它把红色给了枫树，红红的枫叶像一枚枚邮票，飘哇飘哇，邮来了秋天的凉爽。',5,6,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=7) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'听听，秋的声音',N'听听，秋的声音，大树抖抖手臂，“唰唰”，是黄叶道别的话音。
听听，秋的声音，蟋蟀振动翅膀，“㘗㘗”，是和阳台告别的歌韵。
一排排大雁追上白云，撒下一阵暖暖的叮咛；一阵阵秋风掠过田野，送来一片丰收的歌吟。
听听，秋的声音，从远方匆匆地来，向远方匆匆地去。',5,7,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=8) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'总也倒不了的老屋',N'老屋已经活了一百多岁了。它的窗户变成了黑窟窿，门板也破了洞。它很久很久没人住了。“好了，我到了倒下的时候了！”它自言自语着，准备往旁边倒去。“等等，老屋！”一个小小的声音在它门前响起，“再过一个晚上，行吗？今天晚上有暴风雨，我找不到一个安心睡觉的地方。”',5,8,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=10) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'小狗学叫',N'从前，有一条不会叫的狗。它不会像狗一样叫，不会像猫一样叫，也不会像牛那样哞哞叫，更不会像马那样嘶鸣。它是一只孤零零的小狗，不知道怎么到了一个没有狗的国家。后来，一只杜鹃对小鸡说：“你跟我学。”小狗又跟着杜鹃学叫：“咕咕咕……”学了一段时间，也学得很像了。',5,10,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=11) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'宝葫芦的秘密',N'我来给你们讲个故事。可是我得先介绍介绍我自己：我姓王，叫王葆。我要讲的，正是我自己的一件事情，是我和宝葫芦的故事。至于宝葫芦的故事，我从小就知道了。那是我奶奶讲给我听的。奶奶每逢要求我干什么，就得给我讲个故事。这是我们的规矩。',5,11,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=12) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'在牛肚子里旅行',N'青头又跳到牛身上，隔着肚皮和红头说话：“红头！不要怕，你会出来的。我听说牛肚子里一共有四个胃，前三个胃是贮藏食物的，只有第四个胃才是管消化的！”“当然有用。等一会儿牛休息的时候，它要把刚才吞进去的草重新送回嘴里，然后细嚼慢咽……你是勇敢的蟋蟀，你一定能出来的。”',5,12,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=13) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'一块奶酪',N'蚂蚁队长集合好队伍，向大家宣布：“今天搬运粮食，只许出力，不许偷嘴。谁偷了嘴，就要受到处罚。”一只小蚂蚁在队列里嘀咕：“要是偷嘴的是您呢？”蚂蚁队长说：“照样要受处罚。”大家一听，都来劲了，争先恐后赶到运粮地点，抢着抬大的，搬重的，谁也不愿偷懒。',5,13,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=14) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'搭船的鸟',N'后来雨停了。我看见一只彩色的小鸟站在船头，多么美丽啊！它的羽毛是翠绿的，翅膀带着一些蓝色，比鹦鹉还漂亮。它还有一张红色的长嘴。我正想着，它一下子冲进水里，不见了。可是，没一会儿，它飞起来了，红色的长嘴衔着一条小鱼。它站在船头，一口把小鱼吞了下去。',5,14,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=15) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'金色的草地',N'有一天，我起得很早去钓鱼，发现草地并不是金色的，而是绿色的。中午回家的时候，我看见草地是金色的。傍晚的时候，草地又变绿了。这是为什么呢？我来到草地上，仔细观察，发现蒲公英的花瓣是合拢的。原来，蒲公英的花就像我们的手掌，可以张开、合上。',5,15,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=16) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'富饶的西沙群岛',N'西沙群岛一带海水五光十色，瑰丽无比：有深蓝的，淡青的，浅绿的，杏黄的。一块块，一条条，相互交错着。因为海底高低不平，有山崖，有峡谷，海水有深有浅，从海面看，色彩就不同了。鱼成群结队地在珊瑚丛中穿来穿去，好看极了。正像人们说的那样，西沙群岛的海里一半是水，一半是鱼。',5,16,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=17) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'海滨小城',N'我的家乡在广东，是一座海滨小城。人们走到街道尽头，就可以看见浩瀚的大海。天是蓝的，海也是蓝的。海天交界的水平线上，有棕色的机帆船和银白色的军舰来来往往。天空飞翔着白色的、灰色的海鸥，还飘着跟海鸥一样颜色的云朵。这座海滨小城真是又美丽又整洁。',5,17,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=18) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'美丽的小兴安岭',N'夏天，树木长得葱葱茏茏，密密层层的枝叶把森林封得严严实实的，挡住了人们的视线，遮住了蓝蓝的天空。早晨，雾从山谷里升起来，整个森林浸在乳白色的浓雾里。太阳出来了，千万缕像利剑一样的金光，穿过树梢，照射在工人宿舍门前的草地上。',5,18,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=19) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'香港，璀璨的明珠',N'香港位于祖国漫长海岸线的南端，它面积不大，却是亚太地区的航运中心、贸易中心和金融中心，还是购物、美食和旅游的好去处。每当夜幕降临，香港就变成了灯的海洋，光的世界。港湾里闪耀的灯光，像五颜六色的焰火，洒落人间。香港，真是一颗无比璀璨的“东方之珠”。',5,19,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=20) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'望天门山　[唐]李白
天门中断楚江开，碧水东流至此回。
两岸青山相对出，孤帆一片日边来。

饮湖上初晴后雨　[宋]苏轼
水光潋滟晴方好，山色空蒙雨亦奇。
欲把西湖比西子，淡妆浓抹总相宜。

望洞庭　[唐]刘禹锡
湖光秋月两相和，潭面无风镜未磨。
遥望洞庭山水翠，白银盘里一青螺。',5,20,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=21) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'大自然的声音',N'风，是大自然的音乐家。他会在森林里演奏他的手风琴。当他翻动树叶，树叶便像歌手一样，唱出各种不同的歌曲。当微风拂过，那声音轻轻柔柔的，好像呢喃细语，让人感受到大自然的温柔；当狂风吹起，整座森林都激动起来，合奏出一首雄伟的乐曲，那声音充满力量，令人感受到大自然的威力。',5,21,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=22) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'读不完的大书',N'我五六岁时，就喜欢到大自然中去寻找好玩的东西。高远的天空，广阔的大地，空中的浮云飞鸟，水里的虾蟹游鱼，地上的走兽昆虫、花草树木……世界万物，不仅好玩，还让人沉思和遐想。大自然是一本看不完的大画册，是一部永远读不完的大书，里面有无穷的奥秘，有无尽的乐趣。',5,22,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=23) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'父亲、树林和鸟',N'父亲一生最喜欢树林和歌唱的鸟。父亲突然站定，朝幽深的雾蒙蒙的树林，上上下下地望了又望，用鼻子闻了又闻。“林子里有不少鸟。”父亲喃喃着。并没有看见一只鸟飞，并没有听到一声鸟叫。父亲指着一棵树的一根树枝对我说：“看那里，没有风，叶子为什么在动？”',5,23,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=24) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'司马光',N'群儿戏于庭，一儿登瓮，足跌没水中。众皆弃去，光持石击瓮破之，水迸，儿得活。',5,24,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=25) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'灰雀',N'列宁在郊外养病。他每天到公园散步。公园里有一棵高大的白桦树，树上有三只灰雀：两只胸脯是粉红的，一只胸脯是深红的。它们在树枝间来回跳动，婉转地歌唱，非常惹人喜爱。列宁每次走到白桦树下，都要停下来，仰望这三只欢快的灰雀，还经常给它们带来面包渣和谷粒。',5,25,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=26) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'手术台就是阵地',N'突然，几发炮弹落在小庙前的空地上。硝烟滚滚，弹片纷飞，小庙被烟雾淹没了。白求恩仍然镇定地站在手术台旁。他接过助手递过来的镊子，敏捷地从伤员的腹腔里取出一块弹片，丢在盘子里。齐会战斗进行了三天三夜，胜利结束了。白求恩大夫在手术台旁，连续工作了六十九个小时。',5,26,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=27) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'一个粗瓷大碗',N'赵一曼看着这个碗，对通讯员说：“从哪里拿来的，请你还到哪里去！”开饭了。通讯员用这个大碗，给赵一曼盛了满满一碗高粱米饭。赵一曼端着碗轻轻走进炊事棚，趁人不注意的时候，把碗里的饭倒进锅里，又从另一口锅里盛了半碗野菜粥。炊事员老李在旁边看得清楚，他没吭声，眼里却含着泪花。',5,27,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=101) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地一·日积月累（所见）',N'所见　[清]袁枚
牧童骑黄牛，歌声振林樾。
意欲捕鸣蝉，忽然闭口立。',5,101,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=102) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地二·日积月累（秋天的词语）',N'秋高气爽　天高云淡　秋风习习
一叶知秋　金桂飘香　层林尽染
五谷丰登　果实累累　春华秋实',5,102,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=103) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地三·日积月累（讲道理）',N'灯不拨不亮，理不辩不明。
有理走遍天下，无理寸步难行。
一时强弱在于力，万古胜负在于理。',5,103,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=104) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地四·日积月累（仁爱）',N'爱人若爱其身。——《墨子》
不迁怒，不贰过。——《论语》
仁者爱人，有礼者敬人。——《孟子》
与人善言，暖于布帛；伤人以言，深于矛戟。——《荀子》',5,104,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=105) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地六·日积月累（团结）',N'人心齐，泰山移。
二人同心，其利断金。
三个臭皮匠，顶个诸葛亮。
一个篱笆三个桩，一个好汉三个帮。',5,105,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=106) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地七·日积月累（早发白帝城）',N'早发白帝城　[唐]李白
朝辞白帝彩云间，千里江陵一日还。
两岸猿声啼不住，轻舟已过万重山。',5,106,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=5 and Tlesson=107) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地八·日积月累（采莲曲）',N'采莲曲　[唐]王昌龄
荷叶罗裙一色裁，芙蓉向脸两边开。
乱入池中看不见，闻歌始觉有人来。',5,107,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=1) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'绝句　[唐]杜甫
迟日江山丽，春风花草香。
泥融飞燕子，沙暖睡鸳鸯。

惠崇春江晚景　[宋]苏轼
竹外桃花三两枝，春江水暖鸭先知。
蒌蒿满地芦芽短，正是河豚欲上时。

三衢道中　[宋]曾几
梅子黄时日日晴，小溪泛尽却山行。
绿阴不减来时路，添得黄鹂四五声。',6,1,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=2) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'燕子',N'一身乌黑的羽毛，一对轻快有力的翅膀，加上剪刀似的尾巴，凑成了那样可爱的活泼的小燕子。二三月的春日里，轻风微微地吹拂着，如毛的细雨由天上洒落着，千条万条的柔柳，红的白的黄的花，青的草，绿的叶，都像赶集似的聚拢来，形成了烂漫无比的春天。',6,2,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=3) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'荷花',N'荷花已经开了不少了。荷叶挨挨挤挤的，像一个个碧绿的大圆盘。白荷花在这些大圆盘之间冒出来。有的才展开两三片花瓣儿。有的花瓣儿全展开了，露出嫩黄色的小莲蓬。有的还是花骨朵儿，看起来饱胀得马上要破裂似的。这么多的白荷花，一朵有一朵的姿势。',6,3,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=4) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'昆虫备忘录',N'瓢虫款款地落下来了，折好它的黑绸衬裙——膜翅，顺顺溜溜；收拢硬翅，严丝合缝。北京人把瓢虫叫作“花大姐”，好名字！瓢虫，朱红的、瓷漆似的硬翅，上有小圆点，特别漂亮。圆点是有定数的，不能瞎点。小圆点，叫作“星”，有七星瓢虫、十四星瓢虫……星点不同。',6,4,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=5) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'守株待兔',N'宋人有耕者。田中有株。兔走触株，折颈而死。因释其耒而守株，冀复得兔。兔不可复得，而身为宋国笑。',6,5,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=7) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'鹿角和鹿腿',N'鹿不敢犹豫，撒开长腿就跑。有力的长腿在灌木丛中蹦来跳去，不一会儿，就把凶猛的狮子远远地甩在了后面。就在狮子灰心丧气不想再追的时候，鹿的角却被树枝挂住了。鹿用尽全身力气，使劲一扯，才把两只角从树枝中挣脱出来，然后又拼命向前奔去。',6,7,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=8) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'池子与河流',N'“啊，你在推究哲理？”河流回答道，“水要流动才能保持清洁，这个自然规律，难道你已经忘掉？我是一条伟大的河流，那是因为我遵循着这条规律，不顾自身的安逸。我用源源不断的清洁的水，年年给人们带来利益。”河流的话果然应验。河流至今长流不断，而可怜的池子却一年年淤塞。',6,8,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=9) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'海底世界',N'海面上波涛澎湃的时候，海底依然很宁静。最大的风浪，也只能影响到海面以下几十米深。阳光很难射进深海，水越深光线越暗，五百米以下就全黑了。在这一片黑暗的深海里，却有许多光点像闪烁的星星，那是有发光器官的深水鱼在游动。',6,9,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=11) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'小虾',N'缸里的小虾十分有趣。它们有的独自荡来荡去，有的互相追逐，有的紧贴住缸壁。要是你用小竹枝去动动那些正在休息的小虾，它们会立即向别的安静的角落蹦去，一路上像生了气似的，不停地舞动着前面那双细长的脚，脚末端那副钳子一张一张的，胡须也一翘一翘地摆动着。',6,11,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=12) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'元日　[宋]王安石
爆竹声中一岁除，春风送暖入屠苏。
千门万户曈曈日，总把新桃换旧符。

清明　[唐]杜牧
清明时节雨纷纷，路上行人欲断魂。
借问酒家何处有？牧童遥指杏花村。

九月九日忆山东兄弟　[唐]王维
独在异乡为异客，每逢佳节倍思亲。
遥知兄弟登高处，遍插茱萸少一人。',6,12,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=13) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'纸的发明',N'大约在一千九百年前的东汉时代，有个叫蔡伦的人，吸收了人们长期积累的经验，改进了造纸术。他把树皮、麻头、破布、旧渔网等原料剪碎或切断，浸在水里捣烂成浆；再把浆捞出来晒干，就成了一种既轻便又好用的纸。用这种方法造的纸，原料容易得到，可以大量制造，价格又便宜。',6,13,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=14) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'赵州桥',N'赵州桥非常雄伟。桥长五十多米，有九米多宽，中间行车马，两旁走人。这么长的桥，全部用石头砌成，下面没有桥墩，只有一个拱形的大桥洞，横跨在三十七米多宽的河面上。这种设计，在建桥史上是一个创举，既减轻了流水对桥身的冲击力，又减轻了桥身的重量，节省了石料。',6,14,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=15) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'一幅名扬中外的画',N'画上的街市可热闹了。街上有挂着各种招牌的店铺、作坊、酒楼、茶馆……走在街上的，是来来往往、形态各异的人：有的骑着马，有的挑着担，有的赶着毛驴，有的推着独轮车，有的悠闲地在街上溜达。画面上的这些人，有的不到一寸，有的甚至只有黄豆那么大。',6,15,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=16) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'胡萝卜先生的长胡子',N'有一天，胡萝卜先生匆匆忙忙刮了胡子，就吃着果酱面包上街去了。因为他近视，就没有发现漏刮了一根胡子。这根胡子长在下巴的右边，胡萝卜先生吃果酱面包的时候，胡子沾到了甜甜的果酱。于是，胡萝卜先生一步一步走的时候，这根胡子就在一点一点地变长。',6,16,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=17) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'我变成了一棵树',N'我真希望变成一棵树，这样就没人在你玩的时候叫你吃饭了。我心里想着，就觉得身上痒痒的，低头一看，发现许多小树枝正从我身上冒出来。呀！我真的变成了一棵树！我变的树上长满了各种形状的鸟窝：三角形的、正方形的，还有长方形的、圆形的、椭圆形的、菱形的……',6,17,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=18) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'童年的水墨画',N'垂柳把溪水当作梳妆的镜子，山溪像绿玉带一样平静。人影给溪水染绿了，钓竿上立着一只红蜻蜓。忽然扑腾一声人影碎了，草地上蹦跳着鱼儿和笑声。
像刚下水的鸭群，扇动翅膀拍水戏耍。一双双小手拨动着浪花，你拨我溅笑哈哈。',6,18,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=19) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'肥皂泡',N'这肥皂泡，吹起来很美丽，五色的浮光，在那轻清透明的球面上乱转。若是扇得好，一个大球会分裂成两三个玲珑娇软的小球，四散分飞。那一个个轻清脆丽的小球，像一串美丽的梦，是我们自己小心地轻轻吹起的，吹了起来，又轻轻地飞起，是那么圆满，那么自由，那么透明，那么美丽。',6,19,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=21) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'我不能失信',N'她刚走到门口，忽然想起，小珍今天上午要来找她学叠花篮。“爸爸，我昨天和小珍约好了，今天她来我们家，我教她叠花篮。”庆龄说。“不，妈妈。如果我忘记了这件事，明天见到她时，可以道歉；可是我并没有忘记，我不能失信啊！”',6,21,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=22) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'火烧云',N'这地方的火烧云变化极多，一会儿红彤彤的，一会儿金灿灿的，一会儿半紫半黄，一会儿半灰半百合色。葡萄灰、梨黄、茄子紫，这些颜色天空都有。一会儿，天空出现一匹马，马头向南，马尾向西。马是跪着的，像等人骑上它的背，它才站起来似的。过了两三秒钟，那匹马大起来了。',6,22,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=24) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'我们奇妙的世界',N'清晨，太阳升起，带来新的一天。开始，天空呈粉红色，慢慢地变成了蔚蓝色，太阳就像一个大火球一样升起来了。当云彩变得又黑又重时，雨点就会噼噼啪啪地降落到大地上。雨后，我们会看到地上有许多水洼，就像有趣的镜子，映射着我们的脸。',6,24,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=25) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'慢性子裁缝和急性子顾客',N'“我是个慢性子裁缝。”裁缝不紧不慢地说，“您要做棉袄，我得先给您量尺寸。可是您知道，我干活儿的速度……这么说吧，我给您做一件棉袄，需要整整一个冬天。做好后，您得在冬天穿，所以，您只能等到明年的冬天来取。”顾客急得直跺脚：“那怎么行！我三天以后就要穿上！”',6,25,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=26) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'漏',N'老虎趴在驴圈里想：“翻山越岭我什么都见过，就是没见过‘漏’，莫非‘漏’比我还厉害？”贼蹲在屋顶上想：“走南闯北我什么都听过，就是没听过‘漏’，莫非‘漏’比我还厉害？”老虎吓得浑身发抖，贼听得腿脚发软。贼心里害怕，脚下一滑，扑通从屋顶的窟窿里跌下来，正巧摔到虎背上。',6,26,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=27) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'枣核',N'枣核虽然小，但是很勤快。他每天帮着父母干活，还会上山砍柴。别看他只有枣核那么大，可力气不小，砍的柴比大人都多。有一年，村里闹旱灾，庄稼都枯死了。官府不但不救济，反而逼着老百姓交粮食。谁交不出来，就被抓去坐牢。枣核看在眼里，急在心里。',6,27,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=101) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地一·日积月累（忆江南）',N'忆江南　[唐]白居易
江南好，风景旧曾谙。
日出江花红胜火，春来江水绿如蓝。
能不忆江南？',6,101,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=102) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地二·日积月累（寓言成语）',N'邯郸学步　滥竽充数　掩耳盗铃
自相矛盾　刻舟求剑　画蛇添足
杞人忧天　井底之蛙　杯弓蛇影',6,102,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=103) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地三·日积月累（传统文化）',N'文房四宝：笔墨纸砚
雅人四好：琴棋书画
花中君子：梅兰竹菊
中医四诊：望闻问切',6,103,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=104) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地四·日积月累（滁州西涧）',N'滁州西涧　[唐]韦应物
独怜幽草涧边生，上有黄鹂深树鸣。
春潮带雨晚来急，野渡无人舟自横。',6,104,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=105) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地六·日积月累（诚信）',N'轻诺必寡信。——《老子》
失信不立。——《左传》
诚者，天之道也；思诚者，人之道也。——《孟子》
小信成则大信立。——《韩非子》',6,105,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=106) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地七·日积月累（处事）',N'兵来将挡，水来土掩。
不入虎穴，焉得虎子。
眼见为实，耳听为虚。
近朱者赤，近墨者黑。',6,106,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=6 and Tlesson=107) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地八·日积月累（大林寺桃花）',N'大林寺桃花　[唐]白居易
人间四月芳菲尽，山寺桃花始盛开。
长恨春归无觅处，不知转入此中来。',6,107,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=1) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'观潮',N'午后一点左右，从远处传来隆隆的响声，好像闷雷滚动。顿时人声鼎沸，有人告诉我们，潮来了！我们踮着脚往东望去，江面还是风平浪静，看不出有什么变化。过了一会儿，响声越来越大，只见东边水天相接的地方出现了一条白线，人群又沸腾起来。那条白线很快地向我们移来，逐渐拉长，变粗，横贯江面。浪潮越来越近，犹如千万匹白色战马齐头并进，浩浩荡荡地飞奔而来。',7,1,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=2) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'走月亮',N'秋天的夜晚，月亮升起来了，从洱海那边升起来了。是在洱海里淘洗过吗？月盘是那样明亮，月光是那样柔和，照亮了高高的点苍山，照亮了村头的大青树，也照亮了村间的大道和小路……细细的溪水，流着山草和野花的香味，流着月光。灰白色的鹅卵石，布满河床。哟，卵石间有多少可爱的小水塘啊，每个小水塘，都抱着一个月亮！',7,2,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=3) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'现代诗二首',N'秋晚的江上　刘大白
归巢的鸟儿，尽管是倦了，还驮着斜阳回去。
双翅一翻，把斜阳掉在江上；头白的芦苇，也妆成一瞬的红颜了。

花牛歌　徐志摩
花牛在草地里坐，压扁了一穗剪秋罗。
花牛在草地里眠，白云霸占了半个天。
花牛在草地里走，小尾巴甩得滴溜溜。
花牛在草地里做梦，太阳偷渡了西山的青峰。',7,3,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=4) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'繁星',N'如今在海上，每晚和繁星相对，我把它们认得很熟了。我躺在舱面上，仰望天空。深蓝色的天空里悬着无数半明半昧的星。船在动，星也在动，它们是这样低，真是摇摇欲坠呢！渐渐地我的眼睛模糊了，我好像看见无数萤火虫在我的周围飞舞。海上的夜是柔和的，是静寂的，是梦幻的。在星的怀抱中我微笑着，我沉睡着。',7,4,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=5) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'一个豆荚里的五粒豆',N'真的，它现在要开花了！她的母亲慢慢地开始相信，她的女儿会好起来。一星期以后，小女孩第一次能够坐一整个钟头。她快乐地坐在温暖的太阳光里。窗子打开了，她面前是一朵盛开的、粉红色的豌豆花。小姑娘低下头来，轻轻地吻了一下它柔嫩的叶子。这一天简直像一个节日。此刻，顶楼窗子旁那个小女孩正注视着豌豆花，快乐地微笑着。',7,5,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=6) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'夜间飞行的秘密',N'为了弄清楚这个问题，两百多年前，科学家做了一次实验。他们在一间屋子里横七竖八地拉了许多绳子，绳子上系了许多铃铛。然后把蝙蝠的眼睛蒙上，让它在屋子里飞。蝙蝠飞了几个钟头，铃铛一个也没响，那么多的绳子，它一根也没碰着。三次实验的结果证明，蝙蝠夜里飞行，靠的不是眼睛，而是靠嘴和耳朵配合起来探路的。',7,6,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=8) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'蝴蝶的家',N'我一想起来就为蝴蝶着急，这样的天气它们能躲在哪里呢？它们的身体是那样轻盈，载不动一个水点；它们身上的彩粉是那样素洁，一点儿水都不能沾污上的；它们是那样的柔弱，比一片树叶还无力，怎么禁得起这猛烈的风雨呢？想到这里，我简直没法再想下去了，心里是那样着急。蝴蝶的家到底在哪里呢？我真为蝴蝶着急了。',7,8,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=9) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'暮江吟　[唐]白居易
一道残阳铺水中，半江瑟瑟半江红。
可怜九月初三夜，露似真珠月似弓。

题西林壁　[宋]苏轼
横看成岭侧成峰，远近高低各不同。
不识庐山真面目，只缘身在此山中。

雪梅　[宋]卢钺
梅雪争春未肯降，骚人阁笔费评章。
梅须逊雪三分白，雪却输梅一段香。',7,9,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=10) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'爬山虎的脚',N'爬山虎的脚长在茎上。茎上长叶柄的地方，反面伸出枝状的六七根细丝，每根细丝像蜗牛的触角。细丝跟新叶子一样，也是嫩红的。这就是爬山虎的脚。爬山虎的脚触着墙的时候，六七根细丝的头上就变成小圆片，巴住墙。细丝原先是直的，现在弯曲了，把爬山虎的嫩茎拉一把，使它紧贴在墙上。爬山虎就是这样一脚一脚地往上爬。',7,10,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=11) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'蟋蟀的住宅',N'蟋蟀和别的昆虫不同，不肯随遇而安。它常常慎重地选择住址，一定要排水优良，并且有温和的阳光。它不利用现成的洞穴。它的舒服的住宅是自己一点儿一点儿挖掘的，从大厅一直到卧室。在朝着阳光的堤岸上，青草丛中隐藏着一条倾斜的隧道，即使有骤雨，这里也立刻就会干的。假使我们想到蟋蟀用来挖掘的工具是那样简单，这座住宅真可以算是伟大的工程了。',7,11,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=12) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'盘古开天地',N'有一天，盘古醒来了，睁眼一看，周围黑乎乎一片，什么也看不见。他一使劲翻身坐了起来，只听咔嚓一声，“大鸡蛋”裂开了一条缝，一丝微光透了进来。巨人见身边有一把斧头，就拿起斧头，对着眼前的黑暗劈过去，只听见一声巨响，“大鸡蛋”碎了。轻而清的东西，缓缓上升，变成了天；重而浊的东西，慢慢下降，变成了地。',7,12,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=13) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'精卫填海',N'炎帝之少女，名曰女娃。女娃游于东海，溺而不返，故为精卫，常衔西山之木石，以堙于东海。',7,13,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=14) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'普罗米修斯',N'火神赫淮斯托斯很敬佩普罗米修斯，悄悄对他说：“只要你向宙斯承认错误，归还火种，我一定请求他饶恕你。”普罗米修斯摇摇头，坚定地回答：“为人类造福，有什么错？我可以忍受各种痛苦，但决不会承认错误，更不会归还火种！”许多年来，普罗米修斯一直被锁在那个可怕的悬崖上。终于，大力神赫拉克勒斯射死了鹫鹰，砸碎了锁链，这位英雄获得了自由。',7,14,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=15) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'女娲补天',N'女娲决定冒着生命危险把天补上。她跑到山上，去寻找补天用的五彩石。她忙了几天几夜，找到了红、黄、蓝、白四种颜色的石头，还缺少一种纯青石。于是，她又找哇找哇，终于在一眼清清的泉水中找到了。五彩石找齐了，女娲在地上挖个圆坑，把五彩石放在里面，用神火进行冶炼。炼了五天五夜，五彩石化成了很稠的液体。',7,15,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=16) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'麻雀',N'突然，一只老麻雀从一棵树上飞下来，像一块石头似的落在猎狗面前。它扎煞起全身的羽毛，绝望地尖叫着。老麻雀用自己的身躯掩护着小麻雀，想拯救自己的幼儿。可是因为紧张，它浑身发抖了，发出嘶哑的声音。它呆立着不动，准备着一场搏斗。在它看来，猎狗是个多么庞大的怪物啊！可是它不能安然地站在高高的没有危险的树枝上，一种强大的力量使它飞了下来。',7,16,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=17) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'爬天都峰',N'我奋力向峰顶爬去，一会儿攀着铁链上，一会儿手脚并用向上爬，像小猴子一样……爬呀爬，我和老爷爷，还有爸爸，终于都爬上了天都峰顶。老爷爷拉拉我的小辫子，笑呵呵地说：“谢谢你啦，小朋友。要不是你的勇气鼓舞我，我还下不了决心哩！现在居然爬上来了！”爸爸听了，笑着说：“你们这一老一小真有意思，都会从别人身上汲取力量！”',7,17,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=18) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'长城',N'远看长城，它像一条长龙，在崇山峻岭之间蜿蜒盘旋。从东头的山海关到西头的嘉峪关，有一万三千多里。站在长城上，踏着脚下的方砖，扶着墙上的条石，很自然地想起古代修筑长城的劳动人民来。单看这数不清的条石，一块有两三千斤重，那时候没有火车、汽车，没有起重机，就靠着无数的肩膀无数的手，一步一步地抬上这陡峭的山岭。',7,18,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=19) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'颐和园',N'走完长廊，就来到了万寿山脚下。抬头一看，一座八角宝塔形的三层建筑耸立在半山腰上，黄色的琉璃瓦闪闪发光。那就是佛香阁。登上万寿山，站在佛香阁的前面向下望，颐和园的景色大半收在眼底。正前面，昆明湖静得像一面镜子，绿得像一块碧玉。游船、画舫在湖面慢慢地滑过，几乎不留一点儿痕迹。',7,19,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=20) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'秦兵马俑',N'兵马俑规模宏大。已发掘的三个俑坑，总面积达19120平方米，足有50多个篮球场那么大，坑内有兵马俑近8000个。每一件兵马俑都是极为精美的艺术珍品。仔细观察，它们神态各异：有的微微颔首，若有所思；有的眼如铜铃，神态庄重；有的紧握双拳，勇武干练；有的凝视远方，好像在思念家乡的亲人……走近它们的身旁，似乎还能听到轻细的呼吸声。',7,20,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=21) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'出塞　[唐]王昌龄
秦时明月汉时关，万里长征人未还。
但使龙城飞将在，不教胡马度阴山。

凉州词　[唐]王翰
葡萄美酒夜光杯，欲饮琵琶马上催。
醉卧沙场君莫笑，古来征战几人回？

夏日绝句　[宋]李清照
生当作人杰，死亦为鬼雄。
至今思项羽，不肯过江东。',7,21,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=22) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'为中华之崛起而读书',N'那天上修身课，魏校长向同学们提出一个问题：“请问诸生为什么而读书？”同学们踊跃回答。有的说：“为明理而读书。”有的说：“为做官而读书。”周恩来一直静静地坐在那里，没有抢着发言。他站了起来，清晰而坚定地回答道：“为中华之崛起而读书！”魏校长听了为之一振！他睁大眼睛又追问了一句：“你再说一遍，为什么而读书？”',7,22,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=23) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'梅兰芳蓄须',N'1941年12月香港沦陷。日本驻港司令官亲自出马，多次逼迫梅兰芳演戏。拒绝的借口都用尽了，梅兰芳最后只能蓄须明志，表示对日本帝国主义的抗议，表明不给侵略者演戏的决心。但是，无论戏园子老板开出的条件多么优厚，梅兰芳全部拒绝了。他宁可卖房度日，也决不在日本侵略者的统治下登台演出。',7,23,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=24) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'延安，我把你追寻',N'像翩翩归来的燕子，在追寻昔日的春光；像茁壮成长的小树，在追寻雨露和太阳。
追寻你，延河叮咚的流水，追寻你，枣园梨花的清香，追寻你，南泥湾开荒的镢头，追寻你，杨家岭讲话的会场。
延安，你的精神灿烂辉煌！如果一旦失去了你啊，那就仿佛没有了灵魂，怎能向美好的未来展翅飞翔？',7,24,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=25) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'王戎不取道旁李',N'王戎七岁，尝与诸小儿游。看道边李树多子折枝，诸儿竞走取之，唯戎不动。人问之，答曰：“树在道边而多子，此必苦李。”取之，信然。',7,25,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=26) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'西门豹治邺',N'西门豹一看，女孩满脸泪水。他回过头来对巫婆说：“不行，这个姑娘不漂亮，河神不会满意的。麻烦你去跟河神说一声，说我要选个漂亮的，过几天就送去。”说完，他叫卫士架起巫婆，把她投进了漳河。等了一会儿，西门豹对官绅的头子说：“巫婆怎么还不回来，麻烦你去催一催吧。”说完，又叫卫士把官绅的头子投进了漳河。',7,26,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=27) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'故事二则',N'扁鹊解释道：“病在皮肤上，用热敷就能够治好；发展到皮肉之间，用扎针的方法可以治好；即使发展到肠胃里，服几剂汤药也还能治好；一旦深入骨髓，只能等死，医生再也无能为力了。”
纪昌回家之后，就开始练习起来。妻子织布的时候，他躺在织布机下面，睁大眼睛，死死盯住织布机的踏板。两年以后，纪昌的本领练得相当到家了。',7,27,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=101) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地一·日积月累（鹿柴）',N'鹿柴　[唐]王维
空山不见人，但闻人语响。
返景入深林，复照青苔上。',7,101,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=102) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地二·日积月累（勤问）',N'好问则裕，自用则小。——《尚书》
博学之，审问之，慎思之，明辨之，笃行之。——《礼记》
智能之士，不学不成，不问不知。——[汉]王充
人非生而知之者，孰能无惑？——[唐]韩愈',7,102,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=103) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地三·日积月累（秋天气象）',N'立了秋，把扇丢。
二八月，乱穿衣。
夏雨少，秋霜早。
八月里来雁门开，雁儿脚上带霜来。
一场秋雨一场寒，十场秋雨要穿棉。
八月暖，九月温，十月还有小阳春。',7,103,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=104) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地四·日积月累（嫦娥）',N'嫦娥　[唐]李商隐
云母屏风烛影深，长河渐落晓星沉。
嫦娥应悔偷灵药，碧海青天夜夜心。',7,104,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=105) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地六·日积月累（处世）',N'尺有所短，寸有所长。
机不可失，时不再来。
差之毫厘，谬以千里。
病从口入，祸从口出。
一言既出，驷马难追。
比上不足，比下有余。',7,105,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=106) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地七·日积月累（别董大）',N'别董大　[唐]高适
千里黄云白日曛，北风吹雁雪纷纷。
莫愁前路无知己，天下谁人不识君？',7,106,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=7 and Tlesson=107) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地八·日积月累（人物外貌）',N'眉清目秀　亭亭玉立　明眸皓齿
文质彬彬　相貌堂堂　威风凛凛
膀大腰圆　浓眉大眼　白发苍苍
鹤发童颜　慈眉善目　步履蹒跚',7,107,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=1) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗词三首',N'四时田园杂兴（其二十五）　[宋]范成大
梅子金黄杏子肥，麦花雪白菜花稀。
日长篱落无人过，惟有蜻蜓蛱蝶飞。

宿新市徐公店　[宋]杨万里
篱落疏疏一径深，树头新绿未成阴。
儿童急走追黄蝶，飞入菜花无处寻。

清平乐·村居　[宋]辛弃疾
茅檐低小，溪上青青草。
醉里吴音相媚好，白发谁家翁媪？
大儿锄豆溪东，中儿正织鸡笼。
最喜小儿亡赖，溪头卧剥莲蓬。',8,1,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=2) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'乡下人家',N'若是在夏天的傍晚出去散步，你常常会瞧见乡下人家吃晚饭的情景。他们把桌椅饭菜搬到门前，天高地阔地吃起来。天边的红霞，向晚的微风，头上飞过的归巢的鸟儿，都是他们的好友。它们和乡下人家一起，绘成了一幅自然、和谐的田园风景画。乡下人家，不论什么时候，不论什么季节，都有一道独特、迷人的风景。',8,2,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=3) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'天窗',N'从那小小的玻璃，你会看见雨脚在那里卜落卜落跳，你会看见带子似的闪电一瞥；你想象到这雨，这风，这雷，这电，怎样猛厉地扫荡了这世界，你想象它们的威力比你在露天真实感到的要大十倍百倍。小小的天窗会使你的想象锐利起来！因为活泼会想的孩子们知道怎样从“无”中看出“有”，从“虚”中看出“实”。',8,3,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=4) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'三月桃花水',N'是什么声音，像一串小铃铛，轻轻地走过村边？是什么光芒，像一匹明洁的丝绸，映照着蓝天？三月的桃花水，是春天的竖琴。那忽大忽小的水声，应和着拖拉机的鸣响；那纤细的低语，是在和刚刚从雪被里伸出头来的麦苗谈心。啊，地上草如茵，两岸柳如眉，三月桃花水，叫人多沉醉。',8,4,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=5) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'琥珀',N'蜘蛛刚扑过去，突然发生了一件可怕的事情。一大滴松脂从树上滴下来，刚好落在树干上，把苍蝇和蜘蛛一齐包在里头。小苍蝇不能掸翅膀了，蜘蛛也不能再想什么美餐了。两只小虫都淹没在老松树黏稠的黄色泪珠里。它们前俯后仰地挣扎了一番，终于不动了。松脂继续滴下来，最后积成一个松脂球，把两只小虫重重包裹在里面。',8,5,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=6) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'飞向蓝天的恐龙',N'早在19世纪，英国学者赫胥黎就注意到恐龙和鸟类在骨骼结构上有许多相似之处。20世纪末期，我国科学家在辽宁西部首次发现了保存有羽毛的恐龙化石，顿时使全世界的研究者们欣喜若狂。辽西的发现向世人展示了恐龙长羽毛的证据，给这幅古生物学家们描绘的画卷涂上了“点睛”之笔。',8,6,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=7) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'纳米技术就在我们身边',N'纳米是非常非常小的长度单位，1纳米等于十亿分之一米。如果把直径为1纳米的小球放到乒乓球上，相当于把乒乓球放在地球上，可见纳米有多么小。纳米技术就在我们身边。冰箱里面用到一种纳米涂层，具有杀菌和除臭功能，能够使食物保质期和蔬菜保鲜期更长。有一种叫作“碳纳米管”的神奇材料，比钢铁结实百倍，而且非常轻。',8,7,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=8) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'千年梦圆在今朝',N'中国明代的官员万户，是世界历史上第一个试验乘火箭上天的人。他用47支火箭捆绑在椅子下面，自己坐在椅子上，手拿两只大风筝，然后叫人点火发射。万户那种勇于实践的探索精神，使人们的内心深处受到了极大的震撼和鼓舞，他因此被国际航天史学家公认为人类飞行探索的先驱。',8,8,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=9) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'短诗三首',N'繁星（七一）
这些事——是永不漫灭的回忆：月明的园中，藤萝的叶下，母亲的膝上。

繁星（一三一）
大海啊！哪一颗星没有光？哪一朵花没有香？哪一次我的思潮里没有你波涛的清响？

繁星（一五九）
母亲啊！天上的风雨来了，鸟儿躲到它的巢里；心中的风雨来了，我只躲到你的怀里。',8,9,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=10) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'绿',N'好像绿色的墨水瓶倒翻了，到处是绿的……到哪儿去找这么多的绿：墨绿、浅绿、嫩绿、翠绿、淡绿、粉绿……绿得发黑、绿得出奇；刮的风是绿的，下的雨是绿的，流的水是绿的，阳光也是绿的。所有的绿集中起来，挤在一起，重叠在一起，静静地交叉在一起。',8,10,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=11) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'白桦',N'在我的窗前，有一棵白桦，仿佛涂上银霜，披了一身雪花。毛茸茸的枝头，雪绣的花边潇洒，串串花穗齐绽，洁白的流苏如画。在朦胧的寂静中玉立着这棵白桦，在灿灿的金晖里闪着晶亮的雪花。白桦四周徜徉着姗姗来迟的朝霞，它向白雪皑皑的树枝又抹一层银色的光华。',8,11,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=12) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'在天晴了的时候',N'在天晴了的时候，请到小径中去走走：给雨润过的泥路，一定是凉爽又温柔；炫耀着新绿的小草，一下子洗净了尘垢；不再胆怯的小白菊，慢慢地抬起它们的头，试试寒，试试暖，然后一瓣瓣地绽透；抖去水珠的凤蝶儿，在木叶间自在闲游，把它五彩的智慧书页，曝着阳光一开一收。',8,12,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=13) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'猫',N'猫的性格实在有些古怪。说它老实吧，它的确有时候很乖。它会找个暖和的地方，成天睡大觉，无忧无虑，什么事也不过问。可是，它决定要出去玩玩，就会出走一天一夜，任凭谁怎么呼唤，它也不肯回来。可是，它听到老鼠的一点儿响动，又是多么尽职。它屏息凝视，一连就是几个钟头，非把老鼠等出来不可！',8,13,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=14) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'母鸡',N'它负责、慈爱、勇敢、辛苦，因为它有了一群鸡雏。它伟大，因为它是鸡母亲。一个母亲必定就是一位英雄。发现了一点儿可吃的东西，它咕咕地紧叫，啄一啄那个东西，马上便放下，让它的儿女吃。结果，每一只鸡雏的肚子都圆圆地下垂，像刚装了一两个汤圆儿似的，它自己却消瘦了许多。我不敢再讨厌母鸡了。',8,14,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=15) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'白鹅',N'鹅的步态，更是傲慢了。大体上与鸭相似，但鸭的步调急速，有局促不安之相；鹅的步调从容，大模大样的，颇像京剧里的净角出场。它常傲然地站着，看见人走来也毫不相让；有时非但不让，竟伸过颈子来咬你一口。鹅的吃饭，常常使我们发笑。它的吃法，三眼一板，一丝不苟。',8,15,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=16) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'海上日出',N'果然，过了一会儿，在那个地方出现了太阳的小半边脸，红是真红，却没有亮光。太阳好像负着重荷似的一步一步，慢慢地努力上升，到了最后，终于冲破了云霞，完全跳出了海面，颜色红得非常可爱。一刹那间，这个深红的圆东西，忽然发出了夺目的亮光，射得人眼睛发痛，它旁边的云片也突然有了光彩。',8,16,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=17) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'记金华的双龙洞',N'虽说是孔隙，可也容得下一只小船进出。我怀着好奇的心情独个儿仰卧在小船里，自以为从后脑到肩背，到臀部，到脚跟，没有一处不贴着船底了，才说一声“行了”，船就慢慢移动。眼前昏暗了，可是还能感觉左右和上方的山石似乎都在朝我挤压过来。我又感觉要是把头稍微抬起一点儿，准会撞破额角，擦伤鼻子。',8,17,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=18) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'小英雄雨来（节选）',N'雨来最喜欢这道紧靠着村边的还乡河。每到夏天，雨来和铁头、三钻儿，还有很多光屁股的小朋友，好像一群鱼，在河里钻上钻下，藏猫猫，狗刨，立浮，仰浮。雨来仰浮的本领最高，能够脸朝天在水里躺着，不但不沉底，还要把小肚皮露在水面上。女老师用手指点着黑板上的字，念着：“我们是中国人，我们爱自己的祖国。”',8,18,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=19) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'我们家的男子汉',N'他吃饭吃得很好，量很多，范围很广——什么都要吃，而且吃得极有滋味，叫人看了不由得也会嘴馋起来。他对所有的滋味都有兴趣，为了吃一客小笼包子，他可以耐心地等上三刻钟。不知从什么时候起，和他出去，他不愿让人牵他的手了。他买票、检票、进站、上车，都是自己来。这就是我们家的男子汉。',8,19,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=20) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'芦花鞋（节选）',N'青铜一家，老老少少，将所有空闲都用在了芦花鞋的编织上。他们编织了一百零一双鞋。第一百零一双是为青铜编的。青铜也应该有一双新的芦花鞋。雪还在下，青铜的脚一会儿就冻得通红。但他看着那最后一双芦花鞋，心里却暖烘烘的。青铜收起油布，赤着脚，踩着厚厚的积雪，往家里走去。雪地上留下了一串小小的、通红的脚印。',8,20,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=21) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'芙蓉楼送辛渐　[唐]王昌龄
寒雨连江夜入吴，平明送客楚山孤。
洛阳亲友如相问，一片冰心在玉壶。

塞下曲　[唐]卢纶
月黑雁飞高，单于夜遁逃。
欲将轻骑逐，大雪满弓刀。

墨梅　[元]王冕
我家洗砚池头树，朵朵花开淡墨痕。
不要人夸好颜色，只留清气满乾坤。',8,21,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=22) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'文言文二则',N'囊萤夜读
胤恭勤不倦，博学多通。家贫不常得油，夏月则练囊盛数十萤火以照书，以夜继日焉。

铁杵成针
磨针溪，在象耳山下。世传李太白读书山中，未成，弃去。过是溪，逢老媪方磨铁杵。问之，曰：“欲作针。”太白感其意，还卒业。',8,22,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=23) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'“诺曼底号”遇难记（节选）',N'哈尔威船长站在指挥台上，大声吼喝：“全体安静，注意听命令！把救生艇放下去。妇女先走，其他乘客跟上，船员断后。必须把六十人救出去。”实际上一共有六十一人，但是他把自己给忘了。哈尔威巍然屹立在他的船长岗位上，指挥着，主宰着，领导着大家。面对死亡，他又践行了一次英雄的壮举。',8,23,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=24) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'黄继光',N'敌人发现他们了。几发照明弹升上天空，黑夜变成了白天。炮弹在他们周围爆炸。他们冒着浓烟，冒着烈火，匍匐前进。一个战士牺牲了，另一个战士也负伤了。天快亮了，规定的时间马上到了。只见黄继光又站起来了！他张开双臂，向喷射着火舌的火力点猛扑上去，用自己的胸膛堵住了敌人的枪口。',8,24,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=26) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'巨人的花园（节选）',N'春天来了，乡下到处开着小花，到处有小鸟歌唱。单单在巨人的花园里，仍旧是冬天的景象。巨人看见这个情景，心也软了。他对自己说：“我多么自私啊！现在我明白为什么春天不肯到这儿来了。”巨人悄悄地走到小男孩后面，轻轻抱起他，放到树枝上。这棵树马上开花了，小鸟们也飞来歌唱。他说：“我有许多美丽的花，可孩子们却是最美丽的花。”',8,26,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=27) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'海的女儿（节选）',N'在海的远处，水是那么蓝，像最美丽的矢车菊花瓣；又是那么清，像最明亮的玻璃。海底的人就住在这下面。那儿生长着最奇异的树木和其他植物。它们的枝干和叶子是那么柔软，只要水轻微地流动一下，它们就摇动起来，好像活的一样。鱼儿们在这些枝叶中间游来游去，像是天空中的飞鸟。',8,27,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=101) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地一·日积月累（城乡词语）',N'繁华　璀璨　高楼林立　车水马龙　灯火辉煌
肥沃　静谧　炊烟袅袅　依山傍水　鸡犬相闻',8,101,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=102) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地二·日积月累（言必信）',N'言必信，行必果。——《论语》',8,102,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=103) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地三·日积月累（诗歌）',N'诗是人类向未来寄发的信息，诗给人类以朝向理想的勇气。
诗和音乐一样，生命全在节奏。
诗是强烈感情的自然流露，它源于宁静中回忆起来的情感。',8,103,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=104) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地四·日积月累（动物喻人）',N'千里马　老黄牛　百灵鸟　领头羊
小蜜蜂　应声虫　哈巴狗　纸老虎　变色龙　铁公鸡',8,104,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=105) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地六·日积月累（勤学）',N'囊萤夜读　悬梁刺股　凿壁借光　铁杵成针
程门立雪　手不释卷　埋头苦干　废寝忘食
学富五车　勤学苦练',8,105,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=106) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地七·日积月累（自强）',N'天行健，君子以自强不息。——《周易》
胜人者有力，自胜者强。——《老子》
不怨天，不尤人。——《论语》
生于忧患而死于安乐。——《孟子》',8,106,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=8 and Tlesson=107) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地八·日积月累（勤学）',N'少年不知勤学苦，老来方知读书迟。
一日读书一日功，一日不读十日空。
学习不怕根底浅，只要迈步总不迟。
书山有路勤为径，学海无涯苦作舟。',8,107,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=1) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'白鹭',N'白鹭是一首精巧的诗。色素的配合，身段的大小，一切都很适宜。那雪白的蓑毛，那全身的流线型结构，那铁色的长喙，那青色的脚，增之一分则嫌长，减之一分则嫌短，素之一忽则嫌白，黛之一忽则嫌黑。在清水田里，时有一只两只白鹭站着钓鱼，整个的田便成了一幅嵌在玻璃框里的画面。',9,1,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=2) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'落花生',N'父亲说：“花生的好处很多，有一样最可贵。它的果实埋在地里，不像桃子、石榴、苹果那样，把鲜红嫩绿的果实高高地挂在枝头上，使人一见就生爱慕之心。你们看它矮矮地长在地上，等到成熟了，也不能立刻分辨出来它有没有果实，必须挖起来才知道。”父亲接下去说：“所以你们要像花生，它虽然不好看，可是很有用。”',9,2,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=3) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'桂花雨',N'桂花盛开的时候，不说香飘十里，至少前后左右十几家邻居，没有不浸在桂花香里的。我喊着：“啊！真像下雨，好香的雨呀！”将纷纷飘落的桂花说成是桂花雨，生动地描写了摇桂花时桂花纷纷落下的情景，表现了“我”欢乐与兴奋的心情。',9,3,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=4) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'珍珠鸟',N'本文叙述了“我”和珍珠鸟从相识、熟悉、亲近到信赖的关系变化过程。小鸟由“怕”人到“信赖”人，谱写了一曲人与动物和谐相处的爱的颂歌，揭示出：“信赖，往往创造出美好的境界。”',9,4,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=5) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'搭石',N'每当上工、下工，一行人走搭石的时候，动作是那么协调有序！前面的抬起脚来，后面的紧跟上去，踏踏的声音，像轻快的音乐；清波漾漾，人影绰绰，给人画一般的美感。如果有两个人面对面同时走到溪边，总会在第一块搭石前止步，招手示意，让对方先走；等对方过了河，俩人再说上几句家常话，才相背而行。',9,5,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=6) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'将相和',N'蔺相如说：“秦王我都不怕，会怕廉将军吗？大家知道，秦王不敢进攻我们赵国，就因为武有廉颇，文有蔺相如。如果我们俩闹不和，就会削弱赵国的力量，秦国必然乘机来打我们。我所以避着廉将军，为的是我们赵国啊！”廉颇静下心来想了想，觉得自己为了争一口气，就不顾国家的利益，真不应该。于是，他脱下战袍，背上荆条，到蔺相如门上请罪。',9,6,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=7) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'什么比猎豹的速度更快',N'比鸵鸟跑得更快的动物就要数猎豹了。猎豹奔跑的最大速度可达一百一十千米每小时。猎豹才是陆地上跑得最快的动物。但是，游隼还是没有飞机飞行的速度快。在喷气式飞机飞行的高度，声音传播的速度大约是一千零五十千米每小时，而一些喷气式飞机的速度可以超过这个速度的两倍。',9,7,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=8) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'冀中的地道战',N'地道战在我国抗日战争史上留下了惊人的奇迹。有了地道战这个斗争方式，敌人毒辣透顶的“扫荡”被粉碎了。冀中平原上的人民不但坚持了生产，还有力地打击了敌人。',9,8,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=9) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'猎人海力布',N'海力布知道着急也没有用，不把为什么要搬家说清楚，大家是不会相信的。再一迟延，灾难就要夺去乡亲们的生命。要救乡亲们，只有牺牲自己。他想到这里，就镇定地对大家说：“今天晚上，这里的大山要崩塌，洪水要淹没大地。你们看，鸟都飞走了。”接着，他就把怎么得到宝石，怎么听见一群鸟议论避难，都原原本本照实说了。',9,9,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=12) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'示儿　[宋]陆游
死去元知万事空，但悲不见九州同。
王师北定中原日，家祭无忘告乃翁。

题临安邸　[宋]林升
山外青山楼外楼，西湖歌舞几时休？
暖风熏得游人醉，直把杭州作汴州。

己亥杂诗　[清]龚自珍
九州生气恃风雷，万马齐喑究可哀。
我劝天公重抖擞，不拘一格降人才。',9,12,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=13) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'少年中国说（节选）',N'故今日之责任，不在他人，而全在我少年。少年智则国智，少年富则国富；少年强则国强，少年独立则国独立；少年自由则国自由；少年进步则国进步；少年胜于欧洲则国胜于欧洲；少年雄于地球则国雄于地球。
红日初升，其道大光。河出伏流，一泻汪洋。潜龙腾渊，鳞爪飞扬。乳虎啸谷，百兽震惶。美哉，我少年中国，与天不老！壮哉，我中国少年，与国无疆！',9,13,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=14) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'圆明园的毁灭',N'圆明园中，有金碧辉煌的殿堂，也有玲珑剔透的亭台楼阁；有象征着热闹街市的“买卖街”，也有象征着田园风光的山乡村野。园中许多景物都是仿照各地名胜建造的，如海宁的安澜园、苏州的狮子林。1860年10月6日，英法联军侵入北京，闯进圆明园。他们把园内凡是能拿走的东西，统统掠走；拿不动的，就用大车或牲口搬运；实在运不走的，就任意破坏、毁掉。我国这一园林艺术的瑰宝、建筑艺术的精华，就这样化成了一片灰烬。',9,14,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=15) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'小岛',N'那一片油布已经翻开，露出了一大块菜地，那绿油油的一片，竟构成了一幅中国地图。战士们激动地说：“如果美有颜色，那一定就是中国红！”',9,15,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=18) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'慈母情深',N'背直起来了，我的母亲。转过身来了，我的母亲。褐色的口罩上方，一对眼神疲惫的眼睛吃惊地望着我，我的母亲的眼睛……母亲说完，立刻又坐了下去，立刻又弯曲了背，立刻又将头俯在缝纫机板上了，立刻又陷入了手脚并用的机械忙碌状态……',9,18,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=19) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'父爱之舟',N'父亲送我到学校，替我铺好床，他回家时，我偷偷哭了。这是我第一次真正心酸的哭，与在家里撒娇的哭、发脾气的哭、打架的哭都大不一样，是人生道路中品尝到的新滋味了。我唯一的法宝就是考试，从未落过榜。我又要去报考无锡师范了。为了节省路费，父亲又向姑爹借了他家的小渔船，同姑爹两人摇船送我到无锡。',9,19,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=20) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'“精彩极了”和“糟糕透了”',N'一个作家，应该说生活中的每一个人，都需要来自母亲的力量，这种爱的力量是灵感和创作的源泉。但是仅有这个是不全面的，它可能会把人引入歧途。所以还需要警告的力量来平衡，需要有人时常提醒你：“小心，注意，总结，提高。”这些年来，我少年时代听到的这两种声音一直交织在我的耳际：“精彩极了”，“糟糕透了”……',9,20,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=21) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗词三首',N'山居秋暝　[唐]王维
空山新雨后，天气晚来秋。明月松间照，清泉石上流。
竹喧归浣女，莲动下渔舟。随意春芳歇，王孙自可留。

枫桥夜泊　[唐]张继
月落乌啼霜满天，江枫渔火对愁眠。
姑苏城外寒山寺，夜半钟声到客船。

长相思　[清]纳兰性德
山一程，水一程，身向榆关那畔行，夜深千帐灯。
风一更，雪一更，聒碎乡心梦不成，故园无此声。',9,21,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=22) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'四季之美',N'春天最美是黎明。东方一点儿一点儿泛着鱼肚色的天空，染上微微的红晕，飘着红紫红紫的彩云。夏天最美是夜晚。明亮的月夜固然美，漆黑漆黑的暗夜，也有无数的萤火虫翩翩飞舞。即使是蒙蒙细雨的夜晚，也有一只两只萤火虫，闪着朦胧的微光在飞行，这情景着实迷人。',9,22,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=23) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'鸟的天堂',N'起初周围是静寂的。后来忽然起了一声鸟叫。我们把手一拍，便看见一只大鸟飞了起来。接着又看见第二只，第三只。我们继续拍掌，树上就变得热闹了，到处都是鸟声，到处都是鸟影。我注意地看着，眼睛应接不暇，看清楚了这只，又错过了那只，看见了那只，另一只又飞起来了。一只画眉鸟飞了出来，站在一根小枝上兴奋地叫着，那歌声真好听。',9,23,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=24) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'月迹',N'我们都跑了出去，它果然就在院子里，但再也不是那么一个满满的圆了。满院子的白光，是玉玉的，银银的，灯光也没有这般亮的。我们都走近去，不知道那个满圆儿去哪儿了，却疑心这骨朵儿是繁星儿变的；抬头看着天空，星儿似乎就比平日少了许多。',9,24,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=25) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古人谈读书',N'敏而好学，不耻下问。知之为知之，不知为不知，是知也。默而识之，学而不厌，诲人不倦。——《论语》
余尝谓读书有三到，谓心到、眼到、口到。心不在此，则眼不看仔细，心眼既不专一，却只漫浪诵读，决不能记，记亦不能久也。三到之中，心到最急。心既到矣，眼口岂不到乎？——[宋]朱熹',9,25,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=26) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'忆读书',N'读书好，多读书，读好书。我永远感到读书是我生命中最大的快乐！从读书中我还得到了做人处世的“独立思考”的大道理，这都是从“修身”课本中所得不到的。',9,26,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=27) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'我的“长生果”',N'作文，要写真情实感；作文练习，开始离不开借鉴和模仿，但是真正打动人心的东西，应该是自己呕心沥血的创造。这时，我养成了做笔记的习惯：记书中优美的词语，记描写的精彩段落。做笔记锻炼了我的记忆力，也增强了我的理解力。',9,27,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=101) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地一·日积月累（蝉）',N'蝉　[唐]虞世南
垂緌饮清露，流响出疏桐。
居高声自远，非是藉秋风。',9,101,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=102) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地二·日积月累（惜时）',N'不饱食以终日，不弃功于寸阴。——葛洪
盛年不重来，一日难再晨。及时当勉励，岁月不待人。——陶渊明
莫等闲，白了少年头，空悲切。——岳飞
多少事，从来急；天地转，光阴迫。一万年太久，只争朝夕。——毛泽东',9,102,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=103) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地三·日积月累（乞巧）',N'乞巧　[唐]林杰
七夕今宵看碧霄，牵牛织女渡河桥。
家家乞巧望秋月，穿尽红丝几万条。',9,103,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=104) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地四·日积月累（爱国诗三首）',N'示儿　[宋]陆游
死去元知万事空，但悲不见九州同。
王师北定中原日，家祭无忘告乃翁。

题临安邸　[宋]林升
山外青山楼外楼，西湖歌舞几时休？
暖风熏得游人醉，直把杭州作汴州。

己亥杂诗　[清]龚自珍
九州生气恃风雷，万马齐喑究可哀。
我劝天公重抖擞，不拘一格降人才。',9,104,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=105) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地六·日积月累（勤俭）',N'克勤于邦，克俭于家。——《尚书》
居安思危，戒奢以俭。——魏征
由俭入奢易，由奢入俭难。——司马光
一粥一饭，当思来处不易；半丝半缕，恒念物力维艰。——朱用纯',9,105,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=106) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地七·日积月累（渔歌子）',N'渔歌子　[唐]张志和
西塞山前白鹭飞，桃花流水鳜鱼肥。
青箬笠，绿蓑衣，斜风细雨不须归。',9,106,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=9 and Tlesson=107) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地八·日积月累（读书）',N'读书须有三到：谓心到、眼到、口到。——朱熹
读书之法，在循序而渐进，熟读而精思。——朱熹',9,107,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=1) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'四时田园杂兴（其三十一）　[宋]范成大
昼出耘田夜绩麻，村庄儿女各当家。
童孙未解供耕织，也傍桑阴学种瓜。

稚子弄冰　[宋]杨万里
稚子金盆脱晓冰，彩丝穿取当银钲。
敲成玉磬穿林响，忽作玻璃碎地声。

村晚　[宋]雷震
草满池塘水满陂，山衔落日浸寒漪。
牧童归去横牛背，短笛无腔信口吹。',10,1,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=2) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'祖父的园子',N'祖父戴一顶大草帽，我戴一顶小草帽；祖父栽花，我就栽花；祖父拔草，我就拔草。祖父种小白菜的时候，我就跟在后边，用脚把那下了种的土窝一个一个地溜平。其实，不过是东一脚西一脚地瞎闹。花开了，就像睡醒了似的。鸟飞了，就像在天上逛似的。虫子叫了，就像在说话似的。一切都活了，要做什么，就做什么。',10,2,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=3) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'月是故乡明',N'我的小月亮，我永远忘不掉你！然而，每逢这样的良辰美景，我想到的却仍然是故乡苇坑里的那个平凡的小月亮。见到的月亮大概要算是美妙绝伦的了，然而，对比之下，无论如何我也感到，这些广阔世界的大月亮，万万比不上我那心爱的小月亮。',10,3,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=4) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'梅花魂',N'“是啊，莺儿，你要好好保存！这梅花，是我们中国最有名的花。旁的花，大抵是春暖才开花。她却不一样，愈是寒冷，愈是风欺雪压，花开得愈精神，愈秀气。她是最有品格、最有灵魂、最有骨气的！”几千年来，我们中华民族出了许多有气节的人物，他们不管历经多少磨难，不管受到怎样的欺凌，从来都是顶天立地，不肯低头折节。',10,4,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=5) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'草船借箭',N'诸葛亮笑着说：“雾这样大，曹操一定不敢派兵出来。我们只管饮酒取乐，天亮了就回去。”曹操听到鼓声和呐喊声，就下令说：“江上雾很大，敌人忽然来攻，我们看不清虚实，不要轻易出动。只叫弓弩手朝他们射箭，不让他们近前。”他派人去旱寨调来六千名弓弩手，到江边支援水军。一万多名弓弩手一齐朝江中放箭，箭好像下雨一样。',10,5,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=6) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'景阳冈',N'大虫见掀他不着，吼一声，却似半天里起个霹雳，振得那山冈也动。把这铁棒也似虎尾倒竖起来，只一剪。武松却又闪在一边。原来那大虫拿人，只是一扑，一掀，一剪；三般提不着时，气性先自没了一半。武松把只脚望大虫面门上、眼睛里只顾乱踢。那大虫咆哮起来，把身底下扒起两堆黄泥，做了一个土坑。',10,6,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=7) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'猴王出世',N'那猴在山中，却会行走跳跃，食草木，饮涧泉，采山花，觅树果；与狼虫为伴，虎豹为群，獐鹿为友，猕猿为亲；夜宿石崖之下，朝游峰洞之中。众猴拍手称扬道：“好水！好水！原来此处远通山脚之下，直接大海之波。”又道：“哪一个有本事的，钻进去寻个源头出来，不伤身体者，我等即拜他为王。”',10,7,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=8) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'红楼春趣',N'宝玉笑道：“我认得这风筝。这是大老爷那院里娇红姑娘放的，拿下来给他送过去罢。”紫鹃笑道：“难道天下没有一样的风筝，单他有这个不成？我不管，我且拿起来。”说着，只听“豁喇喇”一阵响，登时线尽，风筝随风去了。黛玉因让众人来放。众人都笑道：“各人都有，你先请罢。”',10,8,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=9) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'从军行　[唐]王昌龄
青海长云暗雪山，孤城遥望玉门关。
黄沙百战穿金甲，不破楼兰终不还。

秋夜将晓出篱门迎凉有感　[宋]陆游
三万里河东入海，五千仞岳上摩天。
遗民泪尽胡尘里，南望王师又一年。

闻官军收河南河北　[唐]杜甫
剑外忽传收蓟北，初闻涕泪满衣裳。
却看妻子愁何在，漫卷诗书喜欲狂。
白日放歌须纵酒，青春作伴好还乡。
即从巴峡穿巫峡，便下襄阳向洛阳。',10,9,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=10) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'青山处处埋忠骨',N'岸英！岸英！……电文稿下是被泪水打湿的枕巾。毛主席已经出去了，放在枕头上的电文稿写着一行醒目的大字：青山处处埋忠骨，何须马革裹尸还。',10,10,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=11) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'军神',N'病人一声不吭，他双手紧紧抓住身下的白床单，手背青筋暴起，汗如雨下。他越来越使劲，崭新的白床单居然被抓破了。沃克医生惊呆了，大声嚷道：“你是一个真正的男子汉，一块会说话的钢板！你堪称军神！”他愣住了，蓝色的眼睛里闪出惊疑的神情。他重新审视着眼前这个人，冷冷地问：“你是干什么的？”',10,11,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=12) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'清贫',N'清贫，洁白朴素的生活，正是我们革命者能够战胜许多困难的地方！我从事革命斗争，已经十余年了。在这长期的奋斗中，我一向是过着朴素的生活，从没有奢侈过。经手的款项，总在数百万元；但为革命而筹集的金钱，是一点一滴的用之于革命事业。',10,12,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=13) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'人物描写一组',N'小嘎子在家里跟人摔跤，一向仗着手疾眼快，从不单凭力气，自然不跟他一叉一搂。俩人把“枪”和“鞭”放在门墩上，各自虎势儿一站，公鸡鹐架似的对起阵来。起初，小嘎子精神抖擞，欺负对手傻大黑粗，动转不灵，围着他猴儿似的蹦来蹦去，总想使巧招，下冷绊子，仿佛很占了上风。',10,13,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=14) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'刷子李',N'只见师傅的手臂悠然摆来，悠然摆去，如同伴着鼓点，和着琴音，每一摆刷，那长长的带浆的毛刷便在墙面啪地清脆一响，极是好听。啪啪声里，一道道浆，衔接得天衣无缝，刷过去的墙面，真好比平平整整打开一面雪白的屏障。曹小三最关心的还是刷子李身上到底有没有白点。他借着给师傅倒水点烟的机会，那目光仔细搜索刷子李的全身。',10,14,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=15) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'自相矛盾',N'楚人有鬻盾与矛者，誉之曰：“吾盾之坚，物莫能陷也。”又誉其矛曰：“吾矛之利，于物无不陷也。”或曰：“以子之矛陷子之盾，何如？”其人弗能应也。夫不可陷之盾与无不陷之矛，不可同世而立。',10,15,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=16) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'田忌赛马',N'孙膑说：“将军请放心，按照我的主意办，一定能让您赢。”第一场，田忌先用下等马对齐威王的上等马，齐威王的马遥遥领先。田忌输了，但他不动声色，一点儿都不着急。接着，第二场比赛开始了。田忌用上等马对齐威王的中等马，胜了第二场。',10,16,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=17) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'跳水',N'船长从船舱里出来，手里拿着一支枪。他本来是想打海鸥的，看见儿子在桅杆顶端的横木上，就立刻瞄准儿子，喊道：“向海里跳！快！不跳我就开枪了！”他刚喊出“三”，孩子就纵身从横木上跳了下来。“扑通”一声，孩子像一颗炮弹落到大海里。二十来个勇敢的水手已经跳进了大海：四十秒钟——大家已经觉得时间太长了。等孩子一浮上来，水手们就立刻抓住了他，把他救上了甲板。',10,17,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=18) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'威尼斯的小艇',N'威尼斯的小艇有二三十英尺长，又窄又深，有点儿像独木舟。船头和船艄向上翘起，像挂在天边的新月，行动轻快灵活，仿佛田沟里的水蛇。我们坐在船舱里，皮垫子软软的像沙发一般。小窗上的窗帘可以随意拉开，外面的景色可以一览无余。打开窗帘，望望耸立在两岸的古建筑，跟来往的船只打招呼，有说不完的情趣。',10,18,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=19) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'牧场之国',N'金色的晚霞铺在西天，远处偶尔传来汽笛声，接着又是一片寂静。在这里，谁都不叫喊吆喝，牛脖子上的铃铛也没有响声，挤奶的人更是默默无言。运河之中，装满奶桶的船只在舒缓平稳地行驶。满载着一罐一罐牛奶的汽车、火车，不停地开往城市。车船过后，一切又恢复了平静。',10,19,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=20) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'金字塔',N'金字塔是非洲尼罗河畔古代埃及文明的象征，是古代埃及国王的陵墓。它们矗立在起伏的黄沙之上，已经四五千年了。金字塔用约230万块石材砌成，平均每块重2.5吨左右。整个胡夫金字塔大概有50层楼高，塔基面积相当于126个篮球场那么大。',10,20,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=21) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'杨氏之子',N'梁国杨氏子九岁，甚聪惠。孔君平诣其父，父不在，乃呼儿出。为设果，果有杨梅。孔指以示儿曰：“此是君家果。”儿应声答曰：“未闻孔雀是夫子家禽。”',10,21,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=22) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'手指',N'大拇指在五指中，形状实在算不上美。身体矮而胖，头大而肥，构造简单，比人家少一个关节。但在五指中，却是最肯吃苦的。讨巧的事，却轮不上他。食指的姿态可不如大拇指窈窕，都是直直落落的强硬的线条。他的工作虽不如大拇指吃力，却比大拇指复杂。拿笔的时候，全靠他推动笔杆；遇到危险的事，都要他去试探或冒险。',10,22,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=23) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'童年的发现',N'我明白了——世界上重大的发明与发现，有时还面临着受到驱逐和迫害的风险。我的脸由于困窘和羞愧一下子涨得通红。这时候我意识到，老师误解了我的笑声，以为我的笑不怀好意。幸亏她没有容我解释，不然的话，同学们听见我说自己三年前就发现了进化论，还不笑塌房顶！',10,23,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=101) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地一·日积月累（游子吟）',N'游子吟　[唐]孟郊
慈母手中线，游子身上衣。
临行密密缝，意恐迟迟归。
谁言寸草心，报得三春晖。',10,101,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=102) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地二·日积月累（鸟鸣涧）',N'鸟鸣涧　[唐]王维
人闲桂花落，夜静春山空。
月出惊山鸟，时鸣春涧中。',10,102,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=103) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地三·日积月累（对联）',N'地满红花红满地，天连碧水碧连天。（回文联）
一夜五更，半夜二更有半；三秋九月，中秋八月之中。（数字联）
翠翠红红，处处莺莺燕燕；风风雨雨，年年暮暮朝朝。（叠字联）
楼外青山，山外白云，云飞天外；池边绿树，树边红雨，雨落溪边。（顶针联）',10,103,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=104) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地六·日积月累（歇后语）',N'刘关张桃园三结义——生死之交
孔明借东风——巧用天时
关公赴会——单刀直入
徐庶进曹营——一言不发
梁山泊的军师——无（吴）用
孙猴子的脸——说变就变',10,104,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=105) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地八·日积月累（名言）',N'你若要喜爱你自己的价值，你就得给世界创造价值。——（德国）歌德
让预言的号角奏鸣！哦，西风啊，如果冬天来了，春天还会远吗？——（英国）雪莱
果实的事业是尊贵的，花的事业是甜美的，但还是让我在默默献身的阴影里做叶的事业吧。——（印度）泰戈尔
假如生活欺骗了你，不要心焦，也不要烦恼，阴郁的日子要心平气和，相信吧，那快乐的日子就会来到。——（俄国）普希金',10,105,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=10 and Tlesson=106) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'五年级园地成语合集（上＋下）',N'太平盛世国泰民安丰衣足食安居乐业
政通人和人寿年丰夜不闭户路不拾遗
多事之秋兵荒马乱流离失所生灵涂炭
精卫填海愚公移山含辛茹苦任劳任怨
艰苦卓绝百折不挠千里迢迢肝胆相照
风雨无阻坚贞不屈赤胆忠心全心全意
鞠躬尽瘁扶危济困赴汤蹈火冲锋陷阵
文质彬彬仪表堂堂虎背熊腰身强力壮
神采奕奕满面春风垂头丧气目瞪口呆
健步如飞活蹦乱跳大摇大摆点头哈腰
低声细语巧舌如簧娓娓动听语重心长',10,106,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=1) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'草原',N'这次，我看到了草原。那里的天比别处的更可爱，空气是那么清鲜，天空是那么明朗，使我总想高歌一曲，表示我满心的愉快。在天底下，一碧千里，而并不茫茫。四面都有小丘，平地是绿的，小丘也是绿的。羊群一会儿上了小丘，一会儿又下来，走在哪里都像给无边的绿毯绣上了白色的大花。那些小丘的线条是那么柔美，就像只用绿色渲染，不用墨线勾勒的中国画那样，到处翠色欲流，轻轻流入云际。',11,1,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=2) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'丁香结',N'月光下白得潇洒，紫得朦胧。还有淡淡的幽雅的甜香，非桂非兰，在夜色中也能让人分辨出，这是丁香。每个人一辈子都有许多不顺心的事，一件完了一件又来。所以丁香结年年都有。结，是解不完的；人生中的问题也是解不完的，不然，岂不太平淡无味了吗？',11,2,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=3) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗词三首',N'宿建德江　[唐]孟浩然
移舟泊烟渚，日暮客愁新。
野旷天低树，江清月近人。

六月二十七日望湖楼醉书　[宋]苏轼
黑云翻墨未遮山，白雨跳珠乱入船。
卷地风来忽吹散，望湖楼下水如天。

西江月·夜行黄沙道中　[宋]辛弃疾
明月别枝惊鹊，清风半夜鸣蝉。稻花香里说丰年，听取蛙声一片。
七八个星天外，两三点雨山前。旧时茅店社林边，路转溪桥忽见。',11,3,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=5) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'七律·长征',N'红军不怕远征难，万水千山只等闲。
五岭逶迤腾细浪，乌蒙磅礴走泥丸。
金沙水拍云崖暖，大渡桥横铁索寒。
更喜岷山千里雪，三军过后尽开颜。',11,5,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=6) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'狼牙山五壮士',N'五位壮士屹立在狼牙山顶峰，眺望着群众和部队主力远去的方向。他们回头望望还在向上爬的敌人，脸上露出胜利的喜悦。班长马宝玉激动地说：“同志们，我们的任务胜利完成了！”说罢，他把那支从敌人手里夺来的枪砸碎了，然后走到悬崖边上，像每次发起冲锋一样，第一个纵身跳下深谷。',11,6,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=7) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'开国大典',N'这庄严的宣告，这雄伟的声音，使全场三十万人一齐欢呼起来。这庄严的宣告，这雄伟的声音，经过无线电广播，传到长城内外，传到大江南北，使全中国人民的心一齐欢跃起来。',11,7,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=9) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'竹节人',N'我们全迷上了斗竹节人。将毛笔杆锯成寸把长的一截，这就是竹节人的脑袋连同身躯了，在上面钻一对小眼，供装手臂用。再锯八截短的，分别当四肢。用一根纳鞋底的线把它们穿在一起，就成了。',11,9,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=10) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'宇宙生命之谜',N'地球之外是否有生命存在，是人类一直探索的宇宙之谜。人们至今尚未在地球以外的太空中找到生命，但科学家相信，随着科学技术的发展，人类终会揭开这个谜。',11,10,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=12) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'桥',N'水渐渐蹿上来，放肆地舔着人们的腰。老汉突然冲上前，从队伍里揪出一个小伙子，吼道：“你还算是个党员吗？排到后面去！”老汉凶得像只豹子。小伙子瞪了老汉一眼，站到了后面。木桥开始发抖，开始痛苦地呻吟。水，爬上了老汉的胸膛。最后，只剩下了他和小伙子。',11,12,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=13) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'穷人',N'桑娜脸色苍白，神情激动。她忐忑不安地想：“他会说什么呢？这是闹着玩的吗？自己的五个孩子已经够他受的了……是他来啦？……不，还没来！……为什么把他们抱过来啊？……他会揍我的！那也活该，我自作自受……嗯，揍我一顿也好！”',11,13,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=14) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'在柏林',N'车厢里尽是妇女和孩子，几乎看不到一个健壮的男子。在一节车厢里，坐着一位头发灰白的战时后备役老兵，坐在他身旁的是个身体虚弱而多病的老妇人。显然她在独自沉思，旅客们听到她在数着：“一、二、三……”声音盖过了车轮的“咔嚓咔嚓”声。',11,14,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=15) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'夏天里的成长',N'夏天是万物迅速生长的季节。生物从小到大，本来是天天长的，不过夏天的长是飞快的长，跳跃的长，活生生的看得见的长。你在棚架上看瓜藤，一天可以长出几寸；你到竹子林、高粱地里听声音，在叭叭的声响里，一夜可以多出半节。',11,15,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=16) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'盼',N'有一天，快到家时，路边的小杨树忽然沙啦啦地喧闹起来，就像在嘻嘻地笑。还用问，这是起了风。一会儿，几朵厚墩墩的云彩飘游过来，把太阳也给遮盖住了。天一下子变了脸色。我走在街上，甩着两只透明的绿袖子，觉得好像雨点儿都特别爱往我的雨衣上落。',11,16,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=17) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'浪淘沙（其一）　[唐]刘禹锡
九曲黄河万里沙，浪淘风簸自天涯。
如今直上银河去，同到牵牛织女家。

江南春　[唐]杜牧
千里莺啼绿映红，水村山郭酒旗风。
南朝四百八十寺，多少楼台烟雨中。

书湖阴先生壁　[宋]王安石
茅檐长扫净无苔，花木成畦手自栽。
一水护田将绿绕，两山排闼送青来。',11,17,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=18) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'只有一个地球',N'我们这个地球太可爱了，同时又太容易破碎了！这是宇航员遨游太空目睹地球时发出的感叹。我们要精心地保护地球，保护地球的生态环境。让地球更好地造福于我们的子孙后代吧！',11,18,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=21) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'文言文二则·伯牙鼓琴',N'伯牙鼓琴，锺子期听之。方鼓琴而志在太山，锺子期曰：“善哉乎鼓琴，巍巍乎若太山。”少选之间而志在流水，锺子期又曰：“善哉乎鼓琴，汤汤乎若流水。”锺子期死，伯牙破琴绝弦，终身不复鼓琴，以为世无足复为鼓琴者。',11,21,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=22) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'文言文二则·书戴嵩画牛',N'蜀中有杜处士，好书画，所宝以百数。有戴嵩《牛》一轴，尤所爱，锦囊玉轴，常以自随。一日曝书画，有一牧童见之，拊掌大笑，曰：“此画斗牛也。牛斗，力在角，尾搐入两股间，今乃掉尾而斗，谬矣。”处士笑而然之。古语有云：“耕当问奴，织当问婢。”不可改也。',11,22,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=23) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'月光曲',N'皮鞋匠静静地听着。他好像面对着大海，月亮正从水天相接的地方升起来。微波粼粼的海面上，霎时间洒满了银光。月亮越升越高，穿过一缕一缕轻纱似的微云。忽然，海面上刮起了大风，卷起了巨浪。被月光照得雪亮的浪花，一个连一个朝着岸边涌过来……',11,23,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=24) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'少年闰土',N'深蓝的天空中挂着一轮金黄的圆月，下面是海边的沙地，都种着一望无际的碧绿的西瓜，其间有一个十一二岁的少年，项带银圈，手捏一柄钢叉，向一匹猹尽力的刺去，那猹却将身一扭，反从他的胯下逃走了。',11,24,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=25) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'好的故事',N'这故事很美丽，幽雅，有趣。许多美的人和美的事，错综起来像一天云锦，而且万颗奔星似的飞动着，同时又展开去，以至于无穷。',11,25,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=101) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地一·日积月累（过故人庄）',N'过故人庄　[唐]孟浩然
故人具鸡黍，邀我至田家。
绿树村边合，青山郭外斜。
开轩面场圃，把酒话桑麻。
待到重阳日，还来就菊花。',11,101,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=102) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地二·日积月累（爱国）',N'捐躯赴国难，视死忽如归。——曹植
祖宗疆土，当以死守，不可以尺寸与人。——李纲
位卑未敢忘忧国。——陆游',11,102,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=103) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地三·日积月累（春日）',N'春日　[宋]朱熹
胜日寻芳泗水滨，无边光景一时新。
等闲识得东风面，万紫千红总是春。',11,103,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=104) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地四·日积月累（回乡偶书）',N'回乡偶书　[唐]贺知章
少小离家老大回，乡音无改鬓毛衰。
儿童相见不相识，笑问客从何处来。',11,104,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=105) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地六·日积月累（五行五谷）',N'五行：金、木、水、火、土。
五谷：稻、麦、黍、菽、稷。
五音：宫、商、角、徵、羽。
五彩：黄、青、赤、白、黑。',11,105,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=106) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地七·日积月累（艺术成语）',N'高山流水　天籁之音　余音绕梁　黄钟大吕
轻歌曼舞　行云流水　巧夺天工　惟妙惟肖
画龙点睛　笔走龙蛇　妙笔生花　栩栩如生',11,106,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=11 and Tlesson=107) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地八·日积月累（鲁迅名言）',N'无情未必真豪杰，怜子如何不丈夫。——《答客诮》
其实地上本没有路，走的人多了，也便成了路。——《故乡》
唯有民魂是值得宝贵的，唯有他发扬起来，中国才有真进步。——《学界的三魂》
我们从古以来，就有埋头苦干的人，有拼命硬干的人，有为民请命的人，有舍身求法的人……这就是中国的脊梁。——《中国人失掉自信力了吗》',11,107,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=1) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'北京的春节',N'除夕真热闹。家家赶做年菜，到处是酒肉的香味。男女老少都穿起新衣，门外贴上了红红的对联，屋里贴好了各色的年画。除夕夜家家灯火通宵，不许间断，鞭炮声日夜不绝。',12,1,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=2) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'腊八粥',N'初学喊爸爸的小孩子，会出门叫洋车了的大孩子，嘴巴上长了许多白胡子的老孩子，提到腊八粥，谁不是嘴里就立时生出一种甜甜的腻腻的感觉呢。把小米、饭豆、枣、栗、白糖、花生仁合拢来，糊糊涂涂煮成一锅，让它在锅中叹气似的沸腾着，单看它那叹气样儿，闻闻那种香味，就够咽三口以上的唾沫了。',12,2,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=3) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'寒食　[唐]韩翃
春城无处不飞花，寒食东风御柳斜。
日暮汉宫传蜡烛，轻烟散入五侯家。

迢迢牵牛星　《古诗十九首》
迢迢牵牛星，皎皎河汉女。
纤纤擢素手，札札弄机杼。
终日不成章，泣涕零如雨。
河汉清且浅，相去复几许。
盈盈一水间，脉脉不得语。

十五夜望月　[唐]王建
中庭地白树栖鸦，冷露无声湿桂花。
今夜月明人尽望，不知秋思落谁家。',12,3,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=5) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'鲁滨逊漂流记（节选）',N'我感到自己前景暗淡。因为，我被凶猛的风暴刮到这荒岛上，远离原定的航线，远离人类正常的贸易航道，相隔不知有多少海里。我大致估计了一下位置，至少是在巴巴多斯岛的附近。我完全与世隔绝，有的只是孤独、凄凉。但是，我既然不得不干这活儿，又有的是时间，有什么必要介意呢？',12,5,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=6) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'骑鹅旅行记（节选）',N'他费力地爬到了镜子跟前，一眼看到里面有一个小人儿，一个头戴尖顶帽、身穿皮裤的小人儿——他以前从未见过这样的怪人。他对着镜子做各种鬼脸，镜子里的小人儿也对着他做各种鬼脸。他揪自己的耳朵，镜子里的人也揪自己的耳朵。',12,6,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=7) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'汤姆·索亚历险记（节选）',N'汤姆躺在一张沙发上，身边围满了热切的听众。他给他们讲着这次精彩的历险过程，同时还夸张地吹嘘了一番。最后他又讲到自己怎样回去看望生病的哈克，以及他怎样被那家人收留，还说他现在过得很快乐。',12,7,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=8) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'匆匆',N'燕子去了，有再来的时候；杨柳枯了，有再青的时候；桃花谢了，有再开的时候。但是，聪明的，你告诉我，我们的日子为什么一去不复返呢？我不知道他们给了我多少日子，但我的手确乎是渐渐空虚了。在默默里算着，八千多日子已经从我手中溜去，像针尖上一滴水滴在大海里，我的日子滴在时间的流里，没有声音，也没有影子。我不禁头涔涔而泪潸潸了。洗手的时候，日子从水盆里过去；吃饭的时候，日子从饭碗里过去。',12,8,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=10) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'古诗三首',N'马诗　[唐]李贺
大漠沙如雪，燕山月似钩。
何当金络脑，快走踏清秋。

石灰吟　[明]于谦
千锤万凿出深山，烈火焚烧若等闲。
粉骨碎身浑不怕，要留清白在人间。

竹石　[清]郑燮
咬定青山不放松，立根原在破岩中。
千磨万击还坚劲，任尔东西南北风。',12,10,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=11) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'十六年前的回忆',N'父亲瞅了瞅我们，没对我们说一句话。他脸上的表情非常安定，非常沉着。他的心被一种伟大的力量占据着。这个力量就是他平日对我们讲的——他对于革命事业的信心。',12,11,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=14) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'文言文二则·学弈',N'弈秋，通国之善弈者也。使弈秋诲二人弈，其一人专心致志，惟弈秋之为听；一人虽听之，一心以为有鸿鹄将至，思援弓缴而射之。虽与之俱学，弗若之矣。为是其智弗若与？曰：非然也。',12,14,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=15) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'文言文二则·两小儿辩日',N'孔子东游，见两小儿辩斗，问其故。一儿曰：“我以日始出时去人近，而日中时远也。”一儿曰：“我以日初出远，而日中时近也。”一儿曰：“日初出大如车盖，及日中则如盘盂，此不为远者小而近者大乎？”一儿曰：“日初出沧沧凉凉，及其日中如探汤，此不为近者热而远者凉乎？”孔子不能决也。两小儿笑曰：“孰为汝多知乎？”',12,15,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=16) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'表里的生物',N'我那时以为凡能发出声音的，都是活的生物。早晨有鸟叫得很好听，夜里有狗吠得很怕人，夏天蝉在绿树上叫，秋晚有各种的虫在草丛中唱不同的歌曲。',12,16,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=17) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'真理诞生于一百个问号之后',N'纵观千百年来的科学技术发展史，那些在科学领域有所建树的人，都善于从细微的、司空见惯的现象中发现问题，不断发问，不断解决疑问，追根求源，最后把“？”拉直变成“！”，找到真理。',12,17,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=101) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地一·日积月累（长歌行）',N'长歌行　汉乐府
青青园中葵，朝露待日晞。
阳春布德泽，万物生光辉。
常恐秋节至，焜黄华叶衰。
百川东到海，何时复西归？
少壮不努力，老大徒伤悲！',12,101,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=102) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地二·日积月累（读书）',N'读书须用意，一字值千金。
莫道君行早，更有早行人。
听君一席话，胜读十年书。
路遥知马力，日久见人心。
近水知鱼性，近山识鸟音。',12,102,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=103) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地三·日积月累（名人名言）',N'正直是道德之本。——（埃及）迈哈福兹《平民史诗》
眼泪无法洗去痛苦。——（冰岛）拉克司内斯《冰岛之钟》
最深刻的真理是最简单、最朴素的道理。——（英国）莎士比亚',12,103,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=104) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地四·日积月累（格言）',N'有意栽花花不发，无心插柳柳成荫。
良药苦口利于病，忠言逆耳利于行。
树欲静而风不止，子欲养而亲不待。
常将有日思无日，莫把无时当有时。
书到用时方恨少，事非经过不知难。',12,104,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=12 and Tlesson=105) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'语文园地五·日积月累（变革）',N'穷则变，变则通，通则久。——《周易》
苟日新，日日新，又日新。——《礼记》
青，取之于蓝而青于蓝。——《荀子》
苟利于民，不必法古；苟周于事，不必循旧。——《淮南子》',12,105,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=13 and Tlesson=1) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'太阳是大家的',N'西边天上的朵朵白云，变成了红彤彤的晚霞，从东山上升起的太阳，到西山上就要落下！一天中太阳做了多少好事：她把金光往鲜花上洒，她把小树往高处拔；她陪着小朋友在海边戏水，看他们扬起欢乐的浪花……',13,1,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=13 and Tlesson=2) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'光辉岁月',N'钟声响起归家的讯号在他生命里彷佛带点唏嘘黑色肌肤给他的意义是一生奉献肤色斗争中年月把拥有变做失去疲倦的双眼带著期望今天只有残留的躯壳迎接光辉岁月风雨中抱紧自由一生经过彷徨的挣扎自信可改变未来问谁又能做到可否不分肤色的界线愿这土地里不分你我高低，缤纷色彩显出的美丽，是因它没有，分开每种色彩，年月把拥有变做失去，疲倦的双眼带著期望，今天只有残留的躯壳，迎接光辉岁月，风雨中抱紧自由，一生经过彷徨的挣扎，自信可改变未来。',13,2,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=13 and Tlesson=3) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'倔强',N'当我和世界不一样那就让我不一样，坚持对我来说就是以刚克刚，我如果对自己不行如果对自己说谎，即使你不原谅我也不能原谅，最美的愿望一定最疯狂，我就是我自己的神在我活的地方，我和我最后的倔强握紧双手绝对不放，下一站是不是天堂就算失望不能绝望，我和我骄傲的倔强我在风中大声的唱，这一次为自己疯狂就这一次我和我的倔强，对爱我的人别紧张我的固执很善良。',13,3,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=13 and Tlesson=4) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'飞得更高',N'生命就像一条大河，时而宁静时而疯狂，现实就像一把枷锁，把我捆住无法挣脱，这谜样的生活锋利如刀，一次次将我重伤，我知道我要的那种幸福，就在那片更高的天空，我要飞得更高飞得更高，狂风一样舞蹈挣脱怀抱，我要飞得更高飞得更高，翅膀卷起风暴心生呼啸，飞得更高。',13,4,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=13 and Tlesson=5) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'从头再来',N'昨天所有的荣誉，已变成遥远的回忆。勤勤苦苦已度过半生，今夜重又走入风雨。我不能随波浮沉，为了我致爱的亲人。再苦再难也要坚强，只为那些期待眼神。心若在梦就在，天地之间还有真爱。看成败人生豪迈，只不过是从头再来。',13,5,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=13 and Tlesson=6) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(0,11,N'太阳',N'有这么一个传说，古时候，天上有十个太阳，晒得地面寸草不生。人们热得受不了，就找一个箭法很好的人射掉九个，只留下一个，地面上才不那么热了。其实，太阳离我们有1.5亿公里远。到太阳上去，如果步行，日夜不停地走，差不多要走3500年；',13,6,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=13 and Tlesson=7) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'落花生',N'父亲说：“花生的好处很多，有一样最可贵：它的果实埋在地里，不像桃子、石榴、苹果那样，把鲜红嫩绿的果实高高地挂在枝头上，使人一见就生爱慕之心。你们看它矮矮地长在地上，等到成熟了，也不能立刻分辨出来它有没有果实，必须挖起来才知道。”',13,7,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=13 and Tlesson=8) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(0,11,N'少年中国说',N'故今日之责任，不在他人，而全在我少年。少年智则国智，少年富则国富，少年强则国强，少年独立则国独立，少年自由则国自由，少年进步则国进步，少年胜于欧洲则国胜于欧洲，少年雄于地球则国雄于地球。红日初升，其道大光。河出伏流，一泻汪洋。潜龙腾渊，鳞爪飞扬。乳虎啸谷，百兽震惶。鹰隼试翼，风尘翕张。奇花初胎，矞矞皇皇。干将发硎，有作其芒。天戴其苍，地履其黄。纵有千古，横有八荒。前途似海，来日方长。美哉，我少年中国，与天不老!',13,8,1,0)
IF NOT EXISTS(select 1 from Typer where Tlevel=13 and Tlesson=9) INSERT INTO Typer(Ttype,Tuse,Ttitle,Tcontent,Tlevel,Tlesson,Tstatus,Tcustom) VALUES(11,1,N'宝葫芦的秘密',N'不管张三也好，李四也好，一得到了这个宝葫芦，可就幸福极了，要什么有什么。张三想：“我要吃水蜜桃。”立刻就有一盘水蜜桃。李四希望有一条大花狗，马上就冒出了那么一条冲着他摇尾巴，舔他的手。',13,9,1,0)

-- ---------- Chinese（141 行） ----------
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=1) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'1 大青树下的小学',N'早晨，绒球花，汉族，鲜艳，服装，打扮，朗读，安静，停在，粗壮，影子',5,1,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=2) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'2 花的学校',N'落下，荒野，口笛，跳舞，狂欢，罚站，放假，互相，能够，双臂',5,2,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=3) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'3 不懂就要问',N'背诵，照例，圈出，段落，练习，糊里糊涂，吓呆，戒尺，厉声，清楚，详细，学问',5,3,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=4) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'4 古诗三首',N'寒山，石径，斜，白云，霜叶，赠送，刘景文，盖，菊残，君，橙，橘，萧萧，梧叶，促织，篱落',5,4,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=5) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'5 铺满金色巴掌的水泥道',N'铺满，水泥，放晴，明朗，亮晶晶，水洼，院墙，印着，图案，落叶，凌乱，增添，棕红色，小雨靴，愉快',5,5,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=6) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'6 秋天的雨',N'钥匙，清凉，温柔，留意，颜料，银杏，扇子，炎热，邮票，凉爽，田野，果树，菊花，气味，香甜，喇叭，松鼠，过冬',5,6,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=8) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'8 总也倒不了的老屋',N'窟窿，门板，准备，暴风雨，安心，主人，孵蛋，织网，抓虫，偶尔，故事',5,8,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=12) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'12 在牛肚子里旅行',N'旅行，蟋蟀，捉迷藏，草堆，偷偷，答应，卷到，拼命，大吃一惊，一骨碌，疼痛，贮藏，消化，悲哀，细嚼慢咽，知觉，蹭来蹭去，喷嚏',5,12,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=13) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'13 一块奶酪',N'奶酪，宣布，处罚，嘀咕，照样，争先恐后，偷懒，诱人，毅力，纪律，禁令，七上八下，牵挂，稍息，立正，齐步，草丛，犹豫',5,13,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=14) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'14 搭船的鸟',N'搭船，母亲，外祖父，船舱，雨点，船篷，蓑衣，摇着，彩色，翠绿，翅膀，蓝色，鹦鹉，漂亮，红色，长嘴，静悄悄，冲进，衔着，吞下',5,14,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=15) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'15 金色的草地',N'草地，蒲公英，盛开，金色，玩耍，一本正经，使劲，绒毛，假装，哈欠，引人注目，钓鱼，合拢，手掌，张开，合上，花瓣，喜爱',5,15,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=16) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'16 富饶的西沙群岛',N'富饶，风景优美，物产丰富，瑰丽无比，深蓝，淡青，浅绿，杏黄，交错，山崖，峡谷，珊瑚，绽开，鹿角，海参，蠕动，龙虾，披甲，威武，成群结队，条纹，红缨，扇子，飘飘摇摇，圆溜溜，鼓起，数不清，栖息，鸟蛋，肥料，祖祖辈辈',5,16,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=17) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'17 海滨小城',N'海滨，街道，尽头，浩瀚，机帆船，军舰，海鸥，云朵，朝阳，镀上，渔民，战士，沙滩，贝壳，理睬，寂寞，汽笛，船队，满载，银光闪闪，靠岸，喧闹，庭院，桉树，椰子树，橄榄树，凤凰树，亚热带，初夏，香味，笼罩，榕树，绿绒大伞，密不透风，石凳，沥青，细沙，咯吱，整洁',5,17,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=18) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'18 美丽的小兴安岭',N'东北，红松，白桦，栎树，几百里，绿色海洋，抽出，嫩绿，积雪，融化，汇成，小溪，淙淙，涨满，俯下，欣赏，葱葱茏茏，密密层层，严严实实，视线，浸在，乳白色，利剑，穿过，树梢，宿舍，盛开，苍翠，飞舞，酸甜可口，山葡萄，榛子，蘑菇，木耳，人参，名贵，药材，雪花，又松又软，没过，紫貂，黑熊，舔着，脚掌，松子，散步，景色诱人，宝库',5,18,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=20) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'20 古诗三首',N'天门，楚江，碧水，孤帆，潋滟，空蒙，西湖，西子，淡妆浓抹，洞庭，湖光，秋月，相和，潭面，未磨，青螺',5,20,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=21) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'21 大自然的声音',N'美妙，演奏，手风琴，翻动，歌手，呢喃细语，温柔，狂风，激动，合奏，雄伟，乐曲，威力，打击乐器，热闹，音乐会，滴滴答答，叮叮咚咚，汇聚，淙淙，潺潺，哗哗，汹涌澎湃，轻快，山中小曲，波澜壮阔，海洋大合唱，叽叽喳喳，唧哩哩，虫鸣，歌唱',5,21,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=22) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'22 读不完的大书',N'高远，广阔，浮云，游鱼，走兽，昆虫，花草树木，沉思，遐想，叽叽喳喳，蹦蹦跳跳，愉悦，老鹰，盘旋，展翅滑翔，猛扑，雄健勇猛，井然有序，对垒，忠贞，暑寒荣枯，千姿百态，长短，宽窄，梨树，桃树，橘子树，柚子树，鲜美，竹笋，细语，棕榈，挺拔，超凡脱俗，秋高气爽，倒映，境界，画册，奥秘，乐趣',5,22,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=24) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'24 司马光',N'庭院，登瓮，足跌，众皆，持石，击瓮，水迸，得活',5,24,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=25) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'25 灰雀',N'郊外，养病，散步，白桦树，胸脯，粉红，深红，跳动，婉转，歌唱，惹人喜爱，仰望，欢快，面包渣，谷粒，找遍，严寒，自言自语，肯定，欢蹦乱跳，诚实',5,25,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=26) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'26 手术台就是阵地',N'战斗，打响，气焰嚣张，挨了，消灭，反扑，激烈，伤员，火线，小庙，白求恩，手术，休息，眼球，血丝，炮弹，硝烟滚滚，弹片，淹没，镇定，镊子，敏捷，腹腔，取出，盘子，敌机，吼叫，爆炸，卫生部长，撤走，恳求，形势，转告，八路军，客人，瓦片，布帘，火苗，扑灭，担架队，转移，争分夺秒，连续',5,26,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=5 and Nlesson=27) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'27 一个粗瓷大碗',N'粗瓷大碗，陈列，军事博物馆，赵一曼，抗日联军，政治委员，感人，激烈，通讯员，挂包，搪瓷缸子，为难，高粱米饭，病号灶，野菜，草根，橡子面，充饥，乡亲，粮食，伤病员，沾过，不禁，炊事棚，盛了，野菜粥，炊事员，泪花，侦察，菜盆',5,27,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=1) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'1 古诗三首',N'融化，燕子，鸳鸯，惠崇，芦芽，河豚，三衢，梅子，黄鹂，泛尽，却山行，绿阴',6,1,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=2) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'2 燕子',N'乌黑，剪刀，活泼，轻风，洒落，赶集，光彩夺目，春光，偶尔，闲散，纤细，电线，聚拢，烂漫无比，伶俐可爱，生趣，旷亮无比，波光粼粼，横掠，圆晕，荡漾，飞倦，休憩，木杆，细线',6,2,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=3) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'3 荷花',N'清香，赶紧，荷花池，挨挨挤挤，碧绿，大圆盘，白荷花，冒出来，展开，花瓣儿，嫩黄色，小莲蓬，花骨朵儿，饱胀，破裂，姿势，一大幅，活画，了不起，仿佛，雪白，衣裳，翩翩起舞，随风飘动，舞蹈，停止，蜻蜓，好梦',6,3,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=4) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'4 昆虫备忘录',N'复眼，琢磨，灵敏，苍蝇，噌，花大姐，瓢虫，款款，黑绸衬裙，膜翅，顺顺溜溜，硬翅，严丝合缝，瓷漆，圆点，星点，蚜虫，益虫，马铃薯，独角仙，摔晕，甲壳，犀牛，霸王，隆福寺，泥制，蚂蚱，挂大扁儿，国画家，齐白石，王雪涛，形态，掌握，咯咯，桃红色，土蚂蚱，粗短，方头，黑斑，褐色，口水',6,4,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=5) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'5 守株待兔',N'耕者，田中有株，兔走触株，折颈而死，释其耒，守株，冀复得兔，不可复得，宋国笑',6,5,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=7) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'7 鹿角和鹿腿',N'丛林，漂亮，口渴，池塘，痛痛快快，倒映，影子，摆摆身子，匀称，精美别致，珊瑚，清风，波纹，撅起嘴，皱起眉头，配得上，抱怨，没精打采，脚步声，机灵，支起耳朵，猛一回头，逼近，犹豫，撒开长腿，灌木丛，蹦来跳去，凶猛，甩在后面，灰心丧气，树枝，挂住，猛扑，挣脱，拼命，小溪，喘气，狮口逃生',6,7,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=8) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'8 池子与河流',N'滚滚滔滔，货船，木筏，小划子，生涯，蜿蜒，行吟诗人，弹琴歌唱，安闲，柔软，鸭绒垫，操心，摇荡，无忧无虑，忙忙碌碌，推究哲理，清洁，遵循，安逸，源源不断，尊敬，遗忘，应验，淤塞，青苔，芦苇，枯干，衰退，磨灭，懒惰，一无所为',6,8,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=9) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'9 海底世界',N'波涛澎湃，宁静，风浪，阳光，深海，光线，闪烁，发光器官，深水鱼，窃窃私语，水中听音器，嗡嗡，啾啾，汪汪，打鼾，警报，活动方法，海参，肌肉，伸缩，爬行，梭子，攻击，乌贼，章鱼，喷水，反推力，迅速后退，贝类，巴在，免费，长途旅行，植物，差异，褐色，紫色，红色，单细胞海藻，显微镜，储量，稀有金属，景色奇异，物产丰富',6,9,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=11) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'11 小虾',N'葡萄架，一口缸，闲着，积了，空隙，漏下，洒落，圆镜，邻居，溪边，通体透明，玻璃，稍带，灰黑色，青苔，千年虾，荡来荡去，互相追逐，紧贴，缸壁，竹枝，蹦去，舞动，细长，钳子，一张一张，胡须，一翘一翘，眼珠子，一突一突，闲游，搏斗，猛烈，金鱼草，螺蛳，腹部，藏着，圆圆的卵',6,11,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=13) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'13 纸的发明',N'造纸术，发明，伟大贡献，祖先，创造文字，龟甲，兽骨，铸刻，青铜器，竹片，木片，绳子，一册书，笨重，携带，保存，学富五车，蚕丝，帛，轻便，价钱，普及，蚕茧，丝绵，篾席，薄片，考古学家，西汉时代，麻纸，粗糙，东汉时代，蔡伦，吸收，积累，改进，树皮，麻头，破布，旧渔网，剪碎，切断，浸在水里，捣烂，纸浆，捞出来，晒干，传承，朝鲜半岛，阿拉伯世界，欧洲，促进',6,13,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=14) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'14 赵州桥',N'赵县，洨河，世界闻名，石拱桥，安济桥，隋朝，石匠，李春，设计，参加，建造，雄伟，五十多米，九米多宽，石头砌成，桥墩，拱形，大桥洞，横跨，三十七米多宽，小桥洞，创举，冲击力，冲毁，重量，节省，石料，坚固，美观，石栏，栏板，雕刻，图案，相互缠绕，吐出，水花，飞龙，前爪，相互抵着，回首遥望，双龙戏珠，游动，活了一样，智慧，才干，宝贵，历史遗产',6,14,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=16) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'16 胡萝卜先生的长胡子',N'胡萝卜先生，胡子，发愁，浓密，刮胡子，匆匆忙忙，果酱面包，近视，漏刮，营养品，一步一步，一点一点，继续，街口，男孩，放风筝，线，短，屋顶，飘动，绳子，牢固，扯了扯，剪了一段，鸟太太，树底下，晾，尿布',6,16,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=17) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'17 我变成了一棵树',N'吃饭，树下，玩，嗓门，希望，变成，一棵树，痒痒的，低头，冒出来，鸟窝，三角形，正方形，长方形，圆形，椭圆形，菱形，跳起了舞，小白兔，小刺猬，小松鼠，小鸭子，小鳄鱼，小狐狸，弯下腰，轻轻一跳，轻轻一爬，咕噜噜，香喷喷，糖醋排骨，乌云，牛奶，打翻，松鼠，虫子，撒的尿，水珠，小馋猫，眨了一下眼睛，秘密',6,17,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=18) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'18 童年的水墨画',N'垂柳，溪水，梳妆，镜子，山溪，绿玉带，平静，人影，染绿，钓竿，红蜻蜓，扑腾，碎了，蹦跳，鱼儿，笑声，鸭群，扇动翅膀，拍水戏耍，小手，拨动，浪花，水葫芦，钻入水中，水花，银牙，松树，洗澡，清清爽爽，松针，雨珠，明明亮亮，蘑菇，斗笠，山花，欢叫，抖落，松林',6,18,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=19) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'19 肥皂泡',N'游戏，种类，最爱，吹肥皂泡，下雨，时节，廊子，阴雨，潮湿，破裂，碎肥皂，小木碗，和弄，溶化，竹笔套管，蘸，黏稠，肥皂水，慢慢，吹起，轻圆，网球大小，泡儿，轻轻地一提，软悠悠，飘游，扇子，扇送，很高很高，美丽，五色浮光，轻清透明，球面，乱转，玲珑娇软，小球，四散分飞，脆薄，长圆，颤巍巍，光影零乱，悬着心，仰着头，屏住呼吸，光丽，薄球，无声地散裂，洒到，眼睛里，揉出，眼泪，轻清脆丽，一串美丽，梦，圆满，自由，透明，扇子的轻风，送上天去，送过海去，挨着明月，渡过天河，跟着夕阳西去，轻悠悠，飘过大海，飞越山巅，低低地落下，熟睡，婴儿，头发上，快乐，骄傲，希望',6,19,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=22) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'22 火烧云',N'晚饭过后，火烧云，霞光，小孩子，脸红红，大白狗，红的，红公鸡，金的，黑母鸡，紫檀色，喂猪，老头儿，墙根，笑盈盈，小白猪，小金猪，乘凉，高寿，金胡子，西边，东边，红彤彤，着了火，变化极多，金灿灿，半紫半黄，半灰半百合色，葡萄灰，梨黄，茄子紫，说也说不出来，见也没见过，一匹马，马头向南，马尾向西，跪着，骑上，背，站起来，两三秒钟，腿伸开了，脖子，尾巴，模糊，一条大狗，凶猛，向前跑，好几条小狗，大狮子，庙门前，石头狮子，一模一样，蹲着，威武，镇静，一转眼，恍恍惚惚，揉一揉眼睛，沉静，爱好，下去',6,22,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=24) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'24 我们奇妙的世界',N'奇妙，有生命，天空的珍藏，清晨，太阳升起，粉红色，蔚蓝色，大火球，云彩，飞行，雕饰，形状，故事，又黑又重，噼噼啪啪，水洼，有趣的镜子，映射，落日余晖，变幻，金色，红色，紫色，黑夜降临，群星闪烁，千千万万支，极小，蜡烛，发光，大地的珍藏，植物生长，奇迹，极小的一粒种子，生根，发芽，开花，漂亮，水果诱人，圆润，鲜红色，樱桃，深紫色，李子，浅黄色，梨，夏日，大树下，乘凉，绿荫，秋天，金黄色，光辉，洒满，光芒，蝴蝶，张开，翅膀，翩翩起舞，鸟儿，建造，房子，衔着泥土，振翅飞翔，秋风，劲吹，树枝颤动，树叶飘落，冬天，房檐，冰柱，锋利，刀剑，闪耀，积雪融化，小水滴，珍珠，仔细，观察，寻找，极普通，卵石，三桅小船，模型，颜色各异，羽毛，无穷',6,24,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=25) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'25 慢性子裁缝和急性子顾客',N'冬天，裁缝店，顾客，一卷布料，棉袄，三家，秋天，夏天，耐心，第三位师傅，开春，交货，等不及，性子最急，取衣服，蹭的一下，跳起来，最后一家，手法，骄傲，明年的冬天，惊讶，张大嘴巴，慢性子，不紧不慢，量尺寸，干活儿，速度，整整一个冬天，直跺脚，三天以后，袖子，按顺序，身子，夹袄，薄，短袖衬衫，春装，转身就走，布料，穿针引线，缝一针，喝口茶，直冒汗，忍不住，剪了，随便，帽子，傍晚，一把抓过，戴，头顶，说不出话来，帽檐',6,25,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=26) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'26 漏',N'一户人家，老公公，老婆婆，黑脊背，白胸脯，小胖驴，老虎，贼，嘴馋，手痒，蒙蒙小雨，爪，墙壁，屋顶，窟窿，驴圈，里屋，大气都不敢出，翻山越岭，走南闯北，浑身发抖，腿脚发软，脚下一滑，扑通，摔到，虎背，撒腿，往外跑，昏头转向，毛乎乎，拼命，抱住，虎脖子，筋都快断了，骨头架都快散了，歪脖老树，像胶一样，粘住，蹭下来，逃命，旋风一样，蹿上去，顺势一纵，甩掉，不甘心，转身往回走，又冷又饿，下树，黑东西，树梢，咔嚓，树枝断了，倒栽葱，顺着山坡往下滚，天上掉下，逃跑，腿一软，炕头，滴答，抬头，漏雨',6,26,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=6 and Nlesson=27) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'27 枣核',N'山脚下，村庄，一户人家，夫妻，勤勤恳恳，不称心，四十多岁，孩子，枣核那么大，心满意足，生，取名叫，勤快，帮着，干活，上山砍柴，力气，比大人，旱灾，庄稼，枯死，官府，救济，逼着，交粮食，抓去坐牢，县衙门口，县太爷，小人儿，粮仓，肩膀，揪住耳朵，放人，免了，乡亲们，小英雄，快快活活',6,27,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=1) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'1 观潮',N'奇观，农历，据说，大堤，宽阔，笼罩，屹立，人山人海，昂首东望，闷雷，人声鼎沸，风平浪静，水天相接，白线，沸腾，横贯，白浪翻滚，水墙，齐头并进，浩浩荡荡，山崩地裂，霎时，余波，风号浪吼，恢复',7,1,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=2) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'2 走月亮',N'洱海，淘洗，柔和，点苍山，大青树，坑坑洼洼，鹅卵石，小水塘，花瓣，庄稼，风俗，泼剌，汩汩，浇灌，稻穗，镀亮，田埂，闪闪烁烁',7,2,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=3) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'3 现代诗二首',N'归巢，斜阳，芦苇，红颜，剪秋罗，霸占，滴溜溜，偷渡，青峰',7,3,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=4) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'4 繁星',N'繁星，密密麻麻，静寂，星群密布，微小，光明，无处不在，半明半昧，摇摇欲坠，模糊，萤火虫，柔和，梦幻，眨眼，怀抱，沉睡',7,4,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=5) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'5 一个豆荚里的五粒豆',N'暖洋洋，舒适，黑暗，僵硬，预感，揭晓，玩具枪，子弹，广大，身份，相称，滚，顶楼，青苔，裂缝，囚犯，穷苦，强壮，生活费，温和，愉快，探出头，小花园，暖和气，愉快想象，盘绕，盛开，粉红色，豌豆花，柔嫩，节日，水笕，鸽子，脏水，爆裂，洋溢，健康，光彩，注视',7,5,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=7) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'7 田忌赛马',N'赏识，门客，引荐，约定，赛马，出场，顺序，胜两场，输一场',7,7,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=9) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'9 古诗三首',N'残阳，瑟瑟，可怜，真珠，庐山，横看，侧成，远近高低，不识，只缘，身在此山中，梅雪，争春，未肯降，骚人，阁笔，费评章，逊，输，一段香',7,9,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=11) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'11 蟋蟀的住宅',N'住宅，出名，唱歌，隐蔽所，藏身，不费工夫，弃去，毫不可惜，随遇而安，慎重，选择住址，排水优良，温和阳光，现成洞穴，舒服，一点儿一点儿，挖掘，大厅，卧室，才能，工具，专家，柔弱，劳动成果，惊奇，儿童时代，笼子，菜叶，研究，搜索，巢穴，朝着阳光，堤岸，青草丛，倾斜，隧道，骤雨，弯弯曲曲，九寸深，一指宽，出口，一丛草，半掩，像一座门，嫩草，微斜，门口，耙扫，平坦，平台，安静，弹琴，内部，布置，墙壁，光滑，粗糙，修理平整，简朴，清洁，干燥，卫生，伟大工程，十月，初寒，前足，扒土，钳子似的大颚，土块，强有力的后足，踏地，后腿，两排锯，泥土，倾斜地铺开，疲劳，未完工，家门口，触须，轻微，摆动，不耐烦，重要部分，两寸深，宽敞，整修，变冷，增长，加深加阔，抛出',7,11,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=12) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'12 盘古开天地',N'宇宙，混沌，大鸡蛋，巨人，一万八千年，黑乎乎，翻身，咔嚓，裂开，一丝微光，斧头，劈过去，巨响，轻而清，缓缓上升，重而浊，慢慢下降，头顶天，脚踏地，升高一丈，加厚一丈，巍峨，柱子，撑在，合拢，精疲力竭，倒下，气息，四季的风，飘动的云，声音，隆隆的雷声，左眼，太阳，右眼，月亮，四肢，躯干，四极，五方的名山，血液，奔流不息，江河，汗毛，茂盛，花草树木，汗水，滋润万物，雨露，老祖宗，创造',7,12,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=18) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'18 长城',N'崇山峻岭，蜿蜒盘旋，山海关，嘉峪关，一万三千多里，八达岭，高大坚固，条石，城砖，方砖，平整，很宽的马路，并行，外沿，两米多高，成排的垛子，瞭望口，射口，城台，屯兵，堡垒，打仗，互相呼应，踏着，扶着，很自然地想起，劳动人民，数不清，一块有两三千斤重，火车，汽车，起重机，无数的肩膀无数的手，一步一步，陡峭的山岭，血汗，智慧，凝结，前不见头后不见尾，万里长城，气魄雄伟，世界历史，伟大奇迹',7,18,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=19) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'19 颐和园',N'美丽的大公园，大门，大殿，有名，长廊，绿漆，柱子，红漆，栏杆，一眼望不到头，七百多米长，二百七十三间，横槛，五彩的画，人物，花草，风景，几千幅画，花木，昆明湖，神清气爽，万寿山脚下，八角宝塔形，三层建筑，耸立，半山腰，黄色琉璃瓦，闪闪发光，佛香阁，金碧辉煌，排云殿，葱郁的树丛，掩映，朱红宫墙，像一面镜子，绿得像一块碧玉，游船，画舫，慢慢地滑过，不留一点儿痕迹，向东远眺，隐隐约约，古老的城楼，白塔，堤岸，式样不同的石桥，数不清的垂柳，湖中心，小岛，一片葱绿，宫殿的一角，十七孔桥，桥栏杆，上百根石柱，雕刻，小狮子，姿态不一，说也说不尽，细细游赏',7,19,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=7 and Nlesson=21) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'21 古诗三首',N'出塞，秦时明月，汉时关，万里长征，人未还，但使，龙城飞将，不教，胡马，度阴山，凉州词，葡萄美酒，夜光杯，欲饮，琵琶，马上催，醉卧沙场，古来征战，几人回，夏日绝句，人杰，鬼雄，项羽，不肯过江东',7,21,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=1) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'1 古诗词三首',N'杂草，稀疏，蜻蜓，蝴蝶，宿舍，老翁，剥削，耍赖，鸟笼，篱落，疏疏，一径深，树头新绿，未成阴，急走，黄蝶，菜花，茅檐，溪上，青青草，醉里，吴音，相媚好，白发，翁媪，大儿，锄豆，溪东，中儿，织鸡笼，最喜，小儿，亡赖，溪头，卧剥，莲蓬',8,1,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=2) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'2 乡下人家',N'屋檐，构成，装饰，凤仙，顺序，华丽，独特，照例，率领，踏步，倘若，和谐，催眠曲，甜蜜，梦乡，觅食，绘成，寄住',8,2,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=3) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'3 天窗',N'慰藉，扫荡，威力，锐利，河滩，帐子，闪烁，奇幻，蝙蝠，霸气，猫头鹰，复杂',8,3,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=5) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'5 琥珀',N'怒吼，松脂，拂拭，灰尘，美餐，晌午，热辣辣，淹没，挣扎，成千上万，冲刷，断绝，推测，详细，情形，黏稠，前俯后仰，包裹，澎湃，赤着脚，透明，毫毛，圆环，远古时代',8,5,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=6) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'6 飞向蓝天的恐龙',N'恐龙，笨重，迟钝，鸽子，凌空，根据，末期，描绘，隧道，形态，膨大，前肢，具备，开辟，脱离，头颅，羽翼，翱翔，毫不相干，五彩斑斓',8,6,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=7) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'7 纳米技术就在我们身边',N'纳米，无能为力，拥有，冰箱，功能，蔬菜，材料，钢铁，隐形，健康，细胞，疾病，预防，病灶，需要，深刻，除臭，低碳',8,7,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=9) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'9 短诗三首',N'繁星，藤萝，波涛，漫灭，膝盖，躲避，巢里，思潮，清响，风雨，怀里',8,9,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=10) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'10 绿',N'墨绿，嫩绿，集中，交叉，教练，指挥，整齐，节拍，按着，重叠，静静地，突然，放开，挤在一起',8,10,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=11) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'11 白桦',N'白桦，毛茸茸，潇洒，朦胧，寂静，朝霞，雪花，树枝，花穗，流苏，银色，光华，玉立',8,11,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=13) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'13 猫',N'呼唤，响动，尽职，屏息，稿纸，梅花，解闷，勇猛，满月，淘气，无忧无虑，生气勃勃，丰富多腔，遭殃，古怪，任凭，性格，贪玩，的确，暖和，开辟，跌倒，撞疼，枝折花落',8,13,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=14) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'14 母鸡',N'讨厌，理由，心事，反抗，忠厚，毒手，成绩，警戒，预备，汤圆，凄惨，慈爱，勇敢，辛苦，负责，孵出，歪着头，挺着身，欺侮，可恶，趁其不备，狠狠',8,14,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=15) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'15 白鹅',N'即将，姿态，高傲，狂吠，局促，京剧，一丝不苟，譬如，侍候，饭馆，附近，脾气，敏捷，空空如也，昂首，供养，从容不迫，颇负盛名，看家，叫嚣，厉声呵斥，引吭大叫，步调从容，大模大样，三板一眼，左顾右盼，局促不安，毫不相让',8,15,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=18) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'18 小英雄雨来（节选）',N'行囊，恭敬，勤奋，博学，贫穷，重逢，士卒，磨炼，还乡河，芦苇，芦花，苇絮，飘飘悠悠，柔软，芦花村，光屁股，钻上钻下，藏猫猫，狗刨，立浮，仰浮，脸朝天，不沉底，小肚皮，耍水，黝黑发亮，笤帚，撒腿，小泥鳅，光溜溜，扑通，扎进，水圈，发愣，小脑袋，抖着头上的水，抹一下，吹着气，夜校，豆腐房，青布裤褂，胖胖的，剪着短发，嗡嗡嗡嗡，哗啦哗啦，翻课本，土纸油印，软鼓囊囊，揉坏，红布，书皮，歪歪斜斜，放在腿上，斜着身子，用手指点着，黑板，我们是中国人，我们爱自己的祖国，齐声，轻轻地念',8,18,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=19) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'19 我们家的男子汉',N'男子汉，姐姐，安徽，照看，爽气，保姆，量很多，范围很广，滋味，嘴馋，青菜，乐趣，小笼包子，耐心，三刻钟，编儿歌，谜语，大拇指，专心，嘴唇，翘了起来，少林寺，风靡全国，醉拳，恍惚，入迷，向往，和尚，吃荤，肉汤拌饭，棒冰，冰激凌，雪糕，抱歉，独立，要求，牵着手，撩着衣角，刚出壳的小鸡，买票，检票，进站，上车，橘子水，汽水，冰砖，问路，问时间，高兴得脸都红了，勇敢，两周岁，大病，高烧不退，护士，打针，一声不哭，安慰，哭闹，小朋友，夸，渐渐长大，回安徽，送，火车，车门口，挥手，一动不动，泪光，忍着，眼泪掉下来，男孩子，男人',8,19,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=8 and Nlesson=21) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'21 古诗三首',N'芙蓉楼，辛渐，寒雨连江，夜入吴，平明，送客，楚山孤，洛阳，亲友，如相问，一片冰心，玉壶，塞下曲，月黑，雁飞高，单于，夜遁逃，轻骑，逐，大雪，弓刀，墨梅，洗砚池头，朵朵花开，淡墨痕，好颜色，清气，满乾坤',8,21,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=1) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'1 白鹭',N'精巧，配合，身段，适宜，白鹤，嫌弃，镜匣，恩惠，铿锵，寻常',9,1,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=2) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'2 落花生',N'吩咐，茅亭，榨油，爱慕，体面，浇水，成熟，便宜',9,2,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=3) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'3 桂花雨',N'桂花，懂得，糕饼，完整，尤其，欣赏，沉浸，缠着，箩筐',9,3,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=4) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'4 珍珠鸟',N'舒适，温暖，茂盛，隐约，熟悉，娇嫩，陪伴，眸子',9,4,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=5) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'5 搭石',N'汛期，山洪，暴发，猛涨，间隔，懒惰，平衡，清波漾漾，理所当然',9,5,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=6) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'6 将相和',N'召集，大臣，商议，勇敢，允诺，典礼，拒绝，抵御，推辞，侮辱，负荆请罪，同心协力',9,6,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=7) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'7 什么比猎豹的速度更快',N'猎豹，鸵鸟，冠军，俯冲，浩瀚，挣脱，按照',9,7,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=8) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'8 冀中的地道战',N'侵略，堡垒，扫荡，封锁，隐蔽，陷坑，拐弯，迷惑，孑口，无穷无尽',9,8,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=9) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'9 猎人海力布',N'酬谢，僵硬，叮嘱，崩塌，迟延，后悔，扶助，悲痛',9,9,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=10) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'10 牛郎织女（一）',N'嫂子，剩饭，稀罕，纱衣，落脚，耽误，笑嘻嘻',9,10,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=11) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'11 牛郎织女（二）',N'节俭，富丽堂皇，衰老，珊瑚，恼怒，糟蹋',9,11,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=12) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'12 古诗三首',N'家祭，乃翁，西湖，歌舞，几时休，暖风，游人，汴州，九州，生气，风雷，万马齐喑，天公，抖擞，不拘一格',9,12,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=13) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'13 少年中国说（节选）',N'泻出，潜龙，鳞爪，矫健，干将，奇花初胎，地履其黄，前途似海，来日方长',9,13,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=14) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'14 圆明园的毁灭',N'估量，损失，殿堂，景观，宏伟，销毁，灰烬，举世闻名，众星拱月，玲珑剔透，天南海北',9,14,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=15) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'15 小岛',N'牙龈，溃烂，绿油油，纳闷，推广，筷子',9,15,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=16) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'16 太阳',N'摄氏度，繁殖，蔬菜，煤炭，粮食，治疗，杀菌，水滴',9,16,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=18) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'18 慈母情深',N'缝纫机，抖擞，颓败，扫视，忙碌，耽误，攥着，脊背，龟裂，失魂落魄，震耳欲聋',9,18,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=19) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'19 父爱之舟',N'茧子，枇杷，粜稻，撩起，偏僻，委屈，枕边，庙会，恍恍惚惚',9,19,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=20) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'20 “精彩极了”和“糟糕透了”',N'腼腆，誊写，餐桌，出版，皱眉，谨慎，糟糕，迫不及待',9,20,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=21) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'21 古诗词三首',N'竹喧，浣女，莲动，渔舟，枫桥，愁眠，姑苏，山寺，榆关，那畔，千帐灯，风一更，雪一更，聒碎',9,21,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=22) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'22 四季之美',N'黎明，红晕，漆黑，愈发，心旷神怡，凛冽，闲逸，和谐',9,22,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=23) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'23 鸟的天堂',N'桨，榕树，纠正，缝隙，簇，抛，颤动，应接不暇',9,23,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=24) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'24 月迹',N'款款，玉玉的，粗粗的，疏疏的，累累的，面面相觑，锨刃儿',9,24,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=25) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'25 古人谈读书',N'敏而好学，不耻下问，默而识之，诲人不倦，诵读，谓之，急迫，焉得，心眼既不专一',9,25,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=26) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'26 忆读书',N'一知半解，津津有味，栩栩如生，索然无味，无病呻吟，朦胧，质朴，刊物',9,26,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=9 and Nlesson=27) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'27 我的“长生果”',N'过瘾，报偿，酵母，皎洁，赞誉，磁石',9,27,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=1) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'1 古诗三首',N'昼夜，耘田，供献，桑树，稚子，涟漪，榆树，短笛',10,1,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=2) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'2 祖父的园子',N'蝴蝶，蜻蜓，蚂蚱，倭瓜，瞎闹，铲地，睡觉，樱桃，承认，拴住，相貌，圆滚滚，明晃晃，不可胜数，一声不响',10,2,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=4) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'4 梅花魂',N'冷艳，幽芳，腮边，辉煌，梳理，骚扰，手绢，气节，团圆，眷恋，银装素裹，颠沛流离',10,4,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=5) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'5 草船借箭',N'妒忌，曹营，都督，委派，鲁肃，私自，调度，水寨，擂鼓，呐喊，神机妙算，同心协力',10,5,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=6) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'6 景阳冈',N'官府，店铺，但凡，印信，驿站，店家，客舍，筛酒，榜文，请勿自误，踉踉跄跄',10,6,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=7) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'7 猴王出世',N'迸裂，獐鹿，猕猿，瞑目，石窍，石碣，镌着，抓耳挠腮',10,7,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=9) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'9 古诗三首',N'从军行，暗雪山，玉门关，遗民，胡尘，泪尽，王师，漫卷诗书，青春作伴',10,9,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=10) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'10 青山处处埋忠骨',N'拟定，倾注，无限，踌躇，黯然，眷恋，奔赴，特殊',10,10,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=11) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'11 军神',N'诊所，审视，职员，施行，清醒，颤抖，崭新，慈祥，由衷，堪称，一声不吭',10,11,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=12) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'12 清贫',N'筹集，趣事，被俘，鞋袜，难看，抛掷，爆炸，过瘾',10,12,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=13) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'13 人物描写一组',N'跤，搂，仗着，手疾眼快，鞭，剃，腮，伤疤，挺脱，摔跤，喉咙，祖宗',10,13,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=14) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'14 刷子李',N'刷浆，师傅，包袱，透亮，清爽，衔接，搜索，神圣，威严，露馅儿，发怔，天衣无缝',10,14,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=15) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'15 自相矛盾',N'盾，誉之曰，吾盾之坚，物莫能陷也，弗能应也',10,15,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=16) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'16 田忌赛马',N'赏识，脚力，胸有成竹，摩拳擦掌，跃跃欲试，兴致勃勃，出谋划策',10,16,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=17) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'17 跳水',N'放肆，桅杆，吓唬，龇牙咧嘴，摇摇晃晃，心惊胆战',10,17,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=18) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'18 威尼斯的小艇',N'纵横交叉，操纵自如，手忙脚乱，沉寂，桥梁，静寂',10,18,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=19) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'19 牧场之国',N'仪态端庄，膘肥体壮，辽阔无垠，悠然自得，默默无言',10,19,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=20) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'20 金字塔',N'金字塔夕照，不可思议，熠熠发光，缝隙，泛滥',10,20,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=21) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'21 杨氏之子',N'梁国，诣，夫子，家禽，聪惠，设果',10,21,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=22) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'22 手指',N'拇指，搔痒，秽物，轧伤，纽扣，相貌，养尊处优，各有所长',10,22,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=10 and Nlesson=23) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'23 童年的发现',N'胚胎，祸患，滑翔，双臂，细胞，绞尽脑汁，情不自禁',10,23,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=1) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'1 草原',N'柔美，勾勒，境界，惊叹，低吟，奇丽，骏马，回味，洒脱，衣裳，疾驰，静寂，礼貌，拘束，回敬',11,1,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=2) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'2 丁香结',N'宅院，潇洒，幽雅，伏案，轻灵，浑浊，笨拙，参差，遮掩，文思，如同，何以，恰如，恍然，顺心',11,2,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=6) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'6 狼牙山五壮士',N'奋战，险要，沉着，全神贯注，崎岖，横七竖八，悬崖，斩钉截铁，热血沸腾，居高临下，粉身碎骨，眺望，昂首，豪迈，气壮山河',11,6,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=7) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'7 开国大典',N'政府，汇集，爆发，排山倒海，庄严，宣告，欢跃，雄壮，肃立，飘拂，完毕，检阅，率领',11,7,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=8) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'8 灯光',N'隐蔽，潜伏，前沿，伪装，枯黄，作为，摧毁，突击，搜索，蔓延，幸而，浓重，落空，忍耐，熄灭',11,8,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=9) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'9 竹节人',N'前功尽弃，威风凛凛，搏斗，疲倦，别出心裁，技高一筹，得意扬扬，观摩，弄巧成拙，知趣，大步流星，不禁，一无所获，念念有词，忘乎所以，心满意足',11,9,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=10) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'10 宇宙生命之谜',N'盛会，系统，猜测，尚未，分析，效应，轨道，表明，所谓，斑点，枯萎，干燥，沙漠',11,10,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=12) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'12 桥',N'黎明，狂奔，惊慌，跌跌撞撞，拥戴，清瘦，乱哄哄，沙哑，依次，放肆，队伍，呻吟，胸膛，吞没，猛然',11,12,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=13) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'13 穷人',N'风暴，心惊肉跳，勉强，抱怨，倾听，探望，照顾，张罗，仍旧，僵硬，自作自受，湿淋淋，糟糕，倒霉，忧虑',11,13,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=16) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'16 盼',N'斗篷，瓦蓝，衣柜，遮盖，闷雷，央求，心思，不声不响，逗引，张望，果真，甜丝丝，理直气壮，起劲',11,16,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=18) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'18 只有一个地球',N'眼帘，摇篮，渺小，资源，无私，节制，枯竭，毁坏，滥用，威胁，移居，指望，设想，目睹，造福',11,18,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=22) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'22 月光曲',N'街心，走动，和谐，清脆，单调，增加，神秘，轻易，入神，唯恐，恐怖，愉快，证实，蟋蟀',11,22,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=25) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'25 少年闰土',N'一望无际，其间，尽力，郑重，讲究，以及，允许，明晃晃，可见，无端，伶俐，潮汛，往常',11,25,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=11 and Nlesson=26) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'26 好的故事',N'昏沉，茅屋，荡漾，解散，退缩，边缘，瘦削，浮动，骤然，陡然，何尝',11,26,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=12 and Nlesson=1) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'1 北京的春节',N'热情，风筝，万象更新，鞭炮，眨眼，通宵，间断，万不得已，截然，燃放，亲戚，小贩，摆摊儿，彼此，贺年，骆驼，恰好，一律，彩绘，分外',12,1,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=12 and Nlesson=2) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'2 腊八粥',N'感觉，沸腾，何况，搅和，资格，可靠，罢了，要不然，猜想，肿胀，惊异，总之，染缸，解释，筷子，浪漫，奈何',12,2,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=12 and Nlesson=5) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'5 鲁滨逊漂流记（节选）',N'流落，凄凉，防御，寂寞，宴会，恐惧，倒霉，忧伤，书籍，缺乏，处境，理智，控制，心平气和，抛弃，重见天日，抵抗，侵袭，倾覆，宽慰，深重，困境，焉知非福',12,5,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=12 and Nlesson=8) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'8 匆匆',N'确乎，空虚，不禁，挪移，觉察，叹息，徘徊，微风，何曾，游丝，赤裸裸',12,8,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=12 and Nlesson=9) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'9 那个星期天',N'明媚，时光，拨弄，草丛，画报，翻箱倒柜，念念叨叨，停顿，晃动，耽搁，泡沫，沉郁，漫长，休止，惊惶，亲吻，依偎，挽回，荒凉',12,9,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=12 and Nlesson=11) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'11 十六年前的回忆',N'埋头，幼稚，含糊，避免，局势，严峻，轻易，尖锐，僻静，魔鬼，苦刑，冷笑，残暴，匪徒，法庭，安定，占据，会意，执行，过度',12,11,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=12 and Nlesson=12) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'12 为人民服务',N'革命，解放，彻底，利益，意义，剥削，压迫，批评，兴旺，五湖四海，目标，责任，牺牲，死得其所，制度，寄托，哀思',12,12,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=12 and Nlesson=15) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'15 真理诞生于一百个问号之后',N'真理，领域，建树，司空见惯，疑问，敏锐，提取，明显，无聊，不可思议，吻合，偶然，文献，证据，系统，整理，见微知著，灵感，机遇',12,15,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=12 and Nlesson=16) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'16 表里的生物',N'机器，钟楼，洪亮，街心，盲人，坚硬，清脆，单调，请求，加速，齿轮，唯恐，丑恶，证实，蟋蟀',12,16,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=13 and Nlesson=1) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'三年级语文词汇2-3',N'乌黑，活泼，春日，轻风，吹拂，洒落，赶集，聚拢，
形式，加入，春光，湖面，偶尔，闲散，纤细，荷花，
清香，圆盘，花瓣，莲蓬，破裂，姿势，眼前，本领，
仿佛，随风，飘动，舞蹈，停止',13,1,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=13 and Nlesson=2) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'汉字 · 自然与生活',N'阳光，春天，白云，大树，小鸟，河流，山川，海洋，
星星，月亮，花朵，森林，学校，朋友，快乐，成长，
勇气，希望，认真，合作',13,2,1,0)
IF NOT EXISTS(select 1 from Chinese where Nlevel=13 and Nlesson=3) INSERT INTO Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom) VALUES(N'汉字 · 四字词语',N'春暖花开，鸟语花香，山清水秀，一心一意，五颜六色，
勤学好问，团结合作，日积月累，坚持不懈，丰富多彩，
井井有条，生机勃勃',13,3,1,0)
