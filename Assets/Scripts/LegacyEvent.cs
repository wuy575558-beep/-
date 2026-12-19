using System;

public class LegacyEvent
{
	public string Id;

	public string Sender;

	public string Title;

	public string Content;

	public Func<GameState, bool> Condition;

	public EventOption[] Options;

	public LegacyEvent(string id, string sender, string title, string content, Func<GameState, bool> condition, params EventOption[] options)
	{
		Id = id;
		Sender = sender;
		Title = title;
		Content = content;
		Condition = condition;
		Options = options;
	}
}
