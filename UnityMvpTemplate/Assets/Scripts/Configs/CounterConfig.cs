using UnityEngine;

[CreateAssetMenu(menuName = "Configs/CounterConfig", fileName = "CounterConfig")]
public sealed class CounterConfig : ScriptableObject
{
	[Min(0)] public int Min = 0;
	[Min(1)] public int Max = 10;
}

