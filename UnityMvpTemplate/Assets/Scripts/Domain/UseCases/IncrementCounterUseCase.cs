using UnityEngine;

public sealed class IncrementCounterUseCase
{
	public CounterState Execute(CounterState current, CounterConfig config)
	{
		var nextCount = Mathf.Clamp(current.Count + 1, config.Min, config.Max);
		var canIncrement = nextCount < config.Max;
		return new CounterState(nextCount, canIncrement);
	}
}

