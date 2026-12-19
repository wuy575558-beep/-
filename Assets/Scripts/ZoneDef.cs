using UnityEngine;

public class ZoneDef
{
	public string Key;

	public string Name;

	public string Sub;

	public float X;

	public float Y;

	public float W;

	public float H;

	public Color Floor;

	public ZoneDef(string key, string name, string sub, float x, float y, float w, float h, Color floor)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Key = key;
		Name = name;
		Sub = sub;
		X = x;
		Y = y;
		W = w;
		H = h;
		Floor = floor;
	}
}
