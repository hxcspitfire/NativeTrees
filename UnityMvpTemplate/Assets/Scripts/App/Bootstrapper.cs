using UnityEngine;

public sealed class Bootstrapper : MonoBehaviour
{
	[SerializeField] private CounterView counterView;
	[SerializeField] private CounterConfig counterConfig;

	private CounterPresenter presenter;

	private void Awake()
	{
		if (counterView == null)
		{
			counterView = FindObjectOfType<CounterView>();
		}
		presenter = new CounterPresenter(counterView, counterConfig);
	}

	private void OnEnable()
	{
		presenter?.Enable();
	}

	private void OnDisable()
	{
		presenter?.Disable();
	}
}

