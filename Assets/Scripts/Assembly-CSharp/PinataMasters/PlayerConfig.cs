using UnityEngine;

namespace PinataMasters
{
	[CreateAssetMenu]
	public class PlayerConfig : ScriptableObject
	{
		private const string PATH_RESOURCES = "Game/PlayerConfig";

		[Header("Speed")]
		public uint Speed;

		public uint SpeedMax;

		public uint SpeedUpgradePrice;

		[Header("OfflineReward")]
		public uint OfflineReward;

		[SerializeField]
		private uint offlineRewardUpgrade;

		public uint OfflineRewardUpgradePrice;

		[Header("BonusCoins")]
		public uint BonusCoins;

		[SerializeField]
		private uint bonusCoinsUpgrade;

		public uint BonusCoinsUpgradePrice;

		private static PlayerConfig instance;

		public float OfflineRewardUpgrade
		{
			get
			{
				return (float)offlineRewardUpgrade / 100f;
			}
		}

		public float BonusCoinsUpgrade
		{
			get
			{
				return (float)bonusCoinsUpgrade / 100f;
			}
		}

		public static PlayerConfig Instance
		{
			get
			{
				instance = instance ?? ((PlayerConfig)Resources.Load("Game/PlayerConfig"));
				return instance;
			}
		}
	}
}
