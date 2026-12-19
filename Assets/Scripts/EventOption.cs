using System;

public class EventOption
{
	public Func<GameState, string> Text;

	public Action<GameController> Effect;

	public EventOption(string text, Action<GameController> effect)
	{
		Text = (GameState _) => text;
		Effect = effect;
	}

	public EventOption(Func<GameState, string> text, Action<GameController> effect)
	{
		Text = text;
		Effect = effect;
	}
}
