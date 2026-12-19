using System.Collections.Generic;
using UnityEngine;

public static class GameData
{
	public const float StreetWidth = 8000f;

	public const float StreetHeight = 6000f;

	public const float InteractionDistance = 88f;

	public const float PlayerSpeed = 190f;

	public const int PaintStaminaCost = 20;

	public const int RentPerDay = 200;

	public static readonly string[] CorePoolIds;

	public static readonly ZoneDef[] Zones;

	public static readonly BuildingDef[] Buildings;

	public static readonly TitleRank[] Ranks;

	public static readonly Dictionary<string, PoolDef> Pools;

	public static BuildingDef Studio => Find("studio");

	static GameData()
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		CorePoolIds = new string[20]
		{
			"chain_market", "forge_sign", "paparazzi", "book_deal", "charity", "critic", "nft", "black_pr", "insurance_fraud", "asset_split",
			"art_smuggle", "hype_school", "pigment", "hot_search", "jail_rival", "hotel_lease", "live_beg", "kitsch", "private_museum", "doomsday"
		};
		Zones = new ZoneDef[4]
		{
			new ZoneDef("uptown", "上流艺术区", "UPPER ART DISTRICT", 0f, 4100f, 8000f, 1900f, Hex("#4d4135")),
			new ZoneDef("academy", "学院老城区", "OLD ACADEMY", 0f, 1100f, 3200f, 3000f, Hex("#2e3836")),
			new ZoneDef("blackmarket", "赛博黑市区", "UNDERWORLD", 3200f, 1100f, 4800f, 3000f, Hex("#302a35")),
			new ZoneDef("industry", "工业物流区", "INDUSTRIAL", 0f, 0f, 8000f, 1100f, Hex("#383a34"))
		};
		Buildings = new BuildingDef[60]
		{
			new BuildingDef("gallery", "画廊", "uptown", 300f, 5520f, 300f, 240f, "GalleryInteriorScene", ""),
			new BuildingDef("auction", "拍卖行", "uptown", 1440f, 5520f, 300f, 240f, "AuctionInteriorScene", ""),
			new BuildingDef("bank", "银行", "uptown", 2580f, 5520f, 300f, 240f, "BankInteriorScene", ""),
			new BuildingDef("club", "私人会所", "uptown", 3720f, 5520f, 300f, 240f, "ClubInteriorScene", ""),
			new BuildingDef("sotheby", "苏富比拍卖行", "uptown", 4860f, 5520f, 300f, 240f, "", "chain_market"),
			new BuildingDef("offshore", "离岸信托", "uptown", 6000f, 5520f, 300f, 240f, "", "asset_split"),
			new BuildingDef("topgallery", "顶级画廊", "uptown", 300f, 5060f, 300f, 240f, "", "hot_search"),
			new BuildingDef("privatems", "私人美术馆", "uptown", 1440f, 5060f, 300f, 240f, "", "private_museum"),
			new BuildingDef("antique", "古董行", "uptown", 2580f, 5060f, 300f, 240f, "", "forge_sign"),
			new BuildingDef("jewelry", "珠宝鉴定所", "uptown", 3720f, 5060f, 300f, 240f, "", "insurance_fraud"),
			new BuildingDef("champagne", "香槟酒廊", "uptown", 4860f, 5060f, 300f, 240f, "", "charity"),
			new BuildingDef("equestrian", "马术俱乐部", "uptown", 6000f, 5060f, 300f, 240f, "", "pigment"),
			new BuildingDef("golf", "高尔夫会所", "uptown", 300f, 4600f, 300f, 240f, "", "hotel_lease"),
			new BuildingDef("familyoffice", "家族办公室", "uptown", 1440f, 4600f, 300f, 240f, "", "jail_rival"),
			new BuildingDef("artfund", "艺术基金", "uptown", 2580f, 4600f, 300f, 240f, "", "hype_school"),
			new BuildingDef("vault", "保险箱库", "uptown", 3720f, 4600f, 300f, 240f, "", "launder_note"),
			new BuildingDef("michelin", "米其林餐厅", "uptown", 4860f, 4600f, 300f, 240f, "", "live_beg"),
			new BuildingDef("fashion", "时装屋", "uptown", 6000f, 4600f, 300f, 240f, "", "kitsch"),
			new BuildingDef("studio", "画室", "academy", 200f, 3750f, 300f, 230f, "RoomScene", ""),
			new BuildingDef("cafe", "咖啡馆", "academy", 1150f, 3750f, 300f, 230f, "CafeInteriorScene", ""),
			new BuildingDef("association", "艺术协会", "academy", 2100f, 3750f, 300f, 230f, "AssociationInteriorScene", ""),
			new BuildingDef("hospital", "整形医院", "academy", 200f, 3170f, 300f, 230f, "HospitalInteriorScene", ""),
			new BuildingDef("artcollege", "美术学院", "academy", 1150f, 3170f, 300f, 230f, "", "doomsday"),
			new BuildingDef("oldbook", "旧书店", "academy", 2100f, 3170f, 300f, 230f, "", "book_deal"),
			new BuildingDef("appraisal", "鉴定所", "academy", 200f, 2590f, 300f, 230f, "", "forge_sign"),
			new BuildingDef("printmaking", "版画工坊", "academy", 1150f, 2590f, 300f, 230f, "", "paparazzi"),
			new BuildingDef("artmuseum", "美术馆学院", "academy", 2100f, 2590f, 300f, 230f, "", "critic"),
			new BuildingDef("sculpture", "雕塑工作室", "academy", 200f, 2010f, 300f, 230f, "", "nft"),
			new BuildingDef("concert", "音乐厅", "academy", 1150f, 2010f, 300f, 230f, "", "live_beg"),
			new BuildingDef("library", "图书馆", "academy", 2100f, 2010f, 300f, 230f, "", "book_deal"),
			new BuildingDef("lawfirm", "黑心律所", "blackmarket", 3380f, 3750f, 300f, 230f, "LawfirmInteriorScene", ""),
			new BuildingDef("pawnshop", "当铺", "blackmarket", 4260f, 3750f, 300f, 230f, "PawnshopInteriorScene", ""),
			new BuildingDef("fortune", "算命馆", "blackmarket", 5140f, 3750f, 300f, 230f, "FortuneInteriorScene", ""),
			new BuildingDef("bar", "深夜酒吧", "blackmarket", 6020f, 3750f, 300f, 230f, "BarInteriorScene", ""),
			new BuildingDef("usury", "地下钱庄", "blackmarket", 6900f, 3750f, 300f, 230f, "", "loan"),
			new BuildingDef("loanpawn", "高利贷当铺", "blackmarket", 7600f, 3750f, 260f, 230f, "", "loan"),
			new BuildingDef("prbase", "黑公关基地", "blackmarket", 3380f, 3170f, 300f, 230f, "", "black_pr"),
			new BuildingDef("hacker", "黑客工作室", "blackmarket", 4260f, 3170f, 300f, 230f, "", "insurance_fraud"),
			new BuildingDef("paparazzi_base", "狗仔据点", "blackmarket", 5140f, 3170f, 300f, 230f, "", "paparazzi"),
			new BuildingDef("fakeid", "假证件铺", "blackmarket", 6020f, 3170f, 300f, 230f, "", "forge_sign"),
			new BuildingDef("shillhouse", "拍卖水军窝", "blackmarket", 6900f, 3170f, 300f, 230f, "", "chain_market"),
			new BuildingDef("fence", "赃物仓库", "blackmarket", 7600f, 3170f, 260f, 230f, "", "art_smuggle"),
			new BuildingDef("casino", "私人赌场", "blackmarket", 3380f, 2590f, 300f, 230f, "", "asset_split"),
			new BuildingDef("launderclinic", "洗钱诊所", "blackmarket", 4260f, 2590f, 300f, 230f, "", "launder_note"),
			new BuildingDef("tattoo", "纹身店", "blackmarket", 5140f, 2590f, 300f, 230f, "", "kitsch"),
			new BuildingDef("intel", "情报交易所", "blackmarket", 6020f, 2590f, 300f, 230f, "", "hot_search"),
			new BuildingDef("underground_press", "地下印刷机", "blackmarket", 6900f, 2590f, 300f, 230f, "", "kitsch"),
			new BuildingDef("nightagent", "夜班中介所", "blackmarket", 7600f, 2590f, 260f, 230f, "", "jail_rival"),
			new BuildingDef("printshop", "印刷厂", "industry", 240f, 700f, 300f, 240f, "PrintshopInteriorScene", ""),
			new BuildingDef("customs", "海关物流", "industry", 1120f, 700f, 300f, 240f, "CustomsInteriorScene", ""),
			new BuildingDef("mcn", "MCN 网红公司", "industry", 2000f, 700f, 300f, 240f, "McnInteriorScene", ""),
			new BuildingDef("bathhouse", "洗浴中心", "industry", 2880f, 700f, 300f, 240f, "BathhouseInteriorScene", ""),
			new BuildingDef("waterarmy", "水军基地", "industry", 3760f, 700f, 300f, 240f, "", "hot_search"),
			new BuildingDef("pigmentplant", "颜料化工厂", "industry", 4640f, 700f, 300f, 240f, "", "pigment"),
			new BuildingDef("fakeart", "假画工厂", "industry", 240f, 120f, 300f, 240f, "", "art_smuggle"),
			new BuildingDef("sorting", "快递分拣中心", "industry", 1120f, 120f, 300f, 240f, "", "hotel_lease"),
			new BuildingDef("arcade", "电玩城", "industry", 2000f, 120f, 300f, 240f, "", "minigame_hub"),
			new BuildingDef("secondhand", "二手货仓", "industry", 2880f, 120f, 300f, 240f, "", "live_beg"),
			new BuildingDef("coldstore", "冷链仓库", "industry", 3760f, 120f, 300f, 240f, "", "insurance_fraud"),
			new BuildingDef("trucker", "卡车司机之家", "industry", 4640f, 120f, 300f, 240f, "", "night_shift")
		};
		Ranks = new TitleRank[5]
		{
			new TitleRank("无名小卒", 0, 0, 0),
			new TitleRank("名誉会员", 5000, 50, 10),
			new TitleRank("青年客座讲师", 50000, 200, 30),
			new TitleRank("名誉大学教授", 200000, 800, 100),
			new TitleRank("皇家艺术骑士", 1000000, 3000, 500)
		};
		Pools = new Dictionary<string, PoolDef>();
		for (int i = 0; i < Buildings.Length; i++)
		{
			if (string.IsNullOrEmpty(Buildings[i].Pool))
			{
				Buildings[i].Pool = CorePoolIds[i % CorePoolIds.Length];
			}
		}
		for (int j = 0; j < Buildings.Length; j++)
		{
			BuildingDef obj = Buildings[j];
			uint num = Hash(obj.Id + "|x");
			uint num2 = Hash(obj.Id + "|y");
			obj.X += (int)(num % 101 - 50);
			obj.Y -= (int)(num2 % 61 - 30);
		}
		AddPool("chain_market", "连环套娃做市", "三家画廊互相接盘同一幅画，成交价写进图录，第四个人就信了。", "少一个接盘的，你就是最后一棒。", 50000, 150000, 0, 20, 0, 0, 0, "");
		AddPool("forge_sign", "伪造大师签名", "找修复师在角落补一个签名，再配一张七十年代的展览标签。", "签名好补，笔压难仿。", 30000, 120000, 0, 30, 0, 0, 0, "");
		AddPool("paparazzi", "雇佣狗仔偷拍", "拍到对手深夜进当铺，照片不发表，只让该看见的人看见。", "照片存在保险箱里，比发出去值钱。", 20000, 0, 400, -5, 0, 0, 0, "");
		AddPool("book_deal", "出书立传洗白", "找枪手写一本《在资本与颜料之间》，把每一笔脏钱都写成理想主义。", "序言由三位德高望重的人署名，他们都没读完。", 100000, 0, 200, -6, 80, 0, 0, "");
		AddPool("charity", "慈善晚宴避税", "把一幅自己定价的画捐给自家基金会，抵税、洗白、上新闻，一次三份收益。", "举牌的人和收款的人是同一个。", 200000, 0, 200, -12, 150, 0, 0, "");
		AddPool("critic", "买通评论家", "一篇三千字的长评，把「笨拙」重新定义为「反技术」的美学立场。", "他上一篇文章还在骂你。", 100000, 0, 1200, 8, 0, 0, 0, "");
		AddPool("nft", "发行 NFT 割韭菜", "把你的废稿扫描上链，一万份，每份都写着「独一无二」。", "链上不可篡改，除了你的良心。", 0, 1000000, 300, 30, 0, 0, 0, "");
		AddPool("black_pr", "黑公关打压同行", "买三十个营销号，统一口径说对手的新展「像售楼处」。", "热搜第七位，价格另算。", 50000, 0, 200, 5, 0, 0, 0, "");
		AddPool("insurance_fraud", "骗取艺术品保险", "给库存里的画投巨额保险，然后让它们在仓库里「意外受潮」。", "理赔员比策展人懂画。", 0, 0, 0, 25, 0, 0, 0, "insurance");
		AddPool("asset_split", "切割资产包卖给散户", "把一幅画拆成两百份「艺术份额」，卖给相信艺术的中产。", "画还挂在你的墙上，钱已经进了你的账。", 0, 500000, 0, 40, 0, 0, 0, "");
		AddPool("art_smuggle", "跨国走私假画", "报关写成「装饰画复制品」，走冷链货柜，穿三个海关辖区。", "抽检率百分之五十，罚款二十万。", 0, 600000, 0, 45, 0, 0, 0, "smuggle");
		AddPool("hype_school", "炒作黑马甲流派", "编一个流派，起一个德语名字，找五个年轻人当创始成员。", "流派成立当天，你就是教父。", 80000, 0, 600, 10, 0, 0, 0, "");
		AddPool("pigment", "垄断稀有颜料", "把市面上最后一批天然群青全买下来，然后宣布「真正的蓝已经绝版」。", "你卖的不是颜料，是资格。", 300000, 200000, 300, 10, 0, 0, 0, "");
		AddPool("hot_search", "买断热搜榜", "三条热搜：画、脸、绯闻。顺序不能错。", "第四条是别人买的，用来骂你。", 150000, 0, 800, 5, 0, 0, 0, "");
		AddPool("jail_rival", "送对手进监狱", "把税务材料整理成一份「热心市民举报」，附上时间线。", "他进去的那天，他的画廊归你代管。", 500000, 0, 500, -20, 0, 0, 0, "");
		AddPool("hotel_lease", "租赁艺术品给酒店", "把库存挂进五星级酒店大堂，租金按月，画框另算。", "客人拍照时，你的名字在角落。", 0, 80000, 120, 3, 0, 0, 0, "lease");
		AddPool("live_beg", "直播卖惨募捐", "镜头前说「艺术养不活我」，镜头后数打赏。", "榜一大哥要求你画他的猫。", 0, 30000, 80, -5, 0, 0, 0, "");
		AddPool("kitsch", "定制土豪审美的烂画", "金色、牡丹、骏马、聚宝盆，四个元素塞进同一张画。", "客户要求「再俗一点，但要显得有文化」。", 20000, 150000, 0, 3, 0, 0, 0, "");
		AddPool("private_museum", "建立私人美术馆洗钱", "租一栋老洋房，挂上自己的收藏，门票免费，账目不清。", "开馆当天，来了七个你不认识的重要人物。", 1500000, 0, 200, -20, 300, 0, 0, "");
		AddPool("doomsday", "发表艺术界末日宣言", "在开幕式上抢过话筒，宣布「绘画已死，收藏是共谋」。", "第二天，你的画价涨了三倍。", 0, 0, 2000, 25, 0, 0, 0, "");
		AddPool("launder_note", "账面洗白", "把现金拆成三十笔「咨询服务费」，付给三十家不存在的公司。", "会计事务所的章比画家的签名好使。", 300000, 0, 0, -10, 120, 0, 0, "");
		AddPool("loan", "抵押画作换高利贷", "把一幅画押在钱庄，拿走六十万现金，签一张九十万的借条。", "画留在他们保险柜里，你连照片都拿不回来。", 0, 600000, 0, 25, 0, 900000, 0, "loan");
		AddPool("minigame_hub", "小游戏试玩机", "三台街机：手抖作画机、税务稽查翻牌机、水军点击机。", "投币免费，赢了算你的。", 0, 0, 0, 0, 0, 0, 0, "hub");
		AddPool("night_shift", "接一单夜班私活", "给婚庆公司画背景板，通宵，现金结算。", "新郎要求「莫奈的感觉，但要喜庆」。", 0, 30000, 0, 2, 0, 0, 40, "");
	}

	public static BuildingDef Find(string id)
	{
		for (int i = 0; i < Buildings.Length; i++)
		{
			if (Buildings[i].Id == id)
			{
				return Buildings[i];
			}
		}
		return Buildings[0];
	}

	public static ZoneDef ZoneAt(float x, float y)
	{
		for (int i = 0; i < Zones.Length; i++)
		{
			ZoneDef zoneDef = Zones[i];
			if (x >= zoneDef.X && x <= zoneDef.X + zoneDef.W && y >= zoneDef.Y && y <= zoneDef.Y + zoneDef.H)
			{
				return zoneDef;
			}
		}
		return null;
	}

	public static PoolDef GetPool(string id)
	{
		if (Pools.TryGetValue(id, out var value))
		{
			return value;
		}
		return Pools["hot_search"];
	}

	private static void AddPool(string id, string title, string desc, string note, int cost, int gain, int fame, int risk, int whitewash, int debt, int stamina, string special)
	{
		Pools[id] = new PoolDef(id, title, desc, note, cost, gain, fame, risk, whitewash, debt, stamina, special);
	}

	private static uint Hash(string text)
	{
		uint num = 2166136261u;
		for (int i = 0; i < text.Length; i++)
		{
			num ^= text[i];
			num *= 16777619;
		}
		return num;
	}

	public static Color Hex(string hex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Color result = default(Color);
		if (ColorUtility.TryParseHtmlString(hex, ref result))
		{
			return result;
		}
		return Color.magenta;
	}
}
