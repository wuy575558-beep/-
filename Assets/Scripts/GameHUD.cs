using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameHUD
{
	private GameController game;

	private Canvas canvas;

	private GameObject titlePanel;

	private GameObject hudPanel;

	private GameObject promptPanel;

	private GameObject modalRoot;

	private GameObject paintRoot;

	private GameObject toastRoot;

	private Text moneyText;

	private Text fameText;

	private Text riskText;

	private Text dayText;

	private Text staminaText;

	private Text zoneText;

	private Text promptText;

	private Text objectiveText;

	private Text toastText;

	private Text modalTitle;

	private Text modalBody;

	private Text paintResult;

	private Image riskFill;

	private Image staminaFill;

	private Image paintMarker;

	private Image fadeImage;

	private Image tintImage;

	private CanvasGroup toastGroup;

	private RectTransform modalButtonsRoot;

	private RectTransform paintBar;

	private Button continueButton;

	private List<GameObject> modalButtons = new List<GameObject>();

	private float toastTimer;

	private bool modalLocked;

	public bool ModalOpen { get; private set; }

	public bool PaintOpen { get; private set; }

	public void Build(GameController controller)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		game = controller;
		canvas = UIFactory.CreateCanvas(((Component)controller).transform);
		tintImage = UIFactory.FullPanel(((Component)canvas).transform, "PhaseTint", new Color(1f, 0.65f, 0.2f, 0.1f), raycast: false);
		BuildHud();
		BuildTitle();
		BuildModal();
		BuildPaint();
		BuildToast();
		fadeImage = UIFactory.FullPanel(((Component)canvas).transform, "Fade", new Color(0f, 0f, 0f, 0f), raycast: false);
		SetHudVisible(visible: false);
	}

	private void BuildHud()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		hudPanel = ((Component)UIFactory.Full(((Component)canvas).transform, "HUD")).gameObject;
		UIFactory.FullPanel(hudPanel.transform, "TopBar", new Color(0.055f, 0.04f, 0.03f, 0.93f), raycast: false);
		RectTransform val = (RectTransform)hudPanel.transform.Find("TopBar");
		val.anchorMin = new Vector2(0f, 1f);
		val.anchorMax = new Vector2(1f, 1f);
		val.pivot = new Vector2(0.5f, 1f);
		val.offsetMin = new Vector2(0f, -66f);
		val.offsetMax = new Vector2(0f, 0f);
		UIFactory.Panel(hudPanel.transform, "GoldLine", 0f, 65f, 1280f, 2f, new Color(0.79f, 0.51f, 0.31f, 0.8f), raycast: false);
		UIFactory.Label(hudPanel.transform, "Logo", "画坛教父", 18f, 7f, 160f, 28f, 21, UIFactory.Hex("#f6e5c8"), (TextAnchor)3).fontStyle = (FontStyle)1;
		moneyText = UIFactory.Label(hudPanel.transform, "Money", "¥ 100", 185f, 9f, 150f, 24f, 18, UIFactory.Hex("#e3c07a"), (TextAnchor)3);
		fameText = UIFactory.Label(hudPanel.transform, "Fame", "名气 0", 350f, 9f, 120f, 24f, 16, UIFactory.Hex("#a9c7e8"), (TextAnchor)3);
		riskText = UIFactory.Label(hudPanel.transform, "Risk", "风险 0/100", 480f, 9f, 160f, 24f, 16, UIFactory.Hex("#dc8a72"), (TextAnchor)3);
		UIFactory.Bar(hudPanel.transform, "RiskBar", 480f, 40f, 160f, 8f, new Color(0.18f, 0.12f, 0.1f), UIFactory.Hex("#b85845"), out riskFill);
		dayText = UIFactory.Label(hudPanel.transform, "Day", "第 1 天 · 早晨", 665f, 9f, 190f, 24f, 16, UIFactory.Hex("#e9dcc4"), (TextAnchor)3);
		staminaText = UIFactory.Label(hudPanel.transform, "Stamina", "体力 100/100", 870f, 9f, 180f, 24f, 16, UIFactory.Hex("#9fc38d"), (TextAnchor)3);
		UIFactory.Bar(hudPanel.transform, "StaminaBar", 870f, 40f, 180f, 8f, new Color(0.14f, 0.16f, 0.12f), UIFactory.Hex("#7f9f68"), out staminaFill);
		zoneText = UIFactory.Label(hudPanel.transform, "Zone", "学院老城区 · OLD ACADEMY", 18f, 76f, 620f, 22f, 14, new Color(0.76f, 0.72f, 0.63f, 0.95f), (TextAnchor)3);
		objectiveText = UIFactory.Label(hudPanel.transform, "Objective", "", 18f, 678f, 720f, 30f, 14, new Color(0.9f, 0.82f, 0.64f, 0.92f), (TextAnchor)3);
		UIFactory.Label(hudPanel.transform, "Controls", "WASD 移动   E 互动   空格 落笔   Esc 关闭", 760f, 678f, 500f, 30f, 13, new Color(0.65f, 0.61f, 0.53f, 0.9f), (TextAnchor)5);
		promptPanel = ((Component)UIFactory.Panel(hudPanel.transform, "PromptPanel", 390f, 600f, 500f, 44f, new Color(0.06f, 0.04f, 0.03f, 0.9f), raycast: false)).gameObject;
		promptText = UIFactory.Label(promptPanel.transform, "Prompt", "", 14f, 4f, 472f, 36f, 17, UIFactory.Hex("#ffe0a3"), (TextAnchor)4);
		promptPanel.SetActive(false);
	}

	private void BuildTitle()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = UIFactory.Full(((Component)canvas).transform, "TitleScreen");
		titlePanel = ((Component)val).gameObject;
		UIFactory.FullPanel((Transform)(object)val, "Bg", new Color(0.035f, 0.024f, 0.018f, 0.97f), raycast: true);
		UIFactory.Panel((Transform)(object)val, "Accent", 64f, 0f, 5f, 720f, UIFactory.Hex("#c9824f"), raycast: false);
		UIFactory.Label((Transform)(object)val, "Kicker", "A PIXEL ART TYCOON STORY", 100f, 88f, 700f, 24f, 14, UIFactory.Hex("#c9824f"), (TextAnchor)3);
		UIFactory.Label((Transform)(object)val, "Title", "画坛教父", 96f, 118f, 800f, 100f, 76, UIFactory.Hex("#f4ead7"), (TextAnchor)3).fontStyle = (FontStyle)1;
		UIFactory.Label((Transform)(object)val, "Sub", "PAINTER TYCOON  ·  UNITY EDITION", 102f, 224f, 760f, 28f, 15, new Color(0.7f, 0.64f, 0.53f, 1f), (TextAnchor)3);
		UIFactory.Label((Transform)(object)val, "Desc", "从一间漏风的画室开始。\n画画、卖画、炒作、贷款、洗白，\n在 60 栋建筑的画廊街里活成一代宗师。", 102f, 280f, 720f, 100f, 18, new Color(0.86f, 0.8f, 0.69f, 0.95f), (TextAnchor)0);
		UIFactory.Button((Transform)(object)val, "StartButton", "开始新游戏", 102f, 408f, 280f, 56f, delegate
		{
			game.StartNewGame(load: false);
		});
		continueButton = UIFactory.Button((Transform)(object)val, "ContinueButton", "继续游戏", 102f, 478f, 280f, 48f, delegate
		{
			game.StartNewGame(load: true);
		});
		((Component)continueButton).gameObject.SetActive(GameState.HasSave);
		UIFactory.Label((Transform)(object)val, "Hint", "按 Enter 开始   ·   WASD 移动   ·   E 互动   ·   空格落笔", 102f, 646f, 900f, 26f, 13, new Color(0.58f, 0.54f, 0.46f, 1f), (TextAnchor)3);
		UIFactory.Label((Transform)(object)val, "Version", "v1.1  ·  60 buildings  ·  25 events  ·  24 plays", 940f, 646f, 300f, 26f, 12, new Color(0.5f, 0.46f, 0.4f, 1f), (TextAnchor)5);
	}

	private void BuildModal()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = UIFactory.Full(((Component)canvas).transform, "ModalRoot");
		modalRoot = ((Component)val).gameObject;
		UIFactory.FullPanel((Transform)(object)val, "Dim", new Color(0f, 0f, 0f, 0.62f), raycast: true);
		Image val2 = UIFactory.Panel((Transform)(object)val, "ModalPanel", 300f, 150f, 680f, 420f, new Color(0.075f, 0.052f, 0.038f, 0.99f), raycast: true);
		UIFactory.Panel(((Component)val2).transform, "TopLine", 0f, 0f, 680f, 4f, UIFactory.Hex("#c9824f"), raycast: false);
		modalTitle = UIFactory.Label(((Component)val2).transform, "Title", "", 34f, 24f, 612f, 44f, 27, UIFactory.Hex("#f4ead7"), (TextAnchor)3);
		modalTitle.fontStyle = (FontStyle)1;
		modalBody = UIFactory.Label(((Component)val2).transform, "Body", "", 34f, 78f, 612f, 292f, 16, new Color(0.82f, 0.77f, 0.67f, 1f), (TextAnchor)0);
		modalBody.lineSpacing = 1.25f;
		modalButtonsRoot = UIFactory.Rect(((Component)val2).transform, "Buttons", 30f, 342f, 620f, 54f);
		modalRoot.SetActive(false);
		UIFactory.Button(((Component)val2).transform, "CloseX", "×", 560f, 10f, 36f, 36f, HideModal);
	}

	private void BuildPaint()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = UIFactory.Full(((Component)canvas).transform, "PaintRoot");
		paintRoot = ((Component)val).gameObject;
		UIFactory.FullPanel((Transform)(object)val, "Dim", new Color(0f, 0f, 0f, 0.28f), raycast: true);
		Image val2 = UIFactory.Panel((Transform)(object)val, "PaintPanel", 330f, 238f, 620f, 244f, new Color(0.07f, 0.05f, 0.036f, 0.98f), raycast: true);
		UIFactory.Panel(((Component)val2).transform, "TopLine", 0f, 0f, 620f, 4f, UIFactory.Hex("#d3a44f"), raycast: false);
		UIFactory.Label(((Component)val2).transform, "Title", "作画 · 空格落笔", 28f, 18f, 400f, 34f, 22, UIFactory.Hex("#f4ead7"), (TextAnchor)3).fontStyle = (FontStyle)1;
		UIFactory.Label(((Component)val2).transform, "Hint", "金色区域 = 精品画     绿色区域 = 普通画     灰色 = 废稿", 28f, 54f, 560f, 24f, 13, new Color(0.72f, 0.68f, 0.58f, 1f), (TextAnchor)3);
		Image val3 = UIFactory.Panel(((Component)val2).transform, "Bar", 40f, 104f, 540f, 34f, new Color(0.17f, 0.14f, 0.11f), raycast: false);
		UIFactory.Panel(((Component)val3).transform, "BadZone", 0f, 0f, 540f, 34f, new Color(0.28f, 0.24f, 0.2f, 1f), raycast: false);
		UIFactory.Panel(((Component)val3).transform, "GoodZone", 135f, 0f, 270f, 34f, new Color(0.28f, 0.46f, 0.28f, 1f), raycast: false);
		UIFactory.Panel(((Component)val3).transform, "PerfectZone", 227f, 0f, 86f, 34f, new Color(0.83f, 0.64f, 0.24f, 1f), raycast: false);
		paintMarker = UIFactory.Panel(((Component)val3).transform, "Marker", 0f, -6f, 6f, 46f, new Color(0.98f, 0.92f, 0.75f, 1f), raycast: false);
		RectTransform rectTransform = ((Graphic)paintMarker).rectTransform;
		rectTransform.anchorMin = new Vector2(0f, 0.5f);
		rectTransform.anchorMax = new Vector2(0f, 0.5f);
		rectTransform.pivot = new Vector2(0.5f, 0.5f);
		rectTransform.anchoredPosition = new Vector2(0f, 0f);
		paintBar = ((Graphic)val3).rectTransform;
		paintResult = UIFactory.Label(((Component)val2).transform, "Result", "", 28f, 158f, 560f, 56f, 15, UIFactory.Hex("#e2c58e"), (TextAnchor)3);
		paintRoot.SetActive(false);
	}

	private void BuildToast()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = UIFactory.Rect(((Component)canvas).transform, "Toast", 330f, 96f, 620f, 42f);
		toastRoot = ((Component)val).gameObject;
		toastGroup = toastRoot.AddComponent<CanvasGroup>();
		UIFactory.Panel((Transform)(object)val, "ToastBg", 0f, 0f, 620f, 42f, new Color(0.06f, 0.045f, 0.03f, 0.92f), raycast: false);
		toastText = UIFactory.Label((Transform)(object)val, "ToastText", "", 12f, 4f, 596f, 34f, 15, UIFactory.Hex("#ffe0a3"), (TextAnchor)4);
		toastRoot.SetActive(false);
	}

	public void ShowTitle()
	{
		titlePanel.SetActive(true);
		SetHudVisible(visible: false);
		modalRoot.SetActive(false);
		paintRoot.SetActive(false);
		ModalOpen = false;
		PaintOpen = false;
		((Component)continueButton).gameObject.SetActive(GameState.HasSave);
	}

	public void HideTitle()
	{
		titlePanel.SetActive(false);
	}

	public void SetHudVisible(bool visible)
	{
		hudPanel.SetActive(visible);
	}

	public void UpdateHud(GameState s, string zone, string prompt)
	{
		moneyText.text = "¥ " + s.Money.ToString("N0");
		fameText.text = "名气 " + s.Fame;
		riskText.text = "风险 " + s.Risk + "/" + s.RiskMax;
		dayText.text = "第 " + s.Day + " 天 · " + s.PhaseLabel + " · " + s.WeatherLabel;
		staminaText.text = "体力 " + s.Stamina + "/" + s.StaminaMax;
		if ((Object)(object)riskFill != (Object)null)
		{
			riskFill.fillAmount = Mathf.Clamp01((float)s.Risk / (float)s.RiskMax);
		}
		if ((Object)(object)staminaFill != (Object)null)
		{
			staminaFill.fillAmount = Mathf.Clamp01((float)s.Stamina / (float)s.StaminaMax);
		}
		if ((Object)(object)zoneText != (Object)null)
		{
			zoneText.text = zone;
		}
		if ((Object)(object)objectiveText != (Object)null)
		{
			objectiveText.text = "目标：" + s.Objective;
		}
		if ((Object)(object)promptText != (Object)null)
		{
			bool flag = !string.IsNullOrEmpty(prompt);
			promptPanel.SetActive(flag);
			if (flag)
			{
				promptText.text = prompt;
			}
		}
		UpdateTint(s.Phase);
	}

	public void SetZone(string zone)
	{
		if ((Object)(object)zoneText != (Object)null)
		{
			zoneText.text = zone;
		}
	}

	public void SetPrompt(string prompt)
	{
		bool flag = !string.IsNullOrEmpty(prompt);
		promptPanel.SetActive(flag);
		if (flag)
		{
			promptText.text = prompt;
		}
	}

	private void UpdateTint(string phase)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)tintImage == (Object)null))
		{
			if (phase == "night")
			{
				((Graphic)tintImage).color = new Color(0.06f, 0.1f, 0.28f, 0.42f);
			}
			else if (phase == "evening")
			{
				((Graphic)tintImage).color = new Color(0.95f, 0.44f, 0.18f, 0.2f);
			}
			else
			{
				((Graphic)tintImage).color = new Color(1f, 0.78f, 0.4f, 0.1f);
			}
		}
	}

	public void ShowToast(string text, Color color)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		toastRoot.SetActive(true);
		toastText.text = text;
		((Graphic)toastText).color = color;
		toastTimer = 3.4f;
		toastGroup.alpha = 1f;
	}

	public void Tick(float dt)
	{
		if (toastTimer > 0f)
		{
			toastTimer -= dt;
			if (toastTimer < 0.8f)
			{
				toastGroup.alpha = Mathf.Clamp01(toastTimer / 0.8f);
			}
			if (toastTimer <= 0f)
			{
				toastRoot.SetActive(false);
				toastTimer = 0f;
			}
		}
	}

	public void ShowModal(string title, string body, params ModalOption[] options)
	{
		ShowModalInternal(title, body, locked: false, options);
	}

	public void ShowCutscene(string[] lines, Action onDone)
	{
		ShowCutsceneAt(lines, 0, onDone);
	}

	private void ShowCutsceneAt(string[] lines, int index, Action onDone)
	{
		if (lines == null || lines.Length == 0)
		{
			if (onDone != null)
			{
				onDone();
			}
			return;
		}
		if (index >= lines.Length)
		{
			HideModal();
			if (onDone != null)
			{
				onDone();
			}
			return;
		}
		string body = lines[index];
		string label = ((index < lines.Length - 1) ? "继续" : "结束");
		ShowModal("剧情", body, new ModalOption(label, delegate
		{
			ShowCutsceneAt(lines, index + 1, onDone);
		}));
	}

	public void ShowGameOver(string title, string body, params ModalOption[] options)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		ShowModalInternal(title, body, locked: true, options);
		((Graphic)modalTitle).color = UIFactory.Hex("#e0806e");
	}

	private void ShowModalInternal(string title, string body, bool locked, ModalOption[] options)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		modalRoot.SetActive(true);
		ModalOpen = true;
		modalLocked = locked;
		modalTitle.text = title;
		((Graphic)modalTitle).color = UIFactory.Hex("#f4ead7");
		modalBody.text = body;
		for (int i = 0; i < modalButtons.Count; i++)
		{
			if ((Object)(object)modalButtons[i] != (Object)null)
			{
				Object.Destroy((Object)(object)modalButtons[i]);
			}
		}
		modalButtons.Clear();
		if (options == null || options.Length == 0)
		{
			options = new ModalOption[1]
			{
				new ModalOption("关闭", null)
			};
		}
		int num = Mathf.Min(options.Length, 3);
		float num2 = ((num >= 3) ? 188f : ((num == 2) ? 270f : 330f));
		float num3 = 12f;
		float num4 = (float)num * num2 + (float)(num - 1) * num3;
		float num5 = (620f - num4) * 0.5f;
		for (int j = 0; j < num; j++)
		{
			ModalOption opt = options[j];
			float x = num5 + (float)j * (num2 + num3);
			Button val = UIFactory.Button((Transform)(object)modalButtonsRoot, "Option" + j, opt.Label, x, 0f, num2, 48f, delegate
			{
				HideModal();
				if (opt.Action != null)
				{
					opt.Action();
				}
			});
			modalButtons.Add(((Component)val).gameObject);
		}
	}

	public void HideModal()
	{
		if (!modalLocked)
		{
			ModalOpen = false;
			modalRoot.SetActive(false);
		}
	}

	public void ForceHideModal()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		modalLocked = false;
		ModalOpen = false;
		modalRoot.SetActive(false);
		((Graphic)modalTitle).color = UIFactory.Hex("#f4ead7");
	}

	public void ShowPaint()
	{
		paintRoot.SetActive(true);
		PaintOpen = true;
		paintResult.text = "";
	}

	public void SetPaintMarker(float t)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)paintMarker == (Object)null))
		{
			((Graphic)paintMarker).rectTransform.anchoredPosition = new Vector2(Mathf.Clamp01(t) * 540f, 0f);
		}
	}

	public void SetPaintResult(string text, Color color)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		paintResult.text = text;
		((Graphic)paintResult).color = color;
	}

	public void HidePaint()
	{
		PaintOpen = false;
		paintRoot.SetActive(false);
	}

	public void SetFade(float alpha)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)fadeImage == (Object)null))
		{
			Color color = ((Graphic)fadeImage).color;
			color.a = alpha;
			((Graphic)fadeImage).color = color;
		}
	}
}
