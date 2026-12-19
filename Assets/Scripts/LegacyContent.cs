using System.Collections.Generic;

public static class LegacyContent
{
	public static readonly string[] GalleryTitles = new string[10] { "《无题·编号已丢失》", "《蓝色时期的第三天》", "《给甲方的一封信》", "《留白与欠款》", "《消费主义练习曲》", "《我称之为构图》", "《边缘的第三种可能》", "《关于把颜料用完这件事》", "《未完成的自信》", "《一块被误解的色块》" };

	public static readonly string[] GalleryComments = new string[10] { "这是对后现代消费主义的无声抗议，艺术家用断裂的色块宣告了绘画的死亡。", "画面呈现出一种近乎粗暴的诚实，仿佛作者在画到一半时决定不再解释。", "在构图的混乱背后，隐藏着对资本市场极其精准的讽刺——只是没人看得出来。", "色彩关系令人不安，这种不安本身，就是作品最昂贵的部分。", "艺术家拒绝提供意义，也拒绝提供退路，观者只能在色块之间自行编造。", "这是一次成功的失败：它证明了你不需要会画画，也能进入当代艺术史。", "画面右上角那一块，被策展人称为“本世纪最沉默的呐喊”。", "作品以极低的成本完成了对崇高的挪用，属于典型的“昂贵地廉价”。", "它像一场没有邀请函的开幕酒会，热闹、空洞、且令人上瘾。", "若你在这幅画前停留超过十秒，恭喜你，你已经成为了作品的一部分。" };

