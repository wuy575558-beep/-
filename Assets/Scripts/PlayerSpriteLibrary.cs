using UnityEngine;

public static class PlayerSpriteLibrary
{
	public const int FrameWidth = 64;

	public const int FrameHeight = 64;

	public const int Cols = 9;

	public static Sprite[] Load()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = Resources.Load<Texture2D>("player");
		if ((Object)(object)val != (Object)null)
		{
			Sprite[] array = (Sprite[])(object)new Sprite[36];
			Rect val2 = default(Rect);
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 9; j++)
				{
					((Rect)(ref val2))..ctor((float)(j * 64), (float)((3 - i) * 64), 64f, 64f);
					array[i * 9 + j] = Sprite.Create(val, val2, new Vector2(0.5f, 0f), 1f);
				}
			}
			return array;
		}
		return Fallback();
	}

	private static Sprite[] Fallback()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(64, 64, (TextureFormat)4, false);
		Color[] array = (Color[])(object)new Color[4096];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Color(0f, 0f, 0f, 0f);
		}
		for (int j = 4; j < 58; j++)
		{
			for (int k = 20; k < 44; k++)
			{
				Color val2 = ((j > 48) ? new Color(0.16f, 0.11f, 0.08f) : new Color(0.2f, 0.23f, 0.3f));
				array[j * 64 + k] = val2;
			}
		}
		val.SetPixels(array);
		val.Apply();
		Sprite val3 = Sprite.Create(val, new Rect(0f, 0f, 64f, 64f), new Vector2(0.5f, 0f), 1f);
		Sprite[] array2 = (Sprite[])(object)new Sprite[36];
		for (int l = 0; l < array2.Length; l++)
		{
			array2[l] = val3;
		}
		return array2;
	}
}
