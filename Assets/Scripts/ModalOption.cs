using System;

public class ModalOption
{
	public string Label;

	public Action Action;

	public ModalOption(string label, Action action)
	{
		Label = label;
		Action = action;
	}
}
