using System;

[Serializable]
public class PaintingRecord
{
	public int Seed;

	public string Title;

	public string Comment;

	public int Price;

	public int Day;

	public PaintingRecord()
	{
	}

	public PaintingRecord(int seed, string title, string comment, int price, int day)
	{
		Seed = seed;
		Title = title;
		Comment = comment;
		Price = price;
		Day = day;
	}
}