	public static List<LegacyEvent> Events()
	{
		List<LegacyEvent> list = new List<LegacyEvent>();
		list.Add(new LegacyEvent("evt_01", "包租婆", "这个月的房租还没着落", "你画室的灯还亮着，钱却迟迟不到。包租婆在门口敲了三次，最后留下一句：“艺术不能当饭吃，但可以拿来抵房租。”", (GameState s) => s.Money < 500, new EventOption("老实交租（-100 金钱）", delegate(GameController g)
		{
			g.Pay(100);
		}), new EventOption("装死拖到下个月（风险 +10）", delegate(GameController g)
		{
			g.AddRisk(10);
		})));
		list.Add(new LegacyEvent("evt_02", "神秘假画贩子", "兄弟，发大财的机会", "别傻画了！听我的，自己画大部分，最拿手的地方让学生画，故意漏点破绽。我拿去代销，按月给你固定费用，全国到处撒网。别人骂你造假？那叫引起大众讨论，提高知名度！", (GameState s) => s.Money >= 100, new EventOption("干了！黑化第一步（-100 金钱，库存 +3，风险 +10）", delegate(GameController g)
		{
			if (g.Pay(100))
			{
				g.State.Inventory += 3;
				g.AddRisk(10);
				g.AdjustRep("dealer", 5);
			}
		}), new EventOption("先观望，不做这票", delegate(GameController g)
		{
			g.AdjustRep("dealer", -2);
		})));
		list.Add(new LegacyEvent("evt_03", "自媒体小王", "十万加吹捧套餐，先到先得", "小王说，他能把你吹成“被资本耽误的遗珠”。你只要出钱，他负责把故事编圆，顺便删掉所有说你画得难看的评论。", (GameState s) => s.Money >= 500, new EventOption("花 500 买吹捧（媒体 +15，名气 +10）", delegate(GameController g)
		{
			if (g.Pay(500))
			{
				g.State.AddFame(10);
				g.AdjustRep("media", 15);
			}
		}), new EventOption("拒绝，靠自己慢慢熬（媒体 -2）", delegate(GameController g)
		{
			g.AdjustRep("media", -2);
		})));
		list.Add(new LegacyEvent("evt_04", "野鸡峰会组委会", "红毯位限量，错过再等一年", "亚洲当代艺术新锐峰会诚邀你出席。门票三千，红毯照另算。主办方保证至少给你三张能发朋友圈的合影，以及一个可自定义头衔的胸牌。", (GameState s) => s.Money >= 300, new EventOption("买票刷脸（-300 金钱，名气 +15，媒体 +5）", delegate(GameController g)
		{
			if (g.Pay(300))
			{
				g.State.AddFame(15);
				g.AdjustRep("media", 5);
			}
		}), new EventOption("婉拒，在家画画", delegate(GameController g)
		{
			g.AdjustRep("traditional", 2);
		})));
		list.Add(new LegacyEvent("evt_05", "神秘画贩子", "现金收孤品，不留发票", "一个只留了“老 K”署名的人想打包收走你手上所有画。价格不错，全是现金，不开发票，不问来源，也不保证下次还来。", (GameState s) => s.Inventory > 0, new EventOption(delegate(GameState s)
		{
			int num6 = s.PaintingPrice(good: false);
			int num7 = s.PaintingPrice(good: true);
			return "全部出手（普通 " + s.Inventory + " 幅 ×¥" + num6.ToString("N0") + "、精品 " + s.InventoryGood + " 幅 ×¥" + num7.ToString("N0") + "，画贩 +8，学院 -3）";
		}, delegate(GameController g)
		{
			int num4 = g.State.PaintingPrice(good: false);
			int num5 = g.State.PaintingPrice(good: true);
			int amount2 = g.State.Inventory * num4 + g.State.InventoryGood * num5;
			g.RecordPaintings(g.State.Inventory, num4);
			g.RecordPaintings(g.State.InventoryGood, num5);
			g.GainMoney(amount2, "卖画");
			g.State.Inventory = 0;
			g.State.InventoryGood = 0;
			g.AdjustRep("dealer", 8);
			g.AdjustRep("traditional", -3);
		}), new EventOption("不卖，留作长线（画贩 -2）", delegate(GameController g)
		{
			g.AdjustRep("dealer", -2);
		})));
		list.Add(new LegacyEvent("evt_06", "画廊管理人", "画廊收画，走私人账", "画廊管理人说你的画“很有争议空间”。他愿意收，但要走私人账户，佣金照收，展览名单上你的名字会排在最后一行小字里。", (GameState s) => s.Money >= 2000 && s.Fame >= 20, new EventOption("花 2000 打点（名气 +20，媒体 +5，学院 -5）", delegate(GameController g)
		{
			if (g.Pay(2000))
			{
				g.State.AddFame(20);
				g.AdjustRep("media", 5);
				g.AdjustRep("traditional", -5);
			}
		}), new EventOption("拒绝，不做灰色交易", delegate(GameController g)
		{
			g.AdjustRep("traditional", 3);
		})));
		list.Add(new LegacyEvent("evt_07", "自媒体小王", "全网热搜矩阵已就绪", "小王带着十个账号回来，说今晚能让你的名字同时出现在财经、娱乐和情感板块。价格不贵，唯一风险是评论区可能有人问：“这谁？”", (GameState s) => s.Money >= 1000, new EventOption(delegate(GameState s)
		{
			int num2 = ((s.Stage == 0) ? 800 : ((s.Stage == 1) ? 2500 : 6000));
			int num3 = ((s.Stage == 0) ? 6 : ((s.Stage == 1) ? 10 : 16));
			return "花 " + num2 + " 全渠道铺量（媒体 +15，名气 +" + (num3 + 10) + "，风险 +" + s.RiskGain(5) + "）";
		}, delegate(GameController g)
		{
			int amount = ((g.State.Stage == 0) ? 800 : ((g.State.Stage == 1) ? 2500 : 6000));
			int num = ((g.State.Stage == 0) ? 6 : ((g.State.Stage == 1) ? 10 : 16));
			if (g.Pay(amount))
			{
				g.State.AddFame(num + 10);
				g.AdjustRep("media", 15);
				g.AddRisk(5);
			}
		}), new EventOption("低调一点，先不发", delegate
		{
		})));
		list.Add(new LegacyEvent("evt_08", "拍卖行黄牛", "王总，周六的拍卖会", "王总，周六的拍卖会。找临时工假装举牌举到 500 万，您看行吗？事后给群演每人发 200 块钱盒饭就行。", (GameState s) => s.Money >= 1000 && s.Inventory > 0, new EventOption((GameState s) => "安排托儿（-1000 金钱，画贩 +8，风险 +" + s.RiskGain(10) + "）", delegate(GameController g)
		{
			if (g.Pay(1000))
			{
				g.AdjustRep("dealer", 8);
				g.AddRisk(10);
			}
		}), new EventOption("太假了，拒绝", delegate
		{
		})));
		list.Add(new LegacyEvent("evt_09", "国际皇家艺术协会", "关于买头衔", "尊贵的副会长，只要 8000 块，您的名字就能和达芬奇放在同一个网页上。如果需要实体证书，再加 200 块顺丰包邮。", (GameState s) => s.Money >= 8000, new EventOption("买头衔（-8000 金钱，名气 +30，学院 -10）", delegate(GameController g)
		{
			if (g.Pay(8000))
			{
				g.State.AddFame(30);
				g.AdjustRep("traditional", -10);
			}
		}), new EventOption("加 200 顺丰包邮（-8200 金钱，名气 +32，学院 -10）", delegate(GameController g)
		{
			if (g.Pay(8200))
			{
				g.State.AddFame(32);
				g.AdjustRep("traditional", -10);
			}
		}), new EventOption("婉拒，不做冤大头", delegate(GameController g)
		{
			g.AdjustRep("traditional", 3);
		})));
		list.Add(new LegacyEvent("evt_10", "同行老周", "同行嘲讽：画坛不需要网红", "老周在圈内群里说你的画“像用美图秀秀做的”。这句话截图已经传了八个群。", (GameState s) => s.Fame >= 20, new EventOption("雇小号反击（-800 金钱，媒体 +10，名气 +5）", delegate(GameController g)
		{
			if (g.Pay(800))
			{
				g.State.AddFame(5);
				g.AdjustRep("media", 10);
			}
		}), new EventOption("假装没看见（学院 +2）", delegate(GameController g)
		{
			g.AdjustRep("traditional", 2);
		})));
		list.Add(new LegacyEvent("evt_11", "老教授", "老教授说教：年轻人要走正道", "老教授捧着保温杯，语重心长地说：“画可以卖不出去，但脊梁不能弯。”", (GameState s) => s.Day >= 2, new EventOption("虚心认错（学院 +5，风险 -5）", delegate(GameController g)
		{
			g.ReduceRisk(5);
			g.AdjustRep("traditional", 5);
		}), new EventOption("嘲讽他不懂市场（学院 -8，媒体 +3）", delegate(GameController g)
		{
			g.AdjustRep("traditional", -8);
			g.AdjustRep("media", 3);
		})));
		list.Add(new LegacyEvent("evt_12", "假画贩子", "刚出炉的古画，保老保真", "巷子里的贩子掀开大衣，露出几卷还带着新鲜颜料味的“明代手卷”。", (GameState s) => s.Money >= 500, new EventOption("买 3 幅加工画（-500 金钱，库存 +3，风险 +8）", delegate(GameController g)
		{
			if (g.Pay(500))
			{
				g.State.Inventory += 3;
				g.AddRisk(8);
			}
		}), new EventOption("不买，躲开", delegate
		{
		})));
		list.Add(new LegacyEvent("evt_13", "华尔街刘总", "这叫流动性！", "小王啊，画得好不好不重要。我左手两百万拍下你的画，右手抵押给银行换出一百五十万，拿去炒下一幅。循环往复，无本万利。只要你配合我，咱们把这破画变成投资资产！", (GameState s) => s.CanMakeMarket && s.Money >= 10000, new EventOption("刘总带带我！（+500000 金钱，+1000000 负债，风险 +30，资本 +15）", delegate(GameController g)
		{
			g.GainMoney(500000, "融资");
			g.State.Debt += 1000000;
			g.AddRisk(30);
			g.AdjustRep("finance", 15);
		}), new EventOption("这太危险了（名气 -10）", delegate(GameController g)
		{
			g.State.AddFame(-10);
		})));
		list.Add(new LegacyEvent("evt_14", "评估师老蔡", "我说值多少，就值多少", "评估师老蔡把烟一掐：“鉴定报告我签，评估价你说。市场信的是公章，不是画。”", (GameState s) => s.Money >= 20000 && s.Fame >= 80, new EventOption("花 20000 买高估值（名气 +40，资本 +10，风险 +15）", delegate(GameController g)
		{
			if (g.Pay(20000))
			{
				g.State.AddFame(40);
				g.AdjustRep("finance", 10);
				g.AddRisk(15);
			}
		}), new EventOption("拒绝，怕审计", delegate(GameController g)
		{
			g.AdjustRep("traditional", 2);
		})));
		list.Add(new LegacyEvent("evt_15", "银行经理", "借新还旧，永不落地", "银行经理递来新合同：“这笔钱还上一笔，资产继续升值，窟窿继续变大。只要故事没破，你就是稳健企业家。”", (GameState s) => s.Debt > 0, new EventOption("借新还旧（+200000 金钱，+220000 负债，风险 +20）", delegate(GameController g)
		{
			g.GainMoney(200000, "借新还旧");
			g.State.Debt += 220000;
			g.AddRisk(20);
		}), new EventOption("先不借了", delegate(GameController g)
		{
			g.AdjustRep("traditional", 2);
		})));
		list.Add(new LegacyEvent("evt_16", "金融刘总", "专属项目：切割资产包", "刘总递来一沓协议：“把画切成三百份，画还在你手里，钱已经可以再卖一轮。”", (GameState s) => s.Reputation.Finance >= 50, new EventOption("参与切割（+150000 金钱，+120000 负债，资本 +15，风险 +25）", delegate(GameController g)
		{
			g.GainMoney(150000, "切割");
			g.State.Debt += 120000;
			g.AdjustRep("finance", 15);
			g.AddRisk(25);
		}), new EventOption("拒绝，太危险了", delegate
		{
		})));
		list.Add(new LegacyEvent("evt_17", "韭菜维权群", "韭菜觉醒：我们要看底稿", "一群买家在维权群里@你，要求公开创作底稿、物流单和所谓的“源链”。有人开始众筹律师费。", (GameState s) => s.Fame >= 150 && s.Risk >= 40, new EventOption("退款息事宁人（-50000 金钱，风险 -30，学院 +10）", delegate(GameController g)
		{
			if (g.Pay(50000))
			{
				g.ReduceRisk(30);
				g.AdjustRep("traditional", 10);
			}
		}), new EventOption("不管，继续捂盘（风险 +20，名气 -10）", delegate(GameController g)
		{
			g.AddRisk(20);
			g.State.AddFame(-10);
		})));
		list.Add(new LegacyEvent("evt_18", "深度调查组", "深度调查：天才还是流水线？", "调查组已经拍到你工作室凌晨出货的车辆。这篇稿子一旦发出，就没有回头路了。", (GameState s) => s.Risk >= 70, new EventOption("花 50000 买断稿子（风险 -30，媒体 -10）", delegate(GameController g)
		{
			if (g.Pay(50000))
			{
				g.ReduceRisk(30);
				g.AdjustRep("media", -10);
			}
		}), new EventOption("硬扛到底（风险 +10）", delegate(GameController g)
		{
			g.AddRisk(10);
		})));
		list.Add(new LegacyEvent("evt_19", "系统警报", "名字被冠在了别人的画上", "惊了！你的名字被冠在别人的画上冒名卖出了高价！赶紧花 20000 块搞个‘源链’版权登记和低清图片展示，以防假画砸了你的盘！", (GameState s) => s.Fame >= 120, new EventOption("破财消灾，搞防伪！（-20000 金钱，风险 -15）", delegate(GameController g)
		{
			if (g.Pay(20000))
			{
				g.ReduceRisk(15);
			}
		}), new EventOption("不管了，继续捞钱！（风险 +25）", delegate(GameController g)
		{
			g.AddRisk(25);
		})));
		list.Add(new LegacyEvent("evt_20", "地下钱庄", "最后的疯狂", "评估师那边搞定了吧？把画切成 300 份，卖给那些想发财的暴发户和倒爷。只要能骗到下一个接盘侠，咱们就是无本万利！", (GameState s) => s.Risk >= 80 && s.Money >= 100000, new EventOption("最后割一把（+300000 金钱，+400000 负债，资本 +10，风险 +20）", delegate(GameController g)
		{
			g.GainMoney(300000, "最后收割");
			g.State.Debt += 400000;
			g.AdjustRep("finance", 10);
			g.AddRisk(20);
		}), new EventOption("收手，风险太大", delegate
		{
		})));
		list.Add(new LegacyEvent("evt_21", "韭菜代表律师", "集体诉讼函已送达", "律师函写得很有文化：“被告以流动性之名，行击鼓传花之实。”随函附上三百个原告的身份证复印件。", (GameState s) => s.Risk >= 60 && s.Debt > 0, new EventOption("庭前和解（-80000 金钱，风险 -20，学院 -5）", delegate(GameController g)
		{
			if (g.Pay(80000))
			{
				g.ReduceRisk(20);
				g.AdjustRep("traditional", -5);
			}
		}), new EventOption("法庭见（风险 +15）", delegate(GameController g)
		{
			g.AddRisk(15);
		})));
		list.Add(new LegacyEvent("evt_22", "自媒体小王", "专属事件：全网矩阵力捧", "小王带着十个账号回来，说今晚能让你的名字同时出现在财经、娱乐和情感板块。", (GameState s) => s.Reputation.Media >= 50, new EventOption("全力投入（媒体 +10，名气 +30，风险 +10）", delegate(GameController g)
		{
			g.State.AddFame(30);
			g.AdjustRep("media", 10);
			g.AddRisk(10);
		}), new EventOption("低调一点，先不发", delegate
		{
		})));
		list.Add(new LegacyEvent("evt_23", "老教授", "专属结局：洗白上岸", "学院愿意为你背书：只要办一场“归正展”，过去那些说不清的作品，都可以说成青年期的探索。", (GameState s) => s.Reputation.Traditional >= 50, new EventOption("洗白上岸（风险 -40，学院 +10，名气 +30）", delegate(GameController g)
		{
			g.ReduceRisk(40);
			g.State.AddFame(30);
			g.AdjustRep("traditional", 10);
		}), new EventOption("拒绝，资本的路还没走完", delegate
		{
		})));
		list.Add(new LegacyEvent("evt_24", "街头评论家", "画廊街上的野路子生意", "一个自称“野评人”的家伙愿意给你带来一批急着套现的藏家，佣金另算。", (GameState s) => s.Reputation.Dealer >= 20, new EventOption("合作走货（+3000 金钱，画贩 +10，风险 +5）", delegate(GameController g)
		{
			g.GainMoney(3000, "走货");
			g.AdjustRep("dealer", 10);
			g.AddRisk(5);
		}), new EventOption("拒绝，只做正规渠道", delegate
		{
		})));
		list.Add(new LegacyEvent("evt_25", "匿名举报", "【盗版】你的画被印成了马桶垫", "某电商店铺把你的画翻印在麻将席、马桶垫和酒店走廊装饰画上，月销 3 万件。评论区最高赞写着：“原创是谁不重要，便宜就行。”", (GameState s) => s.Fame >= 300, new EventOption((GameState s) => (!s.Copyright) ? "去维权，但拿不出证据" : "拿源链记录索赔（免疫风险，索赔 ¥50,000）", delegate(GameController g)
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			if (g.State.Copyright)
			{
				g.GainMoney(50000, "版权索赔");
				g.Hud.ShowToast("源链哈希一拍，对方秒赔 ¥50,000，风险无变化", UIFactory.Hex("#9fc38d"));
			}
			else
			{
				g.AddRisk(15);
				g.Hud.ShowToast("你没有上链存证，反被对方起诉名誉侵权，风险 +15", UIFactory.Hex("#e07a5f"));
			}
		}), new EventOption("算了，当免费宣传（名气 +40）", delegate(GameController g)
		{
			g.State.AddFame(40);
		})));
		return list;
	}
}
