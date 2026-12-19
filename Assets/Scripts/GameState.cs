using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameState
{
	public int Version = 1;

	public int Day = 1;

	public string Phase = "morning";

	public string Weather = "sunny";

	public int Money = 100;

	public int Stamina = 100;

	public int StaminaMax = 100;

	public int Risk;

	public int RiskMax = 100;

	public int Fame;

	public int Debt;

	public int TitleRank;

	public int Whitewash;

	public int Inventory;

	public int InventoryGood;

	public int PaintingsMade;

	public int FailCount;

	public int Sales;

	public bool GameOver;

	public List<PaintingRecord> Paintings = new List<PaintingRecord>();

	public ReputationState Reputation = new ReputationState();

	public bool DealerReward;

	public bool FinanceReward;

	public bool MediaReward;

	public bool TraditionalReward;

	public bool AssetSplit;

	public bool FreeHotSearch;

	public bool HiddenEnding;

	public bool CanMakeMarket;

	public bool EventActive;

	public bool DialogueActive;

	public bool ExhibitionActive;

	public int ExhibitionDay;

	public int ExhibitionPieces;

	public bool AppraisalReady;

	public bool Copyright;

	public bool Licensing;

	public int TycoonScandalDay;

	public int TaxDueDay = 30;

	public int TaxCount;

	public bool Insured;

	public int InsuredValue;

	public int BlackPRCount;

	public int RivalFame = 8000;

	public int NftCount;

	public int TrustFund;

	public int BlindBoxCount;

	public int CriticCount;

	public bool FairOpen;

	public int FairDay;

	public bool IkeaDeal;

	public bool BetrayUsed;

	public bool BookDeal;

	public int ForgedStock;

	public int ForgeryCount;

	public int PaparazziCount;

	public int CharityCount;

	public int ShillRounds;

	public int BubbleDays;

	public int ChainRounds;

	public int SmuggleCount;

	public int LiveCount;

	public bool LeaseActive;

	public int WaterArmyDays;

	public int DownCount;

	public bool FakeInvoice;

	public bool ClubMember;

	public bool FaceJob;

	public int FortuneDays;

	public int TomorrowIntel;

	public int BathCount;

	public QuestState Quest = new QuestState();

	public int QuestId;

	public int QuestSold;

	public int MediaBoost;

	public int MasterStage;

	public bool HasMetK;

	public bool TycoonUnlocked;

	public bool SmsSent;

	public float MarketMult = 1f;

	private const string SaveKey = "painterTycoon.unity.save.v1";

	public int Stage
	{
		get
		{
			if (Money < 10000)
			{
				return 0;
			}
			if (Money >= 200000)
			{
				return 2;
			}
			return 1;
		}
	}

	public string StageName
	{
		get
		{
			if (Stage == 0)
			{
				return "糊口期";
			}
			if (Stage == 2)
			{
				return "高危期";
			}
			return "上升期";
		}
	}

	public string StageNote
	{
		get
		{
			if (Stage == 0)
			{
				return "画价贱如纸，只能靠加工画吊命";
			}
			if (Stage == 2)
			{
				return "钱越多，每一步都在刀尖上";
			}
			return "开始有人愿意为你的名字付钱了";
		}
	}

	public int RiskFactor
	{
		get
		{
			if (Money < 10000)
			{
				return 1;
			}
			if (Money < 200000)
			{
				return 2;
			}
			return 3 + Mathf.Min(5, Mathf.FloorToInt((float)Money / 2000000f));
		}
	}

	public string PhaseLabel
	{
		get
		{
			if (Phase == "morning")
			{
				return "早晨";
			}
			if (Phase == "evening")
			{
				return "傍晚";
			}
			return "深夜";
		}
	}

	public string WeatherLabel
	{
		get
		{
			if (!(Weather == "rainy"))
			{
				return "晴";
			}
			return "雨";
		}
	}

	public bool IsNight => Phase == "night";

	public string Objective
	{
		get
		{
			if (Quest != null && Quest.Id > 0 && !string.IsNullOrEmpty(Quest.Desc))
			{
				return Quest.Desc;
			}
			if (PaintingsMade == 0)
			{
				return "第一次落笔：回画室，在画架前按 E 作画";
			}
			if (Inventory + InventoryGood == 0)
			{
				return "画一幅画，然后去画廊或拍卖行卖钱";
			}
			if (Money < 1000)
			{
				return "卖掉手里的画，先攒到 ¥1,000";
			}
			if (TitleRank == 0)
			{
				return "去艺术协会买个名誉会员，洗白一点";
			}
			return "冲击 ¥10,000,000，成为画坛教父";
		}
	}

	public static bool HasSave
	{
		get
		{
			if (PlayerPrefs.HasKey("painterTycoon.unity.save.v1"))
			{
				return !string.IsNullOrEmpty(PlayerPrefs.GetString("painterTycoon.unity.save.v1", ""));
			}
			return false;
		}
	}

	public int PaintingPrice(bool good)
	{
		return Mathf.RoundToInt((float)(new int[3, 2]
		{
			{ 180, 1200 },
			{ 700, 3400 },
			{ 2600, 12000 }
		})[Stage, good ? 1 : 0] * MarketMult);
	}

	public int RiskGain(int baseRisk)
	{
		return Mathf.Max(1, Mathf.RoundToInt((float)(baseRisk * RiskFactor)));
	}

	public int AddRisk(int baseRisk)
	{
		int num = RiskGain(baseRisk);
		Risk = Mathf.Clamp(Risk + num, 0, RiskMax);
		return num;
	}

	public void AddRawRisk(int amount)
	{
		Risk = Mathf.Clamp(Risk + amount, 0, RiskMax);
	}

	public void ReduceRisk(int amount)
	{
		Risk = Mathf.Clamp(Risk - amount, 0, RiskMax);
	}

	public void AddMoney(int amount)
	{
		Money += amount;
		if (Money < 0)
		{
			Money = 0;
		}
	}

	public void AddFame(int amount)
	{
		Fame = Mathf.Max(0, Fame + amount);
	}

	public void AdjustReputation(string faction, int amount)
	{
		Reputation.Set(faction, Reputation.Get(faction) + amount);
		if (Reputation.Get(faction) >= 100)
		{
			if (faction == "dealer" && !DealerReward)
			{
				DealerReward = true;
				InventoryGood++;
				AddFame(20);
				AddRawRisk(8);
			}
			else if (faction == "finance" && !FinanceReward)
			{
				FinanceReward = true;
				AssetSplit = true;
			}
			else if (faction == "media" && !MediaReward)
			{
				MediaReward = true;
				FreeHotSearch = true;
				AddFame(30);
			}
			else if (faction == "traditional" && !TraditionalReward)
			{
				TraditionalReward = true;
				Whitewash = Mathf.Min(999, Whitewash + 15);
				AddFame(10);
			}
		}
	}

	public void Save()
	{
		PlayerPrefs.SetString("painterTycoon.unity.save.v1", JsonUtility.ToJson((object)this));
		PlayerPrefs.Save();
	}

	public static GameState Load()
	{
		if (!HasSave)
		{
			return null;
		}
		try
		{
			GameState gameState = JsonUtility.FromJson<GameState>(PlayerPrefs.GetString("painterTycoon.unity.save.v1"));
			if (gameState != null)
			{
				if (gameState.Paintings == null)
				{
					gameState.Paintings = new List<PaintingRecord>();
				}
				if (gameState.Reputation == null)
				{
					gameState.Reputation = new ReputationState();
				}
				if (gameState.Quest == null)
				{
					gameState.Quest = new QuestState();
				}
				return gameState;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static void DeleteSave()
	{
		PlayerPrefs.DeleteKey("painterTycoon.unity.save.v1");
		PlayerPrefs.Save();
	}
}
