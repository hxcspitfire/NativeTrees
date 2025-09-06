using UnityEngine;
using UnityEngine.UI;

public sealed class CounterView : MonoBehaviour, ICounterView
{
	[Header("UI References")]
	public Button incrementButton;
	public Text counterText;

	public event System.Action OnIncrementClicked;

	void OnEnable()
	{
		if (incrementButton != null)
		{
			incrementButton.onClick.AddListener(HandleIncrementClicked);
		}
	}

	void OnDisable()
	{
		if (incrementButton != null)
		{
			incrementButton.onClick.RemoveListener(HandleIncrementClicked);
		}
	}

	void HandleIncrementClicked()
	{
		OnIncrementClicked?.Invoke();
	}

	public void Render(CounterState state)
	{
		if (counterText != null)
		{
			counterText.text = state.Count.ToString();
		}
		if (incrementButton != null)
		{
			incrementButton.interactable = state.CanIncrement;
		}
	}
}

