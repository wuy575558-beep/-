using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameController : MonoBehaviour
{
	private enum Mode
	{
		Title,
		World,
		Interior,
		GameOver
	}

	private class GameEvent
	{
		public LegacyEvent Data;

		public GameEvent(LegacyEvent data)
		{
			Data = data;
		}
	}

	private class Interactable
	{
		public string Prompt;

		public Vector3 Position;

		public Action Action;

		public Interactable(string prompt, Vector3 position, Action action)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			Prompt = prompt;
			Position = position;
			Action = action;
		}
	}

	public GameState State;

	public GameHUD Hud;

	public PlayerAvatar Player;

	public StorySystem Story;

	private Camera cam;

	private GameObject worldRoot;

	private GameObject interiorRoot;

	private BuildingDef currentBuilding;

	private List<Interactable> interactables = new List<Interactable>();

	private Interactable nearest;

	private string currentPrompt = "";

	private string lastZone = "";

	private Mode mode;

	private bool painting;

	private float paintT;

	private float paintDir = 1f;

	private Rect camBounds = new Rect(0f, 0f, 8000f, 6000f);

	private const float InteriorX = 20000f;

	private bool autostart;

	private bool storyStart;

	private bool startOnStreet;

	private string enterId;

	private string shotPath;

	private float shotDelay = 2.5f;

	private bool quitAfterShot = true;

	private bool openPaint;

	private string testAction;

	private int auctionPrice;

	private int auctionStep;

	private int auctionBids;

	private int auctionMaxBids;

	private bool auctionGood;

	private bool auctionPlayerHolds;

	private string auctionHolder;

	public bool IsWorldMode => mode == Mode.World;

	public bool CanPlayerMove
	{
		get
		{
			if ((mode == Mode.World || mode == Mode.Interior) && Hud != null && !Hud.ModalOpen && !painting && !State.GameOver && !State.EventActive)
			{
				return !State.DialogueActive;
			}
			return false;
		}
	}

	private void Awake()
	{
		Application.targetFrameRate = 60;
		Application.runInBackground = true;
		BuildCamera();
		State = new GameState();
		Hud = new GameHUD();
		Hud.Build(this);
		Story = new StorySystem(this);
		BuildWorld();
		Hud.ShowTitle();
		mode = Mode.Title;
	}

	private void Start()
	{
		ParseArgs();
		if (autostart)
		{
			StartNewGame(load: false);
			if (startOnStreet)
			{
				ExitToStreet();
			}
			if (!string.IsNullOrEmpty(enterId))
			{
				BuildingDef buildingDef = GameData.Find(enterId);
				if (buildingDef != null)
				{
					EnterBuilding(buildingDef);
				}
			}
			if (openPaint)
			{
				StartPainting();
			}
			if (!string.IsNullOrEmpty(testAction))
			{
				RunTestAction();
			}
		}
		else if (storyStart)
		{
			StartNewGame(load: false);
		}
		if (!string.IsNullOrEmpty(shotPath))
		{
			((MonoBehaviour)this).StartCoroutine(CaptureShot());
		}
	}

	private void ParseArgs()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			string text = commandLineArgs[i];
			switch (text)
			{
			case "-autostart":
				autostart = true;
				continue;
			case "-story":
				storyStart = true;
				continue;
			case "-world":
				startOnStreet = true;
				continue;
			case "-paint":
				openPaint = true;
				continue;
			case "-enter":
				if (i + 1 < commandLineArgs.Length)
				{
					enterId = commandLineArgs[++i];
					continue;
				}
				break;
			}
			if (text == "-test" && i + 1 < commandLineArgs.Length)
			{
				testAction = commandLineArgs[++i];
			}
			else if (text == "-shot" && i + 1 < commandLineArgs.Length)
			{
				shotPath = commandLineArgs[++i];
			}
			else if (text == "-shotDelay" && i + 1 < commandLineArgs.Length)
			{
				float.TryParse(commandLineArgs[++i], out shotDelay);
			}
			else if (text == "-noquit")
			{
				quitAfterShot = false;
			}
		}
	}

	private IEnumerator CaptureShot()
	{
		yield return (object)new WaitForSeconds(shotDelay);
		try
		{
			string directoryName = Path.GetDirectoryName(shotPath);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			ScreenCapture.CaptureScreenshot(shotPath);
		}
		catch (Exception ex)
		{
			Debug.LogError((object)("Screenshot failed: " + ex.Message));
		}
		yield return (object)new WaitForSeconds(1.4f);
		if (quitAfterShot)
		{
			Application.Quit();
		}
	}

	private void BuildCamera()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("MainCamera");
		val.tag = "MainCamera";
		cam = val.AddComponent<Camera>();
		cam.orthographic = true;
		cam.orthographicSize = 300f;
		cam.clearFlags = (CameraClearFlags)2;
		cam.backgroundColor = UIFactory.Hex("#17100c");
		cam.nearClipPlane = 0.1f;
		cam.farClipPlane = 1000f;
		val.transform.position = new Vector3(4000f, 3000f, -10f);
		val.AddComponent<AudioListener>();
		if ((Object)(object)Object.FindObjectOfType<EventSystem>() == (Object)null)
		{
			GameObject val2 = new GameObject("EventSystem");
			val2.AddComponent<EventSystem>();
			val2.AddComponent<StandaloneInputModule>();
		}
	}

	private void BuildWorld()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)worldRoot != (Object)null)
		{
			Object.Destroy((Object)(object)worldRoot);
		}
		interactables.Clear();
		nearest = null;
		worldRoot = new GameObject("World");
		SpriteFactory.Rect(worldRoot.transform, "Base", 4000f, 3000f, 8000f, 6000f, UIFactory.Hex("#1b1511"), -10000);
		for (int i = 0; i < GameData.Zones.Length; i++)
		{
			ZoneDef zoneDef = GameData.Zones[i];
			SpriteFactory.Rect(worldRoot.transform, "Zone_" + zoneDef.Key, zoneDef.X + zoneDef.W * 0.5f, zoneDef.Y + zoneDef.H * 0.5f, zoneDef.W, zoneDef.H, zoneDef.Floor, -9000 + i);
		}
		for (int j = 0; j <= 8000; j += 400)
		{
			SpriteFactory.Rect(worldRoot.transform, "GridV", j, 3000f, 2f, 6000f, new Color(1f, 1f, 1f, 0.025f), -8900);
		}
		for (int k = 0; k <= 6000; k += 400)
		{
			SpriteFactory.Rect(worldRoot.transform, "GridH", 4000f, k, 8000f, 2f, new Color(1f, 1f, 1f, 0.025f), -8900);
		}
		BuildRoad(4000f, 4100f, 8000f, 140f, horizontal: true);
		BuildRoad(4000f, 1100f, 8000f, 140f, horizontal: true);
		BuildRoad(900f, 3000f, 90f, 6000f, horizontal: false);
		BuildRoad(2500f, 3000f, 90f, 6000f, horizontal: false);
		BuildRoad(4100f, 3000f, 90f, 6000f, horizontal: false);
		BuildRoad(5700f, 3000f, 90f, 6000f, horizontal: false);
		BuildRoad(7350f, 3000f, 90f, 6000f, horizontal: false);
		BuildGarden(6550f, 4620f, 1320f, 680f);
		BuildGarden(300f, 4280f, 900f, 120f);
		for (int l = 0; l < GameData.Buildings.Length; l++)
		{
			BuildBuilding(GameData.Buildings[l], l);
		}
		for (int m = 0; m < 24; m++)
		{
			float x = 120f + (float)(m % 8) * 980f;
			float y = 160f + (float)(m / 8) * 2210f;
			BuildLamp(x, y);
		}
		for (int n = 0; n < 26; n++)
		{
			float num = 160f + (float)n * 313f % 7700f;
			float y2 = 180f + (float)n * 577f % 5650f;
			if (!(Mathf.Abs(num - 4000f) < 200f))
			{
				BuildTree(num, y2, 0.8f + (float)(n % 4) * 0.12f);
			}
		}
		Sprite[] frames = PlayerSpriteLibrary.Load();
		if ((Object)(object)Player != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)Player).gameObject);
		}
		GameObject val = SpriteFactory.Player(((Component)this).transform, frames);
		Player = val.GetComponent<PlayerAvatar>();
		Player.Game = this;
		Player.Teleport(new Vector3(350f, 3650f, 0f));
		Player.FaceDown();
		SetCameraBounds(0f, 0f, 8000f, 6000f);
		SnapCamera();
	}

	private void BuildRoad(float cx, float cy, float w, float h, bool horizontal)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		SpriteFactory.Rect(worldRoot.transform, "Road", cx, cy, w, h, UIFactory.Hex("#26221f"), -8000);
		SpriteFactory.Rect(worldRoot.transform, "RoadEdge", cx, cy + (horizontal ? (h * 0.5f) : 0f), horizontal ? w : 4f, horizontal ? 4f : h, new Color(0.82f, 0.68f, 0.45f, 0.12f), -7999);
		if (horizontal)
		{
			for (float num = 40f; num < 8000f; num += 100f)
			{
				SpriteFactory.Rect(worldRoot.transform, "Dash", num, cy, 42f, 5f, new Color(0.9f, 0.8f, 0.58f, 0.25f), -7998);
			}
		}
		else
		{
			for (float num2 = 40f; num2 < 6000f; num2 += 100f)
			{
				SpriteFactory.Rect(worldRoot.transform, "Dash", cx, num2, 5f, 42f, new Color(0.9f, 0.8f, 0.58f, 0.25f), -7998);
			}
		}
	}

	private void BuildGarden(float x, float y, float w, float h)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		SpriteFactory.Rect(worldRoot.transform, "Garden", x + w * 0.5f, y + h * 0.5f, w, h, UIFactory.Hex("#3d4f35"), -8500);
		for (int i = 0; i < 8; i++)
		{
			BuildTree(x + 80f + (float)i * 173f % Mathf.Max(100f, w - 160f), y + 60f + (float)i * 97f % Mathf.Max(80f, h - 100f), 0.8f + (float)(i % 3) * 0.15f);
		}
	}

	private void BuildTree(float x, float y, float scale)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		int num = 10000 - Mathf.RoundToInt(y);
		SpriteFactory.Rect(worldRoot.transform, "Trunk", x, y + 18f * scale, 10f * scale, 36f * scale, UIFactory.Hex("#4a3020"), num - 1);
		SpriteFactory.CircleSprite(worldRoot.transform, "Canopy", x, y + 58f * scale, 72f * scale, 62f * scale, UIFactory.Hex("#4e6844"), num);
		SpriteFactory.CircleSprite(worldRoot.transform, "Canopy2", x - 18f * scale, y + 68f * scale, 46f * scale, 42f * scale, UIFactory.Hex("#5f7a4f"), num + 1);
	}

	private void BuildLamp(float x, float y)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		int num = 10000 - Mathf.RoundToInt(y);
		SpriteFactory.Rect(worldRoot.transform, "LampPole", x, y + 45f, 6f, 90f, UIFactory.Hex("#3a332c"), num);
		SpriteFactory.CircleSprite(worldRoot.transform, "LampGlow", x, y + 96f, 52f, 52f, new Color(1f, 0.78f, 0.38f, 0.08f), num + 1);
		SpriteFactory.CircleSprite(worldRoot.transform, "Lamp", x, y + 96f, 16f, 16f, new Color(1f, 0.88f, 0.58f, 0.95f), num + 2);
	}

	private void BuildBuilding(BuildingDef b, int index)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		int num = 10000 - Mathf.RoundToInt(b.Y);
		GameObject val = new GameObject("B_" + b.Id);
		val.transform.SetParent(worldRoot.transform, false);
		val.transform.position = new Vector3(b.X + b.W * 0.5f, b.Y, 0f);
		Color val2 = BodyColor(b, index);
		Color color = Color.Lerp(val2, Color.white, 0.16f);
		Color color2 = Color.Lerp(val2, Color.black, 0.36f);
		Color color3 = Color.Lerp(val2, Color.black, 0.62f);
		Color val3 = UIFactory.Hex("#3a2418");
		SpriteFactory.Rect(val.transform, "Shadow", 0f, 6f, b.W + 18f, 20f, new Color(0f, 0f, 0f, 0.28f), num - 2);
		SpriteFactory.Rect(val.transform, "Body", 0f, b.H * 0.5f, b.W, b.H, val2, num);
		SpriteFactory.Rect(val.transform, "LeftTrim", (0f - b.W) * 0.5f + 7f, b.H * 0.5f, 12f, b.H - 8f, color, num + 1);
		SpriteFactory.Rect(val.transform, "RightTrim", b.W * 0.5f - 7f, b.H * 0.5f, 12f, b.H - 8f, color, num + 1);
		SpriteFactory.Rect(val.transform, "Roof", 0f, b.H + 6f, b.W + 18f, 20f, color2, num + 2);
		SpriteFactory.Rect(val.transform, "Sign", 0f, b.H - 40f, b.W * 0.58f, 26f, color3, num + 3);
		SpriteFactory.Rect(val.transform, "SignMark", (0f - b.W) * 0.15f, b.H - 40f, b.W * 0.18f, 4f, new Color(0.94f, 0.85f, 0.65f, 0.72f), num + 4);
		SpriteFactory.Rect(val.transform, "SignMark2", 0f, b.H - 40f, b.W * 0.1f, 4f, new Color(0.94f, 0.85f, 0.65f, 0.72f), num + 4);
		int num2 = ((b.W > 280f) ? 3 : 2);
		for (int i = 0; i < num2; i++)
		{
			float cx = ((num2 == 3) ? ((float)(i - 1) * b.W * 0.27f) : ((i == 0) ? ((0f - b.W) * 0.2f) : (b.W * 0.2f)));
			SpriteFactory.Rect(val.transform, "Window", cx, b.H * 0.58f, 38f, 32f, new Color(1f, 0.8f, 0.46f, 0.72f), num + 3);
			SpriteFactory.Rect(val.transform, "WindowBar", cx, b.H * 0.58f, 4f, 32f, new Color(0.15f, 0.1f, 0.07f, 0.8f), num + 4);
		}
		SpriteFactory.Rect(val.transform, "Door", 0f, 31f, 54f, 64f, val3, num + 5);
		SpriteFactory.Rect(val.transform, "DoorEdge", 0f, 31f, 44f, 54f, Color.Lerp(val3, Color.white, 0.12f), num + 6);
		SpriteFactory.Rect(val.transform, "Knob", 18f, 33f, 6f, 6f, UIFactory.Hex("#d8b05a"), num + 7);
		SpriteFactory.Rect(val.transform, "Awning", 0f, 68f, b.W * 0.42f, 10f, color, num + 7);
		BoxCollider2D obj = val.AddComponent<BoxCollider2D>();
		obj.size = new Vector2(b.W - 12f, b.H - 8f);
		((Collider2D)obj).offset = new Vector2(0f, (b.H - 8f) * 0.5f);
	}

	private Color BodyColor(BuildingDef b, int index)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		Color[] array = (Color[])(object)new Color[6]
		{
			UIFactory.Hex("#4a5a68"),
			UIFactory.Hex("#6d3a34"),
			UIFactory.Hex("#6a5a3a"),
			UIFactory.Hex("#3a2f4a"),
			UIFactory.Hex("#556070"),
			UIFactory.Hex("#7a6a4a")
		};
		Color[] array2 = (Color[])(object)new Color[5]
		{
			UIFactory.Hex("#5a4a3a"),
			UIFactory.Hex("#3d5548"),
			UIFactory.Hex("#4a4a52"),
			UIFactory.Hex("#50596a"),
			UIFactory.Hex("#6a5140")
		};
		Color[] array3 = (Color[])(object)new Color[5]
		{
			UIFactory.Hex("#33333b"),
			UIFactory.Hex("#554463"),
			UIFactory.Hex("#4a3a2a"),
			UIFactory.Hex("#3a2a34"),
			UIFactory.Hex("#44443c")
		};
		Color[] array4 = (Color[])(object)new Color[5]
		{
			UIFactory.Hex("#4a4a48"),
			UIFactory.Hex("#3f4a52"),
			UIFactory.Hex("#55402a"),
			UIFactory.Hex("#40565a"),
			UIFactory.Hex("#53574a")
		};
		Color[] array5 = array;
		if (b.Zone == "academy")
		{
			array5 = array2;
		}
		else if (b.Zone == "blackmarket")
		{
			array5 = array3;
		}
		else if (b.Zone == "industry")
		{
			array5 = array4;
		}
		return array5[index % array5.Length];
	}

	private void SetCameraBounds(float x, float y, float w, float h)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		camBounds = new Rect(x, y, w, h);
	}

	private void SnapCamera()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)cam == (Object)null) && !((Object)(object)Player == (Object)null))
		{
			float orthographicSize = cam.orthographicSize;
			float num = orthographicSize * cam.aspect;
			float x = ((Component)Player).transform.position.x;
			float num2 = ((Component)Player).transform.position.y + 55f;
			x = Mathf.Clamp(x, ((Rect)(ref camBounds)).xMin + num, ((Rect)(ref camBounds)).xMax - num);
			num2 = Mathf.Clamp(num2, ((Rect)(ref camBounds)).yMin + orthographicSize, ((Rect)(ref camBounds)).yMax - orthographicSize);
			if (((Rect)(ref camBounds)).width <= num * 2f)
			{
				x = ((Rect)(ref camBounds)).center.x;
			}
			if (((Rect)(ref camBounds)).height <= orthographicSize * 2f)
			{
				num2 = ((Rect)(ref camBounds)).center.y;
			}
			((Component)cam).transform.position = new Vector3(x, num2, -10f);
		}
	}

	private void FollowCamera(float dt)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)cam == (Object)null) && !((Object)(object)Player == (Object)null))
		{
			float orthographicSize = cam.orthographicSize;
			float num = orthographicSize * cam.aspect;
			float x = ((Component)Player).transform.position.x;
			float num2 = ((Component)Player).transform.position.y + 55f;
			x = Mathf.Clamp(x, ((Rect)(ref camBounds)).xMin + num, ((Rect)(ref camBounds)).xMax - num);
			num2 = Mathf.Clamp(num2, ((Rect)(ref camBounds)).yMin + orthographicSize, ((Rect)(ref camBounds)).yMax - orthographicSize);
			if (((Rect)(ref camBounds)).width <= num * 2f)
			{
				x = ((Rect)(ref camBounds)).center.x;
			}
			if (((Rect)(ref camBounds)).height <= orthographicSize * 2f)
			{
				num2 = ((Rect)(ref camBounds)).center.y;
			}
			Vector3 val = default(Vector3);
			((Vector3)(ref val))..ctor(x, num2, -10f);
			((Component)cam).transform.position = Vector3.Lerp(((Component)cam).transform.position, val, 1f - Mathf.Exp(-8f * dt));
		}
	}

	private void Update()
	{
		if (Hud == null)
		{
			return;
		}
		Hud.Tick(Time.deltaTime);
		FollowCamera(Time.deltaTime);
		UpdateHud();
		if (Hud.ModalOpen)
		{
			if (Input.GetKeyDown((KeyCode)27))
			{
				Hud.HideModal();
			}
		}
		else if (mode == Mode.Title)
		{
			if (Input.GetKeyDown((KeyCode)13) || Input.GetKeyDown((KeyCode)271) || Input.GetKeyDown((KeyCode)32))
			{
				StartNewGame(load: false);
			}
		}
		else
		{
			if (mode == Mode.GameOver)
			{
				return;
			}
			if (painting)
			{
				UpdatePainting(Time.deltaTime);
				return;
			}
			if (mode == Mode.World || mode == Mode.Interior)
			{
				UpdateNearest();
				if (Input.GetKeyDown((KeyCode)101) && nearest != null)
				{
					nearest.Action();
				}
				if (Input.GetKeyDown((KeyCode)27) && mode == Mode.Interior)
				{
					ExitInterior();
				}
			}
			if (mode == Mode.World)
			{
				Story.UpdateStreet();
			}
		}
	}

	private void UpdateNearest()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		nearest = null;
		currentPrompt = "";
		if ((Object)(object)Player == (Object)null)
		{
			return;
		}
		Vector2 val = Vector2.op_Implicit(((Component)Player).transform.position);
		float num = 88f;
		if (mode == Mode.World)
		{
			for (int i = 0; i < GameData.Buildings.Length; i++)
			{
				BuildingDef b = GameData.Buildings[i];
				float num2 = Vector2.Distance(val, b.Door);
				if (num2 < num)
				{
					num = num2;
					nearest = new Interactable("E 进入 " + b.Name, new Vector3(b.Door.x, b.Door.y, 0f), delegate
					{
						EnterBuilding(b);
					});
				}
			}
		}
		else if (mode == Mode.Interior)
		{
			for (int j = 0; j < interactables.Count; j++)
			{
				Interactable interactable = interactables[j];
				float num3 = Vector2.Distance(val, Vector2.op_Implicit(interactable.Position));
				if (num3 < num)
				{
					num = num3;
					nearest = interactable;
				}
			}
		}
		if (nearest != null)
		{
			currentPrompt = nearest.Prompt;
		}
		Hud.SetPrompt(currentPrompt);
	}

	private void UpdateHud()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		string text = "街头";
		if (mode == Mode.Interior && currentBuilding != null)
		{
			ZoneDef zoneDef = GameData.ZoneAt(currentBuilding.X, currentBuilding.Y);
			text = currentBuilding.Name + " · " + ((zoneDef != null) ? zoneDef.Name : "画廊街");
		}
		else if (mode == Mode.World && (Object)(object)Player != (Object)null)
		{
			ZoneDef zoneDef2 = GameData.ZoneAt(((Component)Player).transform.position.x, ((Component)Player).transform.position.y);
			text = ((zoneDef2 != null) ? (zoneDef2.Name + " · " + zoneDef2.Sub) : "画廊街 · OUTSIDE");
		}
		if (text != lastZone)
		{
			lastZone = text;
			Hud.SetZone(text);
		}
		Hud.UpdateHud(State, text, currentPrompt);
	}

	private void RunTestAction()
	{
		string text = testAction;
		if (text == null)
		{
			return;
		}
		switch (text)
		{
		case "sell":
			State.InventoryGood = 2;
			State.Inventory = 3;
			EnterBuilding(GameData.Find("gallery"));
			SellMenu(auction: false);
			break;
		case "sellapply":
			State.InventoryGood = 1;
			EnterBuilding(GameData.Find("gallery"));
			SellPainting(good: true, auction: false, 1200);
			break;
		case "auction":
			State.InventoryGood = 2;
			State.Inventory = 3;
			EnterBuilding(GameData.Find("auction"));
			SellMenu(auction: true);
			break;
		case "poolapply":
		{
			State.Money = 10000;
			BuildingDef buildingDef = GameData.Find("club");
			EnterBuilding(buildingDef);
			ApplyPool(GameData.GetPool(buildingDef.Pool));
			break;
		}
		case "ending":
			State.Risk = State.RiskMax;
			CheckEnding();
			break;
		case "bank":
			EnterBuilding(GameData.Find("bank"));
			BankMenu();
			break;
		case "assoc":
			EnterBuilding(GameData.Find("association"));
			AssociationMenu();
			break;
		case "cafe":
			EnterBuilding(GameData.Find("cafe"));
			CafeMenu();
			break;
		case "kchoice":
			Story.OpenKChoice();
			break;
		case "acceptk":
			Story.AcceptK();
			break;
		case "events":
		{
			GameEvent gameEvent = PickRandomEvent();
			if (gameEvent != null)
			{
				ShowEvent(gameEvent, "第 " + State.Day + " 天 · 街头传闻");
			}
			break;
		}
		case "tax":
			State.Day = 30;
			ShowTaxEvent("第 30 天 · 税务申报日");
			break;
		case "auctionrun":
			State.InventoryGood = 2;
			State.Inventory = 3;
			EnterBuilding(GameData.Find("auction"));
			StartAuction(30000, 10000);
			break;
		case "questconsign":
			State.HasMetK = true;
			State.Quest = new QuestState
			{
				Id = 1,
				Title = "第一桶金",
				Desc = "去拍卖行把老K的 3 幅画变现。",
				Status = "active"
			};
			State.QuestId = 1;
			State.Inventory = 3;
			EnterBuilding(GameData.Find("auction"));
			AuctionMenu();
			break;
		case "questapply":
			State.HasMetK = true;
			State.Quest = new QuestState
			{
				Id = 1,
				Title = "第一桶金",
				Desc = "去拍卖行把老K的 3 幅画变现。",
				Status = "active"
			};
			State.QuestId = 1;
			State.Inventory = 3;
			EnterBuilding(GameData.Find("auction"));
			ConsignForQuest();
			break;
		case "pool":
		{
			BuildingDef b = GameData.Find("club");
			EnterBuilding(b);
			PoolMenu(b);
			break;
		}
		case "computer":
			EnterBuilding(GameData.Studio);
			ComputerMenu();
			break;
		case "insurance":
			EnterBuilding(GameData.Find("jewelry"));
			InsuranceMenu();
			break;
		case "fair":
			EnterBuilding(GameData.Find("artcollege"));
			FairMenu();
			break;
		case "blindbox":
			State.FailCount = 3;
			EnterBuilding(GameData.Find("artfund"));
			BlindboxMenu();
			break;
		case "ikea":
			State.Fame = 2000;
			EnterBuilding(GameData.Find("golf"));
			IkeaMenu();
			break;
		case "trust":
			State.Money = 6000000;
			EnterBuilding(GameData.Find("offshore"));
			TrustMenu();
			break;
		case "sleep":
			State.Phase = "night";
			Sleep();
			break;
		case "hot":
			HotSearch();
			break;
		case "paintgood":
			StartPainting();
			paintT = 0.5f;
			ResolvePainting();
			break;
		case "paintfail":
			StartPainting();
			paintT = 0.08f;
			ResolvePainting();
			break;
		}
	}

	public void StartNewGame(bool load)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (load)
		{
			GameState gameState = GameState.Load();
			if (gameState == null)
			{
				Hud.ShowToast("没有找到存档，开始新游戏", UIFactory.Hex("#e2b063"));
				State = new GameState();
			}
			else
			{
				State = gameState;
			}
		}
		else
		{
			State = new GameState();
			GameState.DeleteSave();
		}
		State.GameOver = false;
		painting = false;
		Hud.ForceHideModal();
		Hud.HidePaint();
		Hud.HideTitle();
		Hud.SetHudVisible(visible: true);
		EnterBuilding(GameData.Studio);
		if (load)
		{
			Hud.ShowToast("读档成功。第 " + State.Day + " 天，继续。", UIFactory.Hex("#e2c58e"));
		}
		else if (autostart)
		{
			Hud.ShowToast("第 1 天。先去画架前按 E 画一张画。", UIFactory.Hex("#e2c58e"));
		}
		else
		{
			Story.BeginNewGame();
		}
	}

	public void EnterCafeForStory()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		BuildingDef buildingDef = GameData.Find("cafe");
		if (buildingDef != null)
		{
			EnterBuilding(buildingDef);
			Player.Teleport(new Vector3(20430f, 250f, 0f));
			Player.FaceDown();
			SnapCamera();
		}
	}

	public void RestartGame()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		Hud.ForceHideModal();
		State = new GameState();
		GameState.DeleteSave();
		painting = false;
		Hud.HidePaint();
		Hud.SetHudVisible(visible: true);
		if ((Object)(object)interiorRoot != (Object)null)
		{
			Object.Destroy((Object)(object)interiorRoot);
			interiorRoot = null;
		}
		if ((Object)(object)worldRoot != (Object)null)
		{
			worldRoot.SetActive(true);
		}
		EnterBuilding(GameData.Studio);
		Hud.ShowToast("重新开始。这次别把风险堆到 100。", UIFactory.Hex("#e2c58e"));
	}

	public void QuitGame()
	{
		Application.Quit();
	}

	private void EnterBuilding(BuildingDef b)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)worldRoot != (Object)null)
		{
			worldRoot.SetActive(false);
		}
		if ((Object)(object)interiorRoot != (Object)null)
		{
			Object.Destroy((Object)(object)interiorRoot);
		}
		currentBuilding = b;
		BuildInterior(b);
		mode = Mode.Interior;
		nearest = null;
		currentPrompt = "";
		Player.Teleport(new Vector3(20400f, 200f, 0f));
		Player.FaceDown();
		SetCameraBounds(20000f, 0f, 800f, 600f);
		SnapCamera();
		Hud.SetPrompt("");
		Hud.SetZone(b.Name + " · " + ZoneName(b));
		Hud.ShowToast("进入「" + b.Name + "」", UIFactory.Hex("#e2c58e"));
	}

	private string ZoneName(BuildingDef b)
	{
		ZoneDef zoneDef = GameData.ZoneAt(b.X, b.Y);
		if (zoneDef == null)
		{
			return "画廊街";
		}
		return zoneDef.Name;
	}

	private void ExitToStreet()
	{
		if (mode == Mode.Interior)
		{
			ExitInterior();
		}
	}

	private void ExitInterior()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		if (currentBuilding != null)
		{
			BuildingDef buildingDef = currentBuilding;
			if ((Object)(object)interiorRoot != (Object)null)
			{
				Object.Destroy((Object)(object)interiorRoot);
			}
			interiorRoot = null;
			if ((Object)(object)worldRoot != (Object)null)
			{
				worldRoot.SetActive(true);
			}
			Player.Teleport(new Vector3(buildingDef.X + buildingDef.W * 0.5f, buildingDef.Y - 86f, 0f));
			Player.FaceDown();
			currentBuilding = null;
			mode = Mode.World;
			interactables.Clear();
			nearest = null;
			currentPrompt = "";
			SetCameraBounds(0f, 0f, 8000f, 6000f);
			SnapCamera();
			Hud.SetPrompt("");
			Hud.SetZone(ZoneName(buildingDef));
			Hud.ShowToast("回到街道", UIFactory.Hex("#c9b997"));
		}
	}

	private void BuildInterior(BuildingDef b)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		interiorRoot = new GameObject("Interior_" + b.Id);
		interiorRoot.transform.position = new Vector3(20000f, 0f, 0f);
		interactables.Clear();
		Color color = UIFactory.Hex("#3a2b21");
		ZoneDef zoneDef = GameData.ZoneAt(b.X, b.Y);
		if (zoneDef != null)
		{
			color = Color.Lerp(zoneDef.Floor, UIFactory.Hex("#2a1d15"), 0.35f);
		}
		SpriteFactory.Rect(interiorRoot.transform, "Floor", 400f, 300f, 800f, 600f, color, -1000);
		for (int i = 40; i < 590; i += 40)
		{
			SpriteFactory.Rect(interiorRoot.transform, "Plank", 400f, i, 760f, 2f, new Color(0f, 0f, 0f, 0.08f), -990);
		}
		AddWall(400f, 580f, 800f, 40f, UIFactory.Hex("#2a1d15"));
		AddWall(15f, 300f, 30f, 600f, UIFactory.Hex("#2a1d15"));
		AddWall(785f, 300f, 30f, 600f, UIFactory.Hex("#2a1d15"));
		AddWall(200f, 15f, 360f, 30f, UIFactory.Hex("#2a1d15"));
		AddWall(600f, 15f, 360f, 30f, UIFactory.Hex("#2a1d15"));
		SpriteFactory.Rect(interiorRoot.transform, "Rug", 400f, 260f, 420f, 220f, new Color(0.24f, 0.14f, 0.1f, 0.65f), -980);
		SpriteFactory.Rect(interiorRoot.transform, "RugEdge", 400f, 260f, 430f, 8f, new Color(0.65f, 0.45f, 0.2f, 0.25f), -979);
		for (int j = 0; j < 3; j++)
		{
			float cx = 250f + (float)j * 150f;
			SpriteFactory.Rect(interiorRoot.transform, "Frame", cx, 500f, 92f, 66f, UIFactory.Hex("#6d452b"), 10);
			SpriteFactory.Rect(interiorRoot.transform, "Canvas", cx, 500f, 74f, 50f, (Color)(j switch
			{
				1 => UIFactory.Hex("#a86a4f"), 
				0 => UIFactory.Hex("#6f8a9c"), 
				_ => UIFactory.Hex("#7c8f63"), 
			}), 11);
		}
		if (b.Id == "studio")
		{
			BuildStudioInterior();
		}
		else
		{
			BuildCounterInterior(b, zoneDef);
			interactables.Add(new Interactable("E 和「" + b.Name + "」老板谈谈", new Vector3(20600f, 345f, 0f), delegate
			{
				BuildingAction(b);
			}));
		}
		interactables.Add(new Interactable("E 回到街道", new Vector3(20400f, 66f, 0f), ExitInterior));
		SpriteFactory.Rect(interiorRoot.transform, "ExitDoor", 400f, 44f, 70f, 86f, UIFactory.Hex("#4a2d1b"), 300);
		SpriteFactory.Rect(interiorRoot.transform, "ExitKnob", 424f, 38f, 6f, 6f, UIFactory.Hex("#d8b05a"), 301);
	}

	private void AddWall(float cx, float cy, float w, float h, Color color)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		((Component)SpriteFactory.Rect(interiorRoot.transform, "Wall", cx, cy, w, h, color, 500)).gameObject.AddComponent<BoxCollider2D>().size = Vector2.one;
	}

	private void BuildStudioInterior()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		SpriteFactory.Rect(interiorRoot.transform, "Bed", 140f, 420f, 140f, 96f, UIFactory.Hex("#70472d"), 20);
		SpriteFactory.Rect(interiorRoot.transform, "BedSheet", 140f, 424f, 124f, 74f, UIFactory.Hex("#e7ded0"), 21);
		SpriteFactory.Rect(interiorRoot.transform, "BedBlanket", 140f, 402f, 124f, 30f, UIFactory.Hex("#6e94ad"), 22);
		SpriteFactory.Rect(interiorRoot.transform, "Pillow", 105f, 444f, 40f, 22f, UIFactory.Hex("#f4eee2"), 23);
		SpriteFactory.Rect(interiorRoot.transform, "EaselLeg1", 610f, 380f, 10f, 130f, UIFactory.Hex("#6f4327"), 40);
		SpriteFactory.Rect(interiorRoot.transform, "EaselLeg2", 660f, 380f, 10f, 130f, UIFactory.Hex("#6f4327"), 40);
		SpriteFactory.Rect(interiorRoot.transform, "EaselLeg3", 635f, 380f, 8f, 150f, UIFactory.Hex("#59351f"), 39);
		SpriteFactory.Rect(interiorRoot.transform, "CanvasBack", 635f, 430f, 92f, 112f, UIFactory.Hex("#7b4e2e"), 41);
		SpriteFactory.Rect(interiorRoot.transform, "CanvasPaper", 635f, 432f, 72f, 92f, UIFactory.Hex("#ead7ae"), 42);
		SpriteFactory.Rect(interiorRoot.transform, "PaintBlue", 620f, 450f, 30f, 24f, UIFactory.Hex("#62809b"), 43);
		SpriteFactory.Rect(interiorRoot.transform, "PaintGreen", 648f, 420f, 28f, 18f, UIFactory.Hex("#83a77b"), 43);
		SpriteFactory.Rect(interiorRoot.transform, "PaintRed", 650f, 458f, 10f, 30f, UIFactory.Hex("#c76f58"), 44);
		interactables.Add(new Interactable("E 作画（消耗 20 体力）", new Vector3(20635f, 380f, 0f), StartPainting));
		interactables.Add(new Interactable("E 睡觉 / 推进时段", new Vector3(20140f, 400f, 0f), Sleep));
		interactables.Add(new Interactable("E 打开电脑", new Vector3(20690f, 170f, 0f), ComputerMenu));
		SpriteFactory.Rect(interiorRoot.transform, "Desk", 690f, 145f, 120f, 60f, UIFactory.Hex("#5a3721"), 30);
		SpriteFactory.Rect(interiorRoot.transform, "Monitor", 690f, 190f, 62f, 48f, UIFactory.Hex("#2b2928"), 31);
		SpriteFactory.Rect(interiorRoot.transform, "Screen", 690f, 192f, 52f, 36f, UIFactory.Hex("#2b4a35"), 32);
		SpriteFactory.Rect(interiorRoot.transform, "ScreenLine", 690f, 204f, 34f, 3f, UIFactory.Hex("#8dd67b"), 33);
	}

	private void BuildCounterInterior(BuildingDef b, ZoneDef z)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		Color color = UIFactory.Hex("#4a2e1c");
		SpriteFactory.Rect(interiorRoot.transform, "Counter", 600f, 300f, 190f, 90f, color, 80);
		SpriteFactory.Rect(interiorRoot.transform, "CounterTop", 600f, 342f, 204f, 14f, UIFactory.Hex("#8a5a36"), 81);
		SpriteFactory.Rect(interiorRoot.transform, "CounterPanel", 600f, 290f, 168f, 58f, UIFactory.Hex("#5c3821"), 82);
		SpriteFactory.Person(interiorRoot.transform, "Npc", 600f, 352f, UIFactory.Hex("#3d4e5e"), UIFactory.Hex("#d8b08a"), 90);
		if (b.Id == "gallery" || b.Id == "topgallery" || b.Id == "auction" || b.Id == "sotheby")
		{
			SpriteFactory.Rect(interiorRoot.transform, "Pedestal", 220f, 300f, 70f, 90f, UIFactory.Hex("#5f4a35"), 70);
			SpriteFactory.Rect(interiorRoot.transform, "Sculpture", 220f, 370f, 46f, 56f, UIFactory.Hex("#8a6a4a"), 71);
		}
		else if (b.Id == "bank")
		{
			SpriteFactory.Rect(interiorRoot.transform, "Safe", 200f, 380f, 100f, 120f, UIFactory.Hex("#33383c"), 70);
			SpriteFactory.Rect(interiorRoot.transform, "SafeDial", 200f, 380f, 30f, 30f, UIFactory.Hex("#b9a06a"), 71);
		}
		else if (b.Id == "cafe")
		{
			SpriteFactory.Rect(interiorRoot.transform, "Table", 220f, 300f, 90f, 70f, UIFactory.Hex("#6d452b"), 70);
			SpriteFactory.Rect(interiorRoot.transform, "Cup", 220f, 342f, 18f, 16f, UIFactory.Hex("#e8ddc8"), 71);
		}
		else if (b.Id == "association")
		{
			SpriteFactory.Rect(interiorRoot.transform, "Plaque", 220f, 470f, 120f, 70f, UIFactory.Hex("#8a6a32"), 70);
			SpriteFactory.Rect(interiorRoot.transform, "PlaqueInner", 220f, 470f, 100f, 50f, UIFactory.Hex("#c9a45a"), 71);
		}
	}

	private void FairMenu()
	{
		Hud.ShowModal("国际艺术大展 · 入口", "“红毯三米，签名墙两米。真正的艺术在相机里，不在画上。”\n\n红毯名额 ¥200,000，名气 +500；终身成就奖 ¥500,000，洗白 +200，风险 -30，学院派 -18。", new ModalOption("走红毯", delegate
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(200000))
			{
				State.AddFame(500);
				State.AdjustReputation("media", 12);
				State.FairOpen = true;
				State.FairDay = State.Day;
				Hud.ShowToast("你在红毯上走了 30 秒，摄影师喊了 47 次「看这里」。名气 +500", UIFactory.Hex("#e7c36a"));
				State.Save();
			}
		}), new ModalOption("买奖", delegate
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(500000))
			{
				State.Whitewash = Mathf.Min(999, State.Whitewash + 200);
				State.ReduceRisk(30);
				State.AdjustReputation("traditional", -18);
				State.AdjustReputation("media", 6);
				Hud.ShowToast("终身成就奖到手：洗白 +200，风险 -30。学院群里刷屏：「这奖是批发的？」", UIFactory.Hex("#e2c58e"));
				State.Save();
			}
		}), new ModalOption("离开", null));
	}

	private void BlindboxMenu()
	{
		string body = "“五十块一个，里面是艺术。五万块一个，里面也是艺术。你猜哪个是废纸？”\n\n废稿 " + State.FailCount + " 张，已售 " + State.BlindBoxCount + " 个。";
		Hud.ShowModal("废稿盲盒贩售机", body, new ModalOption("卖一个", delegate
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			if (State.FailCount <= 0)
			{
				Hud.ShowToast("没有废稿，先去画架前画毁几张。", UIFactory.Hex("#e07a5f"));
			}
			else
			{
				State.FailCount--;
				State.BlindBoxCount++;
				GainMoney(50000, "盲盒销售");
				State.AddFame(30);
				State.AddRisk(2);
				State.AdjustReputation("dealer", 4);
				if (Random.value < 0.01f)
				{
					State.InventoryGood++;
					Hud.ShowToast("买家开出你的精品画！他发帖说 «这是今年最值的五万块»，精品画 +1", UIFactory.Hex("#8fc58a"));
				}
				else
				{
					Hud.ShowToast("盲盒售出 +¥50,000，买家拆开是一张揉皱的废纸，正在评论区骂娘。", UIFactory.Hex("#e2c58e"));
				}
				State.Save();
			}
		}), new ModalOption("不卖了，机器太掉价", null));
	}

	private void IkeaMenu()
	{
		bool gate = State.Fame > 1500;
		string body = "“您的画印在抱枕上，销量比挂墙上高一百倍。艺术应该走进千家万户的客厅。”\n\n" + (State.IkeaDeal ? "联名中：每日版权费 = 名气 × 20，风险 > 80 时索赔 ¥500,000。" : "门槛：名气 > 1500。日版权费 = 名气 × 20，爆雷索赔 ¥500,000。");
		Hud.ShowModal("宜家家居 · 联名授权", body, new ModalOption(State.IkeaDeal ? "联名中" : "签联名合同", delegate
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			if (State.IkeaDeal)
			{
				Hud.ShowToast("合同还在有效期。", UIFactory.Hex("#e2b063"));
			}
			else if (!gate)
			{
				Hud.ShowToast("宜家采购看了你的名气，说再等等。", UIFactory.Hex("#e07a5f"));
			}
			else
			{
				State.IkeaDeal = true;
				State.AddFame(100);
				State.AdjustReputation("media", 6);
				State.AdjustReputation("traditional", -6);
				Hud.ShowToast("合同签了：你的画即将出现在 38 万个抱枕上。名气 +100，日版权费 = 名气 × 20", UIFactory.Hex("#e7c36a"));
				State.Save();
			}
		}), new ModalOption("离开", null));
	}

	private void TrustMenu()
	{
		int amount = Mathf.FloorToInt((float)State.Money * 0.5f);
		string body = "“开曼信托，门槛 ¥5,000,000。钱一旦出海，破产也带不走它，下一局接着花。”\n\n当前可离岸金额：¥" + amount.ToString("N0") + "。";
		Hud.ShowModal("离岸信托", body, new ModalOption("设立信托", delegate
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			if (State.Money <= 5000000)
			{
				Hud.ShowToast("信托门槛 ¥5,000,000，你还没到。", UIFactory.Hex("#e07a5f"));
			}
			else
			{
				State.Money -= amount;
				State.TrustFund += amount;
				State.AddRisk(20);
				State.AdjustReputation("finance", 10);
				Hud.ShowToast("开曼信托设立完成：¥" + amount.ToString("N0") + " 已离岸。破产也带不走它，下一局接着花", UIFactory.Hex("#e7c36a"));
				State.Save();
			}
		}), new ModalOption("离开", null));
	}

	private void ArtCollegeMenu()
	{
		BuildingDef b = GameData.Find("artcollege");
		Hud.ShowModal("美术学院", "门厅里挂着历届毕业生的合影，最中间那张被换过三次。\n\n左边是国际艺术大展的签到台，右边是阶梯教室，今天有人在讲「艺术的终结」。", new ModalOption("去艺术大展", FairMenu), new ModalOption("听末日宣言", delegate
		{
			PoolMenu(b);
		}), new ModalOption("离开", null));
	}

	private void ArtFundMenu()
	{
		BuildingDef b = GameData.Find("artfund");
		Hud.ShowModal("艺术基金", "基金经理把一份「新锐流派指数」推过来，年化收益率那一栏用金色字体标着。", new ModalOption("卖废稿盲盒", BlindboxMenu), new ModalOption("炒作黑马甲流派", delegate
		{
			PoolMenu(b);
		}), new ModalOption("离开", null));
	}

	private void GolfMenu()
	{
		BuildingDef b = GameData.Find("golf");
		Hud.ShowModal("高尔夫会所", "球童说，前面那组客人是宜家的采购，后面那组是酒店集团的资产经理。", new ModalOption("谈宜家联名", IkeaMenu), new ModalOption("谈酒店租赁", delegate
		{
			PoolMenu(b);
		}), new ModalOption("离开", null));
	}

	private void OffshoreMenu()
	{
		BuildingDef b = GameData.Find("offshore");
		Hud.ShowModal("离岸信托", "接待室没有窗，墙上挂着一幅看不懂的海图。客户经理说，钱只要出了海，就不算你的了。", new ModalOption("设立离岸信托", TrustMenu), new ModalOption("切割资产包", delegate
		{
			PoolMenu(b);
		}), new ModalOption("离开", null));
	}

	private void TopGalleryMenu()
	{
		BuildingDef b = GameData.Find("topgallery");
		Hud.ShowModal("顶级画廊", "前台问你有没有预约，墙上的射灯比你家所有灯加起来都贵。", new ModalOption("卖画 / 画廊合作", GalleryMenu), new ModalOption("买断热搜榜", delegate
		{
			PoolMenu(b);
		}), new ModalOption("离开", null));
	}

	private void SothebyMenu()
	{
		BuildingDef b = GameData.Find("sotheby");
		Hud.ShowModal("苏富比拍卖行", "大厅里没有人说话，只有号码牌翻动的声音。二楼玻璃后面坐着几个不举牌的人。", new ModalOption("上拍 / 寄售", AuctionMenu), new ModalOption("连环套娃做市", delegate
		{
			PoolMenu(b);
		}), new ModalOption("离开", null));
	}

	private void JewelryMenu()
	{
		BuildingDef b = GameData.Find("jewelry");
		Hud.ShowModal("珠宝鉴定所", "鉴定师用放大镜看你的画，又用同样的放大镜看你的鞋。", new ModalOption("买艺术品保险", InsuranceMenu), new ModalOption("做一单保险诈骗", delegate
		{
			PoolMenu(b);
		}), new ModalOption("离开", null));
	}

	private void BuildingAction(BuildingDef b)
	{
		switch (b.Id)
		{
		case "gallery":
			GalleryMenu();
			break;
		case "topgallery":
			TopGalleryMenu();
			break;
		case "auction":
			AuctionMenu();
			break;
		case "sotheby":
			SothebyMenu();
			break;
		case "bank":
			BankMenu();
			break;
		case "association":
			AssociationMenu();
			break;
		case "cafe":
			CafeMenu();
			break;
		case "club":
			ClubMenu();
			break;
		case "hospital":
			HospitalMenu();
			break;
		case "fortune":
			FortuneMenu();
			break;
		case "bar":
			BarMenu();
			break;
		case "pawnshop":
			PawnMenu();
			break;
		case "loanpawn":
			Hud.ShowModal("高利贷当铺", "柜台上摆着两本账：一本写「典当」，一本写「借款」。两本的利率都不太像人写的。", new ModalOption("典当画作", PawnMenu), new ModalOption("借高利贷", delegate
			{
				PoolMenu(b);
			}), new ModalOption("离开", null));
			break;
		case "printshop":
			PrintshopMenu();
			break;
		case "customs":
		case "fakeart":
			CustomsMenu();
			break;
		case "mcn":
			McnMenu();
			break;
		case "waterarmy":
			Hud.ShowModal("水军基地", "机房里三千台手机同时亮着，屏幕上全是同一个人的画。", new ModalOption("投水军 ¥3,000", delegate
			{
				//IL_0089: Unknown result type (might be due to invalid IL or missing references)
				if (Pay(3000))
				{
					State.AddFame(120);
					State.AddRisk(5);
					State.WaterArmyDays = 5;
					State.MarketMult = 1.1f;
					State.AdjustReputation("media", 10);
					Hud.ShowToast("数据上去了：画价 ×1.1，持续 5 天。风险 +5", UIFactory.Hex("#e2c58e"));
					State.Save();
				}
			}), new ModalOption("买断热搜榜", delegate
			{
				PoolMenu(b);
			}), new ModalOption("离开", null));
			break;
		case "bathhouse":
			BathMenu();
			break;
		case "lawfirm":
			LawyerMenu();
			break;
		case "arcade":
			MiniGameMenu();
			break;
		case "jewelry":
			JewelryMenu();
			break;
		case "hacker":
		case "coldstore":
			Hud.ShowModal("保险 / 仓储", "墙上贴着“全险”和“免责条款”，字号一大一小。", new ModalOption("买艺术品保险", InsuranceMenu), new ModalOption("做一单保险诈骗", delegate
			{
				PoolMenu(b);
			}), new ModalOption("离开", null));
			break;
		case "artcollege":
			ArtCollegeMenu();
			break;
		case "artfund":
			ArtFundMenu();
			break;
		case "golf":
			GolfMenu();
			break;
		case "offshore":
			OffshoreMenu();
			break;
		default:
			PoolMenu(b);
			break;
		}
	}

	private void GalleryMenu()
	{
		List<ModalOption> list = new List<ModalOption>();
		list.Add(new ModalOption("卖画", delegate
		{
			SellMenu(auction: false);
		}));
		list.Add(new ModalOption("画廊合作（打点 / 办展）", GalleryMoreMenu));
		list.Add(new ModalOption("离开", null));
		Hud.ShowModal("画廊", "墙上挂着别人的画，价签比你一年的房租还长。\n\n当前库存：精品 " + State.InventoryGood + " 幅 / 普通 " + State.Inventory + " 幅。", list.ToArray());
	}

	private void GalleryMoreMenu()
	{
		Hud.ShowModal("画廊 · 合作", "画廊老板把雪茄灰弹进一个写着“艺术家扶持计划”的纸杯里。", new ModalOption("打点 ¥2,000（名气 +20，媒体 +5，学院 -5）", delegate
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(2000))
			{
				State.AddFame(20);
				State.AdjustReputation("media", 5);
				State.AdjustReputation("traditional", -5);
				Hud.ShowToast("画廊把你排进了下个月的群展名单，小字，最后一行。", UIFactory.Hex("#e2c58e"));
				State.Save();
			}
		}), new ModalOption("办画展（需 3 幅画，5000 场地费）", delegate
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			if (State.Inventory + State.InventoryGood < 3)
			{
				Hud.ShowToast("画不够，画廊老板说“空墙我们不租”。", UIFactory.Hex("#e07a5f"));
			}
			else if (Pay(5000))
			{
				int num = Mathf.Min(3, State.Inventory + State.InventoryGood);
				for (int i = 0; i < num; i++)
				{
					if (State.InventoryGood > 0)
					{
						State.InventoryGood--;
					}
					else
					{
						State.Inventory--;
					}
				}
				State.AddFame(100);
				State.Whitewash = Mathf.Min(999, State.Whitewash + 10);
				State.AddRisk(5);
				State.ExhibitionActive = true;
				State.ExhibitionDay = State.Day;
				State.ExhibitionPieces = num;
				Hud.ShowToast("画展开幕：3 幅画挂上墙，名气 +100，洗白 +10。", UIFactory.Hex("#e7c36a"));
				State.Save();
			}
		}), new ModalOption("返回", GalleryMenu));
	}

	private void AuctionMenu()
	{
		if (State.Inventory + State.InventoryGood <= 0)
		{
			Hud.ShowModal("拍卖行", "你手里没有可拍的画。\n先去画室按 E 作画，或者去黑市收几幅加工画。", new ModalOption("知道了", null));
			return;
		}
		if (State.HasMetK && State.Quest != null && State.Quest.Id == 1)
		{
			int num = State.Inventory + State.InventoryGood;
			int num2 = Mathf.RoundToInt((float)(State.PaintingPrice(good: false) * num) * 12f * 0.92f);
			Hud.ShowModal("拍卖行 · 老K的货", "拍卖行经理翻了翻老K的名片，又看了看你身后的三幅画。\n\n“打包寄售，抽成 8%，今天就能结。”\n\n库存 " + num + " 幅，预计到账 ¥" + num2.ToString("N0") + "，名气 +30。", new ModalOption("寄售直结", ConsignForQuest), new ModalOption("再等等", null));
			return;
		}
		int start = ((State.Stage == 0) ? 10000 : ((State.Stage == 1) ? 30000 : 80000));
		int step = ((State.Stage == 0) ? 5000 : ((State.Stage == 1) ? 10000 : 20000));
		if (!State.CanMakeMarket)
		{
			Hud.ShowModal("拍卖行 · 做市权限", "拍卖师看了你一眼：“没有做市权限，牌都不能举。先去认识几个能给你授信的人。”\n\n（老K的货仍可走寄售直结。）", new ModalOption("离开", null));
			return;
		}
		Hud.ShowModal("拍卖行", "拍卖师把木槌往桌上一放：“王先生，今晚的图录还差一件压轴。”\n\n当前阶段起拍价：¥" + start.ToString("N0") + "\u3000加价幅度：¥" + step.ToString("N0") + "\n库存：精品 " + State.InventoryGood + " 幅 / 普通 " + State.Inventory + " 幅。", new ModalOption("寄售直结", delegate
		{
			SellMenu(auction: true);
		}), new ModalOption("上拍 · 举牌竞价", delegate
		{
			StartAuction(start, step);
		}), new ModalOption("离开", null));
	}

	private void ConsignForQuest()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		int num = State.Inventory + State.InventoryGood;
		if (num > 0)
		{
			int amount = Mathf.RoundToInt((float)(State.PaintingPrice(good: false) * num) * 12f * 0.92f);
			State.Inventory = 0;
			State.InventoryGood = 0;
			GainMoney(amount, "拍卖行寄售");
			State.AddFame(30);
			Story.OnPaintingsSold(num);
			Hud.ShowToast("拍卖行打包寄售 " + num + " 幅加工画：+¥" + amount.ToString("N0") + "（抽成 8%），名气 +30", UIFactory.Hex("#8fc58a"));
			State.Save();
		}
	}

	private void StartAuction(int start, int step)
	{
		auctionGood = State.InventoryGood > 0;
		auctionPrice = start;
		auctionStep = step;
		auctionBids = 0;
		auctionMaxBids = ((State.Stage == 0) ? 8 : ((State.Stage == 1) ? 7 : 6));
		auctionPlayerHolds = true;
		auctionHolder = "你";
		ShowAuctionModal();
	}

	private void ShowAuctionModal()
	{
		string text = "拍卖师：“第 " + (auctionBids + 1) + " 口，¥" + auctionPrice.ToString("N0") + "。”\n\n";
		text = text + "当前最高价：¥" + auctionPrice.ToString("N0") + "\u3000持有人：" + auctionHolder + "\n";
		text = text + "剩余竞价轮次：" + Mathf.Max(0, auctionMaxBids - auctionBids) + " / " + auctionMaxBids + "\n\n";
		text += "落槌后你将按成交价买下全场库存，并计入名气与洗白。每一次举牌都会留下记录。";
		List<ModalOption> list = new List<ModalOption>();
		list.Add(new ModalOption("加价 +¥" + auctionStep.ToString("N0"), PlayerBid));
		list.Add(new ModalOption("找托抬价（风险 +8）", ShillBid));
		list.Add(new ModalOption("落槌成交", HammerAuction));
		Hud.ShowModal("拍卖行 · 现场竞价", text, list.ToArray());
	}

	private void PlayerBid()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		auctionBids++;
		auctionPrice += auctionStep;
		auctionPlayerHolds = true;
		auctionHolder = "你";
		if (auctionBids < auctionMaxBids && Random.value < 0.55f)
		{
			auctionPrice += auctionStep;
			auctionPlayerHolds = false;
			auctionHolder = "电话委托 07 号";
			auctionBids++;
		}
		if (auctionBids >= auctionMaxBids)
		{
			Hud.ShowToast("拍卖师环视全场：“第三次，还有没有？”", UIFactory.Hex("#e7c36a"));
		}
		ShowAuctionModal();
	}

	private void ShillBid()
	{
		if (auctionBids >= auctionMaxBids)
		{
			ShowAuctionModal();
			return;
		}
		auctionBids++;
		auctionPrice += auctionStep;
		auctionPlayerHolds = true;
		auctionHolder = "你（委托席）";
		State.AddRisk(8);
		State.AdjustReputation("dealer", 3);
		if (Random.value < 0.35f)
		{
			auctionPlayerHolds = false;
			auctionHolder = "电话委托 07 号";
			auctionPrice += auctionStep;
		}
		ShowAuctionModal();
	}

	private void HammerAuction()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		if (!auctionPlayerHolds)
		{
			Hud.ShowToast("槌子落在别人手里。你白举了 " + auctionBids + " 口。", UIFactory.Hex("#e07a5f"));
			auctionBids = 0;
			auctionPlayerHolds = true;
			auctionHolder = "你";
			ShowAuctionModal();
			return;
		}
		int num = auctionPrice;
		if (State.Money < num)
		{
			Hud.ShowToast("落槌了，但你付不起。保证金不退。", UIFactory.Hex("#e07a5f"));
			ShowAuctionModal();
			return;
		}
		State.Money -= num;
		State.Inventory = 0;
		State.InventoryGood = 0;
		int amount = ((State.Stage == 0) ? 60 : ((State.Stage == 1) ? 120 : 220));
		int num2 = ((State.Stage == 0) ? 10 : ((State.Stage == 1) ? 14 : 20));
		State.AddFame(amount);
		State.Whitewash = Mathf.Min(999, State.Whitewash + num2);
		State.AdjustReputation("finance", 15);
		State.AdjustReputation("traditional", -5);
		Hud.ShowToast("落槌价 ¥" + num.ToString("N0") + " 拿下全场，库存清空，名气 +" + amount + "，洗白 +" + num2, UIFactory.Hex("#8fc58a"));
		State.Save();
		CheckEnding();
	}

	private void SellMenu(bool auction)
	{
		List<ModalOption> list = new List<ModalOption>();
		int goodPrice = State.PaintingPrice(good: true);
		int normalPrice = State.PaintingPrice(good: false);
		if (auction)
		{
			goodPrice = Mathf.RoundToInt((float)goodPrice * 1.25f);
			normalPrice = Mathf.RoundToInt((float)normalPrice * 1.25f);
			if (State.Weather == "rainy")
			{
				goodPrice = Mathf.RoundToInt((float)goodPrice * 0.8f);
				normalPrice = Mathf.RoundToInt((float)normalPrice * 0.8f);
			}
		}
		string text = "你手里有：精品画 " + State.InventoryGood + " 幅，普通画 " + State.Inventory + " 幅。\n\n";
		text += (auction ? "拍卖行愿意帮你举牌，成交价更高，但每一笔都要吃一点风险。" : "画廊按市场价收画，钱少一点，但干净。");
		text = text + "\n\n当前阶段：" + State.StageName + "。";
		if (State.InventoryGood > 0)
		{
			list.Add(new ModalOption("卖精品画 ¥" + goodPrice.ToString("N0"), delegate
			{
				SellPainting(good: true, auction, goodPrice);
			}));
		}
		if (State.Inventory > 0)
		{
			list.Add(new ModalOption("卖普通画 ¥" + normalPrice.ToString("N0"), delegate
			{
				SellPainting(good: false, auction, normalPrice);
			}));
		}
		list.Add(new ModalOption("再想想", null));
		if (list.Count == 1)
		{
			Hud.ShowModal(auction ? "拍卖行" : "画廊", "你手里没有可卖的画。\n先去画室按 E 作画。", new ModalOption("知道了", null));
		}
		else
		{
			Hud.ShowModal(auction ? "拍卖行" : "画廊", text, list.ToArray());
		}
	}

	private void SellPainting(bool good, bool auction, int price)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		if (good)
		{
			if (State.InventoryGood <= 0)
			{
				return;
			}
			State.InventoryGood--;
		}
		else
		{
			if (State.Inventory <= 0)
			{
				return;
			}
			State.Inventory--;
		}
		RecordPaintings(1, price);
		GainMoney(price, auction ? "拍卖" : "卖画");
		State.Sales++;
		State.AddFame(good ? 10 : 3);
		int num = State.AddRisk((!auction) ? 1 : 4);
		Story.OnPaintingsSold(1);
		Hud.ShowToast("卖出" + (good ? "精品画" : "普通画") + " ¥" + price.ToString("N0") + " · 名气 +" + (good ? 10 : 3) + " · 风险 +" + num, UIFactory.Hex("#8fc58a"));
		State.Save();
		CheckEnding();
	}

	private void BankMenu()
	{
		List<ModalOption> opts = new List<ModalOption>();
		opts.Add(new ModalOption("信用贷 ¥5,000（负债 +5,000）", delegate
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			GainMoney(5000, "信用贷");
			State.Debt += 5000;
			State.AddRisk(2);
			Hud.ShowToast("到账 ¥5,000。负债也记上了。", UIFactory.Hex("#e2b063"));
			State.Save();
		}));
		opts.Add(new ModalOption("抵押房产 ¥100,000（负债 +120,000）", delegate
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			GainMoney(100000, "抵押贷款");
			State.Debt += 120000;
			State.AddRisk(8);
			Hud.ShowToast("房子押了，钱到账了。银行经理笑得很标准。", UIFactory.Hex("#e2b063"));
			State.Save();
		}));
		opts.Add(new ModalOption("请评估师 ¥20,000（解锁证券化）", delegate
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(20000))
			{
				State.AppraisalReady = true;
				State.AddFame(10);
				Hud.ShowToast("评估报告盖章：你的画被写成“可流通文化资产”。", UIFactory.Hex("#e2c58e"));
				State.Save();
			}
		}));
		if (State.Debt > 0 && State.Money >= State.Debt)
		{
			opts.Add(new ModalOption("还清负债 ¥" + State.Debt.ToString("N0"), delegate
			{
				//IL_004d: Unknown result type (might be due to invalid IL or missing references)
				State.Money -= State.Debt;
				State.Debt = 0;
				Hud.ShowToast("负债清零。", UIFactory.Hex("#8fc58a"));
				State.Save();
			}));
		}
		opts.Add(new ModalOption("离开", null));
		if (opts.Count > 3)
		{
			List<ModalOption> list = new List<ModalOption>();
			list.Add(opts[0]);
			list.Add(opts[1]);
			list.Add(new ModalOption("更多业务", delegate
			{
				List<ModalOption> list2 = new List<ModalOption> { opts[2] };
				if (opts.Count > 4)
				{
					list2.Add(opts[3]);
				}
				list2.Add(new ModalOption("返回", BankMenu));
				Hud.ShowModal("银行 · 更多业务", "评估、证券化、还款，都在这一页。", list2.ToArray());
			}));
			Hud.ShowModal("银行", "现金 ¥" + State.Money.ToString("N0") + "\u3000负债 ¥" + State.Debt.ToString("N0") + "\n\n银行只认抵押，不认理想。", list.ToArray());
		}
		else
		{
			Hud.ShowModal("银行", "现金 ¥" + State.Money.ToString("N0") + "\u3000负债 ¥" + State.Debt.ToString("N0") + "\n\n银行只认抵押，不认理想。", opts.ToArray());
		}
	}

	private void AssociationMenu()
	{
		int next = State.TitleRank + 1;
		if (next >= GameData.Ranks.Length)
		{
			Hud.ShowModal("艺术协会", "你已经是「" + GameData.Ranks[State.TitleRank].Name + "」。\n再往上，协会说需要“历史机遇”。", new ModalOption("离开", null));
			return;
		}
		TitleRank r = GameData.Ranks[next];
		string text = "当前头衔：" + GameData.Ranks[State.TitleRank].Name + "\n";
		text = text + "下一级：" + r.Name + "\n";
		text = text + "费用 ¥" + r.Cost.ToString("N0") + "\u3000名气 +" + r.Fame + "\u3000洗白 " + r.Whitewash;
		if (State.Money < r.Cost)
		{
			text += "\n\n现金不足，先去卖画。";
		}
		List<ModalOption> list = new List<ModalOption>();
		if (State.Money >= r.Cost)
		{
			list.Add(new ModalOption("购买「" + r.Name + "」", delegate
			{
				//IL_0121: Unknown result type (might be due to invalid IL or missing references)
				State.Money -= r.Cost;
				State.TitleRank = next;
				State.AddFame(r.Fame);
				State.Whitewash = Mathf.Min(999, State.Whitewash + r.Whitewash);
				State.ReduceRisk(r.Whitewash);
				Story.OnRankBought(r);
				Hud.ShowToast("头衔升为「" + r.Name + "」· 名气 +" + r.Fame + " · 风险 -" + r.Whitewash, UIFactory.Hex("#e2c58e"));
				State.Save();
				CheckEnding();
			}));
		}
		list.Add(new ModalOption("离开", null));
		Hud.ShowModal("艺术协会", text, list.ToArray());
	}

	private void CafeMenu()
	{
		string body = "老K坐在靠窗的位置，杯子里是兑了水的威士忌。\n\n“画廊街最近只认两种画：能讲故事的，和能洗钱的。”";
		List<ModalOption> list = new List<ModalOption>();
		if (!State.HasMetK)
		{
			list.Add(new ModalOption("找老K谈谈", delegate
			{
				Story.TalkK();
			}));
		}
		else
		{
			list.Add(new ModalOption("和老K聊聊", delegate
			{
				Story.TalkK();
			}));
		}
		if (State.TycoonUnlocked && State.Quest != null && State.Quest.Id == 5)
		{
			list.Add(new ModalOption("进右侧包厢找金融大佬", FinanceMenu));
		}
		list.Add(new ModalOption("喝一杯 ¥50（体力 +20）", delegate
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(50))
			{
				State.Stamina = Mathf.Min(State.StaminaMax, State.Stamina + 20);
				Hud.ShowToast("体力 +20。", UIFactory.Hex("#8fc58a"));
				State.Save();
			}
		}));
		list.Add(new ModalOption("离开", null));
		if (list.Count > 3)
		{
			List<ModalOption> list2 = new List<ModalOption>();
			list2.Add(list[0]);
			list2.Add(list[1]);
			list2.Add(list[list.Count - 1]);
			Hud.ShowModal("咖啡馆", body, list2.ToArray());
		}
		else
		{
			Hud.ShowModal("咖啡馆", body, list.ToArray());
		}
	}

	private void FinanceMenu()
	{
		Hud.ShowModal("咖啡馆 · 右侧包厢", "金融大佬把雪茄按进杯垫：“王老师，画是慢生意，资本是快生意。你把画给我，我把故事卖给下一轮。”\n\n他可以先给你 ¥500,000 过桥资金，代价是 ¥600,000 负债和一份对赌协议。", new ModalOption("签对赌 · 拿 ¥500,000", delegate
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			GainMoney(500000, "资本过桥");
			State.Debt += 600000;
			State.AddRisk(20);
			State.AdjustReputation("finance", 20);
			State.TycoonUnlocked = true;
			State.CanMakeMarket = true;
			if (State.Quest != null && State.Quest.Id == 5)
			{
				State.Quest.Status = "done";
				State.QuestId = 0;
			}
			Hud.ShowToast("资本入局：+¥500,000，负债 +¥600,000。老K说，从现在起你不能再画自己想画的东西。", UIFactory.Hex("#e7c36a"));
			State.Save();
		}), new ModalOption("再想想", null));
	}

	private void ClubMenu()
	{
		List<ModalOption> list = new List<ModalOption>();
		if (!State.ClubMember)
		{
			list.Add(new ModalOption("入会 ¥100,000（名气 +100，风险 -10）", delegate
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				if (Pay(100000))
				{
					State.ClubMember = true;
					State.AddFame(100);
					State.ReduceRisk(10);
					State.AdjustReputation("finance", 10);
					Hud.ShowToast("会籍卡到手。从今天起，你可以在里面谈一些不能上新闻的生意。", UIFactory.Hex("#e7c36a"));
					State.Save();
				}
			}));
		}
		else
		{
			list.Add(new ModalOption("参加私人晚宴（名气 +50，风险 +5）", delegate
			{
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				State.AddFame(50);
				State.AddRisk(5);
				State.AdjustReputation("finance", 5);
				Hud.ShowToast("晚宴上有人问你：“王老师，画能不能拆成份额卖？”", UIFactory.Hex("#e2c58e"));
				State.Save();
			}));
		}
		list.Add(new ModalOption("离开", null));
		Hud.ShowModal("私人会所", "门口没有招牌，只有一枚黄铜门牌。\n\n会员：" + (State.ClubMember ? "是" : "否") + "\u3000金融派好感：" + State.Reputation.Finance, list.ToArray());
	}

	private void HospitalMenu()
	{
		Hud.ShowModal("整形医院", "医生戴着口罩，只露出很贵的眼睛。\n\n“王老师，脸也是作品的一部分。我们可以让评论家先记住你的脸，再记住你的画。”", new ModalOption("做面部管理 ¥200,000（名气 +300，风险 -5）", delegate
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			if (State.FaceJob)
			{
				Hud.ShowToast("医生说你已经很有辨识度了。", UIFactory.Hex("#e2b063"));
			}
			else if (Pay(200000))
			{
				State.FaceJob = true;
				State.AddFame(300);
				State.ReduceRisk(5);
				State.AdjustReputation("media", 15);
				Hud.ShowToast("你换了张更适合上封面的脸。名气 +300，媒体 +15", UIFactory.Hex("#e7c36a"));
				State.Save();
			}
		}), new ModalOption("离开", null));
	}

	private void FortuneMenu()
	{
		Hud.ShowModal("算命馆", "算命先生把你的生辰写在黄纸上，又看了看你袖口的颜料。\n\n“你命里缺的不是钱，是一个能替你背锅的人。”", new ModalOption("付 ¥5,000 问前程（明日行情 + 风险 -3）", delegate
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(5000))
			{
				State.TomorrowIntel = 1;
				State.FortuneDays = 3;
				State.ReduceRisk(3);
				Hud.ShowToast("签文：明日有雨，宜卖画，忌签字。风险 -3", UIFactory.Hex("#e7c36a"));
				State.Save();
			}
		}), new ModalOption("离开", null));
	}

	private void BarMenu()
	{
		Hud.ShowModal("深夜酒吧", "吧台后面挂着一幅不知名的抽象画，标价刚好等于你欠的房租。", new ModalOption("喝一杯 ¥300（体力 +20）", delegate
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(300))
			{
				State.Stamina = Mathf.Min(State.StaminaMax, State.Stamina + 20);
				Hud.ShowToast("体力 +20。", UIFactory.Hex("#8fc58a"));
				State.Save();
			}
		}), new ModalOption("打听黑市行情 ¥2,000（名气 +20，风险 +5）", delegate
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(2000))
			{
				State.AddFame(20);
				State.AddRisk(5);
				State.AdjustReputation("dealer", 5);
				Hud.ShowToast("酒保说：“最近查得紧，假画别走南边。”", UIFactory.Hex("#e2b063"));
				State.Save();
			}
		}), new ModalOption("离开", null));
	}

	private void PawnMenu()
	{
		List<ModalOption> list = new List<ModalOption>();
		if (State.Inventory > 0)
		{
			list.Add(new ModalOption("当普通画（+¥2,000，负债 +¥2,500）", delegate
			{
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				State.Inventory--;
				GainMoney(2000, "典当");
				State.Debt += 2500;
				State.AddRisk(3);
				Hud.ShowToast("当票开好：¥2,000 到手，赎回价 ¥2,500。", UIFactory.Hex("#e2b063"));
				State.Save();
			}));
		}
		if (State.InventoryGood > 0)
		{
			list.Add(new ModalOption("当精品画（+¥12,000，负债 +¥15,000）", delegate
			{
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				State.InventoryGood--;
				GainMoney(12000, "典当");
				State.Debt += 15000;
				State.AddRisk(5);
				Hud.ShowToast("当票开好：¥12,000 到手，赎回价 ¥15,000。", UIFactory.Hex("#e2b063"));
				State.Save();
			}));
		}
		list.Add(new ModalOption("离开", null));
		Hud.ShowModal("当铺", "柜台高过你的胸口，老板看画的时间比看你长。\n\n库存：精品 " + State.InventoryGood + " / 普通 " + State.Inventory, list.ToArray());
	}

	private void PrintshopMenu()
	{
		Hud.ShowModal("印刷厂", "油墨味里混着一点税务发票的味道。\n\n老板：“真发票是印的，假发票也是印的，区别只在谁查。”", new ModalOption("做一套成本票 ¥10,000（下次报税减半）", delegate
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(10000))
			{
				State.FakeInvoice = true;
				State.AddRisk(4);
				Hud.ShowToast("发票塞进画筒。下次老实报税时，账单会少一半。", UIFactory.Hex("#e2b063"));
				State.Save();
			}
		}), new ModalOption("离开", null));
	}

	private void CustomsMenu()
	{
		PoolDef p = GameData.GetPool("art_smuggle");
		Hud.ShowModal("海关物流", "报关行的墙上贴着“艺术品复制品”六个字，下面有人用铅笔加了“大概”。\n\n" + p.Desc + "\n\n" + p.Note, new ModalOption("走一柜（50% 被查，罚款 ¥200,000）", delegate
		{
			ApplyPool(p);
		}), new ModalOption("不了，我怕", null));
	}

	private void McnMenu()
	{
		Hud.ShowModal("MCN 网红公司", "会议室里坐着六个运营，每个人都能在三分钟内把你的黑历史剪成励志短片。", new ModalOption("投水军 ¥3,000（名气 +120，风险 +5，画价 ×1.1 五天）", delegate
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(3000))
			{
				State.AddFame(120);
				State.AddRisk(5);
				State.WaterArmyDays = 5;
				State.MarketMult = 1.1f;
				State.AdjustReputation("media", 10);
				Hud.ShowToast("数据上去了：画价 ×1.1，持续 5 天。风险 +5", UIFactory.Hex("#e2c58e"));
				State.Save();
			}
		}), new ModalOption("离开", null));
	}

	private void BathMenu()
	{
		Hud.ShowModal("洗浴中心", "蒸汽里有人谈几百万的生意，也有人只是来睡一觉。", new ModalOption("泡个澡 ¥2,000（体力回满，风险 -5）", delegate
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(2000))
			{
				State.Stamina = State.StaminaMax;
				State.ReduceRisk(5);
				State.BathCount++;
				Hud.ShowToast("体力回满，风险 -5。你在池子里想清楚了下一条退路。", UIFactory.Hex("#8fc58a"));
				State.Save();
			}
		}), new ModalOption("离开", null));
	}

	private void LawyerMenu()
	{
		Hud.ShowModal("黑心律所", "律师把收费标准写在名片背面，正面印着“艺术与娱乐法”。", new ModalOption("买一份法律防火墙 ¥50,000（风险 -20）", delegate
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(50000))
			{
				State.ReduceRisk(20);
				State.AdjustReputation("traditional", 5);
				Hud.ShowToast("律师函模板已备好。风险 -20，学院 +5", UIFactory.Hex("#8fc58a"));
				State.Save();
			}
		}), new ModalOption("离开", null));
	}

	private void MiniGameMenu()
	{
		Hud.ShowModal("电玩城", "三台街机亮着：手抖作画机、税务稽查翻牌机、水军点击机。\n\n投币免费，赢了算你的。", new ModalOption("手抖作画机（体力 -10）", delegate
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			if (State.Stamina < 10)
			{
				Hud.ShowToast("体力不足。", UIFactory.Hex("#e07a5f"));
			}
			else
			{
				State.Stamina -= 10;
				if (Random.value < 0.55f)
				{
					GainMoney(3000, "小游戏");
					State.AddFame(5);
					Hud.ShowToast("你在 0.1 秒的窗口里落笔：+¥3,000，名气 +5", UIFactory.Hex("#8fc58a"));
				}
				else
				{
					State.AddRisk(2);
					Hud.ShowToast("手一抖，画歪了。风险 +2", UIFactory.Hex("#e07a5f"));
				}
				State.Save();
			}
		}), new ModalOption("税务稽查翻牌机（-¥1,000）", delegate
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			if (Pay(1000))
			{
				if (Random.value < 0.5f)
				{
					GainMoney(5000, "翻牌");
					Hud.ShowToast("翻出「成本票」：+¥5,000", UIFactory.Hex("#8fc58a"));
				}
				else
				{
					State.AddRisk(5);
					Hud.ShowToast("翻出「补税单」：风险 +5", UIFactory.Hex("#e07a5f"));
				}
				State.Save();
			}
		}), new ModalOption("水军点击机（名气 +30，风险 +3）", delegate
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			State.AddFame(30);
			State.AddRisk(3);
			State.AdjustReputation("media", 3);
			Hud.ShowToast("你点了 300 下：名气 +30，媒体 +3，风险 +3", UIFactory.Hex("#e2c58e"));
			State.Save();
		}));
	}

	private void PoolMenu(BuildingDef b)
	{
		PoolDef p = GameData.GetPool(b.Pool);
		string text = p.Desc + "\n\n" + (string.IsNullOrEmpty(p.Note) ? "" : (p.Note + "\n\n"));
		text = text + "成本 ¥" + p.Cost.ToString("N0") + ((p.Gain > 0) ? ("\u3000进账 ¥" + p.Gain.ToString("N0")) : "") + "\n";
		text = text + "名气 " + ((p.Fame > 0) ? "+" : "") + p.Fame + "\u3000风险 " + ((p.Risk > 0) ? "+" : "") + p.Risk;
		if (p.Whitewash > 0)
		{
			text = text + "\u3000洗白 +" + p.Whitewash;
		}
		if (p.Debt > 0)
		{
			text = text + "\u3000负债 +¥" + p.Debt.ToString("N0");
		}
		if (p.Stamina != 0)
		{
			text = text + "\u3000体力 " + ((p.Stamina > 0) ? "+" : "") + p.Stamina;
		}
		if (p.Special == "insurance")
		{
			text += "\n\n按库存普通画价值 ×3 赔付，赔完库存清空。";
		}
		if (p.Special == "smuggle")
		{
			text += "\n\n50% 概率被查：罚款 ¥200,000。";
		}
		if (p.Special == "loan")
		{
			text += "\n\n需要库存至少 1 幅画。";
		}
		if (p.Id == "nft")
		{
			text += "\n\n需要名气 > 2000，且库存至少 1 幅画。";
		}
		bool flag = State.Money >= p.Cost;
		bool flag2 = p.Id != "nft" || (State.Fame > 2000 && State.Inventory + State.InventoryGood > 0);
		bool flag3 = p.Special != "loan" || State.Inventory + State.InventoryGood > 0;
		if (!flag)
		{
			text += "\n\n现金不足。";
		}
		else if (!flag2)
		{
			text = text + "\n\n名气不足（" + State.Fame + "/2000），或者没有画可以拍照。";
		}
		else if (!flag3)
		{
			text += "\n\n库房里没有画可以抵押。";
		}
		List<ModalOption> list = new List<ModalOption>();
		if (flag && flag2 && flag3)
		{
			list.Add(new ModalOption((p.Cost > 0) ? ("干，¥" + p.Cost.ToString("N0")) : "干，不要钱", delegate
			{
				ApplyPool(p);
			}));
		}
		else
		{
			list.Add(new ModalOption((!flag) ? "钱不够，先记账" : "条件不足", null));
		}
		list.Add(new ModalOption("不了，我怕", null));
		Hud.ShowModal(p.Title + " · " + b.Name, text, list.ToArray());
	}

	private void ApplyPool(PoolDef p)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		if (p.Cost > 0 && !Pay(p.Cost))
		{
			return;
		}
		if (p.Special == "loan" && State.Inventory + State.InventoryGood <= 0)
		{
			Hud.ShowToast("钱庄翻了翻你的库房：“没有画，拿什么押？”", UIFactory.Hex("#e07a5f"));
			return;
		}
		if (p.Gain > 0)
		{
			GainMoney(p.Gain, p.Title);
		}
		if (p.Fame != 0)
		{
			State.AddFame(p.Fame);
		}
		if (p.Debt > 0)
		{
			State.Debt += p.Debt;
		}
		if (p.Risk != 0)
		{
			State.AddRawRisk(p.Risk);
		}
		if (p.Whitewash > 0)
		{
			State.Whitewash = Mathf.Min(999, State.Whitewash + p.Whitewash);
		}
		if (p.Stamina != 0)
		{
			State.Stamina = Mathf.Clamp(State.Stamina + p.Stamina, 0, State.StaminaMax);
		}
		string text = "";
		switch (p.Special)
		{
		case "insurance":
			if (State.Inventory > 0)
			{
				int amount = Mathf.RoundToInt((float)(State.Inventory * State.PaintingPrice(good: false)) * 3f);
				State.Inventory = 0;
				GainMoney(amount, "保险理赔");
				text = "，理赔到账 ¥" + amount.ToString("N0") + "，库存清空";
			}
			else
			{
				text = "，仓库里没有可供受潮的画";
			}
			break;
		case "smuggle":
			if (Random.value < 0.5f)
			{
				State.Money = Mathf.Max(0, State.Money - 200000);
				State.AddRawRisk(10);
				text = "，海关开箱：罚款 ¥200,000，风险 +10";
			}
			else
			{
				text = "，货柜顺利过境";
			}
			State.SmuggleCount++;
			break;
		case "loan":
			if (State.InventoryGood > 0)
			{
				State.InventoryGood--;
			}
			else
			{
				State.Inventory--;
			}
			text = "，押走 1 幅画，借条 ¥900,000";
			break;
		case "lease":
			State.LeaseActive = true;
			text = "，酒店合同生效，每晚自动收租";
			break;
		case "hub":
			MiniGameMenu();
			return;
		}
		switch (p.Id)
		{
		case "black_pr":
			State.BlackPRCount++;
			State.RivalFame = Mathf.Max(400, State.RivalFame - 600);
			State.AdjustReputation("media", 8);
			State.AdjustReputation("traditional", -6);
			if (Random.value < 0.4f)
			{
				int num = Mathf.Min(State.Money, 200000);
				State.Money -= num;
				if (num < 200000)
				{
					State.Debt += 200000 - num;
				}
				State.AddRawRisk(8);
				text += "，对方律师函到了：赔 ¥200,000，风险 +8";
			}
			break;
		case "nft":
			State.NftCount++;
			State.AdjustReputation("finance", 12);
			break;
		case "book_deal":
			State.BookDeal = true;
			break;
		case "charity":
			State.CharityCount++;
			break;
		case "paparazzi":
			State.PaparazziCount++;
			State.RivalFame = Mathf.Max(0, State.RivalFame - 400);
			break;
		case "forge_sign":
			State.ForgedStock += 3;
			State.ForgeryCount++;
			break;
		case "chain_market":
			State.ChainRounds++;
			if (State.ChainRounds >= 5)
			{
				State.ChainRounds = 0;
				State.AddRisk(40);
				State.Money = Mathf.Max(0, State.Money - 300000);
				text += "，第五棒没人接：罚款 ¥300,000，风险 +40";
			}
			break;
		case "asset_split":
			State.AssetSplit = true;
			break;
		case "live_beg":
			State.LiveCount++;
			break;
		case "private_museum":
			State.AssetSplit = true;
			break;
		case "doomsday":
			State.HiddenEnding = State.Reputation.Traditional >= 60;
			break;
		}
		if (p.Id == "hot_search" || p.Id == "black_pr" || p.Id == "hype_school" || p.Id == "live_beg" || p.Id == "doomsday" || p.Id == "critic")
		{
			Story.OnMediaBoost();
		}
		string text2 = "「" + p.Title + "」完成";
		if (p.Gain > 0)
		{
			text2 = text2 + " · 进账 ¥" + p.Gain.ToString("N0");
		}
		if (p.Fame != 0)
		{
			text2 = text2 + " · 名气 " + ((p.Fame > 0) ? "+" : "") + p.Fame;
		}
		if (p.Risk != 0)
		{
			text2 = text2 + " · 风险 " + ((p.Risk > 0) ? "+" : "") + p.Risk;
		}
		if (p.Whitewash > 0)
		{
			text2 = text2 + " · 洗白 +" + p.Whitewash;
		}
		if (p.Debt > 0)
		{
			text2 = text2 + " · 负债 +¥" + p.Debt.ToString("N0");
		}
		text2 += text;
		Hud.ShowToast(text2, UIFactory.Hex("#e2c58e"));
		State.Save();
		CheckEnding();
	}

	private void StartPainting()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (State.Stamina < 20)
		{
			Hud.ShowToast("体力不足，去床上睡一觉。", UIFactory.Hex("#e07a5f"));
			return;
		}
		painting = true;
		paintT = 0f;
		paintDir = 1f;
		Hud.ShowPaint();
		Hud.SetPaintMarker(0f);
	}

	private void UpdatePainting(float dt)
	{
		paintT += dt * 0.95f * paintDir;
		if (paintT >= 1f)
		{
			paintT = 1f;
			paintDir = -1f;
		}
		if (paintT <= 0f)
		{
			paintT = 0f;
			paintDir = 1f;
		}
		Hud.SetPaintMarker(paintT);
		if (Input.GetKeyDown((KeyCode)32))
		{
			ResolvePainting();
		}
	}

	private void ResolvePainting()
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		painting = false;
		State.Stamina = Mathf.Max(0, State.Stamina - 20);
		State.PaintingsMade++;
		string text;
		Color color;
		if (paintT >= 0.42f && paintT <= 0.58f)
		{
			State.InventoryGood++;
			State.Fame += 2;
			text = "落笔极稳：精品画 +1，名气 +2";
			color = UIFactory.Hex("#e7c36a");
		}
		else if (paintT >= 0.25f && paintT <= 0.75f)
		{
			State.Inventory++;
			text = "画完了：普通画 +1，风险 +" + State.AddRisk(2);
			color = UIFactory.Hex("#9fc38d");
		}
		else
		{
			State.FailCount++;
			text = "手抖了，画毁了。体力白费，废稿 +1";
			color = UIFactory.Hex("#c9824f");
		}
		Hud.SetPaintResult(text, color);
		State.Save();
		((MonoBehaviour)this).StartCoroutine(HidePaintAfter(1.25f));
		CheckEnding();
	}

	private IEnumerator HidePaintAfter(float seconds)
	{
		yield return (object)new WaitForSeconds(seconds);
		Hud.HidePaint();
		Hud.ShowToast("作画结束。去画廊按 E 卖画。", UIFactory.Hex("#e2c58e"));
	}

	private void Sleep()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
		if (State.Phase != "night")
		{
			State.Phase = ((State.Phase == "morning") ? "evening" : "night");
			State.Stamina = Mathf.Min(State.StaminaMax, State.Stamina + 30);
			Hud.ShowToast("你睡了一会儿，时间来到「" + State.PhaseLabel + "」，体力 +30", UIFactory.Hex("#e2b063"));
			State.Save();
			return;
		}
		string text;
		if (State.Money >= 200)
		{
			State.Money -= 200;
			text = "交房租 -" + 200;
		}
		else
		{
			int num = 200 - State.Money;
			State.Money = 0;
			State.Debt += num;
			text = "房租不够，欠租 " + num + " 记入负债";
		}
		int num2 = ((State.Debt > 0) ? Mathf.FloorToInt((float)State.Debt * 0.1f) : 0);
		if (num2 > State.Money)
		{
			ShowEnding("bankrupt");
			return;
		}
		State.Money -= num2;
		State.Stamina = State.StaminaMax;
		State.Day++;
		State.Phase = "morning";
		State.Weather = ((Random.value < 0.45f) ? "rainy" : "sunny");
		int num3 = 0;
		if (State.Weather == "rainy")
		{
			int risk = State.Risk;
			State.ReduceRisk(5);
			num3 = risk - State.Risk;
		}
		int num4 = 0;
		if (State.TitleRank >= 3)
		{
			int risk2 = State.Risk;
			State.ReduceRisk(5);
			num4 = risk2 - State.Risk;
		}
		bool flag = State.Inventory > 0 && Random.value < 0.35f;
		if (flag)
		{
			State.AddRisk(1);
		}
		if (State.Risk >= 90 && State.Reputation.Finance <= 10 && !State.BetrayUsed && !State.GameOver)
		{
			State.EventActive = true;
			ShowBetrayEvent();
		}
		else
		{
			if (CheckLegendEnding() || CheckCapitalEnding())
			{
				return;
			}
			if (State.Risk >= State.RiskMax)
			{
				ShowEnding("prison");
				return;
			}
			List<string> list = new List<string>();
			if (State.AssetSplit)
			{
				int amount = Mathf.FloorToInt((float)(State.Fame * 40)) + 500;
				GainMoney(amount, "资产包分红");
				list.Add("资产包分红 +" + amount.ToString("N0"));
			}
			if (State.Licensing)
			{
				GainMoney(20000, "文创版权费");
				State.AddFame(2);
				State.ReduceRisk(1);
				list.Add("文创版权费 +20,000");
				if (Random.value < 0.18f)
				{
					State.Licensing = false;
					State.AddRisk(10);
					list.Add("粉丝维权：授权被强制关闭，风险 +10");
				}
			}
			bool flag2 = State.TycoonScandalDay > 0 && State.Day >= State.TycoonScandalDay;
			if (flag2)
			{
				State.TycoonScandalDay = 0;
				State.AddRisk(40);
				list.Add("倒爷破产风险 +40");
			}
			if (State.FaceJob)
			{
				State.AddFame(60);
				list.Add("大师脸自带流量：名气 +60");
			}
			if (State.FortuneDays > 0)
			{
				State.FortuneDays--;
				list.Add((State.FortuneDays > 0) ? ("玄学炒作剩余 " + State.FortuneDays + " 天") : "玄学炒作到期，拍卖行恢复原价");
			}
			if (State.TomorrowIntel > 0)
			{
				State.TomorrowIntel = 0;
				list.Add("昨晚的内幕消息应验了");
			}
			if (State.BlackPRCount > 0)
			{
				int amount2 = State.BlackPRCount * 2000;
				GainMoney(amount2, "市场份额分成");
				list.Add("市场份额分成 +" + amount2.ToString("N0"));
			}
			if (State.IkeaDeal)
			{
				if (State.Risk > 80)
				{
					State.IkeaDeal = false;
					int num5 = Mathf.Min(State.Money, 500000);
					State.Money -= num5;
					if (num5 < 500000)
					{
						State.Debt += 500000 - num5;
					}
					list.Add("宜家解约索赔 -500,000，联名终止");
				}
				else
				{
					int amount3 = Mathf.FloorToInt((float)(State.Fame * 20));
					GainMoney(amount3, "宜家版权分成");
					list.Add("宜家周边分成 +" + amount3.ToString("N0"));
				}
			}
			if (State.BookDeal)
			{
				State.AddFame(100);
				list.Add("自传加印，名气 +100");
			}
			if (State.LeaseActive)
			{
				if (State.Inventory + State.InventoryGood <= 0)
				{
					State.LeaseActive = false;
					list.Add("酒店把空画框退回来了，租赁合同终止");
				}
				else
				{
					int num6 = State.Inventory * State.PaintingPrice(good: false) + State.InventoryGood * State.PaintingPrice(good: true);
					int amount4 = Mathf.Max(500, Mathf.RoundToInt((float)num6 * 0.02f));
					GainMoney(amount4, "酒店挂画租金");
					list.Add("酒店租金 +" + amount4.ToString("N0"));
					if (Random.value < 0.2f)
					{
						if (State.InventoryGood > 0)
						{
							State.InventoryGood--;
						}
						else
						{
							State.Inventory--;
						}
						list.Add("酒店摔坏一幅画，库存 -1");
					}
				}
			}
			if (State.BubbleDays > 0)
			{
				State.BubbleDays--;
				if (State.BubbleDays <= 0)
				{
					State.MarketMult = 1f;
					State.AddRisk(15);
					list.Add("泡沫破裂：画价回落，风险 +15");
				}
			}
			if (State.WaterArmyDays > 0)
			{
				State.WaterArmyDays--;
				if (State.WaterArmyDays <= 0)
				{
					State.MarketMult = 1f;
					list.Add("水军合同到期，热度回落");
				}
			}
			State.FairOpen = Random.value < 0.5f;
			State.FairDay = State.Day;
			bool num7 = State.Day >= State.TaxDueDay;
			bool flag3 = State.Insured && State.Inventory + State.InventoryGood > 0 && Random.value < 0.22f;
			bool flag4 = State.NftCount > 0 && Random.value < 0.12f;
			State.Save();
			string text2 = "第 " + State.Day + " 天开始，" + text;
			if (num2 > 0)
			{
				text2 = text2 + "，支付利息 -" + num2;
			}
			text2 += ((State.Weather == "rainy") ? "，今日有雨（拍卖收益 -20%）" : "，今日晴");
			if (num3 > 0)
			{
				text2 = text2 + "，雨水冲刷风险 -" + num3;
			}
			if (num4 > 0)
			{
				text2 = text2 + "，头衔护体风险 -" + num4;
			}
			if (flag)
			{
				text2 += "，风险 +1";
			}
			if (list.Count > 0)
			{
				text2 = text2 + "，" + string.Join("，", list.ToArray());
			}
			if (num7)
			{
				ShowTaxEvent(text2);
				return;
			}
			if (flag3)
			{
				ShowTheftEvent(text2);
				return;
			}
			if (flag4)
			{
				ShowNftCrash(text2);
				return;
			}
			if (flag2)
			{
				Hud.ShowModal("本地晚报 · 倒爷破产", "【倒爷破产】某暴发户天天在画廊街拉横幅\n\n" + text2 + "\n\n某暴发户花天价买下一幅画，四处找人接盘，发现没人愿意出第二个价。现在他天天在画廊街拉横幅维权，横幅上写着：“画家老师，您倒是出来说句话啊！” 派出所已经来过三次。", new ModalOption("关掉手机，假装不认识他", null));
				return;
			}
			GameEvent gameEvent = PickRandomEvent();
			if (gameEvent != null)
			{
				ShowEvent(gameEvent, text2);
			}
			else
			{
				Hud.ShowToast(text2, UIFactory.Hex("#e2c58e"));
			}
		}
	}

	public bool Pay(int amount)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (State.Money < amount)
		{
			Hud.ShowToast("现金不足，还差 ¥" + (amount - State.Money).ToString("N0"), UIFactory.Hex("#e07a5f"));
			return false;
		}
		State.Money -= amount;
		return true;
	}

	public void GainMoney(int amount, string source)
	{
		if (amount > 0)
		{
			State.Money += amount;
		}
	}

	public void AddRisk(int amount)
	{
		State.AddRisk(amount);
	}

	public void ReduceRisk(int amount)
	{
		State.ReduceRisk(amount);
	}

	public void AdjustRep(string faction, int amount)
	{
		State.AdjustReputation(faction, amount);
	}

	public void RecordPaintings(int count, int price)
	{
		for (int i = 0; i < count; i++)
		{
			int num = Random.Range(0, 100000);
			string title = LegacyContent.GalleryTitles[Mathf.Abs(num) % LegacyContent.GalleryTitles.Length];
			string comment = LegacyContent.GalleryComments[Mathf.Abs(num / 7) % LegacyContent.GalleryComments.Length];
			State.Paintings.Add(new PaintingRecord(num, title, comment, price, State.Day));
			if (State.Paintings.Count > 200)
			{
				State.Paintings.RemoveAt(0);
			}
		}
	}

	private GameEvent PickRandomEvent()
	{
		List<LegacyEvent> list = LegacyContent.Events();
		List<LegacyEvent> list2 = new List<LegacyEvent>();
		for (int i = 0; i < list.Count; i++)
		{
			try
			{
				if (list[i].Condition(State))
				{
					list2.Add(list[i]);
				}
			}
			catch (Exception)
			{
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		return new GameEvent(list2[Random.Range(0, list2.Count)]);
	}

	private void ShowEvent(GameEvent evt, string afterMessage)
	{
		LegacyEvent data = evt.Data;
		string body = data.Content + "\n\n" + afterMessage;
		List<ModalOption> list = new List<ModalOption>();
		for (int i = 0; i < data.Options.Length; i++)
		{
			EventOption opt = data.Options[i];
			string label;
			try
			{
				label = opt.Text(State);
			}
			catch (Exception)
			{
				label = "选择";
			}
			list.Add(new ModalOption(label, delegate
			{
				try
				{
					opt.Effect(this);
				}
				catch (Exception ex2)
				{
					Debug.LogWarning((object)("Event effect failed: " + ex2.Message));
				}
				State.Save();
				CheckEnding();
			}));
		}
		Hud.ShowModal(data.Sender + " · " + data.Title, body, list.ToArray());
	}

	private void ShowTaxEvent(string dayMessage)
	{
		int num = Mathf.Max(0, Mathf.FloorToInt((float)State.Money * 0.2f));
		string text = dayMessage + "\n\n税务专管员把一沓银行流水拍在桌上：“卖画的钱走的是私人账户，报税单上是零。王老师，您是画家还是会计师事务所？”\n\n应交税额：¥" + num.ToString("N0") + "。";
		Hud.ShowModal("税务局 · 第 " + State.TaxDueDay + " 天申报", "【税务结算】这个季度的流水解释一下\n\n" + text, new ModalOption("老实交税 -¥" + num.ToString("N0"), delegate
		{
			SettleTax(honest: true);
		}), new ModalOption("找地下钱庄做账 -¥10,000", delegate
		{
			SettleTax(honest: false);
		}));
	}

	private void SettleTax(bool honest)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		State.TaxDueDay = State.Day + 30;
		State.TaxCount++;
		if (honest)
		{
			int num = Mathf.FloorToInt((float)State.Money * 0.2f);
			if (State.FakeInvoice)
			{
				num = Mathf.RoundToInt((float)num * 0.5f);
				State.FakeInvoice = false;
			}
			State.Money = Mathf.Max(0, State.Money - num);
			State.ReduceRisk(10);
			State.AdjustReputation("traditional", 3);
			Hud.ShowToast("税单结清：-¥" + num.ToString("N0") + "，风险 -10。专管员说了句「这才是体面人」", UIFactory.Hex("#8fc58a"));
		}
		else
		{
			if (!Pay(10000))
			{
				return;
			}
			if (Random.value < 0.3f)
			{
				int money = State.Money;
				State.Money = 0;
				State.AddRisk(50);
				State.TaxDueDay = State.Day + 30;
				Hud.ShowToast("【税务稽查】海外账户被顺藤摸瓜，¥" + money.ToString("N0") + " 全部冻结，风险 +50", UIFactory.Hex("#e07a5f"));
			}
			else
			{
				State.AdjustReputation("finance", 4);
				Hud.ShowToast("钱平安出境：账面上你是「无收入贫困画家」，税务局骂了一句就走了", UIFactory.Hex("#e2b063"));
			}
		}
		State.Save();
		CheckEnding();
	}

	private void ShowTheftEvent(string dayMessage)
	{
		Mathf.Max(0, State.Inventory * State.PaintingPrice(good: false) + State.InventoryGood * State.PaintingPrice(good: true));
		string text = dayMessage + "\n\n凌晨三点，仓库警报响了。你赶到时，门开着，墙上只剩挂钩。\n\n保额：¥" + State.InsuredValue.ToString("N0") + "。";
		Hud.ShowModal("保险理赔 · 失窃", "【仓库失窃】画没了，保险单还在\n\n" + text, new ModalOption("报案理赔（保额 ×3）", delegate
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			int amount = State.InsuredValue * 3;
			State.Inventory = 0;
			State.InventoryGood = 0;
			State.Insured = false;
			State.InsuredValue = 0;
			GainMoney(amount, "保险理赔");
			State.AddRisk(20);
			State.AdjustReputation("finance", 6);
			Hud.ShowToast("理赔到账 ¥" + amount.ToString("N0") + "，风险 +20。", UIFactory.Hex("#e2b063"));
			State.Save();
			if (State.Risk >= 70)
			{
				Hud.ShowToast("保险调查员查出「失窃」当天你还在朋友圈晒画，骗保立案。", UIFactory.Hex("#e07a5f"));
				ShowEnding("prison");
			}
		}), new ModalOption("不报案，自己认栽", delegate
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			State.Inventory = 0;
			State.InventoryGood = 0;
			State.Insured = false;
			State.InsuredValue = 0;
			Hud.ShowToast("保单作废，画也没了，但你什么都没说。", UIFactory.Hex("#e07a5f"));
			State.Save();
		}));
	}

	private void InsuranceMenu()
	{
		int total = State.Inventory * State.PaintingPrice(good: false) + State.InventoryGood * State.PaintingPrice(good: true);
		int premium = Mathf.Max(0, Mathf.FloorToInt((float)total * 0.1f));
		string text = "保险业务员把保单摊在桌上：“艺术品运输、仓储、展出，全险。库存估值 ¥" + total.ToString("N0") + "，保费 ¥" + premium.ToString("N0") + "。”";
		if (State.Insured)
		{
			text = text + "\n\n当前状态：已投保，保额 ¥" + State.InsuredValue.ToString("N0") + "。";
		}
		List<ModalOption> list = new List<ModalOption>();
		list.Add(new ModalOption(State.Insured ? "已投保" : ("买保险 ¥" + premium.ToString("N0")), delegate
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			if (State.Insured)
			{
				Hud.ShowToast("已经投保了，等失窃就行。", UIFactory.Hex("#e2b063"));
			}
			else if (State.Inventory + State.InventoryGood <= 0)
			{
				Hud.ShowToast("没有画，保险公司不收空气。", UIFactory.Hex("#e07a5f"));
			}
			else if (Pay(premium))
			{
				State.Insured = true;
				State.InsuredValue = total;
				State.AdjustReputation("finance", 3);
				Hud.ShowToast("保单生效：保额 ¥" + total.ToString("N0") + "，保费 ¥" + premium.ToString("N0") + "。业务员笑得有点过于热情", UIFactory.Hex("#8fc58a"));
				State.Save();
			}
		}));
		list.Add(new ModalOption("离开", null));
		Hud.ShowModal("艺术品保险", text, list.ToArray());
	}

	private void ShowNftCrash(string dayMessage)
	{
		string text = dayMessage + "\n\n你发行的 NFT 地板价一夜归零。维权群从 3 个涨到 17 个，有人把你的钱包地址做成了表情包。";
		Hud.ShowModal("NFT 崩盘 · 社区暴动", "【NFT 崩盘】链上艺术，链下维权\n\n" + text, new ModalOption("出来道歉，赔钱了事（风险 +25，名气 -300）", delegate
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			State.AddRisk(25);
			State.AddFame(-300);
			State.NftCount = 0;
			Hud.ShowToast("危机公关做了一半：风险 +25，名气 -300", UIFactory.Hex("#e07a5f"));
			State.Save();
		}), new ModalOption("退群，注销账号，谁也别找我（名气 -120）", delegate
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			State.AddFame(-120);
			State.AdjustReputation("media", -10);
			State.NftCount = 0;
			Hud.ShowToast("你消失在网络里，但你的画还在被人当成笑话传", UIFactory.Hex("#e2b063"));
			State.Save();
		}));
	}

	private void ShowBetrayEvent()
	{
		string text = "楼下停了四辆没有牌照的车。老K发来最后一条消息：“王总，警察把大楼包围了。你从后门走，我帮你拖十分钟。”\n\n金融派已经把你卖了。";
		Hud.ShowModal("警方收网 · 终极背刺", "【警方收网】楼下停了四辆没有牌照的车\n\n" + text, new ModalOption("举报金融大佬 · 污点证人（资金清零 + 罚 ¥500,000 负债）", delegate
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			State.BetrayUsed = true;
			State.Money = 0;
			State.Debt += 500000;
			State.EventActive = false;
			Hud.ShowToast("重大立功：免于羁押，罚金 ¥500,000 记入负债。头衔还在，名气还在，人也还在", UIFactory.Hex("#e2b063"));
			State.Save();
		}), new ModalOption("连夜跑路（亡命天涯）", delegate
		{
			State.BetrayUsed = true;
			State.EventActive = false;
			ShowEnding("fugitive");
		}));
	}

	private bool CheckLegendEnding()
	{
		if (State.GameOver)
		{
			return false;
		}
		if (State.Money >= 10000000 && State.Reputation.Traditional >= 80 && State.Risk <= 20)
		{
			State.HiddenEnding = true;
			ShowEnding("legend");
			return true;
		}
		return false;
	}

	private bool CheckCapitalEnding()
	{
		if (State.GameOver || State.Money < 10000000)
		{
			return false;
		}
		ShowEnding((State.Whitewash >= 500) ? "master" : "fugitive");
		return true;
	}

	private void HotSearch()
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		int num = ((State.Stage == 0) ? 800 : ((State.Stage == 1) ? 2500 : 6000));
		int num2 = ((State.Stage == 0) ? 6 : ((State.Stage == 1) ? 10 : 16));
		int baseRisk = ((State.Stage == 0) ? 8 : ((State.Stage == 1) ? 12 : 20));
		if (State.FreeHotSearch)
		{
			State.AddFame(num2 + 4);
			State.AdjustReputation("media", 6);
			int num3 = State.AddRisk(baseRisk);
			Hud.ShowToast("【热搜免费】名气 +" + (num2 + 4) + "，媒体 +6，风险仍要 +" + num3, UIFactory.Hex("#8fc58a"));
			State.Save();
			return;
		}
		if (State.Money < num)
		{
			Hud.ShowToast("买热搜要 ¥" + num.ToString("N0") + "，先卖画。", UIFactory.Hex("#e07a5f"));
			return;
		}
		State.Money -= num;
		State.AddFame(num2);
		State.AdjustReputation("media", 10);
		int num4 = State.AddRisk(baseRisk);
		Story.OnMediaBoost();
		Hud.ShowToast("热搜上线（-¥" + num.ToString("N0") + "），名气 +" + num2 + "，媒体 +10，风险 +" + num4, UIFactory.Hex("#e2c58e"));
		State.Save();
		CheckEnding();
	}

	private void ComputerMenu()
	{
		Hud.ShowModal("画室电脑", "屏幕右下角弹着三条通知：热搜报价、版权登记入口、以及一封标着「文创授权合作」的未读邮件。", new ModalOption("买热搜", HotSearch), new ModalOption("版权登记 / 文创授权", CopyrightMenu), new ModalOption("关掉电脑", null));
	}

	private void CopyrightMenu()
	{
		string text = "版权页面上写着：\n\n“源链登记 ¥30,000，一次上链，永久存证。被人冒名时，拿哈希说话。”";
		if (State.Copyright)
		{
			text += "\n\n状态：已登记。";
		}
		if (State.Licensing)
		{
			text += "\n\n授权状态：已开放，每晚版权费 ¥20,000。";
		}
		List<ModalOption> list = new List<ModalOption>();
		list.Add(new ModalOption(State.Copyright ? "已登记（不可重复）" : "登记版权 ¥30,000", delegate
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			if (State.Copyright)
			{
				Hud.ShowToast("已经登记过了。", UIFactory.Hex("#e2b063"));
			}
			else if (State.Inventory + State.InventoryGood <= 0)
			{
				Hud.ShowToast("没有画可以登记。", UIFactory.Hex("#e07a5f"));
			}
			else if (Pay(30000))
			{
				State.Copyright = true;
				State.AdjustReputation("media", 6);
				State.AdjustReputation("traditional", 4);
				Hud.ShowToast("源链已登记：" + (State.Inventory + State.InventoryGood) + " 幅画上链存证。以后被冒名，直接拿哈希说话", UIFactory.Hex("#8fc58a"));
				State.Save();
			}
		}));
		list.Add(new ModalOption(State.Licensing ? "授权已开放" : "开放文创授权（名气 > 1000）", delegate
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			if (State.Licensing)
			{
				Hud.ShowToast("授权合同还在有效期内。", UIFactory.Hex("#e2b063"));
			}
			else if (State.Fame <= 1000)
			{
				Hud.ShowToast("名气不够，要超过 1000。", UIFactory.Hex("#e07a5f"));
			}
			else
			{
				State.Licensing = true;
				State.AddFame(30);
				State.ReduceRisk(3);
				State.AdjustReputation("media", 8);
				Hud.ShowToast("文创授权已开放：装饰公司排队来签，每睡一觉进账 ¥20,000", UIFactory.Hex("#e7c36a"));
				State.Save();
			}
		}));
		list.Add(new ModalOption("返回", ComputerMenu));
		Hud.ShowModal("版权 / 授权", text, list.ToArray());
	}

	private void CheckEnding()
	{
		if (State.GameOver)
		{
			return;
		}
		if (State.Money >= 10000000)
		{
			if (!CheckLegendEnding())
			{
				CheckCapitalEnding();
			}
		}
		else if (State.Risk >= State.RiskMax)
		{
			ShowEnding("prison");
		}
		else if (State.Money <= 0 && State.Debt >= 50000)
		{
			ShowEnding("bankrupt");
		}
	}

	public void ShowEnding(string kind)
	{
		if (!State.GameOver)
		{
			State.GameOver = true;
			State.EventActive = false;
			mode = Mode.GameOver;
			State.Save();
			Hud.UpdateHud(State, lastZone, "");
			string title;
			string body;
			switch (kind)
			{
			case "prison":
				title = "铁窗泪";
				body = "你涉嫌特大艺术品诈骗案，被判处无期徒刑。\n老K作为污点证人，在法庭上指认了你，还带走了你最后三幅画作为证物。";
				break;
			case "master":
				title = "一代宗师";
				body = "你用资本买下了所有批评声，最终成了受人敬仰的艺术大师。\n博物馆的说明牌上写着：本作品重新定义了真伪。";
				break;
			case "fugitive":
				title = "亡命天涯";
				body = "你带着剩余的钱连夜逃往海外，成为了艺术圈的一个都市传说。\n有人说你在南半球开了一家画廊，只收现金。";
				break;
			case "legend":
				title = "艺术大成";
				body = "钱、名、学院、媒体，四样东西终于在你的画前握手言和。\n你不再需要解释哪一笔是真的，因为整个时代都在替你签名。";
				break;
			case "dream":
				title = "梦想死于房租";
				body = "老K冷笑一声把你赶了出去。你付不起房租，也没有下一顿饭，\n梦想和画架一起被扔到了街上。";
				break;
			default:
				title = "资金链断裂";
				body = "房租、利息和催收电话一起到了。\n你把最后一张画塞进包里，从后门离开。";
				break;
			}
			Hud.ShowGameOver(title, body, new ModalOption("重新开始", RestartGame), new ModalOption("退出游戏", QuitGame));
		}
	}

	private void GameOver(string title, string body, bool win)
	{
		ShowEnding(win ? "master" : "bankrupt");
	}
}
