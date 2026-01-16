using System;
using System.Collections.Generic;
using UnityEngine;

namespace PinataMasters
{
	public static class Player
	{
		[Serializable]
		private class Data
		{
			public uint Level;

			public uint Coins;

			public uint SpeedLevel;

			public uint OfflineRewardLevel;

			public uint BonusCoinsLevel;

			public TypeWeapon CurrentWeapon;

			public List<WeaponProgress> WeaponProgress;
		}

		private static float HalfPI;

		private const string DATA_KEY = "PlayerData";

		private static Data data;

		public static TypeWeapon CurrentWeapon
		{
			get
			{
				return data.CurrentWeapon;
			}
			private set
			{
				if (data.CurrentWeapon != value)
				{
					data.CurrentWeapon = value;
					CustomPlayerPrefs.SetObjectValue("PlayerData", data);
					Player.OnChangeWeapon();
				}
			}
		}

		public static uint Level
		{
			get
			{
				return data.Level;
			}
			private set
			{
				data.Level = value;
				CustomPlayerPrefs.SetObjectValue("PlayerData", data);
			}
		}

		public static uint Coins
		{
			get
			{
				return data.Coins;
			}
			private set
			{
				data.Coins = value;
				CustomPlayerPrefs.SetObjectValue("PlayerData", data, true);
				Player.OnChangeCoins();
			}
		}

		public static uint SpeedLevel
		{
			get
			{
				return data.SpeedLevel;
			}
			private set
			{
				data.SpeedLevel = value;
				CustomPlayerPrefs.SetObjectValue("PlayerData", data, true);
				Player.OnChangeCoins();
			}
		}

		public static uint BonusCoinsLevel
		{
			get
			{
				return data.BonusCoinsLevel;
			}
			private set
			{
				data.BonusCoinsLevel = value;
				CustomPlayerPrefs.SetObjectValue("PlayerData", data, true);
				Player.OnChangeCoins();
			}
		}

		public static uint OfflineRewardLevel
		{
			get
			{
				return data.OfflineRewardLevel;
			}
			private set
			{
				data.OfflineRewardLevel = value;
				CustomPlayerPrefs.SetObjectValue("PlayerData", data, true);
				Player.OnChangeCoins();
			}
		}

		public static List<WeaponProgress> ProgressWeapons
		{
			get
			{
				return data.WeaponProgress;
			}
			private set
			{
				data.WeaponProgress = value;
				CustomPlayerPrefs.SetObjectValue("PlayerData", data);
			}
		}

		public static event Action OnChangeWeapon;

		public static event Action OnChangeCoins;

		static Player()
		{
			HalfPI = (float)Math.PI / 2f;
			Player.OnChangeWeapon = delegate
			{
			};
			Player.OnChangeCoins = delegate
			{
			};
			data = CustomPlayerPrefs.GetObjectValue<Data>("PlayerData");
			if (data == null)
			{
				data = new Data();
				data.WeaponProgress = new List<WeaponProgress>();
				WeaponConfig[] all = Arsenal.GetAll();
				for (int num = 0; num < all.Length; num++)
				{
					WeaponConfig weaponConfig = all[num];
					if (weaponConfig.Price == 0)
					{
						BuyWeapon(weaponConfig.Type);
						SelectWeapon(weaponConfig.Type);
					}
				}
			}
			else
			{
				SelectWeapon(CurrentWeapon);
			}
		}

		public static void UpLevel()
		{
			Level++;
		}

		public static void SelectWeapon(TypeWeapon type)
		{
			if (CurrentWeapon != type)
			{
				CurrentWeapon = type;
			}
		}

		public static Weapon GetWeaponPrefab()
		{
			return Arsenal.Get(CurrentWeapon).Prefab;
		}

		public static uint GetWeaponDamage()
		{
			WeaponConfig weaponConfig = Arsenal.Get(CurrentWeapon);
			WeaponProgress progress = GetProgress(CurrentWeapon);
			return weaponConfig.DamageBase + progress.DamageLevel * weaponConfig.DamageUpgrade;
		}

		public static uint GetWeaponMaxAmmo()
		{
			WeaponConfig weaponConfig = Arsenal.Get(CurrentWeapon);
			WeaponProgress progress = GetProgress(CurrentWeapon);
			return weaponConfig.AmmoBase + progress.AmmoLevel * weaponConfig.AmmoUpgrade;
		}

		public static void AddCoins(uint count)
		{
			Coins += count;
		}

		public static void BuyWeapon(TypeWeapon type)
		{
			WeaponProgress progress = GetProgress(type);
			progress.Buy = true;
			CustomPlayerPrefs.SetObjectValue("PlayerData", data, true);
		}

		public static bool TryRemoveCoins(uint count)
		{
			if (Coins < count)
			{
				return false;
			}
			Coins -= count;
			return true;
		}

