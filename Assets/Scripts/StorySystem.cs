using System;
using System.Collections.Generic;
using UnityEngine;

public class StorySystem
{
	private readonly GameController g;

	public static readonly Dictionary<int, string[]> QuestTitles = new Dictionary<int, string[]>
	{
		{
			1,
			new string[2] { "第一桶金", "去街上找拍卖行，把老K给的 3 幅加工画卖掉" }
		},
		{
			2,
			new string[2] { "镀金包装", "去学院区艺术协会，花 ¥5,000 买「名誉会员」，名气达到 50" }
		},
		{
			3,
			new string[2] { "站稳脚跟", "把资金做到 ¥50,000 以上，等老K的下一步指示" }
		},
		{
			4,
			new string[2] { "复仇之焰", "名气炒到 1000 以上，并至少完成 2 次媒体造势" }
		},
		{
			5,
			new string[2] { "攀上金主", "去上流区找金融大佬，谈真正的资本运作" }
		}
	};

	private GameState S => g.State;

	public StorySystem(GameController controller)
	{
		g = controller;
	}

	public void BeginNewGame()
	{
		S.Quest = new QuestState();
		S.QuestId = 0;
		S.QuestSold = 0;
		S.MediaBoost = 0;
		S.MasterStage = 0;
		S.HasMetK = false;
		S.TycoonUnlocked = false;
		S.SmsSent = false;
		g.Hud.ShowCutscene(new string[4] { "我叫王德发，一个即将饿死的纯艺术画家。", "房东发微信说，今天再交不出 800 块房租，就把我连人带画架扔到大街上。", "就在我绝望地准备撕毁今天的废稿时，手机响了。", "电话那头是一个沙哑的男声：“小子，别画你那破风景了。想发财吗？来画廊街的‘迷途咖啡馆’，我等你。”" }, delegate
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			g.EnterCafeForStory();
			g.Hud.ShowToast("画廊街 · 迷途咖啡馆。走到吧台前，按 E 和老K说话。", UIFactory.Hex("#e2c58e"));
		});
	}

	public void TalkK()
	{
		if (S.HasMetK)
		{
			g.Hud.ShowCutscene(new string[3] { "老K：还愣着？", "老K：拍卖行在街对面。别跟人家说你认识我。", "老K：记住，画是货，不是孩子。" }, null);
		}
		else
		{
			g.Hud.ShowCutscene(new string[3] { "老K：想明白了？", "老K：想发财，就得把艺术当婊子。", "老K：我给你两个选择。" }, OpenKChoice);
		}
	}

	public void OpenKChoice()
	{
		g.Hud.ShowModal("老K的两个选择", "他把一张沾着咖啡渍的名片推过来，名片背面写着三个银行的催收电话。\n\nA. 我宁可饿死也不向资本低头\n骨气 +1 · 人生 -1\n\nB. 只要能赚钱，让我画什么都行\n启动资金 +¥1,000 · 加工画 +3", new ModalOption("A. 不向资本低头", RefuseK), new ModalOption("B. 只要能赚钱", AcceptK));
	}

	public void RefuseK()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		S.HasMetK = true;
		g.Hud.ShowToast("老K冷笑一声把你赶了出去。你失去了梦想", UIFactory.Hex("#e07a5f"));
		g.ShowEnding("dream");
	}

	public void AcceptK()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		S.Money += 1000;
		S.Inventory += 3;
		S.HasMetK = true;
		SetQuest(1);
		g.Hud.ShowToast("老K塞给你 1000 块启动资金和 3 幅画贩子的加工画", UIFactory.Hex("#8fc58a"));
		g.Hud.ShowCutscene(new string[3] { "老K：去街上找拍卖行，把这三幅‘作品’套现。", "老K：记住，别签自己的真名。", "老K：卖完给我回个信。" }, null);
	}

	public void OnPaintingsSold(int count)
	{
		if (S.HasMetK && S.Quest != null && S.Quest.Id == 1)
		{
			S.QuestSold += Mathf.Max(0, count);
			if (S.QuestSold >= 3 && !S.SmsSent)
			{
				S.SmsSent = true;
				SmsNotice();
			}
		}
	}

	public void SmsNotice()
	{
		g.Hud.ShowModal("手机震动 · 老K", "老K 发来一条短信：\n\n“小子，画卖得不错。但你现在只是个无名氏，画卖不上价。去学院区的艺术协会，花 5000 块买个‘名誉会员’头衔，给自己镀层金。”", new ModalOption("知道了", delegate
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			SetQuest(2);
			g.Hud.ShowToast("主线更新：艺术协会已解锁，去买个「名誉会员」", UIFactory.Hex("#8fc58a"));
		}));
	}

	public void OnRankBought(TitleRank rank)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (S.Quest != null && S.Quest.Id == 2 && S.Fame >= 50)
		{
			SetQuest(3);
			g.Hud.ShowToast("主线进度更新 · 镀金完成：你现在是有头衔的人了", UIFactory.Hex("#e7c36a"));
			S.Save();
		}
	}

	public void OnMediaBoost()
	{
		S.MediaBoost++;
	}

	public void SetQuest(int id)
	{
		if (QuestTitles.ContainsKey(id))
		{
			S.QuestId = id;
			S.Quest = new QuestState
			{
				Id = id,
				Title = QuestTitles[id][0],
				Desc = QuestTitles[id][1],
				Status = "active"
			};
			S.Save();
		}
	}

	public void UpdateStreet()
	{
		if (!S.GameOver && !S.EventActive && !S.DialogueActive && g.IsWorldMode)
		{
			if (S.Quest != null && S.Quest.Id == 3 && S.MasterStage == 0 && S.Money > 50000)
			{
				MasterConfront();
			}
			else if (S.Quest != null && S.Quest.Id == 4 && S.MasterStage == 1 && S.Fame >= 1000 && S.MediaBoost >= 2)
			{
				OpenRevenge();
			}
		}
	}

	private void MasterConfront()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (S.MasterStage != 0)
		{
			return;
		}
		S.EventActive = true;
		g.Hud.ShowToast("一个穿白西装的人朝你走来", UIFactory.Hex("#e07a5f"));
		g.Hud.ShowCutscene(new string[3] { "傲慢的大师：我听说，最近圈子里有个靠画加工画发财的暴发户？", "傲慢的大师：就是你？呵，你懂什么是真正的艺术吗？", "傲慢的大师：你那一堆垃圾，只会拉低整个行业的审美！" }, delegate
		{
			int loss = Math.Min(2000, Math.Max(0, Mathf.RoundToInt((float)S.Fame)));
			S.Fame = Mathf.Max(0, S.Fame - loss);
			S.MasterStage = 1;
			g.Hud.ShowCutscene(new string[3] { "老K（电话）：别生气，大师也是要吃饭的。", "老K（电话）：既然他看不起你，那就用钱砸死他。", "老K（电话）：去雇媒体博主，把名气炒到 1000 以上，让全行业都来买你的画！" }, delegate
			{
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				SetQuest(4);
				S.EventActive = false;
				g.Hud.ShowToast("大师扬长而去，你的名气 -" + loss, UIFactory.Hex("#e07a5f"));
			});
		});
	}

	private void OpenRevenge()
	{
		if (S.MasterStage != 1)
		{
			return;
		}
		S.EventActive = true;
		g.Hud.ShowModal("傲慢的大师 · 再次挡路", "他站在你的画展海报前，正在跟三个记者说你的画「适合挂在火锅店」。\n\nA. 花钱雇水军黑他：-¥50,000，买三条热搜，让他社死三天\nB. 用钱砸他：-¥100,000，买下他的尊严，再让他自己承认", new ModalOption("A. 雇水军黑他", delegate
		{
			if (!g.Pay(50000))
			{
				S.EventActive = false;
			}
			else
			{
				RevengeDone("水军");
			}
		}), new ModalOption("B. 用钱砸他", delegate
		{
			if (!g.Pay(100000))
			{
				S.EventActive = false;
			}
			else
			{
				RevengeDone("现金");
			}
		}));
	}

	private void RevengeDone(string way)
	{
		S.MasterStage = 3;
		S.Fame += 500;
		S.TycoonUnlocked = true;
		string text = ((way == "水军") ? "三条热搜同时挂上：大师抄袭、大师偷税、大师在开幕式上骂赞助商。三天后，他退出了艺术圈。" : "你把十万现金装进画筒递给他。他愣了三秒，签下「自愿退出艺术圈」的声明，还问你需不需要发票。");
		g.Hud.ShowCutscene(new string[2] { text, "老K（电话）：干得漂亮。名气 +500，金融大佬那边我帮约上了。" }, delegate
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			SetQuest(5);
			S.EventActive = false;
			g.Hud.ShowToast("大师身败名裂，退出艺术圈；名气 +500，金融大佬已解锁", UIFactory.Hex("#8fc58a"));
		});
	}
}
