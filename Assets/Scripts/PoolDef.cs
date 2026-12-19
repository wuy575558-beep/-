public class PoolDef
{
	public string Id;

	public string Title;

	public string Desc;

	public string Note;

	public int Cost;

	public int Gain;

	public int Fame;

	public int Risk;

	public int Whitewash;

	public int Debt;

	public int Stamina;

	public string Special;

	public PoolDef(string id, string title, string desc, string note, int cost, int gain, int fame, int risk, int whitewash, int debt, int stamina, string special)
	{
		Id = id;
		Title = title;
		Desc = desc;
		Note = note;
		Cost = cost;
		Gain = gain;
		Fame = fame;
		Risk = risk;
		Whitewash = whitewash;
		Debt = debt;
		Stamina = stamina;
		Special = special;
	}
}
