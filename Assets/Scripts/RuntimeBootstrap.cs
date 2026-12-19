using UnityEngine;

public static class RuntimeBootstrap
{
	[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
	private static void Boot()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Object.FindObjectOfType<GameController>() == (Object)null)
		{
			new GameObject("GameController").AddComponent<GameController>();
		}
	}
}
