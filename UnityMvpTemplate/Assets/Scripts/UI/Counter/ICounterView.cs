public interface ICounterView
{
	event System.Action OnIncrementClicked;
	void Render(CounterState state);
}

