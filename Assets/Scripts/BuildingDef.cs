using UnityEngine;

public class BuildingDef
{
	public string Id;

	public string Name;

	public string Zone;

	public float X;

	public float Y;

	public float W;

	public float H;

	public string SceneName;

	public string Pool;

	public Vector2 Door => new Vector2(X + W * 0.5f, Y - 10f);

	public Vector2 Center => new Vector2(X + W * 0.5f, Y + H * 0.5f);

	public BuildingDef(string id, string name, string zone, float x, float y, float w, float h, string sceneName, string pool)
	{
		Id = id;
		Name = name;
		Zone = zone;
		X = x;
		Y = y;
		W = w;
		H = h;
		SceneName = sceneName;
		Pool = pool;
	}
}