		public static WeaponProgress GetProgress(TypeWeapon weapon)
		{
			WeaponProgress weaponProgress = ProgressWeapons.Find((WeaponProgress p) => p.Type == weapon);
			if (weaponProgress == null)
			{
				WeaponProgress weaponProgress2 = new WeaponProgress();
				weaponProgress2.Type = weapon;
				weaponProgress = weaponProgress2;
				ProgressWeapons.Add(weaponProgress);
			}
			return weaponProgress;
		}

		public static void BuyAmmoUpgrade(TypeWeapon type)
		{
			WeaponProgress progress = GetProgress(type);
			progress.AmmoLevel++;
			CustomPlayerPrefs.SetObjectValue("PlayerData", data, true);
		}

		public static uint GetAmmoUpgradePrice(WeaponConfig config, WeaponProgress progress)
		{
			return (uint)Math.Floor((float)(config.AmmoUpgradePrice * (progress.AmmoLevel + 1)) * 1.3f);
		}

		public static void BuyDamageUpgrade(TypeWeapon type)
		{
			WeaponProgress progress = GetProgress(type);
			progress.DamageLevel++;
			CustomPlayerPrefs.SetObjectValue("PlayerData", data, true);
		}

		public static uint GetDamageUpgradePrice(WeaponConfig config, WeaponProgress progress)
		{
			return (uint)Math.Floor((float)(config.DamageUpgradePrice * (progress.DamageLevel + 1)) * 1.3f);
		}

		public static void BuySpeedUpgrade()
		{
			SpeedLevel++;
			CustomPlayerPrefs.SetObjectValue("PlayerData", data, true);
		}

		public static uint SpeedUpgradePrice()
		{
			return (uint)Mathf.RoundToInt((float)PlayerConfig.Instance.SpeedUpgradePrice * Mathf.Pow(1.8f, SpeedLevel + 1));
		}

		public static float GetSpeed()
		{
			return (float)PlayerConfig.Instance.Speed + GetBonusSpeed();
		}

		public static float GetBonusSpeed()
		{
			float num = PlayerConfig.Instance.SpeedMax - PlayerConfig.Instance.Speed;
			float num2 = Mathf.Atan((float)SpeedLevel / 10f) / HalfPI;
			return num * num2;
		}

		public static uint GetTextSpeed()
		{
			return (uint)Mathf.RoundToInt(GetBonusSpeed() / (float)PlayerConfig.Instance.Speed * 100f);
		}

		public static void BuyOfflineRewardUpgrade()
		{
			OfflineRewardLevel++;
			CustomPlayerPrefs.SetObjectValue("PlayerData", data, true);
		}

		public static uint OfflineRewardUpgradePrice()
		{
			return (uint)Mathf.RoundToInt((float)PlayerConfig.Instance.OfflineRewardUpgradePrice * Mathf.Pow(1.8f, OfflineRewardLevel + 1));
		}

		public static uint GetOfflineReward(float deltaTimerMinutes)
		{
			WeaponProgress progress = GetProgress(CurrentWeapon);
			WeaponConfig weaponConfig = Arsenal.Get(CurrentWeapon);
			uint num = weaponConfig.AmmoBase + progress.AmmoLevel * weaponConfig.AmmoUpgrade;
			uint num2 = weaponConfig.DamageBase + progress.DamageLevel * weaponConfig.DamageUpgrade;
			uint num3 = num * num2;
			float num4 = (float)PlayerConfig.Instance.OfflineReward / 100f + (float)OfflineRewardLevel * PlayerConfig.Instance.OfflineRewardUpgrade;
			return (uint)(deltaTimerMinutes * (float)num3 * num4);
		}

		public static float GetTextBonusOfflineReward()
		{
			return PlayerConfig.Instance.OfflineReward + Mathf.RoundToInt((float)OfflineRewardLevel * PlayerConfig.Instance.OfflineRewardUpgrade * 100f);
		}

		public static void BuyBonusCoinsUpgrade()
		{
			BonusCoinsLevel++;
			CustomPlayerPrefs.SetObjectValue("PlayerData", data, true);
		}

		public static uint BonusCoinsUpgradePrice()
		{
			return (uint)Mathf.RoundToInt((float)PlayerConfig.Instance.SpeedUpgradePrice * Mathf.Pow(1.8f, BonusCoinsLevel + 1));
		}

		public static uint GetResultCoins(uint resultCoins)
		{
			return (uint)((float)resultCoins + (float)resultCoins * GetBonusCoins());
		}

		public static float GetBonusCoins()
		{
			return (float)BonusCoinsLevel * PlayerConfig.Instance.BonusCoinsUpgrade;
		}

		public static uint GetWeaponCoins()
		{
			WeaponConfig weaponConfig = Arsenal.Get(CurrentWeapon);
			WeaponProgress progress = GetProgress(CurrentWeapon);
			return (uint)Mathf.CeilToInt((float)(weaponConfig.CoinsBase + progress.DamageLevel * weaponConfig.CoinsUpgrate) / (float)weaponConfig.Prefab.SizeMagazine);
		}
	}
}
