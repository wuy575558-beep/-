using System;
using UnityEngine;

[Serializable]
public class ReputationState
{
	public int Dealer;

	public int Media;

	public int Finance;

	public int Traditional;

	public int Get(string faction)
	{
		return faction switch
		{
			"dealer" => Dealer, 
			"media" => Media, 
			"finance" => Finance, 
			_ => Traditional, 
		};
	}

	public void Set(string faction, int value)
	{
		value = Mathf.Clamp(value, -100, 100);
		switch (faction)
		{
		case "dealer":
			Dealer = value;
			break;
		case "media":
			Media = value;
			break;
		case "finance":
			Finance = value;
			break;
		default:
			Traditional = value;
			break;
		}
	}
}
