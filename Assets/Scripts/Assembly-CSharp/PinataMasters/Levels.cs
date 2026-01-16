using UnityEngine;

namespace PinataMasters
{
	[CreateAssetMenu]
	public class Levels : ScriptableObject
	{
		private const string PATH_RESOURCES = "Game/Levels";

		private static Levels instance;

		[SerializeField]
		private LevelConfig[] configs;

		[Header("Number Coins")]
		[SerializeField]
		private uint coinsBase;

		[SerializeField]
		private uint coinsUpgrate;

		[Header("Pinata")]
		[SerializeField]
		private float finishSpawn;

		[SerializeField]
		private uint HealthFirstLevel;

		[SerializeField]
		private uint HealthSecondLevel;

		[SerializeField]
		private float HealthUpgradePowLevel;

		private static Levels Instance
		{
			get
			{
				instance = instance ?? ((Levels)Resources.Load("Game/Levels"));
				return instance;
			}
		}

		public static uint CoinsBase
		{
			get
			{
				return Instance.coinsBase;
			}
		}

		public static uint CoinsUpgrate
		{
			get
			{
				return Instance.coinsUpgrate;
			}
		}

		public static float FinishSpawn
		{
			get
			{
				return Instance.finishSpawn;
			}
		}

		public static LevelConfig Get(uint level)
		{
			return Instance.configs[level % Instance.configs.Length];
		}

		public static uint GetHealth(uint level)
		{
			switch (level)
			{
			case 0u:
				return Instance.HealthFirstLevel;
			case 1u:
				return Instance.HealthSecondLevel;
			default:
				return (uint)Mathf.RoundToInt((float)Instance.HealthSecondLevel * Mathf.Pow(Instance.HealthUpgradePowLevel, level));
			}
		}
	}
}
