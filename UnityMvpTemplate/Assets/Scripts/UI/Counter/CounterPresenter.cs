public sealed class CounterPresenter
{
	private readonly ICounterView view;
	private readonly CounterConfig config;
	private readonly IncrementCounterUseCase incrementUseCase = new IncrementCounterUseCase();

	private CounterState state;

	public CounterPresenter(ICounterView view, CounterConfig config)
	{
		this.view = view;
		this.config = config;

		state = new CounterState(config.Min, config.Min < config.Max);
		this.view.Render(state);
	}

	public void Enable()
	{
		view.OnIncrementClicked += OnIncrementClicked;
	}

	public void Disable()
	{
		view.OnIncrementClicked -= OnIncrementClicked;
	}

	private void OnIncrementClicked()
	{
		state = incrementUseCase.Execute(state, config);
		view.Render(state);
	}
}

