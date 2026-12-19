using UnityEngine;

public static class SpriteFactory
{
	private static Sprite white;

	private static Sprite circle;

	public static Sprite White
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Expected O, but got Unknown
			if ((Object)(object)white == (Object)null)
			{
				Texture2D val = new Texture2D(1, 1, (TextureFormat)4, false);
				val.SetPixel(0, 0, Color.white);
				val.Apply();
				((Texture)val).filterMode = (FilterMode)0;
				white = Sprite.Create(val, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
				((Object)white).name = "white";
			}
			return white;
		}
	}

	public static Sprite Circle
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)circle == (Object)null)
			{
				int num = 64;
				Texture2D val = new Texture2D(num, num, (TextureFormat)4, false);
				Color[] array = (Color[])(object)new Color[num * num];
				Vector2 val2 = default(Vector2);
				((Vector2)(ref val2))..ctor((float)(num - 1) * 0.5f, (float)(num - 1) * 0.5f);
				float num2 = (float)num * 0.5f - 1f;
				for (int i = 0; i < num; i++)
				{
					for (int j = 0; j < num; j++)
					{
						float num3 = Vector2.Distance(new Vector2((float)j, (float)i), val2);
						float num4 = Mathf.Clamp01((num2 - num3) / 1.5f);
						array[i * num + j] = new Color(1f, 1f, 1f, num4);
					}
				}
				val.SetPixels(array);
				val.Apply();
				((Texture)val).filterMode = (FilterMode)1;
				circle = Sprite.Create(val, new Rect(0f, 0f, (float)num, (float)num), new Vector2(0.5f, 0.5f), (float)num);
				((Object)circle).name = "circle";
			}
			return circle;
		}
	}

	public static SpriteRenderer Rect(Transform parent, string name, float cx, float cy, float w, float h, Color color, int order)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		val.transform.localPosition = new Vector3(cx, cy, 0f);
		val.transform.localScale = new Vector3(w, h, 1f);
		SpriteRenderer obj = val.AddComponent<SpriteRenderer>();
		obj.sprite = White;
		obj.color = color;
		((Renderer)obj).sortingOrder = order;
		return obj;
	}

	public static SpriteRenderer CircleSprite(Transform parent, string name, float cx, float cy, float w, float h, Color color, int order)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		val.transform.localPosition = new Vector3(cx, cy, 0f);
		val.transform.localScale = new Vector3(w, h, 1f);
		SpriteRenderer obj = val.AddComponent<SpriteRenderer>();
		obj.sprite = Circle;
		obj.color = color;
		((Renderer)obj).sortingOrder = order;
		return obj;
	}

	public static GameObject Person(Transform parent, string name, float cx, float cy, Color coat, Color skin, int order)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		val.transform.localPosition = new Vector3(cx, cy, 0f);
		CircleSprite(val.transform, "shadow", 0f, 2f, 34f, 11f, new Color(0f, 0f, 0f, 0.28f), order - 1);
		Rect(val.transform, "legs", -7f, 12f, 10f, 24f, new Color(0.12f, 0.12f, 0.14f), order);
		Rect(val.transform, "legs2", 7f, 12f, 10f, 24f, new Color(0.12f, 0.12f, 0.14f), order);
		Rect(val.transform, "coat", 0f, 36f, 32f, 34f, coat, order + 1);
		Rect(val.transform, "shirt", 0f, 44f, 10f, 20f, new Color(0.86f, 0.82f, 0.73f), order + 2);
		Rect(val.transform, "tie", 0f, 41f, 5f, 18f, new Color(0.52f, 0.12f, 0.15f), order + 3);
		CircleSprite(val.transform, "head", 0f, 62f, 25f, 25f, skin, order + 4);
		Rect(val.transform, "hair", 0f, 72f, 24f, 9f, new Color(0.16f, 0.11f, 0.08f), order + 5);
		return val;
	}

	public static GameObject Player(Transform parent, Sprite[] frames)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		GameObject val = new GameObject("Player");
		val.transform.SetParent(parent, false);
		SpriteRenderer val2 = val.AddComponent<SpriteRenderer>();
		val2.sprite = ((frames.Length > 18) ? frames[18] : frames[0]);
		((Renderer)val2).sortingOrder = 1000;
		Rigidbody2D val3 = val.AddComponent<Rigidbody2D>();
		val3.gravityScale = 0f;
		val3.constraints = (RigidbodyConstraints2D)4;
		val3.interpolation = (RigidbodyInterpolation2D)1;
		val3.collisionDetectionMode = (CollisionDetectionMode2D)1;
		BoxCollider2D obj = val.AddComponent<BoxCollider2D>();
		obj.size = new Vector2(28f, 18f);
		((Collider2D)obj).offset = new Vector2(0f, 9f);
		val.AddComponent<PlayerAvatar>().Setup(frames, val2, val3);
		return val;
	}

	public static Color Alpha(Color c, float a)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		c.a = a;
		return c;
	}
}
