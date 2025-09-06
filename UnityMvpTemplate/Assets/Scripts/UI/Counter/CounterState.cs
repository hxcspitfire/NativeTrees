public sealed class CounterState
{
	public int Count { get; }
	public bool CanIncrement { get; }

	public CounterState(int count, bool canIncrement)
	{
		Count = count;
		CanIncrement = canIncrement;
	}

	public CounterState With(int? count = null, bool? canIncrement = null)
	{
		return new CounterState(count ?? Count, canIncrement ?? CanIncrement);
	}
}

